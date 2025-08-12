using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Grid _grid;
    [SerializeField] private Pathfinding _pathfinding;
    private Node _startNode;
    private Node _endNode;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            
            if (_startNode == null)
            {
                ResetGridNodes();

                _startNode = _grid.GetNodeFromWorldPosition(mousePosition);
            }
            else
            {
                _endNode = _grid.GetNodeFromWorldPosition(mousePosition);
                if (_endNode != null)
                {
                    _pathfinding.FindPath(_startNode.WorldPosition, _endNode.WorldPosition);
                    _startNode = null; // Reset start node for next pathfinding
                    _endNode = null; // Reset end node after pathfinding
                }
            }
        }
    }

    private void ResetGridNodes()
    {
        for (int x = 0; x < _grid.NodeGrid.GetLength(0); x++)
        {
            for (int y = 0; y < _grid.NodeGrid.GetLength(1); y++)
            {
                Node node = _grid.NodeGrid[x, y];
                node.Reset();
            }
        }
    }
}

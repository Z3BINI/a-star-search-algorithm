using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Grid : MonoBehaviour
{
    private Node[,] _grid;
    [SerializeField] private Vector2 _gridWorldSize;
    private Vector2Int _gridSize;
    [SerializeField] private float _nodeRadius;
    private float _nodeDiameter;
    [SerializeField] private NodeDisplayer _nodeDisplayPrefab;
    [SerializeField] private Transform _canvasTransform;

    public Node[,] NodeGrid => _grid;

    private void Awake()
    {
        _nodeDiameter = _nodeRadius * 2;

        _gridSize.x = Mathf.RoundToInt(_gridWorldSize.x / _nodeDiameter);
        _gridSize.y = Mathf.RoundToInt(_gridWorldSize.y / _nodeDiameter);

        Create();
    }

    private void Create()
    {
        _grid = new Node[_gridSize.x, _gridSize.y];

        Vector2 bottomLeftCenter = new Vector2((transform.position.x - _gridWorldSize.x / 2) + _nodeRadius, (transform.position.y - _gridWorldSize.y / 2) + _nodeRadius);

        for (int x = 0; x < _gridSize.x; x++)
        {
            for (int y = 0; y < _gridSize.y; y++)
            {
                Vector2 nodeWorldPosition = new Vector2(bottomLeftCenter.x + _nodeDiameter * x, bottomLeftCenter.y + _nodeDiameter * y);
                bool isWalkable = true;

                // Instantiate node display prefab
                
                NodeDisplayer nodeDisplayer = Instantiate(_nodeDisplayPrefab, _canvasTransform);
                nodeDisplayer.transform.position = nodeWorldPosition;

                RectTransform nodeDisplayTransform = nodeDisplayer.GetComponent<RectTransform>();
                nodeDisplayTransform.sizeDelta = new Vector2(_nodeDiameter * 100, _nodeDiameter * 100);

                nodeDisplayer.name = $"Node_{x}_{y}";
                
                // Instantiate node display prefab

                _grid[x, y] = new Node(isWalkable, nodeWorldPosition, new Vector2Int(x,y), nodeDisplayer);
            }
        }
    }

    public Node GetNodeFromWorldPosition(Vector2 worldPosition)
    {
        // Bottom-left corner of grid in world space
        float bottomLeftX = transform.position.x - _gridWorldSize.x / 2;
        float bottomLeftY = transform.position.y - _gridWorldSize.y / 2;

        // How far along the grid (in world units) the click is
        float percentX = Mathf.Clamp01((worldPosition.x - bottomLeftX) / _gridWorldSize.x);
        float percentY = Mathf.Clamp01((worldPosition.y - bottomLeftY) / _gridWorldSize.y);

        // Use floor to avoid midpoint "jump"
        int x = Mathf.FloorToInt(percentX * _gridSize.x);
        int y = Mathf.FloorToInt(percentY * _gridSize.y);

        return _grid[x, y];
    }

    public List<Node> GetNeighbourNodes(Node node)
    {
        List<Node> neighbourNodes = new List<Node>();

        for (int x = -1; x <= 1; x ++)
        {
            if (node.GridPosition.x + x < 0 || node.GridPosition.x + x > _gridSize.x - 1)
            {
                continue;
            }

            for (int y = -1; y <= 1; y ++)
            {
                if ((node.GridPosition.y + y < 0 || node.GridPosition.y + y > _gridSize.y - 1) ||
                    (x == 0 && y == 0))
                {
                    continue;
                }
                neighbourNodes.Add(_grid[node.GridPosition.x + x, node.GridPosition.y + y]);
            }
        }

        return neighbourNodes;
    }
}

using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    [SerializeField] private Grid _grid;
    private const int DiagonalCost = 14;
    private const int StraightCost = 10;

    public void FindPath(Vector2 startPosition, Vector2 targetPosition)
    {
        Node startNode = _grid.GetNodeFromWorldPosition(startPosition);
        Node targetNode = _grid.GetNodeFromWorldPosition(targetPosition);

        Debug.LogWarning($"Start Node: {startNode.GridPosition}, Target Node: {targetNode.GridPosition}");

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);
        startNode.SetGCost(0);
        startNode.SetHCost(GetTravelCost(startNode, targetNode));

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].FCost < currentNode.FCost || 
                   (openSet[i].FCost == currentNode.FCost && openSet[i].HCost < currentNode.HCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);
            currentNode.NodeDisplayer.SetColor(Color.red);

            if (currentNode == targetNode)
            {
                return;
            }

            List<Node> neighbourNodes = _grid.GetNeighbourNodes(currentNode);
            foreach (Node neighbour in neighbourNodes)
            {
                if (neighbour.IsWalkable == false || closedSet.Contains(neighbour))
                {
                    continue;
                }

                int travelCost = currentNode.GCost + GetTravelCost(currentNode, neighbour);
                if (travelCost < neighbour.GCost || openSet.Contains(neighbour) == false)
                {
                    neighbour.SetGCost(travelCost);
                    neighbour.SetHCost(GetTravelCost(neighbour, targetNode));
                    neighbour.Parent = currentNode;

                    if (openSet.Contains(neighbour) == false)
                    {
                        openSet.Add(neighbour);
                        neighbour.NodeDisplayer.SetColor(Color.green);
                    }
                }
            }
        }
    }

    public List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();

        Node currentNode = endNode;

        do
        {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }
        while (currentNode != startNode);

        path.Reverse();

        return path;
    }

    private int GetTravelCost(Node nodeA, Node nodeB)
    {
        int distanceX = Mathf.Abs(nodeA.GridPosition.x - nodeB.GridPosition.x);
        int distanceY = Mathf.Abs(nodeA.GridPosition.y - nodeB.GridPosition.y);

        if (distanceX > distanceY)
        {
            return DiagonalCost * distanceY + StraightCost * (distanceX - distanceY);
        }
        return DiagonalCost * distanceX + StraightCost * (distanceY - distanceX);
    }
}

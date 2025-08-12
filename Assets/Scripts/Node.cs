using UnityEngine;

public class Node
{
    private Vector2Int _gridPosition;
    private bool _isWalkable;
    private Vector3 _worldPosition;
    private Node _parent;
    private int _gCost;
    private int _hCost;
    private NodeDisplayer _nodeDisplayer;

    public Vector2Int GridPosition => _gridPosition;
    public bool IsWalkable => _isWalkable;
    public Vector3 WorldPosition => _worldPosition;
    public Node Parent { get => _parent; set => _parent = value; }
    public int GCost => _gCost;
    public int HCost => _hCost;
    public int FCost => _gCost + _hCost;
    public NodeDisplayer NodeDisplayer => _nodeDisplayer;

    public Node(bool isWalkable, Vector3 worldPosition, Vector2Int gridPosition, NodeDisplayer nodeDisplayer)
    { 
        _isWalkable = isWalkable;
        _worldPosition = worldPosition;
        _gridPosition = gridPosition;
        _nodeDisplayer = nodeDisplayer;
    }

    public void SetGCost(int gCost)
    {
        _gCost = gCost;
        _nodeDisplayer.SetGCost(gCost);
        _nodeDisplayer.SetFCost(FCost);
    }

    public void SetHCost(int hCost)
    {
        _hCost = hCost;
        _nodeDisplayer.SetHCost(hCost);
        _nodeDisplayer.SetFCost(FCost);
    }

    public void Reset()
    {
        _gCost = 0;
        _hCost = 0;
        _parent = null;
        _nodeDisplayer.Reset();
    }
}

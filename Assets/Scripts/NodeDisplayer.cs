using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NodeDisplayer : MonoBehaviour
{
    [SerializeField] private TMP_Text _gCostText;
    [SerializeField] private TMP_Text _hCostText;
    [SerializeField] private TMP_Text _fCostText;
    [SerializeField] private Image _image;

    public void SetGCost(int gCost)
    {
        _gCostText.text = gCost.ToString();
    }
    public void SetHCost(int hCost)
    {
        _hCostText.text = hCost.ToString();
    }
    public void SetFCost(int fCost)
    {
        _fCostText.text = fCost.ToString();
    }
    public void SetColor(Color color)
    {
        _image.color = color;
    }
    public void Reset()
    {
        _fCostText.text = "";
        _gCostText.text = "";
        _hCostText.text = "";
        _image.color = Color.white;
    }
}

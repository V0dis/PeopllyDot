using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ColorMaker : MonoBehaviour
{
    [SerializeField] private Color _color;
    
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        
        SetColor();
    }

    private void SetColor()
    {
        _renderer.material.color = _color;
    }
}

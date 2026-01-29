using UnityEngine;

public class Vector3D : MonoBehaviour
{

    public float x {  get; private set; }
    public float y { get; private set; }
    public float z { get; private set; }

    public void Initialize() 
    {
        x = 0;
        y = 0;
        z = 0;
    }

    public void Initialize(float X, float Y, float Z)
    {
        x = X;
        y = Y;
        z = Z;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelegateDemo : MonoBehaviour
{
    delegate float SumHandler(float a, float b);
    SumHandler sumHandler;

    float Sum(float a, float b)
    {
        return a + b;
    }
    // Start is called before the first frame update
    void Start()
    {
        sumHandler = Sum;
        float sum = sumHandler(10.0f, 5.0f);
        Debug.Log(sum);

        sumHandler = (float a, float b) => (a + b);
        float sum2 = sumHandler(10.0f, 5.0f);
        Debug.Log(sum2);

        sumHandler = delegate(float a, float b) {return a + b;};
        float sum3 = sumHandler(10.0f, 5.0f);
        Debug.Log(sum3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

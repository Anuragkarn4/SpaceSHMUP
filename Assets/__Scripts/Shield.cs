using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : MonoBehaviour
{
    [Header("Inscribed")]
    public float rotationsPerSecond = 0.1f;
    
    [Header("Dynamic")]
    public int levelshown = 0;
    
     Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        int currLevel = Mathf.FloorToInt(Hero.S.shieldLevel);
        if (currLevel != levelshown)
        {
            levelshown = currLevel;
            mat.mainTextureOffset = new Vector2(0.2f*levelshown,0);
        }

        float rZ = -(rotationsPerSecond * Time.time*360) % 360f;
        transform.rotation = Quaternion.Euler(0,0,rZ);
    }

}

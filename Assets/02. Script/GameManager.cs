using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Experimental.AI;

public class GameManager : MonoBehaviour
{
    public List<Transform> points = new List<Transform>();

    public GameObject monster;

    public float creatTime = 3.0f;

    private bool isGameOver;

    public bool IsGameOver
    {
        get { return isGameOver; }
        set
        {
            isGameOver = value;
            if (!isGameOver)
            {
                CancelInvoke("CreatMonster");
            }
        }
    }

    public static GameManager instance = null;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        Transform spwanPointGroup = GameObject.Find("SpawnPointGroup")?.transform;

        foreach (Transform point in spwanPointGroup)
        {
            points.Add(point);
        }

        InvokeRepeating("CreateMonster", 2.0f, creatTime);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void CreateMonster()
    {
        int idx = Random.Range(0, points.Count);
        Instantiate(monster, points[idx].position, points[idx].rotation);
    }
}

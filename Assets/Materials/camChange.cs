using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camChange : MonoBehaviour
{
    public GameObject camold, camnew;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            camold.SetActive(false);
            camnew.SetActive(true);
        }
    }

}

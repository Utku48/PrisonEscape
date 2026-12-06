using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform kapi;
    public PlayerController player;


    public float acilmaSuresi = 1.5f;

    public bool oyuncuYakinda = false;
    public bool kapiAcildi = false;


    void Update()
    {
        if (oyuncuYakinda && Input.GetKeyDown(KeyCode.E))
        {
            if (player.key && !kapiAcildi)
            {
                kapi.DOMove(kapi.position - kapi.right * 2f, acilmaSuresi);

                kapiAcildi = true;

            }

            else if (!player.key)
            {
                Debug.Log("Önce Anahtar Bulmalısın");
            }

        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            oyuncuYakinda = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            oyuncuYakinda = false;
        }
    }
}

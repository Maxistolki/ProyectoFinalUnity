using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class RaycastDisparo : MonoBehaviour
{
    [SerializeField] Transform originTR;
    public bool estaTocando;
    [SerializeField] float rayLenght;
    public string raycastInfo;
    [SerializeField] DisparoManagerScript disparoScript;
    [SerializeField] float cooldown = 0;
    [SerializeField] bool InCooldown;

    // Start is called before the first frame update
    void Start()
    {
        originTR = GetComponent<Transform>();


    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hitInfo;

        //      if (Physics.Raycast(originTR, direction, out info, rayLenght     
        if (Physics.Raycast(originTR.position, originTR.forward, out hitInfo, rayLenght))
        {
            raycastInfo = hitInfo.collider.name;
            estaTocando = true;
        }
        else
        {
            estaTocando = false;
        }
        if (estaTocando == true && raycastInfo == "Player" && !disparoScript.inCooldown)
        {
            disparoScript.GenerateBall();
            StartCoroutine(disparoScript.CooldownTime());
        }

    }
    void OnDrawGizmos()
    {
        Color color = Color.blue;
        Gizmos.color = color;
        Gizmos.DrawLine(originTR.position, originTR.position + originTR.forward * rayLenght);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoManagerScript : MonoBehaviour
{
    [SerializeField] GameObject bala;
    [SerializeField] GameObject canion;
    [SerializeField] float cooldown;
    [SerializeField] float force;
    bool inCooldown = false;
    // Start is called before the first frame update
    void Start()
    {

    }


    // Update is called once per frame
    void Update()
    {



    }

    public IEnumerator CooldownTime()
    {
        inCooldown = true;
        GenerateBall();
        yield return new WaitForSeconds(cooldown);
        inCooldown = false;
    }
    public void GenerateBall()
    {
        GameObject balaD = Instantiate(bala, canion.transform.position, canion.transform.rotation);
        balaD.GetComponent<Rigidbody>().AddForce(balaD.transform.forward * force, ForceMode.Impulse);
    }

}

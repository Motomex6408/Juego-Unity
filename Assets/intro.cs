using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class intro : MonoBehaviour
{
    public GameObject player;
    public GameObject camera;
    private void update()
    {
        StartCoroutine(tiempo());
    }

    IEnumerator tiempo()
    {
        yield return new WaitForSeconds(32f);
        Destroy(camera, 0.1f);
        player.SetActive(true);
    }
}

using UnityEngine;
public class Interactable : MonoBehaviour
{
    private bool readyToInteract;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(Input.GetKey(KeyCode.E))
            {
                Debug.Log("Player is close to an interactable");
            }
        }
    }
}

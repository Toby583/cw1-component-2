using UnityEngine;
public class Interactable : MonoBehaviour
{
    private bool readyToInteract;
    private bool isMoving;
    public GameObject text;
    public float translateSpeed;

    public void Start()
    {
        text.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player is close to interactable");
            readyToInteract = true;
            text.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        readyToInteract = false;
        text.SetActive(false);
    }

    public void Update()
    {
        //This handles what the interactable does, for an example ive made the interactable object move up
        if(readyToInteract == true & Input.GetKey(KeyCode.E))
        {
            text.SetActive(false);
            //isMoving = true;
        }
        //if(isMoving == true)
        //{
            //gameObject.transform.Translate(Vector3.up * Time.deltaTime * translateSpeed);
        //}
    }
}

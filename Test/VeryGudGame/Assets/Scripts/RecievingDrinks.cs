using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class RecievingDrinks : MonoBehaviour
{
    public AudioSource MoneyRecieving;
    public AudioClip MoneySound;

    private void Awake()
    {
        MoneyRecieving = GetComponent<AudioSource>();
    }
    protected void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MoneyRecieving.PlayOneShot(MoneySound);
            Debug.Log("Serves Drink");
            Handheld.Vibrate();
        }

    }
}

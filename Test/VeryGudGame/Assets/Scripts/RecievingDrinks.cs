using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class RecievingDrinks : MonoBehaviour
{
    public AudioSource MoneyRecieving;
    public AudioClip MoneySound;
    public TouchInput hd2;

    private void Start()
    {
        hd2 = GameObject.FindWithTag("Player").GetComponent<TouchInput>();
    }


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
        if (other.CompareTag("Player") && hd2.HoldingDrink == true)
        {
            MoneyRecieving.PlayOneShot(MoneySound);
            Debug.Log("Serves Drink");
            Handheld.Vibrate();
            hd2.HoldingDrink = false;
        }

    }
}

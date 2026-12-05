using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class UserInterface : MonoBehaviour
{
    public int Health;
    public PlayerHealth HP;
    public Image Heart1, Heart2, Heart3;
    public Sprite Full, Half, Empty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HP = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        int Health = HP.PlayerHP;

		//Limits Health
        Health = Health < 6 ? Health : 6;
		Health = Health < 0 ? 0 : Health;

        // Code to display hearts
		if (Health == 6)
		{
			Heart1.sprite = Full;
			Heart2.sprite = Full;
			Heart3.sprite = Full;
		}
		if (Health == 5)
		{
			Heart1.sprite = Full;
			Heart2.sprite = Full;
			Heart3.sprite = Half;
		}
		if (Health == 4)
		{
			Heart1.sprite = Full;
			Heart2.sprite = Full;
			Heart3.sprite = Empty;
		}
		if (Health == 3)
		{
			Heart1.sprite = Full;
			Heart2.sprite = Half;
			Heart3.sprite = Empty;
		}
		if (Health == 2)
		{
			Heart1.sprite = Full;
			Heart2.sprite = Empty;
			Heart3.sprite = Empty;
		}
		if (Health == 1)
		{
			Heart1.sprite = Half;
			Heart2.sprite = Empty;
			Heart3.sprite = Empty;
		}
		if (Health == 0)
		{
			Heart1.sprite = Empty;
			Heart2.sprite = Empty;
			Heart3.sprite = Empty;
		}
        
    }
}

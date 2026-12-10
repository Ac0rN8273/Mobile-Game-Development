using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth: MonoBehaviour
{
	public float PlayerHP = 6f;
	public float ScoreTime;
	public float ScoreAchieved;
	public RecievingDrinks mt;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		StartCoroutine(Time());
		mt = GameObject.FindWithTag("Customer").GetComponent<RecievingDrinks>();
	}

	// Update is called once per frame
	public void Update()
	{
		if (PlayerHP <= 0)
		{
			Invoke("LoadGameOver", 1.2f);
		}
	}

	void LoadGameOver()
	{
		Handheld.Vibrate();
		ScoreAchieved = (((PlayerHP * mt.Money) * 100) / (ScoreTime / 1000));
        FindFirstObjectByType<ScoreHandler>().AddScoreIfPossible(new ScoreElement1(ScoreAchieved));
		SceneManager.LoadScene("GameOver");
	}

		IEnumerator Time()
	{
		yield return new WaitForSeconds(1f);

		if (PlayerHP != 0)
		{
			ScoreTime++;
		}

		StartCoroutine(Time());
	}
}
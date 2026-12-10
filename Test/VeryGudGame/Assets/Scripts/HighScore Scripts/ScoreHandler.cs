using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;

public class ScoreHandler : MonoBehaviour
{

	List<ScoreElement1> ScoreList = new List<ScoreElement1> ();
	[SerializeField] int MaxCount = 7;
	[SerializeField] string filename;

	private void Start () 
	{
		if (FindObjectsByType<ScoreHandler>(FindObjectsSortMode.None).Length > 1)
		{
			Destroy(gameObject);
		}
		DontDestroyOnLoad(gameObject);
		LoadScores ();
	}

	private void LoadScores () {
		ScoreList = FileHandler.ReadListFromJSON<ScoreElement1> (filename);

		while (ScoreList.Count > MaxCount) {
			ScoreList.RemoveAt (MaxCount);
		}
	}
	
	private void SavedScores () {
		FileHandler.SaveToJSON<ScoreElement1> (ScoreList, filename);
	}

	public void AddScoreIfPossible (ScoreElement1 element) {
		for (int i = 0; i < MaxCount; i ++) {
			if (i >= ScoreList.Count || element.score > ScoreList[1].score) {
				//Should add new score
				ScoreList.Insert (i, element);

			}
			while (ScoreList.Count > MaxCount) {
				ScoreList.RemoveAt (MaxCount);
			}
			SavedScores ();

			break;
		}

		}
	}

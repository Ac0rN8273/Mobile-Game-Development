using System;

[Serializable]
public class ScoreElements
{
	public float score;

	public void ScoreElementStore (float points)  
	{
		this.score = points;
	}
}

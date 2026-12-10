using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class HighScore : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] GameObject ScorePrefab;
    [SerializeField] Transform ElementWrapper;

    List<GameObject> UIElements = new List<GameObject> ();

    public void Awake()
    {
        panel.SetActive (false);
    }

    public void ShowPanel()
    {
        panel.SetActive (true);
        Handheld.Vibrate();
    }

        public void HidePanel()
    {
        panel.SetActive (false);
        Handheld.Vibrate();
    }

    private void UpdateUI (List<ScoreElement1> list) {
        for (int i = 0; i < list.Count; i++){
            ScoreElement1 el = list[i];

            if (el.score > 0) {
                if (i >= UIElements.Count){
                    //Create new entry
                    var inst = Instantiate (ScorePrefab, Vector3.zero, Quaternion.identity);
                    inst.transform.SetParent(ElementWrapper, false);

                    UIElements.Add (inst);
                }

                var texts = UIElements[i].GetComponentsInChildren<Text> ();
                texts[0].text = el.score.ToString ();
            }
        }
    }

}

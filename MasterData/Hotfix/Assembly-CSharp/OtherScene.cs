using System.Collections.Generic;
using ThinkingData.Analytics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OtherScene : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(20f, 40f, 300f, 50f), "Back To TDAnalyticsDemo"))
		{
			SceneManager.LoadScene("TDAnalyticsDemo", LoadSceneMode.Single);
		}
		if (GUI.Button(new Rect(340f, 40f, 300f, 50f), "TrackEvent"))
		{
			TDAnalytics.Track("TA", new Dictionary<string, object> { { "other_scene", "OtherScene" } });
		}
	}
}

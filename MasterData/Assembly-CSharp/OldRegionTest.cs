using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;
using UnityEngine;

public class OldRegionTest : MonoBehaviour
{
	public RectTransform mObj;

	public int m_int = 1;

	private void Awake()
	{
		Debug.LogError("=======OldRegionTest==========");
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(200f, 300f, 150f, 100f), "t1"))
		{
			WorldMapUITask.Instance.Pause();
			OldRegionUITask.StartUITask(WorldMapUITask.Instance.CurrentIntent, null, OldRegionCopyType.OldRegionCopyType_Buddha);
		}
		if (GUI.Button(new Rect(350f, 300f, 150f, 100f), "t2"))
		{
			OldRegionUtils.IsRegionTeamOpen();
			WorldMapUITask.Instance.Pause();
			OldRegionTeamUITask.StartUITask(WorldMapUITask.Instance.CurrentIntent);
		}
	}
}

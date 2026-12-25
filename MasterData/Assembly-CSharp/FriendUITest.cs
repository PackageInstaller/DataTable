using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;
using UnityEngine;

public class FriendUITest : MonoBehaviour
{
	public RectTransform mObj;

	public int m_int = 1;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(200f, 300f, 200f, 150f), "friendTest"))
		{
			BattlePracticeInviteFlagNetTask battlePracticeInviteFlagNetTask = new BattlePracticeInviteFlagNetTask(p1: true);
			battlePracticeInviteFlagNetTask.EventOnStop += (Task p1) =>
			{
				_ = (p1 as BattlePracticeInviteFlagNetTask).Result;
			};
			battlePracticeInviteFlagNetTask.Start();
		}
	}
}

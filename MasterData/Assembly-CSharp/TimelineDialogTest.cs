using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;

public class TimelineDialogTest : MonoBehaviour
{
	private bool mbShowPause;

	private void Start()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.Timeline_Dialog_Pause, Pause);
	}

	private void Pause()
	{
		mbShowPause = true;
	}
}

using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIHeadLoopCell : UISelectLoopCell
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public Image Icon;

	[SerializeField]
	public GameObject goSelect;

	[SerializeField]
	public GameObject goLock;

	[SerializeField]
	public GameObject goUse;

	[SerializeField]
	public GameObject redDot;

	[SerializeField]
	public GameObject goTrialCard;

	[SerializeField]
	public ItemLabelItemView labelItem;

	[SerializeField]
	public ItemQualityItemView qualityItem;

	public uint _trialTimer;

	public override void OnSelected(bool isSelect)
	{
		button.interactable = !isSelect;
		goSelect.SetActive(isSelect);
	}

	public override void OnRecycleCell()
	{
		DestroyTrialTimer();
	}

	public void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}

	public void SetLock(bool isLock)
	{
		UIUtils.SetActive(goLock, isLock);
		audio.clickAudioKey = (isLock ? "play_ui_DragAudioType_lock" : "play_ui_clickaudiotype_normal");
	}
}

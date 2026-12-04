using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIPersonalCardLoopCell : UISelectLoopCell
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public GameObject goSelectBg;

	[SerializeField]
	public Image imgPersonalCard;

	[SerializeField]
	public GameObject goLockMask;

	[SerializeField]
	public GameObject goUse;

	[SerializeField]
	public GameObject reddot;

	[SerializeField]
	public GameObject goTrialCard;

	[SerializeField]
	public ItemLabelItemView labelItem;

	[SerializeField]
	public ItemQualityItemView qualityItem;

	public uint _trialTimer;

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(reddot, flag: false);
		goSelectBg.gameObject.SetActive(isSelect);
		button.interactable = !isSelect;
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
		UIUtils.SetActive(goLockMask, isLock);
		audio.clickAudioKey = (isLock ? "play_ui_DragAudioType_lock" : "play_ui_clickaudiotype_normal");
	}
}

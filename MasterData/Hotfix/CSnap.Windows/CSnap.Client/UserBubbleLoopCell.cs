using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UserBubbleLoopCell : UISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public Image imgBubble;

	[SerializeField]
	public UITextMeshPro txtBubble;

	[SerializeField]
	public GameObject goEquiped;

	[SerializeField]
	public GameObject goLocked;

	[SerializeField]
	public GameObject goSelect;

	[SerializeField]
	public GameObject goReddot;

	[SerializeField]
	public GameObject goTrialCard;

	[SerializeField]
	public ItemLabelItemView _labelItem;

	[SerializeField]
	public ItemQualityItemView qualityItem;

	public uint _trialTimer;

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		goSelect.SetActive(IsSelect);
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
		UIUtils.SetActive(goLocked, isLock);
		audio.clickAudioKey = (isLock ? "play_ui_DragAudioType_lock" : "play_ui_clickaudiotype_normal");
	}
}

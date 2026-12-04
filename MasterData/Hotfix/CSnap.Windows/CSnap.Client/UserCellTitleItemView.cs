using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UserCellTitleItemView : AUISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public UITextMeshPro txtName;

	[SerializeField]
	public GameObject goTrialCard;

	[SerializeField]
	public GameObject goLocked;

	[SerializeField]
	public GameObject goSelect;

	[SerializeField]
	public GameObject goEquiped;

	[SerializeField]
	public GameObject goReddot;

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
		UIUtils.SetActive(goLocked, isLock);
		audio.clickAudioKey = (isLock ? "play_ui_DragAudioType_lock" : "play_ui_clickaudiotype_normal");
	}
}

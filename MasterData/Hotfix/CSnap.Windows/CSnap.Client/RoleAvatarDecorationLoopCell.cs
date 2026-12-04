using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class RoleAvatarDecorationLoopCell : UISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public GameObject goEmpty;

	[SerializeField]
	public GameObject goAvatarDecoration;

	[SerializeField]
	public GameObject goOtherEquiped;

	[SerializeField]
	public Image imgOtherEquipedAvatar;

	[SerializeField]
	public Image imgAvatarDecorationIcon;

	[SerializeField]
	public GameObject goEquip;

	[SerializeField]
	public GameObject goLock;

	[SerializeField]
	public GameObject goCount;

	[SerializeField]
	public UITextMeshPro txtCount;

	[SerializeField]
	public GameObject goSelect;

	[SerializeField]
	public Transform transRedDot;

	[SerializeField]
	public GameObject goTrialCard;

	[SerializeField]
	public GameObject goTrialCardInfo;

	[SerializeField]
	public UITextMeshPro txtExpiredTime;

	[SerializeField]
	public ItemLabelItemView labelItem;

	[SerializeField]
	public ItemQualityItemView qualityItem;

	public uint m_trialTimer;

	private ModelRole _modelRole;

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		goSelect.SetActive(IsSelect);
		button.interactable = !isSelect;
	}

	public override void OnInitCell()
	{
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTrialTimer();
	}

	public void DestroyTrialTimer()
	{
		if (m_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_trialTimer);
			m_trialTimer = 0u;
		}
	}

	public void SetLock(bool isLock)
	{
		UIUtils.SetActive(goLock, isLock);
		audio.clickAudioKey = (isLock ? "play_ui_DragAudioType_lock" : "play_ui_clickaudiotype_normal");
	}
}

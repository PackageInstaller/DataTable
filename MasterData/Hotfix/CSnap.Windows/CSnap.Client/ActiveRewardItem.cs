using System.Collections;
using System.Collections.Generic;
using CSnap.Gameplay;
using CustomGamePlay;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class ActiveRewardItem : AUISelectLoopCell
{
	private enum LanguageID
	{
		ReceiveReward = 8088,
		NextTarget = 8089,
		Received = 70068,
		Completed = 350,
		NotCompleted = 70067,
		PreviewReward = ReceiveReward
	}

	public MonoActiveRewardItem monoActiveRewardItem;

	private ModelTask _taskModel;

	private Color _selectBgColor = new Color(0.074f, 0.976f, 0.839f);

	private Color _notSelectBgColor = new Color(0.968f, 0.968f, 0.968f);

	private Color _selectTargetBgColor = Color.white;

	private Color _notSelectTargetBgColor = new Color(0.878f, 0.878f, 0.878f);

	private Color _notSelectTargetDotColor = new Color(0.796f, 0.796f, 0.796f);

	private Color _doingColor = Color.black;

	private Color _receiveColor = new Color(0.271f, 0.267f, 0.267f);

	private TaskRewardItemData _rewardItemData;

	public ModelTask TaskModel
	{
		get
		{
			return _taskModel;
		}
		set
		{
			_taskModel = value;
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (!(dataList.get_Item(index) is TaskRewardItemData taskRewardItemData))
		{
			return;
		}
		_rewardItemData = taskRewardItemData;
		UIUtils.SetImageAsync(taskRewardItemData.HeadIcon, monoActiveRewardItem.imgHeadIcon);
		monoActiveRewardItem.listReward.IdleAll();
		foreach (KeyValuePair<int, int> item in taskRewardItemData.ListRewardKV)
		{
			ComItem component = monoActiveRewardItem.listReward.AddListItem().transform.GetChild(0).GetComponent<ComItem>();
			if (component != null)
			{
				component.SetState(ComItem.ItemState.Normal);
				component.ShowItemView(item.Key, item.Value);
			}
		}
		monoActiveRewardItem.txtNumSequence.fontSizeMax = taskRewardItemData.TargetFontSize;
		ulong num;
		if (taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsReceive)
		{
			num = Util.EnumValue(LanguageID.Received);
		}
		else
		{
			num = ((taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsComplete) ? Util.EnumValue(LanguageID.Completed) : Util.EnumValue(LanguageID.NotCompleted));
		}
		monoActiveRewardItem.txtReceive.SetTBText((int)num);
		monoActiveRewardItem.txtTargetDescript.SetText((ulong)taskRewardItemData.TaskDescription, taskRewardItemData.TaskTarget);
		if (TaskRewardItemData.s_gameMode == E_Battle_Room_Type.PvP)
		{
			monoActiveRewardItem.txtNumSequence.SetText(IntToStringCache.ToStringCached(taskRewardItemData.TaskTarget));
			monoActiveRewardItem.txtTarget.SetText(IntToStringCache.ToStringCached(taskRewardItemData.TaskTarget));
		}
		else
		{
			monoActiveRewardItem.txtNumSequence.SetText(IntToStringCache.ToStringCached(taskRewardItemData.TaskTarget) + UIUtils.GetLanguageText(577));
			int value = PbConfigManager.GetTables().TbInfinityModeExporeLevel.Get(taskRewardItemData.TaskTarget)?.Exp ?? 0;
			if (taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsDoing)
			{
				ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
				monoActiveRewardItem.txtTarget.SetText(IntToStringCache.ToStringCached(model.UserData.ExploreExp) + "/" + IntToStringCache.ToStringCached(value));
			}
			else
			{
				monoActiveRewardItem.txtTarget.SetText(IntToStringCache.ToStringCached(value) + "/" + IntToStringCache.ToStringCached(value));
			}
		}
		monoActiveRewardItem.imgBg.color = _notSelectBgColor;
		monoActiveRewardItem.imgNumBg.color = _notSelectTargetBgColor;
		monoActiveRewardItem.imgNumBgDot.color = _notSelectTargetBgColor;
		if (taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsComplete)
		{
			UIUtils.SetActive(monoActiveRewardItem.imgReceiveBg.gameObject, flag: true);
		}
		else
		{
			UIUtils.SetActive(monoActiveRewardItem.imgReceiveBg.gameObject, flag: false);
		}
		if (taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsDoing)
		{
			monoActiveRewardItem.txtReceive.color = _doingColor;
			if (taskRewardItemData.NeedHighLight)
			{
				monoActiveRewardItem.imgBg.color = _selectBgColor;
				monoActiveRewardItem.imgNumBg.color = _selectTargetBgColor;
				monoActiveRewardItem.imgNumBgDot.color = _selectTargetBgColor;
			}
		}
		else if (taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsReceive)
		{
			monoActiveRewardItem.txtReceive.color = _receiveColor;
			int i = 0;
			for (int itemCount = monoActiveRewardItem.listReward.GetItemCount(); i < itemCount; i++)
			{
				ComItem component2 = monoActiveRewardItem.listReward.GetItemByIndex(i).GetComponent<ComItem>();
				if (component2 != null)
				{
					component2.SetState(ComItem.ItemState.Received);
				}
			}
		}
		else if (taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsComplete)
		{
			monoActiveRewardItem.txtReceive.color = Color.white;
		}
	}

	public override void OnInitCell()
	{
		monoActiveRewardItem = GetComponent<MonoActiveRewardItem>();
		monoActiveRewardItem.btnReceive.onClick.AddListener(OnReceive);
	}

	public override void OnReleaseCell()
	{
		monoActiveRewardItem.btnReceive.onClick.RemoveListener(OnReceive);
	}

	private void OnReceive()
	{
		EGameMode selectGameMode = (EGameMode)ModelFacade4All.GetModel<ModelConfig>().selectGameMode;
		TaskRewardItemData rewardItemData = _rewardItemData;
		if (rewardItemData == null || rewardItemData.State != ACTIVITY_TASK_STATE.AtsComplete || !GameModeUtils.IsPVEMode(selectGameMode))
		{
			return;
		}
		ModelFacade4All.GetModel<ModelPlayer>()?.Req_GainExportLevelReward(_rewardItemData.TaskTarget);
		monoActiveRewardItem.txtReceive.SetTBText((int)Util.EnumValue(LanguageID.Received));
		monoActiveRewardItem.txtReceive.color = _receiveColor;
		UIUtils.SetActive(monoActiveRewardItem.imgReceiveBg.gameObject, flag: false);
		int i = 0;
		for (int itemCount = monoActiveRewardItem.listReward.GetItemCount(); i < itemCount; i++)
		{
			ComItem component = monoActiveRewardItem.listReward.GetItemByIndex(i).GetComponent<ComItem>();
			if (component != null)
			{
				component.SetState(ComItem.ItemState.Received);
			}
		}
	}
}

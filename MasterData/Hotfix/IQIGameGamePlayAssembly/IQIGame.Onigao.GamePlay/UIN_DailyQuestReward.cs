using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_DailyQuestReward : UIBaseNode
{
	protected class UIB_UIN_DailyQuestReward
	{
		public ExButton button_Reward { get; protected set; }

		public GameObject state_Completed { get; protected set; }

		public GameObject state_Available { get; protected set; }

		public ExText text_TargetScore { get; protected set; }

		public ExText text_TargetDes { get; protected set; }

		public ExText text_TargetScoreAvavailable { get; protected set; }

		public ExText text_TargetNumAvavailable { get; protected set; }

		public ExImage image_Icon_02 { get; protected set; }

		public ExImage image_Icon_03 { get; protected set; }

		public ExImage image_Icon_01 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Reward", out var value);
			button_Reward = value;
			__binding.TryGetVariableValue<GameObject>("state_Completed", out var value2);
			state_Completed = value2;
			__binding.TryGetVariableValue<GameObject>("state_Available", out var value3);
			state_Available = value3;
			__binding.TryGetVariableValue<ExText>("text_TargetScore", out var value4);
			text_TargetScore = value4;
			__binding.TryGetVariableValue<ExText>("text_TargetDes", out var value5);
			text_TargetDes = value5;
			__binding.TryGetVariableValue<ExText>("text_TargetScoreAvavailable", out var value6);
			text_TargetScoreAvavailable = value6;
			__binding.TryGetVariableValue<ExText>("text_TargetNumAvavailable", out var value7);
			text_TargetNumAvavailable = value7;
			__binding.TryGetVariableValue<ExImage>("image_Icon_02", out var value8);
			image_Icon_02 = value8;
			__binding.TryGetVariableValue<ExImage>("image_Icon_03", out var value9);
			image_Icon_03 = value9;
			__binding.TryGetVariableValue<ExImage>("image_Icon_01", out var value10);
			image_Icon_01 = value10;
		}
	}

	private int _questID;

	private bool _isRequesting;

	protected UIB_UIN_DailyQuestReward ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_DailyQuestReward();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Reward.onClick.AddListener(OnBtnRewardClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int questID)
	{
		Show();
		_questID = questID;
		RefreshView();
	}

	private void RefreshView()
	{
		if (_questID > 0)
		{
			QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(_questID);
			int targetProgress = Singleton<QuestModule>.Instance.GetTargetProgress(_questID);
			CfgQuest cfgQuest = TableCenter.quest.Get(_questID);
			ui.state_Completed.SetActive(questStatus == QuestStatusAll.Committed);
			ui.state_Available.SetActive(questStatus == QuestStatusAll.Finished);
			if (questStatus == QuestStatusAll.Finished || questStatus == QuestStatusAll.Committed)
			{
				ui.image_Icon_01.SetActive(isActive: false);
			}
			else
			{
				ui.image_Icon_01.SetActive(isActive: true);
			}
			ui.image_Icon_02.SetActive(questStatus == QuestStatusAll.Finished);
			ui.image_Icon_03.SetActive(questStatus == QuestStatusAll.Committed);
			ui.text_TargetScore.text = cfgQuest.TargetNum.ToString();
			ui.text_TargetScoreAvavailable.text = cfgQuest.TargetNum.ToString();
			ui.text_TargetDes.text = $"[ {targetProgress} ]";
			ui.text_TargetNumAvavailable.text = $"[ {targetProgress} ]";
			ui.button_Reward.interactable = !_isRequesting;
		}
	}

	private void OnBtnRewardClick()
	{
		if (!_isRequesting)
		{
			if (Singleton<QuestModule>.Instance.GetQuestStatus(_questID) == QuestStatusAll.Finished)
			{
				_isRequesting = true;
				ui.button_Reward.interactable = false;
				CommitQuest(_questID).Forget();
			}
			else
			{
				CfgQuest cfgQuest = TableCenter.quest.Get(_questID);
				OpenUI<UICommonRewardPreview>(UD_UICommonRewardPreview.Create(cfgQuest.Reward));
			}
		}
	}

	private async UniTaskVoid CommitQuest(int cid)
	{
		List<int> list = ListPool<int>.Get();
		try
		{
			list.Add(cid);
			if ((await QuestModule.NetCore.CS_commitQuest(list, batch: false)).IsSuccess && !isDisposed && isActive)
			{
				RefreshView();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ListPool<int>.Put(list);
			_isRequesting = false;
			if (!isDisposed && ui != null)
			{
				ui.button_Reward.interactable = true;
			}
		}
	}
}

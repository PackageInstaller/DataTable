using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_DailyQuestMould : UIBaseNode
{
	protected class UIB_UIN_DailyQuestMould
	{
		public ExText text_TargetDes { get; protected set; }

		public ExText text_TargetNum { get; protected set; }

		public GameObject finished { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text_Score { get; protected set; }

		public GameObject panel_ScoreReward { get; protected set; }

		public ExButton button_Jump { get; protected set; }

		public ExImage bar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_TargetDes", out var value);
			text_TargetDes = value;
			__binding.TryGetVariableValue<ExText>("text_TargetNum", out var value2);
			text_TargetNum = value2;
			__binding.TryGetVariableValue<GameObject>("finished", out var value3);
			finished = value3;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value4);
			image_Icon = value4;
			__binding.TryGetVariableValue<ExText>("text_Score", out var value5);
			text_Score = value5;
			__binding.TryGetVariableValue<GameObject>("panel_ScoreReward", out var value6);
			panel_ScoreReward = value6;
			__binding.TryGetVariableValue<ExButton>("button_Jump", out var value7);
			button_Jump = value7;
			__binding.TryGetVariableValue<ExImage>("bar", out var value8);
			bar = value8;
		}
	}

	private int _questID;

	protected UIB_UIN_DailyQuestMould ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_DailyQuestMould();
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
		ui.button_Jump.onClick.AddListener(OnBtnJump);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int questId)
	{
		Show();
		_questID = questId;
		RefreshView();
	}

	private void RefreshView()
	{
		if (_questID > 0)
		{
			QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(_questID);
			int targetProgress = Singleton<QuestModule>.Instance.GetTargetProgress(_questID);
			CfgQuest cfgQuest = TableCenter.quest.Get(_questID);
			ui.text_TargetDes.text = string.Format(cfgQuest.TargetDescription, targetProgress, cfgQuest.TargetNum);
			ui.text_TargetNum.text = APIUIQuest.GetDailyQuestPointsDescNum(targetProgress, cfgQuest.TargetNum);
			ui.finished.SetActive(questStatus == QuestStatusAll.Committed);
			ui.panel_ScoreReward.SetActive(value: false);
			ui.bar.fillAmount = (float)targetProgress / (float)cfgQuest.TargetNum;
			if (cfgQuest.Reward.Count > 1)
			{
				ui.panel_ScoreReward.SetActive(value: true);
				int key = cfgQuest.Reward.get_Item(0);
				int num = cfgQuest.Reward.get_Item(1);
				CfgItem cfgItem = TableCenter.item.Get(key);
				SetImageSprite(ui.image_Icon, cfgItem.Icon_fullPath);
				ui.text_Score.text = APIUIQuest.ShowDailyQuestPoints(num);
			}
			ui.button_Jump.SetActive(cfgQuest.Source > 0);
		}
	}

	private void OnBtnJump()
	{
		if (_questID > 0)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(_questID);
			if (cfgQuest.Source > 0)
			{
				Singleton<JumpModule>.Instance.JumpTo(cfgQuest.Source).Forget();
			}
		}
	}
}

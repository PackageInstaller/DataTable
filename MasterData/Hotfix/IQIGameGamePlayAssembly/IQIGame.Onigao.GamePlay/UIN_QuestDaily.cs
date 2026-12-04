using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestDaily : UIBaseNode
{
	protected class UIB_UIN_QuestDaily
	{
		public GameObject mould { get; protected set; }

		public ExText text_Title { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text_Score { get; protected set; }

		public ExImage image_Fill { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("mould", out var value);
			mould = value;
			__binding.TryGetVariableValue<ExText>("text_Title", out var value2);
			text_Title = value2;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value3);
			image_Icon = value3;
			__binding.TryGetVariableValue<ExText>("text_Score", out var value4);
			text_Score = value4;
			__binding.TryGetVariableValue<ExImage>("image_Fill", out var value5);
			image_Fill = value5;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value6);
			loopVerticalScrollRect = value6;
		}
	}

	private List<int> _dailyRewardsQuestList = new List<int>();

	private List<int> _dailyPointsQuestList = new List<int>();

	private ListScrollAdapter<UIN_DailyQuestReward> _dailyRewardsAdapter;

	private LoopScrollAdapter<UIN_DailyQuestMould> _dailyPointsAdapter;

	private int _dailyMaxPoints;

	protected UIB_UIN_QuestDaily ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestDaily();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_dailyRewardsAdapter = InitListScroll<UIN_DailyQuestReward>(ui.mould, OnDailyRewardsItemChanged);
		_dailyPointsAdapter = InitLoopScroll<UIN_DailyQuestMould>(ui.loopVerticalScrollRect, OnDailyPointsItemChanged);
	}

	protected override void OnShow()
	{
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChange);
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnQuestAdd);
		uiMsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommit);
		uiMsgDispatcher.AddListener(MsgEventType.QuestGiveUp, OnQuestGiveUp);
		uiMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnOneItemChanged);
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		CfgItem cfgItem = TableCenter.item.Get(130);
		ui.text_Title.text = cfgItem.Name;
		SetImageSprite(ui.image_Icon, cfgItem.Icon_fullPath);
		ui.text_Score.text = APIUIQuest.ShowDailyQuestPoints(Singleton<ItemModule>.Instance.GetNum(130));
		RefreshQuest();
		if (_dailyRewardsQuestList.Count > 0)
		{
			int key = _dailyRewardsQuestList.get_Item(_dailyRewardsQuestList.Count - 1);
			CfgQuest cfgQuest = TableCenter.quest.Get(key);
			_dailyMaxPoints = cfgQuest.TargetNum;
			int num = Singleton<ItemModule>.Instance.GetNum(130);
			ui.image_Fill.fillAmount = ((_dailyMaxPoints > 0) ? APIUIQuest.DailyQuestProgressOffseet((float)num / (float)_dailyMaxPoints) : 0f);
		}
		else
		{
			_dailyMaxPoints = 0;
			ui.image_Fill.fillAmount = 0f;
		}
	}

	private void OnQuestStateChange(QuestPOD questPOD)
	{
		if (questPOD != null)
		{
			RefreshIfDailyQuest(questPOD.cid);
		}
	}

	private void OnQuestAdd(List<QuestPOD> questList)
	{
		RefreshIfAnyDailyQuest(questList);
	}

	private void OnQuestCommit(List<int> questCids)
	{
		RefreshIfAnyDailyQuest(questCids);
	}

	private void OnQuestGiveUp()
	{
		RefreshView();
	}

	private bool IsDailyQuest(int questCid)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		if (cfgQuest != null)
		{
			return cfgQuest.Type == QuestType.Daily;
		}
		return false;
	}

	private void RefreshIfDailyQuest(int questCid)
	{
		if (IsDailyQuest(questCid))
		{
			RefreshView();
		}
	}

	private void RefreshIfAnyDailyQuest(List<QuestPOD> quests)
	{
		if (quests == null)
		{
			return;
		}
		foreach (QuestPOD quest in quests)
		{
			if (quest != null && IsDailyQuest(quest.cid))
			{
				RefreshView();
				break;
			}
		}
	}

	private void RefreshIfAnyDailyQuest(List<int> questCids)
	{
		if (questCids == null)
		{
			return;
		}
		foreach (int questCid in questCids)
		{
			if (IsDailyQuest(questCid))
			{
				RefreshView();
				break;
			}
		}
	}

	private void OnOneItemChanged(ItemData itemData, ItemChangeType changeType)
	{
		if (itemData != null && itemData.cid == 130)
		{
			RefreshView();
		}
	}

	private void RefreshQuest()
	{
		_dailyRewardsQuestList.Clear();
		_dailyPointsQuestList.Clear();
		BetterList<int, QuestData> currentQuests = GameDataCenter.PlayerData.quest.currentQuests;
		List<int> committedQuests = GameDataCenter.PlayerData.quest.committedQuests;
		foreach (QuestData item in currentQuests)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(item.cid);
			if (cfgQuest.IsHide || cfgQuest.Type != QuestType.Daily)
			{
				continue;
			}
			if (cfgQuest.SubType == 602)
			{
				if (!_dailyRewardsQuestList.Contains(item.cid))
				{
					_dailyRewardsQuestList.Add(item.cid);
				}
			}
			else if (cfgQuest.SubType == 601 && !_dailyPointsQuestList.Contains(item.cid))
			{
				_dailyPointsQuestList.Add(item.cid);
			}
		}
		foreach (int item2 in committedQuests)
		{
			CfgQuest cfgQuest2 = TableCenter.quest.Get(item2);
			if (cfgQuest2.IsHide || cfgQuest2.Type != QuestType.Daily)
			{
				continue;
			}
			if (cfgQuest2.SubType == 602)
			{
				if (!_dailyRewardsQuestList.Contains(item2))
				{
					_dailyRewardsQuestList.Add(item2);
				}
			}
			else if (cfgQuest2.SubType == 601 && !_dailyPointsQuestList.Contains(item2))
			{
				_dailyPointsQuestList.Add(item2);
			}
		}
		if (_dailyRewardsQuestList.Count > 0)
		{
			_dailyRewardsQuestList.Sort();
		}
		if (_dailyPointsQuestList.Count > 0)
		{
			_dailyPointsQuestList.Sort((int a, int b) =>
			{
				QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(a);
				QuestStatusAll questStatus2 = Singleton<QuestModule>.Instance.GetQuestStatus(b);
				return (questStatus != questStatus2) ? questStatus.CompareTo(questStatus2) : a.CompareTo(b);
			});
		}
		_dailyRewardsAdapter.RefillCells(_dailyRewardsQuestList.Count);
		_dailyPointsAdapter.RefillCells(_dailyPointsQuestList.Count);
	}

	private void OnDailyPointsItemChanged(UIN_DailyQuestMould cell, int index)
	{
		cell.Show(_dailyPointsQuestList.get_Item(index));
	}

	private void OnDailyRewardsItemChanged(UIN_DailyQuestReward cell, int index)
	{
		cell.Show(_dailyRewardsQuestList.get_Item(index));
	}
}

using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestPhase : UIBaseNode
{
	protected class UIB_UIN_QuestPhase
	{
		public GameObject reach { get; protected set; }

		public ExText num { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public ExImage progressBar { get; protected set; }

		public GameObject left { get; protected set; }

		public GameObject rewardFrame { get; protected set; }

		public GameObject haveReward { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("reach", out var value);
			reach = value;
			__binding.TryGetVariableValue<ExText>("num", out var value2);
			num = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value3);
			loopVerticalScrollRect = value3;
			__binding.TryGetVariableValue<ExImage>("progressBar", out var value4);
			progressBar = value4;
			__binding.TryGetVariableValue<GameObject>("left", out var value5);
			left = value5;
			__binding.TryGetVariableValue<GameObject>("rewardFrame", out var value6);
			rewardFrame = value6;
			__binding.TryGetVariableValue<GameObject>("haveReward", out var value7);
			haveReward = value7;
		}
	}

	private IReadOnlyList<int> _rewards;

	private LoopScrollAdapter<UIN_OneItem> _rewardList;

	private QuestData _questData;

	private CfgQuestPhase _curPhase;

	private Action<CfgQuestPhase> _onClaim;

	private int _currentProgress;

	protected UIB_UIN_QuestPhase ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestPhase();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_rewardList = InitLoopScroll<UIN_OneItem>(ui.loopVerticalScrollRect, RefreshReward);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		_onClaim = null;
	}

	public void Refresh(CfgQuestPhase phase, int curProgress, int prevProgress, Action<CfgQuestPhase> onClaim = null)
	{
		Show();
		_curPhase = phase;
		_onClaim = onClaim;
		_currentProgress = curProgress;
		GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(phase.QuestId, out _questData);
		_rewards = phase.Reward;
		_rewardList.RefillCells(_rewards.Count / 2);
		ui.num.text = phase.Progress.ToString();
		bool flag = curProgress >= phase.Progress;
		ui.reach.SetActive(flag);
		ui.rewardFrame.SetActive(flag);
		ui.haveReward.SetActive(flag);
		int num = phase.Progress - prevProgress;
		ExImage progressBar = ui.progressBar;
		float fillAmount;
		if (num > 0)
		{
			fillAmount = Mathf.Clamp01((float)(curProgress - prevProgress) / (float)num);
		}
		else
		{
			fillAmount = (flag ? 1f : 0f);
		}
		progressBar.fillAmount = fillAmount;
		ui.left.SetActive(phase.Phase == 1);
	}

	private void RefreshReward(UIN_OneItem item, int index)
	{
		int index2 = 2 * index;
		int index3 = 2 * index + 1;
		int itemId = _rewards.get_Item(index2);
		int num = _rewards.get_Item(index3);
		bool flag = false;
		if (_questData != null && _curPhase != null)
		{
			flag = _questData.rewardPhase >= _curPhase.Phase;
		}
		item.ShowWithComplete(itemId, num, flag);
		item.SetCount(num, num > 0);
		bool flag2 = _onClaim != null && _questData != null && !flag && _currentProgress >= _curPhase.Progress;
		item.SetCustomClick(flag2 ? new Action<UIN_OneItem>(OnClickReward) : null);
	}

	private void OnClickReward(UIN_OneItem item)
	{
		_onClaim?.Invoke(_curPhase);
	}
}

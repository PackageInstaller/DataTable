using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

public class UI_RogueBonusReward : UIBase
{
	[Header("剩余时间")]
	public UILabel label_endTime;

	[Header("当前积分")]
	public UILabel label_bonus;

	[Header("目标奖励")]
	public UIComponent_RogueBonusReward uicomp_target;

	[Header("奖励列表")]
	public NewCommonLoopScrollList loopScrollList;

	private Ctrl_Rogue _ctrl_rogue;

	private List<GameData_RogueBonus> _rogueBonusList = new List<GameData_RogueBonus>();

	private List<int> _gettedList = new List<int>();

	private int _currScore;

	private int _currRewardIndex;

	private int _level;

	private UIComponent_RogueBonusReward _currComp;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshRestTime>(CallBack_RefreshRestTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_BonusReward_RefreshPanel>(CallBack_RefreshPanel);
		loopScrollList.refreshFunc = RefreshRewardItem;
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshRestTime>(CallBack_RefreshRestTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_BonusReward_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_rogue.RP_RequestData_BonusReward();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RogueBonusRewardText1", PrefabName);
	}

	private void CallBack_RefreshPanel(ProtoData_Rogue_baseInfo baseInfo)
	{
		if (baseInfo != null && baseInfo.scoreInfo != null)
		{
			_level = baseInfo.scoreInfo.level;
			_currScore = baseInfo.scoreInfo.score;
			_gettedList = new List<int>(baseInfo.scoreInfo.reward);
			InitRewardList();
			RefreshTargetReward();
			RefreshRewardBonus();
		}
	}

	public void CallBack_RefreshRestTime(long tick)
	{
		GLMisc.SetText(label_endTime, GLMisc.StringText("UI_RogueText1") + GLMisc.GetRemainDay(tick / 1000));
	}

	public void RefreshRewardBonus()
	{
		int num = _rogueBonusList.Count - 1;
		if (num >= 0)
		{
			GameData_RogueBonus gameData_RogueBonus = _rogueBonusList.get_Item(num);
			if (gameData_RogueBonus != null)
			{
				GLMisc.SetText(label_bonus, GLMisc.StringText("UI_RogueBonusRewardText2", math.min(_currScore, gameData_RogueBonus.Rank).ToString(), gameData_RogueBonus.Rank.ToString()));
			}
		}
	}

	public void InitRewardList()
	{
		_rogueBonusList = DataMisc.GetRogueBonusList(_level);
		loopScrollList.RefreshList(_rogueBonusList.Count);
	}

	public void RefreshRewardItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _rogueBonusList.Count)
		{
			return;
		}
		UIComponent_RogueBonusReward uiComp_RogueBonusReward = trans.GetComponent<UIComponent_RogueBonusReward>();
		if (uiComp_RogueBonusReward == null)
		{
			return;
		}
		GameData_RogueBonus data = _rogueBonusList.get_Item(dataIndex);
		if (data != null)
		{
			uiComp_RogueBonusReward.RefreshData(dataIndex, data, GetRewardState(data), () =>
			{
				_currRewardIndex = dataIndex;
				_currComp = uiComp_RogueBonusReward;
				RP_GetReward(data.ID, data.Rank);
			});
		}
	}

	public void RefreshTargetReward()
	{
		int lastIndex = _rogueBonusList.Count - 1;
		if (lastIndex < 0)
		{
			return;
		}
		GameData_RogueBonus data = _rogueBonusList.get_Item(lastIndex);
		if (data != null)
		{
			uicomp_target.RefreshData(lastIndex, data, GetRewardState(data), () =>
			{
				_currRewardIndex = lastIndex;
				_currComp = uicomp_target;
				RP_GetReward(data.ID, data.Rank);
			});
		}
	}

	public void CB_OneKeyGetReward()
	{
		_ctrl_rogue.RP_OneKeyGetReward();
	}

	private int GetRewardState(GameData_RogueBonus data)
	{
		int result = 0;
		if (_gettedList.Contains(data.Rank))
		{
			result = 2;
		}
		else if (_currScore >= data.Rank)
		{
			result = 1;
		}
		return result;
	}

	private void RP_GetReward(int id, int rank)
	{
		_ctrl_rogue.RP_ScoreReward(id, new List<int> { rank });
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}

using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.UI;

public class UI_DungeonResult : UIBase
{
	public enum PageLabel
	{
		Victory,
		Failure,
		VictoryBuddyPlay,
		FailureBuddyPlay
	}

	public PageDungeonResult_Victory page_victory;

	public PageDungeonResult_Failure page_failure;

	public PageDungeonResult_Victory_BuddyPlay page_victoryBuddyPlay;

	public PageDungeonResult_Failure_BuddyPlay page_failureBuddyPlay;

	private Ctrl_DungeonResult _ctrl_result;

	public bool IsWin => GLMisc.GetActive(page_victory.gameObject);

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_ShowPage>(CallBack_ShowPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdatePlayerInfo>(CallBack_UpdatePlayerInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateDungeonInfo>(CallBack_UpdateDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateBuddyLikeExp>(CallBack_UpdateBuddyLikeExp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateReward>(CallBack_UpdateReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateStarDetail>(CallBack_UpdateStarDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateStarState>(CallBack_UpdateStarState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateStatistics>(CallBack_UpdateStatistics);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateModel>(CallBack_UpdateModel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateConsum>(CallBack_UpdateConsum);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonResult_UpdateState>(CallBack_UpdateButtonState);
		base.Init();
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: false);
		GLMisc.SetActive(page_victory.gameObject, in_enable: false);
		GLMisc.SetActive(page_failure.gameObject, in_enable: false);
		GLMisc.SetActive(page_victoryBuddyPlay.gameObject, in_enable: false);
		GLMisc.SetActive(page_failureBuddyPlay.gameObject, in_enable: false);
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		_ctrl_result.ResetModel();
	}

	public override void RequestData()
	{
		_ctrl_result.RP_GetDungeonResultData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_ShowPage>(CallBack_ShowPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdatePlayerInfo>(CallBack_UpdatePlayerInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateDungeonInfo>(CallBack_UpdateDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateBuddyLikeExp>(CallBack_UpdateBuddyLikeExp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateReward>(CallBack_UpdateReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateStarDetail>(CallBack_UpdateStarDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateStarState>(CallBack_UpdateStarState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateStatistics>(CallBack_UpdateStatistics);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateModel>(CallBack_UpdateModel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateConsum>(CallBack_UpdateConsum);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonResult_UpdateState>(CallBack_UpdateButtonState);
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: true);
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
		}
	}

	private void CallBack_ShowPage(PageLabel page, bool showStar)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.Init(showStar);
			break;
		case PageLabel.Failure:
		{
			page_failure.Init();
			DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
			if (manualCombater != null && manualCombater.BindChar != null && manualCombater.BindChar.OwnerBuddy != null)
			{
				GLMisc.PlayCharacterVoice(manualCombater.BindChar.OwnerBuddy.ID, CharacterVoiceType.BattleFail);
			}
			break;
		}
		case PageLabel.VictoryBuddyPlay:
			page_victoryBuddyPlay.Init();
			break;
		case PageLabel.FailureBuddyPlay:
			page_failureBuddyPlay.Init();
			break;
		}
	}

	private void CallBack_UpdatePlayerInfo(PageLabel page, GameData_Portrait portraitData, GameData_Portrait boxData)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshPlayerInfo(portraitData, boxData);
			break;
		case PageLabel.VictoryBuddyPlay:
			page_victoryBuddyPlay.RefreshPlayerInfo(portraitData, boxData);
			break;
		case PageLabel.Failure:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateDungeonInfo(PageLabel page, GameData_Dungeon dungeonData, bool mainLine)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshTitle(dungeonData, mainLine);
			break;
		case PageLabel.VictoryBuddyPlay:
			page_victoryBuddyPlay.RefreshTitle(dungeonData, mainLine);
			break;
		case PageLabel.Failure:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateBuddyLikeExp(PageLabel page, List<Buddy> listBuddy, List<(int, int)> likeRes)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshBuddyExp(listBuddy, likeRes);
			break;
		case PageLabel.Failure:
		case PageLabel.VictoryBuddyPlay:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateReward(PageLabel page, List<ProtoData_Item> listFirst, List<ProtoData_Item> listCommon, List<ProtoData_Item> listEffect, List<ProtoData_Item> listExtra, List<ProtoData_Item> listStar)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshReward(listFirst, listCommon, listEffect, listExtra, listStar);
			break;
		case PageLabel.Failure:
		case PageLabel.VictoryBuddyPlay:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateStarDetail(PageLabel page, List<GameData_DungeonStar> stars, List<VecInt2> wantedDifficultyReward)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshStar(stars, wantedDifficultyReward);
			break;
		case PageLabel.Failure:
		case PageLabel.VictoryBuddyPlay:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateStarState(PageLabel page, List<int> state, bool showTitle)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshStarState(state, showTitle);
			break;
		case PageLabel.Failure:
		case PageLabel.VictoryBuddyPlay:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateStatistics(PageLabel page, List<VecFloat2> listStatistics)
	{
		switch (page)
		{
		case PageLabel.Victory:
			page_victory.RefreshStatistics(listStatistics);
			break;
		case PageLabel.VictoryBuddyPlay:
			page_victoryBuddyPlay.RefreshStatistics(listStatistics);
			break;
		case PageLabel.Failure:
		case PageLabel.FailureBuddyPlay:
			break;
		}
	}

	private void CallBack_UpdateModel(PageLabel page, int modelId, GameData_CharacterAwaken awakeData)
	{
		if (page != PageLabel.Victory)
		{
			_ = 1;
		}
	}

	private void CallBack_UpdateConsum(PageLabel page, VecInt2 consum)
	{
		if (page != PageLabel.Victory)
		{
			_ = 1;
		}
		else
		{
			page_victory.RefreshConsum(consum);
		}
	}

	private void CallBack_UpdateButtonState(PageLabel page, bool canQuit, bool canNext, bool canRetry)
	{
		if (page != PageLabel.Victory)
		{
			_ = 1;
		}
		else
		{
			page_victory.RefreshRightButton(canQuit, canNext, canRetry);
		}
	}
}

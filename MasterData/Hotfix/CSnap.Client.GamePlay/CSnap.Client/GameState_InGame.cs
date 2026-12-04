#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[GameState(6)]
public class GameState_InGame : GameState
{
	private IStateStateProcessor _inGameUIProcessor;

	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGame Start");
		LocalizationManager.Instance.Startup();
		while (!MonoSingleton<UIViewManager>.Instance.IsWorldValid)
		{
			yield return null;
		}
		uint num = additional.idMS;
		if (num == 0)
		{
			num = (InGamePVEUIProcessor.idMS = DSConnectionBlackBoard.GameMapId);
		}
		_inGameUIProcessor = CreateProcessor((EGameMode)LevelUtils.GetModeIdByIdMS(num));
		_inGameUIProcessor.StartStateProcess(num);
		Signals.Get<InGameAllPanelOpenSignal>().Dispatch();
		MonoSingleton<UIViewManager>.Instance.GetWorld();
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGame End");
		_inGameUIProcessor.EndStateProcess();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame();
		yield return new WaitForEndOfFrame();
	}

	public static IStateStateProcessor CreateProcessor(EGameMode mode)
	{
		switch (mode)
		{
		case EGameMode.GM_PVE_Tower:
			return new InGamePVE_Tower_UIProcessor();
		case EGameMode.GM_PVENewGuide:
		case EGameMode.GM_NewGuide:
			return new InGameNewGuideUIProcessor();
		case EGameMode.GM_FiringRange:
			return new InGameFiringRangeUProcessor();
		case EGameMode.GM_PVE_POI:
			return new InGamePVE_POI_UIProcessor();
		case EGameMode.GM_PVE_LITE:
			return new InGamePVE_Lite_UIProcessor();
		case EGameMode.GM_TDM:
		case EGameMode.GM_TDMGuide1:
		case EGameMode.GM_TDMGuide2:
		case EGameMode.GM_TDMGuide3:
			return new InGameTeamMathUIProcessor();
		case EGameMode.GM_GR:
			return new InGameGoldRushUIProcessor();
		case EGameMode.GM_ARAM:
		case EGameMode.GM_ARAM_GUIDE1:
		case EGameMode.GM_ARAM_Rank:
			return new InGameARAMUIProcessor();
		case EGameMode.GM_Payload:
			return new InGamePayloadUIProcessor();
		case EGameMode.GM_Occupy:
		case EGameMode.GM_OccupyMultiRound:
			return new InGameOccupyUIProcessor();
		case EGameMode.GM_Editor3C:
			return new InGameEditor3CUIProcessor();
		case EGameMode.GM_ND:
			return new InGamePVPUIProcessor();
		default:
			Log.Error($"[IStateStateProcessor] mode not UIProcessor. mode:{mode}");
			return new InGamePVPUIProcessor();
		}
	}
}

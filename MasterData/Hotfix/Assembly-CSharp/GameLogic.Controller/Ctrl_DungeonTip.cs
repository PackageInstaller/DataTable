using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_DungeonTip : UIController<EmptyModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StageTip_ShowTriggerTip>(CallBack_TriggerTip);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StageTip_ShowTriggerTip>(CallBack_TriggerTip);
	}

	private void CallBack_TriggerTip(int type, Vector3 position, int fontSize, string text, float duration)
	{
		switch (type)
		{
		case 0:
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_StageTip_PlayMiddleShortAnim>()?.Invoke("UI_BattleBegins_Appear", 0f);
			Singleton<SignalManager>.Get().Find<Signal_Flush_StageTip_PlayMiddleShortAnim>()?.Invoke("UI_BattleBegins_Disappear", 1.2f);
			DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
			if (manualCombater != null && manualCombater.BindChar != null && manualCombater.BindChar.OwnerBuddy != null)
			{
				GLMisc.PlayCharacterVoice(manualCombater.BindChar.OwnerBuddy.ID, CharacterVoiceType.BattleStart);
			}
			break;
		}
		case 1:
		{
			string effectName = ((!Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp()) ? "Effect_UI_bosslaixi" : "Effect_UI_bosslaixi_HoldUp");
			Singleton<SignalManager>.Get().Find<Signal_Flush_StageTip_PlayMiddleShortEffect>()?.Invoke(effectName, 0f);
			break;
		}
		case 2:
			Singleton<SignalManager>.Get().Find<Signal_Flush_StageTip_ShowBattleTip>()?.Invoke(text, position, fontSize, "UI_BattleTip_Show", 0f);
			Singleton<SignalManager>.Get().Find<Signal_Flush_StageTip_ShowBattleTip>()?.Invoke(text, position, fontSize, "UI_BattleTip_Hide", duration);
			break;
		}
	}
}

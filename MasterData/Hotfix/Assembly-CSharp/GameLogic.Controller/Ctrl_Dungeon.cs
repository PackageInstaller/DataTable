using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Dungeon : UIController<DungeonModel>
{
	private float _restTime;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__DungeonRestTime>(CallBack_UpdateRestTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__DungeonRestTimeWarning>(CallBack_RestTimeWarning);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__AutoCombatSwitch>(CallBack_SwitchAutoBattle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial__controlChange>(CallBack_EnableAuto);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__UseHandLock>(CallBack_SwitchUseHandLock);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__DungeonRestTime>(CallBack_UpdateRestTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__DungeonRestTimeWarning>(CallBack_RestTimeWarning);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__AutoCombatSwitch>(CallBack_SwitchAutoBattle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial__controlChange>(CallBack_EnableAuto);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__UseHandLock>(CallBack_SwitchUseHandLock);
	}

	public void RP_EnterLevelRecord()
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(1);
		MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(data?.ID ?? 0, EnumDungeonType.Main);
	}

	public void RP_QuitLevel()
	{
		if (!UI_Dungeon.Disabled && MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && !MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsRecordStopped)
		{
			CommonUI.OpenPauseUI();
		}
	}

	public void RP_OpenUILevelEntrance()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrance });
	}

	public void RP_RequestDungeonData()
	{
		Model.AutoBattleTutorial = false;
		FlushData_RefreshAutoCombat();
		FlushData_StartTimer();
		FlushData_ActiveForceLock();
	}

	public void RP_StopLevelTimer()
	{
		DungeonModel bindModel = GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_Play__KillCombatTimer>()?.Invoke(bindModel.LevelClockID, Clock.ClockType.Level);
	}

	public void RP_AutoCombat()
	{
		if (Model.AutoBattleTutorial)
		{
			DCombatSetting dCombatSetting = Singleton<DCombatSetting>.Get();
			dCombatSetting.ToggleAidedBattle(!dCombatSetting.InAidedBattle, isInit: false);
			Singleton<SignalManager>.Get().Find<Signal_Input__KeyRelease>()?.Invoke(0, 210);
			return;
		}
		int canAssist = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.canAssist;
		if (!Singleton<SystemOpenManager>.Get().CheckAutoBattleOpen())
		{
			CommonUI.ShowFloatText(Singleton<SystemOpenManager>.Get().GetCloseNotifyText(EnumSystemOpen.AutoBattle));
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ActiveLockTips>()?.Invoke(active: true);
		}
		else if (canAssist == 0)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_AutoBattle_Enable"));
		}
		else
		{
			DCombatSetting dCombatSetting2 = Singleton<DCombatSetting>.Get();
			dCombatSetting2.ToggleAidedBattle(!dCombatSetting2.InAidedBattle, isInit: false);
			Singleton<SignalManager>.Get().Find<Signal_Input__KeyRelease>()?.Invoke(0, 210);
		}
	}

	public void RP_ClosePopEntrance()
	{
		GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonNode_MainLine_SelectChange>()?.Invoke(new DungeonData(null, isLock: false, null), -1);
	}

	public void RP_ForceLock()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ForceLockTarget>()?.Invoke(isLongPress: false);
	}

	public void RP_LongPressForceLock()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ForceLockTarget>()?.Invoke(isLongPress: true);
	}

	private void CallBack_EnableAuto(int key, bool enabled)
	{
		if (key == 210 && !Singleton<SystemOpenManager>.Get().CheckAutoBattleOpen())
		{
			Model.AutoBattleTutorial = enabled;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_UnlockAutoCombat>()?.Invoke(canAssist: true, enabled);
		}
	}

	private void CallBack_UpdateRestTime(float restTime)
	{
		_restTime = 0f;
		if (_restTime != restTime)
		{
			_restTime = restTime;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_UpdateTime>()?.Invoke(restTime);
		}
	}

	private void CallBack_RestTimeWarning(float restTime)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			"UI_Dungeon_RestTime",
			restTime.ToString()
		});
	}

	private void CallBack_SwitchAutoBattle(bool enabled, bool isInit)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ActivateAutoCombat>()?.Invoke(enabled, isInit);
	}

	private void CallBack_SwitchUseHandLock(bool isUse)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ActiveForceLock>()?.Invoke(isUse);
	}

	private void FlushData_RefreshAutoCombat()
	{
		int canAssist = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.canAssist;
		bool flag = Singleton<SystemOpenManager>.Get().CheckAutoBattleOpen();
		bool flag2 = (canAssist == 1) & flag;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_UnlockAutoCombat>()?.Invoke(canAssist == 1, flag);
		Singleton<DCombatSetting>.Get().EnableAidedBattle(flag2, isInit: true);
	}

	private void FlushData_StartTimer()
	{
		float num = ((float?)Model.DungeonData?.timeStandard) ?? 0f;
		num = ((num > 0f) ? (num - GLMisc.GetFrameTime()) : (-1f));
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_UpdateTime>()?.Invoke(num);
	}

	private void FlushData_ActiveForceLock()
	{
		bool useHandLock = Singleton<GameSettingManager>.Get().UseHandLock;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ActiveForceLock>()?.Invoke(useHandLock);
	}
}

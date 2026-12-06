using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;

public class DCombatSetting : IDisposable
{
	private BATTSET _dataCache;

	private bool _pauseAidedBattle;

	private bool _enableAidedBattle;

	private FIRSTOPEN _dataFirstOpen;

	private bool InAidedBattleCache
	{
		get
		{
			if (_dataCache != null)
			{
				return _dataCache.aided_battle == 1;
			}
			return false;
		}
	}

	public bool InAidedBattle
	{
		get
		{
			if (InAidedBattleCache && !_pauseAidedBattle)
			{
				return _enableAidedBattle;
			}
			return false;
		}
	}

	public bool PromptAidedBattle => _dataCache.prompt_aided_battle == 0;

	public void Dispose()
	{
	}

	public void Init()
	{
		List<BATTSET> list = Singleton<PlayerDataCacheManager>.Get().Load<BATTSET>();
		_dataCache = ((list.Count == 0) ? new BATTSET() : list.get_Item(0));
		_pauseAidedBattle = false;
		List<FIRSTOPEN> list2 = Singleton<PlayerDataCacheManager>.Get().Load<FIRSTOPEN>();
		_dataFirstOpen = ((list2.Count == 0) ? new FIRSTOPEN() : list2.get_Item(0));
	}

	public void Term()
	{
		if (_dataCache != null)
		{
			Singleton<PlayerDataCacheManager>.Get().Save(_dataCache);
		}
	}

	public void EnableAidedBattle(bool enabled, bool isInit)
	{
		_enableAidedBattle = enabled;
		Singleton<SignalManager>.Get()?.Find<Signal_Dungeon__AutoCombatSwitch>()?.Invoke(InAidedBattle, isInit);
	}

	public void PauseAidedBattle(bool pause)
	{
		_pauseAidedBattle = pause;
	}

	public void ToggleAidedBattle(bool toggle, bool isInit)
	{
		bool inAidedBattleCache = InAidedBattleCache;
		_dataCache.aided_battle = (toggle ? 1 : 0);
		EnableAidedBattle(toggle, isInit);
		if (inAidedBattleCache == InAidedBattleCache || InAidedBattleCache)
		{
			return;
		}
		Character target = Singleton<CharacterManager>.Get().Target;
		if (!(target != null))
		{
			return;
		}
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
		if (combater != null)
		{
			combater.ClearBuffOfAlias(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_AISUPPORT_DODGEBUFFALIAS));
			if (combater.CurState is DCombaterStateMove)
			{
				combater.RequestStop();
			}
		}
	}

	public void TogglePromptAidedBattle(bool toggle)
	{
		_dataCache.prompt_aided_battle = ((!toggle) ? 1 : 0);
	}
}

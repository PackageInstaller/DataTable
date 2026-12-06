using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;

public class ScenarioMainMgr : WorldMgrBase
{
	private Dungeon _dungeon;

	protected override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playStart>(Callback_ScenarioStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(Callback_ScenarioEnd);
	}

	protected override void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playStart>(Callback_ScenarioStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playEnd>(Callback_ScenarioEnd);
		_dungeon = null;
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_dungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
		if (_dungeon != null)
		{
			Singleton<ScenarioManager>.Get().PlayScenario(_dungeon.ScenarioName);
			return;
		}
		MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: false, () =>
		{
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
		});
	}

	private void Callback_ScenarioStart(string scenarioName)
	{
		if (_dungeon != null && _dungeon.ScenarioName == scenarioName && !string.IsNullOrEmpty(scenarioName))
		{
			_dungeon.PlayScenario();
		}
	}

	private void Callback_ScenarioEnd(string scenarioName)
	{
		if (_dungeon != null && _dungeon.DungeonContext != null && !string.IsNullOrEmpty(_dungeon.ScenarioName) && !(_dungeon.ScenarioName != scenarioName) && _dungeon.IsPlaying)
		{
			_dungeon.StopScenario();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_CommonEndDungeon>()?.Invoke(skipLoading: false, null, isWin: true);
		}
	}
}

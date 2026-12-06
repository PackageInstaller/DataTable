using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public abstract class Dungeon
{
	protected string _scenarioName = string.Empty;

	protected bool _isPlaying;

	protected DungeonContext _nowDungeonContext;

	protected int _dungeonId;

	protected GameData_Dungeon _data;

	public EnumDungeonState State { get; set; }

	public string ScenarioName => _scenarioName;

	public bool IsPlaying => _isPlaying;

	public DungeonContext DungeonContext => _nowDungeonContext;

	public int ID => _dungeonId;

	public GameData_Dungeon Data => _data;

	public virtual void Init(int dungeonId)
	{
		_dungeonId = dungeonId;
		_data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
		State = EnumDungeonState.Inited;
	}

	public void PlayScenario()
	{
		_isPlaying = true;
	}

	public void StopScenario()
	{
		_scenarioName = string.Empty;
		_isPlaying = false;
	}

	public void EnterDungeon(Action success, Action fail)
	{
		if (CheckEnter())
		{
			EnterProcess(success, fail);
		}
	}

	public virtual void EndDungeon(Action success, Action fail)
	{
		State = EnumDungeonState.End;
		if (_nowDungeonContext == null)
		{
			Debug.LogError("LevelContext null");
		}
	}

	public void QuitDungeon(Action finish)
	{
		finish?.Invoke();
		DungeonClear();
	}

	public abstract void DungeonAgain(Action success, Action fail);

	protected abstract bool CheckEnter();

	protected virtual void DungeonClear()
	{
		Singleton<DungeonDataManager>.Get().Target?.Reset();
		if (_nowDungeonContext != null)
		{
			Dispose();
		}
	}

	protected virtual void EnterProcess(Action success, Action fail)
	{
		State = EnumDungeonState.Start;
		Singleton<DataModelManager>.Get().GetModel<DungeonModel>().RefreshDungeon(_data);
	}

	public void Dispose()
	{
		State = EnumDungeonState.Invalid;
		_nowDungeonContext?.Dispose();
	}

	public static bool IsDungeonUnlocked(string in_unlockStr)
	{
		if (!in_unlockStr.IsNullOrEmpty())
		{
			List<List<string>> list = in_unlockStr.ParseCommonMultiStrFromStr_cache();
			for (int i = 0; i < list.Count; i++)
			{
				List<string> list2 = list.get_Item(i);
				if (list2.Count <= 0)
				{
					continue;
				}
				if (list2.get_Item(0) == EnumDungeonUnlockType.PlayerLevel.ToString() && list2.Count == 2)
				{
					MasterPlayer master = Singleton<PlayerManager>.Get().Master;
					if (master != null && master.Level < list2.get_Item(1).ToInt())
					{
						return false;
					}
				}
				else if (list2.get_Item(0) == EnumDungeonUnlockType.DungeonId.ToString() && list2.Count == 2)
				{
					if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(list2.get_Item(1).ToInt()))
					{
						return false;
					}
				}
				else if (list2.get_Item(0) == EnumDungeonUnlockType.BtParam.ToString() && list2.Count == 3 && DataMisc.Param_get(list2.get_Item(1)) != list2.get_Item(2).ToInt())
				{
					return false;
				}
			}
		}
		return true;
	}
}

using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using Framework.State;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

public class DungeonSwitchMgr : MonoBehaviour
{
	private static readonly float DUNGEON_ENTER_PROTECT = 1f;

	private Dungeon _dungeon;

	private Action _firstLevelLoadedCallBack;

	private bool _nextDungeonUnlock;

	private bool _entering;

	private float _timer;

	public Dungeon CurrentDungeon => _dungeon;

	public float DungeonMonsterBonus
	{
		get
		{
			if (_dungeon != null && _dungeon.DungeonContext != null)
			{
				return _dungeon.DungeonContext.DungeonMonsterBonus;
			}
			return 1f;
		}
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneLoadEnd>(Callback_SceneLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_CommonEndDungeon>(CallBack_EndLevelStep);
		_entering = false;
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneLoadEnd>(Callback_SceneLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_CommonEndDungeon>(CallBack_EndLevelStep);
		if (_dungeon != null && _dungeon.DungeonContext != null)
		{
			_dungeon.DungeonContext.Dispose();
			_dungeon = null;
		}
	}

	private void Update()
	{
		if (_dungeon != null && _dungeon.DungeonContext != null)
		{
			_dungeon.DungeonContext.UpdateMe();
		}
		if (_timer > 0f && Time.realtimeSinceStartup - _timer > DUNGEON_ENTER_PROTECT)
		{
			_entering = false;
			_timer = 0f;
		}
	}

	public DungeonContext GetDungeonContext()
	{
		return _dungeon?.DungeonContext;
	}

	public bool GetBeforeNextUnlock()
	{
		return _nextDungeonUnlock;
	}

	public void EnterLevel(int dungeonId, EnumDungeonType dugeonType, Action cbFunc = null, Action cbSuccess = null)
	{
		if (_entering)
		{
			return;
		}
		_entering = true;
		_timer = Time.realtimeSinceStartup;
		if (_dungeon != null)
		{
			_dungeon.Dispose();
		}
		string text = dugeonType.ToString();
		_dungeon = ObjectCache<Dungeon>.Get(text);
		if (_dungeon != null)
		{
			SSReport.ssReportDungeon.ResetEnd();
			_dungeon.Init(dungeonId);
			_dungeon.EnterDungeon(() =>
			{
				cbSuccess?.Invoke();
				_firstLevelLoadedCallBack = cbFunc;
				SSReport.ssReportDungeon.dungeonId = dungeonId;
			}, () =>
			{
				QuitLevel();
			});
		}
	}

	public void EndLevel(bool in_win, Action finish)
	{
		if (Singleton<DCombatEffectManager>.Valid())
		{
			Singleton<DCombatEffectManager>.Get().ClearAllEffect();
		}
		if (_dungeon == null || _dungeon.DungeonContext == null || _dungeon.DungeonContext.DungeonGameData == null || _dungeon.DungeonContext.IsRecordStopped)
		{
			return;
		}
		_dungeon.DungeonContext.StopRecord(in_win);
		_dungeon.EndDungeon(finish, null);
		if (_dungeon.DungeonContext.DungeonGameData.subType == 17)
		{
			if (!Singleton<RotateActivityManager>.Get().IsNowRotateDungeonIsUpper())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndState>()?.Invoke(_dungeon.ID, in_win);
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndState>()?.Invoke(_dungeon.ID, in_win);
		}
	}

	public void QuitLevel(Action quit = null)
	{
		if (_dungeon == null || _dungeon.DungeonContext == null)
		{
			Debug.LogError("Level context is null");
			if (!GLMisc.InCity() && !MonoSingleton<WorldSceneMgr>.Get().IsLoadingWorld())
			{
				MonoSingleton<WorldSceneMgr>.Get().LoadWorld(1);
			}
			quit?.Invoke();
			return;
		}
		if (_dungeon.Data.autoNext == 1 && IsInTutorialDungeon())
		{
			GameData_Dungeon nextDungeon = DataMisc.GetNextDungeon(_dungeon.Data);
			if (nextDungeon != null)
			{
				EnterLevel(nextDungeon.ID, EnumDungeonType.Tutorial);
				return;
			}
			_dungeon.QuitDungeon(() =>
			{
				List<int> tutorialDungeonId = DataMisc.GetTutorialDungeonId();
				if (tutorialDungeonId != null || _dungeon.Data.ID == tutorialDungeonId.get_Item(tutorialDungeonId.Count - 1))
				{
					Singleton<PlayerManager>.Get().Master.StartStaminiaLoopCheck(0f);
					Singleton<StateManager>.Get().PushState<InGameState>();
					Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: false);
				}
				if (!MonoSingleton<WorldSceneMgr>.Get().IsLoadingWorld())
				{
					MonoSingleton<WorldSceneMgr>.Get().LoadWorld(1);
				}
			});
			return;
		}
		_dungeon.QuitDungeon(() =>
		{
			if (!GLMisc.InCity() && !MonoSingleton<WorldSceneMgr>.Get().IsLoadingWorld())
			{
				MonoSingleton<WorldSceneMgr>.Get().LoadWorld(1);
				quit?.Invoke();
			}
		});
	}

	public void LevelAgain()
	{
		if (_dungeon != null)
		{
			EnterLevel(_dungeon.ID, _dungeon.DungeonContext.DungeonType);
		}
		else
		{
			QuitLevel();
		}
	}

	private void CallBack_EndLevelStep(bool skipLoading, Action action, bool isWin)
	{
		if (skipLoading)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(isWin, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_HelperGotoBack>()?.Invoke();
				if (_dungeon.DungeonContext != null && _dungeon.DungeonContext.DungeonResult != null)
				{
					DungeonResult dungeonResult = _dungeon.DungeonContext.DungeonResult;
					if (dungeonResult != null && dungeonResult.firstRewards != null && dungeonResult.firstRewards.Length != 0)
					{
						CommonUI.ShowRewardList(null, new List<ProtoData_Item>(dungeonResult.firstRewards));
					}
				}
			});
			return;
		}
		MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(isWin, () =>
		{
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel(() =>
			{
				action?.Invoke();
			});
		});
	}

	private void Callback_SceneLoadEnd(string in_name)
	{
		_entering = false;
		if (_firstLevelLoadedCallBack != null)
		{
			_firstLevelLoadedCallBack();
			_firstLevelLoadedCallBack = null;
		}
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_entering = false;
		Singleton<DCombatManager>.Get().CombatOver = false;
	}

	public bool IsInTutorialDungeon()
	{
		if (_dungeon != null && _dungeon.DungeonContext != null)
		{
			return _dungeon.DungeonContext.DungeonType == EnumDungeonType.Tutorial;
		}
		return false;
	}
}

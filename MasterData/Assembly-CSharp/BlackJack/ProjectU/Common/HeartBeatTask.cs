using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class HeartBeatTask : Task
{
	private enum E_STATE
	{
		E_INIT,
		E_NORMAL,
		E_STOP
	}

	private float _0024EyA;

	private float _0024fyA;

	private static readonly float _0024FyA = 10f;

	private static readonly float _0024gyA = 30f;

	private static readonly float _0024GyA = 3f;

	private E_STATE _0024hyA;

	private bool _0024HyA;

	public HeartBeatTask()
		: base("HeartBeatTask")
	{
	}

	public void _0024pOb()
	{
		if (_0024hyA != E_STATE.E_NORMAL)
		{
			Debug.Log("[HeartBeat] Start!");
			_0024hyA = E_STATE.E_NORMAL;
		}
		_0024sOb();
	}

	public void _0024POb()
	{
		if (_0024hyA == E_STATE.E_NORMAL)
		{
			Debug.Log("[HeartBeat] Stop!");
			_0024hyA = E_STATE.E_STOP;
		}
		_0024SOb();
	}

	public static float _0024qOb()
	{
		return _0024FyA;
	}

	public static float _0024QOb()
	{
		if (Singleton<ProjectUGameStateMachine>.Instance._0024opb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return _0024gyA;
		}
		return _0024gyA * 5f;
	}

	public static float _0024rOb()
	{
		return _0024GyA;
	}

	public float _0024ROb()
	{
		return Mathf.Min(Time.unscaledDeltaTime, 0.5f);
	}

	protected override void OnTick()
	{
		switch (_0024hyA)
		{
		case E_STATE.E_NORMAL:
			if (_0024EyA > _0024qOb())
			{
				_0024EyA = 0f;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
				{
					projectUPlayerContext.SendClientHeartBeatNtf();
				}
			}
			else
			{
				_0024EyA += _0024ROb();
			}
			if (_0024fyA > _0024QOb())
			{
				Debug.LogWarning("[HeartBeat]OnServerHeartBeatNtf Timeout!");
				_0024VOb();
				_0024fyA = _0024QOb() - _0024rOb();
			}
			else
			{
				_0024fyA += _0024ROb();
			}
			break;
		}
		base.OnTick();
	}

	private void _0024sOb()
	{
		if (_0024HyA)
		{
			return;
		}
		_0024HyA = true;
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return;
		}
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += () =>
		{
			if (_0024hyA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
				_0024hyA = E_STATE.E_STOP;
			}
			if (!_0024UOb() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
			{
				ReloginBySessionUIIntent p = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
				if (UIManager.Instance.StartUITask(p) == null)
				{
					Debug.LogError("StartUITask for ReloginUITask fail");
				}
			}
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += () =>
		{
			if (_0024hyA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerError");
				_0024hyA = E_STATE.E_STOP;
			}
			_0024UOb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerConnected += () =>
		{
			if (_0024hyA == E_STATE.E_STOP)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerConnected");
				_0024hyA = E_STATE.E_NORMAL;
			}
		};
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			Debug.LogWarning("[HeartBeat]Register OnServerHeartBeatNtf");
			projectUPlayerContext.EventOnServerHeartBeatNtf += () =>
			{
				Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
				_0024fyA = 0f;
			};
			_0024fyA = 0f;
		}
	}

	private void _0024SOb()
	{
		if (!_0024HyA)
		{
			return;
		}
		_0024HyA = false;
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return;
		}
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= () =>
		{
			if (_0024hyA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
				_0024hyA = E_STATE.E_STOP;
			}
			if (!_0024UOb() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
			{
				ReloginBySessionUIIntent p = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
				if (UIManager.Instance.StartUITask(p) == null)
				{
					Debug.LogError("StartUITask for ReloginUITask fail");
				}
			}
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= () =>
		{
			if (_0024hyA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerError");
				_0024hyA = E_STATE.E_STOP;
			}
			_0024UOb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerConnected -= () =>
		{
			if (_0024hyA == E_STATE.E_STOP)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerConnected");
				_0024hyA = E_STATE.E_NORMAL;
			}
		};
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			Debug.LogWarning("[HeartBeat]Register OnServerHeartBeatNtf");
			projectUPlayerContext.EventOnServerHeartBeatNtf -= () =>
			{
				Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
				_0024fyA = 0f;
			};
			_0024fyA = 0f;
		}
	}

	private void _0024tOb()
	{
		if (_0024hyA == E_STATE.E_NORMAL)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
			_0024hyA = E_STATE.E_STOP;
		}
		if (!_0024UOb() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
		{
			ReloginBySessionUIIntent p = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
			if (UIManager.Instance.StartUITask(p) == null)
			{
				Debug.LogError("StartUITask for ReloginUITask fail");
			}
		}
	}

	private void _0024TOb()
	{
		if (_0024hyA == E_STATE.E_STOP)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerConnected");
			_0024hyA = E_STATE.E_NORMAL;
		}
	}

	private void _0024uOb()
	{
		if (_0024hyA == E_STATE.E_NORMAL)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerError");
			_0024hyA = E_STATE.E_STOP;
		}
		_0024UOb();
	}

	private bool _0024UOb()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (Singleton<ProjectUGameStateMachine>.Instance._0024opb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return !projectUPlayerContext.CurBattleIsOnline();
		}
		return false;
	}

	private void _0024vOb()
	{
		Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
		_0024fyA = 0f;
	}

	public void _0024VOb()
	{
		if (!_0024UOb() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
		{
			ReloginBySessionUIIntent p = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
			if (UIManager.Instance.StartUITask(p) == null)
			{
				Debug.LogError("StartUITask for ReloginUITask fail");
			}
		}
	}
}

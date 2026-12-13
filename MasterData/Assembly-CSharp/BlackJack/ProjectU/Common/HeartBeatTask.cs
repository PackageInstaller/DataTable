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

	private float _0024jXA;

	private float _0024JXA;

	private static readonly float _0024kXA = 10f;

	private static readonly float _0024KXA = 30f;

	private static readonly float _0024lXA = 3f;

	private E_STATE _0024LXA;

	private bool _0024mXA;

	public HeartBeatTask()
		: base("HeartBeatTask")
	{
	}

	public void _0024job()
	{
		if (_0024LXA != E_STATE.E_NORMAL)
		{
			Debug.Log("[HeartBeat] Start!");
			_0024LXA = E_STATE.E_NORMAL;
		}
		_0024mob();
	}

	public void _0024Job()
	{
		if (_0024LXA == E_STATE.E_NORMAL)
		{
			Debug.Log("[HeartBeat] Stop!");
			_0024LXA = E_STATE.E_STOP;
		}
		_0024Mob();
	}

	public static float _0024kob()
	{
		return _0024kXA;
	}

	public static float _0024Kob()
	{
		if (Singleton<ProjectUGameStateMachine>.Instance._0024GOb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return _0024KXA;
		}
		return _0024KXA * 5f;
	}

	public static float _0024lob()
	{
		return _0024lXA;
	}

	public float _0024Lob()
	{
		return Mathf.Min(Time.unscaledDeltaTime, 0.5f);
	}

	protected override void OnTick()
	{
		switch (_0024LXA)
		{
		case E_STATE.E_NORMAL:
			if (_0024jXA > _0024kob())
			{
				_0024jXA = 0f;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
				{
					projectUPlayerContext.SendClientHeartBeatNtf();
				}
			}
			else
			{
				_0024jXA += _0024Lob();
			}
			if (_0024JXA > _0024Kob())
			{
				Debug.LogWarning("[HeartBeat]OnServerHeartBeatNtf Timeout!");
				_0024Pob();
				_0024JXA = _0024Kob() - _0024lob();
			}
			else
			{
				_0024JXA += _0024Lob();
			}
			break;
		}
		base.OnTick();
	}

	private void _0024mob()
	{
		if (_0024mXA)
		{
			return;
		}
		_0024mXA = true;
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return;
		}
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += () =>
		{
			if (_0024LXA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
				_0024LXA = E_STATE.E_STOP;
			}
			if (!_0024Oob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
			{
				ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
				if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
				{
					Debug.LogError("StartUITask for ReloginUITask fail");
				}
			}
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += () =>
		{
			if (_0024LXA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerError");
				_0024LXA = E_STATE.E_STOP;
			}
			_0024Oob();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerConnected += () =>
		{
			if (_0024LXA == E_STATE.E_STOP)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerConnected");
				_0024LXA = E_STATE.E_NORMAL;
			}
		};
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			Debug.LogWarning("[HeartBeat]Register OnServerHeartBeatNtf");
			projectUPlayerContext.EventOnServerHeartBeatNtf += () =>
			{
				Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
				_0024JXA = 0f;
			};
			_0024JXA = 0f;
		}
	}

	private void _0024Mob()
	{
		if (!_0024mXA)
		{
			return;
		}
		_0024mXA = false;
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return;
		}
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= () =>
		{
			if (_0024LXA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
				_0024LXA = E_STATE.E_STOP;
			}
			if (!_0024Oob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
			{
				ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
				if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
				{
					Debug.LogError("StartUITask for ReloginUITask fail");
				}
			}
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= () =>
		{
			if (_0024LXA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerError");
				_0024LXA = E_STATE.E_STOP;
			}
			_0024Oob();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerConnected -= () =>
		{
			if (_0024LXA == E_STATE.E_STOP)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerConnected");
				_0024LXA = E_STATE.E_NORMAL;
			}
		};
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			Debug.LogWarning("[HeartBeat]Register OnServerHeartBeatNtf");
			projectUPlayerContext.EventOnServerHeartBeatNtf -= () =>
			{
				Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
				_0024JXA = 0f;
			};
			_0024JXA = 0f;
		}
	}

	private void _0024nob()
	{
		if (_0024LXA == E_STATE.E_NORMAL)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
			_0024LXA = E_STATE.E_STOP;
		}
		if (!_0024Oob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
		{
			ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
			if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
			{
				Debug.LogError("StartUITask for ReloginUITask fail");
			}
		}
	}

	private void _0024Nob()
	{
		if (_0024LXA == E_STATE.E_STOP)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerConnected");
			_0024LXA = E_STATE.E_NORMAL;
		}
	}

	private void _0024oob()
	{
		if (_0024LXA == E_STATE.E_NORMAL)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerError");
			_0024LXA = E_STATE.E_STOP;
		}
		_0024Oob();
	}

	private bool _0024Oob()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (Singleton<ProjectUGameStateMachine>.Instance._0024GOb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return !projectUPlayerContext.CurBattleIsOnline();
		}
		return false;
	}

	private void _0024pob()
	{
		Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
		_0024JXA = 0f;
	}

	public void _0024Pob()
	{
		if (!_0024Oob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
		{
			ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
			if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
			{
				Debug.LogError("StartUITask for ReloginUITask fail");
			}
		}
	}
}

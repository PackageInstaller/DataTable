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

	private float _0024sVA;

	private float _0024SVA;

	private static readonly float _0024tVA = 10f;

	private static readonly float _0024TVA = 30f;

	private static readonly float _0024uVA = 3f;

	private E_STATE _0024UVA;

	private bool _0024vVA;

	public HeartBeatTask()
		: base("HeartBeatTask")
	{
	}

	public void _0024Fob()
	{
		if (_0024UVA != E_STATE.E_NORMAL)
		{
			Debug.Log("[HeartBeat] Start!");
			_0024UVA = E_STATE.E_NORMAL;
		}
		_0024Iob();
	}

	public void _0024gob()
	{
		if (_0024UVA == E_STATE.E_NORMAL)
		{
			Debug.Log("[HeartBeat] Stop!");
			_0024UVA = E_STATE.E_STOP;
		}
		_0024job();
	}

	public static float _0024Gob()
	{
		return _0024tVA;
	}

	public static float _0024hob()
	{
		if (Singleton<ProjectUGameStateMachine>.Instance._0024dOb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return _0024TVA;
		}
		return _0024TVA * 5f;
	}

	public static float _0024Hob()
	{
		return _0024uVA;
	}

	public float _0024iob()
	{
		return Mathf.Min(Time.unscaledDeltaTime, 0.5f);
	}

	protected override void OnTick()
	{
		switch (_0024UVA)
		{
		case E_STATE.E_NORMAL:
			if (_0024sVA > _0024Gob())
			{
				_0024sVA = 0f;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
				{
					projectUPlayerContext.SendClientHeartBeatNtf();
				}
			}
			else
			{
				_0024sVA += _0024iob();
			}
			if (_0024SVA > _0024hob())
			{
				Debug.LogWarning("[HeartBeat]OnServerHeartBeatNtf Timeout!");
				_0024mob();
				_0024SVA = _0024hob() - _0024Hob();
			}
			else
			{
				_0024SVA += _0024iob();
			}
			break;
		}
		base.OnTick();
	}

	private void _0024Iob()
	{
		if (_0024vVA)
		{
			return;
		}
		_0024vVA = true;
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return;
		}
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += () =>
		{
			if (_0024UVA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
				_0024UVA = E_STATE.E_STOP;
			}
			if (!_0024lob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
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
			if (_0024UVA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerError");
				_0024UVA = E_STATE.E_STOP;
			}
			_0024lob();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerConnected += () =>
		{
			if (_0024UVA == E_STATE.E_STOP)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerConnected");
				_0024UVA = E_STATE.E_NORMAL;
			}
		};
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			Debug.LogWarning("[HeartBeat]Register OnServerHeartBeatNtf");
			projectUPlayerContext.EventOnServerHeartBeatNtf += () =>
			{
				Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
				_0024SVA = 0f;
			};
			_0024SVA = 0f;
		}
	}

	private void _0024job()
	{
		if (!_0024vVA)
		{
			return;
		}
		_0024vVA = false;
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return;
		}
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= () =>
		{
			if (_0024UVA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
				_0024UVA = E_STATE.E_STOP;
			}
			if (!_0024lob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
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
			if (_0024UVA == E_STATE.E_NORMAL)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerError");
				_0024UVA = E_STATE.E_STOP;
			}
			_0024lob();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerConnected -= () =>
		{
			if (_0024UVA == E_STATE.E_STOP)
			{
				Debug.LogWarning("[HeartBeat]OnGameServerConnected");
				_0024UVA = E_STATE.E_NORMAL;
			}
		};
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			Debug.LogWarning("[HeartBeat]Register OnServerHeartBeatNtf");
			projectUPlayerContext.EventOnServerHeartBeatNtf -= () =>
			{
				Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
				_0024SVA = 0f;
			};
			_0024SVA = 0f;
		}
	}

	private void _0024Job()
	{
		if (_0024UVA == E_STATE.E_NORMAL)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerDisconnected");
			_0024UVA = E_STATE.E_STOP;
		}
		if (!_0024lob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
		{
			ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
			if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
			{
				Debug.LogError("StartUITask for ReloginUITask fail");
			}
		}
	}

	private void _0024kob()
	{
		if (_0024UVA == E_STATE.E_STOP)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerConnected");
			_0024UVA = E_STATE.E_NORMAL;
		}
	}

	private void _0024Kob()
	{
		if (_0024UVA == E_STATE.E_NORMAL)
		{
			Debug.LogWarning("[HeartBeat]OnGameServerError");
			_0024UVA = E_STATE.E_STOP;
		}
		_0024lob();
	}

	private bool _0024lob()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (Singleton<ProjectUGameStateMachine>.Instance._0024dOb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return !projectUPlayerContext.CurBattleIsOnline();
		}
		return false;
	}

	private void _0024Lob()
	{
		Debug.Log("[HeartBeat] OnServerHeartBeatNtf....");
		_0024SVA = 0f;
	}

	public void _0024mob()
	{
		if (!_0024lob() && UIUtility.FindUITaskWithType(typeof(ReloginUITask)) == null)
		{
			ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, null);
			if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
			{
				Debug.LogError("StartUITask for ReloginUITask fail");
			}
		}
	}
}

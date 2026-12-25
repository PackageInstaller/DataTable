using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class VersionCheckTask : Task
{
	private enum E_STATE
	{
		E_INIT,
		E_NORMAL,
		E_STOP
	}

	private float _0024nzA;

	private const float _0024NzA = 60f;

	private E_STATE _0024ozA;

	private bool _0024OzA;

	public VersionCheckTask()
		: base("VersionCheckTask")
	{
	}

	public void _0024pQb()
	{
		if (_0024ozA != E_STATE.E_NORMAL)
		{
			Debug.Log("[VersionCheck] Start!");
			_0024qQb();
			_0024ozA = E_STATE.E_NORMAL;
		}
	}

	public void _0024PQb()
	{
		if (_0024ozA == E_STATE.E_NORMAL)
		{
			Debug.Log("[VersionCheck] Stop!");
			_0024QQb();
			_0024ozA = E_STATE.E_STOP;
		}
	}

	protected override void OnTick()
	{
		switch (_0024ozA)
		{
		case E_STATE.E_NORMAL:
			if (_0024nzA > 60f)
			{
				_0024nzA = 0f;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
				{
					Debug.Log("[VersionCheck] SendVersionSyncReq");
					projectUPlayerContext.SendVersionSyncReq();
				}
			}
			else
			{
				_0024nzA += Time.deltaTime;
			}
			break;
		}
		base.OnTick();
	}

	private void _0024qQb()
	{
		if (_0024OzA)
		{
			return;
		}
		_0024OzA = true;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += () =>
		{
			_0024PQb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += () =>
		{
			_0024PQb();
		};
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnVersionSyncAck += (string p1) =>
		{
			if (!p1.Equals(VersionHelper.GetVersion()))
			{
				Debug.LogWarning("[VersionCheck] Server: " + p1 + "Client: " + VersionHelper.GetVersion());
				CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
			}
		};
	}

	private void _0024QQb()
	{
		if (!_0024OzA)
		{
			return;
		}
		_0024OzA = false;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= () =>
		{
			_0024PQb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= () =>
		{
			_0024PQb();
		};
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnVersionSyncAck -= (string p1) =>
		{
			if (!p1.Equals(VersionHelper.GetVersion()))
			{
				Debug.LogWarning("[VersionCheck] Server: " + p1 + "Client: " + VersionHelper.GetVersion());
				CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
			}
		};
	}

	private void _0024rQb()
	{
		_0024PQb();
	}

	private void _0024RQb()
	{
		_0024PQb();
	}

	private void _0024sQb(string p1)
	{
		if (!p1.Equals(VersionHelper.GetVersion()))
		{
			Debug.LogWarning("[VersionCheck] Server: " + p1 + "Client: " + VersionHelper.GetVersion());
			CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
		}
	}
}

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

	private float _0024YWA;

	private const float _0024zWA = 60f;

	private E_STATE _0024ZWA;

	private bool _0024axA;

	public VersionCheckTask()
		: base("VersionCheckTask")
	{
	}

	public void _0024eqb()
	{
		if (_0024ZWA != E_STATE.E_NORMAL)
		{
			Debug.Log("[VersionCheck] Start!");
			_0024fqb();
			_0024ZWA = E_STATE.E_NORMAL;
		}
	}

	public void _0024Eqb()
	{
		if (_0024ZWA == E_STATE.E_NORMAL)
		{
			Debug.Log("[VersionCheck] Stop!");
			_0024Fqb();
			_0024ZWA = E_STATE.E_STOP;
		}
	}

	protected override void OnTick()
	{
		switch (_0024ZWA)
		{
		case E_STATE.E_NORMAL:
			if (_0024YWA > 60f)
			{
				_0024YWA = 0f;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
				{
					Debug.Log("[VersionCheck] SendVersionSyncReq");
					projectUPlayerContext.SendVersionSyncReq();
				}
			}
			else
			{
				_0024YWA += Time.deltaTime;
			}
			break;
		}
		base.OnTick();
	}

	private void _0024fqb()
	{
		if (_0024axA)
		{
			return;
		}
		_0024axA = true;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += () =>
		{
			_0024Eqb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += () =>
		{
			_0024Eqb();
		};
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnVersionSyncAck += (string text) =>
		{
			if (!text.Equals(VersionHelper.GetVersion()))
			{
				Debug.LogWarning("[VersionCheck] Server: " + text + "Client: " + VersionHelper.GetVersion());
				CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
			}
		};
	}

	private void _0024Fqb()
	{
		if (!_0024axA)
		{
			return;
		}
		_0024axA = false;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= () =>
		{
			_0024Eqb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= () =>
		{
			_0024Eqb();
		};
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnVersionSyncAck -= (string text) =>
		{
			if (!text.Equals(VersionHelper.GetVersion()))
			{
				Debug.LogWarning("[VersionCheck] Server: " + text + "Client: " + VersionHelper.GetVersion());
				CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
			}
		};
	}

	private void _0024gqb()
	{
		_0024Eqb();
	}

	private void _0024Gqb()
	{
		_0024Eqb();
	}

	private void _0024hqb(string _1)
	{
		if (!_1.Equals(VersionHelper.GetVersion()))
		{
			Debug.LogWarning("[VersionCheck] Server: " + _1 + "Client: " + VersionHelper.GetVersion());
			CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
		}
	}
}

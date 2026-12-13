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

	private float _0024PYA;

	private const float _0024qYA = 60f;

	private E_STATE _0024QYA;

	private bool _0024rYA;

	public VersionCheckTask()
		: base("VersionCheckTask")
	{
	}

	public void _0024Hqb()
	{
		if (_0024QYA != E_STATE.E_NORMAL)
		{
			Debug.Log("[VersionCheck] Start!");
			_0024Iqb();
			_0024QYA = E_STATE.E_NORMAL;
		}
	}

	public void _0024iqb()
	{
		if (_0024QYA == E_STATE.E_NORMAL)
		{
			Debug.Log("[VersionCheck] Stop!");
			_0024jqb();
			_0024QYA = E_STATE.E_STOP;
		}
	}

	protected override void OnTick()
	{
		switch (_0024QYA)
		{
		case E_STATE.E_NORMAL:
			if (_0024PYA > 60f)
			{
				_0024PYA = 0f;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
				{
					Debug.Log("[VersionCheck] SendVersionSyncReq");
					projectUPlayerContext.SendVersionSyncReq();
				}
			}
			else
			{
				_0024PYA += Time.deltaTime;
			}
			break;
		}
		base.OnTick();
	}

	private void _0024Iqb()
	{
		if (_0024rYA)
		{
			return;
		}
		_0024rYA = true;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += () =>
		{
			_0024iqb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError += () =>
		{
			_0024iqb();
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

	private void _0024jqb()
	{
		if (!_0024rYA)
		{
			return;
		}
		_0024rYA = false;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= () =>
		{
			_0024iqb();
		};
		GameManager.Instance.PlayerContext.EventOnGameServerNetworkError -= () =>
		{
			_0024iqb();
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

	private void _0024Jqb()
	{
		_0024iqb();
	}

	private void _0024kqb()
	{
		_0024iqb();
	}

	private void _0024Kqb(string _1)
	{
		if (!_1.Equals(VersionHelper.GetVersion()))
		{
			Debug.LogWarning("[VersionCheck] Server: " + _1 + "Client: " + VersionHelper.GetVersion());
			CommonUtility.ShowErrorCodeMessageBox(-24, Application.Quit);
		}
	}
}

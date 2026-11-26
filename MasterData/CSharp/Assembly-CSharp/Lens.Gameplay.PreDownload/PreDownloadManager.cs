using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.PreDownload;

public class PreDownloadManager : Singleton<PreDownloadManager>
{
	private bool m_isEnding;

	private MainChannel m_netChannel;

	public StatePreDownloadMachine m_stateMachine { get; private set; }

	public PreDownloadData preDownloadData { get; private set; }

	private bool hasActiveMobileDownload
	{
		get
		{
			if (m_stateMachine != null)
			{
				return AppConfigManager.IsMobilePlatform;
			}
			return false;
		}
	}

	public override void Initialize(Options options = null)
	{
		UnregisterConnectionEvents();
		OnStopDownload();
		preDownloadData = new PreDownloadData();
		m_netChannel = NetManager.GetChannel(NetChannel.Main) as MainChannel;
		m_netChannel?.RegisterGameConnectEvent(EGameConnectStatus.Reconnecting, OnConnectionInterrupted);
		m_netChannel?.RegisterGameConnectEvent(EGameConnectStatus.StartReconnect, OnConnectionInterrupted);
		m_netChannel?.RegisterGameConnectEvent(EGameConnectStatus.None, OnConnectionInterrupted);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		OnStopDownload();
	}

	public override void Dispose()
	{
		UnregisterConnectionEvents();
		OnExitState();
		preDownloadData = null;
	}

	private void UnregisterConnectionEvents()
	{
		m_netChannel?.UnregisterGameConnectEvent(EGameConnectStatus.Reconnecting, OnConnectionInterrupted);
		m_netChannel?.UnregisterGameConnectEvent(EGameConnectStatus.StartReconnect, OnConnectionInterrupted);
		m_netChannel?.UnregisterGameConnectEvent(EGameConnectStatus.None, OnConnectionInterrupted);
		m_netChannel = null;
	}

	private void InitStateMachine()
	{
		m_stateMachine = new StatePreDownloadMachine();
		m_stateMachine.AddState<StateCheckPreDownload>(EStateType.PreDownloadCheck);
		m_stateMachine.AddState<StateStartPreDownload>(EStateType.PreDownloadStart);
		m_stateMachine.AddState<StateEndPreDownload>(EStateType.PreDownloadEnd);
		m_stateMachine.AddState<StateOpenPreDownload>(EStateType.PreDownloadOpen);
		m_stateMachine.AddState<StateDonePreDownload>(EStateType.PreDownloadDone);
		m_stateMachine.SetPreDownloadValue(preDownloadData);
	}

	public void StartPreDownload()
	{
		if (!m_isEnding && m_stateMachine == null && preDownloadData != null && !NetManager.IsReconnecting)
		{
			InitStateMachine();
			m_stateMachine.ChangeState(EStateType.PreDownloadCheck);
		}
	}

	public void OnExitState()
	{
		if (m_isEnding)
		{
			return;
		}
		m_isEnding = true;
		StatePreDownloadMachine stateMachine = m_stateMachine;
		m_stateMachine = null;
		try
		{
			stateMachine?.Destroy();
		}
		finally
		{
			try
			{
				preDownloadData?.OnClear();
			}
			finally
			{
				m_isEnding = false;
			}
		}
	}

	private void OnConnectionInterrupted(EGameConnectStatus status, VarList args)
	{
		if (hasActiveMobileDownload)
		{
			if (status == EGameConnectStatus.None)
			{
				ExitGame();
			}
			else
			{
				OnStopDownload();
			}
		}
	}

	public void OnStopDownload()
	{
		m_stateMachine?.RequestEnd();
	}

	public long GetCurPreDownloadBytes()
	{
		if (preDownloadData == null)
		{
			return 0L;
		}
		return preDownloadData._currentDownloadedBytes;
	}

	public long GetPreDownloadSize()
	{
		if (preDownloadData == null)
		{
			return 0L;
		}
		return preDownloadData._totalSize;
	}

	public void SetPreDownloadEndAction(Action downloadCompleted)
	{
		if (preDownloadData != null && preDownloadData._downloadCompleted == null)
		{
			preDownloadData._downloadCompleted = downloadCompleted;
		}
	}

	public bool GetHasPreDownloadRed()
	{
		if (preDownloadData == null)
		{
			return false;
		}
		if (!preDownloadData._hasPreDownload)
		{
			preDownloadData.InitResHotUpdateVersion();
		}
		if (string.IsNullOrEmpty(preDownloadData._hasPreDownloadRed))
		{
			return false;
		}
		return PlayerPrefsUtility.GetInt(preDownloadData._hasPreDownloadRed) != 1;
	}

	public void OnClearPreDownloadRed()
	{
		if (preDownloadData != null && !string.IsNullOrEmpty(preDownloadData._hasPreDownloadRed))
		{
			PlayerPrefsUtility.SetInt(preDownloadData._hasPreDownloadRed, 1);
		}
	}

	public bool IsPreDownloadCompleted()
	{
		if (preDownloadData == null)
		{
			return false;
		}
		if (!preDownloadData._hasPreDownload)
		{
			preDownloadData.InitResHotUpdateVersion();
		}
		if (string.IsNullOrEmpty(preDownloadData._hasPreDownloadCompleted))
		{
			return false;
		}
		return PlayerPrefsUtility.GetBool(preDownloadData._hasPreDownloadCompleted);
	}

	public bool GetHasPreDownload()
	{
		if (preDownloadData == null)
		{
			return false;
		}
		if (!preDownloadData._hasPreDownload)
		{
			preDownloadData.InitResHotUpdateVersion();
		}
		if (preDownloadData._hasPreDownload)
		{
			return GetHasPreDownloadUnlock();
		}
		return false;
	}

	public bool GetHasPreDownloadUnlock()
	{
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(3007);
	}
}

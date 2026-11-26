using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Login;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Core.Net;

public sealed class ReconnectPlugin : ReconnectPluginBase
{
	private readonly int m_ReconnectTipLimit;

	private int m_ReconnectTipCount;

	private MainChannel m_MainChannel;

	private bool m_ShowMask;

	public ReconnectPlugin(int reconnectTipLimit)
	{
		m_ReconnectTipLimit = reconnectTipLimit;
	}

	public override void Initialize(IChannel channel)
	{
		base.Initialize(channel);
		m_MainChannel = Channel as MainChannel;
		if (m_MainChannel == null)
		{
			MJLog.LogError("ReconnectPlugin need MainChannel");
		}
	}

	public override void OnConnectBreak()
	{
		if (m_MainChannel.GameConnectStatus == EGameConnectStatus.None)
		{
			if (!LoginManager.ShouldSuppressBanNetTip)
			{
				m_MainChannel.DisposeSocket();
				LoadingAdapter.SetLoadingUIVisible(visible: false);
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.closeCallback = BackToLogin;
				pageCommonTipParams.cancelCallback = BackToLogin;
				pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_connect_fail_title");
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_connect_fail_text");
				pageCommonTipParams.hideCancel = true;
				pageCommonTipParams.hideConfirm = true;
				NetManager.NetCommonTip(pageCommonTipParams);
			}
		}
		else
		{
			base.OnConnectBreak();
		}
	}

	protected override void ToReconnect()
	{
		if (!m_Reconnecting)
		{
			m_MainChannel.SetGameConnectStatus(EGameConnectStatus.Reconnecting);
			ShowReconnectMask("socket reconnecting");
			base.ToReconnect();
		}
	}

	protected override void OnReconnectSuccess()
	{
		m_Reconnecting = false;
		if (NetManager.EnableKcp)
		{
			LoginManager.ReqKcpReconnectLogin(m_MainChannel.NtfSeq);
		}
		else
		{
			LoginManager.ReqEnterGame(reconnect: true, m_MainChannel.NtfSeq);
		}
	}

	public void OnEnterGame(int errorCode, bool fullData, uint seqNo)
	{
		m_CurCount = 0;
		if (errorCode == 0)
		{
			m_ReconnectTipCount = 0;
			HideReconnectMask("enter game reconnected");
			if (fullData)
			{
				m_MainChannel.ClearClientCache(clearAll: false);
				WorldAdapter.ShowFlyMsg("ui_data_update", isWordsKey: true);
				m_MainChannel.SetGameConnectStatus(EGameConnectStatus.FullReconnected);
			}
			else
			{
				m_MainChannel.SetGameConnectStatus(EGameConnectStatus.SimpleReconnected);
			}
			m_MainChannel.SetGameConnectStatus(EGameConnectStatus.InGame);
			m_MainChannel.ResendMsg(seqNo);
		}
		else if (errorCode != ClientProtocal.ClientCallBackErrorCode)
		{
			m_MainChannel.SetGameConnectStatus(EGameConnectStatus.ReconnectFailure);
			HideReconnectMask("enter game reconnect failure");
			m_MainChannel.Disconnect();
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.closeCallback = BackToLogin;
			pageCommonTipParams.cancelCallback = BackToLogin;
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_reconnect_fail");
			pageCommonTipParams.txtContent = TDErrorCodeTable.GetErrorCodeName(errorCode);
			pageCommonTipParams.hideCancel = true;
			pageCommonTipParams.hideConfirm = true;
			NetManager.NetCommonTip(pageCommonTipParams);
		}
	}

	public override void BeforeDisposeSocket()
	{
		base.BeforeDisposeSocket();
		m_ReconnectTipCount = 0;
		HideReconnectMask("ReconnectPlugin.BeforeDisposeSocket");
	}

	public override void Dispose()
	{
		base.Dispose();
		m_ReconnectTipCount = 0;
		HideReconnectMask("ReconnectPlugin.Dispose");
	}

	protected override void OnReconnectFailure()
	{
		base.OnReconnectFailure();
		HideReconnectMask("socket reconnectFailure");
		Channel.Disconnect();
		m_MainChannel.SetGameConnectStatus(EGameConnectStatus.ReconnectFailure);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.closeCallback = (pageCommonTipParams.cancelCallback = BackToLogin);
		if (m_ReconnectTipLimit > 0 && m_ReconnectTipCount >= m_ReconnectTipLimit)
		{
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_reconnect_fail");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_fail_mainmenu");
			pageCommonTipParams.hideCancel = true;
			pageCommonTipParams.hideConfirm = true;
		}
		else
		{
			m_ReconnectTipCount++;
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_dropped_title");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_dropped_text");
			pageCommonTipParams.confirmCallback = ToReconnect;
		}
		NetManager.NetCommonTip(pageCommonTipParams);
	}

	private void ShowReconnectMask(string log)
	{
		if (!m_ShowMask)
		{
			NetManager.ShowNetMask(log);
			m_ShowMask = true;
		}
	}

	private void HideReconnectMask(string log)
	{
		if (m_ShowMask)
		{
			NetManager.HideNetMask(log);
			m_ShowMask = false;
		}
	}

	private void BackToLogin()
	{
		NetManager.BackToLogin();
	}
}

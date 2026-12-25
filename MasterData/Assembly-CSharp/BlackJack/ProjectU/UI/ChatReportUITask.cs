using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ChatReportUITask(string p1) : UITask(p1)
{
	private ChatReportUIController m_mainCtrl;

	private string m_playerUserId;

	private static string PlayerUserIdKey = "PlayerUserIdKey";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ChatReportUILayer",
			m_layerResPath = ConstDefine.m_chatReportUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ChatReportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChatReportUIController"),
			m_ctrlName = "ChatReportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ChatReportUITask StartUITask(string p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ChatReportUITask).Name);
		uIIntentCustom.SetParam(PlayerUserIdKey, p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ChatReportUITask result))
		{
			Debug.LogError("start ChatReportUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_playerUserId = ((UIIntentCustom)p1).GetClassParam<string>(PlayerUserIdKey);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_playerUserId = ((UIIntentCustom)p1).GetClassParam<string>(PlayerUserIdKey);
		return base.OnResume(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ChatReportUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfimButtonClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateInfo();
		m_mainCtrl.ShowOrHidePanel(p1: true);
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.ShowOrHidePanel(p1: false);
		Pause();
	}

	private void OnConfimButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.GetComplaintReason(out var p2, out var p3);
		int p4;
		if (p2 == -1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ComplaintReasonIsNullTip);
		}
		else if (!m_playerContext.GamePlayer._0024oVd(out p4))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ComplaintSendFrequentlyTip);
		}
		else if (!LocalConfig.Instance.CanChatComplaint(m_playerUserId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyComplaintPlayerTip);
		}
		else
		{
			SendChatReportReq(p2, p3);
		}
	}

	private void SendChatReportReq(int p1, string p2)
	{
		SendChatReportReqNetTask sendChatReportReqNetTask = new SendChatReportReqNetTask(m_playerUserId, p1, p2);
		sendChatReportReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendChatReportReqNetTask sendChatReportReqNetTask2))
			{
				Debug.LogError("SendChatReportReqNetTask == null");
			}
			else if (sendChatReportReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendChatReportReqNetTask.IsNetworkError");
			}
			else if (sendChatReportReqNetTask2.Result == 0)
			{
				LocalConfig.Instance.AddChatComplaint(sendChatReportReqNetTask2.UserId);
				m_mainCtrl.ShowOrHidePanel(p1: false);
				Pause();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ComplaintSendSuccessTip);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(sendChatReportReqNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
		};
		sendChatReportReqNetTask.Start();
	}
}

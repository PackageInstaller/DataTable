using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ChatReportUITask(string _1) : UITask(_1)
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

	public static ChatReportUITask StartUITask(string _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ChatReportUITask).Name);
		uIIntentCustom.SetParam(PlayerUserIdKey, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ChatReportUITask result))
		{
			Debug.LogError("start ChatReportUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_playerUserId = ((UIIntentCustom)_1).GetClassParam<string>(PlayerUserIdKey);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		m_playerUserId = ((UIIntentCustom)_1).GetClassParam<string>(PlayerUserIdKey);
		return base.OnResume(_1, _1);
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
		m_mainCtrl.ShowOrHidePanel(_1: true);
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.ShowOrHidePanel(_1: false);
		Pause();
	}

	private void OnConfimButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.GetComplaintReason(out var _2, out var _3);
		int _4;
		if (_2 == -1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ComplaintReasonIsNullTip);
		}
		else if (!m_playerContext.GamePlayer._0024mUd(out _4))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ComplaintSendFrequentlyTip);
		}
		else if (!LocalConfig.Instance.CanChatComplaint(m_playerUserId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyComplaintPlayerTip);
		}
		else
		{
			SendChatReportReq(_2, _3);
		}
	}

	private void SendChatReportReq(int _1, string _1)
	{
		SendChatReportReqNetTask sendChatReportReqNetTask = new SendChatReportReqNetTask(m_playerUserId, _1, _1);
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
				m_mainCtrl.ShowOrHidePanel(_1: false);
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

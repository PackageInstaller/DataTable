using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPlayerAccusation : UIBaseWindow
{
	protected class UIB_UIPlayerAccusation
	{
		public ExButton btnSure { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExInputField inputContent { get; protected set; }

		public GameObject toggle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnSure", out var value);
			btnSure = value;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value2);
			btnClose = value2;
			__binding.TryGetVariableValue<ExInputField>("inputContent", out var value3);
			inputContent = value3;
			__binding.TryGetVariableValue<GameObject>("toggle", out var value4);
			toggle = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPlayerAccusation",
		parentPath = "UIChat",
		layer = EUILayer.Pop
	};

	private List<string> reportReasonList = APIUIChat.GetReportReason();

	private List<string> checkReportReasonList = new List<string>();

	private ListScrollAdapter<UIN_CommonToggle> reasonList;

	private SChatPOD _currentChatPod;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPlayerAccusation ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPlayerAccusation();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		reasonList = InitListScroll<UIN_CommonToggle>(ui.toggle, OnReasonChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_PlayerAccusation uD_PlayerAccusation)
		{
			_currentChatPod = uD_PlayerAccusation.ChatPod;
		}
		reasonList.RefillCells(reportReasonList.Count);
	}

	protected override void OnHide()
	{
		_currentChatPod = null;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.btnSure.onClick.AddListener(OnClickReport);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnReasonChanged(UIN_CommonToggle cell, int index)
	{
		cell.Show(index, reportReasonList.get_Item(index));
		cell.SetCallOnValChanged(OnValueChanged);
	}

	private void OnValueChanged(int index, bool isOn)
	{
		if (isOn)
		{
			checkReportReasonList.Add(reportReasonList.get_Item(index));
		}
		else
		{
			checkReportReasonList.Remove(reportReasonList.get_Item(index));
		}
	}

	private string GetReportReasonStr()
	{
		string text = "";
		if (checkReportReasonList.Count > 0)
		{
			text = checkReportReasonList.get_Item(0);
			for (int i = 1; i < checkReportReasonList.Count; i++)
			{
				text = text + "|" + checkReportReasonList.get_Item(i);
			}
		}
		return text;
	}

	private async UniTaskVoid Report()
	{
		if (string.IsNullOrEmpty(ui.inputContent.text.Trim()))
		{
			NoticeModule.ShowNotice(APIUIChat.Notice_Report_Input_Null).Forget();
			return;
		}
		if (string.IsNullOrEmpty(GetReportReasonStr()))
		{
			NoticeModule.ShowNotice(APIUIChat.Notice_Report_Reason_Null).Forget();
			return;
		}
		await ChatModule.NetCore.CS_reportPlayer(_currentChatPod.sender.pid, (int)_currentChatPod.channel, _currentChatPod.content, GetReportReasonStr(), ui.inputContent.text);
		Close();
	}

	private void OnClickReport()
	{
		Report().Forget();
	}

	private void OnClickClose()
	{
		Close();
	}
}

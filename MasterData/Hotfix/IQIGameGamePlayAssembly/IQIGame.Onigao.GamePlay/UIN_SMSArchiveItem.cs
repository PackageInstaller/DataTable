using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSArchiveItem : UIBaseNode
{
	protected class UIB_UIN_SMSArchiveItem
	{
		public ExText text_Name { get; protected set; }

		public GameObject watching { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Name", out var value);
			text_Name = value;
			__binding.TryGetVariableValue<GameObject>("watching", out var value2);
			watching = value2;
		}
	}

	protected UIB_UIN_SMSArchiveItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSArchiveItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ui.watching.SetActive(value: false);
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(int smsId, bool isWatching)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
		ui.text_Name.text = cfgSMS.Name;
		ui.watching.SetActive(isWatching);
	}
}

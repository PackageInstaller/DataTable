using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSMailItem : UIBaseNode
{
	protected class UIB_UIN_SMSMailItem
	{
		public ExText text_Name { get; protected set; }

		public ExButton mould { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Name", out var value);
			text_Name = value;
			__binding.TryGetVariableValue<ExButton>("mould", out var value2);
			mould = value2;
		}
	}

	private int _smsId;

	private Action<int> _onClick;

	protected UIB_UIN_SMSMailItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSMailItem();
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
	}

	protected override void AddUGUIListener()
	{
		ui.mould.onClick.AddListener(OnClickItem);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(int smsId, Action<int> onClick)
	{
		_smsId = smsId;
		_onClick = onClick;
		CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
		ui.text_Name.text = cfgSMS.Name;
	}

	private void OnClickItem()
	{
		_onClick?.Invoke(_smsId);
	}
}

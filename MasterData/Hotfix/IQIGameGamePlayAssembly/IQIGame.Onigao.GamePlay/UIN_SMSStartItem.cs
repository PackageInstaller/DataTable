using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSStartItem : UIBaseNode
{
	protected class UIB_UIN_SMSStartItem
	{
		public ExButton mould { get; protected set; }

		public ExText text_World { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("mould", out var value);
			mould = value;
			__binding.TryGetVariableValue<ExText>("text_World", out var value2);
			text_World = value2;
		}
	}

	private int _index;

	private Action<int> _onClick;

	protected UIB_UIN_SMSStartItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSStartItem();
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
		ui.mould.onClick.AddListener(OnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(int smsId, int index, Action<int> onClick)
	{
		CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
		if (cfgSMS != null)
		{
			ui.text_World.text = cfgSMS.Name;
			_index = index;
			_onClick = onClick;
			Show();
		}
	}

	private void OnClick()
	{
		_onClick?.Invoke(_index);
	}
}

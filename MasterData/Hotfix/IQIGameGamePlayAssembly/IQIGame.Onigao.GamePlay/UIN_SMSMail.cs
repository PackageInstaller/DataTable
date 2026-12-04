using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSMail : UIBaseNode
{
	protected class UIB_UIN_SMSMail
	{
		public ExButtonBack button_Close { get; protected set; }

		public ExLoopVerticalScrollRect mailList { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("mailList", out var value2);
			mailList = value2;
		}
	}

	private List<int> _smsSpecialList;

	private LoopScrollAdapter<UIN_SMSMailItem> _mailScrollAdapter;

	protected UIB_UIN_SMSMail ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSMail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_mailScrollAdapter = InitLoopScroll<UIN_SMSMailItem>(ui.mailList, OnSmsSpecialItemChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickClose()
	{
		Hide();
	}

	private void PlaySms(int smsId)
	{
		MsgDispatcher.Broadcast(MsgEventType.SmsStartSpecial, smsId);
		Hide();
	}

	private void OnSmsSpecialItemChanged(UIN_SMSMailItem mailItem, int index)
	{
		mailItem.SetData(_smsSpecialList.get_Item(index), PlaySms);
	}

	public void ShowView(int npcId)
	{
		Show();
		_smsSpecialList = Singleton<SMSModule>.Instance.GetSpecialSmsList(npcId);
		_mailScrollAdapter.RefillCells(_smsSpecialList.Count);
	}
}

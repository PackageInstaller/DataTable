using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MailCell : UIBaseNode
{
	protected class UIB_UIN_MailCell
	{
		public GameObject unread { get; protected set; }

		public ExText unreadTitle { get; protected set; }

		public ExText unreadSend { get; protected set; }

		public ExText unreadTime { get; protected set; }

		public GameObject readed { get; protected set; }

		public ExText readedTitle { get; protected set; }

		public ExText readedTime { get; protected set; }

		public ExText readedSend { get; protected set; }

		public GameObject mark { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("unread", out var value);
			unread = value;
			__binding.TryGetVariableValue<ExText>("unreadTitle", out var value2);
			unreadTitle = value2;
			__binding.TryGetVariableValue<ExText>("unreadSend", out var value3);
			unreadSend = value3;
			__binding.TryGetVariableValue<ExText>("unreadTime", out var value4);
			unreadTime = value4;
			__binding.TryGetVariableValue<GameObject>("readed", out var value5);
			readed = value5;
			__binding.TryGetVariableValue<ExText>("readedTitle", out var value6);
			readedTitle = value6;
			__binding.TryGetVariableValue<ExText>("readedTime", out var value7);
			readedTime = value7;
			__binding.TryGetVariableValue<ExText>("readedSend", out var value8);
			readedSend = value8;
			__binding.TryGetVariableValue<GameObject>("mark", out var value9);
			mark = value9;
		}
	}

	protected UIB_UIN_MailCell ui { get; set; }

	public MailSimplePOD mailSimplePOD { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MailCell();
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

	protected override void OnDispose()
	{
		mailSimplePOD = null;
	}

	public void Show(MailSimplePOD data)
	{
		Show();
		mailSimplePOD = data;
		CfgMail cfgMail = TableCenter.mail.Get(mailSimplePOD.cid);
		ui.readed.SetActive(mailSimplePOD.isRead);
		ui.unread.SetActive(!mailSimplePOD.isRead);
		ui.mark.SetActive(mailSimplePOD.canGetItem);
		string text = string.Format(cfgMail.Sender, mailSimplePOD.sender);
		string text2 = string.Format(cfgMail.Title, mailSimplePOD.title);
		string text3 = ((mailSimplePOD.expireTime == 0L) ? string.Empty : string.Format(APIUIMail.ExpireTimeStr, APICommon.MillisSecondsToDH(Singleton<GameServerModule>.Instance.GetDiffTime(mailSimplePOD.expireTime))));
		if (!mailSimplePOD.isRead)
		{
			ui.unreadSend.text = text;
			ui.unreadTitle.text = text2;
			ui.unreadTime.text = text3;
		}
		ui.readedSend.text = text;
		ui.readedTitle.text = text2;
		ui.readedTime.text = text3;
	}
}

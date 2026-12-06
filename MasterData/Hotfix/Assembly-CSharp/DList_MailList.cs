using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class DList_MailList : DynamicListBase
{
	public UIScrollView uiScroll;

	private List<ProtoData_Mail_BaseInfo> mailData;

	private List<UIComponent_mail> mailList = new List<UIComponent_mail>();

	private Dictionary<int, int> _idOrder = new Dictionary<int, int>();

	private Ctrl_Mail _ctrlMail;

	public override void InitList()
	{
		mailData = Singleton<MailManager>.Get().GetData;
		mailData.Sort(comparision2);
		InitList(mailData.Count);
		uiScroll.onDragFinished = () =>
		{
			if (!uiScroll.shouldMoveVertically)
			{
				uiScroll.ResetPosition();
			}
		};
	}

	public void DoUpdate()
	{
		if (Time.frameCount % 30 != 0 || mailList.Count < 1)
		{
			return;
		}
		for (int i = 0; i < mailList.Count; i++)
		{
			if ((float)(IndexOf(mailList.get_Item(i)) + 1) * rowSpace < transform.localPosition.y && mailList.get_Item(i).IsOpen)
			{
				mailList.get_Item(i).DoClick();
			}
		}
		long timestamp = Misc.GetTimestamp();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAIL_EX_TIME) * 24 * 3600;
		for (int j = 0; j < mailList.Count; j++)
		{
			if (timestamp - mailList.get_Item(j)._baseinfo.created_at / 1000 > num)
			{
				if (!_ctrlMail.IsExpired(mailList.get_Item(j)._baseinfo.id))
				{
					mailList.get_Item(j).SetRemainDay(expired: true);
					_ctrlMail.Expired(mailList.get_Item(j)._baseinfo.id);
				}
			}
			else
			{
				mailList.get_Item(j).SetRemainDay();
			}
		}
	}

	public void RefreshList()
	{
		mailList.Clear();
		foreach (UIComponent_mail mail in mailList)
		{
			if (mail.IsOpen)
			{
				mail.Close();
			}
		}
		mailData = Singleton<MailManager>.Get().GetData;
		mailData.Sort(comparision2);
		ResetList();
	}

	public void RefreshAfterReceiveAll()
	{
		mailData = Singleton<MailManager>.Get().GetData;
		foreach (ProtoData_Mail_BaseInfo mailDatum in mailData)
		{
			foreach (UIComponent_mail mail in mailList)
			{
				if (mail._baseinfo.id == mailDatum.id)
				{
					mail._baseinfo.status = mailDatum.status;
					mail.RefreshReceiveBg();
				}
			}
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			gameObject.name = "UIComponent_Mail_" + (startData + i) + "(Clone)";
			UIComponent_mail uIComponent_mail = gameObject.GetComponent<UIComponent_mail>();
			if (uIComponent_mail == null)
			{
				uIComponent_mail = gameObject.AddComponent<UIComponent_mail>();
			}
			ProtoData_Mail_BaseInfo protoData_Mail_BaseInfo = null;
			int num = startData + i;
			if (num >= 0 && num < mailData.Count)
			{
				protoData_Mail_BaseInfo = mailData.get_Item(num);
			}
			if (protoData_Mail_BaseInfo != null)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_mail.Init(protoData_Mail_BaseInfo);
				foreach (UIComponent_mail mail in mailList)
				{
					if (mail._baseinfo.id == protoData_Mail_BaseInfo.id)
					{
						mailList.Remove(mail);
						break;
					}
				}
				mailList.Add(uIComponent_mail);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
		SetMailAnchor();
	}

	public int IndexOf(UIComponent_mail mail)
	{
		ProtoData_Mail_BaseInfo baseinfo = mail._baseinfo;
		for (int i = 0; i < mailData.Count; i++)
		{
			if (baseinfo == mailData.get_Item(i))
			{
				return i;
			}
		}
		return 0;
	}

	public void SetMailAnchor()
	{
		mailList.Sort(comparision1);
		ClearMailAnchor();
		for (int i = 1; i < mailList.Count; i++)
		{
		}
	}

	public void ClearMailAnchor()
	{
		for (int i = 0; i < mailList.Count; i++)
		{
		}
	}

	private int comparision1(UIComponent_mail a, UIComponent_mail b)
	{
		return -a.transform.position.y.CompareTo(b.transform.position.y);
	}

	private int comparision2(ProtoData_Mail_BaseInfo a, ProtoData_Mail_BaseInfo b)
	{
		if (a.status < b.status)
		{
			return -1;
		}
		if (a.status == b.status)
		{
			if (a.created_at > b.created_at)
			{
				return -1;
			}
			if (a.created_at < b.created_at)
			{
				return 1;
			}
			return 0;
		}
		return 1;
	}
}

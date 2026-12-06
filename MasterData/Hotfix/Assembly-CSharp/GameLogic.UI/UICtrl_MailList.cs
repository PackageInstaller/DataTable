using System.Collections;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_MailList : MonoBehaviour
{
	private static readonly int _NUMBER_PER_LINE = 1;

	private static readonly int _START_X = 0;

	private static readonly int _START_Y = 0;

	private static readonly int _STEP_X = 222;

	private static readonly int _STEP_Y = -246;

	public UIPanel uiPanel;

	public UIScrollView uiScroll;

	public Transform uiTrans_addTo;

	public UI2DSprite uiSprite_MultipleLine;

	public Transform GarbageHeap;

	private List<UIComponent_mail> _listComponent = new List<UIComponent_mail>();

	private Dictionary<int, int> _mailId_Index = new Dictionary<int, int>();

	private Ctrl_Mail _ctrlMail;

	public void RefreshData(List<ProtoData_Mail_BaseInfo> mailData)
	{
		ClearComponent();
		_ctrlMail = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Mail>();
		if (mailData.Count < 9)
		{
			GLMisc.SetActive(uiSprite_MultipleLine, in_enable: false);
		}
		StartCoroutine(updateUI(mailData));
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public int IndexOf(UIComponent_mail mail)
	{
		return _mailId_Index.get_Item(mail._baseinfo.id);
	}

	public void RefreshAfterReceiveAll()
	{
		foreach (ProtoData_Mail_BaseInfo getDatum in Singleton<MailManager>.Get().GetData)
		{
			foreach (UIComponent_mail item in _listComponent)
			{
				if (item._baseinfo.id == getDatum.id)
				{
					item._baseinfo.status = getDatum.status;
					item.RefreshReceiveBg();
					item.RefreshMailRed();
				}
			}
		}
	}

	public void RefreshList()
	{
		List<ProtoData_Mail_BaseInfo> getData = Singleton<MailManager>.Get().GetData;
		uiScroll.ResetPosition();
		RefreshData(getData);
	}

	public void RefreshMailData(ProtoData_Mail_BaseInfo mailbase)
	{
		foreach (UIComponent_mail item in _listComponent)
		{
			if (item._baseinfo.id == mailbase.id)
			{
				item.Init(mailbase);
			}
		}
	}

	private void resetMapIndex()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			refreshMap(_listComponent.get_Item(i).MailID, i);
		}
	}

	public void ClearAnchor(UIWidget widget)
	{
		widget.topAnchor.target = null;
		widget.bottomAnchor.target = null;
		widget.leftAnchor.target = null;
		widget.rightAnchor.target = null;
	}

	public void SetMailAnchor(int index = -1)
	{
	}

	private void refreshMap(int key, int val)
	{
		if (_mailId_Index.ContainsKey(key))
		{
			_mailId_Index.set_Item(key, val);
		}
		else
		{
			_mailId_Index.Add(key, val);
		}
	}

	private IEnumerator updateUI(List<ProtoData_Mail_BaseInfo> mailData)
	{
		if (mailData == null)
		{
			yield break;
		}
		ClearComponent();
		_mailId_Index.Clear();
		mailData.Sort(comparision);
		_ = uiPanel.depth;
		for (int i = 0; i < mailData.Count; i++)
		{
			createComponent(mailData.get_Item(i));
			refreshMap(mailData.get_Item(i).id, i);
			calculateLocation(i);
			if (i >= 1)
			{
				SetMailAnchor(i);
			}
			if (i > 10)
			{
				yield return new WaitForSeconds(0.03f);
			}
		}
	}

	private void createComponent(ProtoData_Mail_BaseInfo baseInfo)
	{
		if (baseInfo != null)
		{
			UIComponent_mail uIComponent = GLMisc.GetUIComponent<UIComponent_mail>(Name_UIComponent.UIComponent_mail, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_mail + "_" + _listComponent.Count + "(" + baseInfo.id + ")";
				uIComponent.Init(baseInfo);
				_listComponent.Add(uIComponent);
			}
		}
	}

	private void calculateLocation(int index)
	{
		Vector3 zero = Vector3.zero;
		zero.y = index * _STEP_Y;
		if (_listComponent.get_Item(index).transform.localPosition != zero)
		{
			_listComponent.get_Item(index).transform.localPosition = zero;
		}
	}

	private void repositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = _START_X + i % _NUMBER_PER_LINE * _STEP_X;
			zero.y = _START_Y + i / _NUMBER_PER_LINE * _STEP_Y;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
		SetMailAnchor();
	}

	private int comparision(ProtoData_Mail_BaseInfo a, ProtoData_Mail_BaseInfo b)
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

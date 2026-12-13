using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LoginAnnouncementUIController : UIControllerBase
{
	public class LoginAnnouncement
	{
		public string Title { get; set; }

		public string Name { get; set; }

		public string Content { get; set; }

		public int Day { get; set; }

		public int Month { get; set; }

		public LoginAnnouncement(string _1, string _1, string _1, int _1, int _1)
		{
			Title = _1;
			Content = _1;
			Day = _1;
			Month = _1;
			Name = _1;
		}
	}

	private List<LoginAnnouncement> mAnnouncementList = new List<LoginAnnouncement>();

	private List<LoginAnnouncementItemUIController> mAnnouncementItemList = new List<LoginAnnouncementItemUIController>();

	private int miCurrentDetailActivity;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_root;

	[AutoBind("./Detail/InfoGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_announceListScrollRect;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform mSystemRoot;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text mSystemDescText;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text mSystemTitleText;

	[AutoBind("./Detail/InfoGroup/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_announceListContent;

	[AutoBind("./Detail/InfoGroup/ListScrollView/Viewport/Content/AnnouncementItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_announceListContentItem;

	public event Action<UIControllerBase> EventOnCloseButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
	}

	public void Open()
	{
		Singleton<SDKProxy>.Instance.Event(21);
		m_root.SetToUIStateExtra("Show");
	}

	public void SetAnnouncement(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.LogError("announceText is null.");
			return;
		}
		mAnnouncementList.Clear();
		ParseData(_1);
		UpdateUI();
	}

	private void UpdateUI()
	{
		mAnnouncementItemList.Clear();
		int num = 0;
		foreach (LoginAnnouncement mAnnouncement in mAnnouncementList)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_announceListContentItem);
			gameObject.transform.SetParent(m_announceListContent.transform, worldPositionStays: false);
			LoginAnnouncementItemUIController orAddComponent = gameObject.GetOrAddComponent<LoginAnnouncementItemUIController>();
			orAddComponent.BindFields();
			orAddComponent.UpdateInfo(num, mAnnouncement);
			orAddComponent.m_announcementUIController = this;
			mAnnouncementItemList.Add(orAddComponent);
			num++;
		}
		if (num > 0)
		{
			mAnnouncementItemList.get_Item(0).GetComponent<ToggleEx>().isOn = true;
			Refresh(0, _1: true);
		}
		m_announceListContentItem.SetActiveSafely(_1: false);
	}

	private void SetDetailNotice(LoginAnnouncement _1)
	{
		mSystemRoot.SetActiveSafely(_1: true);
		mSystemDescText.text = _1.Content;
		mSystemTitleText.text = _1.Title;
	}

	public void ChangeAnnouncementContent(LoginAnnouncementItemUIController _1)
	{
		Refresh(_1);
	}

	private void Refresh(int _1, bool _1 = false)
	{
		Refresh(mAnnouncementItemList.get_Item(_1), _1);
	}

	private void Refresh(LoginAnnouncementItemUIController _1, bool _1 = false)
	{
		if ((miCurrentDetailActivity != _1.miIndex) | _1)
		{
			miCurrentDetailActivity = _1.miIndex;
			SetDetailNotice(_1.mData);
			if (m_announceListScrollRect != null)
			{
				m_announceListScrollRect.verticalNormalizedPosition = 1f;
			}
		}
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		if (EventOnCloseButtonClick != null)
		{
			EventOnCloseButtonClick(_1);
		}
		m_root.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			gameObject.SetActiveSafely(_1: false);
		});
	}

	private void ParseData(string _1)
	{
		foreach (JsonData item in (IEnumerable)JsonMapper.ToObject(_1)["noticelist"])
		{
			string text = item["name"].ToString();
			string text2 = item["title"].ToString();
			item["type"].ToString();
			string text3 = item["context"].ToString();
			int num = ((IJsonWrapper)item["day"]).GetInt();
			int num2 = ((IJsonWrapper)item["month"]).GetInt();
			mAnnouncementList.Add(new LoginAnnouncement(text2, text3, text, num2, num));
		}
	}
}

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

		public LoginAnnouncement(string p1, string p2, string p3, int p4, int p5)
		{
			Title = p1;
			Content = p2;
			Day = p5;
			Month = p4;
			Name = p3;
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

	public void SetAnnouncement(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogError("announceText is null.");
			return;
		}
		mAnnouncementList.Clear();
		ParseData(p1);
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
			Refresh(0, p2: true);
		}
		m_announceListContentItem.SetActiveSafely(p2: false);
	}

	private void SetDetailNotice(LoginAnnouncement p1)
	{
		mSystemRoot.SetActiveSafely(p2: true);
		mSystemDescText.text = p1.Content;
		mSystemTitleText.text = p1.Title;
	}

	public void ChangeAnnouncementContent(LoginAnnouncementItemUIController p1)
	{
		Refresh(p1);
	}

	private void Refresh(int p1, bool p2 = false)
	{
		Refresh(mAnnouncementItemList.get_Item(p1), p2);
	}

	private void Refresh(LoginAnnouncementItemUIController p1, bool p2 = false)
	{
		if ((miCurrentDetailActivity != p1.miIndex) | p2)
		{
			miCurrentDetailActivity = p1.miIndex;
			SetDetailNotice(p1.mData);
			if (m_announceListScrollRect != null)
			{
				m_announceListScrollRect.verticalNormalizedPosition = 1f;
			}
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		if (EventOnCloseButtonClick != null)
		{
			EventOnCloseButtonClick(p1);
		}
		m_root.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
	}

	private void ParseData(string p1)
	{
		foreach (JsonData item in (IEnumerable)JsonMapper.ToObject(p1)["noticelist"])
		{
			string p2 = item["name"].ToString();
			string p3 = item["title"].ToString();
			item["type"].ToString();
			string p4 = item["context"].ToString();
			int p5 = ((IJsonWrapper)item["day"]).GetInt();
			int p6 = ((IJsonWrapper)item["month"]).GetInt();
			mAnnouncementList.Add(new LoginAnnouncement(p3, p4, p2, p6, p5));
		}
	}
}

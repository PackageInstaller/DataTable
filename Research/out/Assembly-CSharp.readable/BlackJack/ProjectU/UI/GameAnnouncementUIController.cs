using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GameAnnouncementUIController : UIControllerBase
{
	public class LoginAnnouncement
	{
		public enum AnnounceType
		{
			Notice = 1,
			Activity,
			None
		}

		public string Title { get; set; }

		public string Name { get; set; }

		public string Content { get; set; }

		public AnnounceType CurrentType { get; set; }

		public int Day { get; set; }

		public int Month { get; set; }

		public LoginAnnouncement(AnnounceType p1, string p2, string p3)
		{
			CurrentType = p1;
			Title = p2;
			Content = p3;
			Day = 28;
			Month = 12;
			Name = "Test";
		}
	}

	public const string LoginNoticeLabel = "UI/Login_ABS/Label_Notice.png";

	public const string LoginActivityLabel = "UI/Login_ABS/Label_Activity.png";

	private Dictionary<LoginAnnouncement.AnnounceType, List<LoginAnnouncement>> mAnnouncementDict = new Dictionary<LoginAnnouncement.AnnounceType, List<LoginAnnouncement>>();

	private Dictionary<LoginAnnouncement.AnnounceType, List<GameAnnouncementItemUIController>> mAnnouncementItemDict = new Dictionary<LoginAnnouncement.AnnounceType, List<GameAnnouncementItemUIController>>();

	private int miCurrentDetailActivity;

	private LoginAnnouncement.AnnounceType meCurrentType = LoginAnnouncement.AnnounceType.Notice;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_root;

	[AutoBind("./Detail/InfoGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./Detail/InfoGroup/TopToggleGroup/ActivityToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx mActivityToggle;

	[AutoBind("./Detail/InfoGroup/TopToggleGroup/SystemToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx mSystemToggle;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Big", AutoBindAttribute.InitState.NotInit, false)]
	private Transform mActivityBigRoot;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Big/Desc", AutoBindAttribute.InitState.NotInit, false)]
	private Text mActivityBigText;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Big/BigBannerImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image mActivityBigImage;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Big/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx mActivityBigButton;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Small", AutoBindAttribute.InitState.NotInit, false)]
	private Transform mActivitySmallRoot;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Small/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text mActivitySmallDescText;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Small/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text mActivitySmallTitleText;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Small/TimeTitelText/TimeValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text mActivitySmallTimeText;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/ActivityGroup/Small/BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image mActivitySmallImage;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform mSystemRoot;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text mSystemDescText;

	[AutoBind("./Detail/InfoGroup/ActivityDetailPanel/SystemGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text mSystemTitleText;

	[AutoBind("./Detail/InfoGroup/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_announceListScrollRect;

	[AutoBind("./Detail/InfoGroup/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_announceListContent;

	[AutoBind("./Detail/InfoGroup/ListScrollView/Viewport/Content/AnnouncementItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_announceListContentItem;

	public event Action<UIControllerBase> EventOnCloseButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		SetToggleValueChangedListener("mSystemToggle", OnToggleSystemTab);
		SetToggleValueChangedListener("mActivityToggle", OnToggleActivityTab);
		mSystemToggle.isOn = true;
	}

	private void OnToggleSystemTab(UIControllerBase p1, bool p2)
	{
		if (ToogleTab(LoginAnnouncement.AnnounceType.Notice, p2))
		{
			Refresh(LoginAnnouncement.AnnounceType.Notice, 0);
			m_announceListScrollRect.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
		}
	}

	private void OnToggleActivityTab(UIControllerBase p1, bool p2)
	{
		if (ToogleTab(LoginAnnouncement.AnnounceType.Activity, p2))
		{
			Refresh(LoginAnnouncement.AnnounceType.Activity, 0);
			m_announceListScrollRect.GetComponent<ScrollRect>().normalizedPosition = Vector2.one;
		}
	}

	private bool ToogleTab(LoginAnnouncement.AnnounceType p1, bool p2)
	{
		if (mAnnouncementItemDict.ContainsKey(p1))
		{
			foreach (GameAnnouncementItemUIController item in mAnnouncementItemDict.get_Item(p1))
			{
				item.SetActiveSafely(p2);
			}
			return true;
		}
		return false;
	}

	public void SetAnnouncement(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogError("announceText is null.");
			return;
		}
		mAnnouncementDict.Clear();
		string[] array = p1.Split(new string[1] { "/,\\" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length % 3 != 0)
		{
			Debug.LogError("announce text segments number is not 3 integer multiple.");
			return;
		}
		for (int i = 0; i < array.Length; i += 3)
		{
			object obj = Enum.Parse(typeof(LoginAnnouncement.AnnounceType), array[i].Trim(), ignoreCase: true);
			if (obj == null)
			{
				Debug.LogError($"Failed to parse {array[i]} to AnnounceType.");
				continue;
			}
			LoginAnnouncement.AnnounceType announceType = (LoginAnnouncement.AnnounceType)obj;
			if (!mAnnouncementDict.ContainsKey(announceType))
			{
				mAnnouncementDict.Add(announceType, new List<LoginAnnouncement>());
			}
			mAnnouncementDict.get_Item(announceType).Add(new LoginAnnouncement(announceType, array[i + 1].Trim(), array[i + 2]));
		}
		UpdateUI();
	}

	private void UpdateUI()
	{
		mAnnouncementItemDict.Clear();
		foreach (LoginAnnouncement.AnnounceType key in mAnnouncementDict.Keys)
		{
			int num = 0;
			foreach (LoginAnnouncement item in mAnnouncementDict.get_Item(key))
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_announceListContentItem);
				gameObject.transform.SetParent(m_announceListContent.transform, worldPositionStays: false);
				GameAnnouncementItemUIController orAddComponent = gameObject.GetOrAddComponent<GameAnnouncementItemUIController>();
				orAddComponent.BindFields();
				orAddComponent.UpdateInfo(key, num, item);
				if (!mAnnouncementItemDict.ContainsKey(key))
				{
					mAnnouncementItemDict.Add(key, new List<GameAnnouncementItemUIController>());
				}
				mAnnouncementItemDict.get_Item(key).Add(orAddComponent);
				num++;
			}
		}
		m_announceListContentItem.SetActiveSafely(p2: false);
	}

	private void SetDetailBig(LoginAnnouncement p1)
	{
		mActivityBigRoot.SetActiveSafely(p2: true);
		mActivitySmallRoot.SetActiveSafely(p2: false);
		mSystemRoot.SetActiveSafely(p2: false);
		mActivityBigText.text = p1.Content;
	}

	private void SetDetailSmall(LoginAnnouncement p1)
	{
		mActivityBigRoot.SetActiveSafely(p2: false);
		mActivitySmallRoot.SetActiveSafely(p2: true);
		mSystemRoot.SetActiveSafely(p2: false);
		mActivitySmallDescText.text = p1.Content;
		mActivitySmallTitleText.text = p1.Title;
	}

	private void SetDetailNotice(LoginAnnouncement p1)
	{
		mActivityBigRoot.SetActiveSafely(p2: false);
		mActivitySmallRoot.SetActiveSafely(p2: false);
		mSystemRoot.SetActiveSafely(p2: true);
		mSystemDescText.text = p1.Content;
		mSystemTitleText.text = p1.Title;
	}

	public void ChangeAnnouncementContent(GameAnnouncementItemUIController p1)
	{
		Refresh(p1);
	}

	private void Refresh(LoginAnnouncement.AnnounceType p1, int p2, bool p3 = false)
	{
		Refresh(mAnnouncementItemDict.get_Item(p1).get_Item(p2), p3);
	}

	private void Refresh(GameAnnouncementItemUIController p1, bool p2 = false)
	{
		if ((meCurrentType != p1.meAnnouncementType) | p2)
		{
			meCurrentType = p1.meAnnouncementType;
			mActivityToggle.isOn = meCurrentType == LoginAnnouncement.AnnounceType.Activity;
			mSystemToggle.isOn = meCurrentType == LoginAnnouncement.AnnounceType.Notice;
			p2 = true;
		}
		if ((miCurrentDetailActivity == p1.miIndex) | p2)
		{
			miCurrentDetailActivity = p1.miIndex;
			if (p1.meType == GameAnnouncementItemUIController.E_TYPE.E_BIG)
			{
				SetDetailBig(p1.mData);
			}
			else if (p1.meType == GameAnnouncementItemUIController.E_TYPE.E_SMALL)
			{
				SetDetailSmall(p1.mData);
			}
			else if (p1.meType == GameAnnouncementItemUIController.E_TYPE.E_NOTICE)
			{
				SetDetailNotice(p1.mData);
			}
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		if (EventOnCloseButtonClick != null)
		{
			EventOnCloseButtonClick(p1);
		}
		gameObject.SetActive(value: false);
	}
}

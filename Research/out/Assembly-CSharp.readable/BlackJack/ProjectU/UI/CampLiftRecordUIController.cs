using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampLiftRecordUIController : UIControllerBase
{
	private GameObjectPool<CampLiftRecordItemUIController> m_recordObjectPool = new GameObjectPool<CampLiftRecordItemUIController>();

	protected ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private ConfigDataPictureAlbumOpenInfo m_albumOpenInfo;

	private List<ConfigDataPictureAlbumOpenInfo> m_unLockInfo = new List<ConfigDataPictureAlbumOpenInfo>();

	private float m_itemWidth;

	private float m_pageWidth;

	[AutoBind("./DetailGroup/Detail/PictureScrollViewPanel/Viewport/Content/PictureItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pictureItem;

	[AutoBind("./DetailGroup/Detail/PictureScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./DetailGroup/Detail/PictureScrollViewPanel/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_viewportObj;

	[AutoBind("./DetailGroup/Detail/PictureScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pictureScrollView;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./DetailGroup/ToggleGroup/PictureToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pictureButton;

	[AutoBind("./DetailGroup/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_toggleGroupRectTransform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./RecordShowPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_recordShowPanel;

	[AutoBind("./RecordShowPanel/BlackUnder", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_blackUnder;

	[AutoBind("./RecordShowPanel/Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shareBackButton;

	[AutoBind("./RecordShowPanel/Detail/PreviousButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_previousButton;

	[AutoBind("./RecordShowPanel/Detail/NextButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_nextButton;

	[AutoBind("./RecordShowPanel/Detail/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shareButton;

	[AutoBind("./RecordShowPanel/Detail/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareButtonState;

	[AutoBind("./RecordShowPanel/Detail/BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bannerImage;

	[AutoBind("./RecordShowPanel/Detail/FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_firstShareReward;

	[AutoBind("./RecordShowPanel/Detail/FirstShareReward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardIconImage;

	[AutoBind("./RecordShowPanel/Detail/FirstShareReward/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNum;

	[AutoBind("./RecordShowPanel/Detail/FirstShareReward/ShareCountGroup/Count", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shareCount;

	public event Action EventOnCloseCb;

	public event Action<ConfigDataPictureAlbumOpenInfo, bool> EventOnItemCb;

	public event Action EventOnCloseShareCb;

	public event Action<ConfigDataPictureAlbumOpenInfo> EventOnShareCb;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(bool p1 = false)
	{
		int num = 0;
		int num2 = 0;
		Dictionary<int, ConfigDataPictureAlbumOpenInfo> allConfigDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo();
		if (m_recordObjectPool.GetList().Count < allConfigDataPictureAlbumOpenInfo.Count)
		{
			m_recordObjectPool.Deactive();
			List<ConfigDataPictureAlbumOpenInfo> list = new List<ConfigDataPictureAlbumOpenInfo>();
			list.AddRange(allConfigDataPictureAlbumOpenInfo.Values);
			list.Sort(FrameListItemCompare);
			foreach (ConfigDataPictureAlbumOpenInfo item in list)
			{
				bool p2 = false;
				CampLiftRecordItemUIController campLiftRecordItemUIController = m_recordObjectPool.Allocate(out p2);
				if (p2)
				{
					campLiftRecordItemUIController.EventOnItemCb += CtrlOnEventOnItemCb;
				}
				campLiftRecordItemUIController.ShowItem(item);
				if (p1 && num == 0)
				{
					num2++;
					string p3 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DIARY_RECORD_ID), item.ID);
					num = ((Singleton<RedPointSystem>.Instance._0024xPb(p3) != 0) ? num2 : 0);
				}
			}
		}
		else
		{
			foreach (CampLiftRecordItemUIController item2 in m_recordObjectPool.GetList())
			{
				item2.ShowItem(item2.PictureAlbumOpenInfo);
				if (p1 && num == 0)
				{
					num2++;
					string p4 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DIARY_RECORD_ID), item2.PictureAlbumOpenInfo.ID);
					num = ((Singleton<RedPointSystem>.Instance._0024xPb(p4) != 0) ? num2 : 0);
				}
			}
		}
		if (p1 && num != 0)
		{
			num--;
			int num3 = num / 9;
			int num4 = num % 9 / 3;
			Canvas.ForceUpdateCanvases();
			float num5 = (float)num3 * m_pageWidth + (float)num4 * m_itemWidth;
			RectTransform component = m_contentObj.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = 0f - num5;
			component.anchoredPosition = anchoredPosition;
		}
		m_recordShowPanel.SetActiveSafely(p2: false);
	}

	public void ShowShareInfo(ConfigDataPictureAlbumOpenInfo p1, bool p2)
	{
		m_albumOpenInfo = p1;
		m_recordShowPanel.SetToUIStateExtra(p2 ? "Change" : "Show");
		m_recordShowPanel.SetActiveSafely(p2: true);
		m_bannerImage.sprite = AssetUtility.GetSprite(p1.ResourcePath);
		SetShareBtnActive(p1: true);
		m_unLockInfo.Clear();
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			ConfigDataPictureAlbumOpenInfo value = item.Value;
			if (m_playerContext.GamePlayer._0024SBD(value.ID) != PictureAlbumState.Lock)
			{
				m_unLockInfo.Add(value);
			}
		}
		UpdatePreAndNextBtn();
		UpdateShareReward();
	}

	private int FrameListItemCompare(ConfigDataPictureAlbumOpenInfo p1, ConfigDataPictureAlbumOpenInfo p2)
	{
		int num = p1.SortID - p2.SortID;
		int result = p2.ID - p1.ID;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	public void UpdatePreAndNextBtn()
	{
		if (m_unLockInfo.Count <= 0)
		{
			m_previousButton.SetActiveSafely(p2: false);
			m_nextButton.SetActiveSafely(p2: false);
			return;
		}
		m_previousButton.SetActiveSafely(p2: true);
		if (m_albumOpenInfo.ID == m_unLockInfo.get_Item(0).ID)
		{
			m_previousButton.SetActiveSafely(p2: false);
		}
		m_nextButton.SetActiveSafely(p2: true);
		if (m_albumOpenInfo.ID == m_unLockInfo.get_Item(m_unLockInfo.Count - 1).ID)
		{
			m_nextButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateShareReward()
	{
		if (CampDiaryUtils.CanShare(m_playerContext.GamePlayer._0024SBD(m_albumOpenInfo.ID)))
		{
			m_firstShareReward.SetActiveSafely(p2: true);
			ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(m_albumOpenInfo.ShareMail);
			if (configDataMailInfo.Attachments.Count > 0)
			{
				ItemInfo itemInfo = configDataMailInfo.Attachments.get_Item(0);
				m_rewardNum.text = itemInfo.Count.ToString();
				UIUtility.SetItemIcon(m_rewardIconImage, itemInfo.ItemId, itemInfo.ItemType);
			}
			m_shareCount.SetTextSafely(GameStaticVar.gamePlayer._0024Lae(m_albumOpenInfo.ID).ToString());
		}
		else
		{
			m_firstShareReward.SetActiveSafely(p2: false);
		}
		m_firstShareReward.SetActiveSafely(p2: false);
	}

	public void SetShareBtnActive(bool p1)
	{
		m_shareBackButton.SetActiveSafely(p1);
		m_previousButton.SetActiveSafely(p1);
		m_nextButton.SetActiveSafely(p1);
		m_shareButton.SetActiveSafely(p1);
		m_firstShareReward.SetActiveSafely(p1);
		if (p1 && m_shareButtonState != null)
		{
			m_shareButtonState.SetToUIStateExtra("baocun");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Canvas.ForceUpdateCanvases();
		RectTransform component = m_pictureItem.gameObject.GetComponent<RectTransform>();
		m_itemWidth = component.rect.width;
		GridLayoutGroup component2 = m_contentObj.GetComponent<GridLayoutGroup>();
		m_itemWidth += component2.spacing.x;
		RectTransform component3 = m_viewportObj.GetComponent<RectTransform>();
		m_pageWidth = component3.rect.width;
		m_recordObjectPool.Setup(m_pictureItem.gameObject, m_contentObj);
		m_pictureItem.SetActiveSafely(p2: false);
		m_backButton.onClick.AddListener(OnBackButtonCb);
		m_shareBackButton.onClick.AddListener(OnShareBackBtnCb);
		m_previousButton.onClick.AddListener(OnPreviousBtnCb);
		m_nextButton.onClick.AddListener(OnNextBtnCb);
		m_shareButton.onClick.AddListener(OnShareBtnCb);
	}

	public void CloseShareInfo()
	{
		m_recordShowPanel.SetActiveSafely(p2: false);
	}

	private void CtrlOnEventOnItemCb(CampLiftRecordItemUIController p1)
	{
		if (EventOnItemCb != null)
		{
			EventOnItemCb(p1.PictureAlbumOpenInfo, arg2: false);
		}
	}

	private void OnPreviousBtnCb()
	{
		int num = m_unLockInfo.IndexOf(m_albumOpenInfo);
		if (num - 1 >= 0)
		{
			ConfigDataPictureAlbumOpenInfo arg = m_unLockInfo.get_Item(num - 1);
			if (EventOnItemCb != null)
			{
				EventOnItemCb(arg, arg2: true);
			}
		}
	}

	private void OnNextBtnCb()
	{
		int num = m_unLockInfo.IndexOf(m_albumOpenInfo);
		if (num + 1 < m_unLockInfo.Count)
		{
			ConfigDataPictureAlbumOpenInfo arg = m_unLockInfo.get_Item(num + 1);
			if (EventOnItemCb != null)
			{
				EventOnItemCb(arg, arg2: true);
			}
		}
	}

	private void OnShareBtnCb()
	{
		if (EventOnShareCb != null)
		{
			EventOnShareCb(m_albumOpenInfo);
		}
	}

	private void OnBackButtonCb()
	{
		if (EventOnCloseCb != null)
		{
			EventOnCloseCb();
		}
	}

	private void OnShareBackBtnCb()
	{
		if (EventOnCloseShareCb != null)
		{
			EventOnCloseShareCb();
		}
	}
}

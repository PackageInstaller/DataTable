using System;
using System.Collections.Generic;
using SystemClipboard;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MailDetailUIController : UIControllerBase
{
	private Mail m_currentMailInfo;

	private GameObjectPoolIns m_attachmentUICtrlPool = new GameObjectPoolIns();

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./InfoGroup/MailInfoBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_norInfoPanel;

	[AutoBind("./InfoGroup/MailInfoBig/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_norInfoTitle;

	[AutoBind("./InfoGroup/MailInfoBig/Read", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_norInfReadImage;

	[AutoBind("./InfoGroup/MailInfoBig/MailInfoScrollViewBig/Viewport/Content/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public TextExpand m_norInfDescText;

	[AutoBind("./InfoGroup/MailInfoBig/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noRewardInfoTimeText;

	[AutoBind("./InfoGroup/MailInfoBig/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_norToToButton;

	[AutoBind("./InfoGroup/MailInfoSmall", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardInfoPanel;

	[AutoBind("./InfoGroup/MailInfoSmall/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardInfoTitle;

	[AutoBind("./InfoGroup/MailInfoSmall/GotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardInfoReadImage;

	[AutoBind("./InfoGroup/MailInfoSmall/RewardGroup/BGImage/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardInfoItemGroup;

	[AutoBind("./InfoGroup/MailInfoSmall/RewardGroup/BGImage/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardInfoItem;

	[AutoBind("./InfoGroup/MailInfoSmall/RewardGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rewardInfoGetBtn;

	[AutoBind("./InfoGroup/MailInfoSmall/MailInfoScrollViewBig/Viewport/Content/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public TextExpand m_rewardInfDescText;

	[AutoBind("./InfoGroup/MailInfoSmall/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardInfoTimeText;

	[AutoBind("./InfoGroup/MailInfoSmall/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rewardGoToButton;

	[AutoBind("./NoMailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noMailPanel;

	[AutoBind("./NoMailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noMailPanelState;

	[AutoBind("./NoMailPanel/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chooseTextGo;

	[AutoBind("./NoMailPanel/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneTextGo;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<Mail> EventOnGetAttachmentButtonClick;

	public event Action<Mail> EventOnGotoButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardInfoGetBtn.onClick.AddListener(OnGetAttachmentButtonClick);
		m_rewardInfDescText.onLinkClick.RemoveAllListeners();
		m_rewardInfDescText.onLinkClick.AddListener(OnContentEmojiLinkTextClick);
		m_norInfDescText.onLinkClick.RemoveAllListeners();
		m_norInfDescText.onLinkClick.AddListener(OnContentEmojiLinkTextClick);
		m_norToToButton.onClick.AddListener(OnGotoButtonCb);
		m_rewardGoToButton.onClick.AddListener(OnGotoButtonCb);
		m_attachmentUICtrlPool.Setup(m_rewardInfoItem, m_rewardInfoItemGroup);
	}

	private void OnContentEmojiLinkTextClick(string p1)
	{
		string[] array = p1.Split(new string[1] { "_|_" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			Debug.LogError($"MailDetailUIController.OnLinktextClick commands count is not 2: {p1}");
		}
		else if (array[0].ToLower() == "openweb")
		{
			Application.OpenURL(array[1]);
		}
		else if (array[0].ToLower() == "copytoclipboard")
		{
			Clipboard.Text = array[1];
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CopyToClipboard);
		}
	}

	public void UpdateMailDetail(Mail p1, bool p2)
	{
		m_currentMailInfo = p1;
		m_norInfoPanel.SetActiveSafely(p2: false);
		m_rewardInfoPanel.SetActiveSafely(p2: false);
		m_noMailPanelState.SetActiveSafely(p2: false);
		if ((m_currentMailInfo != null) & p2)
		{
			m_titleText.SetActiveSafely(p2: true);
			m_titleText.text = p1._0024tId();
			bool flag = p1._0024rJb();
			if (p1._0024SId())
			{
				m_rewardInfoPanel.SetActiveSafely(p2: true);
				m_rewardInfoReadImage.SetActiveSafely(flag);
				ShowAttachmentsUI(p1);
				m_rewardInfoTimeText.text = UIUtility.TimeSpanToString(p1._0024TId(m_playerContext.GetCurrServerTime()));
				if (p1._0024tJb(m_playerContext.GetCurrServerTime()))
				{
					m_rewardInfoTimeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FriendTip1);
				}
				m_rewardInfoGetBtn.SetActiveSafely(!flag);
				m_rewardInfDescText.text = p1._0024UId();
				m_rewardGoToButton.SetActiveSafely(flag && p1._0024wId() != GameFunctionType.GameFunctionType_None);
			}
			else
			{
				m_norInfoPanel.SetActiveSafely(p2: true);
				m_norInfReadImage.SetActiveSafely(p1._0024sJb());
				m_noRewardInfoTimeText.text = UIUtility.TimeSpanToString(p1._0024TId(m_playerContext.GetCurrServerTime()));
				if (p1._0024tJb(m_playerContext.GetCurrServerTime()))
				{
					m_noRewardInfoTimeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FriendTip3);
				}
				m_norInfDescText.text = p1._0024UId();
				m_norToToButton.SetActiveSafely(p1._0024wId() != GameFunctionType.GameFunctionType_None);
			}
			ShowAttachmentsUI(m_currentMailInfo);
		}
		else
		{
			m_titleText.SetActiveSafely(p2: false);
			m_noMailPanelState.SetActiveSafely(p2: true);
			m_noMailPanelState.SetToUIStateExtra(p2 ? "Choose" : "NoMail");
			m_chooseTextGo.SetActive(p2);
			m_noneTextGo.SetActive(!p2);
		}
	}

	private void ShowAttachmentsUI(Mail p1)
	{
		List<ItemInfo> list = p1._0024uId();
		m_attachmentUICtrlPool.Deactive();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = m_attachmentUICtrlPool.Allocate(out var p2);
			CommonItemIconUIController commonItemIconUIController = gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (p2)
			{
				Transform child = gameObject.transform.GetChild(2);
				GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject2);
				gameObject2.transform.SetParent(child.transform, worldPositionStays: false);
				commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject2);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			commonItemIconUIController.SetItemInfo(list.get_Item(i));
		}
		m_attachmentUICtrlPool.DeactiveFrom(list.Count);
	}

	private void OnGetAttachmentButtonClick()
	{
		if (EventOnGetAttachmentButtonClick != null)
		{
			EventOnGetAttachmentButtonClick(m_currentMailInfo);
		}
	}

	private void OnGotoButtonCb()
	{
		if (EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick(m_currentMailInfo);
		}
	}
}

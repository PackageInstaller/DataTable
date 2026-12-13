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

	private void OnContentEmojiLinkTextClick(string _1)
	{
		string[] array = _1.Split(new string[1] { "_|_" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			Debug.LogError($"MailDetailUIController.OnLinktextClick commands count is not 2: {_1}");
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

	public void UpdateMailDetail(Mail _1, bool _1)
	{
		m_currentMailInfo = _1;
		m_norInfoPanel.SetActiveSafely(_1: false);
		m_rewardInfoPanel.SetActiveSafely(_1: false);
		m_noMailPanelState.SetActiveSafely(_1: false);
		if ((m_currentMailInfo != null) & _1)
		{
			m_titleText.SetActiveSafely(_1: true);
			m_titleText.text = _1._0024pdd();
			bool flag = _1._0024Ijb();
			if (_1._0024Odd())
			{
				m_rewardInfoPanel.SetActiveSafely(_1: true);
				m_rewardInfoReadImage.SetActiveSafely(flag);
				ShowAttachmentsUI(_1);
				m_rewardInfoTimeText.text = UIUtility.TimeSpanToString(_1._0024Pdd(m_playerContext.GetCurrServerTime()));
				if (_1._0024Kjb(m_playerContext.GetCurrServerTime()))
				{
					m_rewardInfoTimeText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FriendTip1);
				}
				m_rewardInfoGetBtn.SetActiveSafely(!flag);
				m_rewardInfDescText.text = _1._0024Qdd();
				m_rewardGoToButton.SetActiveSafely(flag && _1._0024sdd() != GameFunctionType.GameFunctionType_None);
			}
			else
			{
				m_norInfoPanel.SetActiveSafely(_1: true);
				m_norInfReadImage.SetActiveSafely(_1._0024Jjb());
				m_noRewardInfoTimeText.text = UIUtility.TimeSpanToString(_1._0024Pdd(m_playerContext.GetCurrServerTime()));
				if (_1._0024Kjb(m_playerContext.GetCurrServerTime()))
				{
					m_noRewardInfoTimeText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FriendTip3);
				}
				m_norInfDescText.text = _1._0024Qdd();
				m_norToToButton.SetActiveSafely(_1._0024sdd() != GameFunctionType.GameFunctionType_None);
			}
			ShowAttachmentsUI(m_currentMailInfo);
		}
		else
		{
			m_titleText.SetActiveSafely(_1: false);
			m_noMailPanelState.SetActiveSafely(_1: true);
			m_noMailPanelState.SetToUIStateExtra(_1 ? "Choose" : "NoMail");
			m_chooseTextGo.SetActive(_1);
			m_noneTextGo.SetActive(!_1);
		}
	}

	private void ShowAttachmentsUI(Mail _1)
	{
		List<ItemInfo> list = _1._0024qdd();
		m_attachmentUICtrlPool.Deactive();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = m_attachmentUICtrlPool.Allocate(out var _2);
			CommonItemIconUIController commonItemIconUIController = gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (_2)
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

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnvelopeSendItemUIController : UIControllerBase
{
	private bool m_isPointDown;

	public UserSummary m_userSummary;

	public int m_askWordId;

	public int m_hasCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clickArea;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./ImageWhite", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageWhite;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charGroup;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./FontGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./FontGroup/FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fontText;

	[AutoBind("./SendButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sendButton;

	[AutoBind("./NameTextGroup/PlayerText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerText;

	[AutoBind("./NameTextGroup/SeverGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_onlineText;

	public event Action<EnvelopeSendItemUIController> OnActionSend;

	public event Action<EnvelopeSendItemUIController> OnActionClick;

	public void ShowItem(UserSummary _1, int _1, int _1)
	{
		m_askWordId = _1;
		m_userSummary = _1;
		m_hasCount = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sendButton.onClick.AddListener(OnSendCb);
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void ShowInternal()
	{
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(m_userSummary.HeadIcon);
		m_charImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
		UIUtility.SetPlayerHead(m_userSummary, m_charImage, m_rarityImage, null);
		m_levelText.text = m_userSummary.Level.ToString();
		m_fontText.text = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(m_askWordId).Word;
		CommonUIStateController component = m_sendButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			bool flag = m_hasCount > 0;
			component.SetToUIStateExtra(flag ? "SendButton" : "Empty");
			m_sendButton.enabled = flag;
		}
		m_playerText.text = m_userSummary.Name;
		string serverNameByUserId = FriendUtils.GetServerNameByUserId(m_userSummary.UserId);
		m_onlineText.text = serverNameByUserId;
	}

	private void OnSendCb()
	{
		if (OnActionSend != null)
		{
			OnActionSend(this);
		}
	}

	private void OnClickCb()
	{
		if (OnActionClick != null)
		{
			OnActionClick(this);
		}
	}
}

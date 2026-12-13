using System;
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

public class FriendSmallItemUIController : UIControllerBase
{
	private string m_userID;

	private UserSummary m_userSummy;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton;

	[AutoBind("./Item/FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_friendOnlineUIStateController;

	[AutoBind("./Item/FrameState/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendOnlineLongText;

	[AutoBind("./Item/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendLevelText;

	[AutoBind("./Item/NameText_1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendNameText;

	[AutoBind("./Item/BGImages/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./Item/NameText_2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendServerText;

	[AutoBind("./Item/CharState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charStateCtrl;

	[AutoBind("./Item/CharState/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charBgImage;

	[AutoBind("./Item/CharState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_friendIconImage;

	[AutoBind("./Item/CharState/CharImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_friendIconGreyImage;

	[AutoBind("./Item/CharState/CharFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_friendHeadFrameTransform;

	[AutoBind("./Item/ButtonState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupUIStateController;

	[AutoBind("./Item/ButtonState/ApplyButton/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_agreeButton;

	[AutoBind("./Item/ButtonState/ApplyButton/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_disagreeButton;

	[AutoBind("./Item/ButtonState/AddImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./Item/ButtonState/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_delectButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<FriendSmallItemUIController> EventOnShowPlayerSimpleInfo;

	public event Action<FriendSmallItemUIController> EventOnAgree;

	public event Action<FriendSmallItemUIController> EventOnDisagree;

	public event Action<FriendSmallItemUIController> EventOnAdd;

	public event Action<bool, FriendSmallItemUIController> EventOnSelectToggleValueChanged;

	public event Action<FriendSmallItemUIController> EventOnChat;

	public event Action<FriendSmallItemUIController> EventOnUnblock;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButton.onClick.AddListener(OnItemButtonClick);
		m_addButton.onClick.AddListener(OnAddButtonClick);
		m_agreeButton.onClick.AddListener(OnAgreeButtonClick);
		m_disagreeButton.onClick.AddListener(OnDisagreeButtonClick);
		m_delectButton.onClick.AddListener(OnUnblockButtonClick);
	}

	public void SetFriendInfo(UserSummary _1, FriendInfoType _1)
	{
		if (_1 == null)
		{
			m_itemCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_itemCtrl.SetToUIStateExtra("Item");
		m_agreeButton.SetActiveSafely(_1: false);
		m_disagreeButton.SetActiveSafely(_1: false);
		m_addButton.SetActiveSafely(_1: false);
		m_friendServerText.SetActiveSafely(_1: true);
		switch (_1)
		{
		case FriendInfoType.FriendApply:
			m_buttonGroupUIStateController.SetToUIStateExtra("Apply");
			break;
		case FriendInfoType.Shield:
			m_buttonGroupUIStateController.SetToUIStateExtra("Delect");
			break;
		case FriendInfoType.AddFriend:
		case FriendInfoType.RecommendFriend:
			m_buttonGroupUIStateController.SetToUIStateExtra("Add");
			break;
		}
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(_1.HeadIcon);
		m_friendIconImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
		m_friendIconGreyImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
		UIUtility.SetPlayerHead(_1, m_friendIconImage, m_charBgImage, m_friendHeadFrameTransform);
		m_friendServerText.text = FriendUtils.GetServerNameByUserId(_1.UserId);
		if (_1.Online)
		{
			m_charStateCtrl.SetToUIStateExtra("Light");
			m_friendOnlineLongText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_FriendOnline);
			m_friendOnlineUIStateController.SetToUIStateExtra("Online");
		}
		else
		{
			m_charStateCtrl.SetToUIStateExtra("Grey");
			m_friendOnlineUIStateController.SetToUIStateExtra("Offline");
			m_friendOnlineLongText.text = UIUtility.TimeSpanToString5(m_playerContext.GetCurrServerTime() - _1.LogoutTime);
		}
		m_userSummy = _1;
		m_userID = _1.UserId;
		m_friendLevelText.text = _1.Level.ToString();
		m_friendNameText.text = _1.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitleId);
	}

	public string GetUserID()
	{
		return m_userID;
	}

	public UserSummary GetUserSummy()
	{
		return m_userSummy;
	}

	public void SetUserSelect(bool _1)
	{
	}

	public PostionType GetSimpleInfoPostionType()
	{
		if ((m_itemButton.transform as RectTransform).position.x < 0f)
		{
			return PostionType.Right;
		}
		return PostionType.Left;
	}

	public Vector3 GetPlayerSimpleInfoPos()
	{
		RectTransform rectTransform = m_itemButton.transform as RectTransform;
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		if (rectTransform.position.x < 0f)
		{
			return rectTransform.position + new Vector3((array[3].x - array[0].x) / 2f, (array[1].y - array[0].y) / 2f, 0f);
		}
		return rectTransform.position + new Vector3((0f - (array[3].x - array[0].x)) / 2f, (array[1].y - array[0].y) / 2f, 0f);
	}

	private void OnItemButtonClick()
	{
		if (EventOnShowPlayerSimpleInfo != null)
		{
			EventOnShowPlayerSimpleInfo(this);
		}
	}

	private void OnUnblockButtonClick()
	{
		if (EventOnUnblock != null)
		{
			EventOnUnblock(this);
		}
	}

	private void OnChatButtonClick()
	{
		if (EventOnChat != null)
		{
			EventOnChat(this);
		}
	}

	private void OnAgreeButtonClick()
	{
		if (EventOnAgree != null)
		{
			EventOnAgree(this);
		}
	}

	private void OnDisagreeButtonClick()
	{
		if (EventOnDisagree != null)
		{
			EventOnDisagree(this);
		}
	}

	private void OnAddButtonClick()
	{
		if (EventOnAdd != null)
		{
			EventOnAdd(this);
		}
	}
}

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

public class FriendBigItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./Item/CharState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charStateCtrl;

	[AutoBind("./Item/CharState/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charBgImage;

	[AutoBind("./Item/CharState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_friendIconImage;

	[AutoBind("./Item/CharState/CharImageGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_friendIconGreyImage;

	[AutoBind("./Item/CharState/CharFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_friendHeadFrameTransform;

	[AutoBind("./Item/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendNameText;

	[AutoBind("./Item/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./Item/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendLevelText;

	[AutoBind("./Item/TextSeverName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendServerText;

	[AutoBind("./Item/FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_friendOnlineUIStateController;

	[AutoBind("./Item/FrameState/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_friendOnlineLongText;

	[AutoBind("./Item/LikeIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_likeIcon;

	[AutoBind("./Item/LikeIcon/TextNumGray", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNumGray;

	[AutoBind("./Item/LikeIcon/TextNumLight", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNumLight;

	[AutoBind("./Item/ChatImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chatButton;

	[AutoBind("./Item/FriendGiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_friendshipPointButton;

	private string m_userID;

	private UserSummary m_userSummy;

	private FriendInfoType m_friendInfoType;

	private FriendshipPointState m_friendshipPointState;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<FriendBigItemUIController> EventOnShowPlayerSimpleInfo;

	public event Action<FriendBigItemUIController> EventOnAdd;

	public event Action<FriendBigItemUIController> EventOnKickFromGroup;

	public event Action<FriendBigItemUIController> EventOnUnblock;

	public event Action<FriendBigItemUIController> EventOnChat;

	public event Action<FriendBigItemUIController> EventOnSendFriendShipPoints;

	public event Action<FriendBigItemUIController> EventOnGetFriendShipPoints;

	public event Action<FriendBigItemUIController> EventOnFriendShipPointsDone;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButton.onClick.AddListener(OnItemButtonClick);
		m_chatButton.onClick.AddListener(OnChatButtonClick);
		m_friendshipPointButton.AddClickListener(OnFriendshipPointButtonClick);
	}

	public void SetFriendInfo(UserSummary _1, FriendInfoType _1, bool _1 = false)
	{
		m_friendInfoType = _1;
		m_friendshipPointState = FriendshipPointState.Finish;
		if (_1 == null)
		{
			m_itemCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_itemCtrl.SetToUIStateExtra("Item");
		m_friendServerText.SetActiveSafely(_1: true);
		m_friendshipPointButton.SetActiveSafely(_1: false);
		switch (_1)
		{
		case FriendInfoType.Friend:
			m_chatButton.SetActiveSafely(_1: true);
			m_friendServerText.SetActiveSafely(_1: false);
			if (FriendUITask.IsFriendshipGivingFunctionOpen())
			{
				SetFriendshipPointButton(_1);
			}
			break;
		case FriendInfoType.Shield:
			m_chatButton.SetActiveSafely(_1: false);
			break;
		case FriendInfoType.AcrossServerFriend:
			m_chatButton.SetActiveSafely(_1: false);
			break;
		case FriendInfoType.Recent:
			m_chatButton.SetActiveSafely(_1: false);
			break;
		}
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(_1.HeadIcon);
		m_friendIconImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
		m_friendIconGreyImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
		UIUtility.SetPlayerHead(_1, m_friendIconImage, m_charBgImage, m_friendHeadFrameTransform);
		string serverNameByUserId = FriendUtils.GetServerNameByUserId(_1.UserId);
		m_friendServerText.text = serverNameByUserId;
		m_likeIcon.SetActiveSafely(_1: false);
		if (_1.Online)
		{
			m_friendIconImage.gameObject.SetActive(value: true);
			m_friendOnlineLongText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_FriendOnline);
			m_charStateCtrl.SetToUIStateExtra("Light");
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

	private void OnAddButtonClick()
	{
		if (EventOnAdd != null)
		{
			EventOnAdd(this);
		}
	}

	private void OnKickButtonClick()
	{
		if (EventOnKickFromGroup != null)
		{
			EventOnKickFromGroup(this);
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

	private void OnFriendshipPointButtonClick()
	{
		if (m_friendInfoType != FriendInfoType.Friend || !FriendUITask.IsFriendshipGivingFunctionOpen())
		{
			return;
		}
		switch (m_friendshipPointState)
		{
		case FriendshipPointState.Finish:
			if (EventOnFriendShipPointsDone != null)
			{
				EventOnFriendShipPointsDone(this);
			}
			break;
		case FriendshipPointState.Send:
			if (EventOnSendFriendShipPoints != null)
			{
				EventOnSendFriendShipPoints(this);
			}
			break;
		case FriendshipPointState.Receive:
			if (EventOnGetFriendShipPoints != null)
			{
				EventOnGetFriendShipPoints(this);
			}
			break;
		}
	}

	private void SetFriendshipPointButton(UserSummary _1)
	{
		string userId = _1.UserId;
		ProjectUPlayerContext projectUPlayerContext = ((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext;
		bool flag = projectUPlayerContext.GamePlayer._0024KuD(userId, out var _2);
		if (!flag && _2 == 4156)
		{
			flag = true;
		}
		int _3;
		if (flag)
		{
			m_friendshipPointState = FriendshipPointState.Receive;
		}
		else if (projectUPlayerContext.GamePlayer._0024JuD(userId, out _3))
		{
			m_friendshipPointState = FriendshipPointState.Send;
		}
		else
		{
			m_friendshipPointState = FriendshipPointState.Finish;
		}
		SetFriendshipPointButtonStyle(m_friendshipPointState);
		m_friendshipPointButton.SetActiveSafely(_1: true);
	}

	private void SetFriendshipPointButtonStyle(FriendshipPointState _1)
	{
		m_friendshipPointButton.interactable = _1 != FriendshipPointState.Finish;
		CommonUIStateController component = m_friendshipPointButton.GetComponent<CommonUIStateController>();
		string text = string.Empty;
		switch (_1)
		{
		case FriendshipPointState.Finish:
			text = "Finish";
			break;
		case FriendshipPointState.Send:
			text = "Give";
			break;
		case FriendshipPointState.Receive:
			text = "Rceive";
			break;
		}
		component.SetToUIStateExtra(text);
	}
}

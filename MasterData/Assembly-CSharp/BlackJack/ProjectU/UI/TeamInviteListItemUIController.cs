using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamInviteListItemUIController : UIControllerBase
{
	[AutoBind("./Item/NameText_1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineStateCtrl;

	[AutoBind("./Item/CharState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_headFrameRoot;

	[AutoBind("./Item/CharState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIconImage;

	[AutoBind("./Item/CharState/CharBg", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headBgImage;

	[AutoBind("./Item/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Item/ButtonState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_btnState;

	[AutoBind("./Item/ButtonState/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_addBtn;

	[AutoBind("./Item/FrameState/FrameImage_Offline/Text_Offline", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_leaveTimeText;

	public Action<TeamInviteListItemUIController> actionOnInviteBtnClicked;

	private TeamFriendContext m_context;

	private bool m_isInvited;

	public TeamFriendContext context => m_context;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addBtn.onClick.AddListener(OnAddBtnClicked);
	}

	public void UpdateView(TeamFriendContext p1)
	{
		m_context = p1;
		m_nameText.text = p1.playerName;
		m_levelText.text = p1.level.ToString();
		RefreshLeaveTime();
		UIUtility.SetPlayerHeadIcon(p1.headIconId, m_headIconImage, m_headBgImage, m_headFrameRoot.transform, !p1.isOnLine, !p1.isHeadFrameSet);
		m_lineStateCtrl.SetToUIStateExtra(p1.isOnLine ? "Online" : "Offline");
	}

	public void SetIncitedState(bool p1)
	{
		m_isInvited = p1;
		if (context.isOnLine)
		{
			m_btnState.SetActiveSafely(p2: true);
			m_btnState.SetToUIStateExtra(p1 ? "Add" : "Delect");
		}
		else
		{
			m_btnState.SetActiveSafely(p2: false);
		}
	}

	private void OnAddBtnClicked()
	{
		if (!m_isInvited && actionOnInviteBtnClicked != null)
		{
			actionOnInviteBtnClicked(this);
		}
	}

	private void RefreshLeaveTime()
	{
		m_leaveTimeText.text = UIUtility.TimeSpanToString5(GameStaticVar.playerContext.GetCurrServerTime() - m_context.logoutTime);
	}
}

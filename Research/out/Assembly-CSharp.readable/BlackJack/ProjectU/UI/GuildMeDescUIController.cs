using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildMeDescUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx CloseBtn;

	[AutoBind("./Detail/PlayerInfo/FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController onlineCtrl;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_head;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarity;

	[AutoBind("./Detail/PlayerInfo/CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrame;

	[AutoBind("./Detail/PlayerInfo/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./Detail/PlayerInfo/NameFrame/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./Detail/Button/LeaveUnion", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leaveBtn;

	[AutoBind("./Detail/Button/Dissolution", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dissolutionBtn;

	public event Action EventOnLeave;

	public event Action EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("CloseBtn", (UIControllerBase p1) =>
		{
			OnCloseBtnClick();
		});
		m_leaveBtn.onClick.AddListener(OnLeaveBtnClick);
		m_dissolutionBtn.onClick.AddListener(OnLeaveBtnClick);
	}

	public void CloseView()
	{
		StateCtrl.SetToUIStateExtra("Close");
	}

	public void ShowInfo()
	{
		StateCtrl.SetToUIStateExtra("Show");
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			GuildMemberInfo myGuildMemberInfo = GuildUIUtil.GetMyGuildMemberInfo();
			bool flag = ((myGuildMemberInfo != null && myGuildMemberInfo.Title == GuildTitle.Chairman) ? true : false);
			onlineCtrl.SetToUIStateExtra("Online");
			UIUtility.SetPlayerHead(null, m_head, m_rarity, m_headFrame, p5: false);
			m_level.text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
			m_name.text = projectUPlayerContext.GamePlayer._0024vjD();
			m_leaveBtn.SetActiveSafely(!flag);
			m_dissolutionBtn.SetActiveSafely(flag);
		}
	}

	private void OnLeaveBtnClick()
	{
		if (EventOnLeave != null)
		{
			EventOnLeave();
		}
	}

	private void OnCloseBtnClick()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}

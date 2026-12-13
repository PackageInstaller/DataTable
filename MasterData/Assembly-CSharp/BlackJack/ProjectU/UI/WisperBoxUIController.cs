using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WisperBoxUIController : UIControllerBase
{
	private bool m_wisperPlayerContentIsShow;

	private List<UserSummary> m_wispers;

	private UserSummary m_currentWisperPlayer;

	private readonly List<WisperPlayerUIController> m_wisperItemList = new List<WisperPlayerUIController>();

	[AutoBind("./WisperPlayer/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_wisperPlayerState;

	[AutoBind("./WisperPlayer/Button", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_wisperButton;

	[AutoBind("./WisperPlayer/ArrowState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buttonUIState;

	[AutoBind("./WisperPlayer/Main/Player/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./WisperPlayer/Main/Player/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./WisperPlayer/Main/Player/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_headFrameDummy;

	[AutoBind("./WisperPlayer/Main/Player/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name1;

	[AutoBind("./WisperPlayer/Main/PlayerName/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name2;

	[AutoBind("./WisperPlayer/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_wisperPlayerRedMask;

	[AutoBind("./WisperPlayerContainer", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_wisperPlayerContainer;

	[AutoBind("./WisperPlayerContainer/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_wisperContainerCloseButton;

	[AutoBind("./WisperPlayerContainer/Container/PlayerList", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_playerParent;

	[AutoBind("./WisperPlayerContainer/WisperPlayerItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_playerPrefab;

	public event Action<UserSummary> EventOnChangePrivateChatPlayer;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_wisperButton", OnWisperBoxOpenButtonClick);
		SetButtonClickListener("m_wisperContainerCloseButton", OnWisperBoxCloseButtonClick);
		SetWisperPlayerContainerActive(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_wispers != null)
		{
			m_wispers.Clear();
			m_wispers = null;
		}
		foreach (WisperPlayerUIController wisperItem in m_wisperItemList)
		{
			wisperItem.Clear();
		}
		m_wisperItemList.Clear();
		m_wisperPlayerContentIsShow = false;
	}

	public void UpdateCurWisperBoxInfo(UserSummary _1, List<UserSummary> _1)
	{
		SetWisperPlayerContainerActive(_1: false);
		m_currentWisperPlayer = _1;
		m_wispers = _1;
		UpdateWisperPlayerState();
		if (m_currentWisperPlayer != null)
		{
			m_name1.text = m_currentWisperPlayer.Name;
			m_name2.text = m_currentWisperPlayer.Name;
			UIUtility.SetPlayerHeadIcon(m_currentWisperPlayer, m_icon, m_rarityImage, m_headFrameDummy);
		}
		UpdateRedPointState(GameStaticVar.playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
	}

	public void ShowOrHideWisperBox(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void UpdateRedPointState(int _1)
	{
		if (m_wisperPlayerRedMask != null)
		{
			m_wisperPlayerRedMask.SetActiveSafely(_1 != 0);
		}
	}

	private void UpdateWisperPlayerState()
	{
		if (m_currentWisperPlayer != null)
		{
			m_wisperPlayerState.SetToUIStateExtra("PlayerName");
		}
		else if (m_wispers.Count != 0)
		{
			m_wisperPlayerState.SetToUIStateExtra("NoPlayer");
		}
		else
		{
			ShowOrHideWisperBox(_1: false);
		}
	}

	private void OnWisperBoxOpenButtonClick(UIControllerBase _1)
	{
		if (m_wisperPlayerContentIsShow)
		{
			SetWisperPlayerContainerActive(_1: false);
		}
		else
		{
			if (m_wispers.Count == 0)
			{
				return;
			}
			if (m_currentWisperPlayer != null)
			{
				m_wisperPlayerState.SetToUIStateExtra("Player");
			}
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				return;
			}
			int num = 0;
			foreach (UserSummary wisper in m_wispers)
			{
				WisperPlayerUIController wisperPlayerUIController;
				if (num < m_wisperItemList.Count)
				{
					wisperPlayerUIController = m_wisperItemList.get_Item(num);
				}
				else
				{
					wisperPlayerUIController = GameObjectUtility.AddControllerToGameObject<WisperPlayerUIController>(GameObjectInstanteUtil.Instantiate(m_playerPrefab, m_playerParent));
					m_wisperItemList.Add(wisperPlayerUIController);
				}
				if (wisperPlayerUIController != null)
				{
					bool flag = m_currentWisperPlayer != null && m_currentWisperPlayer.UserId == wisper.UserId;
					wisperPlayerUIController.UpdateInfo(wisper, flag, projectUPlayerContext.GamePlayer._0024fqd(ChatChannelType.Wisper, wisper.UserId));
					wisperPlayerUIController.EventOnSelect += OnUserSelectItemClick;
					wisperPlayerUIController.SetActiveSafely(_1: true);
				}
				num++;
			}
			SetWisperPlayerContainerActive(_1: true);
		}
	}

	private void OnWisperBoxCloseButtonClick(UIControllerBase _1)
	{
		UpdateWisperPlayerState();
		SetWisperPlayerContainerActive(_1: false);
		foreach (WisperPlayerUIController wisperItem in m_wisperItemList)
		{
			wisperItem.SetActiveSafely(_1: false);
			wisperItem.EventOnSelect -= OnUserSelectItemClick;
		}
	}

	private void OnUserSelectItemClick(UserSummary _1)
	{
		OnWisperBoxCloseButtonClick(null);
		if (EventOnChangePrivateChatPlayer != null)
		{
			EventOnChangePrivateChatPlayer(_1);
		}
	}

	private void SetWisperPlayerContainerActive(bool _1)
	{
		m_wisperPlayerContentIsShow = _1;
		m_wisperPlayerContainer.SetActiveSafely(m_wisperPlayerContentIsShow);
		m_buttonUIState.SetToUIStateExtra(m_wisperPlayerContentIsShow ? "Up" : "Down");
	}
}

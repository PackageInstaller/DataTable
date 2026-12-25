using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamReadyUIController : UIControllerBase
{
	public enum EStartBtnState
	{
		Start,
		Ready,
		CancelReady
	}

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Prefab/PlayerItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerPrefab;

	[AutoBind("./Players/Player1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerSlot1;

	[AutoBind("./Players/Player2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerSlot2;

	[AutoBind("./Players/Player3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerSlot3;

	[AutoBind("./UnderImageGroup/PatternGroup/Image/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./UnderImageGroup/PatternGroup/Image/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./UnderImageGroup/PatternGroup/LimitText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_limitText;

	[AutoBind("./UnderImageGroup/LeaveButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_leaveBtn;

	[AutoBind("./UnderImageGroup/ReadyButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./UnderImageGroup/ReadyButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_startBtnStateCtrl;

	[AutoBind("./UnderImageGroup/LeaveTimeText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./TopCanvas", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_topCanvas;

	[AutoBind("./Margin/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_chatButton;

	[AutoBind("./StayInTeamToggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_stayInTeamToggle;

	[AutoBind("./StayInTeamToggle/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selectImage;

	public Action actionOnReturnBtnClicked;

	public Action actionOnStartBtnClicked;

	public Func<Vector2, int> funcOnGetSlotIndex;

	public Action<int, int> actionOnChangeSlotIndex;

	public Action actionOnStayInTeamToggleClick;

	private List<TeamReadyPlayerSlotUIController> m_slotList = new List<TeamReadyPlayerSlotUIController>();

	private TeamReadyPlayerUIController m_topCtrl;

	private ISectionTeam m_team;

	private int m_lastSec;

	private DateTime m_targetTime;

	private bool m_isHostPlayerLeader;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_leaveBtn.onClick.AddListener(OnReturnBtnClicked);
		m_startBtn.onClick.AddListener(OnStartBtnClicked);
		m_stayInTeamToggle.onClick.AddListener(OnStayInTeamToggleClick);
		InitSlot(m_playerSlot1, 0);
		InitSlot(m_playerSlot2, 1);
		InitSlot(m_playerSlot3, 2);
		SetButtonClickListener("m_chatButton", OnChatButtonClick);
		GameObject p = GameObjectInstanteUtil.Instantiate(m_playerPrefab, m_topCanvas.transform);
		m_topCtrl = GameObjectUtility.AddControllerToGameObject<TeamReadyPlayerUIController>(p);
		m_topCtrl.SetActiveSafely(p2: false);
		m_playerPrefab.SetActive(value: false);
	}

	public override void Clear()
	{
		ChatUITask.StopUITask();
		base.Clear();
	}

	private void Update()
	{
		TickTimeLeft();
	}

	public void UpdateView(ISectionTeam p1)
	{
		m_team = p1;
		UnchartedGroupItemInfo groupItem = Singleton<UnchartedManager>.Instance.GetGroupItem(p1.FunctionType, p1.SectionId);
		m_nameText.text = groupItem.groupInfo.name;
		m_levelText.text = groupItem.level.ToString();
		m_limitText.text = $"{p1.Setting.JoinMinLevel}-{p1.Setting.JoinMaxLevel}";
		UpdateViewInternal();
		TickTimeLeft();
	}

	public void RefreshPlayer(ISectionTeamMember p1)
	{
		TeamReadyPlayerSlotUIController valueSafely = m_slotList.GetValueSafely(p1.Position);
		if (valueSafely != null)
		{
			TeamPlayerContext context = valueSafely.context;
			context.Adapt(m_team, p1);
			valueSafely.SetPlayer(context);
		}
	}

	public void SetStartBtnState(EStartBtnState p1)
	{
		string text = string.Empty;
		switch (p1)
		{
		case EStartBtnState.Start:
			text = "Start";
			break;
		case EStartBtnState.Ready:
			text = "Ready";
			break;
		case EStartBtnState.CancelReady:
			text = "CancelReady";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_startBtnStateCtrl.SetToUIStateExtra(text);
		}
	}

	public void SetStartBtnInteractable(bool p1)
	{
		m_startBtn.interactable = p1;
	}

	public void ResetCtrl()
	{
		m_topCtrl.SetActiveSafely(p2: false);
	}

	public void HandleTeamChatMessage(ChatInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		string text = string.Empty;
		if (p1.m_contentType == ChatContentType.Text)
		{
			if (p1 is ChatContentText chatContentText)
			{
				text = chatContentText.m_text;
			}
		}
		else if (p1.m_contentType == ChatContentType.VoiceFile && p1 is ChatContentVoiceFile chatContentVoiceFile)
		{
			text = chatContentVoiceFile.m_text;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (TeamReadyPlayerSlotUIController slot in m_slotList)
		{
			if (!slot.context.isEmpty && slot.context.userId == p1.m_playerInfo.UserId)
			{
				slot.ShowChatBubble(text);
				break;
			}
		}
	}

	public void AddPlayer(ISectionTeamMember p1)
	{
		UpdateViewInternal();
	}

	public void RemovePlayer(ISectionTeamMember p1)
	{
		if (m_topCtrl.context.userId == p1.UserId)
		{
			m_topCtrl.SetActiveSafely(p2: false);
			Singleton<EventManager>.Instance._0024bOb(EventID.TeamCamp_HideHighlight);
		}
		UpdateViewInternal();
	}

	public void SetStayInTeamToggle(bool p1)
	{
		m_selectImage.enabled = p1;
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnStartBtnClicked()
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked();
		}
	}

	private void OnStayInTeamToggleClick()
	{
		if (actionOnStayInTeamToggleClick != null)
		{
			actionOnStayInTeamToggleClick();
		}
	}

	private void InitSlot(GameObject p1, int p2)
	{
		TeamReadyPlayerSlotUIController teamReadyPlayerSlotUIController = GameObjectUtility.AddControllerToGameObject<TeamReadyPlayerSlotUIController>(p1);
		teamReadyPlayerSlotUIController.Init(m_playerPrefab, p2);
		teamReadyPlayerSlotUIController.playerCtrl.actionOnBeginDrag = OnPlayerBeginDrag;
		teamReadyPlayerSlotUIController.playerCtrl.actionOnEndDrag = OnPlayerEndDrag;
		teamReadyPlayerSlotUIController.playerCtrl.actionOnDrag = OnPlayerDrag;
		m_slotList.Add(teamReadyPlayerSlotUIController);
	}

	private void OnPlayerBeginDrag(PointerEventData p1, TeamReadyPlayerUIController p2)
	{
		if (m_isHostPlayerLeader)
		{
			m_topCtrl.SetActiveSafely(p2: true);
			SetTopCtrlPos(p1.position);
			m_topCtrl.SetPlayer(p2.context);
			m_topCtrl.SetIndex(p2.slotId);
		}
	}

	private void OnPlayerEndDrag(PointerEventData p1, TeamReadyPlayerUIController p2)
	{
		if (m_isHostPlayerLeader)
		{
			int num = funcOnGetSlotIndex(p1.position);
			if (num != p2.slotId)
			{
				actionOnChangeSlotIndex(p2.slotId, num);
			}
			Singleton<EventManager>.Instance._0024bOb(EventID.TeamCamp_HideHighlight);
			m_topCtrl.SetActiveSafely(p2: false);
		}
	}

	private void OnPlayerDrag(PointerEventData p1, TeamReadyPlayerUIController p2)
	{
		if (m_isHostPlayerLeader)
		{
			int p3 = funcOnGetSlotIndex(p1.position);
			Singleton<EventManager>.Instance._0024cOb(EventID.TeamCamp_ShowHighlight, p3, p2.slotId);
			SetTopCtrlPos(p1.position);
		}
	}

	private void SetTopCtrlPos(Vector2 p1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_topCanvas.transform as RectTransform, p1, uiSceneGroup1Camera, out var localPoint);
		(m_topCtrl.transform as RectTransform).anchoredPosition = localPoint;
	}

	private void UpdateViewInternal()
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		TeamPlayerContext[] array = new TeamPlayerContext[3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].isEmpty = true;
		}
		m_isHostPlayerLeader = false;
		bool flag = false;
		m_targetTime = m_team.LeaderKickOutTime;
		IEnumerator<ISectionTeamMember> enumerator = m_team._0024Djd().GetEnumerator();
		while (enumerator.MoveNext())
		{
			ISectionTeamMember current = enumerator.Current;
			if (current.UserId == projectUPlayerContext.GamePlayer._0024qkD())
			{
				m_isHostPlayerLeader = m_team._0024Kjd(current.UserId);
				flag = current.IsReady;
			}
			TeamPlayerContext teamPlayerContext = default;
			teamPlayerContext.Adapt(m_team, current);
			array[current.Position] = teamPlayerContext;
		}
		enumerator.Dispose();
		for (int j = 0; j < m_slotList.Count; j++)
		{
			m_slotList.get_Item(j).SetPlayer(array[j]);
		}
		if (m_isHostPlayerLeader)
		{
			SetStartBtnState(EStartBtnState.Start);
		}
		else if (flag)
		{
			SetStartBtnState(EStartBtnState.CancelReady);
		}
		else
		{
			SetStartBtnState(EStartBtnState.Ready);
		}
	}

	private void TickTimeLeft()
	{
		int num = (int)(m_targetTime - GameStaticVar.gamePlayer._0024PUd()).TotalSeconds;
		if (num != m_lastSec)
		{
			m_lastSec = num;
			int num2 = Mathf.Max(num / 60, 0);
			num = Mathf.Max(num % 60, 0);
			m_timeText.text = $"{num2:D2}:{num:D2}";
		}
	}

	private void OnChatButtonClick(UIControllerBase p1)
	{
		ChatUITask.StartTask(ChatChannelType.Team);
	}
}

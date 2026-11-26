using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchNoneBeh : ITeamMatchModuleBeh
{
	private TeamMatchDataBeh m_dataBeh;

	private LButton m_createTeamBtn;

	private LButton m_startRandomBtn;

	private RectTransform m_gbCreateTeaming;

	private LRichTextMeshProUGUI m_txtRandomTime;

	private LButton m_exitBtn;

	private LButton m_settingBtn;

	private LButton m_recruitBtn;

	private LButton m_chatBtn;

	private ITeamMatchModuleBeh m_randdomBeh;

	private bool m_isRequestingRecruit;

	public ModuleBehType BehType => ModuleBehType.None;

	public TeamMatchNoneBeh(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void Destroy()
	{
		m_randdomBeh?.Destroy();
	}

	public void Enter()
	{
		ShowNode(isShow: true);
		m_exitBtn.SetActive(_active: false);
		m_createTeamBtn.onClick.RemoveAllListeners();
		m_createTeamBtn.onClick.AddListener(OnCreateTeam);
		m_startRandomBtn.onClick.RemoveAllListeners();
		m_startRandomBtn.onClick.AddListener(OnStartRandom);
		m_settingBtn.onClick.RemoveAllListeners();
		m_settingBtn.onClick.AddListener(_OnClickSetting);
		m_recruitBtn.onClick.RemoveAllListeners();
		m_recruitBtn.onClick.AddListener(_OnClickRecruit);
		m_chatBtn.onClick.RemoveAllListeners();
		m_chatBtn.onClick.AddListener(_OnClickChat);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ExitRandom, OnExitRandom);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.CreateTeamSucess, OnCreateTeamSucess);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.MatchTeamStateUpdate, OnMatchTeamStateUpdate);
		AzurWorld.formationMgr.RegisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
		InputManager.AddKeyListener(EInputKeyType.EMultiChat, _OnChatEnter);
		OnMatchTeamStateUpdate(TeamMatchEvents.MatchTeamStateUpdate, null);
	}

	public void Exit()
	{
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ExitRandom, OnExitRandom);
		AzurWorld.formationMgr.UnregisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
		m_recruitBtn.onClick.RemoveAllListeners();
		m_chatBtn.onClick.RemoveAllListeners();
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.CreateTeamSucess, OnCreateTeamSucess);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.MatchTeamStateUpdate, OnMatchTeamStateUpdate);
		InputManager.RemoveKeyListener(EInputKeyType.EMultiChat, _OnChatEnter);
		ShowNode(isShow: false);
		m_randdomBeh?.Exit();
	}

	private void OnSyncFormationServerData(EFormationEvent eve, VarList pram)
	{
		m_dataBeh.CreateUpdateCTeam();
	}

	public void SetRandomBeh(ITeamMatchModuleBeh beh)
	{
		m_randdomBeh = beh;
	}

	private void OnMatchTeamStateUpdate(TeamMatchEvents eventEnum, VarList args)
	{
		if (m_dataBeh.IsRandomState())
		{
			m_randdomBeh?.Enter();
			m_createTeamBtn.SetActive(_active: false);
			m_startRandomBtn.SetActive(_active: false);
		}
		else
		{
			m_randdomBeh?.Exit();
			m_createTeamBtn.SetActive(_active: true);
			m_startRandomBtn.SetActive(_active: true);
		}
	}

	private void OnStartRandom()
	{
		m_dataBeh.CSProtoTeamV2StartMatch();
	}

	private void OnCreateTeamSucess(TeamMatchEvents eventEnum, VarList pram)
	{
	}

	private void OnCreateTeam()
	{
		m_dataBeh.CSProtoTeamV2CreateTeam();
	}

	public void ShowNode(bool isShow)
	{
		m_gbCreateTeaming.gameObject.SetActive(isShow);
		m_createTeamBtn.gameObject.SetActive(isShow);
		m_startRandomBtn.gameObject.SetActive(isShow);
		m_settingBtn.gameObject.SetActive(isShow);
		m_recruitBtn.gameObject.SetActive(isShow);
		m_chatBtn.gameObject.SetActive(isShow);
	}

	public void InitUI(RectTransform gbCreateTeaming, LButton createTeamBtn, LButton startRandomBtn, LButton exitBtn, LButton settingBtn, LButton recruitBtn, LButton chatBtn)
	{
		m_gbCreateTeaming = gbCreateTeaming;
		m_createTeamBtn = createTeamBtn;
		m_startRandomBtn = startRandomBtn;
		m_exitBtn = exitBtn;
		m_settingBtn = settingBtn;
		m_recruitBtn = recruitBtn;
		m_chatBtn = chatBtn;
		ShowNode(isShow: true);
	}

	public int GetTime()
	{
		return m_randdomBeh.GetTime();
	}

	public void SecoUpdate(int time)
	{
		m_randdomBeh.SecoUpdate(time);
	}

	private void _OnClickSetting()
	{
		UIManager.Open<PageMultipleTeamSetting>();
	}

	private void _OnChatEnter(bool isPress)
	{
		if (isPress && !m_dataBeh.BubbleIsOpening)
		{
			_OnClickChat();
		}
	}

	private void _OnClickChat()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("type", 1);
		luaOptions.table.Set("sub_type", 3);
		UIManager.Open("pageChat", luaOptions);
	}

	private void _OnClickRecruit()
	{
		m_dataBeh.Recruit();
	}

	private void OnExitRandom(TeamMatchEvents eventEnum, VarList param)
	{
		m_randdomBeh?.Exit();
	}
}

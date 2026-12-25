using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomUIController : UIControllerBase
{
	private float m_guestReadyTime;

	public PVPLobbyRoomChatUIController m_chatCtrl;

	public PVPLobbyRoomPlayerUIController m_hostPlayerCtrl;

	public PVPLobbyRoomPlayerUIController m_gusetPlayerCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./OverAll/PanelTitle/TitleText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roomNum;

	[AutoBind("./OverAll/LeftRoot/LeftTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hostPlayerTrans;

	[AutoBind("./OverAll/RightRoot/RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guestPlayerTrans;

	[AutoBind("./OverAll/RightRoot/RightTopGroup/HeadGroup/Title", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_guestBtn;

	[AutoBind("./OverAll/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./OverAll/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_forbidCharBtn;

	[AutoBind("./OverAll/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipBtn;

	[AutoBind("./OverAll/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startBtn;

	[AutoBind("./OverAll/Button1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forbidTxt;

	[AutoBind("./OverAll/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_equipStateCtrl;

	[AutoBind("./OverAll/ChatPanel/Detail/SendButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeSettingBtn;

	[AutoBind("./OverAll/StartButton/TimeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hostSideTime;

	[AutoBind("./OverAll/StartButton/TimeGroup1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_guestSideTime;

	[AutoBind("./OverAll/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_startBtnCtrl;

	[AutoBind("./OverAll/MiddleRoot/BattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeMapBtn;

	[AutoBind("./OverAll/MiddleRoot/BattleGroup/BattlefieldImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sceneImg;

	[AutoBind("./OverAll/MiddleRoot/BattleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sceneName;

	[AutoBind("./OverAll/ChatPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chatRoot;

	[AutoBind("./OverAll/ChatPanel/Detail/TagGroup/Tag1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modelCtrl;

	[AutoBind("./OverAll/ChatPanel/Detail/TagGroup/Tag2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_banCtrl;

	[AutoBind("./OverAll/ChatPanel/Detail/TagGroup/Tag3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_formationNum;

	[AutoBind("./OverAll/ChatPanel/Detail/TagGroup/Tag4/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundNum;

	[AutoBind("./OverAll/ChatPanel/Detail/TagGroup/Tag5/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundTime;

	[AutoBind("./OverAll/ChatPanel/Detail/TagGroup/Tag6/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_backTime;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_chatCtrl = GameObjectUtility.AddControllerToGameObject<PVPLobbyRoomChatUIController>(m_chatRoot);
		m_hostPlayerCtrl = GameObjectUtility.AddControllerToGameObject<PVPLobbyRoomPlayerUIController>(m_hostPlayerTrans);
		m_gusetPlayerCtrl = GameObjectUtility.AddControllerToGameObject<PVPLobbyRoomPlayerUIController>(m_guestPlayerTrans);
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateRoomInfo(float p1)
	{
		m_guestReadyTime = ((p1 < float.Epsilon) ? Time.realtimeSinceStartup : p1);
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool flag = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		bool flag2 = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024vKb());
		if (roomInfo == null)
		{
			return;
		}
		m_hostPlayerCtrl.UpdateInfo(hostPlayerInfo, p2: false);
		m_gusetPlayerCtrl.UpdateInfo(guestPlayerInfo, flag2);
		m_roomNum.SetTextSafely(roomInfo.RoomId);
		m_forbidTxt.SetTextSafely(roomInfo._0024rKb().Count + "/" + PVPLobbyRoomUtil.SetUpCnf.IgnoreCharMax);
		string p2;
		if (PVPLobbyRoomUtil.CheckTeamOk())
		{
			p2 = (PVPLobbyRoomUtil.HaveForbidCharInTeam() ? "Forbid" : "Normal");
		}
		else
		{
			p2 = "NoTeam";
		}
		m_equipStateCtrl.SetToUIStateExtra(p2);
		int battleSceneId = roomInfo.InitInfo.BattleSceneId;
		ConfigDataPVPLobbyBattleSceneInfo configDataPVPLobbyBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleSceneInfo(battleSceneId);
		m_sceneImg.sprite = AssetUtility.GetSprite((configDataPVPLobbyBattleSceneInfo != null) ? configDataPVPLobbyBattleSceneInfo.MapImage : string.Empty);
		m_sceneName.text = ((configDataPVPLobbyBattleSceneInfo != null) ? configDataPVPLobbyBattleSceneInfo.MapName : string.Empty);
		m_modelCtrl.SetToUIStateExtra((roomInfo.InitInfo._0024oKb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus) ? "QunXiong" : "ZhuLu");
		m_banCtrl.SetToUIStateExtra((roomInfo.InitInfo._0024oKb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal) ? "NoBanPick" : "BanPick");
		m_formationNum.SetTextSafely(string.Format(StringTableId.StringTableId_MoziEndSurvive.GetString(), roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum)));
		m_roundNum.SetTextSafely(roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_RoundNumMax));
		m_roundTime.SetTextSafely(string.Format(StringTableId.StringTableId_PVPLobbyRoundSecondSetting.GetString(), roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_RoundTime)));
		m_backTime.SetTextSafely(string.Format(StringTableId.StringTableId_PVPLobbyRoundSecondSetting.GetString(), roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BackupTime)));
		if (flag)
		{
			m_startBtnCtrl.SetToUIStateExtra(flag2 ? "Start" : "Gray");
			string p3;
			if (flag2)
			{
				p3 = "Ready";
			}
			else
			{
				p3 = ((guestPlayerInfo != null) ? "NotReady" : "Empty");
			}
			m_gusetPlayerCtrl.m_mainState.SetToUIStateExtra(p3);
		}
		else
		{
			m_startBtnCtrl.SetToUIStateExtra(flag2 ? "Prepared" : "Prepare");
			m_gusetPlayerCtrl.m_mainState.SetToUIStateExtra(flag2 ? "Ready" : "Normal");
		}
		m_changeSettingBtn.SetActiveSafely(flag);
		m_changeMapBtn.interactable = flag;
		CancelInvoke("UpdateReadyText");
		if (flag2)
		{
			UpdateReadyText();
			InvokeRepeating("UpdateReadyText", 0f, 1f);
		}
	}

	public void UpdateChatInfo(List<ChatInfo> p1, int p2, bool p3 = false)
	{
		m_chatCtrl.UpdateInfo(p1, p2, p3);
	}

	private void UpdateReadyText()
	{
		float num = Time.realtimeSinceStartup - m_guestReadyTime;
		int b = Mathf.FloorToInt((float)PVPLobbyRoomUtil.SetUpCnf.StartBattleOT - num);
		b = Mathf.Max(0, b);
		int num2 = Mathf.FloorToInt(b / 60);
		int num3 = Mathf.FloorToInt(b % 60);
		string text = $"{num2:00}:{num3:00}";
		Text guestSideTime = m_guestSideTime;
		string text2 = (m_hostSideTime.text = text);
		guestSideTime.text = text2;
	}
}

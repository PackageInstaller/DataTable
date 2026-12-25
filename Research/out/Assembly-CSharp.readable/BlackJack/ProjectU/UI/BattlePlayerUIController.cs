using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePlayerUIController : UIControllerBase
{
	private bool m_isOnline;

	private bool m_isTrusteeship;

	private bool m_timingFlag;

	private bool m_isNeedBoardCastTimeOutEvent;

	private float m_tempParam = 1f;

	private int m_battleInputTime;

	private string m_userId;

	private int m_userLevel;

	private float m_shieldUIShowTime = -1f;

	private PointerEventData m_pointerEventData;

	private List<RaycastResult> m_raycastResults = new List<RaycastResult>();

	private BattlePlayerReinforceInfoCtrl[] m_reinforceCtrls;

	protected ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Root/Main", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_stateUIState;

	[AutoBind("./Root/Main/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headImage;

	[AutoBind("./Root/Main/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_heroGroup;

	[AutoBind("./Root/Main/HeroGroup/Point1", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point1;

	[AutoBind("./Root/Main/HeroGroup/Point2", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point2;

	[AutoBind("./Root/Main/HeroGroup/Point3", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point3;

	[AutoBind("./Root/Main/HeroGroup/Point4", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point4;

	[AutoBind("./Root/Main/HeroGroup/Point5", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point5;

	[AutoBind("./Root/Main/HeroGroup/Point6", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point6;

	[AutoBind("./Root/Main/HeroGroup/Point7", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_point7;

	[AutoBind("./Root/Main/ReadyRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_readyRoot;

	[AutoBind("./Root/BattleState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_battleState;

	[AutoBind("./Root/BattleState/TimeLimit", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_timeRoot;

	[AutoBind("./Root/BattleState/TimeLimit/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_timeText;

	[AutoBind("./Root/NumState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_numState;

	[AutoBind("./Root/FirstOrAfter", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_firstOrAfter;

	[AutoBind("./Root/NameCard/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./Root/NameCard/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_nameTagDummy;

	[AutoBind("./Root/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Root/TotalDamageRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_totalDamageRootUIState;

	[AutoBind("./Root/TotalDamageRoot/HarmState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_harmState;

	[AutoBind("./Root/TotalDamageRoot/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_textNum;

	[AutoBind("./Root/ChatGroup/EmojiImageItem", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emojiImageItem;

	[AutoBind("./Root/ChatGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_chatGroupUIState;

	[AutoBind("./Root/ChatGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected SmallExpressionParseDesc m_chatGroupExpression;

	[AutoBind("./Root/ChatGroup/DetailGroup/DialogText", AutoBindAttribute.InitState.NotInit, false)]
	protected EmojiText m_chatText;

	[AutoBind("./Root/EmotionGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_emotionGroup;

	[AutoBind("./Root/EmotionGroup/EmotionIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emotionIcon;

	[AutoBind("./Root/ShieldEmotion", AutoBindAttribute.InitState.Active, false)]
	protected GameObject m_emotionShieldRoot;

	[AutoBind("./Root/ShieldEmotion/OperationButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_emotionShieldBtn;

	[AutoBind("./Root/ShieldEmotion/OperationButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_emotionShieldState;

	[AutoBind("./Root/ShieldEmotion/ShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_shieldCancelBtn;

	[AutoBind("./Root/ShieldEmotion/ShieldOrCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_shieldCancelUIState;

	[AutoBind("./Root/ShieldEmotion/ShieldOrCancelButton/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_shieldCancelState;

	[AutoBind("./Root/SouShenCurrencyGroup", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_souShenRoot;

	[AutoBind("./Root/SouShenCurrencyGroup/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_souShenManaNum;

	[AutoBind("./Root/SouShenCurrencyGroup/Currency2/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_souShenCardNum;

	[AutoBind("./Root/YuanXiGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reinforceGroup;

	[AutoBind("./Root/YuanXiGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reinforceItem;

	[AutoBind("./Root/YuanXiGroup/ItemDummy01", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reinforceTra0;

	[AutoBind("./Root/YuanXiGroup/ItemDummy02", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reinforceTra1;

	[AutoBind("./Root/YuanXiGroup/ItemDummy03", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reinforceTra2;

	public ControllerId CurrentControllerId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.SetActiveSafely(p2: true);
		m_timingFlag = false;
		m_chatText.Init(m_chatGroupExpression, m_emojiImageItem);
		m_firstOrAfter.SetActiveSafely(p2: false);
		m_totalDamageRootUIState.SetActiveSafely(p2: false);
		m_emotionGroup.SetActiveSafely(p2: false);
		Singleton<EventManager>.Instance._0024xob<string, int>(EventID.OnPeakArenaExpressionChatAck, EventOnPeakArenaExpressionAck);
		if (m_playerContext != null)
		{
			m_playerContext.EventOnPeakArenaExpressionNtf += EventOnPeakArenaExpressionNtf;
			m_playerContext.EventOnReceiveChatMsg += OnTeamChannelMessageNtf;
			m_playerContext.EventOnBattleCommandNtf += EventOnBattleCommandNtf;
		}
		m_emotionShieldBtn.OnClick.AddListener(OnEmotionShieldBtnClick);
		m_shieldCancelBtn.onClick.AddListener(OnShieldCancelBtnClick);
		InitPlayerReinforceInfo();
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024Zob<string, int>(EventID.OnPeakArenaExpressionChatAck, EventOnPeakArenaExpressionAck);
		if (m_playerContext != null)
		{
			m_playerContext.EventOnPeakArenaExpressionNtf -= EventOnPeakArenaExpressionNtf;
			m_playerContext.EventOnReceiveChatMsg -= OnTeamChannelMessageNtf;
			m_playerContext.EventOnBattleCommandNtf -= EventOnBattleCommandNtf;
		}
	}

	protected void Update()
	{
		if (m_timingFlag)
		{
			TickPlayerTimeText(Time.unscaledDeltaTime);
		}
		if (m_shieldUIShowTime > 0f)
		{
			m_shieldUIShowTime -= Time.deltaTime;
			if (m_shieldUIShowTime < 0f)
			{
				ShowOrHideEmotionShieldUI(p1: false);
			}
			CheckClick();
		}
	}

	public void PlayerBattleTimeBegin()
	{
		m_timeRoot.SetActiveSafely(p2: false);
		if (BattleStaticVar.isTeamUpMode)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			m_battleInputTime = (int)mainBattle._0024MyA() / 1000;
			m_timeText.text = m_battleInputTime.ToString();
			m_tempParam = 0f;
			m_timingFlag = true;
			m_isNeedBoardCastTimeOutEvent = true;
		}
	}

	public void UpdatePlayerInfoState(string p1, long p2, long p3, string p4, int p5, int p6, ControllerId p7)
	{
		m_userId = p1;
		CurrentControllerId = p7;
		m_userLevel = p5;
		m_headImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(UIUtility.GetHeadIconNameByHeadIcon(p2, p3));
		m_nameText.text = p4;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p6);
		m_levelText.text = p5.ToString();
		UpdateEmotionShieldInfo();
		UpdatePlayerReinforceInfo();
	}

	public void OnInOutStateChange(bool p1, bool p2 = false)
	{
		m_timingFlag = false;
		m_isNeedBoardCastTimeOutEvent = false;
		m_tempParam = 0f;
		m_timeRoot.SetActiveSafely(p2: false);
		m_mainUIState.SetToUIStateExtra(p1 ? "In" : "Out", p2, p3: false);
		CommonUIStateController battleState = m_battleState;
		string p3;
		if (p1)
		{
			p3 = "None";
		}
		else
		{
			p3 = (BattleStaticVar.isInPrepareState ? "Formation" : "Battle");
		}
		battleState.SetToUIStateExtra(p3);
	}

	public void OnOnlineStateChange(bool p1)
	{
		m_isOnline = p1;
		UpdateOnlineUIState();
	}

	public void OnTrusteeshipStateChange(bool p1)
	{
		m_isTrusteeship = p1;
		UpdateOnlineUIState();
	}

	public void OnAliveHeroStateChange(int p1, int p2)
	{
		if (p2 <= 3)
		{
			m_heroGroup.SetToUIStateExtra("3Hero");
			CommonUIStateController point = m_point1;
			string p3;
			if (p2 < 3)
			{
				p3 = "Lock";
			}
			else
			{
				p3 = ((p1 < 3) ? "Die" : "Alive");
			}
			point.SetToUIStateExtra(p3);
			CommonUIStateController point2 = m_point2;
			string p4;
			if (p2 < 2)
			{
				p4 = "Lock";
			}
			else
			{
				p4 = ((p1 < 2) ? "Die" : "Alive");
			}
			point2.SetToUIStateExtra(p4);
			CommonUIStateController point3 = m_point3;
			string p5;
			if (p2 < 1)
			{
				p5 = "Lock";
			}
			else
			{
				p5 = ((p1 < 1) ? "Die" : "Alive");
			}
			point3.SetToUIStateExtra(p5);
			return;
		}
		if (p2 <= 5)
		{
			m_heroGroup.SetToUIStateExtra("5Hero");
			CommonUIStateController point4 = m_point1;
			string p6;
			if (p2 < 5)
			{
				p6 = "Lock";
			}
			else
			{
				p6 = ((p1 < 5) ? "Die" : "Alive");
			}
			point4.SetToUIStateExtra(p6);
			CommonUIStateController point5 = m_point2;
			string p7;
			if (p2 < 4)
			{
				p7 = "Lock";
			}
			else
			{
				p7 = ((p1 < 4) ? "Die" : "Alive");
			}
			point5.SetToUIStateExtra(p7);
			CommonUIStateController point6 = m_point3;
			string p8;
			if (p2 < 3)
			{
				p8 = "Lock";
			}
			else
			{
				p8 = ((p1 < 3) ? "Die" : "Alive");
			}
			point6.SetToUIStateExtra(p8);
			CommonUIStateController point7 = m_point4;
			string p9;
			if (p2 < 2)
			{
				p9 = "Lock";
			}
			else
			{
				p9 = ((p1 < 2) ? "Die" : "Alive");
			}
			point7.SetToUIStateExtra(p9);
			CommonUIStateController point8 = m_point5;
			string p10;
			if (p2 < 1)
			{
				p10 = "Lock";
			}
			else
			{
				p10 = ((p1 < 1) ? "Die" : "Alive");
			}
			point8.SetToUIStateExtra(p10);
			return;
		}
		m_heroGroup.SetToUIStateExtra("7Hero");
		CommonUIStateController point9 = m_point1;
		string p11;
		if (p2 < 7)
		{
			p11 = "Lock";
		}
		else
		{
			p11 = ((p1 < 5) ? "Die" : "Alive");
		}
		point9.SetToUIStateExtra(p11);
		CommonUIStateController point10 = m_point2;
		string p12;
		if (p2 < 6)
		{
			p12 = "Lock";
		}
		else
		{
			p12 = ((p1 < 4) ? "Die" : "Alive");
		}
		point10.SetToUIStateExtra(p12);
		CommonUIStateController point11 = m_point3;
		string p13;
		if (p2 < 5)
		{
			p13 = "Lock";
		}
		else
		{
			p13 = ((p1 < 3) ? "Die" : "Alive");
		}
		point11.SetToUIStateExtra(p13);
		CommonUIStateController point12 = m_point4;
		string p14;
		if (p2 < 4)
		{
			p14 = "Lock";
		}
		else
		{
			p14 = ((p1 < 2) ? "Die" : "Alive");
		}
		point12.SetToUIStateExtra(p14);
		CommonUIStateController point13 = m_point5;
		string p15;
		if (p2 < 3)
		{
			p15 = "Lock";
		}
		else
		{
			p15 = ((p1 < 1) ? "Die" : "Alive");
		}
		point13.SetToUIStateExtra(p15);
		CommonUIStateController point14 = m_point6;
		string p16;
		if (p2 < 2)
		{
			p16 = "Lock";
		}
		else
		{
			p16 = ((p1 < 5) ? "Die" : "Alive");
		}
		point14.SetToUIStateExtra(p16);
		CommonUIStateController point15 = m_point7;
		string p17;
		if (p2 < 1)
		{
			p17 = "Lock";
		}
		else
		{
			p17 = ((p1 < 4) ? "Die" : "Alive");
		}
		point15.SetToUIStateExtra(p17);
	}

	public void SetFormationReadyState(bool p1)
	{
		m_readyRoot.SetActive(p1);
	}

	public void OnUpdateCardBattleInfo()
	{
		m_souShenRoot.SetActiveSafely(p2: true);
		m_souShenManaNum.text = BattleStaticVar.mainBattle._0024DWC(CurrentControllerId).ToString();
		m_souShenCardNum.text = BattleStaticVar.mainBattle._0024AWC(CurrentControllerId).Count.ToString();
	}

	public void OnTeamChannelMessageNtf(ChatChannelType p1, ChatInfo p2)
	{
		if (p1 == ChatChannelType.Team && p2.m_playerInfo.UserId == m_userId)
		{
			if (p2.m_contentType == ChatContentType.Text)
			{
				m_chatText.SetContent(((ChatContentText)p2).m_text);
			}
			else if (p2.m_contentType == ChatContentType.VoiceFile)
			{
				m_chatText.SetContent(((ChatContentVoiceFile)p2).m_text);
			}
			else
			{
				m_chatText.SetContent("");
			}
			m_chatGroupUIState.SetToUIStateExtra((p2.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD()) ? "Me" : "Other");
		}
	}

	public void SetPlayerSerialNumber(ControllerId p1)
	{
		m_firstOrAfter.SetActiveSafely(p2: false);
		switch (p1)
		{
		case ControllerId.ControllerId_AttackPlayer0:
			m_numState.SetToUIStateExtra("1");
			break;
		case ControllerId.ControllerId_AttackPlayer1:
			m_numState.SetToUIStateExtra("2");
			break;
		case ControllerId.ControllerId_AttackPlayer2:
			m_numState.SetToUIStateExtra("3");
			break;
		}
	}

	public void SetPlayerActorOrder(ControllerId p1)
	{
		m_numState.SetActiveSafely(p2: false);
		BattleCamp battleCamp = Singleton<BattleManager>.Instance.mainBattle._0024qyA();
		BattleCamp battleCamp2 = ControllerIdHelper._0024IEb(p1);
		m_firstOrAfter.SetToUIStateExtra((battleCamp == battleCamp2) ? "First" : "After");
	}

	public void OnUpdatePlayerTotalDamage()
	{
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaShowDamageTurn);
		if (BattleStaticVar.curTurnNum >= num)
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				IBattleCompStat battleCompStat = Singleton<BattleManager>.Instance.mainBattle._0024Bed();
				if (battleCompStat != null)
				{
					m_textNum.text = battleCompStat._0024yfd(m_userId).ToString();
					m_totalDamageRootUIState.SetActiveSafely(p2: true);
					m_totalDamageRootUIState.SetToUIStateExtra("Show", p2: false, p3: false);
					m_harmState.SetToUIStateExtra("Yellow", p2: false, p3: false);
				}
			}
		}
		else
		{
			m_totalDamageRootUIState.SetActiveSafely(p2: false);
		}
	}

	public void UpdatePlayerReinforceInfo()
	{
		if (!ReinforceHelper._0024RVb() || !ReinforceHelper._0024SVb(m_userLevel))
		{
			m_reinforceGroup.SetActiveSafely(p2: false);
			return;
		}
		m_reinforceGroup.SetActiveSafely(p2: true);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = BattleStaticVar.mainBattle._0024pvC(CurrentControllerId);
		for (int i = 0; i < m_reinforceCtrls.Length; i++)
		{
			BattlePlayerReinforceInfoCtrl battlePlayerReinforceInfoCtrl = m_reinforceCtrls[i];
			if (!(battlePlayerReinforceInfoCtrl == null))
			{
				PlayerTeamBattleFormationInfo.ReInforceItem p = ((i < list.Count) ? list.get_Item(i) : null);
				battlePlayerReinforceInfoCtrl.InitInfo(p);
				battlePlayerReinforceInfoCtrl.UpdateInfo(CurrentControllerId);
			}
		}
	}

	private void EventOnBattleCommandNtf(IEnumerable<IBattleCommand> p1)
	{
		foreach (IBattleCommand item in p1)
		{
			if (CurrentControllerId == item._0024QId())
			{
				BattleCommandType battleCommandType = item._0024rId();
				if ((uint)(battleCommandType - 6) <= 1u)
				{
					ActorActionEnd();
				}
			}
		}
	}

	private void ActorActionEnd()
	{
		m_timingFlag = false;
		m_isNeedBoardCastTimeOutEvent = false;
		m_timeRoot.SetActiveSafely(p2: false);
		m_tempParam = 0f;
	}

	private void UpdateOnlineUIState()
	{
		if (!m_isOnline)
		{
			m_stateUIState.SetToUIStateExtra("Offline");
		}
		else if (m_isTrusteeship)
		{
			m_stateUIState.SetToUIStateExtra("Auto");
		}
		else
		{
			m_stateUIState.SetToUIStateExtra("Online");
		}
	}

	private void TickPlayerTimeText(float p1)
	{
		m_tempParam += p1;
		if (!(m_tempParam > 1f))
		{
			return;
		}
		m_tempParam--;
		m_battleInputTime--;
		m_timeRoot.SetActiveSafely(p2: true);
		m_timeText.text = m_battleInputTime.ToString();
		if (m_battleInputTime <= 0)
		{
			m_timeRoot.SetActiveSafely(p2: false);
			m_timingFlag = false;
			m_battleInputTime = 0;
			if (m_isNeedBoardCastTimeOutEvent)
			{
				m_isNeedBoardCastTimeOutEvent = false;
				Singleton<EventManager>.Instance._0024BOb(EventID.BattleActorOperatingTimeOut, CurrentControllerId);
			}
		}
	}

	private void EventOnPeakArenaExpressionAck(string p1, int p2)
	{
		if (m_userId == p1)
		{
			ConfigDataBigExpressionInfo configDataBigExpressionInfo = ConfigDataLoader.Instance.GetConfigDataBigExpressionInfo(p2);
			if (configDataBigExpressionInfo != null)
			{
				m_emotionIcon.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_emotionGroup.SetToUIStateExtra("ShowOnce");
			}
		}
	}

	private void EventOnPeakArenaExpressionNtf(string p1, string p2, int p3)
	{
		if (!BattleStaticVar.ForbidEmoji && m_userId == p1)
		{
			ConfigDataBigExpressionInfo configDataBigExpressionInfo = ConfigDataLoader.Instance.GetConfigDataBigExpressionInfo(p3);
			if (configDataBigExpressionInfo != null)
			{
				m_emotionIcon.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_emotionGroup.SetToUIStateExtra("ShowOnce");
			}
		}
	}

	private void UpdateEmotionShieldInfo()
	{
		if (m_userId == GameStaticVar.gamePlayer._0024qkD())
		{
			m_emotionShieldState.SetToUIStateExtra("None");
		}
		else
		{
			m_emotionShieldState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Shield" : "None");
		}
	}

	private void OnEmotionShieldBtnClick()
	{
		if (BattleStaticVar.isOnlineBattle && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby && !(m_userId == GameStaticVar.gamePlayer._0024qkD()) && !(m_shieldUIShowTime >= 0f))
		{
			ShowOrHideEmotionShieldUI(p1: true);
		}
	}

	private void ShowOrHideEmotionShieldUI(bool p1)
	{
		m_shieldCancelUIState.SetToUIStateExtra(p1 ? "Show" : "Close");
		m_shieldUIShowTime = -1f;
		if (p1)
		{
			m_shieldCancelState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Cancel" : "Shield");
			m_shieldUIShowTime = 5f;
		}
	}

	private void OnShieldCancelBtnClick()
	{
		BattleStaticVar.ForbidEmoji = !BattleStaticVar.ForbidEmoji;
		UpdateEmotionShieldInfo();
		m_shieldCancelState.SetToUIStateExtra(BattleStaticVar.ForbidEmoji ? "Cancel" : "Shield");
		m_shieldUIShowTime = 5f;
	}

	private void CheckClick()
	{
		EventSystem current = EventSystem.current;
		m_pointerEventData = new PointerEventData(current);
		if (!DunHuangHelper.IsButtonDown())
		{
			return;
		}
		if (Input.touchCount > 0)
		{
			m_pointerEventData.position = Input.GetTouch(0).position;
		}
		else
		{
			m_pointerEventData.position = Input.mousePosition;
		}
		m_raycastResults.Clear();
		current.RaycastAll(m_pointerEventData, m_raycastResults);
		bool flag = false;
		if (m_raycastResults.Count > 0)
		{
			foreach (RaycastResult raycastResult in m_raycastResults)
			{
				if (raycastResult.gameObject == m_emotionShieldBtn.gameObject || raycastResult.gameObject == m_shieldCancelBtn.gameObject)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			ShowOrHideEmotionShieldUI(p1: false);
		}
	}

	private void InitPlayerReinforceInfo()
	{
		if (ReinforceHelper._0024RVb())
		{
			m_reinforceCtrls = new BattlePlayerReinforceInfoCtrl[ConstDefine.ReinforceHeroNum];
			GameObject[] array = new GameObject[3] { m_reinforceTra0, m_reinforceTra1, m_reinforceTra2 };
			for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
			{
				GameObject p = GameObjectUtility.CloneGameObject(m_reinforceItem, array[i].transform);
				m_reinforceCtrls[i] = p.AddPrefabController<BattlePlayerReinforceInfoCtrl>();
				m_reinforceCtrls[i].InitInfo(null);
			}
		}
	}
}

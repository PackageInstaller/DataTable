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
		gameObject.SetActiveSafely(_1: true);
		m_timingFlag = false;
		m_chatText.Init(m_chatGroupExpression, m_emojiImageItem);
		m_firstOrAfter.SetActiveSafely(_1: false);
		m_totalDamageRootUIState.SetActiveSafely(_1: false);
		m_emotionGroup.SetActiveSafely(_1: false);
		Singleton<EventManager>.Instance._0024rNb<string, int>(EventID.OnPeakArenaExpressionChatAck, EventOnPeakArenaExpressionAck);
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
		Singleton<EventManager>.Instance._0024TNb<string, int>(EventID.OnPeakArenaExpressionChatAck, EventOnPeakArenaExpressionAck);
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
				ShowOrHideEmotionShieldUI(_1: false);
			}
			CheckClick();
		}
	}

	public void PlayerBattleTimeBegin()
	{
		m_timeRoot.SetActiveSafely(_1: false);
		if (BattleStaticVar.isTeamUpMode)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			m_battleInputTime = (int)mainBattle._0024SXA() / 1000;
			m_timeText.text = m_battleInputTime.ToString();
			m_tempParam = 0f;
			m_timingFlag = true;
			m_isNeedBoardCastTimeOutEvent = true;
		}
	}

	public void UpdatePlayerInfoState(string _1, long _1, long _1, string _1, int _1, int _1, ControllerId _1)
	{
		m_userId = _1;
		CurrentControllerId = _1;
		m_userLevel = _1;
		m_headImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(UIUtility.GetHeadIconNameByHeadIcon(_1, _1));
		m_nameText.text = _1;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1);
		m_levelText.text = _1.ToString();
		UpdateEmotionShieldInfo();
		UpdatePlayerReinforceInfo();
	}

	public void OnInOutStateChange(bool _1, bool _1 = false)
	{
		m_timingFlag = false;
		m_isNeedBoardCastTimeOutEvent = false;
		m_tempParam = 0f;
		m_timeRoot.SetActiveSafely(_1: false);
		m_mainUIState.SetToUIStateExtra(_1 ? "In" : "Out", _1, false);
		CommonUIStateController battleState = m_battleState;
		string text;
		if (_1)
		{
			text = "None";
		}
		else
		{
			text = (BattleStaticVar.isInPrepareState ? "Formation" : "Battle");
		}
		battleState.SetToUIStateExtra(text);
	}

	public void OnOnlineStateChange(bool _1)
	{
		m_isOnline = _1;
		UpdateOnlineUIState();
	}

	public void OnTrusteeshipStateChange(bool _1)
	{
		m_isTrusteeship = _1;
		UpdateOnlineUIState();
	}

	public void OnAliveHeroStateChange(int _1, int _1)
	{
		if (_1 <= 3)
		{
			m_heroGroup.SetToUIStateExtra("3Hero");
			CommonUIStateController point = m_point1;
			string text;
			if (_1 < 3)
			{
				text = "Lock";
			}
			else
			{
				text = ((_1 < 3) ? "Die" : "Alive");
			}
			point.SetToUIStateExtra(text);
			CommonUIStateController point2 = m_point2;
			string text2;
			if (_1 < 2)
			{
				text2 = "Lock";
			}
			else
			{
				text2 = ((_1 < 2) ? "Die" : "Alive");
			}
			point2.SetToUIStateExtra(text2);
			CommonUIStateController point3 = m_point3;
			string text3;
			if (_1 < 1)
			{
				text3 = "Lock";
			}
			else
			{
				text3 = ((_1 < 1) ? "Die" : "Alive");
			}
			point3.SetToUIStateExtra(text3);
			return;
		}
		if (_1 <= 5)
		{
			m_heroGroup.SetToUIStateExtra("5Hero");
			CommonUIStateController point4 = m_point1;
			string text4;
			if (_1 < 5)
			{
				text4 = "Lock";
			}
			else
			{
				text4 = ((_1 < 5) ? "Die" : "Alive");
			}
			point4.SetToUIStateExtra(text4);
			CommonUIStateController point5 = m_point2;
			string text5;
			if (_1 < 4)
			{
				text5 = "Lock";
			}
			else
			{
				text5 = ((_1 < 4) ? "Die" : "Alive");
			}
			point5.SetToUIStateExtra(text5);
			CommonUIStateController point6 = m_point3;
			string text6;
			if (_1 < 3)
			{
				text6 = "Lock";
			}
			else
			{
				text6 = ((_1 < 3) ? "Die" : "Alive");
			}
			point6.SetToUIStateExtra(text6);
			CommonUIStateController point7 = m_point4;
			string text7;
			if (_1 < 2)
			{
				text7 = "Lock";
			}
			else
			{
				text7 = ((_1 < 2) ? "Die" : "Alive");
			}
			point7.SetToUIStateExtra(text7);
			CommonUIStateController point8 = m_point5;
			string text8;
			if (_1 < 1)
			{
				text8 = "Lock";
			}
			else
			{
				text8 = ((_1 < 1) ? "Die" : "Alive");
			}
			point8.SetToUIStateExtra(text8);
			return;
		}
		m_heroGroup.SetToUIStateExtra("7Hero");
		CommonUIStateController point9 = m_point1;
		string text9;
		if (_1 < 7)
		{
			text9 = "Lock";
		}
		else
		{
			text9 = ((_1 < 5) ? "Die" : "Alive");
		}
		point9.SetToUIStateExtra(text9);
		CommonUIStateController point10 = m_point2;
		string text10;
		if (_1 < 6)
		{
			text10 = "Lock";
		}
		else
		{
			text10 = ((_1 < 4) ? "Die" : "Alive");
		}
		point10.SetToUIStateExtra(text10);
		CommonUIStateController point11 = m_point3;
		string text11;
		if (_1 < 5)
		{
			text11 = "Lock";
		}
		else
		{
			text11 = ((_1 < 3) ? "Die" : "Alive");
		}
		point11.SetToUIStateExtra(text11);
		CommonUIStateController point12 = m_point4;
		string text12;
		if (_1 < 4)
		{
			text12 = "Lock";
		}
		else
		{
			text12 = ((_1 < 2) ? "Die" : "Alive");
		}
		point12.SetToUIStateExtra(text12);
		CommonUIStateController point13 = m_point5;
		string text13;
		if (_1 < 3)
		{
			text13 = "Lock";
		}
		else
		{
			text13 = ((_1 < 1) ? "Die" : "Alive");
		}
		point13.SetToUIStateExtra(text13);
		CommonUIStateController point14 = m_point6;
		string text14;
		if (_1 < 2)
		{
			text14 = "Lock";
		}
		else
		{
			text14 = ((_1 < 5) ? "Die" : "Alive");
		}
		point14.SetToUIStateExtra(text14);
		CommonUIStateController point15 = m_point7;
		string text15;
		if (_1 < 1)
		{
			text15 = "Lock";
		}
		else
		{
			text15 = ((_1 < 4) ? "Die" : "Alive");
		}
		point15.SetToUIStateExtra(text15);
	}

	public void SetFormationReadyState(bool _1)
	{
		m_readyRoot.SetActive(_1);
	}

	public void OnUpdateCardBattleInfo()
	{
		m_souShenRoot.SetActiveSafely(_1: true);
		m_souShenManaNum.text = BattleStaticVar.mainBattle._0024dVC(CurrentControllerId).ToString();
		m_souShenCardNum.text = BattleStaticVar.mainBattle._0024aVC(CurrentControllerId).Count.ToString();
	}

	public void OnTeamChannelMessageNtf(ChatChannelType _1, ChatInfo _1)
	{
		if (_1 == ChatChannelType.Team && _1.m_playerInfo.UserId == m_userId)
		{
			if (_1.m_contentType == ChatContentType.Text)
			{
				m_chatText.SetContent(((ChatContentText)_1).m_text);
			}
			else if (_1.m_contentType == ChatContentType.VoiceFile)
			{
				m_chatText.SetContent(((ChatContentVoiceFile)_1).m_text);
			}
			else
			{
				m_chatText.SetContent("");
			}
			m_chatGroupUIState.SetToUIStateExtra((_1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024ojD()) ? "Me" : "Other");
		}
	}

	public void SetPlayerSerialNumber(ControllerId _1)
	{
		m_firstOrAfter.SetActiveSafely(_1: false);
		switch (_1)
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

	public void SetPlayerActorOrder(ControllerId _1)
	{
		m_numState.SetActiveSafely(_1: false);
		BattleCamp battleCamp = Singleton<BattleManager>.Instance.mainBattle._0024wXA();
		BattleCamp battleCamp2 = ControllerIdHelper._0024deb(_1);
		m_firstOrAfter.SetToUIStateExtra((battleCamp == battleCamp2) ? "First" : "After");
	}

	public void OnUpdatePlayerTotalDamage()
	{
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_PeakArenaShowDamageTurn);
		if (BattleStaticVar.curTurnNum >= num)
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				IBattleCompStat battleCompStat = Singleton<BattleManager>.Instance.mainBattle._0024ZCd();
				if (battleCompStat != null)
				{
					m_textNum.text = battleCompStat._0024wed(m_userId).ToString();
					m_totalDamageRootUIState.SetActiveSafely(_1: true);
					m_totalDamageRootUIState.SetToUIStateExtra("Show", false, false);
					m_harmState.SetToUIStateExtra("Yellow", false, false);
				}
			}
		}
		else
		{
			m_totalDamageRootUIState.SetActiveSafely(_1: false);
		}
	}

	public void UpdatePlayerReinforceInfo()
	{
		if (!ReinforceHelper._0024kvb() || !ReinforceHelper._0024lvb(m_userLevel))
		{
			m_reinforceGroup.SetActiveSafely(_1: false);
			return;
		}
		m_reinforceGroup.SetActiveSafely(_1: true);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = BattleStaticVar.mainBattle._0024OuC(CurrentControllerId);
		for (int i = 0; i < m_reinforceCtrls.Length; i++)
		{
			BattlePlayerReinforceInfoCtrl battlePlayerReinforceInfoCtrl = m_reinforceCtrls[i];
			if (!(battlePlayerReinforceInfoCtrl == null))
			{
				PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = ((i < list.Count) ? list.get_Item(i) : null);
				battlePlayerReinforceInfoCtrl.InitInfo(reInforceItem);
				battlePlayerReinforceInfoCtrl.UpdateInfo(CurrentControllerId);
			}
		}
	}

	private void EventOnBattleCommandNtf(IEnumerable<IBattleCommand> _1)
	{
		foreach (IBattleCommand item in _1)
		{
			if (CurrentControllerId == item._0024OHd())
			{
				BattleCommandType battleCommandType = item._0024pHd();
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
		m_timeRoot.SetActiveSafely(_1: false);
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

	private void TickPlayerTimeText(float _1)
	{
		m_tempParam += _1;
		if (!(m_tempParam > 1f))
		{
			return;
		}
		m_tempParam--;
		m_battleInputTime--;
		m_timeRoot.SetActiveSafely(_1: true);
		m_timeText.text = m_battleInputTime.ToString();
		if (m_battleInputTime <= 0)
		{
			m_timeRoot.SetActiveSafely(_1: false);
			m_timingFlag = false;
			m_battleInputTime = 0;
			if (m_isNeedBoardCastTimeOutEvent)
			{
				m_isNeedBoardCastTimeOutEvent = false;
				Singleton<EventManager>.Instance._0024VNb(EventID.BattleActorOperatingTimeOut, CurrentControllerId);
			}
		}
	}

	private void EventOnPeakArenaExpressionAck(string _1, int _1)
	{
		if (m_userId == _1)
		{
			ConfigDataBigExpressionInfo configDataBigExpressionInfo = ConfigDataLoader.Instance.GetConfigDataBigExpressionInfo(_1);
			if (configDataBigExpressionInfo != null)
			{
				m_emotionIcon.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_emotionGroup.SetToUIStateExtra("ShowOnce");
			}
		}
	}

	private void EventOnPeakArenaExpressionNtf(string _1, string _1, int _1)
	{
		if (!BattleStaticVar.ForbidEmoji && m_userId == _1)
		{
			ConfigDataBigExpressionInfo configDataBigExpressionInfo = ConfigDataLoader.Instance.GetConfigDataBigExpressionInfo(_1);
			if (configDataBigExpressionInfo != null)
			{
				m_emotionIcon.sprite = AssetUtility.GetSprite(configDataBigExpressionInfo.IconPath);
				m_emotionGroup.SetToUIStateExtra("ShowOnce");
			}
		}
	}

	private void UpdateEmotionShieldInfo()
	{
		if (m_userId == GameStaticVar.gamePlayer._0024ojD())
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
		if (BattleStaticVar.isOnlineBattle && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby && !(m_userId == GameStaticVar.gamePlayer._0024ojD()) && !(m_shieldUIShowTime >= 0f))
		{
			ShowOrHideEmotionShieldUI(_1: true);
		}
	}

	private void ShowOrHideEmotionShieldUI(bool _1)
	{
		m_shieldCancelUIState.SetToUIStateExtra(_1 ? "Show" : "Close");
		m_shieldUIShowTime = -1f;
		if (_1)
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
			ShowOrHideEmotionShieldUI(_1: false);
		}
	}

	private void InitPlayerReinforceInfo()
	{
		if (ReinforceHelper._0024kvb())
		{
			m_reinforceCtrls = new BattlePlayerReinforceInfoCtrl[ConstDefine.ReinforceHeroNum];
			GameObject[] array = new GameObject[3] { m_reinforceTra0, m_reinforceTra1, m_reinforceTra2 };
			for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
			{
				GameObject gameObject = GameObjectUtility.CloneGameObject(m_reinforceItem, array[i].transform);
				m_reinforceCtrls[i] = gameObject.AddPrefabController<BattlePlayerReinforceInfoCtrl>();
				m_reinforceCtrls[i].InitInfo(null);
			}
		}
	}
}

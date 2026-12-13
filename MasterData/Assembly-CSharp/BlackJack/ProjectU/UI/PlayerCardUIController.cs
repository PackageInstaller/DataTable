using System;
using System.Collections.Generic;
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

public sealed class PlayerCardUIController : UIControllerBase
{
	private BusinessCard m_cardInfo;

	private bool m_isMySelf;

	private List<PlayerCardHeroNameUICntroller> m_nameCtrl = new List<PlayerCardHeroNameUICntroller>();

	private List<PlayerCardBadgeUIController> m_badgeCtrl = new List<PlayerCardBadgeUIController>();

	private List<PlayerCardHeroIconUICntroller> m_heroIconCtrl = new List<PlayerCardHeroIconUICntroller>();

	private List<PlayerCardHeroBtnUIController> m_heroBtnCtrl = new List<PlayerCardHeroBtnUIController>();

	private PlayCardPeakAreaUIController m_areaUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./HeadPanel/UnionNameBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unionNameBGImage;

	[AutoBind("./HeadPanel/UnionNameBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unionText;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./HeadPanel/Info/ChangeNameButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeNameButton;

	[AutoBind("./HeadPanel/Info/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_contentInputField;

	[AutoBind("./HeadPanel/Info/SignDetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerSignText;

	[AutoBind("./HeadPanel/Info/AchieveNumber/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_riftAchText;

	[AutoBind("./HeadPanel/Info/NumberOfStars/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_riftText;

	[AutoBind("./HeadPanel/Info/Achievement/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achText;

	[AutoBind("./HeadPanel/Info/TotalCombatPower/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_combatText;

	[AutoBind("./HeadPanel/NameBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./HeadPanel/NameBGImage/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./HeadPanel/LikeImage/TextLight", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lightText;

	[AutoBind("./HeadPanel/Level/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNumText;

	[AutoBind("./HeadPanel/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	[AutoBind("./HeadPanel/Info/AchieveNumber/TopFiveText/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topFiveCombattNum;

	[AutoBind("./HeadPanel/HeadImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameDummy;

	[AutoBind("./HeroName/Name_1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_name_1;

	[AutoBind("./HeroName/Name_2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_name_2;

	[AutoBind("./HeroName/Name_3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_name_3;

	[AutoBind("./HeroName/Name_4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_name_4;

	[AutoBind("./HeroName/Name_5", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_name_5;

	[AutoBind("./HeroButton/HeroButton_1", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_heroButton_1;

	[AutoBind("./HeroButton/HeroButton_2", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_heroButton_2;

	[AutoBind("./HeroButton/HeroButton_3", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_heroButton_3;

	[AutoBind("./HeroButton/HeroButton_4", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_heroButton_4;

	[AutoBind("./HeroButton/HeroButton_5", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_heroButton_5;

	[AutoBind("./HeadPanel/Info/HeroIconGroup/IconGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconGroup1;

	[AutoBind("./HeadPanel/Info/HeroIconGroup/IconGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconGroup2;

	[AutoBind("./HeadPanel/Info/HeroIconGroup/IconGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconGroup3;

	[AutoBind("./HeadPanel/Info/HeroIconGroup/IconGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconGroup4;

	[AutoBind("./HeadPanel/Info/HeroIconGroup/IconGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconGroup5;

	[AutoBind("./HeadPanel/Info/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleButton;

	[AutoBind("./HeadPanel2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headPanel2;

	[AutoBind("./RightBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightBottomGroup;

	[AutoBind("./RightBottomGroup/LayoutGroup/BianGengYingDi", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeMapBtn;

	[AutoBind("./RightBottomGroup/LayoutGroup/LiCheng", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_liCheng;

	[AutoBind("./HeadPanel/Info", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_info;

	[AutoBind("./HeadPanel/BadgeInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeInfo;

	[AutoBind("./Message/SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_switchButton;

	[AutoBind("./HeadPanel/BadgeInfo/LevelGroup/LevelGroup4/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nPriceText;

	[AutoBind("./HeadPanel/BadgeInfo/LevelGroup/LevelGroup3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rPriceText;

	[AutoBind("./HeadPanel/BadgeInfo/LevelGroup/LevelGroup2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_srPriceText;

	[AutoBind("./HeadPanel/BadgeInfo/LevelGroup/LevelGroup1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ssrPriceText;

	[AutoBind("./HeadPanel/BadgeInfo/BadgeValueGroup/Number/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalText;

	[AutoBind("./HeadPanel/BadgeInfo/BadgeValueGroup/Number/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_badgeNumText;

	[AutoBind("./HeadPanel/BadgeInfo/BadgeGroup/Badge1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badge1;

	[AutoBind("./HeadPanel/BadgeInfo/BadgeGroup/Badge2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badge2;

	[AutoBind("./HeadPanel/BadgeInfo/BadgeGroup/Badge3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badge3;

	[AutoBind("./HeadPanel/BadgeInfo/BadgeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeGroup;

	[AutoBind("./HeadPanel/BadgeInfo/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneGroup;

	[AutoBind("./BadgePanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_badgePanelStateController;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnReturn;

	public event Action<string> EventOnChangeSign;

	public event Action<PlayerCardBadgeUIController> EventOnBadgeClicked;

	public event Action<PlayerCardBadgeUIController> EventOnBadgeDetailClicked;

	public event Action<bool> EventOnChangeInfoClicked;

	public event Action<CharSimplestInfo, bool> EventInCharInfo;

	public event Action EventOnShowSelect;

	public UIProcess CreateShowUIProcess(bool _1, bool _1 = true)
	{
		m_badgeInfo.SetActiveSafely(_1);
		m_info.SetActiveSafely(!_1);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Show1", false, true);
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
		if (_1)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_headPanel2, "Show1", false, true);
			CommonUIStateEffectProcess commonUIStateEffectProcess2 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo2);
			commonUIStateEffectProcess.AddChild(commonUIStateEffectProcess2);
		}
		else
		{
			UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_headPanel2, "Close1", true, true);
			CommonUIStateEffectProcess commonUIStateEffectProcess3 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo3);
			commonUIStateEffectProcess.AddChild(commonUIStateEffectProcess3);
		}
		return commonUIStateEffectProcess;
	}

	public UIProcess CreateCloseUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", false, true);
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
		if (_1)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_headPanel2, "Close1", false, true);
			CommonUIStateEffectProcess commonUIStateEffectProcess2 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo2);
			commonUIStateEffectProcess.AddChild(commonUIStateEffectProcess2);
		}
		return commonUIStateEffectProcess;
	}

	public bool IsPeakPanelOpen()
	{
		return m_headPanel2.CheckCurrentUIState("Show1");
	}

	public void ShowOrClosePeakPanel(bool _1, bool _1)
	{
		if (_1)
		{
			m_headPanel2.SetToUIStateExtra("Show1", _1, false);
		}
		else
		{
			m_headPanel2.SetToUIStateExtra("Close1", _1, false);
		}
	}

	public void UpdateView(BusinessCard _1)
	{
		m_cardInfo = _1;
		m_isMySelf = m_cardInfo.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024PeD());
		UpdateInfo();
		UpdateCharacterName();
		UpdateCharacterHeadLst();
		UpdatePeakArea();
		UpdateRightCornerButtonState();
	}

	public void UpdateInfo()
	{
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(m_cardInfo.Summary.HeadIcon);
		m_headImage.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
		m_levelNumText.text = m_cardInfo.Summary.Level.ToString();
		m_nameText.text = m_cardInfo.Summary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, m_cardInfo.Summary.EquipTitleId);
		UIUtility.SetPlayerHeadIcon(m_cardInfo.Summary, m_headImage, null, m_headFrameDummy.transform);
		m_achText.text = m_cardInfo.CardInfo.MissionAchievementCount.ToString();
		m_combatText.text = m_cardInfo.CardInfo.BattlePower.ToString();
		m_riftText.text = m_cardInfo.CardInfo.RiftStars.ToString();
		m_riftAchText.text = m_cardInfo.CardInfo.RiftAchievementCount.ToString();
		m_playerSignText.text = m_cardInfo.CardInfo.CardInfoSet.Desc;
		bool flag = m_playerContext.GamePlayer._0024PeD() == m_cardInfo.Summary.UserId;
		m_changeNameButton.SetActiveSafely(flag);
		int num = 0;
		foreach (CharSimplestInfo character in m_cardInfo.CardInfo.Characters)
		{
			num += character.BattlePower;
		}
		m_topFiveCombattNum.text = num.ToString();
		PlayerSignUpdateEnd();
		bool flag2 = !string.IsNullOrEmpty(m_cardInfo.Summary.GuildName);
		m_unionNameBGImage.SetToUIStateExtra(flag2 ? "normal" : "gray");
		if (flag2)
		{
			m_unionText.text = m_cardInfo.Summary.GuildName;
		}
		int num2 = (m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_N) ? m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_N) : 0);
		int num3 = (m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_R) ? m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_R) : 0);
		int num4 = (m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_SR) ? m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_SR) : 0);
		int num5 = (m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_SSR) ? m_cardInfo.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_SSR) : 0);
		m_nPriceText.text = num2.ToString();
		m_rPriceText.text = num3.ToString();
		m_srPriceText.text = num4.ToString();
		m_ssrPriceText.text = num5.ToString();
		m_totalText.text = m_cardInfo.CardInfo.UnlockBadgeCount.ToString();
		UpdateBadgePanel();
		bool flag3 = m_cardInfo.Summary.UserId == GameStaticVar.gamePlayer._0024PeD();
		m_battleButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag3 ? "SetUp" : "Normal");
	}

	public void UpdateBadgePanel()
	{
		bool flag = true;
		foreach (PlayerCardBadgeUIController item in m_badgeCtrl)
		{
			int num = ((m_cardInfo.CardInfo.EquipBadges.Count > item.Index) ? m_cardInfo.CardInfo.EquipBadges.get_Item(item.Index).Key : 0);
			flag &= num == 0;
			item.UpdateView(num, m_isMySelf);
		}
		m_badgeGroup.SetActiveSafely(m_isMySelf || !flag);
		m_noneGroup.SetActiveSafely(!m_isMySelf && flag);
	}

	private void UpdateCharacterName()
	{
		bool flag = m_cardInfo.Summary.UserId.Equals(m_playerContext.GamePlayer._0024PeD());
		for (int i = 0; i < m_nameCtrl.Count; i++)
		{
			CharSimplestInfo simpleInfoByIndex = GetSimpleInfoByIndex(i);
			m_nameCtrl.get_Item(i).UpdateView(simpleInfoByIndex);
		}
		for (int j = 0; j < m_heroBtnCtrl.Count; j++)
		{
			CharSimplestInfo simpleInfoByIndex2 = GetSimpleInfoByIndex(j);
			m_heroBtnCtrl.get_Item(j).UpdateView(simpleInfoByIndex2, j, flag);
		}
	}

	private CharSimplestInfo GetSimpleInfoByIndex(int _1)
	{
		CharSimplestInfo value = null;
		if (m_cardInfo.CardInfo.DisplayCharacterDic.TryGetValue((BusinessCardDisPlayCharacterSite)_1, out value) && value.CharId != 0)
		{
			return value;
		}
		return null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnCloseCb);
		m_switchButton.onClick.AddListener(OnSwitchInfoClicked);
		Transform[] array = new Transform[5] { m_name_1, m_name_2, m_name_3, m_name_4, m_name_5 };
		for (int i = 0; i < array.Length; i++)
		{
			PlayerCardHeroNameUICntroller item = GameObjectUtility.AddControllerToGameObject<PlayerCardHeroNameUICntroller>(array[i].gameObject);
			m_nameCtrl.Add(item);
		}
		m_changeNameButton.onClick.AddListener(ChangeSignCb);
		m_contentInputField.onEndEdit.AddListener(delegate
		{
			OnPlayerSignEditEnd(m_contentInputField);
		});
		Button[] array2 = new Button[5] { m_heroButton_1, m_heroButton_2, m_heroButton_3, m_heroButton_4, m_heroButton_5 };
		for (int i = 0; i < array2.Length; i++)
		{
			PlayerCardHeroBtnUIController playerCardHeroBtnUIController = GameObjectUtility.AddControllerToGameObject<PlayerCardHeroBtnUIController>(array2[i].gameObject);
			playerCardHeroBtnUIController.EventOnShowSimpleInfo += OnClickActor;
			m_heroBtnCtrl.Add(playerCardHeroBtnUIController);
		}
		array2 = new Button[5] { m_iconGroup1, m_iconGroup2, m_iconGroup3, m_iconGroup4, m_iconGroup5 };
		for (int i = 0; i < array2.Length; i++)
		{
			PlayerCardHeroIconUICntroller playerCardHeroIconUICntroller = GameObjectUtility.AddControllerToGameObject<PlayerCardHeroIconUICntroller>(array2[i].gameObject);
			playerCardHeroIconUICntroller.EventOnShowSimpleInfo += OnHeroShowSimpleInfo;
			m_heroIconCtrl.Add(playerCardHeroIconUICntroller);
		}
		m_areaUIController = GameObjectUtility.AddControllerToGameObject<PlayCardPeakAreaUIController>(m_headPanel2.gameObject);
		GameObject[] array3 = new GameObject[3] { m_badge1, m_badge2, m_badge3 };
		for (int num = 0; num < array3.Length; num++)
		{
			PlayerCardBadgeUIController playerCardBadgeUIController = GameObjectUtility.AddControllerToGameObject<PlayerCardBadgeUIController>(array3[num]);
			playerCardBadgeUIController.SetButtonClickListener("m_button", OnBadgeButtonClicked);
			playerCardBadgeUIController.Init(num);
			m_badgeCtrl.Add(playerCardBadgeUIController);
		}
	}

	private void UpdateCharacterHeadLst()
	{
		List<CharSimplestInfo> characters = m_cardInfo.CardInfo.Characters;
		bool flag = m_cardInfo.Summary.UserId.Equals(m_playerContext.GamePlayer._0024PeD());
		for (int i = 0; i < m_heroIconCtrl.Count; i++)
		{
			CharSimplestInfo charSimplestInfo = ((i < characters.Count) ? characters.get_Item(i) : null);
			m_heroIconCtrl.get_Item(i).UpdateView(charSimplestInfo, flag);
		}
	}

	private void UpdatePeakArea()
	{
		PlayerBusinessCardInfo cardInfo = m_cardInfo.CardInfo;
		int selectedPeakArenaIndex = cardInfo.SelectedPeakArenaIndex;
		bool num = cardInfo.PeakArenaInfos.Count != 0 && selectedPeakArenaIndex >= 0 && cardInfo.PeakArenaInfos.get_Item(selectedPeakArenaIndex) != null;
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PeakArena, _1: false);
		if ((num & flag) && !m_badgePanelStateController.CheckCurrentUIState("Show"))
		{
			ShowOrClosePeakPanel(true, true);
			m_areaUIController.UpdateView(m_cardInfo);
		}
		else
		{
			ShowOrClosePeakPanel(false, true);
		}
	}

	private void UpdateRightCornerButtonState()
	{
		if (m_isMySelf)
		{
			bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DiyMap, _1: false);
			bool flag2 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TiandiJourneyMilestone, _1: false);
			m_rightBottomGroup.SetToUIStateExtra((flag | flag2) ? "BianGengYingDi" : "DianFengZhenRong");
			m_liCheng.SetActiveSafely(flag2);
			m_changeMapBtn.SetActiveSafely(flag);
		}
		else
		{
			m_rightBottomGroup.SetToUIStateExtra("DianFengZhenRong");
		}
	}

	private void OnPlayerSignEditEnd(InputField _1)
	{
		if (_1.IsActive() && _1.text.Length > 0 && EventOnChangeSign != null)
		{
			EventOnChangeSign(_1.text);
		}
	}

	public void PlayerSignUpdateSuccess(string _1)
	{
		m_playerSignText.text = _1;
		PlayerSignUpdateEnd();
	}

	public void PlayerSignUpdateEnd()
	{
		m_contentInputField.SetActiveSafely(_1: false);
		m_playerSignText.SetActiveSafely(_1: true);
	}

	private void ChangeSignCb()
	{
		m_playerSignText.gameObject.SetActive(value: false);
		m_contentInputField.SetActiveSafely(_1: true);
		m_contentInputField.ActivateInputField();
	}

	private void OnCloseCb()
	{
		if (EventOnReturn != null)
		{
			EventOnReturn();
		}
	}

	private void OnClickActor(CharSimplestInfo _1, int _1)
	{
		OnHeroShowSimpleInfo(_1, _1: true);
	}

	private void OnHeroShowSimpleInfo(CharSimplestInfo _1, bool _1 = false)
	{
		if (_1 == null)
		{
			if (EventOnShowSelect != null)
			{
				EventOnShowSelect();
			}
		}
		else if (EventInCharInfo != null)
		{
			EventInCharInfo(_1, _1);
		}
	}

	private void OnSwitchInfoClicked()
	{
		m_info.SetActiveSafely(!m_info.activeSelf);
		m_badgeInfo.SetActiveSafely(!m_badgeInfo.activeSelf);
		if (EventOnChangeInfoClicked != null)
		{
			EventOnChangeInfoClicked(m_badgeInfo.activeSelf);
		}
	}

	private void OnBadgeButtonClicked(UIControllerBase _1)
	{
		PlayerCardBadgeUIController playerCardBadgeUIController = _1 as PlayerCardBadgeUIController;
		if (m_isMySelf)
		{
			if (EventOnBadgeClicked != null && playerCardBadgeUIController != null)
			{
				EventOnBadgeClicked(playerCardBadgeUIController);
			}
		}
		else if (EventOnBadgeDetailClicked != null && playerCardBadgeUIController != null)
		{
			EventOnBadgeDetailClicked(playerCardBadgeUIController);
		}
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultiTeamHubNestCoopTeamInfo : UIModule
{
	private const string IMG_BOSS_ICON = "IMG_BOSS_ICON";

	private const string TXT_BOSS_NAME = "TXT_BOSS_NAME";

	private const string TXT_LEVEL = "TXT_LEVEL";

	private const string ACTIVE_FRIEND_GO = "ACTIVE_FRIEND_GO";

	private const string TXT_DIFF = "TXT_DIFF";

	private const string IMG_DIFF = "IMG_DIFF";

	private const string ON_CLICK_ENTER = "ON_CLICK_ENTER";

	private const string ON_CLICK_FULL = "ON_CLICK_FULL";

	private const string ON_CLICK_UNCONDITION = "ON_CLICK_UNCONDITION";

	private const string ACTIVE_BTN_ENTER = "ACTIVE_BTN_ENTER";

	private const string ACTIVE_BTN_FULL = "ACTIVE_BTN_FULL";

	private const string ACTIVE_BTN_UNCONDITION = "ACTIVE_BTN_UNCONDITION";

	private const string TXT_RECOMMAND_ELEMENT = "TXT_RECOMMAND_ELEMENT";

	private const string IMG_BOSS_MAIN_BG = "IMG_BOSS_MAIN_BG";

	private const string IMG_BOSS_BUTTOM_BG = "IMG_BOSS_BUTTOM_BG";

	private const string ON_CLICK_CARD = "ON_CLICK_CARD";

	private const string COLOR_BOSS_BOTTOM_BG = "COLOR_BOSS_BOTTOM_BG";

	private const string IMG_LEVEL_BG = "IMG_LEVEL_BG";

	private const string COLOR_IMG_FX = "COLOR_IMG_FX";

	private const string ACTIVE_SPECAIL_FX = "active_SpecailFx";

	private const string ACTIVE_NORMAL_FX = "active_NormalFx";

	private LRawImageBinderWrap<string> m_imgBossIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtBossName;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private GameObjectBinderWrapBool m_activeFriendGo;

	private LTextMeshProUGUIBinderWrap<string> m_txtDiff;

	private LImageBinderWrap<string> m_imgDiff;

	private LButtonBinderWrap<UnityAction> m_onClickEnter;

	private LButtonBinderWrap<UnityAction> m_onClickFull;

	private LButtonBinderWrap<UnityAction> m_onClickUncondition;

	private GameObjectBinderWrapBool m_activeBtnEnter;

	private GameObjectBinderWrapBool m_activeBtnFull;

	private GameObjectBinderWrapBool m_activeBtnUncondition;

	private LTextMeshProUGUIBinderWrap<string> m_txtRecommandElement;

	private LRawImageBinderWrap<string> m_imgBossMainBg;

	private LImageBinderWrap<string> m_imgBossButtomBg;

	private LButtonBinderWrap<UnityAction> m_onClickCard;

	private LImageBinderWrapColor m_colorBossBottomBg;

	private LImageBinderWrap<string> m_imgLevelBg;

	private LImageBinderWrapColor m_colorImgFx;

	private GameObjectBinderWrapBool m_activeSpecailFx;

	private GameObjectBinderWrapBool m_activeNormalFx;

	private const string HUB_NEST_COOP_CELL_FX_COMP = "hubNestCoopCellFxComp";

	private const string ANIMATOR_CARD = "animator_card";

	private const string ANIM_INFO = "anim_Info";

	private const string RECT_BOARD = "rect_board";

	private const string LIST_STAR = "list_star";

	private const string LIST_ELEMENT = "list_element";

	private const string LIST_PLAYER_HEAD = "list_playerHead";

	private HubNestCoopCellFxComp m_hubNestCoopCellFxComp;

	private Animator m_animatorCard;

	private Animation m_animInfo;

	private RectTransform m_rectBoard;

	private LList m_listStar;

	private LList m_listElement;

	private LList m_listPlayerHead;

	public TempNestCoopTeamInfo m_TeamInfo;

	private bool m_bIsAbleToJoin;

	public Action<int> m_IndexAction;

	public Action<Transform, int, int> m_ShowPlayerInfo;

	private LList playerHeadList;

	private TableComponent<CellMultiTeamHubPlayerHead> m_TablePlayerHead;

	private TableComponent<CellRecElement> m_TableRecElement;

	private bool playSelectedAnim;

	private string selected2Normal = "Disabled";

	private string normal2Selected = "Pressed";

	private int[] recElem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_hubNestCoopCellFxComp = bind.GetComponent<HubNestCoopCellFxComp>("hubNestCoopCellFxComp");
		m_animatorCard = bind.GetComponent<Animator>("animator_card");
		m_animInfo = bind.GetComponent<Animation>("anim_Info");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_listStar = bind.GetComponent<LList>("list_star");
		m_listElement = bind.GetComponent<LList>("list_element");
		m_listPlayerHead = bind.GetComponent<LList>("list_playerHead");
		m_imgBossIcon = new LRawImageBinderWrap<string>("IMG_BOSS_ICON", bind);
		m_txtBossName = new LTextMeshProUGUIBinderWrap<string>("TXT_BOSS_NAME", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("TXT_LEVEL", bind);
		m_activeFriendGo = new GameObjectBinderWrapBool("ACTIVE_FRIEND_GO", bind);
		m_txtDiff = new LTextMeshProUGUIBinderWrap<string>("TXT_DIFF", bind);
		m_imgDiff = new LImageBinderWrap<string>("IMG_DIFF", bind);
		m_onClickEnter = new LButtonBinderWrap<UnityAction>("ON_CLICK_ENTER", bind);
		m_onClickFull = new LButtonBinderWrap<UnityAction>("ON_CLICK_FULL", bind);
		m_onClickUncondition = new LButtonBinderWrap<UnityAction>("ON_CLICK_UNCONDITION", bind);
		m_activeBtnEnter = new GameObjectBinderWrapBool("ACTIVE_BTN_ENTER", bind);
		m_activeBtnFull = new GameObjectBinderWrapBool("ACTIVE_BTN_FULL", bind);
		m_activeBtnUncondition = new GameObjectBinderWrapBool("ACTIVE_BTN_UNCONDITION", bind);
		m_txtRecommandElement = new LTextMeshProUGUIBinderWrap<string>("TXT_RECOMMAND_ELEMENT", bind);
		m_imgBossMainBg = new LRawImageBinderWrap<string>("IMG_BOSS_MAIN_BG", bind);
		m_imgBossButtomBg = new LImageBinderWrap<string>("IMG_BOSS_BUTTOM_BG", bind);
		m_onClickCard = new LButtonBinderWrap<UnityAction>("ON_CLICK_CARD", bind);
		m_colorBossBottomBg = new LImageBinderWrapColor("COLOR_BOSS_BOTTOM_BG", bind);
		m_imgLevelBg = new LImageBinderWrap<string>("IMG_LEVEL_BG", bind);
		m_colorImgFx = new LImageBinderWrapColor("COLOR_IMG_FX", bind);
		m_activeSpecailFx = new GameObjectBinderWrapBool("active_SpecailFx", bind);
		m_activeNormalFx = new GameObjectBinderWrapBool("active_NormalFx", bind);
	}

	public override void Created()
	{
		m_txtRecommandElement.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_6");
		playerHeadList = m_listPlayerHead;
		LList lList = playerHeadList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPlayerHead));
		m_TablePlayerHead = AddComponent<TableComponent<CellMultiTeamHubPlayerHead>>();
		m_TableRecElement = AddComponent<TableComponent<CellRecElement>>();
		m_onClickCard.Add = OnClickCard;
		m_onClickEnter.Add = OnClickEnter;
		m_onClickFull.Add = OnClickFull;
		m_onClickUncondition.Add = OnClickUncondition;
		m_listElement.onAddHandler = OnRecElementAddCell;
		RegisterEvents();
	}

	public void RegisterEvents()
	{
	}

	public void UnRegisterEvents()
	{
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		LList lList = playerHeadList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPlayerHead));
		playSelectedAnim = false;
	}

	public void SetData(TempNestCoopTeamInfo info)
	{
		m_TeamInfo = info;
		RefreshInfo();
		SetSelectedAnim(isSelected: false, force: true);
	}

	public void RefreshInfo()
	{
		int levelId = m_TeamInfo.levelId;
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(levelId);
		if (data == null)
		{
			MJLog.LogError("NestCoopLevel中不存在配置：{0}", levelId);
			return;
		}
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyID);
		if (data2 == null)
		{
			MJLog.LogError("nestCoopLevel_{0} - Enemy中不存在配置：{1}", levelId, data.enemyID);
			return;
		}
		TDNestcoopDifficultShow data3 = TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(data.difficulty);
		m_txtBossName.Value = data2.name.value;
		TDPet data4 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data2.GetBasePetId());
		if (data4 != null)
		{
			ref LRawImageBinderWrap<string> imgBossIcon = ref m_imgBossIcon;
			string[] kiboMultiTeamHubCardIcon = data4.kiboMultiTeamHubCardIcon;
			imgBossIcon.Value = ((kiboMultiTeamHubCardIcon != null) ? kiboMultiTeamHubCardIcon[0] : null);
			ref LRawImageBinderWrap<string> imgBossMainBg = ref m_imgBossMainBg;
			string[] kiboMultiTeamHubCardBg = data4.kiboMultiTeamHubCardBg;
			imgBossMainBg.Value = ((kiboMultiTeamHubCardBg != null) ? kiboMultiTeamHubCardBg[0] : null);
			if (ColorUtility.TryParseHtmlString(data4.kiboMultiTeamHubCardFv, out var color))
			{
				m_colorBossBottomBg.Value = color;
				m_colorImgFx.Value = color;
			}
		}
		string value = "Icon/Explore/tex_explore_word_tipsrewards0" + data.difficulty;
		string value2 = StringTool.Format("Assets/Arts/UI/Page/NestCoop/tex_nestcoopteamup_bg_level_0{0}.png", data.difficulty.ToString());
		m_imgDiff.Value = value;
		m_imgLevelBg.Value = value2;
		m_txtDiff.Value = data3.name2.value;
		m_txtLevel.Value = data.enemyLv.ToString();
		List<int> element = data2.element;
		SetRecElement(element);
		m_listStar.totalCount = data.starTier;
		m_listStar.ReloadData();
		playerHeadList.totalCount = 3;
		playerHeadList.ReloadData();
		m_activeFriendGo.Value = false;
		bool conditionFulfill = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_IsFulfillTierCondition(data.starTier);
		bool full = m_TeamInfo.playerIdList.Count == 3;
		RefreshBtnState(conditionFulfill, full);
		int elementType = ((element != null && element.Count > 0) ? element.get_Item(0) : 0);
		int starTier = data.starTier;
		m_hubNestCoopCellFxComp.SetEffectInfo(elementType, starTier);
		PlayShowAnim();
	}

	private void UpdateFriendState()
	{
		bool value = false;
		FriendStore store = StoreManager.GetStore<FriendStore>();
		List<int> playerIdList = m_TeamInfo.playerIdList;
		for (int i = 0; i < playerIdList.Count; i++)
		{
			if (store.GetIsFriend(playerIdList.get_Item(i)))
			{
				value = true;
				break;
			}
		}
		m_activeFriendGo.Value = value;
	}

	private void RefreshBtnState(bool conditionFulfill, bool full)
	{
		m_activeBtnUncondition.Value = !conditionFulfill;
		m_activeBtnFull.Value = conditionFulfill & full;
		m_bIsAbleToJoin = conditionFulfill && !full;
		m_activeBtnEnter.Value = m_bIsAbleToJoin;
	}

	private void OnAddPlayerHead(GameObject go, int index, bool isAnim)
	{
		CellMultiTeamHubPlayerHead cellMultiTeamHubPlayerHead = m_TablePlayerHead.Spawn(go, index);
		int num = 0;
		List<int> playerIdList = m_TeamInfo.playerIdList;
		if (index < playerIdList.Count)
		{
			num = playerIdList.get_Item(index);
		}
		cellMultiTeamHubPlayerHead.SetPlayerInfo(num, m_TeamInfo.leaderPlayerId == num);
		cellMultiTeamHubPlayerHead.SetClickHandler(OnClickPlayerHead);
	}

	private void OnClickPlayerHead(int playerId)
	{
		if (playerId == 0)
		{
			if (IsAbleToJoin())
			{
				OnClickEnter();
			}
		}
		else
		{
			m_ShowPlayerInfo?.Invoke(m_rectBoard, m_TeamInfo.teamId, playerId);
		}
	}

	private void OnRefreshFriendIDList(EFriendStoreEvent id, VarList var)
	{
	}

	public void PlayShowAnim()
	{
		m_animInfo.Play("anim_nestcoop_cell_showinit");
	}

	public void PlayHideAnim()
	{
		m_animInfo.Play("anim_nestcoop_cell_hide");
		SetSelectedAnim(isSelected: false);
	}

	public bool IsAbleToJoin()
	{
		return m_bIsAbleToJoin;
	}

	public void SetSelectedAnim(bool isSelected, bool force = false)
	{
		if ((playSelectedAnim != isSelected) | force)
		{
			playSelectedAnim = isSelected;
			m_animatorCard.ResetTrigger(normal2Selected);
			m_animatorCard.ResetTrigger(selected2Normal);
			if (playSelectedAnim)
			{
				m_animatorCard.SetTrigger(normal2Selected);
			}
			else
			{
				m_animatorCard.SetTrigger(selected2Normal);
			}
			UpdateCardEffects(isSelected);
		}
	}

	public void UpdateCardEffects(bool playSpecialEffect)
	{
		m_activeSpecailFx.Value = playSpecialEffect;
		m_activeNormalFx.Value = !playSpecialEffect;
		if (playSpecialEffect)
		{
			m_hubNestCoopCellFxComp.UpdateEffect();
		}
	}

	private void SetRecElement(List<int> enemyEleList)
	{
		List<int> recElementList = StoreManager.GetStore<NestCoopStore>().GetRecElementList(enemyEleList);
		recElem = new int[2];
		recElem[0] = recElementList.get_Item(0);
		recElem[1] = recElementList.get_Item(1);
		m_listElement.totalCount = 2;
		m_listElement.ReloadData();
	}

	private void OnRecElementAddCell(GameObject go, int index, bool isAnim)
	{
		m_TableRecElement.Spawn(go, index).Refresh(recElem[index]);
	}

	private void OnClickCard()
	{
		m_IndexAction?.Invoke(m_TeamInfo.teamId);
	}

	public void OnClickEnter()
	{
		if (MultiTeamManager.IsInMultiTeam())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("multiteamhub_nestcoop_ui_8"));
			return;
		}
		if (AzurWorld.NestCoopMgr.NeedGuide())
		{
			AzurWorld.NestCoopMgr.ShowGuideTip();
			return;
		}
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		if (!store.bFake)
		{
			AzurWorld.MultiTeamMgr.ReqEnterTeam(m_TeamInfo.teamId, MultiTeamApplySrc.Platform);
		}
		else
		{
			store.NestCoop_OnJoinTeamFailed((uint)m_TeamInfo.teamId);
		}
	}

	private void OnClickFull()
	{
	}

	private void OnClickUncondition()
	{
	}
}

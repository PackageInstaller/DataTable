using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellBattlePassReward : UIModule
{
	private static class RewardBgStr
	{
		public const string NormalBg = "UI/Icon/BattlePass/tex_battlepass_bg_11_up";

		public const string NormalGainableBg = "UI/Icon/BattlePass/tex_battlepass_bg_27_up";

		public const string SpecialNormalBg = "UI/Icon/BattlePass/tex_battlepass_bg_17_preview_up";

		public const string SpecialNormalGainableBg = "UI/Icon/BattlePass/tex_battlepass_bg_25_pickup_up";

		public const string UpgradeBg = "UI/Icon/BattlePass/tex_battlepass_bg_11_down";

		public const string UpgradeGainableBg = "UI/Icon/BattlePass/tex_battlepass_bg_27_down";

		public const string UpgradeLockedBg = "UI/Icon/BattlePass/tex_battlepass_bg_11_down_02";

		public const string SpecialUpgradeBg = "UI/Icon/BattlePass/tex_battlepass_bg_17_preview_down";

		public const string SpecialUpgradeGainableBg = "UI/Icon/BattlePass/tex_battlepass_bg_25_pickup_down";

		public const string SpecialUpgradeLockedBg = "UI/Icon/BattlePass/tex_battlepass_bg_17_preview_down_02";
	}

	protected const string ON_CLICK_GET_NORMAL = "onClickGetNormal";

	protected const string ON_CLICK_GET_PREMIUM = "onClickGetPremium";

	protected const string TXT_LEVEL = "txtLevel";

	protected const string ACTIVE_NORMAL_GAIN = "activeNormalGain";

	protected const string ACTIVE_PREMIUM_GAIN = "activePremiumGain";

	protected const string ACTIVE_LOCK = "activeLock";

	protected const string ACTIVE_NORMAL_GET_BTN = "activeNormalGetBtn";

	protected const string ACTIVE_PREMIUM_GET_BTN = "activePremiumGetBtn";

	protected const string ACTIVE_FG_GAINABLE = "activeFgGainable";

	protected const string ACTIVE_NORMAL_VX = "activeNormalVx";

	protected const string ACTIVE_PREMIUM_VX = "activePremiumVx";

	protected const string IMG_BG_UP = "imgBgUp";

	protected const string IMG_BG_DOWN = "imgBgDown";

	protected const string ACTIVE_ART_TXT = "activeArtTxt";

	protected const string COLOR_LEVEL = "color_level";

	protected const string COLOR_LEVEL_DECO = "color_level_deco";

	protected const string ACTIVE_SPECIAL_ART_TXT = "activeSpecialArtTxt";

	protected LButtonBinderWrap<UnityAction> m_onClickGetNormal;

	protected LButtonBinderWrap<UnityAction> m_onClickGetPremium;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected GameObjectBinderWrapBool m_activeNormalGain;

	protected GameObjectBinderWrapBool m_activePremiumGain;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeNormalGetBtn;

	protected GameObjectBinderWrapBool m_activePremiumGetBtn;

	protected GameObjectBinderWrapBool m_activeFgGainable;

	protected GameObjectBinderWrapBool m_activeNormalVx;

	protected GameObjectBinderWrapBool m_activePremiumVx;

	protected LImageBinderWrap<string> m_imgBgUp;

	protected LImageBinderWrap<string> m_imgBgDown;

	protected GameObjectBinderWrapBool m_activeArtTxt;

	protected LTextMeshProUGUIBinderWrapColor m_colorLevel;

	protected LTextMeshProUGUIBinderWrapColor m_colorLevelDeco;

	protected GameObjectBinderWrapBool m_activeSpecialArtTxt;

	protected const string ANIM_PREMIUM_GAINED = "animPremiumGained";

	protected const string ANIM_NORMAL_GAINED = "animNormalGained";

	protected const string PREMIUM_RED_DOT = "premiumRedDot";

	protected const string NORMAL_RED_DOT = "normalRedDot";

	protected const string NORMAL_REWARD_LIST = "normalRewardList";

	protected const string UPGRADE_REWARD_LIST = "upgradeRewardList";

	protected Animation m_animPremiumGained;

	protected Animation m_animNormalGained;

	protected RectTransform m_premiumRedDot;

	protected RectTransform m_normalRedDot;

	protected LList m_normalRewardList;

	protected LList m_upgradeRewardList;

	private LList listNormalRewardList;

	private TableComponent<CellBattlePassRewardIcon> m_TableNormalReward;

	private LList listUpgradeRewardList;

	private TableComponent<CellBattlePassRewardIcon_Gold> m_TableUpgradeReward;

	private LayoutElement m_cachedLayoutElement;

	private RectTransform m_cachedRectTransform;

	private uint m_cacheRewardCfgId;

	private int m_cacheLevel;

	private bool m_isConstSpecialReward;

	private bool m_isSpecialReward;

	private bool m_isNormalGainable;

	private bool m_isPremiumGainable;

	private bool m_isNormalGained;

	private bool m_isPremiumGained;

	private List<List<int>> m_cacheNormalRewards = new List<List<int>>();

	private List<List<int>> m_cacheUpgradeRewards = new List<List<int>>();

	private string m_cacheNormalRedStr;

	private string m_cachePremiumRedStr;

	private bool m_redDotBound;

	private bool m_redDotBindPending;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public LayoutElement CachedLayoutElement => m_cachedLayoutElement;

	public RectTransform CachedRectTransform => m_cachedRectTransform;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animPremiumGained = bind.GetComponent<Animation>("animPremiumGained");
		m_animNormalGained = bind.GetComponent<Animation>("animNormalGained");
		m_premiumRedDot = bind.GetComponent<RectTransform>("premiumRedDot");
		m_normalRedDot = bind.GetComponent<RectTransform>("normalRedDot");
		m_normalRewardList = bind.GetComponent<LList>("normalRewardList");
		m_upgradeRewardList = bind.GetComponent<LList>("upgradeRewardList");
		m_onClickGetNormal = new LButtonBinderWrap<UnityAction>("onClickGetNormal", bind);
		m_onClickGetPremium = new LButtonBinderWrap<UnityAction>("onClickGetPremium", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txtLevel", bind);
		m_activeNormalGain = new GameObjectBinderWrapBool("activeNormalGain", bind);
		m_activePremiumGain = new GameObjectBinderWrapBool("activePremiumGain", bind);
		m_activeLock = new GameObjectBinderWrapBool("activeLock", bind);
		m_activeNormalGetBtn = new GameObjectBinderWrapBool("activeNormalGetBtn", bind);
		m_activePremiumGetBtn = new GameObjectBinderWrapBool("activePremiumGetBtn", bind);
		m_activeFgGainable = new GameObjectBinderWrapBool("activeFgGainable", bind);
		m_activeNormalVx = new GameObjectBinderWrapBool("activeNormalVx", bind);
		m_activePremiumVx = new GameObjectBinderWrapBool("activePremiumVx", bind);
		m_imgBgUp = new LImageBinderWrap<string>("imgBgUp", bind);
		m_imgBgDown = new LImageBinderWrap<string>("imgBgDown", bind);
		m_activeArtTxt = new GameObjectBinderWrapBool("activeArtTxt", bind);
		m_colorLevel = new LTextMeshProUGUIBinderWrapColor("color_level", bind);
		m_colorLevelDeco = new LTextMeshProUGUIBinderWrapColor("color_level_deco", bind);
		m_activeSpecialArtTxt = new GameObjectBinderWrapBool("activeSpecialArtTxt", bind);
	}

	public override void Created()
	{
		m_cachedLayoutElement = gameObject.GetComponent<LayoutElement>();
		m_cachedRectTransform = gameObject.GetComponent<RectTransform>();
		listNormalRewardList = m_normalRewardList;
		m_TableNormalReward = AddComponent<TableComponent<CellBattlePassRewardIcon>>();
		LList lList = listNormalRewardList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddNormalReward));
		LList lList2 = listNormalRewardList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteNormalReward));
		listUpgradeRewardList = m_upgradeRewardList;
		m_TableUpgradeReward = AddComponent<TableComponent<CellBattlePassRewardIcon_Gold>>();
		LList lList3 = listUpgradeRewardList;
		lList3.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList3.onAddHandler, new Action<GameObject, int, bool>(OnList_AddUpgradeReward));
		LList lList4 = listUpgradeRewardList;
		lList4.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList4.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteUpgradeReward));
		m_onClickGetNormal.Add = OnClickGetNormal;
		m_onClickGetPremium.Add = OnClickGetPremium;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.RewardsGainStateUpdate, OnRewardStateUpdate);
	}

	public override void OnClose()
	{
		UnRegisterRedDot();
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.RewardsGainStateUpdate, OnRewardStateUpdate);
		base.OnClose();
	}

	public void SetData(uint rewardCfgId, bool isConstSpecialReward = false)
	{
		m_cacheRewardCfgId = rewardCfgId;
		m_isConstSpecialReward = isConstSpecialReward;
		TDBattlePassReward data = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)m_cacheRewardCfgId);
		m_isSpecialReward = data.special == 1;
		m_cacheLevel = data.level;
		m_txtLevel.Value = $"{m_cacheLevel}";
		string htmlString = (m_isSpecialReward ? "#fff8d4" : "#B3904B");
		string htmlString2 = (m_isSpecialReward ? "#fff8d4" : "#C3A977");
		ColorUtility.TryParseHtmlString(htmlString, out var color);
		ColorUtility.TryParseHtmlString(htmlString2, out var color2);
		m_colorLevel.Value = color;
		m_colorLevelDeco.Value = color2;
		RegisterRedDot();
		ResetVXState();
		UpdateState();
		m_cacheNormalRewards.Clear();
		m_cacheUpgradeRewards.Clear();
		data.commonReward.ToListList(ref m_cacheNormalRewards);
		data.advancedReward.ToListList(ref m_cacheUpgradeRewards);
		RefreshNormalRewardList(m_cacheNormalRewards.Count);
		RefreshUpgradeRewardList(m_cacheUpgradeRewards.Count);
	}

	private void OnRewardStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		UpdateState(updateVx: true);
	}

	private void UpdateState(bool updateVx = false)
	{
		if (m_cacheRewardCfgId == 0)
		{
			return;
		}
		bool flag = false;
		if (m_cacheLevel != 0)
		{
			flag = store.HasGainRewardByLevel(m_cacheLevel, isPremium: true);
		}
		bool flag2 = !store.HasBuyPremium() && !flag;
		m_activeLock.Value = flag2;
		if (m_cacheLevel == 0)
		{
			return;
		}
		bool flag3 = (m_isNormalGained = store.HasGainRewardByLevel(m_cacheLevel, isPremium: false));
		m_isPremiumGained = flag;
		if (updateVx)
		{
			bool value = m_activePremiumGain.Value;
			bool value2 = m_activeNormalGain.Value;
			if (flag && !value)
			{
				PlayVx(isPremium: true);
			}
			if (flag3 && !value2)
			{
				PlayVx(isPremium: false);
			}
		}
		m_activePremiumGain.Value = flag;
		m_activeNormalGain.Value = flag3;
		m_isNormalGainable = store.CheckIsAbleToGainByLevel(m_cacheLevel, isPremium: false);
		m_isPremiumGainable = store.CheckIsAbleToGainByLevel(m_cacheLevel, isPremium: true);
		m_imgBgUp.Value = GetNormalBgStr(m_isSpecialReward, m_isNormalGainable);
		m_imgBgDown.Value = GetUpgradeBgStr(m_isSpecialReward, m_isPremiumGainable, flag2);
		bool value3 = m_isNormalGainable || m_isPremiumGainable;
		m_activeFgGainable.Value = value3;
		m_activeArtTxt.Value = m_isPremiumGainable && !m_isSpecialReward;
		m_activeSpecialArtTxt.Value = m_isPremiumGainable && m_isSpecialReward;
		m_activeNormalGetBtn.Value = m_isNormalGainable;
		m_activePremiumGetBtn.Value = m_isPremiumGainable;
		RefreshRedDotVisible();
		if (m_TableNormalReward != null)
		{
			foreach (CellBattlePassRewardIcon item in m_TableNormalReward)
			{
				item.UpdateState(m_isNormalGainable, m_isNormalGained);
			}
		}
		if (m_TableUpgradeReward == null)
		{
			return;
		}
		foreach (CellBattlePassRewardIcon_Gold item2 in m_TableUpgradeReward)
		{
			item2.UpdateState(m_isPremiumGainable, m_isPremiumGained);
		}
	}

	private string GetNormalBgStr(bool bIsSpecial, bool bGainable)
	{
		if (bIsSpecial)
		{
			if (!bGainable)
			{
				return "UI/Icon/BattlePass/tex_battlepass_bg_17_preview_up";
			}
			return "UI/Icon/BattlePass/tex_battlepass_bg_25_pickup_up";
		}
		if (!bGainable)
		{
			return "UI/Icon/BattlePass/tex_battlepass_bg_11_up";
		}
		return "UI/Icon/BattlePass/tex_battlepass_bg_27_up";
	}

	private string GetUpgradeBgStr(bool bIsSpecial, bool bGainable, bool bIsLocked = false)
	{
		if (bIsSpecial)
		{
			if (bIsLocked)
			{
				return "UI/Icon/BattlePass/tex_battlepass_bg_17_preview_down_02";
			}
			if (!bGainable)
			{
				return "UI/Icon/BattlePass/tex_battlepass_bg_17_preview_down";
			}
			return "UI/Icon/BattlePass/tex_battlepass_bg_25_pickup_down";
		}
		if (bIsLocked)
		{
			return "UI/Icon/BattlePass/tex_battlepass_bg_11_down_02";
		}
		if (!bGainable)
		{
			return "UI/Icon/BattlePass/tex_battlepass_bg_11_down";
		}
		return "UI/Icon/BattlePass/tex_battlepass_bg_27_down";
	}

	public int GetCacheLevel()
	{
		return m_cacheLevel;
	}

	public void OnRecycle()
	{
		UnRegisterRedDot();
		SetGoActive(m_normalRedDot, active: false);
		SetGoActive(m_premiumRedDot, active: false);
		m_cacheRewardCfgId = 0u;
	}

	private void OnList_AddNormalReward(GameObject go, int index, bool isAnim)
	{
		CellBattlePassRewardIcon cellBattlePassRewardIcon = m_TableNormalReward.Spawn(go, index);
		listNormalRewardList.SetTableComponent(bAdd: true, index, cellBattlePassRewardIcon);
		List<int> list = m_cacheNormalRewards.get_Item(index);
		cellBattlePassRewardIcon.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2), m_isSpecialReward, isPremium: false, OnClickItemIcon);
		cellBattlePassRewardIcon.UpdateState(m_isNormalGainable, m_isNormalGained);
	}

	private void OnList_DeleteNormalReward(GameObject go, int index, bool isAnim)
	{
		m_TableNormalReward.Despawn(index);
	}

	private void OnList_AddUpgradeReward(GameObject go, int index, bool isAnim)
	{
		CellBattlePassRewardIcon_Gold cellBattlePassRewardIcon_Gold = m_TableUpgradeReward.Spawn(go, index);
		listUpgradeRewardList.SetTableComponent(bAdd: true, index, cellBattlePassRewardIcon_Gold);
		List<int> list = m_cacheUpgradeRewards.get_Item(index);
		cellBattlePassRewardIcon_Gold.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2), m_isSpecialReward, isPremium: true, OnClickItemIcon);
		cellBattlePassRewardIcon_Gold.UpdateState(m_isPremiumGainable, m_isPremiumGained);
	}

	private void OnList_DeleteUpgradeReward(GameObject go, int index, bool isAnim)
	{
		m_TableUpgradeReward.Despawn(index);
	}

	private void RefreshNormalRewardList(int count)
	{
		listNormalRewardList.totalCount = count;
		listNormalRewardList.ReloadData();
	}

	private void RefreshUpgradeRewardList(int count)
	{
		listUpgradeRewardList.totalCount = count;
		listUpgradeRewardList.ReloadData();
	}

	private void OnClickGetNormal()
	{
		store.ReqGetNormalReward(m_cacheLevel);
	}

	private void OnClickGetPremium()
	{
		store.ReqGetPremiumReward(m_cacheLevel);
	}

	private void OnClickItemIcon(bool isPremium, int itemType, int itemId)
	{
		if (isPremium ? m_isPremiumGainable : m_isNormalGainable)
		{
			if (isPremium)
			{
				OnClickGetPremium();
			}
			else
			{
				OnClickGetNormal();
			}
		}
		else if (itemType != 0 && itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", itemType, itemId);
		}
	}

	public void PlayVx(bool isPremium)
	{
		if (isPremium)
		{
			m_activePremiumVx.Value = true;
			m_animPremiumGained.Play("anim_rewardicon_gained_in");
		}
		else
		{
			m_activeNormalVx.Value = true;
			m_animNormalGained.Play("anim_rewardicon_gained_in");
		}
	}

	public void ResetVXState()
	{
		m_activeNormalVx.Value = false;
		m_activePremiumVx.Value = false;
	}

	private void RegisterRedDot()
	{
		string text;
		string text2;
		if (m_isConstSpecialReward)
		{
			text = store.GetSpecialRewardRedDotNameByLevel(m_cacheLevel, isPremium: false);
			text2 = store.GetSpecialRewardRedDotNameByLevel(m_cacheLevel, isPremium: true);
		}
		else
		{
			text = store.GetRewardRedDotNameByLevel(m_cacheLevel, isPremium: false);
			text2 = store.GetRewardRedDotNameByLevel(m_cacheLevel, isPremium: true);
		}
		if (!m_redDotBound || m_redDotBindPending || !(m_cacheNormalRedStr == text) || !(m_cachePremiumRedStr == text2))
		{
			UnRegisterRedDot();
			m_cacheNormalRedStr = text;
			m_cachePremiumRedStr = text2;
			m_redDotBindPending = true;
			DelayBindRedDot().Forget();
		}
	}

	private async UniTaskVoid DelayBindRedDot()
	{
		await UniTask.DelayFrame(1);
		if (m_redDotBindPending)
		{
			m_redDotBindPending = false;
			if (m_cacheNormalRedStr != null)
			{
				AzurWorld.RedDotMgr.BindRedDotRenderer(m_cacheNormalRedStr, m_normalRedDot.gameObject);
			}
			if (m_cachePremiumRedStr != null)
			{
				AzurWorld.RedDotMgr.BindRedDotRenderer(m_cachePremiumRedStr, m_premiumRedDot.gameObject);
			}
			m_redDotBound = true;
		}
	}

	private void UnRegisterRedDot()
	{
		m_redDotBindPending = false;
		if (m_redDotBound)
		{
			if (m_cacheNormalRedStr != null)
			{
				AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheNormalRedStr);
			}
			if (m_cachePremiumRedStr != null)
			{
				AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cachePremiumRedStr);
			}
			m_redDotBound = false;
		}
		m_cacheNormalRedStr = null;
		m_cachePremiumRedStr = null;
	}

	private void RefreshRedDotVisible()
	{
		SetGoActive(m_normalRedDot, m_isNormalGainable);
		SetGoActive(m_premiumRedDot, m_isPremiumGainable);
	}

	private static void SetGoActive(RectTransform rect, bool active)
	{
		if (!(rect == null))
		{
			GameObject gameObject = rect.gameObject;
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}
	}
}

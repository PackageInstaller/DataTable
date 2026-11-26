using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapAreaLevelInfo : ModuleMapInfoBase
{
	private const string TXT_DESC = "txtDesc";

	private const string SHOW_DESC = "showDesc";

	private const string IMG_LEVEL_ICON = "imgLevelIcon";

	private const string TXT_EXP_TITLE = "txtExpTitle";

	private const string MODULE_EXP_INFO = "moduleExpInfo";

	private const string MODULE_UNLOCK_LIST = "moduleUnlockList";

	private const string UNLOCK_LAYOUT = "unlockLayout";

	private const string REWARD_LAYOUT = "rewardLayout";

	private const string REWARD_LIST = "rewardList";

	private const string MODULE_SKILL_TIPS = "moduleSkillTips";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private const string TXT_TITLE_LEVEL_LAYOUT = "txt_title_levelLayout";

	private const string TXT_TITLE_UNLOCK_LAYOUT = "txt_title_unlockLayout";

	private const string TXT_TITLE_REWARD_GROUP_LAYOUT = "txt_title_rewardGroupInfo";

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private GameObjectBinderWrapBool m_showDesc;

	private LImageBinderWrap<string> m_imgLevelIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtExpTitle;

	private UIBindingBinderWrap<ModuleAreaLevelExpInfo> m_moduleExpInfo;

	private UIBindingBinderWrap<ModuleAreaLevelUnlockList> m_moduleUnlockList;

	private GameObjectBinderWrapBool m_unlockLayout;

	private GameObjectBinderWrapBool m_rewardLayout;

	private LListBinderModuleWrap<CellBasicItem> m_rewardList;

	private UIBindingBinderWrap<ModuleAreaLevelSkillTips> m_moduleSkillTips;

	private RectTransformBinderWrapVector3 m_skillTipsLocalPos;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleLevelLayout;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleUnlockLayout;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleRewardGroupInfo;

	private const string RECT_BG = "rect_bg";

	private const string RECT_LIST_UNLOCK = "rect_listUnlock";

	private const string REDDOT_TRAN = "reddotTran";

	private const string ROOT_TRAN = "rootTran";

	private const string SKILL_TIPS_LOCAL_POS = "skillTipsLocalPos";

	private RectTransform m_rectBg;

	private RectTransform m_rectListUnlock;

	private RectTransform m_reddotTran;

	private RectTransform m_rootTran;

	private readonly List<CellBasicItemParams> m_rewardItems = new List<CellBasicItemParams>();

	private KiBoDuelStore m_store;

	private int m_areaType;

	private int m_areaLevel;

	private int m_nextLevel;

	private int m_maxLevel;

	private bool m_isMaxLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectListUnlock = bind.GetComponent<RectTransform>("rect_listUnlock");
		m_reddotTran = bind.GetComponent<RectTransform>("reddotTran");
		m_rootTran = bind.GetComponent<RectTransform>("rootTran");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_showDesc = new GameObjectBinderWrapBool("showDesc", bind);
		m_imgLevelIcon = new LImageBinderWrap<string>("imgLevelIcon", bind);
		m_txtExpTitle = new LTextMeshProUGUIBinderWrap<string>("txtExpTitle", bind);
		m_moduleExpInfo = new UIBindingBinderWrap<ModuleAreaLevelExpInfo>("moduleExpInfo", bind, this);
		m_moduleUnlockList = new UIBindingBinderWrap<ModuleAreaLevelUnlockList>("moduleUnlockList", bind, this);
		m_unlockLayout = new GameObjectBinderWrapBool("unlockLayout", bind);
		m_rewardLayout = new GameObjectBinderWrapBool("rewardLayout", bind);
		m_rewardList = new LListBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_moduleSkillTips = new UIBindingBinderWrap<ModuleAreaLevelSkillTips>("moduleSkillTips", bind, this);
		m_skillTipsLocalPos = new RectTransformBinderWrapVector3("skillTipsLocalPos", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
		m_txtTitleLevelLayout = new LTextMeshProUGUIBinderWrap<string>("txt_title_levelLayout", bind);
		m_txtTitleUnlockLayout = new LTextMeshProUGUIBinderWrap<string>("txt_title_unlockLayout", bind);
		m_txtTitleRewardGroupInfo = new LTextMeshProUGUIBinderWrap<string>("txt_title_rewardGroupInfo", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleExpInfo.Dispose();
		m_moduleUnlockList.Dispose();
		m_rewardList.Dispose();
		m_moduleSkillTips.Dispose();
		m_top.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_store = StoreManager.GetStore<KiBoDuelStore>();
		m_rewardList.SetOnAddAction(OnAddRewardItem);
		SetTxtContent();
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		if (m_moduleUnlockList.Value != null)
		{
			m_moduleUnlockList.Value.SetClickCallbackFunc(OnClickUnlockItem);
		}
		if (m_moduleSkillTips.Value != null)
		{
			m_moduleSkillTips.Value.ShowModule(isShow: false);
		}
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		if (m_moduleSkillTips.Value != null)
		{
			m_moduleSkillTips.Value.ShowModule(isShow: false);
		}
		m_rewardItems.Clear();
		m_rewardList.Count = 0;
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (Node != null)
		{
			m_showDesc.Value = !string.IsNullOrEmpty(Node.desc);
			m_txtDesc.Value = Node.desc;
			m_top.Value.SetData(new MapCommonFrameTopData
			{
				IconPath = (Node.iconPath ?? string.Empty),
				Name = (Node.name ?? string.Empty),
				Site = (Node.mapAreaName ?? string.Empty)
			});
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectListUnlock);
			m_areaType = Node.param;
			m_areaLevel = m_store?.GetAreaLevel(m_areaType) ?? 0;
			m_maxLevel = GetMaxLevel(m_areaType);
			m_nextLevel = Mathf.Clamp(m_areaLevel + 1, 1, Mathf.Max(1, m_maxLevel));
			m_isMaxLevel = m_maxLevel > 0 && m_areaLevel >= m_maxLevel;
			RefreshLevelInfoShow();
			RefreshRewardShow();
			RefreshUnlockContentShow();
			RefreshButtonState();
			RefreshRewardRedDot();
			if (m_moduleSkillTips.Value != null)
			{
				m_moduleSkillTips.Value.ShowModule(isShow: false);
			}
		}
	}

	private int GetMaxLevel(int areaType)
	{
		List<int> list = m_store?.GetKiboDuelAreaLevelIds(areaType);
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		return list.get_Item(list.Count - 1);
	}

	private void RefreshLevelInfoShow()
	{
		TDKiboDuelAreaType data = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetData(m_areaType);
		string text = data.name.ToString();
		string value = ((data.mapIcon != null && data.mapIcon.Length != 0) ? data.mapIcon[0] : string.Empty);
		if (m_moduleExpInfo.Value != null)
		{
			AreaLevelExpInfoOptions areaLevelExpInfoOptions = new AreaLevelExpInfoOptions
			{
				areaType = m_areaType,
				level = m_nextLevel,
				expHexColor = "#9d814f"
			};
			m_moduleExpInfo.Value.SetOptions(areaLevelExpInfoOptions);
		}
		m_imgLevelIcon.Value = value;
		int index = Mathf.Clamp(m_nextLevel, 0, DataConst.Number2Roma.Count - 1);
		m_txtExpTitle.Value = text + DataConst.Number2Roma.get_Item(index);
	}

	private void RefreshRewardShow()
	{
		m_rewardItems.Clear();
		m_rewardList.Count = 0;
		if (m_isMaxLevel)
		{
			m_rewardLayout.Value = false;
			return;
		}
		Tuple<bool, List<KiBoDuelStore.AreaLevelRewardData>> tuple = m_store?.GetAreaLevelRewards(m_areaType, m_nextLevel);
		if (tuple == null || !tuple.Item1 || tuple.Item2 == null || tuple.Item2.Count == 0)
		{
			m_rewardLayout.Value = false;
			return;
		}
		foreach (KiBoDuelStore.AreaLevelRewardData item in tuple.Item2)
		{
			m_rewardItems.Add(new CellBasicItemParams
			{
				itemType = item.itemType,
				itemId = item.itemId,
				itemNum = item.itemNum,
				hasGet = item.isReceived
			});
		}
		m_rewardList.Count = m_rewardItems.Count;
		m_rewardLayout.Value = true;
	}

	private void RefreshUnlockContentShow()
	{
		if (m_isMaxLevel || m_moduleUnlockList.Value == null)
		{
			m_unlockLayout.Value = false;
			return;
		}
		bool value = m_moduleUnlockList.Value.SetAreaLevelData(m_areaType, m_nextLevel);
		m_unlockLayout.Value = value;
	}

	private void RefreshButtonState()
	{
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (IsCurrentTraceNode(curNodeTargetTracing) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	private void RefreshRewardRedDot()
	{
		bool active = false;
		List<int> list = m_store?.GetAreaCompleteLevel(m_areaType);
		if (list != null && list.Count > 0)
		{
			active = true;
		}
		m_reddotTran.gameObject.SetActive(active);
	}

	private bool IsCurrentTraceNode(NodeTargetInfo traceInfo)
	{
		if (traceInfo != null && traceInfo.id > 0 && traceInfo.nodeType == Node.type)
		{
			return traceInfo.id == Node.id;
		}
		return false;
	}

	private void OnClickTrace()
	{
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (!IsCurrentTraceNode(curNodeTargetTracing))
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else
		{
			StoreManager.GetStore<MapStore>().DisposeNodeTarget();
		}
	}

	private void OnClickUnlockItem(int skillId, RectTransform rect)
	{
		if (skillId > 0 && m_moduleSkillTips.Value != null)
		{
			m_moduleSkillTips.Value.InitModuleData(skillId);
			SetSkillTipsPos(rect);
		}
	}

	private void SetSkillTipsPos(RectTransform targetTran)
	{
		if (!(targetTran == null))
		{
			Vector3 vector = m_rootTran.InverseTransformPoint(targetTran.position);
			m_skillTipsLocalPos.Value = new Vector3(vector.x - 660f, vector.y, 0f);
		}
	}

	private void OnAddRewardItem(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		if (cell != null && index >= 0 && index < m_rewardItems.Count)
		{
			cell.SetDataContent(m_rewardItems.get_Item(index), index);
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshButtonState();
	}

	private void SetTxtContent()
	{
		m_txtTitleLevelLayout.Value = TDWordsTable.Get("ui_kiboDuel_100");
		m_txtTitleUnlockLayout.Value = TDWordsTable.Get("ui_kiboDuel_103");
		m_txtTitleRewardGroupInfo.Value = TDWordsTable.Get("ui_kiboDuel_101");
	}
}

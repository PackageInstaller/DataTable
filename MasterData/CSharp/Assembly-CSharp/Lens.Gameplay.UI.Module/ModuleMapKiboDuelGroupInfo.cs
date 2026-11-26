using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI.Module;

public class ModuleMapKiboDuelGroupInfo : ModuleMapInfoBase
{
	protected const string ICON = "icon";

	protected const string MAP_AREA_NAME = "mapAreaName";

	protected const string NAME = "name";

	protected const string DESC = "desc";

	protected const string SHOW_DESC = "show_desc";

	protected const string LIST_INFO = "list_info";

	protected const string KIBO_ARENA_MODEL = "KiboArenaModel";

	protected const string NPC_TITLE = "NpcTitle";

	protected const string BIG_MAP_MODEL = "BigMapModel";

	protected const string IMG_HEAD = "img_head";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_LEVEL = "txt_level";

	protected const string IMG_ATTRIBUTE1 = "img_attribute1";

	protected const string IMG_ATTRIBUTE2 = "img_attribute2";

	protected const string TXT_DESC = "txt_desc";

	protected const string CONTENT = "Content";

	protected const string IMG_ATTRIBUTE1_COLOR = "img_attribute1_color";

	protected const string IMG_ATTRIBUTE2_COLOR = "img_attribute2_color";

	protected const string BOTTOM = "bottom";

	protected const string CONTENT_BIG_MAP = "ContentBigMap";

	protected LImageBinderWrap<string> m_icon;

	protected LTextMeshProUGUIBinderWrap<string> m_mapAreaName;

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected GameObjectBinderWrapBool m_showDesc;

	protected LListBinderModuleWrap<CellRewardGroupInfo> m_listInfo;

	protected GameObjectBinderWrapBool m_kiboArenaModel;

	protected LTextMeshProUGUIBinderWrap<string> m_npcTitle;

	protected GameObjectBinderWrapBool m_bigMapModel;

	protected LImageBinderWrap<string> m_imgHead;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LImageBinderWrap<string> m_imgAttribute1;

	protected LImageBinderWrap<string> m_imgAttribute2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LListBinderModuleWrap<CellBasicItem> m_content;

	protected LImageBinderWrapColor m_imgAttribute1Color;

	protected LImageBinderWrapColor m_imgAttribute2Color;

	protected UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	protected LListBinderModuleWrap<CellBasicItem> m_contentBigMap;

	protected const string NAV_BINDING = "nav_binding";

	protected const string INPUT_BINDING = "input_binding";

	protected const string RECT_BG = "rect_bg";

	protected UINavigationBinding m_navBinding;

	protected UIInputActionBinding m_inputBinding;

	protected RectTransform m_rectBg;

	private List<int> levels = new List<int>();

	private List<RewardData> ArenaReward = new List<RewardData>();

	private int selectId;

	private KiBoDuelStore kiBoDuelStore => StoreManager.GetStore<KiBoDuelStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_navBinding = bind.GetComponent<UINavigationBinding>("nav_binding");
		m_inputBinding = bind.GetComponent<UIInputActionBinding>("input_binding");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_mapAreaName = new LTextMeshProUGUIBinderWrap<string>("mapAreaName", bind);
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_listInfo = new LListBinderModuleWrap<CellRewardGroupInfo>("list_info", bind, this);
		m_kiboArenaModel = new GameObjectBinderWrapBool("KiboArenaModel", bind);
		m_npcTitle = new LTextMeshProUGUIBinderWrap<string>("NpcTitle", bind);
		m_bigMapModel = new GameObjectBinderWrapBool("BigMapModel", bind);
		m_imgHead = new LImageBinderWrap<string>("img_head", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_imgAttribute1 = new LImageBinderWrap<string>("img_attribute1", bind);
		m_imgAttribute2 = new LImageBinderWrap<string>("img_attribute2", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_content = new LListBinderModuleWrap<CellBasicItem>("Content", bind, this);
		m_imgAttribute1Color = new LImageBinderWrapColor("img_attribute1_color", bind);
		m_imgAttribute2Color = new LImageBinderWrapColor("img_attribute2_color", bind);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
		m_contentBigMap = new LListBinderModuleWrap<CellBasicItem>("ContentBigMap", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listInfo.Dispose();
		m_content.Dispose();
		m_bottom.Dispose();
		m_contentBigMap.Dispose();
	}

	public override void Created()
	{
		base.Created();
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_listInfo.SetOnAddAction(OnAddItem);
		m_content.SetOnAddAction(OnAddArenaItem);
	}

	public override void InitModule()
	{
		m_icon.Value = Node.iconPath;
		m_mapAreaName.Value = Node.mapAreaName;
		m_name.Value = Node.name;
		m_desc.Value = Node.desc;
		m_showDesc.Value = !string.IsNullOrEmpty(Node.desc);
		if (Node is MapKiboDuelGroupNode mapKiboDuelGroupNode)
		{
			TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(mapKiboDuelGroupNode.selectedDuelId);
			m_txtDesc.Value = mapKiboDuelGroupNode.desc;
			m_imgHead.Value = data.npcIcon[0];
			m_txtName.Value = mapKiboDuelGroupNode.name;
			m_txtLevel.Value = $"LV.{mapKiboDuelGroupNode.level}";
		}
		KiboModuleInfo();
		RefreshButtonState();
		InitList();
	}

	private void KiboModuleInfo()
	{
		if (Node is MapKiboDuelGroupNode { isSelectByKiboDuel: not false } mapKiboDuelGroupNode)
		{
			m_kiboArenaModel.Value = true;
			m_bigMapModel.Value = false;
			TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(Node.param);
			int val = data.levelGroup.IndexOf(mapKiboDuelGroupNode.selectedDuelId);
			val = Math.Max(val, 0);
			m_npcTitle.Value = data.npcTitle.get_Item(val).value;
			(int first, int second) tuple = AzurWorld.KiboArenaSystemMgr.CalcRecommendElements(data.levelGroup.get_Item(val));
			int item = tuple.first;
			int item2 = tuple.second;
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(item);
			TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(item2);
			m_imgAttribute1.Value = data2.petPuzzleIcon[1];
			m_imgAttribute2.Value = data3.petPuzzleIcon[1];
			if (ColorUtility.TryParseHtmlString(data2.elementColor, out var color))
			{
				m_imgAttribute1Color.Value = color;
			}
			if (ColorUtility.TryParseHtmlString(data3.elementColor, out var color2))
			{
				m_imgAttribute2Color.Value = color2;
			}
		}
		else
		{
			m_kiboArenaModel.Value = false;
			m_bigMapModel.Value = true;
		}
	}

	private void RefreshButtonState()
	{
		if (Node is MapKiboDuelGroupNode { isSelectByKiboDuel: not false })
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickTrace,
				OnClickSecondary = null
			});
			return;
		}
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (curNodeTargetTracing == null)
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickTrace,
				OnClickSecondary = null
			});
		}
		else if (curNodeTargetTracing.nodeType == Node.type && curNodeTargetTracing.id == Node.id)
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickTrace,
				OnClickSecondary = null
			});
		}
		else
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickTrace,
				OnClickSecondary = null
			});
		}
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	public void InitList()
	{
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(Node.param);
		if (data == default(TDKiboDuelNpcLevelGroup))
		{
			return;
		}
		levels.Clear();
		if (Node is MapKiboDuelGroupNode { isSelectByKiboDuel: not false } mapKiboDuelGroupNode)
		{
			ArenaReward = DataUtil.ParseRewardConfig(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(mapKiboDuelGroupNode.selectedDuelId).firstLoot);
			selectId = mapKiboDuelGroupNode.selectedDuelId;
			m_content.Count = ArenaReward.Count;
			return;
		}
		int count = 0;
		for (int i = 0; i < data.levelGroup.Count; i++)
		{
			int num = data.levelGroup.get_Item(i);
			if (!kiBoDuelStore.IsUnlockAreaLevel(num))
			{
				break;
			}
			levels.Add(num);
			count = i + 1;
		}
		m_listInfo.Count = count;
	}

	public void OnAddItem(GameObject obj, int index, bool isAnimation, CellRewardGroupInfo cell)
	{
		if (obj != null && index >= 0 && index < levels.Count)
		{
			cell.SetLevel(levels.get_Item(index), Node.param);
		}
	}

	public void OnAddArenaItem(GameObject obj, int index, bool isAnimation, CellBasicItem cell)
	{
		if (obj != null && index >= 0 && index < ArenaReward.Count)
		{
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = ArenaReward.get_Item(index).itemType,
				itemId = ArenaReward.get_Item(index).itemId,
				itemNum = ArenaReward.get_Item(index).itemNum,
				noReddot = true,
				qualityLineActive = true,
				hasGet = kiBoDuelStore.GetIsSuccess(selectId)
			};
			cell.SetDataContent(data, index);
			obj.transform.localScale = Vector3.one;
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshButtonState();
	}

	private void OnClickTrace()
	{
		if (Node is MapKiboDuelGroupNode { isSelectByKiboDuel: not false })
		{
			pageBigMap?.TeleportAndTraceNodeLogic();
			return;
		}
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (curNodeTargetTracing == null)
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else if (curNodeTargetTracing.nodeType == Node.type && curNodeTargetTracing.id == Node.id)
		{
			StoreManager.GetStore<MapStore>().DisposeNodeTarget();
		}
		else
		{
			pageBigMap?.ExecuteNodeFunction();
		}
	}

	protected override void OnDetailPanelShownChanged(bool isShown)
	{
	}

	protected override void OnShowItemDetail(bool isPress)
	{
	}

	protected override bool OnDetailModuleGamepadEscCallback()
	{
		return false;
	}

	protected override void OnPageShowed(EUIStatus id, VarList args)
	{
	}

	protected override void OnPageHide(EUIStatus id, VarList args)
	{
	}
}

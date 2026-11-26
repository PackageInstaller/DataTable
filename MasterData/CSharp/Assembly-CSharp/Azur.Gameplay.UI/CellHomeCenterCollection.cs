using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Common;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellHomeCenterCollection : UIModule
{
	public enum WorkStatus
	{
		Working,
		NearFull,
		Full
	}

	private const string STATUS_COLOR1 = "status_color1";

	private const string COLLECTION_ICON = "collectionIcon";

	private const string TOGGLE_WORKING_STATUS = "toggleWorkingStatus";

	private const string TOGGLE_FULL_STATUS = "toggleFullStatus";

	private const string FOUND_TOGGLE = "foundToggle";

	private const string LOCATION_NAME = "locationName";

	private const string ON_CLICK_CHOOSE = "onClick_choose";

	private const string STATUS_SHOW = "statusShow";

	private const string TXT_STATUS = "txt_status";

	private const string STATUS_ICON_SHOW = "statusIconShow";

	private const string STATUS_ICON = "statusIcon";

	private const string DECORATE_COLOR = "decorate_color";

	private const string CREATE_ICON_SHOW = "createIconShow";

	private const string BUILDING_COLOR = "buildingColor";

	private const string INDEX_NUM = "indexNum";

	private const string ITEM_ICON = "itemIcon";

	private const string MODULE_BUILD_FRAME_TEXTURE = "module_buildFrameTexture";

	private const string BUILDING_FRAME_COLOR = "buildingFrameColor";

	private const string OPACITY = "opacity";

	private const string STATUS_COLOR = "status_color";

	private const string IS_CHOOSE = "isChoose";

	private LTextMeshProUGUIBinderWrapColor m_statusColor1;

	private LImageBinderWrap<string> m_collectionIcon;

	private LToggleBinderWrapBool m_toggleWorkingStatus;

	private LToggleBinderWrapBool m_toggleFullStatus;

	private LToggleBinderWrapBool m_foundToggle;

	private LTextMeshProUGUIBinderWrap<string> m_locationName;

	private LButtonBinderWrap<UnityAction> m_onClickChoose;

	private GameObjectBinderWrapBool m_statusShow;

	private LTextMeshProUGUIBinderWrap<string> m_txtStatus;

	private GameObjectBinderWrapBool m_statusIconShow;

	private LImageBinderWrap<string> m_statusIcon;

	private LTextMeshProUGUIBinderWrapColor m_decorateColor;

	private GameObjectBinderWrapBool m_createIconShow;

	private LImageBinderWrapColor m_buildingColor;

	private LTextMeshProUGUIBinderWrap<string> m_indexNum;

	private LImageBinderWrap<string> m_itemIcon;

	private UIBindingBinderWrap<ModuleFrameTexture> m_moduleBuildFrameTexture;

	private LFrameAnimImageBinderWrapColor m_buildingFrameColor;

	private CanvasGroupBinderWrapFloat m_opacity;

	private LTextMeshProUGUIBinderWrapColor m_statusColor;

	private GameObjectBinderWrapBool m_isChoose;

	private const string COLLECTION_TRANS = "collectionTrans";

	private RectTransform m_collectionTrans;

	private List<string> TxtStatus = new List<string> { "notice_cellHomeCollection_01", "notice_pageHomeCollectionManage_08", "notice_pageHomeCollectionManage_09" };

	private List<string> ColorStatus = new List<string> { "#819965", "#e0923e", "#c85444" };

	private List<string> StatusIcon = new List<string> { "UI/Atlas/Collection/tex_home_collection_markers_icon_gzz.png", "", "" };

	private int m_RefreshStatusTimerId;

	private int m_RefreshRewardTimerId;

	private bool m_CacheShowAnim;

	public ModuleHomeCenterCollectionSortData m_UIData { get; private set; }

	public int m_Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_collectionTrans = bind.GetComponent<RectTransform>("collectionTrans");
		m_statusColor1 = new LTextMeshProUGUIBinderWrapColor("status_color1", bind);
		m_collectionIcon = new LImageBinderWrap<string>("collectionIcon", bind);
		m_toggleWorkingStatus = new LToggleBinderWrapBool("toggleWorkingStatus", bind);
		m_toggleFullStatus = new LToggleBinderWrapBool("toggleFullStatus", bind);
		m_foundToggle = new LToggleBinderWrapBool("foundToggle", bind);
		m_locationName = new LTextMeshProUGUIBinderWrap<string>("locationName", bind);
		m_onClickChoose = new LButtonBinderWrap<UnityAction>("onClick_choose", bind);
		m_statusShow = new GameObjectBinderWrapBool("statusShow", bind);
		m_txtStatus = new LTextMeshProUGUIBinderWrap<string>("txt_status", bind);
		m_statusIconShow = new GameObjectBinderWrapBool("statusIconShow", bind);
		m_statusIcon = new LImageBinderWrap<string>("statusIcon", bind);
		m_decorateColor = new LTextMeshProUGUIBinderWrapColor("decorate_color", bind);
		m_createIconShow = new GameObjectBinderWrapBool("createIconShow", bind);
		m_buildingColor = new LImageBinderWrapColor("buildingColor", bind);
		m_indexNum = new LTextMeshProUGUIBinderWrap<string>("indexNum", bind);
		m_itemIcon = new LImageBinderWrap<string>("itemIcon", bind);
		m_moduleBuildFrameTexture = new UIBindingBinderWrap<ModuleFrameTexture>("module_buildFrameTexture", bind, this);
		m_buildingFrameColor = new LFrameAnimImageBinderWrapColor("buildingFrameColor", bind);
		m_opacity = new CanvasGroupBinderWrapFloat("opacity", bind);
		m_statusColor = new LTextMeshProUGUIBinderWrapColor("status_color", bind);
		m_isChoose = new GameObjectBinderWrapBool("isChoose", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBuildFrameTexture.Dispose();
	}

	public override void Created()
	{
		m_onClickChoose.Add = OnClickChoose;
	}

	private void OnClickChoose()
	{
		Emit(ModuleHomeCenterCollection.E_Event.ClickCell, m_Index);
	}

	public override void OnHide()
	{
		ClearAllTimer();
	}

	public override void OnClose()
	{
		ClearAllTimer();
	}

	public void RefreshView(ModuleHomeCenterCollectionSortData data, int idx)
	{
		m_UIData = data;
		m_Index = idx;
		RefreshCell();
	}

	private void RefreshCell()
	{
		m_CacheShowAnim = false;
		m_locationName.Value = m_UIData.Cfg.localName.value;
		m_collectionIcon.Value = m_UIData.Cfg.pixelIcon[0];
		m_moduleBuildFrameTexture.Value.SetFrameId(0);
		m_statusShow.Value = m_UIData.ServerData != null;
		m_foundToggle.Value = m_UIData.ServerData != null;
		m_createIconShow.Value = m_UIData.ServerData == null;
		m_indexNum.Value = StringTool.Format("NO.{0}", m_Index + 1);
		if (m_UIData.ServerData != null)
		{
			m_buildingColor.Value = Color.white;
			m_buildingFrameColor.Value = Color.white;
			RefreshStatus(0f);
			RefreshReward(0f);
			ClearAllTimer();
			TimerMgr.instance.Repeat(RefreshStatus, 1f);
			TimerMgr.instance.Repeat(RefreshReward, 5f);
		}
		else
		{
			m_statusIconShow.Value = false;
			m_toggleWorkingStatus.Value = false;
			m_buildingColor.Value = new Color(0.5f, 0.5f, 0.5f);
			m_buildingFrameColor.Value = new Color(0.5f, 0.5f, 0.5f);
			ClearAllTimer();
		}
	}

	private void ClearAllTimer()
	{
		TimerMgr.instance.Stop(m_RefreshStatusTimerId);
		TimerMgr.instance.Stop(m_RefreshRewardTimerId);
		m_RefreshStatusTimerId = 0;
		m_RefreshRewardTimerId = 0;
	}

	private void RefreshReward(float _)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<CollectRewardItem> collectCommonItemRewardList = store.WorldCollectModule.GetCollectCommonItemRewardList((int)m_UIData.CollectionGuid);
		m_toggleWorkingStatus.Value = collectCommonItemRewardList.Count > 0;
		if (collectCommonItemRewardList.Count > 0)
		{
			int itemType = collectCommonItemRewardList.get_Item(0).itemType;
			int itemId = collectCommonItemRewardList.get_Item(0).itemId;
			if (itemType != 0 && itemId != 0)
			{
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
				m_itemIcon.Value = itemConfig.icon;
				m_toggleFullStatus.Value = store.WorldCollectModule.GetCollectionStatus((int)m_UIData.CollectionGuid) == MapConst.CollectionStatus.Full;
			}
		}
	}

	private void RefreshStatus(float _)
	{
		if (m_UIData.ServerData != null)
		{
			bool isWorking = m_UIData.ServerData.IsWorking;
			WorkStatus index = WorkStatus.Full;
			m_txtStatus.Value = TDWordsTable.GetValue(TxtStatus.get_Item((int)index));
			m_statusIconShow.Value = !string.IsNullOrEmpty(StatusIcon.get_Item((int)index));
			m_statusIcon.Value = StatusIcon.get_Item((int)index);
			ColorUtility.TryParseHtmlString(ColorStatus.get_Item((int)index), out var color);
			m_decorateColor.Value = color;
			m_statusColor.Value = color;
			RefreshAnim(isWorking);
		}
	}

	private void RefreshAnim(bool isWorking)
	{
		if (m_CacheShowAnim != isWorking)
		{
			m_CacheShowAnim = isWorking;
			TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(m_UIData.ServerData.BuildId);
			int num = (isWorking ? data.frameTexture : 0);
			m_moduleBuildFrameTexture.Value.SetFrameId(num);
			m_buildingColor.Value = ((num > 0) ? new Color(1f, 1f, 1f, 0f) : Color.white);
		}
	}

	public void RefreshSelectStatus(ulong collectionGuid, bool isSetFalse)
	{
		m_isChoose.Value = !isSetFalse && collectionGuid == m_UIData.CollectionGuid;
	}

	public void RefreshOpacity(int opacity)
	{
		m_opacity.Value = opacity;
	}

	public GameObject GetRaycastGo()
	{
		if (m_UIData.ServerData == null)
		{
			return null;
		}
		return m_collectionTrans.gameObject;
	}

	public RectTransform GetRaycastGoRectTransform()
	{
		if (m_UIData.ServerData == null)
		{
			return null;
		}
		return m_collectionTrans;
	}
}

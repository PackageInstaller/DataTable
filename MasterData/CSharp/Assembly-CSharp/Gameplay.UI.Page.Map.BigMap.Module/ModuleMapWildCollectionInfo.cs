using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Gameplay.Utility;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Module;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapWildCollectionInfo : ModuleMapInfoBase
{
	private const string TXT_BUILDING_NAME = "txt_buildingName";

	private const string ALPHA_BUILDING_NAME = "alpha_buildingName";

	private const string TXT_DESC = "txt_desc";

	private const string ACTIVE_TXT_LOCK = "activeTxtLock";

	private const string TXT_LOCK = "txtLock";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtTrace;

	private GameObjectBinderWrapBool m_activeTxtLock;

	private LTextMeshProUGUIBinderWrap<string> m_txtLock;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_MODULE_BUFF_INFO = "rect_moduleBuffInfo";

	private RectTransform m_rectModuleBuffInfo;

	private ModuleWildCollectionBuffInfo m_moduleBuffInfo;

	private int m_collectionGuid;

	private int m_collectionId;

	private int m_worldFilterMarkId;

	private MapStore m_mapStore => StoreManager.GetStore<MapStore>();

	private HomeStore m_homeStore => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleBuffInfo = bind.GetComponent<RectTransform>("rect_moduleBuffInfo");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_activeTxtLock = new GameObjectBinderWrapBool("activeTxtLock", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txtLock", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		m_top.Dispose();
		m_bottom.Dispose();
		base.UnBindComponent();
	}

	public override void Created()
	{
		base.Created();
		m_moduleBuffInfo = AddModule<ModuleWildCollectionBuffInfo, GameObject>(this, m_rectModuleBuffInfo.gameObject);
		m_txtLock.Value = TDWordsTable.Get("ui_home_collection_11");
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (!(Node is MapCollectionNode mapCollectionNode))
		{
			return;
		}
		m_collectionGuid = mapCollectionNode.GetCollectionId();
		m_worldFilterMarkId = mapCollectionNode.GetWorldFilterMarkId();
		if (m_worldFilterMarkId <= 0)
		{
			MJLog.LogError("collection:{0}, worldFilterMarkId is empty", m_collectionGuid);
			return;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(m_worldFilterMarkId);
		if (data.id == 0)
		{
			MJLog.LogError("TDWorldFilterMark missing, id:{0}, collectionId:{1}", m_worldFilterMarkId, m_collectionGuid);
			return;
		}
		bool flag = IsWildCollectionFixed();
		TDHomeBuildingCollection currentBuildingTpl = GetCurrentBuildingTpl(flag);
		_ = currentBuildingTpl.id;
		m_collectionId = currentBuildingTpl.id;
		RefreshBaseInfo(data, currentBuildingTpl, flag);
		RefreshTraceState();
		m_moduleBuffInfo.SetData(m_collectionId, flag);
	}

	private void RefreshBaseInfo(TDWorldFilterMark worldFilterMark, TDHomeBuildingCollection buildingTpl, bool isFixed)
	{
		m_txtDesc.Value = worldFilterMark.des.value ?? string.Empty;
		string text = buildingTpl.name.value ?? string.Empty;
		m_top.Value.SetData(new MapCommonFrameTopData
		{
			IconPath = worldFilterMark.iconBg.GetValueOrDefault(0, ""),
			Name = (worldFilterMark.name.value ?? string.Empty),
			Site = (text ?? "")
		});
		UpdateStatus(isFixed);
	}

	private void UpdateStatus(bool isFixed)
	{
		m_activeTxtLock.Value = !isFixed;
	}

	private void OnCollectionRefresh(EHomeStoreEvent id, VarList args)
	{
		RefreshView();
	}

	protected override bool OnDetailModuleGamepadEscCallback()
	{
		return false;
	}

	private bool IsWildCollectionFixed()
	{
		WorldCollectBuildData collectBuildData = GetCollectBuildData();
		if (collectBuildData == null || collectBuildData.BuildCollectionId == 0)
		{
			return false;
		}
		if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectBuildData.BuildCollectionId).id == 0)
		{
			return false;
		}
		return true;
	}

	private TDHomeBuildingCollection GetCurrentBuildingTpl(bool isFixed)
	{
		if (isFixed)
		{
			WorldCollectBuildData collectBuildData = GetCollectBuildData();
			if (collectBuildData != null && collectBuildData.BuildCollectionId > 0)
			{
				return TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectBuildData.BuildCollectionId);
			}
		}
		return GetBuildTplLevel1();
	}

	private TDHomeBuildingCollection GetBuildTplLevel1()
	{
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_collectionGuid);
		if (data.id == 0)
		{
			return default;
		}
		return TDHomeBuildingCollectionTable.OnGetConfigByGroupAndLevel(data.groupId, 1);
	}

	private WorldCollectBuildData GetCollectBuildData()
	{
		return m_homeStore?.WorldCollectModule?.OnGetDataByCollectBuildId(m_collectionGuid);
	}

	private void RefreshTraceState()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (IsCurrentTraceNode(traceInfo) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	private void OnClickTrace()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		if (!IsCurrentTraceNode(traceInfo))
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else
		{
			m_mapStore?.DisposeNodeTarget();
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshTraceState();
	}

	private bool IsCurrentTraceNode(NodeTargetInfo traceInfo)
	{
		if (traceInfo != null && traceInfo.id > 0 && traceInfo.nodeType == Node.type)
		{
			return traceInfo.id == Node.id;
		}
		return false;
	}
}

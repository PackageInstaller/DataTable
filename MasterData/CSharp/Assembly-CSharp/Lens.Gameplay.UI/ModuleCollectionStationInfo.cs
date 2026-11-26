using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCollectionStationInfo : UIModule
{
	private const string IMG_BUILDING = "imgBuilding";

	private const string TXT_WORK_TIPS = "txtWorkTips";

	private LImageBinderWrap<string> m_imgBuilding;

	private LTextMeshProUGUIBinderWrap<string> m_txtWorkTips;

	private const string ANIM_WORK_TIPS = "anim_workTips";

	private const string RECT_MODULE_STATION_BUILDING_TOP = "rect_ModuleStationBuildingTop";

	private const string RECT_MODULE_FRAME_TEXTURE = "rect_ModuleFrameTexture";

	private Animation m_animWorkTips;

	private RectTransform m_rectModuleStationBuildingTop;

	private RectTransform m_rectModuleFrameTexture;

	private int m_collectionId;

	private uint m_buildGuid;

	private EStationType m_stationType;

	private ModuleStationBuildingTop m_moduleStationBuildingTop;

	private ModuleFrameTexture m_moduleFrameTexture;

	private bool bCacheWorkingState;

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_animWorkTips = bind.GetComponent<Animation>("anim_workTips");
		m_rectModuleStationBuildingTop = bind.GetComponent<RectTransform>("rect_ModuleStationBuildingTop");
		m_rectModuleFrameTexture = bind.GetComponent<RectTransform>("rect_ModuleFrameTexture");
		m_imgBuilding = new LImageBinderWrap<string>("imgBuilding", bind);
		m_txtWorkTips = new LTextMeshProUGUIBinderWrap<string>("txtWorkTips", bind);
	}

	public override void Created()
	{
		m_moduleStationBuildingTop = AddModule<ModuleStationBuildingTop, GameObject>(this, m_rectModuleStationBuildingTop.gameObject);
		m_moduleFrameTexture = AddModule<ModuleFrameTexture, GameObject>(this, m_rectModuleFrameTexture.gameObject);
		m_txtWorkTips.Value = TDWordsTable.GetValue("notice_pageHomeCollectionManage_06");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		m_animWorkTips.Play("anim_stationinfopettalent_in");
	}

	public override void OnClose()
	{
		m_animWorkTips.Play("anim_stationinfopettalent_out");
		UnRegisterEvents();
		base.OnClose();
	}

	private void RegisterEvents()
	{
	}

	private void UnRegisterEvents()
	{
	}

	public void SetCollectionModule(int collectionId)
	{
		m_collectionId = collectionId;
		m_stationType = EStationType.Collection;
		m_moduleStationBuildingTop.InitModule(EStationBuildingType.Collection, 0, 0, m_collectionId);
		UpdateWorkingState(forceUpdate: true);
	}

	public void UpdateWorkingState(bool forceUpdate = false)
	{
		WorldCollectBuildData collectBuildData = GetCollectBuildData();
		if (collectBuildData == null)
		{
			return;
		}
		bool isWorking = collectBuildData.IsWorking;
		if (!((isWorking != bCacheWorkingState) | forceUpdate))
		{
			return;
		}
		bCacheWorkingState = isWorking;
		TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectBuildData.BuildCollectionId);
		if (data.rowOffset == 0)
		{
			return;
		}
		if (isWorking)
		{
			int frameTexture = data.frameTexture;
			m_moduleFrameTexture?.SetFrameId(frameTexture);
			m_imgBuilding.Value = "";
			return;
		}
		m_moduleFrameTexture?.SetFrameId(0);
		TDHomeCollectionWorld data2 = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_collectionId);
		if (data2.rowOffset != 0 && data2.pixelIcon != null && data2.pixelIcon.Length != 0)
		{
			m_imgBuilding.Value = data2.pixelIcon[0];
		}
	}

	private WorldCollectBuildData GetCollectBuildData()
	{
		return store.WorldCollectModule.OnGetDataByCollectBuildId(m_collectionId);
	}

	private void OnCollectionRefresh(EHomeStoreEvent id, VarList args)
	{
	}
}

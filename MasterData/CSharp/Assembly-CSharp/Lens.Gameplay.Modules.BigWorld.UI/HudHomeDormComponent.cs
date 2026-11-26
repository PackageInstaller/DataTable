using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomeDormComponent : MonoBehaviour
{
	private HomeDormView m_hudSysView;

	private EntityHandle m_homeObjectEntity;

	private HomeBuildData m_homeBuildData;

	private List<ulong> m_homeDormHeroGuidList;

	private int m_homeDormCharacterNum;

	private float m_cellSpaceDisValue = 100f;

	private uint m_buildGuid;

	private TableComponent<CellHomeDormBubble> m_cellTableComponent;

	[SerializeField]
	private LList m_cellList;

	[SerializeField]
	private GameObject rootGo;

	public CanvasGroup m_canvasGroup;

	public void Reset2Cache()
	{
		m_hudSysView = null;
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnBaseHomeBuildRefresh);
		UIEntityRegistry.ReleaseAndRemoveEntity(m_cellTableComponent);
		m_cellTableComponent.Clear();
		m_cellTableComponent = null;
		m_homeDormHeroGuidList = null;
		m_homeBuildData = null;
		m_homeObjectEntity = null;
		m_buildGuid = 0u;
	}

	public void Init(HomeDormView view)
	{
		m_hudSysView = view;
		m_homeObjectEntity = ((EntityToken)view.userToken).owner;
		HomeObjectEntityData homeObjectEntityData = m_homeObjectEntity?.GetEntity<HomeObjectEntity>().homeObjectData;
		m_buildGuid = homeObjectEntityData?.buildGuid ?? 0;
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(homeObjectEntityData?.buildGuid ?? 0);
		m_homeBuildData = buildData;
		m_homeDormHeroGuidList = m_homeBuildData?.GetHomeDormHeroGuidList();
		m_homeDormCharacterNum = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)(m_homeBuildData?.buildId ?? 0)).dormCharacterNum;
		m_homeDormCharacterNum = ((m_homeDormCharacterNum <= 3) ? m_homeDormCharacterNum : 3);
		List<float> dormAvatarPos = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_homeBuildData.buildId).dormAvatarPos;
		if (dormAvatarPos.Count > 0)
		{
			float x = dormAvatarPos.get_Item(0);
			float y = dormAvatarPos.get_Item(1);
			float z = dormAvatarPos.get_Item(2);
			float x2 = dormAvatarPos.get_Item(3);
			float y2 = dormAvatarPos.get_Item(4);
			float z2 = dormAvatarPos.get_Item(5);
			m_cellSpaceDisValue = dormAvatarPos.get_Item(6);
			Vector3 localPosition = new Vector3(x, y, z);
			Vector3 euler = new Vector3(x2, y2, z2);
			rootGo.transform.SetLocalPositionAndRotation(localPosition, Quaternion.Euler(euler));
		}
		else
		{
			m_cellSpaceDisValue = 100f;
		}
		m_cellTableComponent = UIEntityRegistry.CreateAndAddEntity<TableComponent<CellHomeDormBubble>>();
		if (m_cellList == null)
		{
			m_hudSysView.SetVisible(visible: false);
			return;
		}
		m_cellList.onAddHandler = OnListAddCell;
		m_cellList.onDeleteHandler = OnListDeleteCell;
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnBaseHomeBuildRefresh);
		RefreshHud();
	}

	public void Refresh()
	{
	}

	private void RefreshHud()
	{
		if (m_homeDormHeroGuidList == null)
		{
			m_hudSysView.SetVisible(visible: false);
			return;
		}
		if (m_cellList == null)
		{
			m_hudSysView.SetVisible(visible: false);
			return;
		}
		m_hudSysView.SetVisible(visible: true);
		m_cellList.totalCount = m_homeDormCharacterNum;
		m_cellList.ReloadData();
	}

	private void OnListAddCell(GameObject go, int index, bool isAnim)
	{
		CellHomeDormBubble cellHomeDormBubble = m_cellTableComponent?.Spawn(go, index);
		Rect rect = m_hudSysView?.Gameobject?.GetComponent<RectTransform>().rect ?? Rect.zero;
		if (!(rect == Rect.zero))
		{
			uint key = (uint)(index + 1);
			ulong heroGuid = (m_homeBuildData.HomeDormIndex2HeroGuid.ContainsKey(key) ? m_homeBuildData.HomeDormIndex2HeroGuid.get_Item(key) : 0);
			cellHomeDormBubble?.RefreshData(index, m_homeDormCharacterNum, m_cellSpaceDisValue, heroGuid, rect.width, rect.height, go);
			cellHomeDormBubble?.RefreshView();
		}
	}

	private void OnListDeleteCell(GameObject go, int index, bool isAnim)
	{
		m_cellTableComponent.Despawn(index);
	}

	private void OnBaseHomeBuildRefresh(EHomeEvents eHomeEvents, VarList varList)
	{
		List<uint> list = varList?.GetObject(0) as List<uint>;
		if (m_buildGuid != 0 && list.Contains(m_buildGuid))
		{
			m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildGuid);
			m_homeDormHeroGuidList = m_homeBuildData?.GetHomeDormHeroGuidList();
			RefreshHud();
		}
	}

	public float GetCanvasGroupAlpha()
	{
		if (m_canvasGroup != null)
		{
			return m_canvasGroup.alpha;
		}
		return 1f;
	}

	public void UpdateCanvasGroupAlpha(float value)
	{
		if (m_canvasGroup != null)
		{
			m_canvasGroup.alpha = value;
		}
	}
}

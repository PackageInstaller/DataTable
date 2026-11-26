using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetDuelMiniMap : UIModule
{
	private const string ON_POINTER_DOWN = "onPointerDown";

	private const string ON_POINTER_UP = "onPointerUp";

	private const string ON_POINTER_MOVE = "onPointerMove";

	private const string ON_END_DRAG = "onEndDrag";

	private const string MAP_IMG = "map_img";

	private const string PANEL_ACTIVE = "panel_active";

	private const string ACTIVE_CAMVIEW = "active_camview";

	private LDragButtonBinderWrap<UnityAction> m_onPointerDown;

	private LDragButtonBinderWrap<UnityAction> m_onPointerUp;

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onPointerMove;

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onEndDrag;

	private LRawImageBinderWrap<string> m_mapImg;

	private GameObjectBinderWrapBool m_panelActive;

	private GameObjectBinderWrapBool m_activeCamview;

	private const string CELL_MINI_POS = "cellMiniPos";

	private const string MARKROOT = "markroot";

	private const string RECT_CAM_VIEW = "rect_camView";

	private const string ROOT = "root";

	private RectTransform m_cellMiniPos;

	private RectTransform m_markroot;

	private RectTransform m_rectCamView;

	private RectTransform m_root;

	private KiBoDuelSceneManager m_kiBoDuelSceneMgr;

	private bool m_needGetEntity;

	private MapBuilderData m_mapData;

	private Action<EntityHandle> m_onEntityChangedHandler;

	private bool m_isBirdView;

	private bool m_isDrag;

	private CinemachineVirtualCamera m_virCam;

	private Vector3 m_lastCameraPos;

	private Vector2 m_p1;

	private Vector2 m_p2;

	private Vector2 m_center;

	private float m_viewWidth;

	private float m_viewHeight;

	private List<CellMiniPos> m_cellPool = new List<CellMiniPos>();

	private List<CellMiniPos> m_activeCells = new List<CellMiniPos>();

	private GameObject m_cellPrefab;

	private CellMiniPos m_playerIconCell;

	private Dictionary<int, CellMiniPos> m_entityCellMap = new Dictionary<int, CellMiniPos>();

	private float m_lastUpdateTime;

	private const float UPDATE_INTERVAL = 0.1f;

	private int m_currentRefreshIndex;

	private static readonly Vector3 HIDDEN_POSITION = new Vector3(10000f, 10000f, 0f);

	private float m_planeY
	{
		get
		{
			if (m_birdViewCameraTacticsManager == null)
			{
				return 0f;
			}
			return m_birdViewCameraTacticsManager.m_lookPosition.y;
		}
	}

	private Plane m_plane => new Plane(Vector3.up, new Vector3(0f, m_planeY, 0f));

	private BirdViewCameraTacticsManager m_birdViewCameraTacticsManager
	{
		get
		{
			if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
			{
				return AzurWorld.NestCoopKiboDuelMgr?.m_birdViewTactic;
			}
			return m_kiBoDuelSceneMgr?.m_birdViewTactic;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellMiniPos = bind.GetComponent<RectTransform>("cellMiniPos");
		m_markroot = bind.GetComponent<RectTransform>("markroot");
		m_rectCamView = bind.GetComponent<RectTransform>("rect_camView");
		m_root = bind.GetComponent<RectTransform>("root");
		m_onPointerDown = new LDragButtonBinderWrap<UnityAction>("onPointerDown", bind);
		m_onPointerUp = new LDragButtonBinderWrap<UnityAction>("onPointerUp", bind);
		m_onPointerMove = new LDragButtonBinderWrap<UnityAction<Vector2>>("onPointerMove", bind);
		m_onEndDrag = new LDragButtonBinderWrap<UnityAction<Vector2>>("onEndDrag", bind);
		m_mapImg = new LRawImageBinderWrap<string>("map_img", bind);
		m_panelActive = new GameObjectBinderWrapBool("panel_active", bind);
		m_activeCamview = new GameObjectBinderWrapBool("active_camview", bind);
		InitializeCellPool();
	}

	public override void Created()
	{
		m_onPointerDown.Add = OnPointerDown;
		m_onPointerUp.Add = OnPointerUp;
		m_onPointerMove.Add = OnPointerMove;
		m_onEndDrag.Add = OnEndDrag;
	}

	public override void OnPreOpen()
	{
		m_kiBoDuelSceneMgr = AzurWorld.KiBoDuelSceneMgr;
		UpdateSource.AddUpdateEventHandler(OnUpdate, "ModulePetDuelMiniMap.Update");
		m_kiBoDuelSceneMgr.GetBluePos();
		m_onEntityChangedHandler = OnEntityChanged;
		EntityManager.entityBirthHandler.Add(m_onEntityChangedHandler);
		EntityManager.entityOnRemoveHandler.Add(m_onEntityChangedHandler);
		m_lastUpdateTime = 0f;
		m_currentRefreshIndex = 0;
	}

	public override void OnClose()
	{
		m_kiBoDuelSceneMgr = null;
		if (m_onEntityChangedHandler != null)
		{
			EntityManager.entityBirthHandler.Remove(m_onEntityChangedHandler);
			EntityManager.entityOnRemoveHandler.Remove(m_onEntityChangedHandler);
			m_onEntityChangedHandler = null;
		}
		UpdateSource.RemoveUpdateEventHandler(OnUpdate);
		ClearCellPool();
	}

	public TDKiboDuelMap InitMap(int duelId)
	{
		if (m_birdViewCameraTacticsManager != null)
		{
			m_birdViewCameraTacticsManager.isDraggingMap = false;
		}
		int num = 0;
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(duelId);
			if (data == null)
			{
				m_panelActive.Value = false;
				return default;
			}
			num = data.mapId;
		}
		else
		{
			int num2 = AzurWorld.KiboDuelSystemMgr.GetNestSiteId();
			if (num2 == 0)
			{
				num2 = 1;
			}
			num = TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetData(num2).mapId;
		}
		if (Macro.IsKiboDuelSimulator)
		{
			num = KiboDuelSimulatorManager.instance.kiboDuelTeam.sceneId;
		}
		TDKiboDuelMap data2 = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(num);
		if (data2 == null)
		{
			m_panelActive.Value = false;
			return default;
		}
		int worldAreaId = data2.worldAreaId;
		bool flag = worldAreaId == 0;
		m_panelActive.Value = !flag;
		if (flag)
		{
			return data2;
		}
		TDWorldArea data3 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(worldAreaId);
		if (data3 != null)
		{
			string areaMap = data3.areaMap;
			m_mapImg.Value = areaMap;
		}
		m_mapData = new MapBuilderData(worldAreaId, m_root.rect.size, isMini: true);
		ParseData();
		return data2;
	}

	public void SwitchBirdView(bool enable)
	{
		m_isBirdView = enable;
		if (enable)
		{
			if (m_birdViewCameraTacticsManager != null)
			{
				m_virCam = m_birdViewCameraTacticsManager.cineMachineCamera;
			}
		}
		else
		{
			m_isDrag = false;
		}
	}

	private void OnEntityChanged(EntityHandle handle)
	{
		m_needGetEntity = true;
	}

	private void OnUpdate()
	{
		if (Time.time - m_lastUpdateTime < 0.1f)
		{
			return;
		}
		m_lastUpdateTime = Time.time;
		if (m_panelActive.Value && m_mapData != null)
		{
			if (m_needGetEntity)
			{
				m_needGetEntity = false;
				ParseData();
			}
			else
			{
				RefreshHalfCells();
			}
			UpdateCameraViewState();
		}
	}

	private void RefreshHalfCells()
	{
		if (m_activeCells.Count == 0)
		{
			return;
		}
		int num = Mathf.Max(1, m_activeCells.Count / 2);
		for (int i = 0; i < num; i++)
		{
			int num2 = (m_currentRefreshIndex + i) % m_activeCells.Count;
			if (num2 < m_activeCells.Count && m_activeCells.get_Item(num2) != null)
			{
				m_activeCells.get_Item(num2).Refresh();
			}
		}
		m_currentRefreshIndex = (m_currentRefreshIndex + num) % m_activeCells.Count;
	}

	private void ParseData()
	{
		List<KiBoDuelLuaWrapper.KiBoEntityData> allEntityData = KiBoDuelLuaWrapper.GetAllEntityData();
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
			List<int> list = new List<int>();
			List<int> npcHeroIdList = AzurWorld.NestCoopKiboDuelMgr.GetNpcHeroIdList();
			List<int> playerList = AzurWorld.NestCoopKiboDuelMgr.GetPlayerList();
			list.AddRange(npcHeroIdList);
			list.AddRange(playerList);
			foreach (int item2 in list)
			{
				EntityHandle entity = EntityManager.GetEntity(item2);
				if (entity != null && entity.entity != null && entity != playerMainControl)
				{
					KiBoDuelLuaWrapper.KiBoEntityData item = new KiBoDuelLuaWrapper.KiBoEntityData
					{
						entityTrans = entity.entity.transform.GetRawTransform(),
						campType = ECampType.Blue,
						entityType = EEntityType.NPC
					};
					allEntityData.Add(item);
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KiBoDuelLuaWrapper.KiBoEntityData item3 in allEntityData)
		{
			if (!(item3.entityTrans == null))
			{
				int instanceID = item3.entityTrans.GetInstanceID();
				hashSet.Add(instanceID);
				if (!m_entityCellMap.ContainsKey(instanceID))
				{
					DealEntityIcon(item3, instanceID);
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, CellMiniPos> item4 in m_entityCellMap)
		{
			if (!hashSet.Contains(item4.Key))
			{
				list2.Add(item4.Key);
				RecycleCell(item4.Value);
				m_activeCells.Remove(item4.Value);
			}
		}
		foreach (int item5 in list2)
		{
			m_entityCellMap.Remove(item5);
		}
		if (m_mapData != null && m_playerIconCell == null)
		{
			CreatePlayerIcon();
		}
	}

	private void DealEntityIcon(KiBoDuelLuaWrapper.KiBoEntityData entity, int entityId)
	{
		if (m_mapData == null)
		{
			return;
		}
		MiniMapIconType iconType = MiniMapIconType.PlayerPet;
		bool flag = false;
		if (entity.campType == ECampType.Red)
		{
			if (entity.entityType == EEntityType.BaseTower)
			{
				iconType = MiniMapIconType.EnemyTower;
				flag = true;
			}
			else if (entity.entityType == EEntityType.KiBo)
			{
				iconType = MiniMapIconType.EnemyPet;
				flag = true;
			}
			else if (entity.entityType == EEntityType.KiBoMonster)
			{
				iconType = MiniMapIconType.EnemyPet;
				flag = true;
			}
			else if (entity.entityType == EEntityType.KiBoBoss)
			{
				iconType = MiniMapIconType.EnemyPet;
				flag = true;
			}
			else if (entity.entityType == EEntityType.DefenseTower)
			{
				iconType = MiniMapIconType.EnemyDefenceTower;
				flag = true;
			}
		}
		else if (entity.campType == ECampType.Blue)
		{
			if (entity.entityType == EEntityType.BaseTower)
			{
				iconType = MiniMapIconType.PlayerTower;
				flag = true;
			}
			else if (entity.entityType == EEntityType.KiBo)
			{
				iconType = MiniMapIconType.PlayerPet;
				flag = true;
			}
			else if (entity.entityType == EEntityType.KiBoMonster)
			{
				iconType = MiniMapIconType.PlayerPet;
				flag = true;
			}
			else if (entity.entityType == EEntityType.DefenseTower)
			{
				iconType = MiniMapIconType.PlayerDefenceTower;
				flag = true;
			}
			else if (entity.entityType == EEntityType.NPC)
			{
				iconType = MiniMapIconType.TeamMate;
				flag = true;
			}
		}
		if (flag)
		{
			CellMiniPos cellMiniPos = CreateEntityIcon(iconType, entity.entityTrans);
			if (cellMiniPos != null)
			{
				m_entityCellMap.set_Item(entityId, cellMiniPos);
			}
		}
	}

	private CellMiniPos CreateEntityIcon(MiniMapIconType iconType, Transform entityTransform)
	{
		CellMiniPos cellFromPool = GetCellFromPool();
		if (cellFromPool != null)
		{
			cellFromPool.SetMapData(m_mapData);
			cellFromPool.SetEntityTransform(entityTransform);
			cellFromPool.selectTabId.Value = (int)iconType;
			m_activeCells.Add(cellFromPool);
		}
		return cellFromPool;
	}

	private void CreatePlayerIcon()
	{
		m_playerIconCell = GetCellFromPool();
		if (m_playerIconCell != null)
		{
			m_playerIconCell.SetMapData(m_mapData);
			m_playerIconCell.selectTabId.Value = 2;
			m_activeCells.Add(m_playerIconCell);
		}
	}

	private void UpdateCameraViewState()
	{
		if (m_isBirdView && (m_isDrag || (m_birdViewCameraTacticsManager != null && m_birdViewCameraTacticsManager.isUnderControl)))
		{
			UpdateCameraView();
			m_activeCamview.Value = true;
		}
		else
		{
			m_activeCamview.Value = false;
		}
	}

	private void UpdateCameraView()
	{
		if (m_virCam == null || m_virCam.transform.position == m_lastCameraPos)
		{
			return;
		}
		m_lastCameraPos = m_virCam.transform.position;
		Ray[] farFrustumRays = CameraUtility.GetFarFrustumRays(m_virCam);
		m_rectCamView.rotation = Quaternion.identity;
		Plane plane = m_plane;
		if (farFrustumRays == null)
		{
			return;
		}
		int num = 0;
		int num2 = 2;
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			num = 2;
			num2 = 4;
		}
		for (int i = num; i < num2; i++)
		{
			Ray ray = farFrustumRays[i];
			if (plane.Raycast(ray, out var enter))
			{
				Vector3 point = ray.GetPoint(enter);
				Vector2 vector = WorldToLocal(point);
				switch (i)
				{
				case 0:
					m_p1 = vector;
					break;
				case 1:
					m_p2 = vector;
					break;
				}
			}
		}
		if (m_p1 != Vector2.zero && m_p2 != Vector2.zero)
		{
			m_viewWidth = Vector2.Distance(m_p1, m_p2);
		}
		Ray ray2 = new Ray(m_virCam.transform.position, m_virCam.transform.forward);
		if (plane.Raycast(ray2, out var enter2))
		{
			Vector3 point2 = ray2.GetPoint(enter2);
			m_center = WorldToLocal(point2);
			m_rectCamView.localPosition = new Vector3(m_center.x, m_center.y, 0f);
			if (m_p1 != Vector2.zero && m_p2 != Vector2.zero)
			{
				Vector2 b = (m_p1 + m_p2) / 2f;
				m_viewHeight = Vector2.Distance(m_center, b) * 2f;
				m_rectCamView.sizeDelta = new Vector2((m_viewWidth > 0f) ? m_viewWidth : m_viewHeight, m_viewHeight);
			}
		}
	}

	private Vector2 WorldToLocal(Vector3 worldPos)
	{
		if (m_mapData == null)
		{
			return Vector2.zero;
		}
		return m_mapData.WorldToLocal(worldPos);
	}

	private Vector3 LocalToWorld(Vector2 localPos)
	{
		if (m_mapData == null)
		{
			return Vector3.zero;
		}
		return m_mapData.LocalToWorld(localPos);
	}

	private void SetCameraPos(Vector3 pos)
	{
		pos.y = m_planeY;
		if (AzurWorld.KiboDuelSystemMgr.IsInNestCoop())
		{
			AzurWorld.NestCoopKiboDuelMgr.m_birdViewTactic?.SetLookTarget(new Vector3(pos.x, pos.y, pos.z));
		}
		else if (m_kiBoDuelSceneMgr != null && m_kiBoDuelSceneMgr.m_birdViewTactic != null)
		{
			m_kiBoDuelSceneMgr.m_birdViewTactic.SetLookTarget(new Vector3(pos.x, pos.y, pos.z));
		}
	}

	public void OnPointerDown()
	{
		if (m_isBirdView)
		{
			m_isDrag = true;
			if (m_birdViewCameraTacticsManager != null)
			{
				m_birdViewCameraTacticsManager.isDraggingMap = true;
			}
			Vector3 mousePosition = Input.mousePosition;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_root, new Vector2(mousePosition.x, mousePosition.y), CameraManager.uiCamera, out var localPoint);
			Vector3 cameraPos = LocalToWorld(localPoint);
			SetCameraPos(cameraPos);
		}
	}

	public void OnPointerUp()
	{
		m_isDrag = false;
		if (m_birdViewCameraTacticsManager != null)
		{
			m_birdViewCameraTacticsManager.isDraggingMap = false;
		}
	}

	public void MarkBirdViewDrag()
	{
	}

	private void OnPointerMove(Vector2 pos)
	{
		if (m_isBirdView && m_isDrag)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_root, pos, CameraManager.uiCamera, out var localPoint);
			if (m_birdViewCameraTacticsManager != null)
			{
				m_birdViewCameraTacticsManager.isDraggingMap = true;
			}
			Vector3 cameraPos = LocalToWorld(localPoint);
			SetCameraPos(cameraPos);
		}
	}

	private void OnEndDrag(Vector2 pos)
	{
		m_isDrag = false;
		if (m_birdViewCameraTacticsManager != null)
		{
			m_birdViewCameraTacticsManager.isDraggingMap = false;
		}
	}

	private void InitializeCellPool()
	{
		if (m_markroot != null)
		{
			m_cellPrefab = m_cellMiniPos.gameObject;
			RectTransform component = m_cellPrefab.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchoredPosition = new Vector2(HIDDEN_POSITION.x, HIDDEN_POSITION.y);
			}
		}
	}

	private CellMiniPos GetCellFromPool()
	{
		CellMiniPos cellMiniPos = null;
		if (m_cellPool.Count > 0)
		{
			cellMiniPos = m_cellPool.get_Item(m_cellPool.Count - 1);
			m_cellPool.RemoveAt(m_cellPool.Count - 1);
		}
		else
		{
			cellMiniPos = CreateNewCell();
		}
		return cellMiniPos;
	}

	private CellMiniPos CreateNewCell()
	{
		if (m_cellPrefab == null || m_markroot == null)
		{
			return null;
		}
		GameObject result = AzurAssets.Instantiate(m_cellPrefab, isAsync: false, m_markroot).Result;
		RectTransform component = result.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = new Vector2(HIDDEN_POSITION.x, HIDDEN_POSITION.y);
		}
		return AddModuleMulti<CellMiniPos, GameObject>(this, result);
	}

	private void RecycleCell(CellMiniPos cell)
	{
		if (cell == null)
		{
			return;
		}
		if (cell.gameObject != null)
		{
			RectTransform component = cell.gameObject.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchoredPosition = new Vector2(HIDDEN_POSITION.x, HIDDEN_POSITION.y);
			}
		}
		if (!m_cellPool.Contains(cell))
		{
			m_cellPool.Add(cell);
		}
	}

	private void RecycleAllCells()
	{
		foreach (CellMiniPos activeCell in m_activeCells)
		{
			RecycleCell(activeCell);
		}
		m_activeCells.Clear();
		m_currentRefreshIndex = 0;
	}

	private void ClearCellPool()
	{
		RecycleAllCells();
		foreach (CellMiniPos item in m_cellPool)
		{
			if (item != null)
			{
				if (item.gameObject != null)
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
				((IDestroy)item)?.Destroy();
			}
		}
		m_cellPool.Clear();
		m_entityCellMap.Clear();
		m_playerIconCell = null;
	}
}

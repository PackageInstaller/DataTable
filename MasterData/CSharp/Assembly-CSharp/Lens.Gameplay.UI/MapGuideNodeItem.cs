using System;
using System.Collections.Generic;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapGuideNodeItem : UIModule
{
	public class Const
	{
		public static string simple = "simple";

		public static string go_simplebg = "go_simplebg";

		public static string simpleIcon = "simpleIcon";

		public static string complex = "complex";

		public static string complexIconBg = "complexIconBg";

		public static string complexIconBossBg = "complexIconBossBg";

		public static string go_bossbg = "go_bossbg";

		public static string go_nodeIconbossBg = "go_nodeIconbossBg";

		public static string go_normalbg = "go_normalbg";

		public static string complexIcon = "complexIcon";

		public static string complexIcon_noMask = "complexIcon_noMask";

		public static string maskIcon = "maskIcon";

		public static string noMaskIcon = "noMaskIcon";

		public static string guidePoint = "guidePoint";

		public static string targetDirection = "targetDirection";

		public static string distance_label = "distance_label";
	}

	public Dictionary<mapSievingType, int> NPCENTITYNODE = new Dictionary<mapSievingType, int>
	{
		{
			mapSievingType.kiboDuel,
			1
		},
		{
			mapSievingType.kiboduelGroup,
			1
		},
		{
			mapSievingType.npc,
			1
		},
		{
			mapSievingType.entrustTaskNpc,
			1
		}
	};

	private Camera mainCamera;

	private RectTransform rectTrans;

	private Canvas limitCanvas;

	public float tiggerRange;

	public MainCityGuidePoint m_guidePoint;

	private float showWidth;

	private float showHeight;

	private Vector3 middlePoint;

	private Vector3 vector_up;

	private Vector3 vector_up_v2;

	private Vector3 targetPos;

	private float screenHeight;

	private float screenWidth;

	private float judgeWidth;

	private float judgeHeight;

	private bool showEffect;

	private Dictionary<mapSievingType, int> complexType = new Dictionary<mapSievingType, int>
	{
		{
			mapSievingType.boss,
			1
		},
		{
			mapSievingType.dungeonBoss,
			1
		},
		{
			mapSievingType.dungeon,
			1
		},
		{
			mapSievingType.dynamicDungeon,
			1
		},
		{
			mapSievingType.collection,
			1
		},
		{
			mapSievingType.mapCollectionItem,
			1
		},
		{
			mapSievingType.monsterBoss,
			1
		}
	};

	private static readonly HashSet<mapSievingType> KeepTraceOnArrivalTypes = new HashSet<mapSievingType> { mapSievingType.kiboGroup };

	private const int SpecialKiboFilterMarkId = 9913;

	private HashSet<int> m_SpecialKiboMainScreenRangeIds;

	public LuaTable nodeTarget;

	public NodeTargetInfo nodeTargetInfo;

	private string bloodBarNode;

	public RectTransform m_targetDirection;

	public RectTransform m_guidePointTransfrom;

	public UIEffectControl m_effect;

	public LImage m_complexIcon;

	private static bool ShouldKeepTraceOnArrival(mapSievingType nodeType)
	{
		return KeepTraceOnArrivalTypes.Contains(nodeType);
	}

	public void SetSpecialKiboMainScreenRangeIds(HashSet<int> worldMapIds)
	{
		m_SpecialKiboMainScreenRangeIds = worldMapIds;
	}

	public override void Created()
	{
		bind.SetBool(Const.simple, val: false);
		bind.SetBool(Const.go_simplebg, val: false);
		bind.SetString(Const.simpleIcon, "");
		bind.SetBool(Const.complex, val: false);
		bind.SetString(Const.complexIconBg, "");
		bind.SetString(Const.complexIconBossBg, "");
		bind.SetBool(Const.go_bossbg, val: false);
		bind.SetBool(Const.go_nodeIconbossBg, val: false);
		bind.SetBool(Const.go_normalbg, val: false);
		bind.SetString(Const.complexIcon, "");
		bind.SetString(Const.complexIcon_noMask, "");
		bind.SetBool(Const.maskIcon, val: false);
		bind.SetBool(Const.noMaskIcon, val: false);
		bind.SetBool(Const.guidePoint, val: false);
		bind.SetBool(Const.targetDirection, val: false);
		bind.SetString(Const.distance_label, "");
		m_targetDirection = bind.GetComponent<RectTransform>("targetDirection");
		m_guidePointTransfrom = bind.GetComponent<RectTransform>("guidePointTransfrom");
		m_effect = bind.GetComponent<UIEffectControl>("effect");
		m_complexIcon = bind.GetComponent<LImage>("complexIcon");
		m_guidePoint = bind.GetComponent<MainCityGuidePoint>("guideTracePoint");
	}

	public void Init()
	{
		mainCamera = CameraManager.mainCamera;
		rectTrans = m_guidePointTransfrom;
		float num = Mathf.Min(Screen.width / 1920, Screen.height / 1080);
		screenHeight = (float)Screen.height / num;
		screenWidth = (float)Screen.width / num;
		showWidth = screenWidth * 0.65f / 2f;
		showHeight = screenHeight * 0.8f / 2f;
		judgeWidth = (float)Screen.width * 0.65f / 2f;
		judgeHeight = (float)Screen.height * 0.8f / 2f;
		middlePoint = new Vector3(Screen.width / 2, Screen.height / 2);
		vector_up = Vector3.up;
		vector_up_v2 = new Vector3(0f, 1f);
		showEffect = false;
		bloodBarNode = string.Empty;
		if (nodeTargetInfo != null)
		{
			mapSievingType nodeType = (mapSievingType)nodeTargetInfo.nodeType;
			ApplyNodeTargetVisual(nodeType, nodeTargetInfo.icon, nodeTargetInfo.iconBg);
			if (!NPCENTITYNODE.ContainsKey(nodeType))
			{
				return;
			}
			TDWorldmap data = TDWorldmapTable.GetData((nodeTargetInfo.worldMapId > 0) ? nodeTargetInfo.worldMapId : nodeTargetInfo.id, (int)nodeTargetInfo.sceneId);
			if (data != null)
			{
				int spawnerId = data.spawnerId;
				switch (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId).basicType)
				{
				case 1:
				{
					int resourceId = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId).resourceId;
					bloodBarNode = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(resourceId).bloodBarNode;
					break;
				}
				case 2:
					bloodBarNode = string.Empty;
					break;
				}
			}
			return;
		}
		LuaTable luaTable = nodeTarget;
		if (luaTable == null)
		{
			return;
		}
		mapSievingType mapSievingType2 = (mapSievingType)luaTable.Get<int>("nodeType");
		ApplyNodeTargetVisual(mapSievingType2, luaTable.Get<string>("icon"), luaTable.Get<string>("iconBg"));
		if (!NPCENTITYNODE.ContainsKey(mapSievingType2))
		{
			return;
		}
		TDWorldmap data2 = TDWorldmapTable.GetData(luaTable.Get<int>("id"), luaTable.Get<int>("sceneId"));
		if (data2 != null)
		{
			int spawnerId2 = data2.spawnerId;
			switch (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId2).basicType)
			{
			case 1:
			{
				int resourceId2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId2).resourceId;
				bloodBarNode = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(resourceId2).bloodBarNode;
				break;
			}
			case 2:
				bloodBarNode = string.Empty;
				break;
			}
		}
	}

	private void ApplyNodeTargetVisual(mapSievingType nodeType, string icon, string iconBg)
	{
		if (icon == null)
		{
			icon = string.Empty;
		}
		if (iconBg == null)
		{
			iconBg = string.Empty;
		}
		bind.SetBool(Const.go_simplebg, val: false);
		bind.SetBool(Const.go_bossbg, val: false);
		bind.SetBool(Const.go_nodeIconbossBg, val: false);
		bind.SetBool(Const.go_normalbg, val: false);
		bind.SetBool(Const.maskIcon, val: false);
		bind.SetBool(Const.noMaskIcon, val: false);
		bind.SetString(Const.complexIcon, string.Empty);
		bind.SetString(Const.complexIcon_noMask, string.Empty);
		bind.SetString(Const.simpleIcon, string.Empty);
		if (complexType.ContainsKey(nodeType) && complexType.get_Item(nodeType) == 1)
		{
			bind.SetBool(Const.simple, val: false);
			bind.SetBool(Const.complex, val: true);
			bind.SetString(Const.complexIconBg, iconBg);
			bind.SetString(Const.complexIconBossBg, iconBg);
			bool flag = nodeType == mapSievingType.boss || nodeType == mapSievingType.dungeonBoss || nodeType == mapSievingType.monsterBoss;
			bind.SetBool(Const.go_bossbg, flag);
			bind.SetBool(Const.go_nodeIconbossBg, flag);
			bind.SetBool(Const.go_normalbg, !flag);
			if (flag)
			{
				bind.SetString(Const.complexIcon, icon);
				bind.SetBool(Const.maskIcon, !string.IsNullOrEmpty(icon));
			}
			else if (nodeType == mapSievingType.collection)
			{
				bind.SetString(Const.complexIcon, icon);
			}
			else
			{
				bind.SetString(Const.complexIcon_noMask, icon);
				bind.SetBool(Const.noMaskIcon, val: true);
			}
			string text = iconBg;
			if (nodeType == mapSievingType.mapCollectionItem && string.IsNullOrEmpty(iconBg))
			{
				text = "UI/Atlas/MapNode/tex_areamap_icon_fieldbg.png";
				bind.SetString(Const.complexIconBg, text);
			}
		}
		else
		{
			bind.SetBool(Const.simple, val: true);
			bind.SetBool(Const.complex, val: false);
			bind.SetString(Const.simpleIcon, icon);
			if (nodeType == mapSievingType.kiboGroup)
			{
				bind.SetBool(Const.go_simplebg, val: true);
			}
		}
	}

	public override void OnHide()
	{
		showEffect = false;
		m_effect.Play();
	}

	public override void OnClose()
	{
		mainCamera = null;
		rectTrans = null;
		limitCanvas = null;
		showWidth = -1f;
		showHeight = -1f;
		middlePoint = Vector3.zero;
	}

	protected void CommonLogicProcess(Vector3 entityPos, Canvas limitCanvas, RectTransform guidePointViewPort, float deltaHeight = 0f)
	{
		m_guidePoint.RefreshTargetPos(entityPos.x, entityPos.y, entityPos.z, guidePointViewPort, tiggerRange, deltaHeight);
	}

	private void ShowPointEffect()
	{
		if (bind.Get<GameObject>(Const.guidePoint).activeSelf)
		{
			m_effect.Play();
		}
	}

	private bool JudgeIsOutScreen(Vector3 screenPoint)
	{
		if (screenPoint.x > (float)Screen.width || screenPoint.x < 0f || screenPoint.y > (float)Screen.height || screenPoint.y < 0f)
		{
			return true;
		}
		Vector3 normalized = new Vector3(screenPoint.x - middlePoint.x, screenPoint.y - middlePoint.y).normalized;
		Vector3 rhs = vector_up_v2;
		float f = Mathf.Tan(Mathf.Acos(Mathf.Clamp(Vector3.Dot(normalized, rhs), -1f, 1f)) * (180f / MathF.PI) * (MathF.PI / 180f));
		f = Mathf.Abs(f);
		float num = screenPoint.y - middlePoint.y;
		float num2 = num * f;
		if (num2 * num2 / (judgeWidth * judgeWidth) + num * num / (judgeHeight * judgeHeight) > 1f)
		{
			return true;
		}
		return false;
	}

	private void SetScreenPosOutScreen(Vector3 taskEntityPos, Vector3 playerPos, Vector3 cross, RectTransform guidePointViewPort)
	{
		Vector3 vector = new Vector3(taskEntityPos.x - playerPos.x, taskEntityPos.y - playerPos.y, taskEntityPos.z - playerPos.z);
		Vector3 normalized = projectOnPlane(vector - mainCamera.transform.forward, mainCamera.transform.forward).normalized;
		float deg = Mathf.Acos(Mathf.Clamp(Vector3.Dot(mainCamera.transform.up, normalized), -1f, 1f)) * (180f / MathF.PI);
		CalculatePos(deg, cross, guidePointViewPort);
	}

	private void CalculatePos(float deg, Vector3 cross, RectTransform guidePointViewPort)
	{
		Vector3 vector = new Vector3(0f, 0f, 0f);
		float f = Mathf.Tan(deg * (MathF.PI / 180f));
		f = Mathf.Abs(f);
		vector.y = judgeWidth * judgeHeight * Mathf.Sqrt(1f / (judgeWidth * judgeHeight + judgeHeight * judgeHeight * f * f));
		vector.x = vector.y * f;
		if (deg == 0f)
		{
			vector.y = showHeight;
		}
		if (deg > 90f)
		{
			vector.y = 0f - vector.y;
		}
		if (cross.y > 0f)
		{
			vector.x = 0f - vector.x;
			m_targetDirection.eulerAngles = new Vector3(180f, 0f, (0f - deg) * 1f);
		}
		else
		{
			m_targetDirection.eulerAngles = new Vector3(180f, 0f, deg * 1f);
		}
		vector.x = middlePoint.x + vector.x;
		vector.y = middlePoint.y + vector.y;
		Vector2 screenPoint = new Vector2(vector.x, vector.y);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(guidePointViewPort, screenPoint, CameraManager.uiCamera, out var localPoint);
		rectTrans.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
		bind.SetBool(Const.targetDirection, val: true);
	}

	private Vector3 GetClampPos(Vector3 pos, Rect area)
	{
		Vector3 result = new Vector3(0f, 0f);
		result.x = Mathf.Clamp(pos.x, area.xMin, area.xMax);
		result.y = Mathf.Clamp(pos.y, area.yMin, area.yMax);
		return result;
	}

	private Rect CalRectByCanvas(Vector2 uiSize)
	{
		Rect result = new Rect(0f, 0f, 0f, 0f);
		float num = Screen.width;
		float num2 = Screen.height;
		result.xMax = num - uiSize.x / 2f;
		result.yMax = num2 - uiSize.y / 2f;
		result.xMin = uiSize.x / 2f;
		result.yMin = uiSize.y / 2f;
		return result;
	}

	public void RefreshTargetPointNodeTarget(Canvas limitCanvas, RectTransform guidePointViewPort)
	{
		if (AzurWorld.areaManager.GetMapAreaId() <= 0)
		{
			return;
		}
		if (nodeTargetInfo != null)
		{
			RefreshTargetPointFromNodeTargetInfo(limitCanvas, guidePointViewPort);
			return;
		}
		LuaTable luaTable = nodeTarget;
		if (luaTable == null)
		{
			return;
		}
		if (AzurWorld.Instance.CurWorldId != luaTable.Get<int>("sceneId"))
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<AliveEntity>() == null)
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		bind.SetBool(Const.guidePoint, val: true);
		Vector3 vector = luaTable.Get<Vector3>("pos");
		if (NPCENTITYNODE.ContainsKey((mapSievingType)luaTable.Get<int>("nodeType")))
		{
			EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(luaTable.Get<int>("id"));
			if (entityHandle?.GetEntity<WorldEntity>() != null)
			{
				targetPos = vector;
				if (!string.IsNullOrEmpty(bloodBarNode))
				{
					Transform transform = FindTransByName(entityHandle.GetEntity<WorldEntity>().transform.gameObject, bloodBarNode);
					if (transform != null)
					{
						targetPos = transform.position;
						targetPos = GetRealPos(targetPos);
						targetPos.y += 0.7f;
					}
				}
				else
				{
					targetPos.y += 1.7f;
				}
				vector = new Vector3(targetPos.x, targetPos.y, targetPos.z);
			}
		}
		float deltaHeight = luaTable.Get<float>("deltaHeight");
		CommonLogicProcess(vector, limitCanvas, guidePointViewPort, deltaHeight);
		if (Mathf.Floor(Vector3.Distance(controllingEntity.GetEntity<AliveEntity>().transform.position, vector)) <= GetDisposeDistance() && luaTable.Get<int>("nodeType") != 100)
		{
			if (luaTable.Get<int>("nodeType") == 23 || luaTable.Get<int>("nodeType") == 22)
			{
				StoreManager.GetStore<MapStore>().DisposeExploreNodeTargetByNode(luaTable.Get<int>("nodeType"), luaTable.Get<int>("id"));
				LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_mapGuideNodeItem");
			}
			else if (!Azur.Gameplay.UI.UIManager.IsPageShowed("pageBigMap") && !ShouldKeepTraceOnArrival((mapSievingType)luaTable.Get<int>("nodeType")))
			{
				StoreManager.GetStore<MapStore>().DisposeNodeTarget();
				LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_mapGuideNodeItem");
			}
		}
	}

	private void RefreshTargetPointFromNodeTargetInfo(Canvas limitCanvas, RectTransform guidePointViewPort)
	{
		NodeTargetInfo nodeTargetInfo = this.nodeTargetInfo;
		if (nodeTargetInfo == null || nodeTargetInfo.sceneId == 0)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		if (nodeTargetInfo.battleExploreSnapshot && store.IsBattleExploreTraceBlockedByFlightChase())
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		if (AzurWorld.Instance.CurWorldId != (int)nodeTargetInfo.sceneId)
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<AliveEntity>() == null)
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		if (!store.TryGetTraceDisplayPosition(nodeTargetInfo, out var position))
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		if (!nodeTargetInfo.useSnapshotPosOnly && NPCENTITYNODE.ContainsKey((mapSievingType)nodeTargetInfo.nodeType))
		{
			EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(nodeTargetInfo.id);
			if (entityHandle?.GetEntity<WorldEntity>() != null)
			{
				targetPos = position;
				if (!string.IsNullOrEmpty(bloodBarNode))
				{
					Transform transform = FindTransByName(entityHandle.GetEntity<WorldEntity>().transform.gameObject, bloodBarNode);
					if (transform != null)
					{
						targetPos = transform.position;
						targetPos = GetRealPos(targetPos);
						targetPos.y += 0.7f;
					}
				}
				else
				{
					targetPos.y += 1.7f;
				}
				position = new Vector3(targetPos.x, targetPos.y, targetPos.z);
			}
		}
		float num = Mathf.Floor(Vector3.Distance(controllingEntity.GetEntity<AliveEntity>().transform.position, position));
		mapSievingType nodeType = (mapSievingType)nodeTargetInfo.nodeType;
		if (ShouldSuppressSpecialKiboGuide(nodeTargetInfo, nodeType))
		{
			bind.SetBool(Const.guidePoint, val: false);
			bind.SetBool(Const.targetDirection, val: false);
			bind.SetString(Const.distance_label, string.Empty);
		}
		else
		{
			bind.SetBool(Const.guidePoint, val: true);
			bind.SetBool(Const.targetDirection, val: true);
			CommonLogicProcess(position, limitCanvas, guidePointViewPort, nodeTargetInfo.deltaHeight);
			bind.SetString(Const.distance_label, num.ToString());
		}
		if (num > GetDisposeDistance() || nodeTargetInfo.battleExploreDisableProximityDispose)
		{
			return;
		}
		switch (nodeType)
		{
		case mapSievingType.mapCollectionItem:
			break;
		case mapSievingType.challenge:
		case mapSievingType.explore:
			if (!nodeTargetInfo.battleExploreDisableProximityDispose)
			{
				DisposeArrivedNodeTarget();
				LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_mapGuideNodeItem");
			}
			break;
		default:
			if (!Azur.Gameplay.UI.UIManager.IsPageShowed("pageBigMap") && !ShouldKeepTraceOnArrival(nodeType))
			{
				DisposeArrivedNodeTarget();
				LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_mapGuideNodeItem");
			}
			break;
		}
	}

	private bool ShouldSuppressSpecialKiboGuide(NodeTargetInfo info, mapSievingType nodeType)
	{
		if (nodeType != mapSievingType.specialPet && info.filterMarkId != 9913)
		{
			return false;
		}
		int item = ((info.worldMapId > 0) ? info.worldMapId : info.id);
		return m_SpecialKiboMainScreenRangeIds.Contains(item);
	}

	protected virtual void DisposeArrivedNodeTarget()
	{
		StoreManager.GetStore<MapStore>().DisposeNodeTarget();
	}

	public virtual float GetDisposeDistance()
	{
		TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(nodeTargetInfo?.nodeType ?? 0);
		if (data.rowOffset > 0)
		{
			return data.guideDisposeDistance;
		}
		return 10f;
	}

	private Vector3 GetRealPos(Vector3 targetPos)
	{
		LuaUtility.GetRootTransformPoint(targetPos.x, targetPos.y, targetPos.z, out var x, out var y, out var z);
		return new Vector3(x, y, z);
	}

	private Vector3 projectOnPlane(Vector3 vector, Vector3 planeNormal)
	{
		float num = Vector3.Dot(planeNormal, planeNormal);
		if (num <= 0f)
		{
			return vector;
		}
		float num2 = Vector3.Dot(vector, planeNormal);
		return new Vector3(vector.x - planeNormal.x * num2 / num, vector.y - planeNormal.y * num2 / num, vector.z - planeNormal.z * num2 / num);
	}

	private Transform FindTransByName(GameObject go, string name)
	{
		ModelControl component = gameObject.transform.GetComponent<ModelControl>();
		Transform transform = null;
		if (component != null)
		{
			transform = component.GetTransByName(name);
		}
		_ = transform == null;
		return FindTransByName(name, gameObject.transform);
	}

	private Transform FindTransByName(string name, Transform t)
	{
		Transform transform = t.Find(name);
		if (transform == null)
		{
			int num = t.childCount - 1;
			for (int i = 0; i < num; i++)
			{
				Transform child = t.GetChild(i);
				Transform transform2 = FindTransByName(name, child);
				if (transform2 != null)
				{
					return transform2;
				}
			}
		}
		return transform;
	}
}

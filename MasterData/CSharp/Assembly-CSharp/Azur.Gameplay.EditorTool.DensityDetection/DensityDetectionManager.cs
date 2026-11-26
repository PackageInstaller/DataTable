using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using NativeTrees;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.EditorTool.DensityDetection;

[ExecuteInEditMode]
public class DensityDetectionManager : MonoBehaviour
{
	private static DensityDetectionManager s_Instance;

	private static string s_GameObjectName = "[DensityDetection]";

	private Color m_ErrorColor = new Color(1f, 0f, 0f, 0.1f);

	private Color m_WarningColor = new Color(1f, 1f, 0f, 0.1f);

	private Color m_InfoColor = new Color(0f, 1f, 0f, 0.1f);

	private DensityDetectionDrawer m_Drawer;

	private Dictionary<EDensityDetectionLevel, DensityDetectionDrawer> m_Level2DrawerDict;

	private NativeQuadtree<DensityDetectionMemberIndex> m_MemberQuadTree;

	private Dictionary<DensityDetectionMemberIndex, DensityDetectionMemberInfo> m_MemberInfos;

	private NativeHashSet<DensityDetectionMemberIndex> m_CheckResult;

	private Stack<DensityDetectionMemberInfo> m_CacheMemberInfoStack;

	private List<DensityDetectionMemberInfo> m_DetectionMemberInfoList;

	private Vector2 m_MinPos;

	private Vector2 m_MaxPos;

	private float m_CheckRadius = 70f;

	private int m_CheckErrorNum = 22;

	private int m_CheckWarningNum = 16;

	private int m_CheckErrorCost = 30;

	private int m_CheckWarningCost = 20;

	private EDensityDetectionObjType m_CheckObjType = EDensityDetectionObjType.All;

	private EDensityDetectionDebugDrawMode m_DebugDrawMode;

	private DensityDetectionDrawer m_DetectionObjectDrawer;

	private bool m_IsDrawDetectionObject;

	private Color m_DrawDetectionObjectColor = Color.cyan;

	private Dictionary<EDensityDetectionObjType, DensityDetectionMemberDrawer> m_MemberDrawerDict = new Dictionary<EDensityDetectionObjType, DensityDetectionMemberDrawer>();

	public static DensityDetectionManager Instance
	{
		get
		{
			if (s_Instance == null)
			{
				GameObject gameObject = GameObject.Find(s_GameObjectName);
				if (!gameObject)
				{
					gameObject = new GameObject(s_GameObjectName);
				}
				gameObject.hideFlags = HideFlags.DontSave;
				if ((object)s_Instance == null)
				{
					s_Instance = gameObject.GetOrAddComponent<DensityDetectionManager>();
				}
				s_Instance.Init();
			}
			return s_Instance;
		}
	}

	public static bool HasInstance => s_Instance != null;

	public float CheckRadius => m_CheckRadius;

	public int CheckErrorNum => m_CheckErrorNum;

	public int CheckWarningNum => m_CheckWarningNum;

	public int CheckErrorCost => m_CheckErrorCost;

	public int CheckWarningCost => m_CheckWarningCost;

	public EDensityDetectionDebugDrawMode DebugDrawMode => m_DebugDrawMode;

	public EDensityDetectionObjType CheckObjType => m_CheckObjType;

	public bool IsDrawDetectionObject => m_IsDrawDetectionObject;

	public Color DrawDetectionObjectColor => m_DrawDetectionObjectColor;

	public bool UseCost { get; set; } = true;

	public ETimePeriod ExternalTimeFilter { get; set; }

	public static void Recreate()
	{
		if ((bool)s_Instance)
		{
			Object.DestroyImmediate(s_Instance.gameObject);
			s_Instance = null;
		}
		Instance.Init();
	}

	public void Awake()
	{
		if (s_Instance == null)
		{
			s_Instance = gameObject.GetComponent<DensityDetectionManager>();
		}
		Init();
	}

	private void OnDestroy()
	{
		foreach (DensityDetectionDrawer value in m_Level2DrawerDict.Values)
		{
			value.Destory();
		}
		foreach (DensityDetectionMemberDrawer value2 in m_MemberDrawerDict.Values)
		{
			value2.Destroy();
		}
		m_MemberDrawerDict.Clear();
		m_Level2DrawerDict.Clear();
		m_DetectionObjectDrawer.Destory();
		m_DetectionObjectDrawer = null;
		m_CheckResult.Dispose();
		s_Instance = null;
	}

	public void Init()
	{
		if (m_MemberInfos == null)
		{
			m_MemberInfos = new Dictionary<DensityDetectionMemberIndex, DensityDetectionMemberInfo>();
			m_CacheMemberInfoStack = new Stack<DensityDetectionMemberInfo>();
			m_DetectionMemberInfoList = new List<DensityDetectionMemberInfo>();
			m_CheckResult = NativeTagFactory.CreateHashSet<DensityDetectionMemberIndex>(50, Allocator.Persistent, "DensityDetectionManager");
			m_Level2DrawerDict = new Dictionary<EDensityDetectionLevel, DensityDetectionDrawer>();
			m_Level2DrawerDict.set_Item(EDensityDetectionLevel.Normal, new DensityDetectionDrawer());
			m_Level2DrawerDict.set_Item(EDensityDetectionLevel.Warning, new DensityDetectionDrawer());
			m_Level2DrawerDict.set_Item(EDensityDetectionLevel.Error, new DensityDetectionDrawer());
			m_Level2DrawerDict.get_Item(EDensityDetectionLevel.Normal).Init(m_InfoColor);
			m_Level2DrawerDict.get_Item(EDensityDetectionLevel.Warning).Init(m_WarningColor);
			m_Level2DrawerDict.get_Item(EDensityDetectionLevel.Error).Init(m_ErrorColor);
			m_DetectionObjectDrawer = new DensityDetectionDrawer();
			m_DetectionObjectDrawer.Init(m_DrawDetectionObjectColor, EDensityDetectionShapeType.Sphere);
			m_Drawer = new DensityDetectionDrawer();
		}
	}

	public void ClearScene()
	{
		foreach (DensityDetectionMemberInfo value in m_MemberInfos.Values)
		{
			value.Reset();
			m_CacheMemberInfoStack.Push(value);
		}
		m_MemberInfos.Clear();
		m_DetectionMemberInfoList.Clear();
		m_MinPos = new Vector2(float.MaxValue, float.MaxValue);
		m_MaxPos = new Vector2(float.MinValue, float.MinValue);
	}

	public void AddSceneObject(EDensityDetectionObjType objType, int id, int index, Vector3 position, int cost, bool isSkip = false, ETimePeriod timePeriod = ETimePeriod.None)
	{
		DensityDetectionMemberInfo densityDetectionMemberInfo = GenDensityDetectionMemberInfo();
		densityDetectionMemberInfo.ObjType = objType;
		densityDetectionMemberInfo.ID = id;
		densityDetectionMemberInfo.Index = index;
		densityDetectionMemberInfo.Position = position;
		densityDetectionMemberInfo.Cost = cost;
		densityDetectionMemberInfo.IsSkip = isSkip;
		densityDetectionMemberInfo.TimePeriod = timePeriod;
		m_MemberInfos.set_Item(densityDetectionMemberInfo.IndexInfo, densityDetectionMemberInfo);
		m_MinPos.x = Mathf.Min(m_MinPos.x, position.x);
		m_MinPos.y = Mathf.Min(m_MinPos.y, position.z);
		m_MaxPos.x = Mathf.Max(m_MaxPos.x, position.x);
		m_MaxPos.y = Mathf.Max(m_MaxPos.y, position.z);
	}

	public EDensityDetectionLevel CheckRangeNum(Vector3 position)
	{
		if (m_DetectionMemberInfoList.Count == 0)
		{
			return EDensityDetectionLevel.Normal;
		}
		Vector2 vector = new Vector2(position.x - m_CheckRadius, position.z - m_CheckRadius);
		AABB2D range = new AABB2D(max: new Vector2(position.x + m_CheckRadius, position.z + m_CheckRadius), min: vector);
		m_CheckResult.Clear();
		m_MemberQuadTree.RangeCircle(range, m_CheckResult, m_CheckRadius);
		if (UseCost)
		{
			int num = 0;
			foreach (DensityDetectionMemberIndex item in m_CheckResult)
			{
				if (m_MemberInfos.TryGetValue(item, out var value))
				{
					num += value.Cost;
				}
			}
			if (num >= m_CheckErrorCost)
			{
				return EDensityDetectionLevel.Error;
			}
			if (num >= m_CheckWarningCost)
			{
				return EDensityDetectionLevel.Warning;
			}
		}
		else
		{
			if (m_CheckResult.Count >= m_CheckErrorNum)
			{
				return EDensityDetectionLevel.Error;
			}
			if (m_CheckResult.Count >= m_CheckWarningNum)
			{
				return EDensityDetectionLevel.Warning;
			}
		}
		return EDensityDetectionLevel.Normal;
	}

	public void RefreshCheckInfo(EDensityDetectionObjType objType, float radius, int errorNum, int warningNum, int errorCost, int warningCost)
	{
		m_CheckObjType = objType;
		m_CheckRadius = radius;
		m_CheckErrorNum = errorNum;
		m_CheckWarningNum = warningNum;
		m_CheckErrorCost = errorCost;
		m_CheckWarningCost = warningCost;
		RefreshDrawnInfo();
	}

	public void RefreshQuadTree()
	{
		if (m_MemberInfos.Count == 0)
		{
			return;
		}
		m_DetectionMemberInfoList.Clear();
		AABB2D bounds = new AABB2D(m_MinPos - Vector2.one * 50f, m_MaxPos + Vector2.one * 50f);
		m_MemberQuadTree = new NativeQuadtree<DensityDetectionMemberIndex>(bounds, Allocator.Persistent);
		foreach (DensityDetectionMemberInfo value in m_MemberInfos.Values)
		{
			if ((value.ObjType & m_CheckObjType) != 0)
			{
				m_MemberQuadTree.Insert(value.IndexInfo, value.Bounds);
				m_DetectionMemberInfoList.Add(value);
			}
		}
	}

	public void RefreshWarningObject(ref List<int> warningObjectList)
	{
		foreach (DensityDetectionMemberInfo detectionMemberInfo in m_DetectionMemberInfoList)
		{
			if ((ExternalTimeFilter == ETimePeriod.None || detectionMemberInfo.TimePeriod == ETimePeriod.None || (detectionMemberInfo.TimePeriod & ExternalTimeFilter) != 0) && CheckIsWarning(detectionMemberInfo))
			{
				warningObjectList.Add(detectionMemberInfo.ID);
			}
		}
	}

	public void RefreshDrawnInfo()
	{
		DrawDetectionCircle();
		DrawDetectionObject();
	}

	public void RefreshDrawMode(EDensityDetectionDebugDrawMode mode)
	{
		m_DebugDrawMode = mode;
	}

	public void RefreshDrawDetectionObjectInfo(bool isDraw)
	{
		m_IsDrawDetectionObject = isDraw;
	}

	public void RefreshDrawObjectInfo(DensityDetectionMemberDrawerInfo drawInfo)
	{
		Debug.LogError($"RefreshDrawObjectInfo: {drawInfo.densityDetectionObjType}");
		if (!m_MemberDrawerDict.TryGetValue(drawInfo.densityDetectionObjType, out var value))
		{
			value = new DensityDetectionMemberDrawer();
			value.Init(drawInfo.densityDetectionObjType);
			m_MemberDrawerDict.Add(drawInfo.densityDetectionObjType, value);
		}
		value.SetParam(drawInfo);
	}

	public bool CheckIsWarning(DensityDetectionMemberInfo memberInfo)
	{
		float num = 50f;
		if (memberInfo.ObjType == EDensityDetectionObjType.Monster)
		{
			float num2 = 40f;
			Vector2 vector = new Vector2(memberInfo.Position2D.x - num2, memberInfo.Position2D.y - num2);
			AABB2D range = new AABB2D(max: new Vector2(memberInfo.Position2D.x + num2, memberInfo.Position2D.y + num2), min: vector);
			m_CheckResult.Clear();
			m_MemberQuadTree.RangeCircle(range, m_CheckResult, num2);
			foreach (DensityDetectionMemberIndex item in m_CheckResult)
			{
				DensityDetectionMemberInfo densityDetectionMemberInfo = m_MemberInfos.get_Item(item);
				if (densityDetectionMemberInfo.ID != memberInfo.ID && !densityDetectionMemberInfo.IsSkip && densityDetectionMemberInfo.ObjType == EDensityDetectionObjType.Monster && !(Mathf.Abs(memberInfo.Position.y - densityDetectionMemberInfo.Position.y) > num))
				{
					return true;
				}
			}
		}
		else if (memberInfo.ObjType == EDensityDetectionObjType.BreakItem || memberInfo.ObjType == EDensityDetectionObjType.BreakTreeItem)
		{
			float num3 = 30f;
			Vector2 vector2 = new Vector2(memberInfo.Position2D.x - num3, memberInfo.Position2D.y - num3);
			AABB2D range2 = new AABB2D(max: new Vector2(memberInfo.Position2D.x + num3, memberInfo.Position2D.y + num3), min: vector2);
			m_CheckResult.Clear();
			m_MemberQuadTree.RangeCircle(range2, m_CheckResult, num3);
			foreach (DensityDetectionMemberIndex item2 in m_CheckResult)
			{
				DensityDetectionMemberInfo densityDetectionMemberInfo2 = m_MemberInfos.get_Item(item2);
				if (!densityDetectionMemberInfo2.IsSkip && densityDetectionMemberInfo2.ObjType == EDensityDetectionObjType.Monster && !(Mathf.Abs(memberInfo.Position.y - densityDetectionMemberInfo2.Position.y) > num))
				{
					return true;
				}
			}
		}
		else if (memberInfo.ObjType == EDensityDetectionObjType.Npc)
		{
			float num4 = 60f;
			int num5 = 45;
			ETimePeriod externalTimeFilter = ExternalTimeFilter;
			Vector2 vector3 = new Vector2(memberInfo.Position2D.x - num4, memberInfo.Position2D.y - num4);
			AABB2D range3 = new AABB2D(max: new Vector2(memberInfo.Position2D.x + num4, memberInfo.Position2D.y + num4), min: vector3);
			m_CheckResult.Clear();
			m_MemberQuadTree.RangeCircle(range3, m_CheckResult, num4);
			int num6 = 0;
			foreach (DensityDetectionMemberIndex item3 in m_CheckResult)
			{
				DensityDetectionMemberInfo densityDetectionMemberInfo3 = m_MemberInfos.get_Item(item3);
				if (memberInfo.ID == 400019)
				{
					_ = densityDetectionMemberInfo3.ID;
					_ = 400033;
				}
				if (!densityDetectionMemberInfo3.IsSkip && densityDetectionMemberInfo3.ObjType == EDensityDetectionObjType.Npc && !(Mathf.Abs(memberInfo.Position.y - densityDetectionMemberInfo3.Position.y) > num) && (externalTimeFilter == ETimePeriod.None || densityDetectionMemberInfo3.TimePeriod == ETimePeriod.None || (densityDetectionMemberInfo3.TimePeriod & externalTimeFilter) != 0))
				{
					num6 += densityDetectionMemberInfo3.Cost;
					if (num6 > num5)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private DensityDetectionMemberInfo GenDensityDetectionMemberInfo()
	{
		if (m_CacheMemberInfoStack.Count == 0)
		{
			return new DensityDetectionMemberInfo();
		}
		return m_CacheMemberInfoStack.Pop();
	}

	private void DrawDetectionCircle()
	{
		if (m_DebugDrawMode == EDensityDetectionDebugDrawMode.None)
		{
			foreach (DensityDetectionDrawer value in m_Level2DrawerDict.Values)
			{
				value.RefreshDrawInfo();
			}
			return;
		}
		List<Vector3> list = CollectionPool<List<Vector3>, Vector3>.Get();
		list.Clear();
		if (m_DebugDrawMode == EDensityDetectionDebugDrawMode.DetectionObj)
		{
			foreach (DensityDetectionMemberInfo detectionMemberInfo in m_DetectionMemberInfoList)
			{
				list.Add(detectionMemberInfo.Position);
			}
		}
		List<Vector3> list2 = CollectionPool<List<Vector3>, Vector3>.Get();
		List<Vector3> list3 = CollectionPool<List<Vector3>, Vector3>.Get();
		List<Vector3> list4 = CollectionPool<List<Vector3>, Vector3>.Get();
		list2.Clear();
		list3.Clear();
		list4.Clear();
		foreach (Vector3 item in list)
		{
			switch (CheckRangeNum(item))
			{
			case EDensityDetectionLevel.Error:
				list4.Add(item);
				break;
			case EDensityDetectionLevel.Warning:
				list3.Add(item);
				break;
			case EDensityDetectionLevel.Normal:
				list2.Add(item);
				break;
			}
		}
		m_Level2DrawerDict.get_Item(EDensityDetectionLevel.Error).RefreshDrawInfo(list4, m_CheckRadius);
		m_Level2DrawerDict.get_Item(EDensityDetectionLevel.Warning).RefreshDrawInfo(list3, m_CheckRadius);
		m_Level2DrawerDict.get_Item(EDensityDetectionLevel.Normal).RefreshDrawInfo(list2, m_CheckRadius);
		list2.Clear();
		list3.Clear();
		list4.Clear();
		list.Clear();
		CollectionPool<List<Vector3>, Vector3>.Release(list2);
		CollectionPool<List<Vector3>, Vector3>.Release(list3);
		CollectionPool<List<Vector3>, Vector3>.Release(list4);
		CollectionPool<List<Vector3>, Vector3>.Release(list);
	}

	private void DrawDetectionObject()
	{
		foreach (DensityDetectionMemberDrawer value in m_MemberDrawerDict.Values)
		{
			value.RefreshDraw(IsDrawDetectionObject ? m_DetectionMemberInfoList : null, this);
		}
	}
}

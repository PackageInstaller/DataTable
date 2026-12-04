using System.Collections.Generic;
using System.Linq;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(SphereCollider))]
public class InteractDropEditTool : MonoBehaviour, ICompositeEditTool
{
	[Header("InteractInstance表ID(必须大于0)")]
	public int InstanceId = -1;

	[Header("子表ID")]
	public int SubInstanceId = -1;

	[Header("是否是动态交互物")]
	public bool IsDynamicInteract;

	[Header("指定阵营")]
	public ECamp Camp = ECamp.kNeutral;

	[Header("队伍ID")]
	public int TeamId;

	[Header("交互范围形状")]
	public EInteractBoxEditType BoxEditType = EInteractBoxEditType.Sphere;

	[Header("自定义范围点(按序连接)")]
	public List<GameObject> IrregularPoints = new List<GameObject>();

	[Header("自定义范围点高度偏移")]
	public float IrregularOffset = -0.1f;

	[Header("影响动态AI导航")]
	public bool IsDynamicNav;

	[Header("特效缩放比例")]
	public Vector3 EffectScaleRatio = Vector3.one;

	[Header("绑定关系信息")]
	public List<LevelUnitBindEditDropData> BindInfo = new List<LevelUnitBindEditDropData>();

	[Header("同一个EventName下交互物共用CD，针对例如玩家的单个个体\n(按第一个大于0的配置来当做共有CD，默认没有)")]
	public float PublicCD = -1f;

	[Header("目标点预制(用于交互物作用的点)")]
	public Transform TargetGO;

	[Header("Visualization")]
	public float lineWidth = 0.2f;

	[Header("Visualization")]
	public float showOffsetY;

	public GameObject checkGO;

	private LineRenderer line;

	private BoxCollider boxCollider;

	public EModuleCfgType GetModuleType()
	{
		return EModuleCfgType.Interact;
	}

	public ISingleSceneExportConfig GetSingleExportConfig(string _eventName, Transform _parentTrans)
	{
		return GetInteractExportConfig(_eventName);
	}

	public InteractSingalConfig GetInteractExportConfig(string _eventName)
	{
		Vector3 lossyScale = transform.lossyScale;
		if (GetInteractData(_eventName, lossyScale, out var _output))
		{
			InteractSingalConfig interactSingalConfig = new InteractSingalConfig();
			interactSingalConfig.EventName = _eventName;
			interactSingalConfig.InteractType = 13;
			interactSingalConfig.InteractSpawnPoint = new Seliz_float3(transform.position.x, transform.position.y, transform.position.z);
			interactSingalConfig.InteractSpawnRotation = new Seliz_float3(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
			interactSingalConfig.InteractSpawnScale = new Seliz_float3(lossyScale.x, lossyScale.y, lossyScale.z);
			interactSingalConfig.InteractSpawnInfor = _output;
			interactSingalConfig.IsDynamicNav = _output.IsDynamicNav;
			interactSingalConfig.IsDynamicInteract = _output.IsDynamicInteract;
			interactSingalConfig.ClientOnly = false;
			interactSingalConfig.Camp = Camp;
			interactSingalConfig.TeamId = (uint)TeamId;
			interactSingalConfig.PublicCD = PublicCD;
			{
				foreach (LevelUnitBindEditDropData item in BindInfo)
				{
					interactSingalConfig.LevelUnitBindInfo.Add(item.InstanceId);
					interactSingalConfig.LevelUnitBindInfo.Add(item.Group);
					interactSingalConfig.LevelUnitBindInfo.Add(item.Index);
				}
				return interactSingalConfig;
			}
		}
		return null;
	}

	private bool GetInteractData(string _eventName, Vector3 _scale, out Interact_NewConfig _output)
	{
		_output = new Interact_NewConfig();
		if (InstanceId <= 0)
		{
			Debug.LogError("交互物InstanceId必须大于0！！！EventName : " + _eventName);
			return false;
		}
		((InteractSpawnDataBase)_output).dynamicInitParamIndex = InstanceId;
		_output.SubInstanceId = SubInstanceId;
		_output.CheckBoxType = (int)BoxEditType;
		_output.IsDynamicNav = IsDynamicNav;
		_output.IsDynamicInteract = IsDynamicInteract;
		_output.EffectScaleRatio = new Seliz_float3((EffectScaleRatio.x > 0f) ? EffectScaleRatio.x : 1f, (EffectScaleRatio.y > 0f) ? EffectScaleRatio.y : 1f, (EffectScaleRatio.z > 0f) ? EffectScaleRatio.z : 1f);
		AirBoxDropEditTool component = gameObject.GetComponent<AirBoxDropEditTool>();
		_output.AutoAirBoxId = ((null == component) ? (-1) : component.GroupID);
		FindTargetPos(_output);
		return BoxEditType switch
		{
			EInteractBoxEditType.None => GetCheckBoundaryInfo_None(_scale, _output), 
			EInteractBoxEditType.Sphere => GetCheckBoundaryInfo_Sphere(_scale, _output), 
			EInteractBoxEditType.Box => GetCheckBoundaryInfo_Box(_scale, _output), 
			EInteractBoxEditType.Irregular => GetCheckBoundaryInfo_DrawLine(_scale, _output), 
			_ => false, 
		};
	}

	private bool GetCheckBoundaryInfo_None(Vector3 _scale, Interact_NewConfig _output)
	{
		_output.Center = new Seliz_float3(0f, 0f, 0f);
		_output.Radius = 0f;
		_output.Size = new Seliz_float3(0f, 0f, 0f);
		return true;
	}

	private bool GetCheckBoundaryInfo_Sphere(Vector3 _scale, Interact_NewConfig _output)
	{
		SphereCollider component = gameObject.GetComponent<SphereCollider>();
		if (null == component)
		{
			Debug.LogError("交互物导出错误！！！缺少球形碰撞盒！！！");
			return false;
		}
		float num = Mathf.Max(_scale.x, _scale.y, _scale.z);
		_output.Center = new Seliz_float3(component.center.x, component.center.y, component.center.z);
		_output.Radius = component.radius * num;
		_output.Size = new Seliz_float3(0f, 0f, 0f);
		return true;
	}

	private bool GetCheckBoundaryInfo_Box(Vector3 _scale, Interact_NewConfig _output)
	{
		BoxCollider component = gameObject.GetComponent<BoxCollider>();
		if (null == component)
		{
			Debug.LogError("交互物导出错误！！！缺少BOX碰撞盒！！！");
			return false;
		}
		_output.Center = new Seliz_float3(component.center.x, component.center.y, component.center.z);
		_output.Size = new Seliz_float3(component.size.x, component.size.y, component.size.z);
		Vector3 vector = new Vector3(component.size.x * _scale.x, component.size.y * _scale.y, component.size.z * _scale.z);
		_output.Radius = math.sqrt(Vector3.Dot(vector, vector));
		return true;
	}

	private bool GetCheckBoundaryInfo_DrawLine(Vector3 _scale, Interact_NewConfig _output)
	{
		BoxCollider component = gameObject.GetComponent<BoxCollider>();
		if (IrregularPoints == null || IrregularPoints.Count <= 0 || null == component)
		{
			Debug.LogError(gameObject.name + "  交互物导出错误！！！缺少DrawLinePoints！！！或 BoxCollider");
			return false;
		}
		_output.Center = new Seliz_float3(component.center.x, IrregularOffset, component.center.z);
		_output.Size = new Seliz_float3(component.size.x * _scale.x, component.size.y * _scale.y, component.size.z * _scale.z);
		_output.IrregularPoints = new List<Seliz_float2>(IrregularPoints.Count);
		for (int i = 0; i < IrregularPoints.Count; i++)
		{
			_output.IrregularPoints.Add(new Seliz_float2(IrregularPoints.get_Item(i).transform.position.x, IrregularPoints.get_Item(i).transform.position.z));
		}
		return true;
	}

	private void FindTargetPos(Interact_NewConfig _output)
	{
		if (!(TargetGO == null))
		{
			_output.TargetPosition = new Seliz_float3(TargetGO.position.x, TargetGO.position.y, TargetGO.position.z);
			_output.TargetRotation = new Seliz_float3(TargetGO.rotation.eulerAngles.x, TargetGO.rotation.eulerAngles.y, TargetGO.rotation.eulerAngles.z);
		}
	}

	[ContextMenu("Export All Shapes")]
	public void ViewShapes()
	{
		List<Vector2> list = new List<Vector2>();
		IEnumerable<Vector2> collection = IrregularPoints.Select((GameObject go) => new Vector2(go.transform.position.x, go.transform.position.z));
		list.AddRange(collection);
		DrawShape(list, "Shape", Color.cyan, showOffsetY);
	}

	public void PerformCheckAndLog()
	{
		if (checkGO == null)
		{
			checkGO = new GameObject();
			checkGO.name = "Check GO";
			checkGO.transform.parent = transform;
			checkGO.transform.localPosition = Vector3.zero;
		}
	}

	public void ResetTest()
	{
		if (checkGO != null)
		{
			Object.DestroyImmediate(checkGO);
		}
		if (line != null)
		{
			Object.DestroyImmediate(line.gameObject);
		}
	}

	private void OnDrawGizmos()
	{
		if (boxCollider == null)
		{
			boxCollider = transform.GetComponent<BoxCollider>();
		}
		if (line == null)
		{
			line = transform.GetComponentInChildren<LineRenderer>();
		}
		if (BoxEditType == EInteractBoxEditType.Irregular)
		{
			boxCollider.center = new Vector3(0f, boxCollider.size.y * 0.5f + IrregularOffset, 0f);
		}
		if (!(checkGO == null) && !(line == null) && !(boxCollider == null) && checkGO != null)
		{
			ShowState(checkGO.transform.position, transform.position.y + IrregularOffset, boxCollider.size.y * transform.lossyScale.y);
		}
	}

	private void ShowState(Vector3 worldPos, float startPosY, float height)
	{
		if (!(line == null))
		{
			if (CheckIn(worldPos, startPosY, height))
			{
				LineRenderer lineRenderer = line;
				Color startColor = (line.endColor = Color.cyan);
				lineRenderer.startColor = startColor;
			}
			else
			{
				LineRenderer lineRenderer2 = line;
				Color startColor = (line.endColor = Color.red);
				lineRenderer2.startColor = startColor;
			}
		}
	}

	private bool CheckIn(Vector3 worldPos, float startPosY, float height)
	{
		if (worldPos.y < startPosY || worldPos.y > startPosY + height)
		{
			return false;
		}
		if (IrregularPoints == null || IrregularPoints.Count < 3)
		{
			return false;
		}
		Vector2 vector = new Vector2(worldPos.x, worldPos.z);
		int num = 0;
		for (int i = 0; i < IrregularPoints.Count; i++)
		{
			GameObject gameObject = IrregularPoints.get_Item(i);
			GameObject gameObject2 = IrregularPoints.get_Item((i + 1) % IrregularPoints.Count);
			if (gameObject == null || gameObject2 == null)
			{
				continue;
			}
			Vector2 vector2 = new Vector2(gameObject.transform.position.x, gameObject.transform.position.z);
			Vector2 vector3 = new Vector2(gameObject2.transform.position.x, gameObject2.transform.position.z);
			if (vector2.y > vector.y != vector3.y > vector.y)
			{
				float num2 = (vector3.x - vector2.x) * (vector.y - vector2.y) / (vector3.y - vector2.y) + vector2.x;
				if (vector.x < num2)
				{
					num++;
				}
			}
		}
		return num % 2 == 1;
	}

	private void DrawShape(List<Vector2> vertices, string name, Color color, float showOffsetY)
	{
		Transform transform = base.transform.FindDeepChildByName(name);
		if (transform != null)
		{
			Object.DestroyImmediate(transform.gameObject);
		}
		GameObject gameObject = new GameObject(name);
		gameObject.gameObject.transform.SetParent(base.transform);
		boxCollider = base.transform.GetComponent<BoxCollider>();
		line = gameObject.AddComponent<LineRenderer>();
		LineRenderer lineRenderer = line;
		float startWidth = (line.endWidth = lineWidth);
		lineRenderer.startWidth = startWidth;
		LineRenderer lineRenderer2 = line;
		Color startColor = (line.endColor = color);
		lineRenderer2.startColor = startColor;
		SetLineColor(color);
		line.loop = true;
		line.positionCount = vertices.Count;
		line.useWorldSpace = true;
		line.SetPositions(vertices.Select((Vector2 v) => new Vector3(v.x, base.transform.position.y + IrregularOffset + showOffsetY, v.y)).ToArray());
	}

	private void SetLineColor(Color color)
	{
		if (line != null)
		{
			LineRenderer lineRenderer = line;
			Color startColor = (line.endColor = color);
			lineRenderer.startColor = startColor;
		}
	}

	private void DrawIntersectionPoints(List<Vector2> points, float y)
	{
		GameObject gameObject = GameObject.Find("IntersectionPoints");
		if (gameObject != null)
		{
			Object.DestroyImmediate(gameObject);
		}
		GameObject gameObject2 = new GameObject("IntersectionPoints");
		foreach (Vector2 point in points)
		{
			GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			gameObject3.transform.position = new Vector3(point.x, y, point.y);
			gameObject3.transform.localScale = Vector3.one * lineWidth * 1.5f;
			gameObject3.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard"));
			gameObject3.transform.SetParent(gameObject2.transform);
		}
	}
}

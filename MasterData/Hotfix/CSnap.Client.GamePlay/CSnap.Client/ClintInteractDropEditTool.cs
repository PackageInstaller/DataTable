using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(BoxCollider))]
public class ClintInteractDropEditTool : MonoBehaviour, ICompositeEditTool
{
	[Header("ClintInteractInstance表ID(必须大于0)")]
	public int InstanceId = -1;

	[Header("交互形状")]
	public EClientInteractShapeType BoxEditType = EClientInteractShapeType.Box;

	[HideInInspector]
	public Vector3 EffectScaleRatio = Vector3.one;

	public EModuleCfgType GetModuleType()
	{
		return EModuleCfgType.Interact;
	}

	public ISingleSceneExportConfig GetSingleExportConfig(string _eventName, Transform _parentTrans)
	{
		string[] array = _eventName.Split("_");
		int result = 0;
		if (array.Length > 1)
		{
			int.TryParse(array[array.Length - 1], out result);
		}
		return GetInteractExportConfig(_eventName, result);
	}

	public InteractSingalConfig GetInteractExportConfig(string _eventName, int _indexInEventName)
	{
		Vector3 lossyScale = transform.lossyScale;
		if (GetInteractData(_eventName, lossyScale, out var _output))
		{
			return new InteractSingalConfig
			{
				EventName = _eventName + "_" + _indexInEventName,
				InteractType = 13,
				InteractSpawnPoint = new Seliz_float3(transform.position.x, transform.position.y, transform.position.z),
				InteractSpawnRotation = new Seliz_float3(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z),
				InteractSpawnScale = new Seliz_float3(lossyScale.x, lossyScale.y, lossyScale.z),
				InteractSpawnInfor = _output,
				IsDynamicNav = false,
				IsDynamicInteract = false,
				ClientOnly = true
			};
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
		_output.CheckBoxType = (int)BoxEditType;
		_output.EffectScaleRatio = new Seliz_float3((EffectScaleRatio.x > 0f) ? EffectScaleRatio.x : 1f, (EffectScaleRatio.y > 0f) ? EffectScaleRatio.y : 1f, (EffectScaleRatio.z > 0f) ? EffectScaleRatio.z : 1f);
		AirBoxDropEditTool component = gameObject.GetComponent<AirBoxDropEditTool>();
		_output.AutoAirBoxId = ((null == component) ? (-1) : component.GroupID);
		return BoxEditType switch
		{
			EClientInteractShapeType.None => GetCheckBoundaryInfo_None(_scale, _output), 
			EClientInteractShapeType.Box => GetCheckBoundaryInfo_Box(_scale, _output), 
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
}

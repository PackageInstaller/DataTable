using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace com.csnap.framework.Vehicle;

[RequireComponent(typeof(BoxCollider))]
public class VehicleDropEditTool : MonoBehaviour
{
	[Header("VehicleInstance表ID（必须大于0）")]
	public int InstanceId;

	[Header("是否动态投放")]
	public bool isDynamic;

	public EModuleCfgType GetModuleType()
	{
		return EModuleCfgType.Vehicle;
	}

	public ISingleSceneExportConfig GetSingleExportConfig(string _eventName, Transform _parentTrans)
	{
		return GetVehicleExportConfig(_eventName);
	}

	public SingleVehicleConfig GetVehicleExportConfig(string _eventName)
	{
		if (InstanceId <= 0)
		{
			Debug.LogError("[DriftPlatform]载具导出错误！！！InstanceId必须大于0！！！EventName:" + _eventName);
			return null;
		}
		BoxCollider component = gameObject.GetComponent<BoxCollider>();
		if (null == component)
		{
			Debug.LogError("[DriftPlatform]载具平台导出错误！！！缺少BOX碰撞盒！！！");
			return null;
		}
		Transform transform = gameObject.transform;
		SingleVehicleConfig singleVehicleConfig = new SingleVehicleConfig();
		singleVehicleConfig.instanceId = InstanceId;
		singleVehicleConfig.eventName = _eventName;
		singleVehicleConfig.isDynamic = isDynamic;
		Vector3 position = transform.position;
		Vector3 eulerAngles = transform.rotation.eulerAngles;
		Vector3 lossyScale = transform.lossyScale;
		singleVehicleConfig.VehicleSpawnPoint = new Seliz_float3(position.x, position.y, position.z);
		singleVehicleConfig.VehicleSpawnRotation = new Seliz_float3(eulerAngles.x, eulerAngles.y, eulerAngles.z);
		singleVehicleConfig.VehicleSpawnScale = new Seliz_float3(lossyScale.x, lossyScale.y, lossyScale.z);
		BoxCollider component2 = gameObject.GetComponent<BoxCollider>();
		if (null == component2)
		{
			Debug.LogError("载具导出错误，缺少BOX碰撞盒");
			return null;
		}
		singleVehicleConfig.Center = new Seliz_float3(component2.center.x, component2.center.y, component2.center.z);
		singleVehicleConfig.Size = new Seliz_float3(component2.size.x, component2.size.y, component2.size.z);
		Vector3 vector = new Vector3(component2.size.x * component2.size.x, component2.size.y * component2.size.y, component2.size.z * component2.size.z);
		singleVehicleConfig.radius = math.sqrt(Vector3.Dot(vector, vector));
		return singleVehicleConfig;
	}
}

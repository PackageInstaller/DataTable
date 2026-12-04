using System.Collections.Generic;
using CustomGamePlay;
using Unity.Mathematics;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(BoxCollider))]
public class DriftPlatformDropEditTool : MonoBehaviour, ICompositeEditTool
{
	[Header("DriftPlatformInstance表ID(必须大于0)")]
	public int InstanceId = -1;

	[Header("是否是动态投放")]
	public bool IsDynamic;

	[Header("电梯门")]
	public DriftPlatformDoorData DoorData;

	[Header("路点列表")]
	public List<Transform> RoadTargets = new List<Transform>();

	[Header("启动延迟(秒)")]
	public float FirstDelayTime = 1f;

	[Header("中途站停留(秒)")]
	public float MidwayDelayTime;

	[Header("终点停留时间(秒)")]
	public float LastDelayTime = 1f;

	[Header("移动模式")]
	public EditEnum_DriftMoveType MoveType = EditEnum_DriftMoveType.Pingpong;

	[Header("两点间移动时间(秒)")]
	public float TransCostTime = 1f;

	[Header("默认携带的交互物，Dynamic无效，都会跟移动平台一起投放")]
	public List<DriftPlatformChildDropEditData> ChildList = new List<DriftPlatformChildDropEditData>();

	public EModuleCfgType GetModuleType()
	{
		return EModuleCfgType.DriftPlatform;
	}

	public ISingleSceneExportConfig GetSingleExportConfig(string _eventName, Transform _parentTrans)
	{
		return GetDriftPlatformExportConfig(_eventName);
	}

	public SingleDriftPlatformConfig GetDriftPlatformExportConfig(string _eventName)
	{
		if (InstanceId <= 0)
		{
			Debug.LogError("[DriftPlatform]移动平台导出错误！！！InstanceId必须大于0！！！EventName:" + _eventName);
			return null;
		}
		BoxCollider component = gameObject.GetComponent<BoxCollider>();
		if (null == component)
		{
			Debug.LogError("[DriftPlatform]移动平台导出错误！！！缺少BOX碰撞盒！！！");
			return null;
		}
		Transform transform = base.transform;
		SingleDriftPlatformConfig singleDriftPlatformConfig = new SingleDriftPlatformConfig();
		singleDriftPlatformConfig.InstanceId = InstanceId;
		singleDriftPlatformConfig.EventName = _eventName;
		singleDriftPlatformConfig.IsDynamic = IsDynamic;
		Vector3 position = transform.position;
		singleDriftPlatformConfig.SpawnPoint = new Seliz_float3(position.x, position.y, position.z);
		Vector3 eulerAngles = transform.rotation.eulerAngles;
		singleDriftPlatformConfig.SpawnEuler = new Seliz_float3(eulerAngles.x, eulerAngles.y, eulerAngles.z);
		Vector3 lossyScale = transform.lossyScale;
		singleDriftPlatformConfig.SpawnScale = new Seliz_float3(lossyScale.x, lossyScale.y, lossyScale.z);
		Vector3 center = component.center;
		singleDriftPlatformConfig.Center = new Seliz_float3(center.x, center.y, center.z);
		Vector3 size = component.size;
		singleDriftPlatformConfig.Size = new Seliz_float3(size.x, size.y, size.z);
		Vector3 vector = new Vector3(size.x * lossyScale.x, size.y * lossyScale.y, size.z * lossyScale.z);
		singleDriftPlatformConfig.Radius = math.sqrt(Vector3.Dot(vector, vector));
		for (int i = 0; i < RoadTargets.Count; i++)
		{
			Transform transform2 = RoadTargets.get_Item(i);
			if (!(null == transform2))
			{
				singleDriftPlatformConfig.RoadTargetList.Add(new Seliz_float3(transform2.position.x, transform2.position.y, transform2.position.z));
			}
		}
		singleDriftPlatformConfig.FirstDelayTime = FirstDelayTime;
		singleDriftPlatformConfig.MidwayDelayTime = MidwayDelayTime;
		singleDriftPlatformConfig.LastDelayTime = LastDelayTime;
		singleDriftPlatformConfig.TransCostTime = TransCostTime;
		singleDriftPlatformConfig.RoadMoveType = (EDriftPlatformRoadMoveType)MoveType;
		int num = 0;
		foreach (DriftPlatformChildDropEditData child in ChildList)
		{
			if (child == null)
			{
				continue;
			}
			Transform childRoot = child.ChildRoot;
			if (null == childRoot)
			{
				continue;
			}
			ICompositeEditTool component2 = childRoot.GetComponent<ICompositeEditTool>();
			if (component2 != null)
			{
				num++;
				ISingleSceneExportConfig singleExportConfig = component2.GetSingleExportConfig(_eventName + "_" + num, childRoot);
				if (singleExportConfig == null)
				{
					Debug.LogError($"移动平台导出错误！！！子物体未能正确导出！！！移动平台EventName:{_eventName} ChildIndex: {num}");
					continue;
				}
				CompositeOrganChildConfig compositeOrganChildConfig = new CompositeOrganChildConfig();
				compositeOrganChildConfig.ChildIndex = num;
				compositeOrganChildConfig.DestroyWithOrgan = child.DestroyWithOrgan;
				compositeOrganChildConfig.ModuleType = component2.GetModuleType();
				compositeOrganChildConfig.SingleConfig = singleExportConfig;
				singleDriftPlatformConfig.ChildConfigCollectorList.Add(compositeOrganChildConfig);
			}
		}
		if (DoorData != null && null != DoorData.ChildRoot)
		{
			ICompositeEditTool component3 = DoorData.ChildRoot.GetComponent<ICompositeEditTool>();
			if (component3 != null)
			{
				ISingleSceneExportConfig singleExportConfig2 = component3.GetSingleExportConfig(_eventName + "_Door", DoorData.ChildRoot);
				if (singleExportConfig2 == null)
				{
					Debug.LogError("移动平台导出错误！！！电梯内部门未能正确导出！！！移动平台EventName:" + _eventName);
				}
				else
				{
					CompositeOrganChildConfig compositeOrganChildConfig2 = new CompositeOrganChildConfig();
					compositeOrganChildConfig2.ChildIndex = -1;
					compositeOrganChildConfig2.DestroyWithOrgan = true;
					compositeOrganChildConfig2.ModuleType = component3.GetModuleType();
					compositeOrganChildConfig2.SingleConfig = singleExportConfig2;
					singleDriftPlatformConfig.ChildConfigCollectorList.Add(compositeOrganChildConfig2);
					singleDriftPlatformConfig.DoorStateOfStart = DoorData.StateIdOfStart;
					singleDriftPlatformConfig.DoorStateOfStop = DoorData.StateIdOfStop;
				}
			}
		}
		return singleDriftPlatformConfig;
	}
}

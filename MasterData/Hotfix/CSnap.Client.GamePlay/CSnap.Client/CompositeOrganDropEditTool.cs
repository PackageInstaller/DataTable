using System;
using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class CompositeOrganDropEditTool : MonoBehaviour, ICompositeEditTool
{
	private HashSet<int> mTmpIntSet = new HashSet<int>();

	public ECompositeOrganType CompositeOrganType = ECompositeOrganType.SimpleContainer;

	public int InstanceId = -1;

	public bool IsDynamic;

	[Header("子物件列表")]
	public List<CompositeOrganChildDropEditData> ChildList = new List<CompositeOrganChildDropEditData>();

	[Header("平台本体")]
	public CompositeOrganChildDropEditData MainDriftPlatformDropEditTool;

	[Header("控制台列表")]
	public List<CompositeOrganChildDropEditData_dpCtrl> DriftPlatformCtrlList;

	[Header("跳台本体")]
	public CompositeOrganChildDropEditData MainJumpPlanDropEditTool;

	[Header("跳跃持续时间")]
	public float JumpDuration = 1f;

	[Header("跳跃曲线缩放")]
	public Vector3 JumpScale = Vector3.one;

	public EModuleCfgType GetModuleType()
	{
		return EModuleCfgType.CompositeOrgan;
	}

	public ISingleSceneExportConfig GetSingleExportConfig(string _eventName, Transform _parentTrans)
	{
		return GetCompositeOrganExportConfig(_eventName, _parentTrans);
	}

	public CompositeOrganSingleConfig GetCompositeOrganExportConfig(string _eventName, Transform _trans)
	{
		if (InstanceId <= 0)
		{
			Debug.LogError("[CompositeOrgan]复合机关导出失败！！！InstanceId必须大于0！！！EventName:" + _eventName);
			return null;
		}
		CompositeOrganSingleConfig compositeOrganSingleConfig = new CompositeOrganSingleConfig();
		compositeOrganSingleConfig.EventName = _eventName;
		compositeOrganSingleConfig.InstanceId = InstanceId;
		compositeOrganSingleConfig.IsDynamic = IsDynamic;
		compositeOrganSingleConfig.CompositeOrganType = CompositeOrganType;
		compositeOrganSingleConfig.ChildConfigCollectorList = new List<CompositeOrganChildConfig>();
		if (CompositeOrganType == ECompositeOrganType.SimpleContainer)
		{
			FillChildConfigList_SimpleContainer(compositeOrganSingleConfig.ChildConfigCollectorList, _eventName);
		}
		else if (CompositeOrganType == ECompositeOrganType.CompositeDriftPlatform)
		{
			FillChildConfigList_CompositeDP(compositeOrganSingleConfig.ChildConfigCollectorList, _eventName);
		}
		else if (CompositeOrganType == ECompositeOrganType.JumpPlan)
		{
			FillChildConfigList_JumpPlan(compositeOrganSingleConfig.ChildConfigCollectorList, _eventName);
		}
		return compositeOrganSingleConfig;
	}

	private CompositeOrganChildConfig GenerateCompositeOrganChildConfig(CompositeOrganChildDropEditData _child, string _eventName)
	{
		if (_child == null)
		{
			return null;
		}
		Transform childRoot = _child.ChildRoot;
		if (null == childRoot)
		{
			return null;
		}
		ICompositeEditTool component = childRoot.GetComponent<ICompositeEditTool>();
		if (component == null)
		{
			return null;
		}
		ISingleSceneExportConfig singleExportConfig = component.GetSingleExportConfig(_eventName + "_" + _child.ChildIndex, childRoot);
		if (singleExportConfig == null)
		{
			return null;
		}
		CompositeOrganChildConfig compositeOrganChildConfig = new CompositeOrganChildConfig();
		compositeOrganChildConfig.ChildIndex = _child.ChildIndex;
		compositeOrganChildConfig.SpawnWithOrgan = _child.SpawnWithOrgan;
		compositeOrganChildConfig.DestroyWithOrgan = _child.DestroyWithOrgan;
		compositeOrganChildConfig.ModuleType = component.GetModuleType();
		compositeOrganChildConfig.SingleConfig = singleExportConfig;
		compositeOrganChildConfig.SpecialType = ECompositeOrganChildSpecialType.Normal;
		if (_child is CompositeOrganChildDropEditData_dpCtrl compositeOrganChildDropEditData_dpCtrl)
		{
			compositeOrganChildConfig.DpCtrlIndex = compositeOrganChildDropEditData_dpCtrl.dpCtrlIndex;
			compositeOrganChildConfig.DpIndexList = new List<int>(mTmpIntSet);
			compositeOrganChildConfig.SpecialType = ECompositeOrganChildSpecialType.DpCtrl;
		}
		return compositeOrganChildConfig;
	}

	private void FillChildConfigList_SimpleContainer(List<CompositeOrganChildConfig> _list, string _eventName)
	{
		foreach (CompositeOrganChildDropEditData child in ChildList)
		{
			CompositeOrganChildConfig compositeOrganChildConfig = GenerateCompositeOrganChildConfig(child, _eventName);
			if (compositeOrganChildConfig == null)
			{
				Debug.LogError($"复合机关导出错误！！！子物体未能正确导出！！！复合机关EventName:{_eventName} ChildIndex: {child.ChildIndex}");
			}
			else
			{
				_list.Add(compositeOrganChildConfig);
			}
		}
	}

	private void FillChildConfigList_CompositeDP(List<CompositeOrganChildConfig> _list, string _eventName)
	{
		if (MainDriftPlatformDropEditTool == null)
		{
			Debug.LogError("复合机关导出错误！！！没有正确指定移动平台本体！！！");
			return;
		}
		CompositeOrganChildConfig compositeOrganChildConfig = GenerateCompositeOrganChildConfig(MainDriftPlatformDropEditTool, _eventName);
		if (compositeOrganChildConfig == null)
		{
			Debug.LogError("复合机关导出错误！！！复合平台的平台本体导出失败！！！EventName:" + _eventName);
			return;
		}
		_list.Add(compositeOrganChildConfig);
		mTmpIntSet.Clear();
		foreach (CompositeOrganChildDropEditData_dpCtrl driftPlatformCtrl in DriftPlatformCtrlList)
		{
			mTmpIntSet.Add(driftPlatformCtrl.dpCtrlIndex);
		}
		foreach (CompositeOrganChildDropEditData_dpCtrl driftPlatformCtrl2 in DriftPlatformCtrlList)
		{
			CompositeOrganChildConfig compositeOrganChildConfig2 = GenerateCompositeOrganChildConfig(driftPlatformCtrl2, _eventName);
			if (compositeOrganChildConfig2 != null)
			{
				_list.Add(compositeOrganChildConfig2);
			}
		}
	}

	private void FillChildConfigList_JumpPlan(List<CompositeOrganChildConfig> _list, string _eventName)
	{
		if (MainJumpPlanDropEditTool == null)
		{
			Debug.LogError("复合机关导出错误！！！没有正确指定跳台本体！！！");
			return;
		}
		CompositeOrganChildConfig compositeOrganChildConfig = GenerateCompositeOrganChildConfig(MainJumpPlanDropEditTool, _eventName);
		if (compositeOrganChildConfig == null)
		{
			Debug.LogError("复合机关导出错误！！！跳台本体导出失败！！！EventName:" + _eventName);
			return;
		}
		compositeOrganChildConfig.SpecialType = ECompositeOrganChildSpecialType.JumpPlan;
		compositeOrganChildConfig.JumpDuration = JumpDuration;
		compositeOrganChildConfig.JumpScale = new Seliz_float3(JumpScale.x, JumpScale.y, JumpScale.z);
		_list.Add(compositeOrganChildConfig);
	}
}

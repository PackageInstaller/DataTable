using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.EditorTool.DensityDetection;

public class DensityDetectionMemberDrawer
{
	public EDensityDetectionObjType ObjType;

	public DensityDetectionDrawer ObjectDrawer;

	public DensityDetectionDrawer WarningObjectDrawer;

	public DensityDetectionDrawer DelObjectDrawer;

	public DensityDetectionDrawer RangeCircleDrawer;

	public DensityDetectionDrawer WarningRangeCircleDrawer;

	public DensityDetectionMemberDrawerInfo DrawInfo;

	public bool IsDrawObject => DrawInfo.isDrawObj;

	public bool IsDrawDelObject => DrawInfo.isDrawDelObj;

	public bool IsDrawRangeCircle => DrawInfo.isDrawRangeCircle;

	public float RangeCircleRadius => DrawInfo.rangeCircleRadius;

	public void Init(EDensityDetectionObjType objType)
	{
		ObjType = objType;
		ObjectDrawer = new DensityDetectionDrawer();
		DelObjectDrawer = new DensityDetectionDrawer();
		RangeCircleDrawer = new DensityDetectionDrawer();
		WarningObjectDrawer = new DensityDetectionDrawer();
		WarningRangeCircleDrawer = new DensityDetectionDrawer();
		ObjectDrawer.Init(Color.black, EDensityDetectionShapeType.Sphere);
		DelObjectDrawer.Init(Color.black, EDensityDetectionShapeType.Sphere);
		WarningObjectDrawer.Init(Color.black, EDensityDetectionShapeType.Sphere);
		RangeCircleDrawer.Init(Color.black);
		WarningRangeCircleDrawer.Init(Color.black);
	}

	public void Destroy()
	{
		DrawInfo = null;
		ObjectDrawer?.Destory();
		DelObjectDrawer?.Destory();
		RangeCircleDrawer?.Destory();
		WarningObjectDrawer?.Destory();
		WarningRangeCircleDrawer?.Destory();
		ObjectDrawer = null;
		DelObjectDrawer = null;
		RangeCircleDrawer = null;
		WarningObjectDrawer = null;
		WarningRangeCircleDrawer = null;
	}

	public void SetParam(DensityDetectionMemberDrawerInfo drawInfo)
	{
		DrawInfo = drawInfo;
		ObjectDrawer.SetColor(drawInfo.drawObjColor);
		DelObjectDrawer.SetColor(drawInfo.drawDelObjColor);
		RangeCircleDrawer.SetColor(drawInfo.drawRangeCircleColor);
		WarningObjectDrawer.SetColor(drawInfo.drawWarningObjColor);
		WarningRangeCircleDrawer.SetColor(drawInfo.drawWarningCircleColor);
	}

	public void RefreshDraw(List<DensityDetectionMemberInfo> memberInfoList, DensityDetectionManager owner)
	{
		Debug.LogError($"DensityDetectionMemberDrawer RefreshDraw: {ObjType}");
		if (memberInfoList == null || memberInfoList.Count <= 0)
		{
			ObjectDrawer.RefreshDrawInfo();
			WarningObjectDrawer.RefreshDrawInfo();
			DelObjectDrawer.RefreshDrawInfo();
			RangeCircleDrawer.RefreshDrawInfo();
			WarningRangeCircleDrawer.RefreshDrawInfo();
			return;
		}
		List<Vector3> list = CollectionPool<List<Vector3>, Vector3>.Get();
		list.Clear();
		List<Vector3> list2 = CollectionPool<List<Vector3>, Vector3>.Get();
		list.Clear();
		List<Vector3> list3 = CollectionPool<List<Vector3>, Vector3>.Get();
		list3.Clear();
		string text = "";
		foreach (DensityDetectionMemberInfo memberInfo in memberInfoList)
		{
			if (memberInfo.ObjType != ObjType)
			{
				continue;
			}
			if (ObjType == EDensityDetectionObjType.Npc)
			{
				ETimePeriod timePeriod = memberInfo.TimePeriod;
				ETimePeriod externalTimeFilter = owner.ExternalTimeFilter;
				if (externalTimeFilter != ETimePeriod.None && timePeriod != ETimePeriod.None && (externalTimeFilter & timePeriod) == 0)
				{
					continue;
				}
			}
			if (memberInfo.IsSkip)
			{
				list3.Add(memberInfo.Position);
				continue;
			}
			if (!DrawInfo.isDrawWarning)
			{
				list.Add(memberInfo.Position);
				continue;
			}
			memberInfo.IsWarning = owner.CheckIsWarning(memberInfo);
			if (!memberInfo.IsWarning)
			{
				list.Add(memberInfo.Position);
				continue;
			}
			text += $"{memberInfo.ID}\r\n";
			list2.Add(memberInfo.Position);
		}
		Debug.LogError($"WarningMapID: {ObjType}\r\n{text}");
		if (IsDrawObject)
		{
			ObjectDrawer.RefreshDrawInfo(list);
			if (DrawInfo.isDrawWarning)
			{
				WarningObjectDrawer.RefreshDrawInfo(list2);
			}
			else
			{
				WarningObjectDrawer.RefreshDrawInfo();
			}
		}
		else
		{
			ObjectDrawer.RefreshDrawInfo();
			WarningObjectDrawer.RefreshDrawInfo();
		}
		if (IsDrawDelObject)
		{
			DelObjectDrawer.RefreshDrawInfo(list3);
		}
		else
		{
			DelObjectDrawer.RefreshDrawInfo();
		}
		if (IsDrawRangeCircle)
		{
			RangeCircleDrawer.RefreshDrawInfo(list, RangeCircleRadius);
			if (DrawInfo.isDrawWarning)
			{
				WarningRangeCircleDrawer.RefreshDrawInfo(list2, RangeCircleRadius);
			}
			else
			{
				WarningRangeCircleDrawer.RefreshDrawInfo();
			}
		}
		else
		{
			RangeCircleDrawer.RefreshDrawInfo();
			WarningObjectDrawer.RefreshDrawInfo();
		}
		list.Clear();
		CollectionPool<List<Vector3>, Vector3>.Release(list);
		list2.Clear();
		CollectionPool<List<Vector3>, Vector3>.Release(list2);
		list3.Clear();
		CollectionPool<List<Vector3>, Vector3>.Release(list3);
	}
}

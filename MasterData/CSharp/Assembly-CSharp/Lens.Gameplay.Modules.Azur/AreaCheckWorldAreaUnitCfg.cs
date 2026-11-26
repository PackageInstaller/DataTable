using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AreaCheckWorldAreaUnitCfg : IAreaCheck
{
	public int worldAreaUnitCfgId;

	private TDWorldAreaUnitDefine cfg;

	private int startIdx;

	private AreaCheckGamePlayTagCondtType condtType;

	protected Vector3 areaPos;

	public float height;

	public List<Vector3> vecList;

	public WorldAreaUnitTypeDefine areaType;

	private List<string> gamePlayTagCondt;

	private int checkPriority = 3;

	private int callbackPriority;

	public void InitData(int cfgId)
	{
		startIdx = -1;
		worldAreaUnitCfgId = cfgId;
		cfg = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(worldAreaUnitCfgId);
		if (!(cfg != null))
		{
			return;
		}
		List<string> list = (gamePlayTagCondt = cfg.GetGamePlayTagCondt());
		if (list != null && list.Count > 0)
		{
			if (!Enum.TryParse<AreaCheckGamePlayTagCondtType>(list.get_Item(0), out condtType))
			{
				condtType = AreaCheckGamePlayTagCondtType.Or;
				startIdx = 0;
			}
			else
			{
				startIdx = 1;
			}
		}
		areaPos = TDWorldAreaExtend.ToVector3(cfg.GetAreaPos());
		height = cfg.GetHeight();
		vecList = cfg.VerticesListVec();
		areaType = (WorldAreaUnitTypeDefine)cfg.GetAreaType();
		checkPriority = cfg.GetCheckPriority();
		callbackPriority = cfg.callbackPriority;
	}

	public virtual bool GetAreaUnitActionCfgId(out int cfgId)
	{
		cfgId = 0;
		if (cfg == null)
		{
			return false;
		}
		cfgId = cfg.GetTriggerActionId();
		return cfgId > 0;
	}

	public virtual bool UpdateCheckIn_thread(Vector3 checkPos)
	{
		if (cfg == null)
		{
			return false;
		}
		return TDWorldAreaUnitDefineExtend.IsInArea(checkPos, areaPos, height, vecList, areaType);
	}

	public virtual bool IsAreaUnitCanCheck_thread(uint uid)
	{
		if (cfg == null || gamePlayTagCondt == null)
		{
			return false;
		}
		if (startIdx < 0)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = condtType == AreaCheckGamePlayTagCondtType.And;
		int i = startIdx;
		for (int count = gamePlayTagCondt.Count; i < count; i++)
		{
			string tag = gamePlayTagCondt.get_Item(i);
			bool? flag3 = AzurWorld.areaManager?.CheckPassGamePlayTagCheck(uid, tag);
			if (!flag3.HasValue)
			{
				return false;
			}
			bool value = flag3.Value;
			if (!value)
			{
				if (flag2)
				{
					return false;
				}
			}
			else if (!flag2)
			{
				return true;
			}
			flag |= value;
		}
		return flag;
	}

	public virtual string GetUnitHierachyName()
	{
		return StringTool.Format("world_area_unit_define_cfgid:{0}", worldAreaUnitCfgId);
	}

	public Vector3 GetAreaCenterPos()
	{
		return areaPos;
	}

	public virtual void UpdateAreaPos()
	{
	}

	public int GetCheckPriority()
	{
		return checkPriority;
	}

	public int GetCallbackPriority()
	{
		return callbackPriority;
	}

	public virtual GBox GetBoundsGBox()
	{
		float y = ((height > 0f) ? areaPos.y : float.MinValue);
		float y2 = ((height > 0f) ? (areaPos.y + height) : float.MaxValue);
		switch (areaType)
		{
		case WorldAreaUnitTypeDefine.Rect:
			if (vecList != null && vecList.Count > 0)
			{
				float x = vecList.get_Item(0).x;
				float z = vecList.get_Item(0).z;
				float num = x * 0.5f;
				float num2 = z * 0.5f;
				return GBox.Minmax(new float3(areaPos.x - num, y, areaPos.z - num2), new float3(areaPos.x + num, y2, areaPos.z + num2));
			}
			break;
		case WorldAreaUnitTypeDefine.Circle:
			if (vecList != null && vecList.Count > 0)
			{
				float x3 = vecList.get_Item(0).x;
				return GBox.Minmax(new float3(areaPos.x - x3, float.MinValue, areaPos.z - x3), new float3(areaPos.x + x3, float.MaxValue, areaPos.z + x3));
			}
			break;
		case WorldAreaUnitTypeDefine.Cylinder:
			if (vecList != null && vecList.Count > 0)
			{
				float x2 = vecList.get_Item(0).x;
				return GBox.Minmax(new float3(areaPos.x - x2, y, areaPos.z - x2), new float3(areaPos.x + x2, y2, areaPos.z + x2));
			}
			break;
		case WorldAreaUnitTypeDefine.Polygon_SameHeight:
			if (vecList != null && vecList.Count > 0)
			{
				float3 min = new float3(float.MaxValue, y, float.MaxValue);
				float3 max = new float3(float.MinValue, y2, float.MinValue);
				for (int i = 0; i < vecList.Count; i++)
				{
					Vector3 vector = areaPos + vecList.get_Item(i);
					min.x = math.min(min.x, vector.x);
					min.z = math.min(min.z, vector.z);
					max.x = math.max(max.x, vector.x);
					max.z = math.max(max.z, vector.z);
				}
				return GBox.Minmax(min, max);
			}
			break;
		}
		return new GBox(0, 0);
	}
}

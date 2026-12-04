#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using UnityEngine;

namespace CSnap.Client;

public class GuideLine : IRecycle
{
	private static World s_world;

	private static uint s_uId = 1000000u;

	private static List<GuideLine> s_listGuideLine = new List<GuideLine>();

	public LineRenderer line;

	public GameObject arrowGobj;

	public uint uId;

	public static void Init(World world)
	{
		s_world = world;
	}

	public static GuideLine Spawn(Vector3[] aryPoint, uint uId = 0u, string linePrefabName = "FX_Scene_Indicate_01", bool hidePoint = false)
	{
		GuideLine guideLine = GenericPool<GuideLine>.Get();
		if (s_world != null)
		{
			PoolService poolService = s_world?.GetService<IService>("NewPoolService") as PoolService;
			GameObject gameObject = poolService.GetDefault().Spawn(linePrefabName, null).GetGameObject();
			if (gameObject == null)
			{
				Log.Error("[GuideLine] " + linePrefabName + " Null");
				return guideLine;
			}
			if (!hidePoint)
			{
				GuideLine guideLine2 = guideLine;
				if ((object)guideLine2.arrowGobj == null)
				{
					guideLine2.arrowGobj = poolService.GetDefault().Spawn("FX_Scene_Indicate_02", null).GetGameObject();
				}
				if (guideLine.arrowGobj == null)
				{
					Log.Error("[GuideLine] FX_Scene_Indicate_02 Null");
				}
				else
				{
					guideLine.arrowGobj.transform.position = aryPoint[aryPoint.Length - 1];
					guideLine.arrowGobj.SetActive(value: true);
				}
			}
			else if (guideLine.arrowGobj != null)
			{
				guideLine.arrowGobj.SetActive(value: false);
			}
			if (uId == 0)
			{
				guideLine.uId = ++s_uId;
			}
			else
			{
				guideLine.uId = uId;
			}
			guideLine.line = gameObject.GetComponentInChildren<LineRenderer>();
			guideLine.line.useWorldSpace = true;
			guideLine.line.positionCount = aryPoint.Length;
			guideLine.line.SetPositions(aryPoint);
			s_listGuideLine.Add(guideLine);
		}
		return guideLine;
	}

	public static void LineFade(uint uid, bool show)
	{
		GuideLine guideLine = null;
		if (uid == 0)
		{
			return;
		}
		for (int num = s_listGuideLine.Count - 1; num >= 0; num--)
		{
			if (s_listGuideLine.get_Item(num).uId == uid)
			{
				guideLine = s_listGuideLine.get_Item(num);
				break;
			}
		}
		if (guideLine == null)
		{
			Log.Error($"[GuideLine] 寻找的GuideLine不存在 uid:{uid}");
			return;
		}
		GuideLineFadeComponent guideLineFadeComponent = guideLine.line.gameObject.GetComponent<GuideLineFadeComponent>();
		if (guideLineFadeComponent == null)
		{
			guideLineFadeComponent = guideLine.line.gameObject.AddComponent<GuideLineFadeComponent>();
		}
		guideLineFadeComponent.SetShow(show);
		if (guideLine.arrowGobj != null)
		{
			guideLine.arrowGobj.gameObject.SetActive(value: false);
		}
	}

	public static void ChangeLine(Vector3[] aryPoint, uint uId = 0u, bool hidePoint = false)
	{
		GuideLine guideLine = null;
		if (uId != 0)
		{
			for (int num = s_listGuideLine.Count - 1; num >= 0; num--)
			{
				if (s_listGuideLine.get_Item(num).uId == uId)
				{
					guideLine = s_listGuideLine.get_Item(num);
					break;
				}
			}
			if (guideLine == null)
			{
				Log.Error($"[GuideLine] 寻找的GuideLine不存在 uid:{uId}");
			}
			else if (aryPoint != null)
			{
				if (guideLine.line != null)
				{
					guideLine.line.positionCount = aryPoint.Length;
					guideLine.line.SetPositions(aryPoint);
					guideLine.line.gameObject.GetComponent<GuideLineFadeComponent>()?.SetShow(show: true);
				}
				if (guideLine.arrowGobj != null)
				{
					guideLine.arrowGobj.gameObject.SetActive(!hidePoint);
				}
			}
		}
		else
		{
			Log.Error($"[GuideLine] 寻找的GuideLine不存在 uid:{uId}");
		}
	}

	public static void DeSpawn(uint id)
	{
		for (int num = s_listGuideLine.Count - 1; num >= 0; num--)
		{
			GuideLine guideLine = s_listGuideLine.get_Item(num);
			if (guideLine.uId == id)
			{
				if (s_world.GetService<IService>("NewPoolService") is PoolService poolService)
				{
					if (guideLine.line != null)
					{
						poolService.GetDefault().Release(guideLine.line.gameObject);
					}
					if (guideLine.arrowGobj != null)
					{
						poolService.GetDefault().Release(guideLine.arrowGobj);
					}
				}
				guideLine.line = null;
				guideLine.arrowGobj = null;
				GenericPool<GuideLine>.Release(guideLine);
				s_listGuideLine.RemoveAt(num);
			}
		}
	}

	public static void RecycleAll()
	{
		PoolService poolService = s_world?.GetService<IService>("NewPoolService") as PoolService;
		foreach (GuideLine item in s_listGuideLine)
		{
			if (poolService != null)
			{
				if (item.line != null)
				{
					poolService.GetDefault().Release(item.line.gameObject);
				}
				if (item.arrowGobj != null)
				{
					poolService.GetDefault().Release(item.arrowGobj);
				}
			}
			item.line = null;
			item.arrowGobj = null;
			GenericPool<GuideLine>.Release(item);
		}
		s_listGuideLine.Clear();
	}

	public void OnGet()
	{
		if (line != null)
		{
			line.gameObject.SetActive(value: true);
		}
		if (arrowGobj != null)
		{
			arrowGobj.SetActive(value: true);
		}
	}

	public void OnRelease()
	{
		if (line != null)
		{
			line.gameObject.SetActive(value: false);
		}
		if (arrowGobj != null)
		{
			arrowGobj.SetActive(value: false);
		}
	}

	public void OnDestroy()
	{
	}
}

using System.Collections.Generic;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeRanchBlock(int configID) : BaseHomeBlock(configID)
{
	public List<uint> ranchGridIds = new List<uint>();

	public override int Init()
	{
		base.Init();
		ranchGridIds.Clear();
		int num = Mathf.Min(BuildBlockLayer.StartPos.x, BuildBlockLayer.EndPos.x);
		int num2 = Mathf.Max(BuildBlockLayer.StartPos.x, BuildBlockLayer.EndPos.x);
		int num3 = Mathf.Min(BuildBlockLayer.StartPos.y, BuildBlockLayer.EndPos.y);
		int num4 = Mathf.Max(BuildBlockLayer.StartPos.y, BuildBlockLayer.EndPos.y);
		List<uint> list = ListPool2<uint>.Get();
		foreach (HomeBuildBlockConfig.GridInfo gridInfo in BuildBlockLayer.GridInfos)
		{
			uint item = HomeUtil.Pos2GridId(gridInfo.GridX, gridInfo.GridY);
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		for (int i = num; i <= num2 - 1; i++)
		{
			for (int j = num3; j <= num4 - 1; j++)
			{
				uint item2 = HomeUtil.Pos2GridId(i, j);
				if (!list.Contains(item2))
				{
					ranchGridIds.Add(item2);
				}
			}
		}
		ListPool2<uint>.Release(list);
		return 0;
	}

	public override void GetBlockPetBirthInfo(out Vector3 birthPos, out Vector3 birthRotEuler, ulong petGuid)
	{
		Vector2 vector = HomeUtil.GridId2Pos(ranchGridIds.get_Item(Random.Range(0, ranchGridIds.Count - 1)));
		Vector3 vector2 = new Vector3(vector.x, BuildBlockLayer.BirthPos.y, vector.y);
		birthPos = vector2;
		int num = 200;
		if (PhysicalUtility.CheckTerrian(birthPos, Vector3.down, 200f, out var _hitPos))
		{
			birthPos = _hitPos;
			num = 5;
		}
		if (WorldSceneManager.FindNearestNavGroundPoint(birthPos, out var nearestPos, num))
		{
			birthPos = nearestPos;
		}
		birthRotEuler = new Vector3(0f, Random.Range(0, 360), 0f);
	}

	public override void OnUpdate()
	{
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}

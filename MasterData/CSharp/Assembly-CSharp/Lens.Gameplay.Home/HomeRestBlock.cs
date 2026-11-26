using System.Collections.Generic;
using Lens.Framework.UI.Utility;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeRestBlock(int configID) : BaseHomeBlock(configID)
{
	private List<uint> restGridIds = new List<uint>();

	public override int Init()
	{
		base.Init();
		restGridIds.Clear();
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
					restGridIds.Add(item2);
				}
			}
		}
		ListPool2<uint>.Release(list);
		return 0;
	}

	public override void Dispose()
	{
		restGridIds?.Clear();
		restGridIds = null;
		base.Dispose();
	}

	public override void OnUpdate()
	{
	}

	public override void GetInteractGridIdWithPlayerInHomeBlockByOffset(float offset, out uint gridId)
	{
		gridId = 0u;
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public sealed class LoadPipelineResult
{
	public bool Success;

	public List<Object> Assets;

	public Object GetAsset(int index = 0)
	{
		if (Assets == null || index >= Assets.Count)
		{
			return null;
		}
		return Assets.get_Item(index);
	}

	public static LoadPipelineResult Fail()
	{
		return new LoadPipelineResult
		{
			Success = false
		};
	}

	public static LoadPipelineResult Loaded(params Object[] assets)
	{
		LoadPipelineResult loadPipelineResult = new LoadPipelineResult
		{
			Success = true
		};
		if (assets != null && assets.Length != 0)
		{
			loadPipelineResult.Assets = new List<Object>(assets.Length);
			foreach (Object obj in assets)
			{
				if (obj != null)
				{
					loadPipelineResult.Assets.Add(obj);
				}
			}
		}
		return loadPipelineResult;
	}
}

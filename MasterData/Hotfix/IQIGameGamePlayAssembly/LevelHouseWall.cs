using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using UnityEngine;

public class LevelHouseWall : IHouseWall, IReusableClass
{
	private const string _RasterEnabled = "_RasterEnabled";

	private const int MatPropPoolSize = 4;

	private static Stack<MaterialPropertyBlock> s_MatPropPool = new Stack<MaterialPropertyBlock>();

	private Renderer[] _renderers;

	public uint MaxStore => 50u;

	public void OnReset()
	{
		ResetTransparent();
		_renderers = null;
	}

	public void Cache(GameObject wallGo)
	{
		_renderers = wallGo.GetComponentsInChildren<Renderer>();
	}

	public void MakeTransparent(HouseWallTransparentMode mode)
	{
		if (_renderers == null)
		{
			return;
		}
		Renderer[] renderers = _renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				switch (mode)
				{
				case HouseWallTransparentMode.OverallHidden:
					renderer.enabled = false;
					break;
				case HouseWallTransparentMode.RasterCoverage:
				{
					MaterialPropertyBlock mpb = GetMpb();
					mpb.SetInt("_RasterEnabled", 1);
					renderer.SetPropertyBlock(mpb);
					ReleaseMpb(mpb);
					break;
				}
				}
			}
		}
	}

	private MaterialPropertyBlock GetMpb()
	{
		if (s_MatPropPool.Count > 0)
		{
			return s_MatPropPool.Pop();
		}
		return new MaterialPropertyBlock();
	}

	private void ReleaseMpb(MaterialPropertyBlock mpb)
	{
		if (s_MatPropPool.Count < 4)
		{
			mpb.Clear();
			s_MatPropPool.Push(mpb);
		}
	}

	public void ResetTransparent()
	{
		if (_renderers == null)
		{
			return;
		}
		Renderer[] renderers = _renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				MaterialPropertyBlock mpb = GetMpb();
				mpb.SetInt("_RasterEnabled", 0);
				renderer.SetPropertyBlock(mpb);
				ReleaseMpb(mpb);
				renderer.enabled = true;
			}
		}
	}
}

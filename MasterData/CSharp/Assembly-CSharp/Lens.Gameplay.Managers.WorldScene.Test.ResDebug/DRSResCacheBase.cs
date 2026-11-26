using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSResCacheBase : DRSRes
{
	public Dictionary<string, DRSResCache> CacheMap;

	public DRSResCache AllCache;

	public DRSResCache TexCache;

	public DRSResCache MeshCache;

	public DRSResCache MatCache;

	public DRSResCache DefaultCache;

	public DRSResCacheBase Parent;

	public List<DRSResCacheBase> Children = new List<DRSResCacheBase>();

	public DRSResCacheBase()
	{
		AllCache = new DRSResCache();
		TexCache = new DRSResCache();
		MeshCache = new DRSResCache();
		MatCache = new DRSResCache();
		DefaultCache = new DRSResCache();
		CacheMap = new Dictionary<string, DRSResCache>
		{
			{ "Texture", TexCache },
			{ "Mesh", MeshCache },
			{ "Material", MatCache }
		};
	}

	public void AppendCache(DRSResCacheBase other)
	{
		AllCache.AppendCache(other.AllCache);
		TexCache.AppendCache(other.TexCache);
		MeshCache.AppendCache(other.MeshCache);
		MatCache.AppendCache(other.MatCache);
		DefaultCache.AppendCache(other.DefaultCache);
		ResSize = AllCache.ResSize;
		ModuleMask.AddModule(AllCache.ModuleMask.Flags);
		if (Parent != null)
		{
			Parent.AppendCache(other);
		}
	}

	public void AddObject(Object obj, ModuleFlag moduleFlag)
	{
		AllCache.AddObject(obj, moduleFlag);
		if (obj is Texture)
		{
			TexCache.AddObject(obj, moduleFlag);
		}
		else if (obj is Mesh)
		{
			MeshCache.AddObject(obj, moduleFlag);
		}
		else if (obj is Material)
		{
			MatCache.AddObject(obj, moduleFlag);
		}
		else
		{
			DefaultCache.AddObject(obj, moduleFlag);
		}
		if (Parent != null)
		{
			Parent.AddObject(obj, moduleFlag);
		}
	}

	public virtual void RefreshSize()
	{
		AllCache.RefreshSize();
		TexCache.RefreshSize();
		MeshCache.RefreshSize();
		MatCache.RefreshSize();
		DefaultCache.RefreshSize();
		ResSize = AllCache.ResSize;
		foreach (DRSResCacheBase child in Children)
		{
			child.RefreshSize();
		}
		if (Children.Count <= 0)
		{
			return;
		}
		WorldBounds = Children.get_Item(0).WorldBounds;
		foreach (DRSResCacheBase child2 in Children)
		{
			WorldBounds.Encapsulate(child2.WorldBounds);
		}
	}

	public virtual void RefreshModule()
	{
		AllCache.RefreshModule();
		TexCache.RefreshModule();
		MeshCache.RefreshModule();
		MatCache.RefreshModule();
		DefaultCache.RefreshModule();
		ModuleMask.Clear();
		ModuleMask.AddModule(AllCache.ModuleMask.Flags);
		foreach (DRSResCacheBase child in Children)
		{
			child.RefreshModule();
		}
	}

	public void CopyFrom(DRSResCacheBase other)
	{
		CacheMap = other.CacheMap;
		AllCache = other.AllCache;
		TexCache = other.TexCache;
		MeshCache = other.MeshCache;
		MatCache = other.MatCache;
		DefaultCache = other.DefaultCache;
		ResSize = other.ResSize;
		ModuleMask = other.ModuleMask;
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class MonoShowRes : MonoBehaviour
{
	public Bounds Bounds;

	public Color DrawColor = Color.red;

	public Dictionary<Object, ShowResData> ObjMap = new Dictionary<Object, ShowResData>();

	public List<ShowResData> Datas = new List<ShowResData>();

	public long TotalSize;

	public List<DRSLevel> Levels = new List<DRSLevel>();

	public void AddMaterial(Material mat)
	{
		if (null == mat)
		{
			return;
		}
		AddObject(mat);
		foreach (Texture materialTexture in DebugMaterialCache.GetMaterialTextures(mat))
		{
			AddObject(materialTexture);
		}
	}

	public void AddObject(Object obj)
	{
		if (!(null == obj) && !ObjMap.ContainsKey(obj))
		{
			ShowResData showResData = new ShowResData();
			showResData.Obj = obj;
			long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong(obj);
			showResData.MB = (float)(runtimeMemorySizeLong / 1024) / 1024f;
			TotalSize += runtimeMemorySizeLong;
			Datas.Add(showResData);
			ObjMap.Add(obj, showResData);
		}
	}

	private void DrawGizmos()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}

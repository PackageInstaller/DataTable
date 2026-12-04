using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

[ExecuteInEditMode]
public class SceneVFXCollector : MonoBehaviour
{
	private static readonly List<SceneVFXCollector> _allCollectors = new List<SceneVFXCollector>();

	public VFXBase[] sceneVFXs;

	private HashSet<VFXBase> _sceneVFXLookup;

	public static int AllSceneVFXCount { get; private set; }

	private void Awake()
	{
		_allCollectors.Add(this);
		_sceneVFXLookup = CollectionPool<HashSet<VFXBase>, VFXBase>.Get();
		VFXBase[] array = sceneVFXs;
		foreach (VFXBase vFXBase in array)
		{
			_sceneVFXLookup.Add(vFXBase);
			MonoSingleton<CullingGroupManager>.Instance.AddElement(vFXBase);
		}
		AllSceneVFXCount += sceneVFXs.Length;
	}

	private void OnDestroy()
	{
		_allCollectors.Remove(this);
		if (_sceneVFXLookup != null)
		{
			CollectionPool<HashSet<VFXBase>, VFXBase>.Release(_sceneVFXLookup);
			_sceneVFXLookup = null;
		}
		VFXBase[] array = sceneVFXs;
		foreach (VFXBase vFXBase in array)
		{
			MonoSingleton<CullingGroupManager>.Instance.RemoveElement(CullingGroupType.VFX, vFXBase.ID);
		}
		AllSceneVFXCount -= sceneVFXs.Length;
		if (AllSceneVFXCount < 0)
		{
			AllSceneVFXCount = 0;
		}
	}

	public static bool IsSceneVFX(VFXBase vfx)
	{
		foreach (SceneVFXCollector allCollector in _allCollectors)
		{
			if (!allCollector._sceneVFXLookup.Contains(vfx))
			{
				return false;
			}
		}
		return true;
	}

	public void CollectVFX()
	{
		sceneVFXs = Object.FindObjectsByType<VFXBase>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
	}

	internal bool CheckVFXs()
	{
		if (sceneVFXs != null)
		{
			VFXBase[] array = sceneVFXs;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null)
				{
					return false;
				}
			}
		}
		return true;
	}
}

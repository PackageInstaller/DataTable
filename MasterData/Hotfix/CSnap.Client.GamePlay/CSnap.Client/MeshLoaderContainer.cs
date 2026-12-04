using CSnap.Execution;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class MeshLoaderContainer : IResetable
{
	public Transform MeshSocketTs;

	public string MeshSocketName = "";

	public string MeshPrefabName = "";

	public bool AsyncLoad;

	public TaskPriority Priority;

	public Vector3 LocalPosition;

	public Vector3 LocalRotationEuler;

	public Vector3 LocalScale;

	public BaseMeshLoader MeshLoader;

	public void Shutdown()
	{
		MeshSocketName = "";
		MeshPrefabName = "";
		MeshSocketTs = null;
		AsyncLoad = false;
		Priority = TaskPriority.DEFAULT;
		LocalPosition = Vector3.zero;
		LocalRotationEuler = Vector3.zero;
		LocalScale = Vector3.one;
		if (MeshLoader != null)
		{
			MeshLoader.MeshLoadComplete = null;
			MeshLoader.ShutDown();
		}
		MeshLoader = null;
	}

	public void Reset()
	{
		Shutdown();
	}
}

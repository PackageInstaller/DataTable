using System;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class DecorationContainer : IResetable
{
	public int DecorationId;

	public int SocketId;

	public Vector3 LocalPosition;

	public Vector3 LocalRotationEuler;

	public Vector3 LocalScale;

	public Animator Animator;

	public BaseMeshLoader DecorationMeshLoader;

	public Vector3 VelocityFactor;

	public static Vector3 DefaultVelocityFactor = new Vector3(0f, 0.3f, 0f);

	public bool NeedSpringFollow;

	public SpringFollower SpringFollower;

	public void Shutdown()
	{
		DecorationId = 0;
		SocketId = 0;
		LocalPosition = Vector3.zero;
		LocalRotationEuler = Vector3.zero;
		LocalScale = Vector3.one;
		VelocityFactor = DefaultVelocityFactor;
		Animator = null;
		if (DecorationMeshLoader != null)
		{
			DecorationMeshLoader.MeshLoadComplete = null;
			DecorationMeshLoader.ShutDown();
		}
		DecorationMeshLoader = null;
	}

	public void Reset()
	{
		Shutdown();
	}
}

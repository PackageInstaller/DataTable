#define LOG_PUBLISH
using System;
using CSnap.Core;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct CameraSpawnParam
{
	public int priority;

	public Vector3 position;

	public Vector3 rotationEuler;

	public string cameraPrefabName;

	[HideInInspector]
	public uint ownerEntityId;

	public uint specificId;

	public void PreProcessParam(World world, Entity ownerEntity, bool useCurrentPosition = false, bool useCurrentRotation = false)
	{
		if (world == null)
		{
			Log.Error("[CameraSpawnParam]world is null!");
			return;
		}
		ownerEntityId = ownerEntity?.ID ?? 0;
		if (useCurrentPosition)
		{
			position = CameraUtil.GetWorldCameraPosition(world).ToVector3();
		}
		if (useCurrentRotation)
		{
			rotationEuler = CameraUtil.GetWorldCameraRotationEuler(world).ToVector3();
		}
	}

	private void CheckPosition(World world)
	{
	}
}

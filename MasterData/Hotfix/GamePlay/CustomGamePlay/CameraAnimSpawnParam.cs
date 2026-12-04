#define LOG_PUBLISH
using System;
using CSnap.Core;
using CustomGamePlay.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct CameraAnimSpawnParam
{
	[Header("相机跟随挂点")]
	public Transform attachedTransform;

	public string animationClipName;

	[Header("使用当前镜头位置，会覆盖掉下面的position等配置")]
	public bool useCurrentPosition;

	[Header("使用当前镜头旋转，会覆盖掉下面的rotationEuler等配置")]
	public bool useCurrentRotation;

	[Header("指定挂点时position是local的，未指定时则是world的，rot也是")]
	public Vector3 position;

	public Vector3 rotationEuler;

	public BaseCameraAnimSpawnParam GetBaseParam(World world)
	{
		PreProcessParam(world);
		return new BaseCameraAnimSpawnParam
		{
			position = position,
			rotationEuler = rotationEuler,
			attachedTransform = attachedTransform
		};
	}

	public void PreProcessParam(World world)
	{
		if (world == null)
		{
			Log.Error("[CameraSpawnParam]world is null!");
			return;
		}
		if (useCurrentPosition)
		{
			position = CameraUtil.GetWorldCameraPosition(world).ToVector3();
		}
		if (useCurrentRotation)
		{
			rotationEuler = CameraUtil.GetWorldCameraRotationEuler(world).ToVector3();
		}
	}
}

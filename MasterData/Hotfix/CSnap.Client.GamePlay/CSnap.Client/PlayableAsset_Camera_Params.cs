using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct PlayableAsset_Camera_Params
{
	public int monsterInstanceId;

	public string eventName;

	[Header("不填默认Root")]
	public string socketName;

	public string animationClipName;

	public int priority;

	[Header("使用当前镜头位置，会覆盖掉下面的isWorldPosition，position等配置")]
	public bool useCurrentPosition;

	[Header("使用当前镜头旋转，会覆盖掉下面的isWorldRotation，rotationEuler等配置")]
	public bool useCurrentRotation;

	public bool isWorldPosition;

	public bool isWorldRotation;

	public Vector3 position;

	public Vector3 rotationEuler;

	[Header("不填默认使用 CameraCfg_FollowAnimCamera")]
	public string cameraPrefabName;
}

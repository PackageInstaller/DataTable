using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct BaseCameraAnimSpawnParam
{
	[Header("相机跟随挂点")]
	public Transform attachedTransform;

	public string animationClipName;

	[Header("指定挂点时position是local的，未指定时则是world的，rot也是")]
	public Vector3 position;

	public Vector3 rotationEuler;
}

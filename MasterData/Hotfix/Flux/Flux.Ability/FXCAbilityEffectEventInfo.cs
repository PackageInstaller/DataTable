using System;
using UnityEngine;

namespace Flux.Ability;

[Serializable]
public struct FXCAbilityEffectEventInfo
{
	[Header("特效ID")]
	public int EffectID;

	[Header("特效Attach的SocketName")]
	public string SocketName;

	[Header("创建后是否跟随Socket")]
	public bool IsNeedFollowSocket;

	[Header("特效大小,默认请填写(1,1,1)")]
	public Vector3 EffectScale;

	[Header("位置偏移")]
	public Vector3 PositionBias;

	[Header("旋转")]
	public Vector3 Rotation;

	[Header("(持续轨道用)结束后特效不回收, 如无必要不勾此项")]
	public bool ManuallyRecycle;
}

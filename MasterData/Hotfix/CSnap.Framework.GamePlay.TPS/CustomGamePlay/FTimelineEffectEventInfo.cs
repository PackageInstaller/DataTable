using UnityEngine;

namespace CustomGamePlay;

public struct FTimelineEffectEventInfo
{
	public int EffectID;

	public string SocketName;

	public float EffectScaleX;

	public float EffectScaleY;

	public float EffectScaleZ;

	public float PositionBiasX;

	public float PositionBiasY;

	public float PositionBiasZ;

	public float RotationX;

	public float RotationY;

	public float RotationZ;

	public bool IsFollowSocket;

	[Header("只对持续轨生效, 结束后不回收")]
	public bool ManuallyRecycle;
}

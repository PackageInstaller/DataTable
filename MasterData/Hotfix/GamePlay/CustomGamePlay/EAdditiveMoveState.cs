using System;

namespace CustomGamePlay;

[Serializable]
public enum EAdditiveMoveState : byte
{
	Idle,
	CustomVelocity,
	ProceduralMove,
	PullMove,
	MaxCount
}

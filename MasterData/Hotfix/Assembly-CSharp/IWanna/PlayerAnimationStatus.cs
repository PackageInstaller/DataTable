using System;

namespace IWanna;

[Serializable]
public enum PlayerAnimationStatus
{
	Idle = 1,
	Move,
	StartJump,
	Jumping,
	Failing,
	Landed,
	Attack,
	Die,
	Win
}

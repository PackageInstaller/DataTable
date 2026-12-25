using System;

namespace BlackJack.ProjectU.Battle;

[Flags]
public enum SceneActorType : byte
{
	Character = 1,
	Facility = 2,
	GroundBuff = 4,
	FaBaoActor = 8
}

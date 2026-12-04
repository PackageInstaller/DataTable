using System;

namespace CustomGamePlay;

[Serializable]
public enum AICombatSate
{
	None,
	Idle,
	Investigation,
	Ready,
	Guard,
	Combat
}

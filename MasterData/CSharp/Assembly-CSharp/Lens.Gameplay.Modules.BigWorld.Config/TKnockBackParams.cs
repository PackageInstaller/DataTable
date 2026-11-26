using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TKnockBackParams : TSkillModuleParams
{
	public enum DirectionType
	{
		ToTarget,
		ToFaceDir
	}

	public int level;

	public DirectionType directionType;

	public int angle;

	public int force;

	public bool active;
}

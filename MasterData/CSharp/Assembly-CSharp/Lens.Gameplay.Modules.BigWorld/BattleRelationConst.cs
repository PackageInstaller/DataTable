using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleRelationConst
{
	public struct BattleEnterRequestCd : IEquatable<BattleEnterRequestCd>
	{
		public FightSetInfo toSet;

		public float lastTime;

		public bool enter;

		public override bool Equals(object obj)
		{
			return toSet.Equals(obj);
		}

		public bool Equals(BattleEnterRequestCd obj)
		{
			return toSet.Equals(obj.toSet);
		}

		public override int GetHashCode()
		{
			return toSet.GetHashCode();
		}

		public static bool operator ==(BattleEnterRequestCd a, BattleEnterRequestCd b)
		{
			return a.toSet == b.toSet;
		}

		public static bool operator !=(BattleEnterRequestCd a, BattleEnterRequestCd b)
		{
			return a.toSet != b.toSet;
		}
	}

	public const string UUID = "UUID";

	public const string SRC_FIGHTSET = "SrcFightSet";

	public const string TARGET_FIGHTSET = "TargetFightSet";

	public const float BATTLE_REQUEST_INTERVAL = 0.3f;

	public const float ENEMY_CHECK_ENTER_BATTLE_INTERNAL = 1.2f;

	public const float REPLAY_STORY_INTERVAL = 10f;
}

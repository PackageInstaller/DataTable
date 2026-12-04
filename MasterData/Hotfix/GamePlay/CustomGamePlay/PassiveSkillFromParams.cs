using Entitas;

namespace CustomGamePlay;

public struct PassiveSkillFromParams
{
	public Entity? targetEntity;

	public Entity? casterEntity;

	public int skillId;

	public int addStack;

	public BDSource BDSource;

	public bool isServerPawnSetup;

	public int RankFactorThousand;

	public static PassiveSkillFromParams Default()
	{
		return new PassiveSkillFromParams
		{
			targetEntity = null,
			casterEntity = null,
			skillId = 0,
			addStack = 1,
			BDSource = default,
			isServerPawnSetup = false,
			RankFactorThousand = 1000
		};
	}
}

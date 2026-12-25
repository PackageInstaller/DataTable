using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufSilenceTargetOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufSilenceTargetOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		foreach (TearlessGateBattleGridInfo target in m_env._0024spe().Targets)
		{
			TearlessGateMonsterType monsterType = target._0024Jnb().MonsterType;
			if (monsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss || monsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite)
			{
				continue;
			}
			TearlessGateMonster tearlessGateMonster = m_env._0024sPe(target.Pos);
			if (tearlessGateMonster == null)
			{
				continue;
			}
			foreach (ITearlessGateBuf item in tearlessGateMonster._0024lPe())
			{
				tearlessGateMonster._0024TNc(item);
			}
			tearlessGateMonster._0024SNc(_0024hNc());
		}
	}

	private int _0024hNc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateBufSilencedTagBufId);
	}
}

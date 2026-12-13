using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufSilenceTargetOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufSilenceTargetOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		foreach (TearlessGateBattleGridInfo target in m_env._0024rHe().Targets)
		{
			TearlessGateMonsterType monsterType = target._0024aMb().MonsterType;
			if (monsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss || monsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite)
			{
				continue;
			}
			TearlessGateMonster tearlessGateMonster = m_env._0024rie(target.Pos);
			if (tearlessGateMonster == null)
			{
				continue;
			}
			foreach (ITearlessGateBuf item in tearlessGateMonster._0024kie())
			{
				tearlessGateMonster._0024gKc(item);
			}
			tearlessGateMonster._0024fKc(_0024Tkc());
		}
	}

	private int _0024Tkc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateBufSilencedTagBufId);
	}
}

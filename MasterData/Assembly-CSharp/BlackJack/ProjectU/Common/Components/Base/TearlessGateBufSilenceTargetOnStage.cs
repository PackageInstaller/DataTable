using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufSilenceTargetOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufSilenceTargetOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		foreach (TearlessGateBattleGridInfo target in m_env._0024doe().Targets)
		{
			TearlessGateMonsterType monsterType = target._0024DMb().MonsterType;
			if (monsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss || monsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite)
			{
				continue;
			}
			TearlessGateMonster tearlessGateMonster = m_env._0024dOe(target.Pos);
			if (tearlessGateMonster == null)
			{
				continue;
			}
			foreach (ITearlessGateBuf item in tearlessGateMonster._0024woe())
			{
				tearlessGateMonster._0024Fnc(item);
			}
			tearlessGateMonster._0024Enc(_0024tMc());
		}
	}

	private int _0024tMc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateBufSilencedTagBufId);
	}
}

using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddAnger4MyAngerSkillImm : ActorBufTriggerable
{
	public ActorBufAddAnger4MyAngerSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		int num = _0024iJ();
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (item._0024EoC())
			{
				if (num > 0)
				{
					m_owner._0024ddC(item._0024foC(), num, false, true);
				}
				else if (num < 0)
				{
					m_owner._0024DdC(item._0024foC(), -num);
				}
			}
		}
		foreach (ActorPassiveSkill item2 in m_owner._0024ydC())
		{
			if (item2._0024EoC())
			{
				if (num > 0)
				{
					m_owner._0024ddC(item2._0024foC(), num, false, true);
				}
				else if (num < 0)
				{
					m_owner._0024DdC(item2._0024foC(), -num);
				}
			}
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	private int _0024iJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}

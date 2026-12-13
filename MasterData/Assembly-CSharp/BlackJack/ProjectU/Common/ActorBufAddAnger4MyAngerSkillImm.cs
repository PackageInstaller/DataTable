using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddAnger4MyAngerSkillImm : ActorBufTriggerable
{
	public ActorBufAddAnger4MyAngerSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		int num = _0024iJ();
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (item._0024BSC())
			{
				if (num > 0)
				{
					m_owner._0024YhC(item._0024cSC(), num, false, true);
				}
				else if (num < 0)
				{
					m_owner._0024zhC(item._0024cSC(), -num);
				}
			}
		}
		foreach (ActorPassiveSkill item2 in m_owner._0024THC())
		{
			if (item2._0024BSC())
			{
				if (num > 0)
				{
					m_owner._0024YhC(item2._0024cSC(), num, false, true);
				}
				else if (num < 0)
				{
					m_owner._0024zhC(item2._0024cSC(), -num);
				}
			}
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	private int _0024iJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}

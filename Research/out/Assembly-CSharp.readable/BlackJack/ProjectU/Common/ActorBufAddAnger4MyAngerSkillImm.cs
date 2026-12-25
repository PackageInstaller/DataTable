using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddAnger4MyAngerSkillImm : ActorBufTriggerable
{
	public ActorBufAddAnger4MyAngerSkillImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		int num = _0024iJ();
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (item._0024aTC())
			{
				if (num > 0)
				{
					m_owner._0024UiC(item._0024ATC(), num, p3: false, p4: true);
				}
				else if (num < 0)
				{
					m_owner._0024viC(item._0024ATC(), -num);
				}
			}
		}
		foreach (ActorPassiveSkill item2 in m_owner._0024PIC())
		{
			if (item2._0024aTC())
			{
				if (num > 0)
				{
					m_owner._0024UiC(item2._0024ATC(), num, p3: false, p4: true);
				}
				else if (num < 0)
				{
					m_owner._0024viC(item2._0024ATC(), -num);
				}
			}
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	private int _0024iJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}

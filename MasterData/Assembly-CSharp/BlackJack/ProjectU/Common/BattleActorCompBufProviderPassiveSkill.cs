using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufProviderPassiveSkill : BattleActorCompBase, IBattleActorCompBufProviderPassiveSkill, IBattleActorComp, ICommonActorComp, IBattleActorBufProviderPassiveSkill, IBufProvider
{
	private IBattleActorCompSkill _0024aL;

	public BattleActorCompBufProviderPassiveSkill(IBattleActorCompOwner p1, IBattleActorCompSkill p2)
		: base(p1)
	{
		_0024aL = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = new List<int>();
		foreach (ActorPassiveSkill item in _0024aL._0024PIC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item._0024wtC());
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataPassiveSkillInfo.BufIds);
			}
		}
		return list;
	}

	public IEnumerable<ActorPassiveSkill> _0024OrC()
	{
		return _0024aL._0024PIC();
	}
}

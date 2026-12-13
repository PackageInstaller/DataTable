using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufProviderPassiveSkill : BattleActorCompBase, IBattleActorCompBufProviderPassiveSkill, IBattleActorComp, ICommonActorComp, IBattleActorBufProviderPassiveSkill, IBufProvider
{
	private IBattleActorCompSkill _0024Zl;

	public BattleActorCompBufProviderPassiveSkill(IBattleActorCompOwner _1, IBattleActorCompSkill _1)
		: base(_1)
	{
		_0024Zl = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = new List<int>();
		foreach (ActorPassiveSkill item in _0024Zl._0024THC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item._0024XsC());
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataPassiveSkillInfo.BufIds);
			}
		}
		return list;
	}

	public IEnumerable<ActorPassiveSkill> _0024qqC()
	{
		return _0024Zl._0024THC();
	}
}

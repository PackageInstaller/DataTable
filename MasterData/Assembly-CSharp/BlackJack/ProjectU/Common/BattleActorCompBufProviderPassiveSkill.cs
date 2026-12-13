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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = new List<int>();
		foreach (ActorPassiveSkill item in _0024Zl._0024ydC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item._0024AoC());
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataPassiveSkillInfo.BufIds);
			}
		}
		return list;
	}

	public IEnumerable<ActorPassiveSkill> _0024TLC()
	{
		return _0024Zl._0024ydC();
	}
}

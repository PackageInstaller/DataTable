using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufProviderPostiveSkill : BattleActorCompBase, IBattleActorCompBufProviderPostiveSkill, IBattleActorComp, ICommonActorComp, IBattleActorBufProviderPostiveSkill, IBufProvider
{
	private IBattleActorCompSkill _0024aL;

	public BattleActorCompBufProviderPostiveSkill(IBattleActorCompOwner _1, IBattleActorCompSkill _1)
		: base(_1)
	{
		_0024aL = _1;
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
		return BufSrcType.SkillSelf;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = new List<int>();
		foreach (ActorSkillBase item in _0024aL._0024JCC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item._0024AoC());
			if (configDataSkillInfo != null && configDataSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataSkillInfo.BufIds);
			}
		}
		return list;
	}

	public IEnumerable<ActorSkillBase> _0024uLC()
	{
		return _0024aL._0024JCC();
	}
}

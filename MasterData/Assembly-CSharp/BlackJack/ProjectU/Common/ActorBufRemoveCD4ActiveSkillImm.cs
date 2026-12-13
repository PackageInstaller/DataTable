using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillImm : ActorBufBase, IActorBufRemoveCD
{
	public ActorBufRemoveCD4ActiveSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024rkC()
	{
		if (!base._0024rkC())
		{
			return false;
		}
		if (_0024lkC() == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (item._0024PCA().ContainsForSkillGroup((SkillGroup)_0024ir()) && item._0024YsC() > 0)
			{
				return true;
			}
		}
		return false;
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (!this._0024EU())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (item._0024PCA().ContainsForSkillGroup((SkillGroup)_0024ir()) && item._0024YsC() > 0)
			{
				item._0024ZsC(_0024lkC());
			}
		}
	}

	public int _0024lkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024ir()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

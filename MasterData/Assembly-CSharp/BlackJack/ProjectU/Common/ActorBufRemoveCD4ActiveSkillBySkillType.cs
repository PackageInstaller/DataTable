using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillBySkillType : ActorBufTriggerable, IActorBufRemoveCD
{
	protected bool OnlyModifyInCdSkill
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 2)
			{
				return m_confInfo.FuncParams.get_Item(2) == 0;
			}
			return true;
		}
	}

	public ActorBufRemoveCD4ActiveSkillBySkillType(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024rkC()
	{
		if (!base._0024rkC())
		{
			return false;
		}
		int num = _0024lkC();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (item._0024XsC() == m_owner._0024jhC() || !item._0024PCA().ContainsForSkillGroup((SkillGroup)_0024fr()))
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024YsC() > 0)
				{
					return true;
				}
			}
			else if (num < 0)
			{
				if (!OnlyModifyInCdSkill)
				{
					return true;
				}
				if (item._0024YsC() > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void _0024ikC()
	{
		if (!this._0024EU())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (item._0024XsC() != m_owner._0024jhC() && item._0024PCA().ContainsForSkillGroup((SkillGroup)_0024fr()) && (_0024lkC() >= 0 || !OnlyModifyInCdSkill || item._0024YsC() > 0))
			{
				item._0024ZsC(_0024lkC());
			}
		}
	}

	public int _0024lkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024fr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

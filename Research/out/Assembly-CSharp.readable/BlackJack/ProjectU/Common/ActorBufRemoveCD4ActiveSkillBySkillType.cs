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

	public ActorBufRemoveCD4ActiveSkillBySkillType(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		if (!base._0024OlC())
		{
			return false;
		}
		int num = _0024IlC();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (item._0024wtC() == m_owner._0024fiC() || !item._0024UCA().ContainsForSkillGroup((SkillGroup)_0024gr()))
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024xtC() > 0)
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
				if (item._0024xtC() > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void _0024FlC()
	{
		if (!this._0024gU())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (item._0024wtC() != m_owner._0024fiC() && item._0024UCA().ContainsForSkillGroup((SkillGroup)_0024gr()) && (_0024IlC() >= 0 || !OnlyModifyInCdSkill || item._0024xtC() > 0))
			{
				item._0024ytC(_0024IlC());
			}
		}
	}

	public int _0024IlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024gr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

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

	public override bool _0024UFC()
	{
		if (!base._0024UFC())
		{
			return false;
		}
		int num = _0024OFC();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (item._0024AoC() == m_owner._0024NCC() || !item._0024sCA().ContainsForSkillGroup((SkillGroup)_0024Fr()))
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024BoC() > 0)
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
				if (item._0024BoC() > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void _0024LFC()
	{
		if (!this._0024fU())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (item._0024AoC() != m_owner._0024NCC() && item._0024sCA().ContainsForSkillGroup((SkillGroup)_0024Fr()) && (_0024OFC() >= 0 || !OnlyModifyInCdSkill || item._0024BoC() > 0))
			{
				item._0024CoC(_0024OFC());
			}
		}
	}

	public int _0024OFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Fr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillBySkillId : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4ActiveSkillBySkillId(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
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
			if (_0024er() == item._0024XsC())
			{
				if (num <= 0)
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
			if (_0024er() == item._0024XsC())
			{
				item._0024ZsC(_0024lkC());
				break;
			}
		}
	}

	public int _0024lkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024er()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillBySkillId : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4ActiveSkillBySkillId(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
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
			if (_0024Er() == item._0024AoC())
			{
				if (num <= 0)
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
			if (_0024Er() == item._0024AoC())
			{
				item._0024CoC(_0024OFC());
				break;
			}
		}
	}

	public int _0024OFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Er()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillBySkillId : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4ActiveSkillBySkillId(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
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
			if (_0024fr() == item._0024wtC())
			{
				if (num <= 0)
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
			if (_0024fr() == item._0024wtC())
			{
				item._0024ytC(_0024IlC());
				break;
			}
		}
	}

	public int _0024IlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024fr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}

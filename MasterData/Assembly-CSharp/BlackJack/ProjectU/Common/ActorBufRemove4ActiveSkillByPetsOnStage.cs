using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufRemove4ActiveSkillByPetsOnStage : ActorBufTriggerable, IActorBufRemoveCD
{
	private int _0024aj;

	private bool _0024Aj;

	public ActorBufRemove4ActiveSkillByPetsOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024KkC()
	{
		_0024Br();
		_0024cr();
	}

	protected override bool _0024jkC()
	{
		if (_0024aj != 0)
		{
			return _0024Aj;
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
			if (_0024Dr() == item._0024XsC())
			{
				item._0024ZsC(_0024lkC());
				break;
			}
		}
	}

	public int _0024lkC()
	{
		return _0024dr() * _0024aj;
	}

	private void _0024Br()
	{
		_0024Aj = false;
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			if (_0024Dr() == item._0024XsC())
			{
				if (item._0024zcA())
				{
					_0024Aj = true;
				}
				break;
			}
		}
	}

	private void _0024cr()
	{
		_0024aj = 0;
		foreach (BattleGrid item in SkillFormHelper._0024ay(_0024El(), m_owner._0024SFC(), m_owner._0024LFC(), _0024Cr()))
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && battleActorChar.MasterID == m_owner._0024AFC())
			{
				_0024aj++;
			}
		}
	}

	private int _0024Cr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024dr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Dr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}

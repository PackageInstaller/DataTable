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

	protected override void _0024oFC()
	{
		_0024cr();
		_0024Cr();
	}

	protected override bool _0024MFC()
	{
		if (_0024aj != 0)
		{
			return _0024Aj;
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
			if (_0024er() == item._0024AoC())
			{
				item._0024CoC(_0024OFC());
				break;
			}
		}
	}

	public int _0024OFC()
	{
		return _0024Dr() * _0024aj;
	}

	private void _0024cr()
	{
		_0024Aj = false;
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (_0024er() == item._0024AoC())
			{
				if (item._0024BCA())
				{
					_0024Aj = true;
				}
				break;
			}
		}
	}

	private void _0024Cr()
	{
		_0024aj = 0;
		foreach (BattleGrid item in SkillFormHelper._0024Ay(_0024El(), m_owner._0024WbC(), m_owner._0024PbC(), _0024dr()))
		{
			BattleActorChar battleActorChar = item._0024jH();
			if (battleActorChar != null && battleActorChar.MasterID == m_owner._0024EbC())
			{
				_0024aj++;
			}
		}
	}

	private int _0024dr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Dr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024er()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}

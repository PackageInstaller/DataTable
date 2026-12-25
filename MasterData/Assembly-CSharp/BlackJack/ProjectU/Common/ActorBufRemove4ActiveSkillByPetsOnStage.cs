using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufRemove4ActiveSkillByPetsOnStage : ActorBufTriggerable, IActorBufRemoveCD
{
	private int _0024Aj;

	private bool _0024bj;

	public ActorBufRemove4ActiveSkillByPetsOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024ilC()
	{
		_0024Cr();
		_0024dr();
	}

	protected override bool _0024GlC()
	{
		if (_0024Aj != 0)
		{
			return _0024bj;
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
			if (_0024Er() == item._0024wtC())
			{
				item._0024ytC(_0024IlC());
				break;
			}
		}
	}

	public int _0024IlC()
	{
		return _0024er() * _0024Aj;
	}

	private void _0024Cr()
	{
		_0024bj = false;
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (_0024Er() == item._0024wtC())
			{
				if (item._0024eCA())
				{
					_0024bj = true;
				}
				break;
			}
		}
	}

	private void _0024dr()
	{
		_0024Aj = 0;
		foreach (BattleGrid item in SkillFormHelper._0024Cy(_0024El(), m_owner._0024oGC(), m_owner._0024hGC(), _0024Dr()))
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && battleActorChar.MasterID == m_owner._0024wgC())
			{
				_0024Aj++;
			}
		}
	}

	private int _0024Dr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024er()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Er()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}

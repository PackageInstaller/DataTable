using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCharCtx : BattleActorCompBase, IBattleActorCompCharCtx, IBattleActorComp, ICommonActorComp
{
	protected ConfigDataCharacterInfo m_confInfo;

	protected int m_level;

	protected int m_star;

	private MoveType? _0024DK;

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public BattleActorCompCharCtx(IBattleActorCharCompOwner _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		m_confInfo = _1;
	}

	public MoveType _0024xOC()
	{
		if (_0024DK.HasValue)
		{
			return _0024DK.Value;
		}
		return m_confInfo.MoveType;
	}

	private void _0024XOC(MoveType? _1)
	{
		_0024DK = _1;
	}

	void IBattleActorCompCharCtx._0024apC(MoveType? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XOC
		this._0024XOC(_1);
	}

	public EthnicType _0024aw()
	{
		return m_confInfo.Ethnic;
	}

	public IEnumerable<CliqueType> _0024Aw()
	{
		return m_confInfo.Clique;
	}

	public ActorGender _0024bw()
	{
		return m_confInfo.Gender;
	}

	public Rarity _0024Bw()
	{
		return OwnerChar._0024SGd()._0024EFC();
	}

	public bool _0024yOC()
	{
		MoveType moveType = _0024xOC();
		if (moveType != MoveType.MoveType_Fly)
		{
			return moveType == MoveType.MoveType_FlyJump;
		}
		return true;
	}

	public bool _0024YOC()
	{
		MoveType moveType = _0024xOC();
		if (moveType != MoveType.MoveType_Walk && moveType != MoveType.MoveType_Jump)
		{
			return moveType == MoveType.MoveType_QingKuang;
		}
		return true;
	}

	public bool _0024zOC()
	{
		return _0024xOC() == MoveType.MoveType_QingKuang;
	}

	public virtual bool _0024ZOC()
	{
		return m_confInfo.IsGiantism;
	}
}

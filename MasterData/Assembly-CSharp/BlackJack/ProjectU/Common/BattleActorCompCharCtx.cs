using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCharCtx : BattleActorCompBase, IBattleActorCompCharCtx, IBattleActorComp, ICommonActorComp
{
	protected ConfigDataCharacterInfo m_confInfo;

	protected int m_level;

	protected int m_star;

	private MoveType? _0024eK;

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public BattleActorCompCharCtx(IBattleActorCharCompOwner p1, ConfigDataCharacterInfo p2)
		: base(p1)
	{
		m_confInfo = p2;
	}

	public MoveType _0024VPC()
	{
		if (_0024eK.HasValue)
		{
			return _0024eK.Value;
		}
		return m_confInfo.MoveType;
	}

	private void _0024wPC(MoveType? p1)
	{
		_0024eK = p1;
	}

	void IBattleActorCompCharCtx._0024YPC(MoveType? p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wPC
		this._0024wPC(p1);
	}

	public EthnicType _0024Bw()
	{
		return m_confInfo.Ethnic;
	}

	public IEnumerable<CliqueType> _0024cw()
	{
		return m_confInfo.Clique;
	}

	public ActorGender _0024Cw()
	{
		return m_confInfo.Gender;
	}

	public Rarity _0024dw()
	{
		return OwnerChar._0024UHd()._0024aGC();
	}

	public bool _0024WPC()
	{
		MoveType moveType = _0024VPC();
		if (moveType != MoveType.MoveType_Fly)
		{
			return moveType == MoveType.MoveType_FlyJump;
		}
		return true;
	}

	public bool _0024xPC()
	{
		MoveType moveType = _0024VPC();
		if (moveType != MoveType.MoveType_Walk && moveType != MoveType.MoveType_Jump)
		{
			return moveType == MoveType.MoveType_QingKuang;
		}
		return true;
	}

	public bool _0024XPC()
	{
		return _0024VPC() == MoveType.MoveType_QingKuang;
	}

	public virtual bool _0024yPC()
	{
		return m_confInfo.IsGiantism;
	}
}

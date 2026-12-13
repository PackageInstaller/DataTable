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

	public MoveType _0024AKC()
	{
		if (_0024DK.HasValue)
		{
			return _0024DK.Value;
		}
		return m_confInfo.MoveType;
	}

	private void _0024bKC(MoveType? _1)
	{
		_0024DK = _1;
	}

	void IBattleActorCompCharCtx._0024DKC(MoveType? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bKC
		this._0024bKC(_1);
	}

	public EthnicType _0024Aw()
	{
		return m_confInfo.Ethnic;
	}

	public IEnumerable<CliqueType> _0024bw()
	{
		return m_confInfo.Clique;
	}

	public ActorGender _0024Bw()
	{
		return m_confInfo.Gender;
	}

	public Rarity _0024cw()
	{
		return OwnerChar._0024Qcd()._0024IbC();
	}

	public bool _0024BKC()
	{
		MoveType moveType = _0024AKC();
		if (moveType != MoveType.MoveType_Fly)
		{
			return moveType == MoveType.MoveType_FlyJump;
		}
		return true;
	}

	public bool _0024cKC()
	{
		MoveType moveType = _0024AKC();
		if (moveType != MoveType.MoveType_Walk && moveType != MoveType.MoveType_Jump)
		{
			return moveType == MoveType.MoveType_QingKuang;
		}
		return true;
	}

	public bool _0024CKC()
	{
		return _0024AKC() == MoveType.MoveType_QingKuang;
	}

	public virtual bool _0024dKC()
	{
		return m_confInfo.IsGiantism;
	}
}

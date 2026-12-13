using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class FakeSkillEnv : ISkillEnv
{
	private readonly IBattleActorEnv _0024gP;

	private readonly BattleActorChar _0024GP;

	private IPropertiesGet _0024hP;

	public FakeSkillEnv(BattleActorChar _1, PropertiesCache _1, bool _1)
	{
		_0024GP = _1;
		_0024gP = ((IBattleActorCompOwner)_0024GP)._0024qsC();
		if (_1)
		{
			_0024hP = _1;
		}
		else
		{
			_0024hP = ((IBattleActorCompOwner)_0024GP)._0024RsC();
		}
	}

	public IBattleActorEnv _0024gQC()
	{
		return _0024gP;
	}

	public bool _0024VTC(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = _0024GP._0024gFC();
		BattleTeamType battleTeamType2 = _1._0024gFC();
		return BattleTeamTypeRelationship._0024HyA(battleTeamType, battleTeamType2);
	}

	public bool _0024wTC(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = _0024GP._0024gFC();
		BattleTeamType battleTeamType2 = _1._0024gFC();
		return !BattleTeamTypeRelationship._0024HyA(battleTeamType, battleTeamType2);
	}

	public bool _0024WTC(BattleActorBase _1)
	{
		return _1._0024aFC() != BattleActorType.Invalid;
	}

	public void _0024xTC(IEnumerator _1)
	{
		_0024gQC()._0024pfd(_1);
	}

	public List<ActorBufBase> _0024XTC(BufFuncType _1)
	{
		return _0024GP._0024RgC(_1);
	}

	public List<ActorBufBase> _0024yTC()
	{
		return _0024GP._0024PgC();
	}

	public ActorSkillBase _0024YTC(int _1)
	{
		return ActorSkillFactory._0024xfA(_1, this);
	}

	public BattleGrid _0024zTC(Grid2D _1)
	{
		return ((IBattleActorCompOwner)_0024GP)._0024qsC()._0024tEd(_1);
	}

	public BattleGrid _0024ZTC(int _1, int _1)
	{
		return ((IBattleActorCompOwner)_0024GP)._0024qsC()._0024jzc(_1, _1);
	}

	public BattleGrid[,] _0024lQC()
	{
		return ((IBattleActorCompOwner)_0024GP)._0024qsC()._0024idd();
	}

	public BattleActorChar _0024auC()
	{
		return _0024GP;
	}

	public BattleActorBase _0024AuC()
	{
		return _0024GP;
	}

	public ListUsePool<BattleGrid> _0024buC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1 = false, bool _1 = false, int _1 = 0)
	{
		return SkillFormHelper._0024by(((IBattleActorCompOwner)_0024GP)._0024qsC(), _1, _1, _1, _1, _1, _1);
	}

	public ListUsePool<BattleGrid> _0024BuC(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		return SkillFormHelper._0024By(((IBattleActorCompOwner)_0024GP)._0024qsC(), _1, _1, _1);
	}

	public void _0024cuC(ActionProcess _1)
	{
		((IBattleActorCompOwner)_0024GP)._0024usC()._0024cuC(_1);
	}

	public void _0024CuC(IEnumerable<ActionProcess> _1)
	{
		((IBattleActorCompOwner)_0024GP)._0024usC()._0024CuC(_1);
	}

	public void _0024duC()
	{
		_0024gP._0024ked();
	}

	public void _0024DuC(LogicEvent _1)
	{
		_0024GP._0024sFC(_1);
	}

	public IPropertiesGet _0024PQC(ActorSkillBase _1)
	{
		return _0024hP;
	}
}

using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class FakeSkillEnv : ISkillEnv
{
	private readonly IBattleActorEnv _0024LP;

	private readonly BattleActorChar _0024mP;

	private IPropertiesGet _0024MP;

	public FakeSkillEnv(BattleActorChar _1, PropertiesCache _1, bool _1)
	{
		_0024mP = _1;
		_0024LP = ((IBattleActorCompOwner)_0024mP)._0024tNC();
		if (_1)
		{
			_0024MP = _1;
		}
		else
		{
			_0024MP = ((IBattleActorCompOwner)_0024mP)._0024UNC();
		}
	}

	public IBattleActorEnv _0024JmC()
	{
		return _0024LP;
	}

	public bool _0024zpC(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = _0024mP._0024kbC();
		BattleTeamType battleTeamType2 = _1._0024kbC();
		return BattleTeamTypeRelationship._0024gyA(battleTeamType, battleTeamType2);
	}

	public bool _0024ZpC(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = _0024mP._0024kbC();
		BattleTeamType battleTeamType2 = _1._0024kbC();
		return !BattleTeamTypeRelationship._0024gyA(battleTeamType, battleTeamType2);
	}

	public bool _0024aPC(BattleActorBase _1)
	{
		return _1._0024ebC() != BattleActorType.Invalid;
	}

	public void _0024APC(IEnumerator _1)
	{
		_0024JmC()._0024nAd(_1);
	}

	public List<ActorBufBase> _0024bPC(BufFuncType _1)
	{
		return _0024mP._0024wBC(_1);
	}

	public List<ActorBufBase> _0024BPC()
	{
		return _0024mP._0024uBC();
	}

	public ActorSkillBase _0024cPC(int _1)
	{
		return ActorSkillFactory._0024zfA(_1, this);
	}

	public BattleGrid _0024CPC(Grid2D _1)
	{
		return ((IBattleActorCompOwner)_0024mP)._0024tNC()._0024rad(_1);
	}

	public BattleGrid _0024dPC(int _1, int _1)
	{
		return ((IBattleActorCompOwner)_0024mP)._0024tNC()._0024nUc(_1, _1);
	}

	public BattleGrid[,] _0024OmC()
	{
		return ((IBattleActorCompOwner)_0024mP)._0024tNC()._0024gYC();
	}

	public BattleActorChar _0024DPC()
	{
		return _0024mP;
	}

	public BattleActorBase _0024ePC()
	{
		return _0024mP;
	}

	public ListUsePool<BattleGrid> _0024EPC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1 = false, bool _1 = false, int _1 = 0)
	{
		return SkillFormHelper._0024By(((IBattleActorCompOwner)_0024mP)._0024tNC(), _1, _1, _1, _1, _1, _1);
	}

	public ListUsePool<BattleGrid> _0024fPC(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		return SkillFormHelper._0024cy(((IBattleActorCompOwner)_0024mP)._0024tNC(), _1, _1, _1);
	}

	public void _0024FPC(ActionProcess _1)
	{
		((IBattleActorCompOwner)_0024mP)._0024xNC()._0024FPC(_1);
	}

	public void _0024gPC(IEnumerable<ActionProcess> _1)
	{
		((IBattleActorCompOwner)_0024mP)._0024xNC()._0024gPC(_1);
	}

	public void _0024GPC()
	{
		_0024LP._0024iZC();
	}

	public void _0024hPC(LogicEvent _1)
	{
		_0024mP._0024wbC(_1);
	}

	public IPropertiesGet _0024tmC(ActorSkillBase _1)
	{
		return _0024MP;
	}
}

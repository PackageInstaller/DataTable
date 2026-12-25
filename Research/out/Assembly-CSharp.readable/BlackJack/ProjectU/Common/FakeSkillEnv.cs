using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class FakeSkillEnv : ISkillEnv
{
	private readonly IBattleActorEnv _0024qP;

	private readonly BattleActorChar _0024QP;

	private IPropertiesGet _0024rP;

	public FakeSkillEnv(BattleActorChar p1, PropertiesCache p2, bool p3)
	{
		_0024QP = p1;
		_0024qP = ((IBattleActorCompOwner)_0024QP)._0024OtC();
		if (p3)
		{
			_0024rP = p2;
		}
		else
		{
			_0024rP = ((IBattleActorCompOwner)_0024QP)._0024qtC();
		}
	}

	public IBattleActorEnv _0024ERC()
	{
		return _0024qP;
	}

	public bool _0024wUC(BattleActorBase p1)
	{
		BattleTeamType p2 = _0024QP._0024BGC();
		BattleTeamType p3 = p1._0024BGC();
		return BattleTeamTypeRelationship._0024BYA(p2, p3);
	}

	public bool _0024WUC(BattleActorBase p1)
	{
		BattleTeamType p2 = _0024QP._0024BGC();
		BattleTeamType p3 = p1._0024BGC();
		return !BattleTeamTypeRelationship._0024BYA(p2, p3);
	}

	public bool _0024xUC(BattleActorBase p1)
	{
		return p1._0024VgC() != BattleActorType.Invalid;
	}

	public void _0024XUC(IEnumerator p1)
	{
		_0024ERC()._0024rgd(p1);
	}

	public List<ActorBufBase> _0024yUC(BufFuncType p1)
	{
		return _0024QP._0024NhC(p1);
	}

	public List<ActorBufBase> _0024YUC()
	{
		return _0024QP._0024LhC();
	}

	public ActorSkillBase _0024zUC(int p1)
	{
		return ActorSkillFactory._0024CFA(p1, this);
	}

	public BattleGrid _0024ZUC(Grid2D p1)
	{
		return ((IBattleActorCompOwner)_0024QP)._0024OtC()._0024vFd(p1);
	}

	public BattleGrid _0024avC(int p1, int p2)
	{
		return ((IBattleActorCompOwner)_0024QP)._0024OtC()._0024eaC(p1, p2);
	}

	public BattleGrid[,] _0024JRC()
	{
		return ((IBattleActorCompOwner)_0024QP)._0024OtC()._0024ked();
	}

	public BattleActorChar _0024AvC()
	{
		return _0024QP;
	}

	public BattleActorBase _0024bvC()
	{
		return _0024QP;
	}

	public ListUsePool<BattleGrid> _0024BvC(BattleGrid p1, SkillFormType p2, BattleDir? p3, bool p4 = false, bool p5 = false, int p6 = 0)
	{
		return SkillFormHelper._0024Dy(((IBattleActorCompOwner)_0024QP)._0024OtC(), p1, p2, p3, p4, p5, p6);
	}

	public ListUsePool<BattleGrid> _0024cvC(BattleGrid p1, SkillFormType p2, BattleDir? p3)
	{
		return SkillFormHelper._0024ey(((IBattleActorCompOwner)_0024QP)._0024OtC(), p1, p2, p3);
	}

	public void _0024CvC(ActionProcess p1)
	{
		((IBattleActorCompOwner)_0024QP)._0024StC()._0024CvC(p1);
	}

	public void _0024dvC(IEnumerable<ActionProcess> p1)
	{
		((IBattleActorCompOwner)_0024QP)._0024StC()._0024dvC(p1);
	}

	public void _0024DvC()
	{
		_0024qP._0024mfd();
	}

	public void _0024evC(LogicEvent p1)
	{
		_0024QP._0024NGC(p1);
	}

	public IPropertiesGet _0024oRC(ActorSkillBase p1)
	{
		return _0024rP;
	}
}

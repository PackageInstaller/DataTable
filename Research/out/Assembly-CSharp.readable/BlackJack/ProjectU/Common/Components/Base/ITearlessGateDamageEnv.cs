using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITearlessGateDamageEnv : IGridEnv<TearlessGateGridInfo>
{
	Random _0024Tpe();

	TearlessGateGridInfo[,] _0024pPe();

	void _0024Ope(TearlessGateResultInfo p1);

	TearlessGateMonster _0024sPe(Grid2D p1);

	TearlessGateGridInfo _0024Bde(Grid2D p1);

	bool _0024VPe(Grid2D p1);

	void _0024qpe(int p1, List<TearlessGateBattleGridInfo> p2);

	void _0024Qpe(int p1, Grid2D p2);

	IPropertiesProvider _0024OPe();

	void _0024JPe(TearlessGateStageType p1);

	IPropertiesCalculaterPool _0024XPe();

	void _0024uPe(List<TearlessGateBattleGridInfo> p1);

	List<Grid2D> _0024SPe();

	List<TearlessGateBattleGridInfo> _0024tPe(SkillFormType p1, Grid2D p2);

	void _0024vPe(List<Grid2D> p1);

	IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024PPe(TearlessGateFacultyFuncType p1);

	TearlessGateOptContext _0024spe();
}

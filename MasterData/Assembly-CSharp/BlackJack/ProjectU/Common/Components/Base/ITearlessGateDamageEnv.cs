using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITearlessGateDamageEnv : IGridEnv<TearlessGateGridInfo>
{
	Random _0024SHe();

	TearlessGateGridInfo[,] _0024oie();

	void _0024NHe(TearlessGateResultInfo _1);

	TearlessGateMonster _0024rie(Grid2D _1);

	TearlessGateGridInfo _0024iWD(Grid2D _1);

	bool _0024Uie(Grid2D _1);

	void _0024pHe(int _1, List<TearlessGateBattleGridInfo> _1);

	void _0024PHe(int _1, Grid2D _1);

	IPropertiesProvider _0024Nie();

	void _0024Iie(TearlessGateStageType _1);

	IPropertiesCalculaterPool _0024Wie();

	void _0024tie(List<TearlessGateBattleGridInfo> _1);

	List<Grid2D> _0024Rie();

	List<TearlessGateBattleGridInfo> _0024sie(SkillFormType _1, Grid2D _1);

	void _0024uie(List<Grid2D> _1);

	IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024Oie(TearlessGateFacultyFuncType _1);

	TearlessGateOptContext _0024rHe();
}

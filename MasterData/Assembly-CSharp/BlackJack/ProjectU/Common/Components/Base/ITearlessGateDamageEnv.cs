using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITearlessGateDamageEnv : IGridEnv<TearlessGateGridInfo>
{
	Random _0024Eoe();

	TearlessGateGridInfo[,] _0024aOe();

	void _0024ZNe(TearlessGateResultInfo _1);

	TearlessGateMonster _0024dOe(Grid2D _1);

	TearlessGateGridInfo _0024ZBe(Grid2D _1);

	bool _0024GOe(Grid2D _1);

	void _0024boe(int _1, List<TearlessGateBattleGridInfo> _1);

	void _0024Boe(int _1, Grid2D _1);

	IPropertiesProvider _0024Zoe();

	void _0024Uoe(TearlessGateStageType _1);

	IPropertiesCalculaterPool _0024IOe();

	void _0024fOe(List<TearlessGateBattleGridInfo> _1);

	List<Grid2D> _0024DOe();

	List<TearlessGateBattleGridInfo> _0024eOe(SkillFormType _1, Grid2D _1);

	void _0024gOe(List<Grid2D> _1);

	IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024AOe(TearlessGateFacultyFuncType _1);

	TearlessGateOptContext _0024doe();
}

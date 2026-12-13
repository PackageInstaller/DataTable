using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTearlessGateEnv
{
	bool _0024xoe(List<int> _1, Grid2D _1);

	int _0024zNe();

	Grid2D _0024coe();

	int _0024Coe();

	IPropertiesCalculaterPool _0024IOe();

	void _0024ZNe(TearlessGateResultInfo _1);

	void _0024Doe(int _1, int _1, int _1 = 1);

	bool _0024eoe();

	TearlessGateOptContext _0024doe();

	Random _0024Eoe();

	bool _0024Xoe(int _1, Grid2D _1);

	int _0024foe();

	TearlessGateGridInfo[,] _0024aOe();

	void _0024Yoe(int _1, int _1, List<Grid2D> _1, Grid2D _1);

	void _0024zoe(int _1, int _1, Grid2D _1, Grid2D _1);

	void _0024yoe(int _1, int _1, List<Grid2D> _1);

	void _0024Foe(Grid2D _1, int _1);

	TearlessGateMonster _0024dOe(Grid2D _1);

	void _0024hOe(Grid2D _1, int _1);

	void _0024HOe(Grid2D _1, int _1);

	TearlessGateGridInfo _0024goe(int _1, List<Grid2D> _1);

	int _0024Goe(TearlessGateStatType _1);

	int _0024hoe(TearlessGateStatType _1, int _1);

	int _0024Hoe(TearlessGateStatType _1, int _1);

	void _0024bpe(string _1, params object[] _1);

	void _0024Bpe(string _1, params object[] _1);

	void _0024voe(int _1);

	Fix64 _0024iOe(PropertiesId _1);

	int _0024cOe(int _1);

	int _0024COe();
}

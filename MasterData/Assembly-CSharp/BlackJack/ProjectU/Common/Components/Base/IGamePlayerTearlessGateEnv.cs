using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTearlessGateEnv
{
	bool _0024lie(List<int> _1, Grid2D _1);

	int _0024nHe();

	Grid2D _0024qHe();

	int _0024QHe();

	IPropertiesCalculaterPool _0024Wie();

	void _0024NHe(TearlessGateResultInfo _1);

	void _0024RHe(int _1, int _1, int _1 = 1);

	bool _0024sHe();

	TearlessGateOptContext _0024rHe();

	Random _0024SHe();

	bool _0024Lie(int _1, Grid2D _1);

	int _0024tHe();

	TearlessGateGridInfo[,] _0024oie();

	void _0024Mie(int _1, int _1, List<Grid2D> _1, Grid2D _1);

	void _0024nie(int _1, int _1, Grid2D _1, Grid2D _1);

	void _0024mie(int _1, int _1, List<Grid2D> _1);

	void _0024THe(Grid2D _1, int _1);

	TearlessGateMonster _0024rie(Grid2D _1);

	void _0024vie(Grid2D _1, int _1);

	void _0024Vie(Grid2D _1, int _1);

	TearlessGateGridInfo _0024uHe(int _1, List<Grid2D> _1);

	int _0024UHe(TearlessGateStatType _1);

	int _0024vHe(TearlessGateStatType _1, int _1);

	int _0024VHe(TearlessGateStatType _1, int _1);

	void _0024pIe(string _1, params object[] _1);

	void _0024PIe(string _1, params object[] _1);

	void _0024jie(int _1);

	Fix64 _0024wie(PropertiesId _1);

	int _0024qie(int _1);

	int _0024Qie();
}

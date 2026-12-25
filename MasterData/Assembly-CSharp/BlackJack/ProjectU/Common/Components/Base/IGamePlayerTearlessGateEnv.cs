using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTearlessGateEnv
{
	bool _0024mPe(List<int> p1, Grid2D p2);

	int _0024ope();

	Grid2D _0024rpe();

	int _0024Rpe();

	IPropertiesCalculaterPool _0024XPe();

	void _0024Ope(TearlessGateResultInfo p1);

	void _0024Spe(int p1, int p2, int p3 = 1);

	bool _0024tpe();

	TearlessGateOptContext _0024spe();

	Random _0024Tpe();

	bool _0024MPe(int p1, Grid2D p2);

	int _0024upe();

	TearlessGateGridInfo[,] _0024pPe();

	void _0024NPe(int p1, int p2, List<Grid2D> p3, Grid2D p4);

	void _0024oPe(int p1, int p2, Grid2D p3, Grid2D p4);

	void _0024nPe(int p1, int p2, List<Grid2D> p3);

	void _0024Upe(Grid2D p1, int p2);

	TearlessGateMonster _0024sPe(Grid2D p1);

	void _0024wPe(Grid2D p1, int p2);

	void _0024WPe(Grid2D p1, int p2);

	TearlessGateGridInfo _0024vpe(int p1, List<Grid2D> p2);

	int _0024Vpe(TearlessGateStatType p1);

	int _0024wpe(TearlessGateStatType p1, int p2);

	int _0024Wpe(TearlessGateStatType p1, int p2);

	void _0024qqe(string p1, params object[] p2);

	void _0024Qqe(string p1, params object[] p2);

	void _0024kPe(int p1);

	Fix64 _0024xPe(PropertiesId p1);

	int _0024rPe(int p1);

	int _0024RPe();
}

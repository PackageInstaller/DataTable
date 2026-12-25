using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class SkillFormHelper
{
	private static readonly List<GridOffset> _0024OL = new List<GridOffset>();

	private static readonly List<GridOffset> _0024pL = _0024Gy(0, 1);

	private static readonly List<GridOffset> _0024PL = _0024Gy(0, 2);

	private static readonly List<GridOffset> _0024qL = _0024Gy(2, 2);

	private static readonly List<GridOffset> _0024QL = _0024Gy(2, 3);

	private static readonly List<GridOffset> _0024rL = _0024Gy(2, 4);

	private static readonly List<GridOffset> _0024RL = _0024Gy(2, 5);

	private static readonly List<GridOffset> _0024sL = _0024Gy(2, 6);

	private static readonly List<GridOffset> _0024SL = _0024Gy(2, 7);

	private static readonly List<GridOffset> _0024tL = _0024Gy(2, 8);

	private static readonly List<GridOffset> _0024TL = _0024Gy(2, 9);

	private static readonly List<GridOffset> _0024uL = _0024Gy(0, 3);

	private static readonly List<GridOffset> _0024UL = _0024Gy(3, 4);

	private static readonly List<GridOffset> _0024vL = _0024Gy(3, 5);

	private static readonly List<GridOffset> _0024VL = _0024Gy(3, 6);

	private static readonly List<GridOffset> _0024wL = _0024Gy(0, 4);

	private static readonly List<GridOffset> _0024WL = _0024Gy(0, 5);

	private static readonly List<GridOffset> _0024xL = _0024Gy(0, 6);

	private static readonly List<GridOffset> _0024XL = _0024Gy(0, 7);

	private static readonly List<GridOffset> _0024yL = _0024Gy(0, 8);

	private static readonly List<GridOffset> _0024YL = _0024Gy(0, 9);

	private static readonly List<GridOffset> _0024zL = _0024Gy(1, 1);

	private static readonly List<GridOffset> _0024ZL = _0024Gy(1, 2);

	private static readonly List<GridOffset> _0024am = _0024Gy(1, 3);

	private static readonly List<GridOffset> _0024Am = _0024Gy(1, 4);

	private static readonly List<GridOffset> _0024bm = _0024Gy(1, 5);

	private static readonly List<GridOffset> _0024Bm = _0024Gy(1, 6);

	private static readonly List<GridOffset> _0024cm = _0024Gy(1, 7);

	private static readonly List<GridOffset> _0024Cm = _0024Gy(0, GridOffset.WidthMax);

	private static readonly List<GridOffset> _0024dm = _0024Fy(1);

	private static readonly List<GridOffset> _0024Dm = _0024Fy(2);

	private static readonly List<GridOffset> _0024em = _0024Fy(3);

	private static readonly List<GridOffset> _0024Em = _0024Fy(4);

	private static readonly List<GridOffset> _0024fm = _0024Fy(5);

	private static readonly List<GridOffset> _0024Fm = _0024Fy(6);

	private static readonly List<GridOffset> _0024gm = _0024Fy(7);

	private static readonly List<GridOffset> _0024Gm = _0024Fy(8);

	private static readonly List<GridOffset> _0024hm = _0024Fy(9);

	private static readonly List<GridOffset> _0024Hm = _0024gy(1, 1);

	private static readonly List<GridOffset> _0024im = _0024gy(1, 2);

	private static readonly List<GridOffset> _0024Im = _0024gy(2, 2);

	private static readonly List<GridOffset> _0024jm = _0024gy(2, 3);

	private static readonly List<GridOffset> _0024Jm = _0024gy(2, 4);

	private static readonly List<GridOffset> _0024km = _0024gy(2, 5);

	private static readonly List<GridOffset> _0024Km = _0024gy(2, 6);

	private static readonly List<GridOffset> _0024lm = _0024gy(2, 7);

	private static readonly List<GridOffset> _0024Lm = _0024gy(2, 8);

	private static readonly List<GridOffset> _0024mm = _0024gy(2, 9);

	private static readonly List<GridOffset> _0024Mm = _0024Iy(1);

	private static readonly List<GridOffset> _0024nm = _0024Iy(2);

	private static readonly List<GridOffset> _0024Nm = _0024Iy(3);

	private static readonly List<GridOffset> _0024om = _0024Iy(4);

	private static readonly List<GridOffset> _0024Om = _0024Iy(5);

	private static readonly List<GridOffset> _0024pm = _0024jy(1);

	private static readonly List<GridOffset> _0024Pm = _0024jy(2);

	private static readonly List<GridOffset> _0024qm = _0024jy(3);

	private static readonly List<GridOffset> _0024Qm = _0024jy(4);

	private static readonly List<GridOffset> _0024rm = _0024jy(5);

	private static readonly List<GridOffset> _0024Rm = _0024jy(6);

	private static readonly List<GridOffset> _0024sm = _0024jy(7);

	private static readonly List<GridOffset> _0024Sm = _0024jy(8);

	private static readonly List<GridOffset> _0024tm = _0024jy(9);

	private static readonly List<GridOffset>[] _0024Tm = _0024Jy(1);

	private static readonly List<GridOffset>[] _0024um = _0024Jy(2);

	private static readonly List<GridOffset>[] _0024Um = _0024Jy(3);

	private static readonly List<GridOffset>[] _0024vm = _0024Jy(4);

	private static readonly List<GridOffset>[] _0024Vm = _0024Jy(5);

	private static readonly List<GridOffset>[] _0024wm = _0024Jy(6);

	private static readonly List<GridOffset>[] _0024Wm = _0024Jy(7);

	private static readonly List<GridOffset>[] _0024xm = _0024Jy(8);

	private static readonly List<GridOffset>[] _0024Xm = _0024Jy(9);

	private static readonly List<GridOffset>[] _0024ym = _0024py(1);

	private static readonly List<GridOffset>[] _0024Ym = _0024py(2);

	private static readonly List<GridOffset>[] _0024zm = _0024py(3);

	private static readonly List<GridOffset>[] _0024Zm = _0024py(4);

	private static readonly List<GridOffset>[] _0024aM = _0024py(5);

	private static readonly List<GridOffset>[] _0024AM = _0024py(6);

	private static readonly List<GridOffset>[] _0024bM = _0024py(7);

	private static readonly List<GridOffset>[] _0024BM = _0024py(8);

	private static readonly List<GridOffset>[] _0024cM = _0024py(9);

	private static readonly List<GridOffset>[] _0024FO = _0024ly(1, 3);

	private static readonly List<GridOffset>[] _0024CM = _0024ly(2, 3);

	private static readonly List<GridOffset>[] _0024dM = _0024ly(3, 3);

	private static readonly List<GridOffset>[] _0024DM = _0024ly(4, 3);

	private static readonly List<GridOffset>[] _0024eM = _0024ly(4, 5);

	private static readonly List<GridOffset>[] _0024EM = _0024ly(6, 3);

	private static readonly List<GridOffset>[] _0024fM = _0024ly(7, 3);

	private static readonly List<GridOffset>[] _0024FM = _0024ly(8, 3);

	private static readonly List<GridOffset>[] _0024gM = _0024ly(8, 5);

	private static readonly List<GridOffset>[] _0024GM = _0024ly(2, 5);

	private static readonly List<GridOffset>[] _0024hM = _0024ly(3, 5);

	private static readonly List<GridOffset>[] _0024HM = _0024ly(5, 3);

	private static readonly List<GridOffset>[] _0024iM = _0024ly(4, 19);

	private static readonly List<GridOffset>[] _0024IM = _0024ly(16, 3);

	private static readonly List<GridOffset>[] _0024jM = _0024ly(15, 33);

	private static readonly List<GridOffset>[] _0024JM = _0024ly(5, 5);

	private static readonly List<GridOffset>[] _0024kM = _0024ly(7, 7);

	private static readonly List<GridOffset>[] _0024KM = _0024Ly(4, 3, 2);

	private static readonly List<GridOffset>[] _0024lM = _0024Ly(5, 3, 2);

	private static readonly List<GridOffset>[] _0024LM = _0024Ly(6, 3, 2);

	private static readonly List<GridOffset>[] _0024mM = _0024Ly(7, 3, 2);

	private static readonly List<GridOffset>[] _0024MM = _0024my(5, 3, 1);

	private static readonly List<GridOffset>[] _0024nM = _0024my(6, 3, 1);

	private static readonly List<GridOffset>[] _0024NM = _0024my(7, 3, 1);

	private static readonly List<GridOffset>[] _0024oM = _0024my(4, 3, 1);

	private static readonly List<GridOffset> _0024OM = _0024Qy(1, 1, 1);

	private static readonly List<GridOffset> _0024pM = _0024Qy(1, 1, 2);

	private static readonly List<GridOffset> _0024PM = _0024Qy(1, 1, 3);

	private static readonly List<GridOffset> _0024qM = _0024Hy(5, 3);

	private static readonly List<GridOffset> _0024QM = _0024iy();

	private static readonly List<GridOffset> _0024rM = _0024ry(7, 5);

	private static readonly List<GridOffset> _0024RM = _0024Ry(7, 5);

	private static readonly List<GridOffset> _0024sM = _0024ry(33, 15);

	private static readonly List<GridOffset> _0024SM = _0024Ry(33, 15);

	private static readonly List<GridOffset> _0024tM = _0024ry(1, 1);

	private static readonly List<GridOffset> _0024TM = _0024Ry(1, 1);

	private static readonly List<GridOffset>[] _0024uM = _0024ty(1, 1);

	private static readonly List<GridOffset> _0024UM = _0024Ky(2);

	private static readonly List<GridOffset> _0024vM = _0024Ky(3);

	private static readonly List<GridOffset>[] _0024VM = _0024Ty(1, 3);

	private static readonly List<GridOffset>[] _0024wM = _0024Ty(2, 3);

	private static readonly List<GridOffset>[] _0024WM = _0024Ty(3, 3);

	private static readonly List<GridOffset>[] _0024xM = _0024Ty(4, 3);

	private static readonly List<GridOffset>[] _0024XM = _0024Ty(5, 3);

	private static readonly List<GridOffset>[] _0024yM = _0024Ty(6, 3);

	private static readonly List<GridOffset> _0024YM = _0024Wy();

	private static readonly List<GridOffset>[] _0024zM = _0024vy(1, 1);

	private static readonly List<GridOffset>[] _0024ZM = _0024vy(1, 3);

	private static readonly List<GridOffset>[] _0024an = _0024vy(1, 5);

	private static readonly List<GridOffset>[] _0024An = _0024vy(1, 7);

	private static readonly List<GridOffset>[] _0024bn = _0024vy(1, 9);

	private static readonly List<GridOffset>[] _0024Bn = _0024vy(3, 1);

	private static readonly List<GridOffset>[] _0024cn = _0024vy(5, 1);

	private static readonly List<GridOffset>[] _0024Cn = _0024vy(7, 1);

	private static readonly List<GridOffset>[] _0024dn = _0024vy(9, 1);

	private static readonly List<GridOffset>[] _0024Dn = _0024wy(1);

	private static readonly List<GridOffset>[] _0024en = _0024wy(2);

	private static readonly List<GridOffset>[] _0024En = _0024wy(3);

	private static readonly List<GridOffset>[] _0024fn = _0024wy(4);

	private static readonly List<GridOffset>[] _0024Fn = _0024wy(5);

	private static readonly List<GridOffset>[] _0024gn = _0024wy(6);

	private static readonly List<GridOffset>[] _0024Gn = _0024wy(7);

	private static readonly List<GridOffset>[] _0024hn = _0024wy(8);

	private static readonly List<GridOffset>[] _0024Hn = _0024wy(9);

	private static readonly List<GridOffset>[] _0024in = _0024wy(10);

	private static readonly List<GridOffset>[] _0024In = _0024wy(11);

	private static readonly List<GridOffset>[] _0024jn = _0024wy(12);

	private static readonly List<GridOffset>[] _0024Jn = _0024Xy(10);

	private static readonly List<GridOffset>[] _0024kn = _0024ny(1, 3);

	private static readonly List<GridOffset>[] _0024Kn = _0024ny(2, 3);

	private static readonly List<GridOffset>[] _0024ln = _0024ny(3, 3);

	private static readonly List<GridOffset>[] _0024Ln = _0024ny(4, 3);

	private static readonly List<GridOffset>[] _0024mn = _0024ny(5, 3);

	private static readonly List<GridOffset>[] _0024Mn = _0024ny(6, 3);

	private static readonly List<GridOffset>[] _0024nn = _0024ny(7, 3);

	private static readonly List<GridOffset>[] _0024Onb = _0024ny(1, 5);

	private static readonly List<GridOffset>[] _0024pnb = _0024ny(2, 5);

	private static readonly List<GridOffset>[] _0024Pnb = _0024ny(3, 5);

	private static readonly List<GridOffset>[] _0024Crb = _0024ny(4, 5);

	private static readonly List<GridOffset>[] _0024drb = _0024ny(5, 5);

	private static readonly List<GridOffset>[] _0024Drb = _0024ny(6, 5);

	private static readonly List<GridOffset>[] _0024AUb = _0024ny(7, 5);

	public static IEnumerable<BattleGrid> _0024Cy(IBattleActorEnv p1, BattleGrid p2, BattleDir? p3, int p4, bool p5 = false)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p4);
		if (configDataBufRangeToForm != null)
		{
			return _0024dy(p1, p2, p3, configDataBufRangeToForm.FormType, p5);
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	public static IEnumerable<BattleGrid> _0024dy(IBattleActorEnv p1, BattleGrid p2, BattleDir? p3, SkillFormType p4, bool p5 = false)
	{
		if (p4 == SkillFormType.SkillFormType_All)
		{
			return p1._0024EaC();
		}
		ListUsePool<BattleGrid> listUsePool = _0024Dy(p1, p2, p4, p3, p5);
		List<BattleGrid> list = new List<BattleGrid>(listUsePool.Count);
		list.AddRange(listUsePool);
		listUsePool._0024if();
		return list;
	}

	public static ListUsePool<T> _0024Dy<T>(IGridEnv<T> p1, T p2, SkillFormType p3, BattleDir? p4 = null, bool p5 = false, bool p6 = false, int p7 = 0) where T : IGrid
	{
		ListUsePool<T> listUsePool = null;
		switch (p3)
		{
		case SkillFormType.SkillFormType_Rhombus1:
		case SkillFormType.SkillFormType_Rhombus2:
		case SkillFormType.SkillFormType_Rhombus3:
		case SkillFormType.SkillFormType_Rhombus4:
		case SkillFormType.SkillFormType_Rhombus5:
		case SkillFormType.SkillFormType_Rhombus6:
		case SkillFormType.SkillFormType_Rhombus7:
		case SkillFormType.SkillFormType_Rhombus8:
		case SkillFormType.SkillFormType_Rhombus9:
		case SkillFormType.SkillFormType_Rhombus2to2:
		case SkillFormType.SkillFormType_Rhombus2to3:
		case SkillFormType.SkillFormType_Rhombus2to4:
		case SkillFormType.SkillFormType_Rhombus2to5:
		case SkillFormType.SkillFormType_Rhombus2to6:
		case SkillFormType.SkillFormType_Cross1:
		case SkillFormType.SkillFormType_Cross2:
		case SkillFormType.SkillFormType_Cross3:
		case SkillFormType.SkillFormType_Cross4:
		case SkillFormType.SkillFormType_Cross5:
		case SkillFormType.SkillFormType_Cross6:
		case SkillFormType.SkillFormType_Cross7:
		case SkillFormType.SkillFormType_Cross8:
		case SkillFormType.SkillFormType_Cross9:
		case SkillFormType.SkillFormType_Cross2to3:
		case SkillFormType.SkillFormType_Cross2to4:
		case SkillFormType.SkillFormType_Cross2to5:
		case SkillFormType.SkillFormType_Cross2to6:
		case SkillFormType.SkillFormType_Cross3to4:
		case SkillFormType.SkillFormType_Cross3to5:
		case SkillFormType.SkillFormType_Cross3to6:
		case SkillFormType.SkillFormType_Square1:
		case SkillFormType.SkillFormType_Square2:
		case SkillFormType.SkillFormType_Square3:
		case SkillFormType.SkillFormType_Square4:
		case SkillFormType.SkillFormType_Square5:
		case SkillFormType.SkillFormType_Line3:
		case SkillFormType.SkillFormType_Line4:
		case SkillFormType.SkillFormType_Line5:
		case SkillFormType.SkillFormType_Line6:
		case SkillFormType.SkillFormType_Line7:
		case SkillFormType.SkillFormType_Line8:
		case SkillFormType.SkillFormType_Line9:
		case SkillFormType.SkillFormType_Line2by3:
		case SkillFormType.SkillFormType_Line2by5:
		case SkillFormType.SkillFormType_Line3by5:
		case SkillFormType.SkillFormType_Line4by5:
		case SkillFormType.SkillFormType_Line3by3:
		case SkillFormType.SkillFormType_Line4by3:
		case SkillFormType.SkillFormType_Line5by3:
		case SkillFormType.SkillFormType_Line6by3:
		case SkillFormType.SkillFormType_Line7by3:
		case SkillFormType.SkillFormType_Line4by19:
		case SkillFormType.SkillFormType_Dir:
		case SkillFormType.SkillFormType_GiantRange31:
		case SkillFormType.SkillFormType_GiantRange32:
		case SkillFormType.SkillFormType_GiantRange33:
		case SkillFormType.SkillFormType_Rhombus1to2:
		case SkillFormType.SkillFormType_Cross5by3:
		case SkillFormType.SkillFormType_Line16by3:
		case SkillFormType.SkillFormType_Rhombus2to7:
		case SkillFormType.SkillFormType_Line5by3NoLine1by3:
		case SkillFormType.SkillFormType_BothSidesX7by5:
		case SkillFormType.SkillFormType_BothSidesY7by5:
		case SkillFormType.SkillFormType_Line15by33:
		case SkillFormType.SkillFormType_BothSidesX33by15:
		case SkillFormType.SkillFormType_BothSidesY33by15:
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare2:
		case SkillFormType.SkillFormType_Line6by3NoLine1by3:
		case SkillFormType.SkillFormType_Line7by3NoLine1by3:
		case SkillFormType.SkillFormType_Line8by3:
		case SkillFormType.SkillFormType_BothSidesX1by1:
		case SkillFormType.SkillFormType_BothSidesY1by1:
		case SkillFormType.SkillFormType_BothSides1by1:
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
		case SkillFormType.SkillFormType_CrossMax:
		case SkillFormType.SkillFormType_Line5by3NoLine5by1:
		case SkillFormType.SkillFormType_Line6by3NoLine6by1:
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
		case SkillFormType.SkillFormType_Line4by3NoLine4by1:
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
		case SkillFormType.SkillFormType_Line4by3NoLine1by3:
		case SkillFormType.SkillFormType_Cross2to2:
		case SkillFormType.SkillFormType_Line8by5:
		case SkillFormType.SkillFormType_Line7by3NoLine7by1:
		case SkillFormType.SkillFormType_Rhombus2to8:
		case SkillFormType.SkillFormType_Rhombus2to9:
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare3:
		case SkillFormType.SkillFormType_DirBothSides1by3:
		case SkillFormType.SkillFormType_DirBothSides2by3:
		case SkillFormType.SkillFormType_DirBothSides3by3:
		case SkillFormType.SkillFormType_DirBothSides4by3:
		case SkillFormType.SkillFormType_DirBothSides5by3:
		case SkillFormType.SkillFormType_DirBothSides6by3:
		case SkillFormType.SkillFormType_SevenStar:
		case SkillFormType.SkillFormType_Line1:
		case SkillFormType.SkillFormType_Rhombus1to1:
		case SkillFormType.SkillFormType_Line5by5:
		case SkillFormType.SkillFormType_Line1by3Include:
		case SkillFormType.SkillFormType_Line2by3Include:
		case SkillFormType.SkillFormType_Line3by3Include:
		case SkillFormType.SkillFormType_Line4by3Include:
		case SkillFormType.SkillFormType_Line5by3Include:
		case SkillFormType.SkillFormType_Line6by3Include:
		case SkillFormType.SkillFormType_Line7by3Include:
		case SkillFormType.SkillFormType_Vertical1:
		case SkillFormType.SkillFormType_Vertical3:
		case SkillFormType.SkillFormType_Vertical5:
		case SkillFormType.SkillFormType_Vertical7:
		case SkillFormType.SkillFormType_Vertical9:
		case SkillFormType.SkillFormType_Parallel1:
		case SkillFormType.SkillFormType_Parallel3:
		case SkillFormType.SkillFormType_Parallel5:
		case SkillFormType.SkillFormType_Parallel7:
		case SkillFormType.SkillFormType_Parallel9:
		case SkillFormType.SkillFormType_FanShaped1:
		case SkillFormType.SkillFormType_FanShaped2:
		case SkillFormType.SkillFormType_FanShaped3:
		case SkillFormType.SkillFormType_FanShaped4:
		case SkillFormType.SkillFormType_FanShaped5:
		case SkillFormType.SkillFormType_FanShaped6:
		case SkillFormType.SkillFormType_Cross1to1:
		case SkillFormType.SkillFormType_Cross1to2:
		case SkillFormType.SkillFormType_Cross1to3:
		case SkillFormType.SkillFormType_Cross1to4:
		case SkillFormType.SkillFormType_Cross1to5:
		case SkillFormType.SkillFormType_Cross1to6:
		case SkillFormType.SkillFormType_Cross1to7:
		case SkillFormType.SkillFormType_Line7by7:
		case SkillFormType.SkillFormType_Cross2to7:
		case SkillFormType.SkillFormType_Cross2to8:
		case SkillFormType.SkillFormType_Cross2to9:
		case SkillFormType.SkillFormType_Line2:
		case SkillFormType.SkillFormType_FanShaped7:
		case SkillFormType.SkillFormType_FanShaped8:
		case SkillFormType.SkillFormType_FanShaped9:
		case SkillFormType.SkillFormType_FanShaped10:
		case SkillFormType.SkillFormType_FanShaped11:
		case SkillFormType.SkillFormType_FanShaped12:
		case SkillFormType.SkillFormType_Diagonal1:
		case SkillFormType.SkillFormType_Diagonal2:
		case SkillFormType.SkillFormType_Diagonal3:
		case SkillFormType.SkillFormType_Diagonal4:
		case SkillFormType.SkillFormType_Diagonal5:
		case SkillFormType.SkillFormType_Trident1:
		case SkillFormType.SkillFormType_Trident2:
		case SkillFormType.SkillFormType_Trident3:
		case SkillFormType.SkillFormType_Trident4:
		case SkillFormType.SkillFormType_Trident5:
		case SkillFormType.SkillFormType_Trident6:
		case SkillFormType.SkillFormType_Trident7:
		case SkillFormType.SkillFormType_Trident8:
		case SkillFormType.SkillFormType_Trident9:
		case SkillFormType.SkillFormType_Diagonal6:
		case SkillFormType.SkillFormType_Diagonal7:
		case SkillFormType.SkillFormType_Diagonal8:
		case SkillFormType.SkillFormType_Diagonal9:
		case SkillFormType.SkillFormType_Line1by5Include:
		case SkillFormType.SkillFormType_Line2by5Include:
		case SkillFormType.SkillFormType_Line3by5Include:
		case SkillFormType.SkillFormType_Line4by5Include:
		case SkillFormType.SkillFormType_Line5by5Include:
		case SkillFormType.SkillFormType_Line6by5Include:
		case SkillFormType.SkillFormType_Line7by5Include:
		case SkillFormType.SkillFormType_Line1by3ExtraLogicLine1by1:
		case SkillFormType.SkillFormType_Line2by3ExtraLogicLine2by1:
		case SkillFormType.SkillFormType_Line6by3ExtraLogicLine6by1:
		case SkillFormType.SkillFormType_Line7by3ExtraLogicLine7by1:
		{
			List<GridOffset> list = _0024Ey(p3, p4, p5, p6, p7);
			if (list.Count == 0)
			{
				listUsePool = p1._0024faC()._0024Jf(1);
				listUsePool.Add(p2);
				break;
			}
			listUsePool = p1._0024faC()._0024Jf(list.Count);
			int num = p2._0024PfC();
			int num2 = p2._0024qfC();
			foreach (GridOffset item in list)
			{
				T val = p1._0024eaC(num + item.X, num2 + item.Y);
				if (val != null)
				{
					listUsePool.Add(val);
				}
			}
			break;
		}
		case SkillFormType.SkillFormType_All:
			listUsePool = p1._0024faC()._0024Jf(p1._0024EaC().Count());
			listUsePool.AddRange(p1._0024EaC());
			break;
		case SkillFormType.SkillFormType_SingleGridOrSelf:
		case SkillFormType.SkillFormType_SpecifiedTarget:
		case SkillFormType.SkillFormType_Rhombus0:
			listUsePool = p1._0024faC()._0024Jf(1);
			listUsePool.Add(p2);
			break;
		default:
			throw new ArgumentOutOfRangeException("formType", p3, null);
		case SkillFormType.SkillFormType_None:
			break;
		}
		return listUsePool;
	}

	public static ListUsePool<BattleGrid> _0024ey(IBattleActorEnv p1, BattleGrid p2, SkillFormType p3, BattleDir? p4)
	{
		ListUsePool<BattleGrid> listUsePool = null;
		switch (p3)
		{
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
		case SkillFormType.SkillFormType_Line1by3ExtraLogicLine1by1:
		case SkillFormType.SkillFormType_Line2by3ExtraLogicLine2by1:
		case SkillFormType.SkillFormType_Line6by3ExtraLogicLine6by1:
		case SkillFormType.SkillFormType_Line7by3ExtraLogicLine7by1:
		{
			List<GridOffset> list = _0024fy(p3, p4);
			listUsePool = p1._0024pfd()._0024Jf(list.Count);
			int x = p2._0024DH().m_x;
			int y = p2._0024DH().m_y;
			foreach (GridOffset item in list)
			{
				BattleGrid battleGrid = p1._0024eaC(x + item.X, y + item.Y);
				if (battleGrid != null)
				{
					listUsePool.Add(battleGrid);
				}
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("formType", p3, null);
		case SkillFormType.SkillFormType_None:
		case SkillFormType.SkillFormType_Rhombus1:
		case SkillFormType.SkillFormType_Rhombus2:
		case SkillFormType.SkillFormType_Rhombus3:
		case SkillFormType.SkillFormType_Rhombus4:
		case SkillFormType.SkillFormType_Rhombus5:
		case SkillFormType.SkillFormType_Rhombus6:
		case SkillFormType.SkillFormType_Rhombus7:
		case SkillFormType.SkillFormType_Rhombus8:
		case SkillFormType.SkillFormType_Rhombus9:
		case SkillFormType.SkillFormType_Rhombus2to2:
		case SkillFormType.SkillFormType_Rhombus2to3:
		case SkillFormType.SkillFormType_Rhombus2to4:
		case SkillFormType.SkillFormType_Rhombus2to5:
		case SkillFormType.SkillFormType_Rhombus2to6:
		case SkillFormType.SkillFormType_Cross1:
		case SkillFormType.SkillFormType_Cross2:
		case SkillFormType.SkillFormType_Cross3:
		case SkillFormType.SkillFormType_Cross4:
		case SkillFormType.SkillFormType_Cross5:
		case SkillFormType.SkillFormType_Cross6:
		case SkillFormType.SkillFormType_Cross7:
		case SkillFormType.SkillFormType_Cross8:
		case SkillFormType.SkillFormType_Cross9:
		case SkillFormType.SkillFormType_Cross2to3:
		case SkillFormType.SkillFormType_Cross2to4:
		case SkillFormType.SkillFormType_Cross2to5:
		case SkillFormType.SkillFormType_Cross2to6:
		case SkillFormType.SkillFormType_Cross3to4:
		case SkillFormType.SkillFormType_Cross3to5:
		case SkillFormType.SkillFormType_Cross3to6:
		case SkillFormType.SkillFormType_Square1:
		case SkillFormType.SkillFormType_Square2:
		case SkillFormType.SkillFormType_Square3:
		case SkillFormType.SkillFormType_Square4:
		case SkillFormType.SkillFormType_Square5:
		case SkillFormType.SkillFormType_Line3:
		case SkillFormType.SkillFormType_Line4:
		case SkillFormType.SkillFormType_Line5:
		case SkillFormType.SkillFormType_Line6:
		case SkillFormType.SkillFormType_Line7:
		case SkillFormType.SkillFormType_Line8:
		case SkillFormType.SkillFormType_Line9:
		case SkillFormType.SkillFormType_Line2by3:
		case SkillFormType.SkillFormType_Line2by5:
		case SkillFormType.SkillFormType_Line3by5:
		case SkillFormType.SkillFormType_Line4by5:
		case SkillFormType.SkillFormType_Line3by3:
		case SkillFormType.SkillFormType_Line4by3:
		case SkillFormType.SkillFormType_Line5by3:
		case SkillFormType.SkillFormType_Line6by3:
		case SkillFormType.SkillFormType_Line7by3:
		case SkillFormType.SkillFormType_Line4by19:
		case SkillFormType.SkillFormType_SingleGridOrSelf:
		case SkillFormType.SkillFormType_SpecifiedTarget:
		case SkillFormType.SkillFormType_Dir:
		case SkillFormType.SkillFormType_All:
		case SkillFormType.SkillFormType_GiantRange31:
		case SkillFormType.SkillFormType_GiantRange32:
		case SkillFormType.SkillFormType_GiantRange33:
		case SkillFormType.SkillFormType_Rhombus1to2:
		case SkillFormType.SkillFormType_Cross5by3:
		case SkillFormType.SkillFormType_Line16by3:
		case SkillFormType.SkillFormType_Rhombus2to7:
		case SkillFormType.SkillFormType_Line5by3NoLine1by3:
		case SkillFormType.SkillFormType_BothSidesX7by5:
		case SkillFormType.SkillFormType_BothSidesY7by5:
		case SkillFormType.SkillFormType_Line15by33:
		case SkillFormType.SkillFormType_BothSidesX33by15:
		case SkillFormType.SkillFormType_BothSidesY33by15:
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare2:
		case SkillFormType.SkillFormType_Line6by3NoLine1by3:
		case SkillFormType.SkillFormType_Line7by3NoLine1by3:
		case SkillFormType.SkillFormType_Line8by3:
		case SkillFormType.SkillFormType_BothSidesX1by1:
		case SkillFormType.SkillFormType_BothSidesY1by1:
		case SkillFormType.SkillFormType_BothSides1by1:
		case SkillFormType.SkillFormType_CrossMax:
		case SkillFormType.SkillFormType_Line5by3NoLine5by1:
		case SkillFormType.SkillFormType_Line6by3NoLine6by1:
		case SkillFormType.SkillFormType_Line4by3NoLine4by1:
		case SkillFormType.SkillFormType_Line4by3NoLine1by3:
		case SkillFormType.SkillFormType_Cross2to2:
		case SkillFormType.SkillFormType_Line8by5:
		case SkillFormType.SkillFormType_Line7by3NoLine7by1:
		case SkillFormType.SkillFormType_Rhombus2to8:
		case SkillFormType.SkillFormType_Rhombus2to9:
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare3:
		case SkillFormType.SkillFormType_DirBothSides1by3:
		case SkillFormType.SkillFormType_DirBothSides2by3:
		case SkillFormType.SkillFormType_DirBothSides3by3:
		case SkillFormType.SkillFormType_DirBothSides4by3:
		case SkillFormType.SkillFormType_DirBothSides5by3:
		case SkillFormType.SkillFormType_DirBothSides6by3:
		case SkillFormType.SkillFormType_SevenStar:
		case SkillFormType.SkillFormType_Line1:
		case SkillFormType.SkillFormType_Rhombus1to1:
		case SkillFormType.SkillFormType_Line5by5:
		case SkillFormType.SkillFormType_Line1by3Include:
		case SkillFormType.SkillFormType_Line2by3Include:
		case SkillFormType.SkillFormType_Line3by3Include:
		case SkillFormType.SkillFormType_Line4by3Include:
		case SkillFormType.SkillFormType_Line5by3Include:
		case SkillFormType.SkillFormType_Line6by3Include:
		case SkillFormType.SkillFormType_Line7by3Include:
		case SkillFormType.SkillFormType_Vertical1:
		case SkillFormType.SkillFormType_Vertical3:
		case SkillFormType.SkillFormType_Vertical5:
		case SkillFormType.SkillFormType_Vertical7:
		case SkillFormType.SkillFormType_Vertical9:
		case SkillFormType.SkillFormType_Parallel1:
		case SkillFormType.SkillFormType_Parallel3:
		case SkillFormType.SkillFormType_Parallel5:
		case SkillFormType.SkillFormType_Parallel7:
		case SkillFormType.SkillFormType_Parallel9:
		case SkillFormType.SkillFormType_FanShaped1:
		case SkillFormType.SkillFormType_FanShaped2:
		case SkillFormType.SkillFormType_FanShaped3:
		case SkillFormType.SkillFormType_FanShaped4:
		case SkillFormType.SkillFormType_FanShaped5:
		case SkillFormType.SkillFormType_FanShaped6:
		case SkillFormType.SkillFormType_Cross1to1:
		case SkillFormType.SkillFormType_Cross1to2:
		case SkillFormType.SkillFormType_Cross1to3:
		case SkillFormType.SkillFormType_Cross1to4:
		case SkillFormType.SkillFormType_Cross1to5:
		case SkillFormType.SkillFormType_Cross1to6:
		case SkillFormType.SkillFormType_Cross1to7:
		case SkillFormType.SkillFormType_Line7by7:
		case SkillFormType.SkillFormType_Cross2to7:
		case SkillFormType.SkillFormType_Cross2to8:
		case SkillFormType.SkillFormType_Cross2to9:
		case SkillFormType.SkillFormType_Line2:
		case SkillFormType.SkillFormType_FanShaped7:
		case SkillFormType.SkillFormType_FanShaped8:
		case SkillFormType.SkillFormType_FanShaped9:
		case SkillFormType.SkillFormType_FanShaped10:
		case SkillFormType.SkillFormType_FanShaped11:
		case SkillFormType.SkillFormType_FanShaped12:
		case SkillFormType.SkillFormType_Rhombus0:
		case SkillFormType.SkillFormType_Diagonal1:
		case SkillFormType.SkillFormType_Diagonal2:
		case SkillFormType.SkillFormType_Diagonal3:
		case SkillFormType.SkillFormType_Diagonal4:
		case SkillFormType.SkillFormType_Diagonal5:
		case SkillFormType.SkillFormType_Trident1:
		case SkillFormType.SkillFormType_Trident2:
		case SkillFormType.SkillFormType_Trident3:
		case SkillFormType.SkillFormType_Trident4:
		case SkillFormType.SkillFormType_Trident5:
		case SkillFormType.SkillFormType_Trident6:
		case SkillFormType.SkillFormType_Trident7:
		case SkillFormType.SkillFormType_Trident8:
		case SkillFormType.SkillFormType_Trident9:
		case SkillFormType.SkillFormType_Diagonal6:
		case SkillFormType.SkillFormType_Diagonal7:
		case SkillFormType.SkillFormType_Diagonal8:
		case SkillFormType.SkillFormType_Diagonal9:
		case SkillFormType.SkillFormType_Line1by5Include:
		case SkillFormType.SkillFormType_Line2by5Include:
		case SkillFormType.SkillFormType_Line3by5Include:
		case SkillFormType.SkillFormType_Line4by5Include:
		case SkillFormType.SkillFormType_Line5by5Include:
		case SkillFormType.SkillFormType_Line6by5Include:
		case SkillFormType.SkillFormType_Line7by5Include:
			break;
		}
		return listUsePool;
	}

	public static List<GridOffset> _0024Ey(SkillFormType p1, BattleDir? p2, bool p3 = false, bool p4 = false, int p5 = 0)
	{
		List<GridOffset> result = _0024OL;
		switch (p1)
		{
		case SkillFormType.SkillFormType_Cross1:
			result = _0024pL;
			break;
		case SkillFormType.SkillFormType_Cross2:
			result = _0024PL;
			break;
		case SkillFormType.SkillFormType_Cross2to2:
			result = _0024qL;
			break;
		case SkillFormType.SkillFormType_Cross2to3:
			result = _0024QL;
			break;
		case SkillFormType.SkillFormType_Cross2to4:
			result = _0024rL;
			break;
		case SkillFormType.SkillFormType_Cross2to5:
			result = _0024RL;
			break;
		case SkillFormType.SkillFormType_Cross2to6:
			result = _0024sL;
			break;
		case SkillFormType.SkillFormType_Cross2to7:
			result = _0024SL;
			break;
		case SkillFormType.SkillFormType_Cross2to8:
			result = _0024tL;
			break;
		case SkillFormType.SkillFormType_Cross2to9:
			result = _0024TL;
			break;
		case SkillFormType.SkillFormType_Cross3:
			result = _0024uL;
			break;
		case SkillFormType.SkillFormType_Cross3to4:
			result = _0024UL;
			break;
		case SkillFormType.SkillFormType_Cross3to5:
			result = _0024vL;
			break;
		case SkillFormType.SkillFormType_Cross3to6:
			result = _0024VL;
			break;
		case SkillFormType.SkillFormType_Cross4:
			result = _0024wL;
			break;
		case SkillFormType.SkillFormType_Cross5:
			result = _0024WL;
			break;
		case SkillFormType.SkillFormType_Cross6:
			result = _0024xL;
			break;
		case SkillFormType.SkillFormType_Cross7:
			result = _0024XL;
			break;
		case SkillFormType.SkillFormType_Cross8:
			result = _0024yL;
			break;
		case SkillFormType.SkillFormType_Cross9:
			result = _0024YL;
			break;
		case SkillFormType.SkillFormType_Cross1to1:
			result = _0024zL;
			break;
		case SkillFormType.SkillFormType_Cross1to2:
			result = _0024ZL;
			break;
		case SkillFormType.SkillFormType_Cross1to3:
			result = _0024am;
			break;
		case SkillFormType.SkillFormType_Cross1to4:
			result = _0024Am;
			break;
		case SkillFormType.SkillFormType_Cross1to5:
			result = _0024bm;
			break;
		case SkillFormType.SkillFormType_Cross1to6:
			result = _0024Bm;
			break;
		case SkillFormType.SkillFormType_Cross1to7:
			result = _0024cm;
			break;
		case SkillFormType.SkillFormType_CrossMax:
			result = _0024Cm;
			break;
		case SkillFormType.SkillFormType_Rhombus1:
			result = _0024dm;
			break;
		case SkillFormType.SkillFormType_Rhombus2:
			result = _0024Dm;
			break;
		case SkillFormType.SkillFormType_Rhombus3:
			result = _0024em;
			break;
		case SkillFormType.SkillFormType_Rhombus4:
			result = _0024Em;
			break;
		case SkillFormType.SkillFormType_Rhombus5:
			result = _0024fm;
			break;
		case SkillFormType.SkillFormType_Rhombus6:
			result = _0024Fm;
			break;
		case SkillFormType.SkillFormType_Rhombus7:
			result = _0024gm;
			break;
		case SkillFormType.SkillFormType_Rhombus8:
			result = _0024Gm;
			break;
		case SkillFormType.SkillFormType_Rhombus9:
			result = _0024hm;
			break;
		case SkillFormType.SkillFormType_Rhombus1to1:
			result = _0024Hm;
			break;
		case SkillFormType.SkillFormType_Rhombus1to2:
			result = _0024im;
			break;
		case SkillFormType.SkillFormType_Rhombus2to2:
			result = _0024Im;
			break;
		case SkillFormType.SkillFormType_Rhombus2to3:
			result = _0024jm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to4:
			result = _0024Jm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to5:
			result = _0024km;
			break;
		case SkillFormType.SkillFormType_Rhombus2to6:
			result = _0024Km;
			break;
		case SkillFormType.SkillFormType_Rhombus2to7:
			result = _0024lm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to8:
			result = _0024Lm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to9:
			result = _0024mm;
			break;
		case SkillFormType.SkillFormType_Square1:
			result = ((!(p3 & p4)) ? _0024Mm : _0024nm);
			break;
		case SkillFormType.SkillFormType_Square2:
			result = ((!(p3 & p4)) ? _0024nm : _0024Nm);
			break;
		case SkillFormType.SkillFormType_Square3:
			result = ((!(p3 & p4)) ? _0024Nm : _0024om);
			break;
		case SkillFormType.SkillFormType_Square4:
			result = ((!(p3 & p4)) ? _0024om : _0024Om);
			break;
		case SkillFormType.SkillFormType_Square5:
			result = _0024Om;
			break;
		case SkillFormType.SkillFormType_Diagonal1:
			result = _0024pm;
			break;
		case SkillFormType.SkillFormType_Diagonal2:
			result = _0024Pm;
			break;
		case SkillFormType.SkillFormType_Diagonal3:
			result = _0024qm;
			break;
		case SkillFormType.SkillFormType_Diagonal4:
			result = _0024Qm;
			break;
		case SkillFormType.SkillFormType_Diagonal5:
			result = _0024rm;
			break;
		case SkillFormType.SkillFormType_Diagonal6:
			result = _0024Rm;
			break;
		case SkillFormType.SkillFormType_Diagonal7:
			result = _0024sm;
			break;
		case SkillFormType.SkillFormType_Diagonal8:
			result = _0024Sm;
			break;
		case SkillFormType.SkillFormType_Diagonal9:
			result = _0024tm;
			break;
		case SkillFormType.SkillFormType_Trident1:
			result = _0024Tm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident2:
			result = _0024um[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident3:
			result = _0024Um[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident4:
			result = _0024vm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident5:
			result = _0024Vm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident6:
			result = _0024wm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident7:
			result = _0024Wm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident8:
			result = _0024xm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Trident9:
			result = _0024Xm[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line1:
			result = _0024ym[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line2:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024Ym[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024Ym[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024Ym[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024Ym[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line3:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024zm[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024zm[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024zm[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024zm[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line4:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024Zm[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024Zm[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024Zm[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024Zm[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line5:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024aM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024aM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024aM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024aM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line6:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024AM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024AM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024AM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024AM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line7:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024bM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024bM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024bM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024bM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line8:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024BM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024BM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024BM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024BM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line9:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024cM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024cM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024cM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024cM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line1by3ExtraLogicLine1by1:
			result = _0024FO[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line2by3:
		case SkillFormType.SkillFormType_Line2by3ExtraLogicLine2by1:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024CM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024CM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024CM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024CM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line3by3:
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
			result = _0024dM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3:
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
			result = _0024DM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line4by5:
			result = _0024eM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3:
		case SkillFormType.SkillFormType_Line6by3ExtraLogicLine6by1:
			result = _0024EM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3:
		case SkillFormType.SkillFormType_Line7by3ExtraLogicLine7by1:
			result = _0024fM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line8by3:
			result = _0024FM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line8by5:
			result = _0024gM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line16by3:
			result = _0024IM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3NoLine1by3:
			result = _0024KM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line5by3NoLine1by3:
			result = _0024lM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3NoLine1by3:
			result = _0024LM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3NoLine1by3:
			result = _0024mM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line5by3NoLine5by1:
			result = _0024MM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3NoLine6by1:
			result = _0024nM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3NoLine7by1:
			result = _0024NM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3NoLine4by1:
			result = _0024oM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line2by5:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024GM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024GM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024GM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024GM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line3by5:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024hM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024hM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024hM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024hM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line5by3:
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024HM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024HM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024HM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024HM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line4by19:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024iM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024iM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024iM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024iM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Dir:
		{
			int num = p5;
			if (p3)
			{
				num++;
			}
			result = _0024Jn[num];
			break;
		}
		case SkillFormType.SkillFormType_GiantRange31:
			result = _0024OM;
			break;
		case SkillFormType.SkillFormType_GiantRange32:
			result = _0024pM;
			break;
		case SkillFormType.SkillFormType_GiantRange33:
			result = _0024PM;
			break;
		case SkillFormType.SkillFormType_Cross5by3:
			result = (p3 ? _0024QM : _0024qM);
			break;
		case SkillFormType.SkillFormType_BothSidesX7by5:
			result = _0024rM;
			break;
		case SkillFormType.SkillFormType_BothSidesY7by5:
			result = _0024RM;
			break;
		case SkillFormType.SkillFormType_Line15by33:
			result = _0024jM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line5by5:
			result = _0024JM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by7:
			result = _0024kM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_BothSidesX33by15:
			result = _0024sM;
			break;
		case SkillFormType.SkillFormType_BothSidesY33by15:
			result = _0024SM;
			break;
		case SkillFormType.SkillFormType_BothSidesX1by1:
			result = _0024tM;
			break;
		case SkillFormType.SkillFormType_BothSidesY1by1:
			result = _0024TM;
			break;
		case SkillFormType.SkillFormType_BothSides1by1:
			if (p2.HasValue)
			{
				result = _0024uM[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare2:
			result = _0024UM;
			break;
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare3:
			result = _0024vM;
			break;
		case SkillFormType.SkillFormType_DirBothSides1by3:
			result = _0024VM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides2by3:
			result = _0024wM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides3by3:
			result = _0024WM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides4by3:
			result = _0024xM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides5by3:
			result = _0024XM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides6by3:
			result = _0024yM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_SevenStar:
			result = _0024YM;
			break;
		case SkillFormType.SkillFormType_Vertical1:
			result = _0024zM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Vertical3:
			result = _0024ZM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Vertical5:
			result = _0024an[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Vertical7:
			result = _0024An[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Vertical9:
			result = _0024bn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Parallel1:
			result = _0024zM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Parallel3:
			result = _0024Bn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Parallel5:
			result = _0024cn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Parallel7:
			result = _0024Cn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Parallel9:
			result = _0024dn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_FanShaped1:
			if (p2.HasValue)
			{
				result = _0024Dn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped2:
			if (p2.HasValue)
			{
				result = _0024en[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped3:
			if (p2.HasValue)
			{
				result = _0024En[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped4:
			if (p2.HasValue)
			{
				result = _0024fn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped5:
			if (p2.HasValue)
			{
				result = _0024Fn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped6:
			if (p2.HasValue)
			{
				result = _0024gn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped7:
			if (p2.HasValue)
			{
				result = _0024Gn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped8:
			if (p2.HasValue)
			{
				result = _0024hn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped9:
			if (p2.HasValue)
			{
				result = _0024Hn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped10:
			if (p2.HasValue)
			{
				result = _0024in[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped11:
			if (p2.HasValue)
			{
				result = _0024In[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped12:
			if (p2.HasValue)
			{
				result = _0024jn[(int)p2.Value];
			}
			break;
		case SkillFormType.SkillFormType_Line1by3Include:
			result = _0024kn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line2by3Include:
			result = _0024Kn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line3by3Include:
			result = _0024ln[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3Include:
			result = _0024Ln[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line5by3Include:
			result = _0024mn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3Include:
			result = _0024Mn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3Include:
			result = _0024nn[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line1by5Include:
			result = _0024Onb[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line2by5Include:
			result = _0024pnb[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line3by5Include:
			result = _0024Pnb[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line4by5Include:
			result = _0024Crb[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line5by5Include:
			result = _0024drb[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line6by5Include:
			result = _0024Drb[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by5Include:
			result = _0024AUb[(int)p2.Value];
			break;
		default:
			throw new ArgumentOutOfRangeException("formType", p1, null);
		case SkillFormType.SkillFormType_SingleGridOrSelf:
		case SkillFormType.SkillFormType_SpecifiedTarget:
			break;
		}
		return result;
	}

	public static List<GridOffset> _0024fy(SkillFormType p1, BattleDir? p2)
	{
		List<GridOffset> result = _0024OL;
		switch (p1)
		{
		case SkillFormType.SkillFormType_Line1by3ExtraLogicLine1by1:
			result = _0024ym[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line2by3ExtraLogicLine2by1:
			result = _0024Ym[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3ExtraLogicLine6by1:
			result = _0024AM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3ExtraLogicLine7by1:
			result = _0024bM[(int)p2.Value];
			break;
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024zm[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024zm[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024zm[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024zm[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024Zm[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024Zm[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024Zm[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024Zm[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				result = _0024aM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024aM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024aM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024aM[3];
				break;
			}
			break;
		default:
			throw new ArgumentOutOfRangeException("formType", p1, null);
		case SkillFormType.SkillFormType_Rhombus1:
		case SkillFormType.SkillFormType_Rhombus2:
		case SkillFormType.SkillFormType_Rhombus3:
		case SkillFormType.SkillFormType_Rhombus4:
		case SkillFormType.SkillFormType_Rhombus5:
		case SkillFormType.SkillFormType_Rhombus6:
		case SkillFormType.SkillFormType_Rhombus7:
		case SkillFormType.SkillFormType_Rhombus8:
		case SkillFormType.SkillFormType_Rhombus9:
		case SkillFormType.SkillFormType_Rhombus2to2:
		case SkillFormType.SkillFormType_Rhombus2to3:
		case SkillFormType.SkillFormType_Rhombus2to4:
		case SkillFormType.SkillFormType_Rhombus2to5:
		case SkillFormType.SkillFormType_Rhombus2to6:
		case SkillFormType.SkillFormType_Cross1:
		case SkillFormType.SkillFormType_Cross2:
		case SkillFormType.SkillFormType_Cross3:
		case SkillFormType.SkillFormType_Cross4:
		case SkillFormType.SkillFormType_Cross5:
		case SkillFormType.SkillFormType_Cross6:
		case SkillFormType.SkillFormType_Cross7:
		case SkillFormType.SkillFormType_Cross8:
		case SkillFormType.SkillFormType_Cross9:
		case SkillFormType.SkillFormType_Cross2to3:
		case SkillFormType.SkillFormType_Cross2to4:
		case SkillFormType.SkillFormType_Cross2to5:
		case SkillFormType.SkillFormType_Cross2to6:
		case SkillFormType.SkillFormType_Cross3to4:
		case SkillFormType.SkillFormType_Cross3to5:
		case SkillFormType.SkillFormType_Cross3to6:
		case SkillFormType.SkillFormType_Square1:
		case SkillFormType.SkillFormType_Square2:
		case SkillFormType.SkillFormType_Square3:
		case SkillFormType.SkillFormType_Square4:
		case SkillFormType.SkillFormType_Square5:
		case SkillFormType.SkillFormType_Line3:
		case SkillFormType.SkillFormType_Line4:
		case SkillFormType.SkillFormType_Line5:
		case SkillFormType.SkillFormType_Line6:
		case SkillFormType.SkillFormType_Line7:
		case SkillFormType.SkillFormType_Line8:
		case SkillFormType.SkillFormType_Line9:
		case SkillFormType.SkillFormType_Line2by3:
		case SkillFormType.SkillFormType_Line2by5:
		case SkillFormType.SkillFormType_Line3by5:
		case SkillFormType.SkillFormType_Line4by5:
		case SkillFormType.SkillFormType_Line3by3:
		case SkillFormType.SkillFormType_Line4by3:
		case SkillFormType.SkillFormType_Line5by3:
		case SkillFormType.SkillFormType_Line6by3:
		case SkillFormType.SkillFormType_Line7by3:
		case SkillFormType.SkillFormType_Line4by19:
		case SkillFormType.SkillFormType_SingleGridOrSelf:
		case SkillFormType.SkillFormType_SpecifiedTarget:
		case SkillFormType.SkillFormType_Dir:
		case SkillFormType.SkillFormType_All:
		case SkillFormType.SkillFormType_GiantRange31:
		case SkillFormType.SkillFormType_GiantRange32:
		case SkillFormType.SkillFormType_GiantRange33:
		case SkillFormType.SkillFormType_Rhombus1to2:
		case SkillFormType.SkillFormType_Cross5by3:
		case SkillFormType.SkillFormType_Line16by3:
		case SkillFormType.SkillFormType_Rhombus2to7:
		case SkillFormType.SkillFormType_Line5by3NoLine1by3:
		case SkillFormType.SkillFormType_BothSidesX7by5:
		case SkillFormType.SkillFormType_BothSidesY7by5:
		case SkillFormType.SkillFormType_Line15by33:
		case SkillFormType.SkillFormType_BothSidesX33by15:
		case SkillFormType.SkillFormType_BothSidesY33by15:
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare2:
		case SkillFormType.SkillFormType_Line6by3NoLine1by3:
		case SkillFormType.SkillFormType_Line7by3NoLine1by3:
		case SkillFormType.SkillFormType_Line8by3:
		case SkillFormType.SkillFormType_BothSidesX1by1:
		case SkillFormType.SkillFormType_BothSidesY1by1:
		case SkillFormType.SkillFormType_BothSides1by1:
		case SkillFormType.SkillFormType_CrossMax:
		case SkillFormType.SkillFormType_Line5by3NoLine5by1:
		case SkillFormType.SkillFormType_Line6by3NoLine6by1:
		case SkillFormType.SkillFormType_Line4by3NoLine4by1:
		case SkillFormType.SkillFormType_Line4by3NoLine1by3:
		case SkillFormType.SkillFormType_Cross2to2:
		case SkillFormType.SkillFormType_Line8by5:
		case SkillFormType.SkillFormType_Line7by3NoLine7by1:
		case SkillFormType.SkillFormType_Rhombus2to8:
		case SkillFormType.SkillFormType_Rhombus2to9:
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare3:
		case SkillFormType.SkillFormType_DirBothSides1by3:
		case SkillFormType.SkillFormType_DirBothSides2by3:
		case SkillFormType.SkillFormType_DirBothSides3by3:
		case SkillFormType.SkillFormType_DirBothSides4by3:
		case SkillFormType.SkillFormType_DirBothSides5by3:
		case SkillFormType.SkillFormType_DirBothSides6by3:
		case SkillFormType.SkillFormType_SevenStar:
		case SkillFormType.SkillFormType_Line1:
		case SkillFormType.SkillFormType_Rhombus1to1:
		case SkillFormType.SkillFormType_Line5by5:
		case SkillFormType.SkillFormType_Line1by3Include:
		case SkillFormType.SkillFormType_Line2by3Include:
		case SkillFormType.SkillFormType_Line3by3Include:
		case SkillFormType.SkillFormType_Line4by3Include:
		case SkillFormType.SkillFormType_Line5by3Include:
		case SkillFormType.SkillFormType_Line6by3Include:
		case SkillFormType.SkillFormType_Line7by3Include:
		case SkillFormType.SkillFormType_Vertical1:
		case SkillFormType.SkillFormType_Vertical3:
		case SkillFormType.SkillFormType_Vertical5:
		case SkillFormType.SkillFormType_Vertical7:
		case SkillFormType.SkillFormType_Vertical9:
		case SkillFormType.SkillFormType_Parallel1:
		case SkillFormType.SkillFormType_Parallel3:
		case SkillFormType.SkillFormType_Parallel5:
		case SkillFormType.SkillFormType_Parallel7:
		case SkillFormType.SkillFormType_Parallel9:
		case SkillFormType.SkillFormType_FanShaped1:
		case SkillFormType.SkillFormType_FanShaped2:
		case SkillFormType.SkillFormType_FanShaped3:
		case SkillFormType.SkillFormType_FanShaped4:
		case SkillFormType.SkillFormType_FanShaped5:
		case SkillFormType.SkillFormType_FanShaped6:
		case SkillFormType.SkillFormType_Cross1to1:
		case SkillFormType.SkillFormType_Cross1to2:
		case SkillFormType.SkillFormType_Cross1to3:
		case SkillFormType.SkillFormType_Cross1to4:
		case SkillFormType.SkillFormType_Cross1to5:
		case SkillFormType.SkillFormType_Cross1to6:
		case SkillFormType.SkillFormType_Cross1to7:
		case SkillFormType.SkillFormType_Line7by7:
		case SkillFormType.SkillFormType_Cross2to7:
		case SkillFormType.SkillFormType_Cross2to8:
		case SkillFormType.SkillFormType_Cross2to9:
		case SkillFormType.SkillFormType_Line2:
		case SkillFormType.SkillFormType_FanShaped7:
		case SkillFormType.SkillFormType_FanShaped8:
		case SkillFormType.SkillFormType_FanShaped9:
		case SkillFormType.SkillFormType_FanShaped10:
		case SkillFormType.SkillFormType_FanShaped11:
		case SkillFormType.SkillFormType_FanShaped12:
		case SkillFormType.SkillFormType_Rhombus0:
		case SkillFormType.SkillFormType_Diagonal1:
		case SkillFormType.SkillFormType_Diagonal2:
		case SkillFormType.SkillFormType_Diagonal3:
		case SkillFormType.SkillFormType_Diagonal4:
		case SkillFormType.SkillFormType_Diagonal5:
		case SkillFormType.SkillFormType_Trident1:
		case SkillFormType.SkillFormType_Trident2:
		case SkillFormType.SkillFormType_Trident3:
		case SkillFormType.SkillFormType_Trident4:
		case SkillFormType.SkillFormType_Trident5:
		case SkillFormType.SkillFormType_Trident6:
		case SkillFormType.SkillFormType_Trident7:
		case SkillFormType.SkillFormType_Trident8:
		case SkillFormType.SkillFormType_Trident9:
		case SkillFormType.SkillFormType_Diagonal6:
		case SkillFormType.SkillFormType_Diagonal7:
		case SkillFormType.SkillFormType_Diagonal8:
		case SkillFormType.SkillFormType_Diagonal9:
		case SkillFormType.SkillFormType_Line1by5Include:
		case SkillFormType.SkillFormType_Line2by5Include:
		case SkillFormType.SkillFormType_Line3by5Include:
		case SkillFormType.SkillFormType_Line4by5Include:
		case SkillFormType.SkillFormType_Line5by5Include:
		case SkillFormType.SkillFormType_Line6by5Include:
		case SkillFormType.SkillFormType_Line7by5Include:
			break;
		}
		return result;
	}

	private static List<GridOffset> _0024Fy(int p1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -p1; i <= p1; i++)
		{
			if (i <= 0)
			{
				for (int j = -(p1 + i); j <= p1 + i; j++)
				{
					list.Add(GridOffset._0024Bf(i, j));
				}
			}
			else
			{
				for (int k = i - p1; k <= p1 - i; k++)
				{
					list.Add(GridOffset._0024Bf(i, k));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024gy(int p1, int p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -p2; i <= p2; i++)
		{
			if (i <= 0)
			{
				for (int j = -(p2 + i); j <= p2 + i; j++)
				{
					if (Math.Abs(i) + Math.Abs(j) >= p1)
					{
						list.Add(GridOffset._0024Bf(i, j));
					}
				}
				continue;
			}
			for (int k = i - p2; k <= p2 - i; k++)
			{
				if (Math.Abs(i) + Math.Abs(k) >= p1)
				{
					list.Add(GridOffset._0024Bf(i, k));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Gy(int p1, int p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		if (p1 == 0)
		{
			list.Add(GridOffset._0024Bf(0, 0));
		}
		for (int i = p1; i <= p2; i++)
		{
			if (i != 0)
			{
				list.Add(GridOffset._0024Bf(i, 0));
				list.Add(GridOffset._0024Bf(-i, 0));
				list.Add(GridOffset._0024Bf(0, i));
				list.Add(GridOffset._0024Bf(0, -i));
			}
		}
		return list;
	}

	private static List<GridOffset> _0024hy(int p1, int p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		int num = p2 - 1 >> 1;
		for (int i = 0; i <= p1; i++)
		{
			for (int j = 0; j <= num; j++)
			{
				list.Add(GridOffset._0024Bf(i, j));
				if (j > 0)
				{
					list.Add(GridOffset._0024Bf(i, -j));
				}
				if (i > 0)
				{
					list.Add(GridOffset._0024Bf(-i, j));
					if (j > 0)
					{
						list.Add(GridOffset._0024Bf(-i, -j));
					}
				}
			}
			if (i <= num)
			{
				continue;
			}
			for (int k = 0; k <= num; k++)
			{
				list.Add(GridOffset._0024Bf(k, i));
				list.Add(GridOffset._0024Bf(k, -i));
				if (k > 0)
				{
					list.Add(GridOffset._0024Bf(-k, i));
					list.Add(GridOffset._0024Bf(-k, -i));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Hy(int p1, int p2)
	{
		return _0024hy(p1, p2);
	}

	private static List<GridOffset> _0024iy()
	{
		List<GridOffset> list = _0024Hy(6, 3);
		list.RemoveAll((GridOffset p1) => Math.Abs(p1.X) <= 1 && Math.Abs(p1.Y) <= 1);
		return list;
	}

	private static List<GridOffset> _0024Iy(int p1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -p1; i <= p1; i++)
		{
			for (int j = -p1; j <= p1; j++)
			{
				list.Add(GridOffset._0024Bf(i, j));
			}
		}
		return list;
	}

	private static List<GridOffset> _0024jy(int p1)
	{
		List<GridOffset> list = new List<GridOffset>(p1 * 4);
		for (int i = 1; i <= p1; i++)
		{
			list.Add(GridOffset._0024Bf(i, i));
			list.Add(GridOffset._0024Bf(-i, i));
			list.Add(GridOffset._0024Bf(i, -i));
			list.Add(GridOffset._0024Bf(-i, -i));
		}
		return list;
	}

	private static List<GridOffset>[] _0024Jy(int p1)
	{
		return new List<GridOffset>[4]
		{
			_0024ky(p1, BattleDir.BattleDir_Up),
			_0024ky(p1, BattleDir.BattleDir_Right),
			_0024ky(p1, BattleDir.BattleDir_Down),
			_0024ky(p1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024ky(int p1, BattleDir p2)
	{
		List<GridOffset> list = new List<GridOffset>(p1 * 3);
		for (int i = 1; i <= p1; i++)
		{
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				list.Add(GridOffset._0024Bf(0, i));
				list.Add(GridOffset._0024Bf(-i, i));
				list.Add(GridOffset._0024Bf(i, i));
				break;
			case BattleDir.BattleDir_Right:
				list.Add(GridOffset._0024Bf(i, 0));
				list.Add(GridOffset._0024Bf(i, i));
				list.Add(GridOffset._0024Bf(i, -i));
				break;
			case BattleDir.BattleDir_Down:
				list.Add(GridOffset._0024Bf(0, -i));
				list.Add(GridOffset._0024Bf(i, -i));
				list.Add(GridOffset._0024Bf(-i, -i));
				break;
			case BattleDir.BattleDir_Left:
				list.Add(GridOffset._0024Bf(-i, 0));
				list.Add(GridOffset._0024Bf(-i, -i));
				list.Add(GridOffset._0024Bf(-i, i));
				break;
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Ky(int p1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = 0; i < p1; i++)
		{
			for (int j = 0; j < p1; j++)
			{
				list.Add(GridOffset._0024Bf(i, j));
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024ly(int p1, int p2)
	{
		return new List<GridOffset>[4]
		{
			_0024My(p1, p2, BattleDir.BattleDir_Up),
			_0024My(p1, p2, BattleDir.BattleDir_Right),
			_0024My(p1, p2, BattleDir.BattleDir_Down),
			_0024My(p1, p2, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset>[] _0024Ly(int p1, int p2, int p3)
	{
		return new List<GridOffset>[4]
		{
			_0024oy(p1, p2, BattleDir.BattleDir_Up, p3),
			_0024oy(p1, p2, BattleDir.BattleDir_Right, p3),
			_0024oy(p1, p2, BattleDir.BattleDir_Down, p3),
			_0024oy(p1, p2, BattleDir.BattleDir_Left, p3)
		};
	}

	private static List<GridOffset>[] _0024my(int p1, int p2, int p3)
	{
		return new List<GridOffset>[4]
		{
			_0024Oy(p1, p2, BattleDir.BattleDir_Up, p3),
			_0024Oy(p1, p2, BattleDir.BattleDir_Right, p3),
			_0024Oy(p1, p2, BattleDir.BattleDir_Down, p3),
			_0024Oy(p1, p2, BattleDir.BattleDir_Left, p3)
		};
	}

	private static List<GridOffset> _0024My(int p1, int p2, BattleDir p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(p2 / 2); i <= p2 / 2; i++)
		{
			for (int j = 1; j <= p1; j++)
			{
				switch (p3)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024Bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024Bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024Bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024Bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024ny(int p1, int p2)
	{
		return new List<GridOffset>[4]
		{
			_0024Ny(p1, p2, BattleDir.BattleDir_Up),
			_0024Ny(p1, p2, BattleDir.BattleDir_Right),
			_0024Ny(p1, p2, BattleDir.BattleDir_Down),
			_0024Ny(p1, p2, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Ny(int p1, int p2, BattleDir p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(p2 / 2); i <= p2 / 2; i++)
		{
			for (int j = 0; j < p1; j++)
			{
				switch (p3)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024Bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024Bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024Bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024Bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024oy(int p1, int p2, BattleDir p3, int p4)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(p2 / 2); i <= p2 / 2; i++)
		{
			for (int j = p4; j <= p1; j++)
			{
				switch (p3)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024Bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024Bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024Bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024Bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Oy(int p1, int p2, BattleDir p3, int p4)
	{
		List<GridOffset> list = new List<GridOffset>();
		p4 = Math.Abs(p4);
		for (int i = -(p2 / 2); i <= p2 / 2; i++)
		{
			if (i >= -(p4 / 2) && i <= p4 / 2)
			{
				continue;
			}
			for (int j = 1; j <= p1; j++)
			{
				switch (p3)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024Bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024Bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024Bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024Bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024py(int p1)
	{
		return new List<GridOffset>[4]
		{
			_0024Py(p1, BattleDir.BattleDir_Up),
			_0024Py(p1, BattleDir.BattleDir_Right),
			_0024Py(p1, BattleDir.BattleDir_Down),
			_0024Py(p1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Py(int p1, BattleDir p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = 1; i <= p1; i++)
		{
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
				list.Add(GridOffset._0024Bf(0, i));
				break;
			case BattleDir.BattleDir_Right:
				list.Add(GridOffset._0024Bf(i, 0));
				break;
			case BattleDir.BattleDir_Down:
				list.Add(GridOffset._0024Bf(0, -i));
				break;
			case BattleDir.BattleDir_Left:
				list.Add(GridOffset._0024Bf(-i, 0));
				break;
			}
		}
		return list;
	}

	private static List<GridOffset> _0024qy(int p1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -p1; i <= p1; i++)
		{
			for (int j = -p1; j <= p1; j++)
			{
				list.Add(GridOffset._0024Bf(i, j));
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Qy(int p1, int p2, int p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		int num = p1 + p3;
		int num2 = p2 + p3;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num2; j <= num2; j++)
			{
				if ((Math.Abs(i) > p1 || Math.Abs(j) > p2) && Math.Abs(i) - p1 + Math.Abs(j) - p2 <= p3)
				{
					list.Add(GridOffset._0024Bf(i, j));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024ry(int p1, int p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Right));
		list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Left));
		return list;
	}

	private static List<GridOffset> _0024Ry(int p1, int p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Up));
		list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Down));
		return list;
	}

	private static List<GridOffset> _0024sy(int p1, int p2, BattleDir p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		switch (p3)
		{
		case BattleDir.BattleDir_Right:
		case BattleDir.BattleDir_Left:
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Up));
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Down));
			break;
		case BattleDir.BattleDir_Up:
		case BattleDir.BattleDir_Down:
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Right));
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Left));
			break;
		}
		return list;
	}

	private static List<GridOffset> _0024Sy(int p1, int p2, BattleDir p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		switch (p3)
		{
		case BattleDir.BattleDir_Right:
		case BattleDir.BattleDir_Left:
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Left));
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Right));
			break;
		case BattleDir.BattleDir_Up:
		case BattleDir.BattleDir_Down:
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Up));
			list.AddRange(_0024My(p1, p2, BattleDir.BattleDir_Down));
			break;
		}
		return list;
	}

	private static List<GridOffset>[] _0024ty(int p1, int p2)
	{
		return new List<GridOffset>[4]
		{
			_0024sy(p1, p2, BattleDir.BattleDir_Up),
			_0024sy(p1, p2, BattleDir.BattleDir_Right),
			_0024sy(p1, p2, BattleDir.BattleDir_Down),
			_0024sy(p1, p2, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset>[] _0024Ty(int p1, int p2)
	{
		return new List<GridOffset>[4]
		{
			_0024Sy(p1, p2, BattleDir.BattleDir_Up),
			_0024Sy(p1, p2, BattleDir.BattleDir_Right),
			_0024Sy(p1, p2, BattleDir.BattleDir_Down),
			_0024Sy(p1, p2, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024uy(int p1, int p2, BattleDir p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(p2 / 2); i <= p2 / 2; i++)
		{
			for (int j = -(p1 / 2); j <= p1 / 2; j++)
			{
				switch (p3)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024Bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024Bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024Bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024Bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Uy(int p1, int p2, BattleDir p3)
	{
		List<GridOffset> list = new List<GridOffset>();
		list.AddRange(_0024uy(p1, p2, p3));
		return list;
	}

	private static List<GridOffset>[] _0024vy(int p1, int p2)
	{
		return new List<GridOffset>[4]
		{
			_0024Uy(p1, p2, BattleDir.BattleDir_Up),
			_0024Uy(p1, p2, BattleDir.BattleDir_Right),
			_0024Uy(p1, p2, BattleDir.BattleDir_Down),
			_0024Uy(p1, p2, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Vy(int p1, BattleDir p2)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = 0; i < p1; i++)
		{
			int num = i;
			switch (p2)
			{
			case BattleDir.BattleDir_Up:
			{
				for (int m = -num; m <= num; m++)
				{
					list.Add(GridOffset._0024Bf(m, i));
				}
				break;
			}
			case BattleDir.BattleDir_Right:
			{
				for (int k = -num; k <= num; k++)
				{
					list.Add(GridOffset._0024Bf(i, k));
				}
				break;
			}
			case BattleDir.BattleDir_Down:
			{
				for (int l = -num; l <= num; l++)
				{
					list.Add(GridOffset._0024Bf(l, -i));
				}
				break;
			}
			case BattleDir.BattleDir_Left:
			{
				for (int j = -num; j <= num; j++)
				{
					list.Add(GridOffset._0024Bf(-i, j));
				}
				break;
			}
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024wy(int p1)
	{
		return new List<GridOffset>[4]
		{
			_0024Vy(p1, BattleDir.BattleDir_Up),
			_0024Vy(p1, BattleDir.BattleDir_Right),
			_0024Vy(p1, BattleDir.BattleDir_Down),
			_0024Vy(p1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Wy()
	{
		return new List<GridOffset>
		{
			GridOffset._0024Bf(-1, -1),
			GridOffset._0024Bf(0, -1),
			GridOffset._0024Bf(1, -1),
			GridOffset._0024Bf(1, 0),
			GridOffset._0024Bf(0, 1),
			GridOffset._0024Bf(-1, 2),
			GridOffset._0024Bf(-1, 3)
		};
	}

	private static List<GridOffset> _0024xy(int p1)
	{
		return new List<GridOffset>
		{
			GridOffset._0024Bf(0, p1),
			GridOffset._0024Bf(0, -p1),
			GridOffset._0024Bf(-p1, 0),
			GridOffset._0024Bf(p1, 0)
		};
	}

	private static List<GridOffset>[] _0024Xy(int p1)
	{
		List<GridOffset>[] array = new List<GridOffset>[p1];
		for (int i = 1; i <= p1; i++)
		{
			array[i - 1] = _0024xy(i);
		}
		return array;
	}
}

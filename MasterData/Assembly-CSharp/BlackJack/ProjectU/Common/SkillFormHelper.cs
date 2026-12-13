using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class SkillFormHelper
{
	private static readonly List<GridOffset> _0024oL = new List<GridOffset>();

	private static readonly List<GridOffset> _0024OL = _0024Ey(0, 1);

	private static readonly List<GridOffset> _0024pL = _0024Ey(0, 2);

	private static readonly List<GridOffset> _0024PL = _0024Ey(2, 2);

	private static readonly List<GridOffset> _0024qL = _0024Ey(2, 3);

	private static readonly List<GridOffset> _0024QL = _0024Ey(2, 4);

	private static readonly List<GridOffset> _0024rL = _0024Ey(2, 5);

	private static readonly List<GridOffset> _0024RL = _0024Ey(2, 6);

	private static readonly List<GridOffset> _0024sL = _0024Ey(2, 7);

	private static readonly List<GridOffset> _0024SL = _0024Ey(2, 8);

	private static readonly List<GridOffset> _0024tL = _0024Ey(2, 9);

	private static readonly List<GridOffset> _0024TL = _0024Ey(0, 3);

	private static readonly List<GridOffset> _0024uL = _0024Ey(3, 4);

	private static readonly List<GridOffset> _0024UL = _0024Ey(3, 5);

	private static readonly List<GridOffset> _0024vL = _0024Ey(3, 6);

	private static readonly List<GridOffset> _0024VL = _0024Ey(0, 4);

	private static readonly List<GridOffset> _0024wL = _0024Ey(0, 5);

	private static readonly List<GridOffset> _0024WL = _0024Ey(0, 6);

	private static readonly List<GridOffset> _0024xL = _0024Ey(0, 7);

	private static readonly List<GridOffset> _0024XL = _0024Ey(0, 8);

	private static readonly List<GridOffset> _0024yL = _0024Ey(0, 9);

	private static readonly List<GridOffset> _0024YL = _0024Ey(1, 1);

	private static readonly List<GridOffset> _0024zL = _0024Ey(1, 2);

	private static readonly List<GridOffset> _0024ZL = _0024Ey(1, 3);

	private static readonly List<GridOffset> _0024am = _0024Ey(1, 4);

	private static readonly List<GridOffset> _0024Am = _0024Ey(1, 5);

	private static readonly List<GridOffset> _0024bm = _0024Ey(1, 6);

	private static readonly List<GridOffset> _0024Bm = _0024Ey(1, 7);

	private static readonly List<GridOffset> _0024cm = _0024Ey(0, GridOffset.WidthMax);

	private static readonly List<GridOffset> _0024Cm = _0024Dy(1);

	private static readonly List<GridOffset> _0024dm = _0024Dy(2);

	private static readonly List<GridOffset> _0024Dm = _0024Dy(3);

	private static readonly List<GridOffset> _0024em = _0024Dy(4);

	private static readonly List<GridOffset> _0024Em = _0024Dy(5);

	private static readonly List<GridOffset> _0024fm = _0024Dy(6);

	private static readonly List<GridOffset> _0024Fm = _0024Dy(7);

	private static readonly List<GridOffset> _0024gm = _0024Dy(8);

	private static readonly List<GridOffset> _0024Gm = _0024Dy(9);

	private static readonly List<GridOffset> _0024hm = _0024ey(1, 1);

	private static readonly List<GridOffset> _0024Hm = _0024ey(1, 2);

	private static readonly List<GridOffset> _0024im = _0024ey(2, 2);

	private static readonly List<GridOffset> _0024Im = _0024ey(2, 3);

	private static readonly List<GridOffset> _0024jm = _0024ey(2, 4);

	private static readonly List<GridOffset> _0024Jm = _0024ey(2, 5);

	private static readonly List<GridOffset> _0024km = _0024ey(2, 6);

	private static readonly List<GridOffset> _0024Km = _0024ey(2, 7);

	private static readonly List<GridOffset> _0024lm = _0024ey(2, 8);

	private static readonly List<GridOffset> _0024Lm = _0024ey(2, 9);

	private static readonly List<GridOffset> _0024mm = _0024Gy(1);

	private static readonly List<GridOffset> _0024Mm = _0024Gy(2);

	private static readonly List<GridOffset> _0024nm = _0024Gy(3);

	private static readonly List<GridOffset> _0024Nm = _0024Gy(4);

	private static readonly List<GridOffset> _0024om = _0024Gy(5);

	private static readonly List<GridOffset> _0024Om = _0024hy(1);

	private static readonly List<GridOffset> _0024pm = _0024hy(2);

	private static readonly List<GridOffset> _0024Pm = _0024hy(3);

	private static readonly List<GridOffset> _0024qm = _0024hy(4);

	private static readonly List<GridOffset> _0024Qm = _0024hy(5);

	private static readonly List<GridOffset> _0024rm = _0024hy(6);

	private static readonly List<GridOffset> _0024Rm = _0024hy(7);

	private static readonly List<GridOffset> _0024sm = _0024hy(8);

	private static readonly List<GridOffset> _0024Sm = _0024hy(9);

	private static readonly List<GridOffset>[] _0024tm = _0024Hy(1);

	private static readonly List<GridOffset>[] _0024Tm = _0024Hy(2);

	private static readonly List<GridOffset>[] _0024um = _0024Hy(3);

	private static readonly List<GridOffset>[] _0024Um = _0024Hy(4);

	private static readonly List<GridOffset>[] _0024vm = _0024Hy(5);

	private static readonly List<GridOffset>[] _0024Vm = _0024Hy(6);

	private static readonly List<GridOffset>[] _0024wm = _0024Hy(7);

	private static readonly List<GridOffset>[] _0024Wm = _0024Hy(8);

	private static readonly List<GridOffset>[] _0024xm = _0024Hy(9);

	private static readonly List<GridOffset>[] _0024Xm = _0024ny(1);

	private static readonly List<GridOffset>[] _0024ym = _0024ny(2);

	private static readonly List<GridOffset>[] _0024Ym = _0024ny(3);

	private static readonly List<GridOffset>[] _0024zm = _0024ny(4);

	private static readonly List<GridOffset>[] _0024Zm = _0024ny(5);

	private static readonly List<GridOffset>[] _0024aM = _0024ny(6);

	private static readonly List<GridOffset>[] _0024AM = _0024ny(7);

	private static readonly List<GridOffset>[] _0024bM = _0024ny(8);

	private static readonly List<GridOffset>[] _0024BM = _0024ny(9);

	private static readonly List<GridOffset>[] _0024cM = _0024jy(2, 3);

	private static readonly List<GridOffset>[] _0024CM = _0024jy(3, 3);

	private static readonly List<GridOffset>[] _0024dM = _0024jy(4, 3);

	private static readonly List<GridOffset>[] _0024DM = _0024jy(4, 5);

	private static readonly List<GridOffset>[] _0024eM = _0024jy(6, 3);

	private static readonly List<GridOffset>[] _0024EM = _0024jy(7, 3);

	private static readonly List<GridOffset>[] _0024fM = _0024jy(8, 3);

	private static readonly List<GridOffset>[] _0024FM = _0024jy(8, 5);

	private static readonly List<GridOffset>[] _0024gM = _0024jy(2, 5);

	private static readonly List<GridOffset>[] _0024GM = _0024jy(3, 5);

	private static readonly List<GridOffset>[] _0024hM = _0024jy(5, 3);

	private static readonly List<GridOffset>[] _0024HM = _0024jy(4, 19);

	private static readonly List<GridOffset>[] _0024iM = _0024jy(16, 3);

	private static readonly List<GridOffset>[] _0024IM = _0024jy(15, 33);

	private static readonly List<GridOffset>[] _0024jM = _0024jy(5, 5);

	private static readonly List<GridOffset>[] _0024JM = _0024jy(7, 7);

	private static readonly List<GridOffset>[] _0024kM = _0024Jy(4, 3, 2);

	private static readonly List<GridOffset>[] _0024KM = _0024Jy(5, 3, 2);

	private static readonly List<GridOffset>[] _0024lM = _0024Jy(6, 3, 2);

	private static readonly List<GridOffset>[] _0024LM = _0024Jy(7, 3, 2);

	private static readonly List<GridOffset>[] _0024mM = _0024ky(5, 3, 1);

	private static readonly List<GridOffset>[] _0024MM = _0024ky(6, 3, 1);

	private static readonly List<GridOffset>[] _0024nM = _0024ky(7, 3, 1);

	private static readonly List<GridOffset>[] _0024NM = _0024ky(4, 3, 1);

	private static readonly List<GridOffset> _0024oM = _0024Oy(1, 1, 1);

	private static readonly List<GridOffset> _0024OM = _0024Oy(1, 1, 2);

	private static readonly List<GridOffset> _0024pM = _0024Oy(1, 1, 3);

	private static readonly List<GridOffset> _0024PM = _0024Fy(5, 3);

	private static readonly List<GridOffset> _0024qM = _0024gy();

	private static readonly List<GridOffset> _0024QM = _0024py(7, 5);

	private static readonly List<GridOffset> _0024rM = _0024Py(7, 5);

	private static readonly List<GridOffset> _0024RM = _0024py(33, 15);

	private static readonly List<GridOffset> _0024sM = _0024Py(33, 15);

	private static readonly List<GridOffset> _0024SM = _0024py(1, 1);

	private static readonly List<GridOffset> _0024tM = _0024Py(1, 1);

	private static readonly List<GridOffset>[] _0024TM = _0024ry(1, 1);

	private static readonly List<GridOffset> _0024uM = _0024Iy(2);

	private static readonly List<GridOffset> _0024UM = _0024Iy(3);

	private static readonly List<GridOffset>[] _0024vM = _0024Ry(1, 3);

	private static readonly List<GridOffset>[] _0024VM = _0024Ry(2, 3);

	private static readonly List<GridOffset>[] _0024wM = _0024Ry(3, 3);

	private static readonly List<GridOffset>[] _0024WM = _0024Ry(4, 3);

	private static readonly List<GridOffset>[] _0024xM = _0024Ry(5, 3);

	private static readonly List<GridOffset>[] _0024XM = _0024Ry(6, 3);

	private static readonly List<GridOffset> _0024yM = _0024Uy();

	private static readonly List<GridOffset>[] _0024YM = _0024ty(1, 1);

	private static readonly List<GridOffset>[] _0024zM = _0024ty(1, 3);

	private static readonly List<GridOffset>[] _0024ZM = _0024ty(1, 5);

	private static readonly List<GridOffset>[] _0024an = _0024ty(1, 7);

	private static readonly List<GridOffset>[] _0024An = _0024ty(1, 9);

	private static readonly List<GridOffset>[] _0024bn = _0024ty(3, 1);

	private static readonly List<GridOffset>[] _0024Bn = _0024ty(5, 1);

	private static readonly List<GridOffset>[] _0024cn = _0024ty(7, 1);

	private static readonly List<GridOffset>[] _0024Cn = _0024ty(9, 1);

	private static readonly List<GridOffset>[] _0024dn = _0024uy(1);

	private static readonly List<GridOffset>[] _0024Dn = _0024uy(2);

	private static readonly List<GridOffset>[] _0024en = _0024uy(3);

	private static readonly List<GridOffset>[] _0024En = _0024uy(4);

	private static readonly List<GridOffset>[] _0024fn = _0024uy(5);

	private static readonly List<GridOffset>[] _0024Fn = _0024uy(6);

	private static readonly List<GridOffset>[] _0024gn = _0024uy(7);

	private static readonly List<GridOffset>[] _0024Gn = _0024uy(8);

	private static readonly List<GridOffset>[] _0024hn = _0024uy(9);

	private static readonly List<GridOffset>[] _0024Hn = _0024uy(10);

	private static readonly List<GridOffset>[] _0024in = _0024uy(11);

	private static readonly List<GridOffset>[] _0024In = _0024uy(12);

	private static readonly List<GridOffset>[] _0024jn = _0024Vy(10);

	private static readonly List<GridOffset>[] _0024Jn = _0024ly(1, 3);

	private static readonly List<GridOffset>[] _0024kn = _0024ly(2, 3);

	private static readonly List<GridOffset>[] _0024Kn = _0024ly(3, 3);

	private static readonly List<GridOffset>[] _0024ln = _0024ly(4, 3);

	private static readonly List<GridOffset>[] _0024Ln = _0024ly(5, 3);

	private static readonly List<GridOffset>[] _0024mn = _0024ly(6, 3);

	private static readonly List<GridOffset>[] _0024Mn = _0024ly(7, 3);

	public static IEnumerable<BattleGrid> _0024Ay(IBattleActorEnv _1, BattleGrid _1, BattleDir? _1, int _1, bool _1 = false)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_1);
		if (configDataBufRangeToForm != null)
		{
			return _0024by(_1, _1, _1, configDataBufRangeToForm.FormType, _1);
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	public static IEnumerable<BattleGrid> _0024by(IBattleActorEnv _1, BattleGrid _1, BattleDir? _1, SkillFormType _1, bool _1 = false)
	{
		if (_1 == SkillFormType.SkillFormType_All)
		{
			return _1._0024NUc();
		}
		ListUsePool<BattleGrid> listUsePool = _0024By(_1, _1, _1, _1, _1);
		List<BattleGrid> list = new List<BattleGrid>(listUsePool.Count);
		list.AddRange(listUsePool);
		listUsePool._0024Hf();
		return list;
	}

	public static ListUsePool<T> _0024By<T>(IGridEnv<T> _1, T _1, SkillFormType _1, BattleDir? _1 = null, bool _1 = false, bool _1 = false, int _1 = 0) where T : IGrid
	{
		ListUsePool<T> listUsePool = null;
		switch (_1)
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
		{
			List<GridOffset> list = _0024Cy(_1, _1, _1, _1, _1);
			if (list.Count == 0)
			{
				listUsePool = _1._0024oUc()._0024jf(1);
				listUsePool.Add(_1);
				break;
			}
			listUsePool = _1._0024oUc()._0024jf(list.Count);
			int num = _1._0024YZc();
			int num2 = _1._0024zZc();
			foreach (GridOffset item in list)
			{
				T val = _1._0024nUc(num + item.X, num2 + item.Y);
				if (val != null)
				{
					listUsePool.Add(val);
				}
			}
			break;
		}
		case SkillFormType.SkillFormType_All:
			listUsePool = _1._0024oUc()._0024jf(_1._0024NUc().Count());
			listUsePool.AddRange(_1._0024NUc());
			break;
		case SkillFormType.SkillFormType_SingleGridOrSelf:
		case SkillFormType.SkillFormType_SpecifiedTarget:
		case SkillFormType.SkillFormType_Rhombus0:
			listUsePool = _1._0024oUc()._0024jf(1);
			listUsePool.Add(_1);
			break;
		default:
			throw new ArgumentOutOfRangeException("formType", _1, null);
		case SkillFormType.SkillFormType_None:
			break;
		}
		return listUsePool;
	}

	public static ListUsePool<BattleGrid> _0024cy(IBattleActorEnv _1, BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		ListUsePool<BattleGrid> listUsePool = null;
		switch (_1)
		{
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
		{
			List<GridOffset> list = _0024dy(_1, _1);
			listUsePool = _1._0024lZC()._0024jf(list.Count);
			int x = _1._0024dH().m_x;
			int y = _1._0024dH().m_y;
			foreach (GridOffset item in list)
			{
				BattleGrid battleGrid = _1._0024nUc(x + item.X, y + item.Y);
				if (battleGrid != null)
				{
					listUsePool.Add(battleGrid);
				}
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("formType", _1, null);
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
			break;
		}
		return listUsePool;
	}

	public static List<GridOffset> _0024Cy(SkillFormType _1, BattleDir? _1, bool _1 = false, bool _1 = false, int _1 = 0)
	{
		List<GridOffset> result = _0024oL;
		switch (_1)
		{
		case SkillFormType.SkillFormType_Cross1:
			result = _0024OL;
			break;
		case SkillFormType.SkillFormType_Cross2:
			result = _0024pL;
			break;
		case SkillFormType.SkillFormType_Cross2to2:
			result = _0024PL;
			break;
		case SkillFormType.SkillFormType_Cross2to3:
			result = _0024qL;
			break;
		case SkillFormType.SkillFormType_Cross2to4:
			result = _0024QL;
			break;
		case SkillFormType.SkillFormType_Cross2to5:
			result = _0024rL;
			break;
		case SkillFormType.SkillFormType_Cross2to6:
			result = _0024RL;
			break;
		case SkillFormType.SkillFormType_Cross2to7:
			result = _0024sL;
			break;
		case SkillFormType.SkillFormType_Cross2to8:
			result = _0024SL;
			break;
		case SkillFormType.SkillFormType_Cross2to9:
			result = _0024tL;
			break;
		case SkillFormType.SkillFormType_Cross3:
			result = _0024TL;
			break;
		case SkillFormType.SkillFormType_Cross3to4:
			result = _0024uL;
			break;
		case SkillFormType.SkillFormType_Cross3to5:
			result = _0024UL;
			break;
		case SkillFormType.SkillFormType_Cross3to6:
			result = _0024vL;
			break;
		case SkillFormType.SkillFormType_Cross4:
			result = _0024VL;
			break;
		case SkillFormType.SkillFormType_Cross5:
			result = _0024wL;
			break;
		case SkillFormType.SkillFormType_Cross6:
			result = _0024WL;
			break;
		case SkillFormType.SkillFormType_Cross7:
			result = _0024xL;
			break;
		case SkillFormType.SkillFormType_Cross8:
			result = _0024XL;
			break;
		case SkillFormType.SkillFormType_Cross9:
			result = _0024yL;
			break;
		case SkillFormType.SkillFormType_Cross1to1:
			result = _0024YL;
			break;
		case SkillFormType.SkillFormType_Cross1to2:
			result = _0024zL;
			break;
		case SkillFormType.SkillFormType_Cross1to3:
			result = _0024ZL;
			break;
		case SkillFormType.SkillFormType_Cross1to4:
			result = _0024am;
			break;
		case SkillFormType.SkillFormType_Cross1to5:
			result = _0024Am;
			break;
		case SkillFormType.SkillFormType_Cross1to6:
			result = _0024bm;
			break;
		case SkillFormType.SkillFormType_Cross1to7:
			result = _0024Bm;
			break;
		case SkillFormType.SkillFormType_CrossMax:
			result = _0024cm;
			break;
		case SkillFormType.SkillFormType_Rhombus1:
			result = _0024Cm;
			break;
		case SkillFormType.SkillFormType_Rhombus2:
			result = _0024dm;
			break;
		case SkillFormType.SkillFormType_Rhombus3:
			result = _0024Dm;
			break;
		case SkillFormType.SkillFormType_Rhombus4:
			result = _0024em;
			break;
		case SkillFormType.SkillFormType_Rhombus5:
			result = _0024Em;
			break;
		case SkillFormType.SkillFormType_Rhombus6:
			result = _0024fm;
			break;
		case SkillFormType.SkillFormType_Rhombus7:
			result = _0024Fm;
			break;
		case SkillFormType.SkillFormType_Rhombus8:
			result = _0024gm;
			break;
		case SkillFormType.SkillFormType_Rhombus9:
			result = _0024Gm;
			break;
		case SkillFormType.SkillFormType_Rhombus1to1:
			result = _0024hm;
			break;
		case SkillFormType.SkillFormType_Rhombus1to2:
			result = _0024Hm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to2:
			result = _0024im;
			break;
		case SkillFormType.SkillFormType_Rhombus2to3:
			result = _0024Im;
			break;
		case SkillFormType.SkillFormType_Rhombus2to4:
			result = _0024jm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to5:
			result = _0024Jm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to6:
			result = _0024km;
			break;
		case SkillFormType.SkillFormType_Rhombus2to7:
			result = _0024Km;
			break;
		case SkillFormType.SkillFormType_Rhombus2to8:
			result = _0024lm;
			break;
		case SkillFormType.SkillFormType_Rhombus2to9:
			result = _0024Lm;
			break;
		case SkillFormType.SkillFormType_Square1:
			result = ((!(_1 & _1)) ? _0024mm : _0024Mm);
			break;
		case SkillFormType.SkillFormType_Square2:
			result = ((!(_1 & _1)) ? _0024Mm : _0024nm);
			break;
		case SkillFormType.SkillFormType_Square3:
			result = ((!(_1 & _1)) ? _0024nm : _0024Nm);
			break;
		case SkillFormType.SkillFormType_Square4:
			result = ((!(_1 & _1)) ? _0024Nm : _0024om);
			break;
		case SkillFormType.SkillFormType_Square5:
			result = _0024om;
			break;
		case SkillFormType.SkillFormType_Diagonal1:
			result = _0024Om;
			break;
		case SkillFormType.SkillFormType_Diagonal2:
			result = _0024pm;
			break;
		case SkillFormType.SkillFormType_Diagonal3:
			result = _0024Pm;
			break;
		case SkillFormType.SkillFormType_Diagonal4:
			result = _0024qm;
			break;
		case SkillFormType.SkillFormType_Diagonal5:
			result = _0024Qm;
			break;
		case SkillFormType.SkillFormType_Diagonal6:
			result = _0024rm;
			break;
		case SkillFormType.SkillFormType_Diagonal7:
			result = _0024Rm;
			break;
		case SkillFormType.SkillFormType_Diagonal8:
			result = _0024sm;
			break;
		case SkillFormType.SkillFormType_Diagonal9:
			result = _0024Sm;
			break;
		case SkillFormType.SkillFormType_Trident1:
			result = _0024tm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident2:
			result = _0024Tm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident3:
			result = _0024um[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident4:
			result = _0024Um[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident5:
			result = _0024vm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident6:
			result = _0024Vm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident7:
			result = _0024wm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident8:
			result = _0024Wm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Trident9:
			result = _0024xm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line1:
			result = _0024Xm[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line2:
			switch (_1)
			{
			case BattleDir.BattleDir_Up:
				result = _0024ym[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024ym[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024ym[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024ym[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line3:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line4:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line5:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line6:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line7:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line8:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line9:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line2by3:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line3by3:
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
			result = _0024CM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3:
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
			result = _0024dM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line4by5:
			result = _0024DM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3:
			result = _0024eM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3:
			result = _0024EM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line8by3:
			result = _0024fM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line8by5:
			result = _0024FM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line16by3:
			result = _0024iM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3NoLine1by3:
			result = _0024kM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line5by3NoLine1by3:
			result = _0024KM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3NoLine1by3:
			result = _0024lM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3NoLine1by3:
			result = _0024LM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line5by3NoLine5by1:
			result = _0024mM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3NoLine6by1:
			result = _0024MM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3NoLine7by1:
			result = _0024nM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3NoLine4by1:
			result = _0024NM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line2by5:
			switch (_1)
			{
			case BattleDir.BattleDir_Up:
				result = _0024gM[0];
				break;
			case BattleDir.BattleDir_Right:
				result = _0024gM[1];
				break;
			case BattleDir.BattleDir_Down:
				result = _0024gM[2];
				break;
			case BattleDir.BattleDir_Left:
				result = _0024gM[3];
				break;
			}
			break;
		case SkillFormType.SkillFormType_Line3by5:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line5by3:
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line4by19:
			switch (_1)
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
		case SkillFormType.SkillFormType_Dir:
		{
			int num = _1;
			if (_1)
			{
				num++;
			}
			result = _0024jn[num];
			break;
		}
		case SkillFormType.SkillFormType_GiantRange31:
			result = _0024oM;
			break;
		case SkillFormType.SkillFormType_GiantRange32:
			result = _0024OM;
			break;
		case SkillFormType.SkillFormType_GiantRange33:
			result = _0024pM;
			break;
		case SkillFormType.SkillFormType_Cross5by3:
			result = (_1 ? _0024qM : _0024PM);
			break;
		case SkillFormType.SkillFormType_BothSidesX7by5:
			result = _0024QM;
			break;
		case SkillFormType.SkillFormType_BothSidesY7by5:
			result = _0024rM;
			break;
		case SkillFormType.SkillFormType_Line15by33:
			result = _0024IM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line5by5:
			result = _0024jM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line7by7:
			result = _0024JM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_BothSidesX33by15:
			result = _0024RM;
			break;
		case SkillFormType.SkillFormType_BothSidesY33by15:
			result = _0024sM;
			break;
		case SkillFormType.SkillFormType_BothSidesX1by1:
			result = _0024SM;
			break;
		case SkillFormType.SkillFormType_BothSidesY1by1:
			result = _0024tM;
			break;
		case SkillFormType.SkillFormType_BothSides1by1:
			if (_1.HasValue)
			{
				result = _0024TM[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare2:
			result = _0024uM;
			break;
		case SkillFormType.SkillFormType_TheFirstQuadrantSquare3:
			result = _0024UM;
			break;
		case SkillFormType.SkillFormType_DirBothSides1by3:
			result = _0024vM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides2by3:
			result = _0024VM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides3by3:
			result = _0024wM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides4by3:
			result = _0024WM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides5by3:
			result = _0024xM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_DirBothSides6by3:
			result = _0024XM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_SevenStar:
			result = _0024yM;
			break;
		case SkillFormType.SkillFormType_Vertical1:
			result = _0024YM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Vertical3:
			result = _0024zM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Vertical5:
			result = _0024ZM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Vertical7:
			result = _0024an[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Vertical9:
			result = _0024An[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Parallel1:
			result = _0024YM[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Parallel3:
			result = _0024bn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Parallel5:
			result = _0024Bn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Parallel7:
			result = _0024cn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Parallel9:
			result = _0024Cn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_FanShaped1:
			if (_1.HasValue)
			{
				result = _0024dn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped2:
			if (_1.HasValue)
			{
				result = _0024Dn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped3:
			if (_1.HasValue)
			{
				result = _0024en[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped4:
			if (_1.HasValue)
			{
				result = _0024En[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped5:
			if (_1.HasValue)
			{
				result = _0024fn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped6:
			if (_1.HasValue)
			{
				result = _0024Fn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped7:
			if (_1.HasValue)
			{
				result = _0024gn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped8:
			if (_1.HasValue)
			{
				result = _0024Gn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped9:
			if (_1.HasValue)
			{
				result = _0024hn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped10:
			if (_1.HasValue)
			{
				result = _0024Hn[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped11:
			if (_1.HasValue)
			{
				result = _0024in[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_FanShaped12:
			if (_1.HasValue)
			{
				result = _0024In[(int)_1.Value];
			}
			break;
		case SkillFormType.SkillFormType_Line1by3Include:
			result = _0024Jn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line2by3Include:
			result = _0024kn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line3by3Include:
			result = _0024Kn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line4by3Include:
			result = _0024ln[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line5by3Include:
			result = _0024Ln[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line6by3Include:
			result = _0024mn[(int)_1.Value];
			break;
		case SkillFormType.SkillFormType_Line7by3Include:
			result = _0024Mn[(int)_1.Value];
			break;
		default:
			throw new ArgumentOutOfRangeException("formType", _1, null);
		case SkillFormType.SkillFormType_SingleGridOrSelf:
		case SkillFormType.SkillFormType_SpecifiedTarget:
			break;
		}
		return result;
	}

	public static List<GridOffset> _0024dy(SkillFormType _1, BattleDir? _1)
	{
		List<GridOffset> result = _0024oL;
		switch (_1)
		{
		case SkillFormType.SkillFormType_Line3by3ExtraLogicLine3by1:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line4by3ExtraLogicLine4by1:
			switch (_1)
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
		case SkillFormType.SkillFormType_Line5by3ExtraLogicLine5by1:
			switch (_1)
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
		default:
			throw new ArgumentOutOfRangeException("formType", _1, null);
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
			break;
		}
		return result;
	}

	private static List<GridOffset> _0024Dy(int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -_1; i <= _1; i++)
		{
			if (i <= 0)
			{
				for (int j = -(_1 + i); j <= _1 + i; j++)
				{
					list.Add(GridOffset._0024bf(i, j));
				}
			}
			else
			{
				for (int k = i - _1; k <= _1 - i; k++)
				{
					list.Add(GridOffset._0024bf(i, k));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024ey(int _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -_1; i <= _1; i++)
		{
			if (i <= 0)
			{
				for (int j = -(_1 + i); j <= _1 + i; j++)
				{
					if (Math.Abs(i) + Math.Abs(j) >= _1)
					{
						list.Add(GridOffset._0024bf(i, j));
					}
				}
				continue;
			}
			for (int k = i - _1; k <= _1 - i; k++)
			{
				if (Math.Abs(i) + Math.Abs(k) >= _1)
				{
					list.Add(GridOffset._0024bf(i, k));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Ey(int _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		if (_1 == 0)
		{
			list.Add(GridOffset._0024bf(0, 0));
		}
		for (int i = _1; i <= _1; i++)
		{
			if (i != 0)
			{
				list.Add(GridOffset._0024bf(i, 0));
				list.Add(GridOffset._0024bf(-i, 0));
				list.Add(GridOffset._0024bf(0, i));
				list.Add(GridOffset._0024bf(0, -i));
			}
		}
		return list;
	}

	private static List<GridOffset> _0024fy(int _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		int num = _1 - 1 >> 1;
		for (int i = 0; i <= _1; i++)
		{
			for (int j = 0; j <= num; j++)
			{
				list.Add(GridOffset._0024bf(i, j));
				if (j > 0)
				{
					list.Add(GridOffset._0024bf(i, -j));
				}
				if (i > 0)
				{
					list.Add(GridOffset._0024bf(-i, j));
					if (j > 0)
					{
						list.Add(GridOffset._0024bf(-i, -j));
					}
				}
			}
			if (i <= num)
			{
				continue;
			}
			for (int k = 0; k <= num; k++)
			{
				list.Add(GridOffset._0024bf(k, i));
				list.Add(GridOffset._0024bf(k, -i));
				if (k > 0)
				{
					list.Add(GridOffset._0024bf(-k, i));
					list.Add(GridOffset._0024bf(-k, -i));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Fy(int _1, int _1)
	{
		return _0024fy(_1, _1);
	}

	private static List<GridOffset> _0024gy()
	{
		List<GridOffset> list = _0024Fy(6, 3);
		list.RemoveAll((GridOffset gridOffset) => Math.Abs(gridOffset.X) <= 1 && Math.Abs(gridOffset.Y) <= 1);
		return list;
	}

	private static List<GridOffset> _0024Gy(int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -_1; i <= _1; i++)
		{
			for (int j = -_1; j <= _1; j++)
			{
				list.Add(GridOffset._0024bf(i, j));
			}
		}
		return list;
	}

	private static List<GridOffset> _0024hy(int _1)
	{
		List<GridOffset> list = new List<GridOffset>(_1 * 4);
		for (int i = 1; i <= _1; i++)
		{
			list.Add(GridOffset._0024bf(i, i));
			list.Add(GridOffset._0024bf(-i, i));
			list.Add(GridOffset._0024bf(i, -i));
			list.Add(GridOffset._0024bf(-i, -i));
		}
		return list;
	}

	private static List<GridOffset>[] _0024Hy(int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024iy(_1, BattleDir.BattleDir_Up),
			_0024iy(_1, BattleDir.BattleDir_Right),
			_0024iy(_1, BattleDir.BattleDir_Down),
			_0024iy(_1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024iy(int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>(_1 * 3);
		for (int i = 1; i <= _1; i++)
		{
			switch (_1)
			{
			case BattleDir.BattleDir_Up:
				list.Add(GridOffset._0024bf(0, i));
				list.Add(GridOffset._0024bf(-i, i));
				list.Add(GridOffset._0024bf(i, i));
				break;
			case BattleDir.BattleDir_Right:
				list.Add(GridOffset._0024bf(i, 0));
				list.Add(GridOffset._0024bf(i, i));
				list.Add(GridOffset._0024bf(i, -i));
				break;
			case BattleDir.BattleDir_Down:
				list.Add(GridOffset._0024bf(0, -i));
				list.Add(GridOffset._0024bf(i, -i));
				list.Add(GridOffset._0024bf(-i, -i));
				break;
			case BattleDir.BattleDir_Left:
				list.Add(GridOffset._0024bf(-i, 0));
				list.Add(GridOffset._0024bf(-i, -i));
				list.Add(GridOffset._0024bf(-i, i));
				break;
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Iy(int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = 0; i < _1; i++)
		{
			for (int j = 0; j < _1; j++)
			{
				list.Add(GridOffset._0024bf(i, j));
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024jy(int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024Ky(_1, _1, BattleDir.BattleDir_Up),
			_0024Ky(_1, _1, BattleDir.BattleDir_Right),
			_0024Ky(_1, _1, BattleDir.BattleDir_Down),
			_0024Ky(_1, _1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset>[] _0024Jy(int _1, int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024my(_1, _1, BattleDir.BattleDir_Up, _1),
			_0024my(_1, _1, BattleDir.BattleDir_Right, _1),
			_0024my(_1, _1, BattleDir.BattleDir_Down, _1),
			_0024my(_1, _1, BattleDir.BattleDir_Left, _1)
		};
	}

	private static List<GridOffset>[] _0024ky(int _1, int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024My(_1, _1, BattleDir.BattleDir_Up, _1),
			_0024My(_1, _1, BattleDir.BattleDir_Right, _1),
			_0024My(_1, _1, BattleDir.BattleDir_Down, _1),
			_0024My(_1, _1, BattleDir.BattleDir_Left, _1)
		};
	}

	private static List<GridOffset> _0024Ky(int _1, int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(_1 / 2); i <= _1 / 2; i++)
		{
			for (int j = 1; j <= _1; j++)
			{
				switch (_1)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024ly(int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024Ly(_1, _1, BattleDir.BattleDir_Up),
			_0024Ly(_1, _1, BattleDir.BattleDir_Right),
			_0024Ly(_1, _1, BattleDir.BattleDir_Down),
			_0024Ly(_1, _1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Ly(int _1, int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(_1 / 2); i <= _1 / 2; i++)
		{
			for (int j = 0; j < _1; j++)
			{
				switch (_1)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024my(int _1, int _1, BattleDir _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(_1 / 2); i <= _1 / 2; i++)
		{
			for (int j = _1; j <= _1; j++)
			{
				switch (_1)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024My(int _1, int _1, BattleDir _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		_1 = Math.Abs(_1);
		for (int i = -(_1 / 2); i <= _1 / 2; i++)
		{
			if (i >= -(_1 / 2) && i <= _1 / 2)
			{
				continue;
			}
			for (int j = 1; j <= _1; j++)
			{
				switch (_1)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024ny(int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024Ny(_1, BattleDir.BattleDir_Up),
			_0024Ny(_1, BattleDir.BattleDir_Right),
			_0024Ny(_1, BattleDir.BattleDir_Down),
			_0024Ny(_1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Ny(int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = 1; i <= _1; i++)
		{
			switch (_1)
			{
			case BattleDir.BattleDir_Up:
				list.Add(GridOffset._0024bf(0, i));
				break;
			case BattleDir.BattleDir_Right:
				list.Add(GridOffset._0024bf(i, 0));
				break;
			case BattleDir.BattleDir_Down:
				list.Add(GridOffset._0024bf(0, -i));
				break;
			case BattleDir.BattleDir_Left:
				list.Add(GridOffset._0024bf(-i, 0));
				break;
			}
		}
		return list;
	}

	private static List<GridOffset> _0024oy(int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -_1; i <= _1; i++)
		{
			for (int j = -_1; j <= _1; j++)
			{
				list.Add(GridOffset._0024bf(i, j));
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Oy(int _1, int _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		int num = _1 + _1;
		int num2 = _1 + _1;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num2; j <= num2; j++)
			{
				if ((Math.Abs(i) > _1 || Math.Abs(j) > _1) && Math.Abs(i) - _1 + Math.Abs(j) - _1 <= _1)
				{
					list.Add(GridOffset._0024bf(i, j));
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024py(int _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Right));
		list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Left));
		return list;
	}

	private static List<GridOffset> _0024Py(int _1, int _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Up));
		list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Down));
		return list;
	}

	private static List<GridOffset> _0024qy(int _1, int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		switch (_1)
		{
		case BattleDir.BattleDir_Right:
		case BattleDir.BattleDir_Left:
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Up));
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Down));
			break;
		case BattleDir.BattleDir_Up:
		case BattleDir.BattleDir_Down:
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Right));
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Left));
			break;
		}
		return list;
	}

	private static List<GridOffset> _0024Qy(int _1, int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		switch (_1)
		{
		case BattleDir.BattleDir_Right:
		case BattleDir.BattleDir_Left:
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Left));
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Right));
			break;
		case BattleDir.BattleDir_Up:
		case BattleDir.BattleDir_Down:
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Up));
			list.AddRange(_0024Ky(_1, _1, BattleDir.BattleDir_Down));
			break;
		}
		return list;
	}

	private static List<GridOffset>[] _0024ry(int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024qy(_1, _1, BattleDir.BattleDir_Up),
			_0024qy(_1, _1, BattleDir.BattleDir_Right),
			_0024qy(_1, _1, BattleDir.BattleDir_Down),
			_0024qy(_1, _1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset>[] _0024Ry(int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024Qy(_1, _1, BattleDir.BattleDir_Up),
			_0024Qy(_1, _1, BattleDir.BattleDir_Right),
			_0024Qy(_1, _1, BattleDir.BattleDir_Down),
			_0024Qy(_1, _1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024sy(int _1, int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = -(_1 / 2); i <= _1 / 2; i++)
		{
			for (int j = -(_1 / 2); j <= _1 / 2; j++)
			{
				switch (_1)
				{
				case BattleDir.BattleDir_Up:
					list.Add(GridOffset._0024bf(i, j));
					break;
				case BattleDir.BattleDir_Right:
					list.Add(GridOffset._0024bf(j, i));
					break;
				case BattleDir.BattleDir_Down:
					list.Add(GridOffset._0024bf(i, -j));
					break;
				case BattleDir.BattleDir_Left:
					list.Add(GridOffset._0024bf(-j, i));
					break;
				}
			}
		}
		return list;
	}

	private static List<GridOffset> _0024Sy(int _1, int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		list.AddRange(_0024sy(_1, _1, _1));
		return list;
	}

	private static List<GridOffset>[] _0024ty(int _1, int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024Sy(_1, _1, BattleDir.BattleDir_Up),
			_0024Sy(_1, _1, BattleDir.BattleDir_Right),
			_0024Sy(_1, _1, BattleDir.BattleDir_Down),
			_0024Sy(_1, _1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Ty(int _1, BattleDir _1)
	{
		List<GridOffset> list = new List<GridOffset>();
		for (int i = 0; i < _1; i++)
		{
			int num = i;
			switch (_1)
			{
			case BattleDir.BattleDir_Up:
			{
				for (int m = -num; m <= num; m++)
				{
					list.Add(GridOffset._0024bf(m, i));
				}
				break;
			}
			case BattleDir.BattleDir_Right:
			{
				for (int k = -num; k <= num; k++)
				{
					list.Add(GridOffset._0024bf(i, k));
				}
				break;
			}
			case BattleDir.BattleDir_Down:
			{
				for (int l = -num; l <= num; l++)
				{
					list.Add(GridOffset._0024bf(l, -i));
				}
				break;
			}
			case BattleDir.BattleDir_Left:
			{
				for (int j = -num; j <= num; j++)
				{
					list.Add(GridOffset._0024bf(-i, j));
				}
				break;
			}
			}
		}
		return list;
	}

	private static List<GridOffset>[] _0024uy(int _1)
	{
		return new List<GridOffset>[4]
		{
			_0024Ty(_1, BattleDir.BattleDir_Up),
			_0024Ty(_1, BattleDir.BattleDir_Right),
			_0024Ty(_1, BattleDir.BattleDir_Down),
			_0024Ty(_1, BattleDir.BattleDir_Left)
		};
	}

	private static List<GridOffset> _0024Uy()
	{
		return new List<GridOffset>
		{
			GridOffset._0024bf(-1, -1),
			GridOffset._0024bf(0, -1),
			GridOffset._0024bf(1, -1),
			GridOffset._0024bf(1, 0),
			GridOffset._0024bf(0, 1),
			GridOffset._0024bf(-1, 2),
			GridOffset._0024bf(-1, 3)
		};
	}

	private static List<GridOffset> _0024vy(int _1)
	{
		return new List<GridOffset>
		{
			GridOffset._0024bf(0, _1),
			GridOffset._0024bf(0, -_1),
			GridOffset._0024bf(-_1, 0),
			GridOffset._0024bf(_1, 0)
		};
	}

	private static List<GridOffset>[] _0024Vy(int _1)
	{
		List<GridOffset>[] array = new List<GridOffset>[_1];
		for (int i = 1; i <= _1; i++)
		{
			array[i - 1] = _0024vy(i);
		}
		return array;
	}
}

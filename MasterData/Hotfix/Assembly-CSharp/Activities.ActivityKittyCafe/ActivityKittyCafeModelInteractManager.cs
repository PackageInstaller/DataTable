using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafeModelInteractManager : ActivityKittyCafeManagerBase
{
	private Dictionary<uint, uint> BIBLBAFNILJ;

	private Dictionary<uint, List<ActivityKittyCafeModel>> EGNEKDIGLFN;

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		CJDAGIKFFBL();
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
	}

	public override void HDHBPLBCFEH()
	{
		base.HDHBPLBCFEH();
		OMEFNLPPNKC();
	}

	public void DEKAIGJBKGK(ActivityKittyCafeModel GIPMCPJCEIM, ActivityKittyCafeModel KKCFBHOKALP)
	{
		if (null == GIPMCPJCEIM || null == KKCFBHOKALP)
		{
			if (null == GIPMCPJCEIM)
			{
				Debug.LogError("mylog: 交互出错： null == activityModel ： " + (null == GIPMCPJCEIM));
			}
		}
		else if (KKCFBHOKALP.AFBJKPILLPH == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			BIBLBAFNILJ.TryGetValue(KKCFBHOKALP.FFBPLOIDHDG, out var value);
			if (value != 0)
			{
				BIBLBAFNILJ.Remove(KKCFBHOKALP.FFBPLOIDHDG);
			}
		}
		else
		{
			if (KKCFBHOKALP.AFBJKPILLPH != MFACDEPEBID.IKBIGNDINKH.Article)
			{
				return;
			}
			ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = KKCFBHOKALP as ActivityKittycafe2ArticleModel;
			EGNEKDIGLFN.TryGetValue(KKCFBHOKALP.FFBPLOIDHDG, out var value2);
			if (value2 == null || null == activityKittycafe2ArticleModel)
			{
				return;
			}
			if (!activityKittycafe2ArticleModel.CanMultiAvatar)
			{
				EGNEKDIGLFN.Remove(KKCFBHOKALP.FFBPLOIDHDG);
			}
			else if (value2.Contains(GIPMCPJCEIM))
			{
				value2.Remove(GIPMCPJCEIM);
				if (value2.Count == 0)
				{
					EGNEKDIGLFN.Remove(KKCFBHOKALP.FFBPLOIDHDG);
				}
			}
		}
	}

	public ActivityKittyCafeModelInteractManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void CJDAGIKFFBL()
	{
		if (BIBLBAFNILJ != null)
		{
			BIBLBAFNILJ.Clear();
		}
		if (EGNEKDIGLFN != null)
		{
			EGNEKDIGLFN.Clear();
		}
	}

	public bool NBNJFGBNCHF(ActivityKittyCafeModel GIPMCPJCEIM, out ActivityKittyCafeModel OLKHODEOIHJ)
	{
		OLKHODEOIHJ = null;
		bool flag = false;
		GPHLJDBLFEG gPHLJDBLFEG = GIPMCPJCEIM.BGEKJGFPAPK();
		if (gPHLJDBLFEG != null)
		{
			ActivityKittyCafeModel activityKittyCafeModel = (OLKHODEOIHJ = gPHLJDBLFEG.OLKHODEOIHJ);
			if (null != activityKittyCafeModel)
			{
				flag = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelInteractManager.KLLEFMKBLHA(GIPMCPJCEIM, activityKittyCafeModel);
				if (flag)
				{
					GPHLJDBLFEG gPHLJDBLFEG2 = activityKittyCafeModel.BGEKJGFPAPK();
					gPHLJDBLFEG.MIOHMFJJOON = true;
					GIPMCPJCEIM.NLGPDOJKAFN(gPHLJDBLFEG);
					if (gPHLJDBLFEG2 != null)
					{
						gPHLJDBLFEG2.MIOHMFJJOON = false;
						activityKittyCafeModel.NLGPDOJKAFN(gPHLJDBLFEG2);
					}
				}
			}
			else if (gPHLJDBLFEG.AIACIGEOBAP.KGPAJGNMILN != 1 && gPHLJDBLFEG.AIACIGEOBAP.KGPAJGNMILN != 2)
			{
				GIPMCPJCEIM.NLGPDOJKAFN(gPHLJDBLFEG);
				flag = true;
			}
		}
		return flag;
	}

	public void OMEFNLPPNKC()
	{
		BIBLBAFNILJ = new Dictionary<uint, uint>();
		EGNEKDIGLFN = new Dictionary<uint, List<ActivityKittyCafeModel>>();
	}

	public int HMKPNMDKPFJ(ActivityKittyCafeModel GIPMCPJCEIM)
	{
		if (GIPMCPJCEIM.AFBJKPILLPH == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			uint num = GIPMCPJCEIM.FFBPLOIDHDG;
			if (BIBLBAFNILJ.ContainsValue(num) || BIBLBAFNILJ.ContainsKey(num))
			{
				return 1;
			}
		}
		if (EGNEKDIGLFN.ContainsKey(GIPMCPJCEIM.FFBPLOIDHDG))
		{
			return 1;
		}
		foreach (KeyValuePair<uint, List<ActivityKittyCafeModel>> item in EGNEKDIGLFN)
		{
			foreach (ActivityKittyCafeModel item2 in item.Value)
			{
				if (item2.FFBPLOIDHDG == GIPMCPJCEIM.FFBPLOIDHDG)
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public bool KLLEFMKBLHA(ActivityKittyCafeModel GIPMCPJCEIM, ActivityKittyCafeModel KKCFBHOKALP)
	{
		if (null == GIPMCPJCEIM || null == KKCFBHOKALP)
		{
			if (null == GIPMCPJCEIM)
			{
				Debug.LogError("mylog: 交互出错： null == activityModel ： " + (null == GIPMCPJCEIM));
			}
			return false;
		}
		if (KKCFBHOKALP.AFBJKPILLPH == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			BIBLBAFNILJ.TryGetValue(KKCFBHOKALP.FFBPLOIDHDG, out var value);
			if (value != 0)
			{
				ActivityKittyCafeModel activityKittyCafeModel = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IHLMGPCNGDN(value);
				Debug.LogError($"mylog: {GIPMCPJCEIM.LOFOELMBDBM}:{GIPMCPJCEIM.FFBPLOIDHDG}与{KKCFBHOKALP.LOFOELMBDBM}:{KKCFBHOKALP.FFBPLOIDHDG}交互出错" + $"：正在与{activityKittyCafeModel.LOFOELMBDBM}:{activityKittyCafeModel.FFBPLOIDHDG}交互");
				return false;
			}
			BIBLBAFNILJ.Add(KKCFBHOKALP.FFBPLOIDHDG, GIPMCPJCEIM.FFBPLOIDHDG);
			return true;
		}
		if (KKCFBHOKALP.AFBJKPILLPH == MFACDEPEBID.IKBIGNDINKH.Article)
		{
			ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = KKCFBHOKALP as ActivityKittycafe2ArticleModel;
			EGNEKDIGLFN.TryGetValue(KKCFBHOKALP.FFBPLOIDHDG, out var value2);
			if (value2 != null)
			{
				if (!activityKittycafe2ArticleModel.CanMultiAvatar)
				{
					Debug.LogError($"mylog:{activityKittycafe2ArticleModel.LOFOELMBDBM}:{activityKittycafe2ArticleModel.FFBPLOIDHDG}不能多人交互");
					return false;
				}
				if (value2.Contains(GIPMCPJCEIM))
				{
					Debug.LogError($"mylog:{activityKittycafe2ArticleModel.LOFOELMBDBM}:{activityKittycafe2ArticleModel.FFBPLOIDHDG}已经在交互了{GIPMCPJCEIM.LOFOELMBDBM}:{GIPMCPJCEIM.FFBPLOIDHDG}");
					return false;
				}
				value2.Add(GIPMCPJCEIM);
				return true;
			}
			value2 = new List<ActivityKittyCafeModel>();
			value2.Add(GIPMCPJCEIM);
			EGNEKDIGLFN.Add(KKCFBHOKALP.FFBPLOIDHDG, value2);
			return true;
		}
		return false;
	}
}

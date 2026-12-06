using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class ECFMPNHKMBF
{
	private static Dictionary<uint, Stack<EventArgs>> FLMHLMIJBFF = new Dictionary<uint, Stack<EventArgs>>(128);

	private static global::CCGMLMLFIAH<T1, T2, T3, T4> OEAKDHDOBMI<T1, T2, T3, T4>(uint IHCHOJFOAAJ, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA, T3 KPALCFEGDLB, T4 HKMNNBECIKG)
	{
		EventArgs FJOHFBDLKDH = null;
		if (JGONLABMKHB(IHCHOJFOAAJ, out FJOHFBDLKDH))
		{
			if (FJOHFBDLKDH is global::CCGMLMLFIAH<T1, T2, T3, T4> cCGMLMLFIAH)
			{
				cCGMLMLFIAH.EIJHCFIFEOE = CBEPKGCGNMF;
				cCGMLMLFIAH.MOMDNMIEKKE = AEGNOJDEGMA;
				cCGMLMLFIAH.PNKOHEKIGCP = KPALCFEGDLB;
				cCGMLMLFIAH.ICEANNMBOCO = HKMNNBECIKG;
				return cCGMLMLFIAH;
			}
			LoggerHelper.Error("[DZ_LOG_EVENT] 参数错误");
		}
		return new global::CCGMLMLFIAH<T1, T2, T3, T4>(CBEPKGCGNMF, AEGNOJDEGMA, KPALCFEGDLB, HKMNNBECIKG);
	}

	public static void GIDEHOJLNNB<T1, T2, T3>(uint IHCHOJFOAAJ, object KLEKEKBHFIK, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA, T3 KPALCFEGDLB)
	{
		try
		{
			global::DIHDJLFINGP<T1, T2, T3> dIHDJLFINGP = OEAKDHDOBMI(IHCHOJFOAAJ, CBEPKGCGNMF, AEGNOJDEGMA, KPALCFEGDLB);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHCHOJFOAAJ, KLEKEKBHFIK, dIHDJLFINGP);
			DKFGGMGIDHM(IHCHOJFOAAJ, dIHDJLFINGP);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			LoggerHelper.Error(ex.StackTrace);
		}
	}

	public static void GIDEHOJLNNB<T1, T2, T3, T4>(uint IHCHOJFOAAJ, object KLEKEKBHFIK, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA, T3 KPALCFEGDLB, T4 HKMNNBECIKG)
	{
		try
		{
			global::CCGMLMLFIAH<T1, T2, T3, T4> cCGMLMLFIAH = OEAKDHDOBMI(IHCHOJFOAAJ, CBEPKGCGNMF, AEGNOJDEGMA, KPALCFEGDLB, HKMNNBECIKG);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHCHOJFOAAJ, KLEKEKBHFIK, cCGMLMLFIAH);
			DKFGGMGIDHM(IHCHOJFOAAJ, cCGMLMLFIAH);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			LoggerHelper.Error(ex.StackTrace);
		}
	}

	private static void DKFGGMGIDHM<T1, T2>(uint IHCHOJFOAAJ, global::HBACLKNINLB<T1, T2> FJOHFBDLKDH)
	{
		FJOHFBDLKDH.AECELAKDEKL();
		MAOLIEABJFA(IHCHOJFOAAJ, FJOHFBDLKDH);
	}

	private static global::HBACLKNINLB<T1, T2> OEAKDHDOBMI<T1, T2>(uint IHCHOJFOAAJ, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA)
	{
		EventArgs FJOHFBDLKDH = null;
		if (JGONLABMKHB(IHCHOJFOAAJ, out FJOHFBDLKDH))
		{
			if (FJOHFBDLKDH is global::HBACLKNINLB<T1, T2> hBACLKNINLB)
			{
				hBACLKNINLB.EIJHCFIFEOE = CBEPKGCGNMF;
				hBACLKNINLB.MOMDNMIEKKE = AEGNOJDEGMA;
				return hBACLKNINLB;
			}
			LoggerHelper.Error("[DZ_LOG_EVENT] 参数错误");
		}
		return new global::HBACLKNINLB<T1, T2>(CBEPKGCGNMF, AEGNOJDEGMA);
	}

	public static void GIDEHOJLNNB<T1, T2>(uint IHCHOJFOAAJ, object KLEKEKBHFIK, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA)
	{
		try
		{
			global::HBACLKNINLB<T1, T2> hBACLKNINLB = OEAKDHDOBMI(IHCHOJFOAAJ, CBEPKGCGNMF, AEGNOJDEGMA);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHCHOJFOAAJ, KLEKEKBHFIK, hBACLKNINLB);
			DKFGGMGIDHM(IHCHOJFOAAJ, hBACLKNINLB);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			LoggerHelper.Error(ex.StackTrace);
		}
	}

	private static void DKFGGMGIDHM<T1, T2, T3, T4>(uint IHCHOJFOAAJ, global::CCGMLMLFIAH<T1, T2, T3, T4> FJOHFBDLKDH)
	{
		FJOHFBDLKDH.AECELAKDEKL();
		MAOLIEABJFA(IHCHOJFOAAJ, FJOHFBDLKDH);
	}

	private static global::DIHDJLFINGP<T1, T2, T3> OEAKDHDOBMI<T1, T2, T3>(uint IHCHOJFOAAJ, T1 CBEPKGCGNMF, T2 AEGNOJDEGMA, T3 KPALCFEGDLB)
	{
		EventArgs FJOHFBDLKDH = null;
		if (JGONLABMKHB(IHCHOJFOAAJ, out FJOHFBDLKDH))
		{
			if (FJOHFBDLKDH is global::DIHDJLFINGP<T1, T2, T3> dIHDJLFINGP)
			{
				dIHDJLFINGP.EIJHCFIFEOE = CBEPKGCGNMF;
				dIHDJLFINGP.MOMDNMIEKKE = AEGNOJDEGMA;
				dIHDJLFINGP.PNKOHEKIGCP = KPALCFEGDLB;
				return dIHDJLFINGP;
			}
			LoggerHelper.Error("[DZ_LOG_EVENT] 参数错误");
		}
		return new global::DIHDJLFINGP<T1, T2, T3>(CBEPKGCGNMF, AEGNOJDEGMA, KPALCFEGDLB);
	}

	private static global::IEOFLKGMMCH<T1> OEAKDHDOBMI<T1>(uint IHCHOJFOAAJ, T1 CBEPKGCGNMF)
	{
		EventArgs FJOHFBDLKDH = null;
		if (JGONLABMKHB(IHCHOJFOAAJ, out FJOHFBDLKDH))
		{
			if (FJOHFBDLKDH is global::IEOFLKGMMCH<T1> iEOFLKGMMCH)
			{
				iEOFLKGMMCH.EIJHCFIFEOE = CBEPKGCGNMF;
				return iEOFLKGMMCH;
			}
			LoggerHelper.Error("[DZ_LOG_EVENT] 参数错误");
		}
		return new global::IEOFLKGMMCH<T1>(CBEPKGCGNMF);
	}

	public static void GIDEHOJLNNB<T1>(uint IHCHOJFOAAJ, object KLEKEKBHFIK, T1 CBEPKGCGNMF)
	{
		try
		{
			global::IEOFLKGMMCH<T1> iEOFLKGMMCH = OEAKDHDOBMI(IHCHOJFOAAJ, CBEPKGCGNMF);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHCHOJFOAAJ, KLEKEKBHFIK, iEOFLKGMMCH);
			DKFGGMGIDHM(IHCHOJFOAAJ, iEOFLKGMMCH);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
			LoggerHelper.Error(ex.StackTrace);
		}
	}

	private static void MAOLIEABJFA(uint IHCHOJFOAAJ, EventArgs FJOHFBDLKDH)
	{
		if (!FLMHLMIJBFF.ContainsKey(IHCHOJFOAAJ))
		{
			FLMHLMIJBFF.Add(IHCHOJFOAAJ, new Stack<EventArgs>());
		}
		FLMHLMIJBFF.get_Item(IHCHOJFOAAJ).Push(FJOHFBDLKDH);
	}

	private static void DKFGGMGIDHM<T1, T2, T3>(uint IHCHOJFOAAJ, global::DIHDJLFINGP<T1, T2, T3> FJOHFBDLKDH)
	{
		FJOHFBDLKDH.AECELAKDEKL();
		MAOLIEABJFA(IHCHOJFOAAJ, FJOHFBDLKDH);
	}

	public ECFMPNHKMBF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static bool JGONLABMKHB(uint IHCHOJFOAAJ, out EventArgs FJOHFBDLKDH)
	{
		if (!FLMHLMIJBFF.ContainsKey(IHCHOJFOAAJ))
		{
			FLMHLMIJBFF.Add(IHCHOJFOAAJ, new Stack<EventArgs>());
		}
		FJOHFBDLKDH = null;
		Stack<EventArgs> stack = FLMHLMIJBFF.get_Item(IHCHOJFOAAJ);
		if (stack.Count > 0)
		{
			FJOHFBDLKDH = stack.Pop();
			return true;
		}
		return false;
	}

	private static void DKFGGMGIDHM<T1>(uint IHCHOJFOAAJ, global::IEOFLKGMMCH<T1> FJOHFBDLKDH)
	{
		FJOHFBDLKDH.AECELAKDEKL();
		MAOLIEABJFA(IHCHOJFOAAJ, FJOHFBDLKDH);
	}
}

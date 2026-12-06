using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class MCJBDEFFFFH
{
	private int KOBIBDLPDPG;

	private AJKNCHEJGEA NNPHKLFJIOC;

	private Action GMIIOFMJMEL;

	public void AKGOOCLOIPL(uint LBDGPDDJFGL)
	{
		int num = AJPIGLEMODD.LAIKHDFKOJI(LBDGPDDJFGL);
		if (num > 0)
		{
			DEFEKKEHDBE(num);
		}
	}

	private void MFFLBJADBFF(object NAPOICNDPCB)
	{
		PCIKKIOHMNI();
		GMIIOFMJMEL?.Invoke();
	}

	public MCJBDEFFFFH()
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

	public void AKGOOCLOIPL(IList<uint> KBBPAHNHHLC)
	{
		int num = 0;
		foreach (uint item in KBBPAHNHHLC)
		{
			int num2 = AJPIGLEMODD.LAIKHDFKOJI(item);
			if (num2 > 0)
			{
				num = ((num <= 0) ? num2 : Mathf.Min(num2, num));
			}
		}
		if (num > 0)
		{
			DEFEKKEHDBE(num);
		}
	}

	public void FFPMIIBKNHD(Action JJKNCOLEFOO)
	{
		GMIIOFMJMEL = JJKNCOLEFOO;
	}

	public void GCOIBHGFMOC()
	{
		PCIKKIOHMNI();
	}

	private void DEFEKKEHDBE(int MKIFCLNNKBI)
	{
		if (KOBIBDLPDPG > 0 && MKIFCLNNKBI >= KOBIBDLPDPG)
		{
			return;
		}
		int num = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		KOBIBDLPDPG = MKIFCLNNKBI;
		if (KOBIBDLPDPG > num)
		{
			if (NNPHKLFJIOC != null && !NNPHKLFJIOC.LLLONELJNAG)
			{
				NNPHKLFJIOC.ACKDNDALPJL(KOBIBDLPDPG - num);
			}
			else
			{
				NNPHKLFJIOC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(KOBIBDLPDPG - num, MFFLBJADBFF);
			}
		}
	}

	public void PCIKKIOHMNI()
	{
		if (NNPHKLFJIOC != null)
		{
			NNPHKLFJIOC.OFCHJEBIIKP();
			NNPHKLFJIOC = null;
		}
		KOBIBDLPDPG = 0;
	}
}

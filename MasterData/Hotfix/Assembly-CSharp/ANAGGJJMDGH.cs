using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class ANAGGJJMDGH
{
	private sealed class GLPAKNNCIOA : IEqualityComparer<COGIONIMADL>
	{
		public bool Equals(COGIONIMADL MDLJCPCEJCM, COGIONIMADL JNMGEKPDOCF)
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public int GetHashCode(COGIONIMADL BPNAMLNEDMJ)
		{
			return RuntimeHelpers.GetHashCode(BPNAMLNEDMJ);
		}

		public GLPAKNNCIOA()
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
	}

	private readonly Dictionary<COGIONIMADL, FCGINMMMJKK> CEAIHOFKPCB = new Dictionary<COGIONIMADL, FCGINMMMJKK>(new GLPAKNNCIOA());

	private readonly List<FCGINMMMJKK> LANACNFFKLJ = new List<FCGINMMMJKK>();

	private readonly List<COGIONIMADL> DMCLJIJNJHO = new List<COGIONIMADL>();

	private readonly Action<string> DGFGIINCJGD;

	private COGIONIMADL LFNIJGIAKIE;

	private int FCDLHOCHGMD;

	public void DAEDLODJOIK()
	{
		if (LFNIJGIAKIE != null)
		{
			EABHECJFLJJ("片段结束时技能数量不足");
		}
	}

	public COGIONIMADL GIDBJMBCCAL(COGIONIMADL PMPFKPHJBBP)
	{
		if (PMPFKPHJBBP == null)
		{
			throw new ArgumentNullException("frame");
		}
		if (PMPFKPHJBBP.BMNIEEOHEIA == COGIONIMADL.BDFOENPGMKI.EventSalvoFire)
		{
			if (LFNIJGIAKIE != null)
			{
				EABHECJFLJJ("出现嵌套齐射标记");
				return null;
			}
			if (PMPFKPHJBBP.EMAMKCKNDMN.PLOJGEPEHHL <= 0)
			{
				DGFGIINCJGD?.Invoke("[SalvoFire] 技能数量无效，保留原播放路径。");
				return null;
			}
			LFNIJGIAKIE = PMPFKPHJBBP;
			FCDLHOCHGMD = PMPFKPHJBBP.EMAMKCKNDMN.PLOJGEPEHHL;
			return null;
		}
		if (LFNIJGIAKIE == null)
		{
			return null;
		}
		if (PMPFKPHJBBP.BMNIEEOHEIA != COGIONIMADL.BDFOENPGMKI.EventRoleUseSkill)
		{
			return null;
		}
		if (PMPFKPHJBBP.CMGGLHPABHK.IMEHFOJFKKB == null || (DMCLJIJNJHO.Count > 0 && PMPFKPHJBBP.BNFMIPDHKBK != DMCLJIJNJHO.get_Item(0).BNFMIPDHKBK))
		{
			EABHECJFLJJ("技能实例缺失或成员跨战场");
			return null;
		}
		DMCLJIJNJHO.Add(PMPFKPHJBBP);
		if (DMCLJIJNJHO.Count != FCDLHOCHGMD)
		{
			return null;
		}
		FCGINMMMJKK fCGINMMMJKK = new FCGINMMMJKK(LFNIJGIAKIE, DMCLJIJNJHO);
		LANACNFFKLJ.Add(fCGINMMMJKK);
		CEAIHOFKPCB.Add(fCGINMMMJKK.GJKHCGKCLKL, fCGINMMMJKK);
		for (int i = 0; i < fCGINMMMJKK.ELOMBDDELNA; i++)
		{
			CEAIHOFKPCB.Add(fCGINMMMJKK.GAPFIKNMGJN(i), fCGINMMMJKK);
		}
		CEAIHOFKPCB.Add(fCGINMMMJKK.AMIBNKJIIPM, fCGINMMMJKK);
		AMPOJKCCKDN();
		return fCGINMMMJKK.AMIBNKJIIPM;
	}

	public bool NBJIDJJMNCG(COGIONIMADL PMPFKPHJBBP, out FCGINMMMJKK DGGEGKHBNIL)
	{
		return CEAIHOFKPCB.TryGetValue(PMPFKPHJBBP, out DGGEGKHBNIL);
	}

	private void AMPOJKCCKDN()
	{
		LFNIJGIAKIE = null;
		FCDLHOCHGMD = 0;
		DMCLJIJNJHO.Clear();
	}

	public ANAGGJJMDGH(Action<string> HJGALKECHNK = null)
	{
		DGFGIINCJGD = HJGALKECHNK;
	}

	public void NIJCKENBIHJ()
	{
		try
		{
			foreach (FCGINMMMJKK item in LANACNFFKLJ)
			{
				item.Dispose();
			}
		}
		finally
		{
			LANACNFFKLJ.Clear();
			CEAIHOFKPCB.Clear();
			AMPOJKCCKDN();
		}
	}

	private void EABHECJFLJJ(string MOCNOCHBIGD)
	{
		uint num = LFNIJGIAKIE.CNMNOFMOAHG;
		AMPOJKCCKDN();
		DGFGIINCJGD?.Invoke($"[SalvoFire] 标记 {num} 未成组：{MOCNOCHBIGD}，保留原播放路径。");
	}
}

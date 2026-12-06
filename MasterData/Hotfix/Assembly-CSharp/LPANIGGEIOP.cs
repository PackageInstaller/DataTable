using System.Collections.Generic;
using System.Text;

public sealed class LPANIGGEIOP
{
	private readonly MABNCAHKMFL NHLACOHNPCC = new MABNCAHKMFL();

	private readonly HashSet<object> APKMKHOJHNN = new HashSet<object>();

	private PMGFNCDEIDC CLBDCDAHJPM;

	private bool BLKKPPAHCIL;

	public string DNPADPBJIKE
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("hidden=").Append(BLKKPPAHCIL).Append(' ');
			NHLACOHNPCC.PJGOLEECNFG(stringBuilder);
			return stringBuilder.ToString();
		}
	}

	public void GCOIBHGFMOC(object AGFOOEIJDHF)
	{
		NHLACOHNPCC.GCOIBHGFMOC(AGFOOEIJDHF);
		if (AGFOOEIJDHF != null)
		{
			APKMKHOJHNN.Remove(AGFOOEIJDHF);
		}
	}

	public void KFFMEBCNCFJ(object AGFOOEIJDHF)
	{
		NHLACOHNPCC.KNENHEMPCIB(AGFOOEIJDHF);
		if (AGFOOEIJDHF != null)
		{
			APKMKHOJHNN.Add(AGFOOEIJDHF);
		}
	}

	public bool NGALKLJCJAI(object AGFOOEIJDHF)
	{
		return NHLACOHNPCC.JOEIPAMMLIK(AGFOOEIJDHF);
	}

	public void OKLKJLAPMGP(PMGFNCDEIDC DOOKDDOEPED, bool IKKOJCNJPEE = false)
	{
		if (DOOKDDOEPED != CLBDCDAHJPM)
		{
			CLBDCDAHJPM = DOOKDDOEPED;
			BLKKPPAHCIL = false;
		}
		if (DOOKDDOEPED == null || !DOOKDDOEPED.FDIOCHKGNKC)
		{
			return;
		}
		bool flag = NHLACOHNPCC.FEDDFGHEIIO | IKKOJCNJPEE;
		if (flag != (BLKKPPAHCIL = !DOOKDDOEPED.NHINJBKIHMN))
		{
			BLKKPPAHCIL = flag;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
			if (flag)
			{
				DOOKDDOEPED.BNMIMODLHDJ();
			}
			else
			{
				DOOKDDOEPED.FJCKNDEFDKB(LAPECPONGPF: false);
			}
		}
	}

	public bool PLPJAIOMIDD(object AGFOOEIJDHF)
	{
		return NHLACOHNPCC.KAKOHPGCOBC(AGFOOEIJDHF, APKMKHOJHNN);
	}

	public void NIJCKENBIHJ()
	{
		NHLACOHNPCC.NIJCKENBIHJ();
		APKMKHOJHNN.Clear();
		CLBDCDAHJPM = null;
		BLKKPPAHCIL = false;
	}

	public void KNENHEMPCIB(object AGFOOEIJDHF)
	{
		NHLACOHNPCC.KNENHEMPCIB(AGFOOEIJDHF);
	}
}

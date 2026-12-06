using System.Runtime.CompilerServices;

internal struct LADHMJOIIMO
{
	public HMLLMILGLLE OCEJNCDKPJE;

	[CompilerGenerated]
	private OHKLPFNJIDJ JLLMJFMOLBJ__BackingField;

	public bool EFMIHHMCIJO;

	public OHKLPFNJIDJ FCCEHHCDPAI
	{
		[CompilerGenerated]
		get
		{
			return JLLMJFMOLBJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JLLMJFMOLBJ__BackingField = value;
		}
	}

	public static LADHMJOIIMO CPHAJOBJLKL(NOIBENINIII AGFOOEIJDHF)
	{
		bool flag = AGFOOEIJDHF?.LCJGEJKPIFD != null && AGFOOEIJDHF.LCJGEJKPIFD.DGDFPPNAJGN();
		return new LADHMJOIIMO
		{
			OCEJNCDKPJE = ((AGFOOEIJDHF?.JCFHJMFBIBO != null && AGFOOEIJDHF.JCFHJMFBIBO.PIMMONBHKCM()) ? HMLLMILGLLE.Wander : HMLLMILGLLE.Patrol),
			EFMIHHMCIJO = flag,
			FCCEHHCDPAI = FBBOJCNNNEN(AGFOOEIJDHF, flag)
		};
	}

	private static OHKLPFNJIDJ FBBOJCNNNEN(NOIBENINIII AGFOOEIJDHF, bool JEPCLIDMLEA)
	{
		if (!JEPCLIDMLEA || AGFOOEIJDHF?.LCJGEJKPIFD == null)
		{
			return OHKLPFNJIDJ.None;
		}
		if (AGFOOEIJDHF.LCJGEJKPIFD.GAGKJMPHHDF() != AGFOOEIJDHF.DECAHODEMEC)
		{
			return OHKLPFNJIDJ.Member;
		}
		return OHKLPFNJIDJ.Leader;
	}
}

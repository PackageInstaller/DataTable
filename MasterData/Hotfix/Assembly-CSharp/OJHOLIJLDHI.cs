using System;

public class OJHOLIJLDHI : OINMIENMDMH
{
	private float LDNFIEJNKCH;

	private readonly float PNKLIMPGNFK;

	private readonly float GCMEOELILGH;

	private Action<OJHOLIJLDHI> BCDIIEGKGMG;

	public float IMBDBDFDNLH
	{
		get
		{
			if (LDNFIEJNKCH > PNKLIMPGNFK)
			{
				return (LDNFIEJNKCH - PNKLIMPGNFK) * 1f / GCMEOELILGH;
			}
			return 0f;
		}
	}

	public override void GCOIBHGFMOC()
	{
		JKPOJKJHLAM = true;
		BCDIIEGKGMG = null;
	}

	public OJHOLIJLDHI(float PNKLIMPGNFK, float GCMEOELILGH, Action<OJHOLIJLDHI> CKMJDBDIOAE, float BKAHDCCPEHL = 0f)
	{
		BCDIIEGKGMG = CKMJDBDIOAE;
		LDNFIEJNKCH = BKAHDCCPEHL;
		this.PNKLIMPGNFK = PNKLIMPGNFK;
		this.GCMEOELILGH = GCMEOELILGH;
		JKPOJKJHLAM = false;
	}

	public override void LHHNLIMKJJO(float GCNNILCAMAF)
	{
		if (!JKPOJKJHLAM)
		{
			LDNFIEJNKCH += GCNNILCAMAF;
			if (LDNFIEJNKCH - PNKLIMPGNFK - GCMEOELILGH > 0f)
			{
				JKPOJKJHLAM = true;
			}
			if (BCDIIEGKGMG != null)
			{
				BCDIIEGKGMG(this);
			}
		}
	}
}

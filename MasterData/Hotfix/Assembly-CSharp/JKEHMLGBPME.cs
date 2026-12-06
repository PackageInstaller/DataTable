using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class JKEHMLGBPME : LNMHJAHPIAE
{
	private bool GEKONHJGEMI;

	private bool LGEMEPKMNGO;

	[CompilerGenerated]
	private uint AJJOCDNCEJK__BackingField;

	public bool KPECFLLIFBD
	{
		get
		{
			if (JHPBPHNNDNB)
			{
				return !LGEMEPKMNGO;
			}
			return false;
		}
	}

	public uint BPOAEMHKIEH
	{
		[CompilerGenerated]
		get
		{
			return AJJOCDNCEJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AJJOCDNCEJK__BackingField = value;
		}
	}

	public override void NIJJGAKDMOE(ALOGCAPCNGF IMJEPJKHLDA)
	{
		base.NIJJGAKDMOE(IMJEPJKHLDA);
		if (LGEMEPKMNGO)
		{
			return;
		}
		BPOAEMHKIEH++;
		IKGIAKKDHIC iKGIAKKDHIC = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC == null || !iKGIAKKDHIC.HMJGALHBBFB("Throwing"))
		{
			return;
		}
		LGEMEPKMNGO = true;
		try
		{
			GEKONHJGEMI = false;
			BFALFNLKLDL.IDMAGCDBKKM(default(JFKKIDAJIKA));
			BFALFNLKLDL.NOMDIEAKHHJ();
		}
		finally
		{
			LGEMEPKMNGO = false;
		}
	}

	public void PNBKEKBEALL()
	{
		if (!JHPBPHNNDNB || LGEMEPKMNGO)
		{
			return;
		}
		IKGIAKKDHIC iKGIAKKDHIC = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC != null && iKGIAKKDHIC.HMJGALHBBFB("Throwing") && !iKGIAKKDHIC.HMJGALHBBFB<DFMMBGHJKFD>())
		{
			return;
		}
		BPOAEMHKIEH++;
		LGEMEPKMNGO = true;
		try
		{
			BFALFNLKLDL.IDMAGCDBKKM(default(JIDOCOOGHGE));
			BFALFNLKLDL.NOMDIEAKHHJ();
		}
		finally
		{
			LGEMEPKMNGO = false;
		}
	}

	public void FLKHFKCODLD()
	{
		if (!JHPBPHNNDNB || LGEMEPKMNGO)
		{
			return;
		}
		BPOAEMHKIEH++;
		LGEMEPKMNGO = true;
		try
		{
			BFALFNLKLDL.IDMAGCDBKKM(default(JFKKIDAJIKA));
			BFALFNLKLDL.NOMDIEAKHHJ();
		}
		finally
		{
			LGEMEPKMNGO = false;
		}
	}

	public JKEHMLGBPME(GFFCHMAEOHN ACAPFEHHJGN)
		: base(ACAPFEHHJGN)
	{
		ABDJHMBFMBN(NMBFAHLNFFF: false);
	}

	public override void JKKGALGKGDB(in List<IHOLFPCHAGL> OFFIIEPHGHO)
	{
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			OFFIIEPHGHO.Add(new KDKMGKGJMEC(AMGPMBCLBIO.ThorwConfirm, OAFLPPPGJKF.Down, PNBKEKBEALL));
			OFFIIEPHGHO.Add(new KDKMGKGJMEC(AMGPMBCLBIO.ThorwCancel, OAFLPPPGJKF.Down, FLKHFKCODLD));
		}
	}

	public override void FMCMKNOCGBK()
	{
		if (!JHPBPHNNDNB)
		{
			GEKONHJGEMI = false;
			return;
		}
		IKGIAKKDHIC iKGIAKKDHIC = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC != null)
		{
			if (iKGIAKKDHIC.HMJGALHBBFB("Throwing"))
			{
				GEKONHJGEMI = true;
			}
			else if (GEKONHJGEMI)
			{
				GEKONHJGEMI = false;
				BFALFNLKLDL.NOMDIEAKHHJ();
			}
		}
	}
}

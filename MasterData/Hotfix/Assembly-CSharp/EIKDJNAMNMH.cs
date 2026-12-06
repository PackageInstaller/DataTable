using System.Linq;
using System.Runtime.CompilerServices;

public class EIKDJNAMNMH : EJPKLONJLPF
{
	private float NODDIJMJMDM;

	private CMENKALMHHI COJPEDGBNDA;

	private bool FPOGNJHPOKP;

	public override void DJOGKCCAGML()
	{
		COJPEDGBNDA?.BNMIMODLHDJ();
		FPOGNJHPOKP = false;
	}

	public EIKDJNAMNMH(HCALNIFMNNG KAPLIPDOCOC)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >> -61 != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void CPMEGFGMGON()
	{
		FDHIONOEINC();
		ALNKHMHLNEH.Clear();
		NODDIJMJMDM = 0f;
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		FPOGNJHPOKP = NMBFAHLNFFF;
	}

	public override void NFHMFCAOMFA(MHJEANKGOCI AIHFNHHCCIB)
	{
		if (COJPEDGBNDA != null && COJPEDGBNDA.BJHIGAPDGBP == AIHFNHHCCIB.BJHIGAPDGBP)
		{
			FDHIONOEINC();
		}
		else
		{
			ALNKHMHLNEH.Remove(AIHFNHHCCIB);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!FPOGNJHPOKP)
		{
			return;
		}
		if (NODDIJMJMDM > 0f)
		{
			NODDIJMJMDM -= PHLIBECGKMO;
			return;
		}
		if (COJPEDGBNDA != null)
		{
			FDHIONOEINC();
			if (!FPOGNJHPOKP)
			{
				return;
			}
		}
		if (ALNKHMHLNEH.Count > 0)
		{
			MHJEANKGOCI mHJEANKGOCI = ALNKHMHLNEH.First();
			COJPEDGBNDA = mHJEANKGOCI.FDPIDBBFLPM();
			COJPEDGBNDA.IOAPDOPANGH = mHJEANKGOCI;
			COJPEDGBNDA.PADJHECFOCO();
			ALNKHMHLNEH.RemoveAt(0);
			NODDIJMJMDM = COJPEDGBNDA.FHGFCABIMMN;
		}
	}

	private void FDHIONOEINC()
	{
		if (COJPEDGBNDA != null)
		{
			COJPEDGBNDA.ENGADFKMDHK();
			COJPEDGBNDA.IOAPDOPANGH.NALMLFBHNBK?.Invoke(COJPEDGBNDA);
			COJPEDGBNDA = null;
		}
	}

	public override void CHDOCJMFNEK(MHJEANKGOCI AIHFNHHCCIB)
	{
		ALNKHMHLNEH.Add(AIHFNHHCCIB);
		ALNKHMHLNEH.Sort((MHJEANKGOCI MDLJCPCEJCM, MHJEANKGOCI JNMGEKPDOCF) => (ILBDOFKLKCJ.KIJMPCOOFCD.TryGetValue(MDLJCPCEJCM.BJHIGAPDGBP, out var value) && ILBDOFKLKCJ.KIJMPCOOFCD.TryGetValue(JNMGEKPDOCF.BJHIGAPDGBP, out var value2)) ? value.CompareTo(value2) : 0);
	}

	[CompilerGenerated]
	private int OCGDFCPBJLF(MHJEANKGOCI MDLJCPCEJCM, MHJEANKGOCI JNMGEKPDOCF)
	{
		if (ILBDOFKLKCJ.KIJMPCOOFCD.TryGetValue(MDLJCPCEJCM.BJHIGAPDGBP, out var value) && ILBDOFKLKCJ.KIJMPCOOFCD.TryGetValue(JNMGEKPDOCF.BJHIGAPDGBP, out var value2))
		{
			return value.CompareTo(value2);
		}
		return 0;
	}

	public override void FGIOPELAEFJ()
	{
		COJPEDGBNDA?.CLMHKIKNFKA();
		FPOGNJHPOKP = true;
	}
}

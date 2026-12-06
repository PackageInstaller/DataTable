public class GKJBDGPMIMF : EJPKLONJLPF
{
	private CMENKALMHHI COJPEDGBNDA;

	public override bool EJLEAEKCMEM(MHJEANKGOCI AIHFNHHCCIB)
	{
		if (!ILBDOFKLKCJ.IKCHKEDOIKA.TryGetValue(AIHFNHHCCIB.BJHIGAPDGBP, out var value))
		{
			return false;
		}
		foreach (MHJEANKGOCI item in ALNKHMHLNEH)
		{
			if (value.Contains(item.BJHIGAPDGBP))
			{
				return true;
			}
		}
		return false;
	}

	public override void CHDOCJMFNEK(MHJEANKGOCI AIHFNHHCCIB)
	{
		if (!EJLEAEKCMEM(AIHFNHHCCIB))
		{
			if (COJPEDGBNDA != null)
			{
				ALNKHMHLNEH.Remove(AIHFNHHCCIB);
				COJPEDGBNDA.ENGADFKMDHK();
			}
			COJPEDGBNDA = AIHFNHHCCIB.FDPIDBBFLPM();
			ALNKHMHLNEH.Add(AIHFNHHCCIB);
			COJPEDGBNDA.PADJHECFOCO();
		}
	}

	public override void FGIOPELAEFJ()
	{
		COJPEDGBNDA?.CLMHKIKNFKA();
	}

	public override void CPMEGFGMGON()
	{
		COJPEDGBNDA?.ENGADFKMDHK();
		COJPEDGBNDA = null;
		ALNKHMHLNEH.Clear();
	}

	public override void NFHMFCAOMFA(MHJEANKGOCI AIHFNHHCCIB)
	{
		if (COJPEDGBNDA != null && COJPEDGBNDA.BJHIGAPDGBP == AIHFNHHCCIB.BJHIGAPDGBP)
		{
			COJPEDGBNDA.ENGADFKMDHK();
		}
		ALNKHMHLNEH.Remove(AIHFNHHCCIB);
	}

	public override void DJOGKCCAGML()
	{
		COJPEDGBNDA?.BNMIMODLHDJ();
	}

	public GKJBDGPMIMF(HCALNIFMNNG KAPLIPDOCOC)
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
}

public sealed class PGMKEDJOELM : CJPBKHCEOHB
{
	private JMHJIGNADOP FDLGDNLDOLH;

	private uint DGKLMBNAGMA;

	private bool PMDMEFDACKA;

	private bool HONALKGEENE;

	private string AHDAHKNKALN;

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	public PGMKEDJOELM()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public PGMKEDJOELM FEFCMDCNIAL(uint PBKALMJHNED)
	{
		return LKOLHNIPMAK(PBKALMJHNED, EKDEOOAKMGO: true);
	}

	private void GEHEOMBLOPJ()
	{
		if (!PMDMEFDACKA)
		{
			PMDMEFDACKA = true;
			ICCLKILKKGL.IMEHFOJFKKB.EPPLNIGKGBI(DGKLMBNAGMA);
		}
	}

	private PGMKEDJOELM LKOLHNIPMAK(uint PBKALMJHNED, bool EKDEOOAKMGO)
	{
		DGKLMBNAGMA = PBKALMJHNED;
		HONALKGEENE = EKDEOOAKMGO;
		AHDAHKNKALN = ICCLKILKKGL.IMEHFOJFKKB.LLFLKKLELIK;
		JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
		jIOIFEKFMOM.BJHIGAPDGBP.Add(PBKALMJHNED);
		FDLGDNLDOLH = new JMHJIGNADOP
		{
			CCEIDPCNPDA = jIOIFEKFMOM
		};
		return this;
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
		if (!PMDMEFDACKA)
		{
			PMDMEFDACKA = true;
			DGIBEADBNLC("AckSuccess");
			if (HONALKGEENE)
			{
				ICCLKILKKGL.IMEHFOJFKKB.ECBKHCACDGD(DGKLMBNAGMA);
			}
			else
			{
				ICCLKILKKGL.IMEHFOJFKKB.EPPLNIGKGBI(DGKLMBNAGMA);
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		DGIBEADBNLC("Released");
		FDLGDNLDOLH = null;
		DGKLMBNAGMA = 0u;
		PMDMEFDACKA = false;
		HONALKGEENE = false;
		AHDAHKNKALN = null;
	}

	protected override void OBHDEJPIIHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFC*/;
	}

	protected override void BLDAIEKGHJG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFC*/;
	}

	internal void DGIBEADBNLC(string CLJAGNNBCDP)
	{
		NFAIGNKEFFH.CMHFCBLMKEL($"UnlockOp {CLJAGNNBCDP} {AHDAHKNKALN} region={DGKLMBNAGMA} applyUnlock={HONALKGEENE} seq={IAFJDOGNNLM.CKGCAOMHEGM} index={IAFJDOGNNLM.JFDBEBMJNEE} outcome={HJPMEOGPMFL} rejectCode={HKLODFBNAMB} rejectValue={(int)HKLODFBNAMB}");
	}

	public override void AIIBAAAOEDI()
	{
	}

	public override void EJKACELDLFE()
	{
		KFADDIPKINH(FDLGDNLDOLH);
		DGIBEADBNLC("Queued");
	}
}

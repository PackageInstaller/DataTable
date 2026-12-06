using System;

public class IFOADPLINFJ : BCAKHCALEFL
{
	private ENHANIIMJNA CIOGCIMEDLE;

	private Action DMABCFMOFHP;

	private Action DBCPLIDIJJF;

	private Action CLMNGHBLMFM;

	public override void AIIBAAAOEDI()
	{
		DBCPLIDIJJF?.Invoke();
	}

	protected override void MHEEICBDOEE()
	{
		CIOGCIMEDLE = null;
		DMABCFMOFHP = null;
		DBCPLIDIJJF = null;
		CLMNGHBLMFM = null;
	}

	public IFOADPLINFJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloc 32 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void GOKOCNLLLKJ(ACMLKHCFCNF FFGMMGJLELC)
	{
		DMABCFMOFHP?.Invoke();
	}

	public override void EJKACELDLFE()
	{
		EPLLEPBMIPA ePLLEPBMIPA = new EPLLEPBMIPA();
		MAJJKGOBIAC mAJJKGOBIAC = new MAJJKGOBIAC();
		MAJJKGOBIAC.LCJGKPGCDHA.JMCCBALMCJC jMCCBALMCJC = new MAJJKGOBIAC.LCJGKPGCDHA.JMCCBALMCJC();
		if (CIOGCIMEDLE.AJDEIELLOLG)
		{
			jMCCBALMCJC.ILPHFBAEMLG.Add(CIOGCIMEDLE.NJPMDAPHGNJ);
		}
		else
		{
			CKNBAEMJBAB item = new CKNBAEMJBAB
			{
				BJHIGAPDGBP = CIOGCIMEDLE.DOIGOCDGIPI,
				DLNMMODBIIJ = (uint)CIOGCIMEDLE.INBEPFFJIJG
			};
			jMCCBALMCJC.AINLKIFCIBG.Add(item);
		}
		jMCCBALMCJC.HEFPHBCPCNN = CIOGCIMEDLE.BFKGBIIFNCE;
		mAJJKGOBIAC.EJJKBMDMLEO = new MAJJKGOBIAC.LCJGKPGCDHA.HOHKKDMDFLJ
		{
			GHDABLAMFJN = jMCCBALMCJC,
			ACIBPBNJPFD = CIOGCIMEDLE.BFKGBIIFNCE
		};
		ePLLEPBMIPA.JHOIKBGPPNG = mAJJKGOBIAC;
		ePLLEPBMIPA.HBCDMCHLCLP = IBLFJDGBAIL();
		LPODCIIGHID.DPLNDOADFLM(ePLLEPBMIPA);
	}

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	public IFOADPLINFJ JKKGBBAIPJA(ENHANIIMJNA CIOGCIMEDLE, Action DMABCFMOFHP, Action DBCPLIDIJJF, Action CLMNGHBLMFM)
	{
		this.CIOGCIMEDLE = CIOGCIMEDLE;
		this.DMABCFMOFHP = DMABCFMOFHP;
		this.DBCPLIDIJJF = DBCPLIDIJJF;
		this.CLMNGHBLMFM = CLMNGHBLMFM;
		return this;
	}

	protected override void BLDAIEKGHJG()
	{
		CLMNGHBLMFM?.Invoke();
	}
}

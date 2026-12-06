using System;
using System.Threading.Tasks;
using Google.Protobuf;
using LogEngine;
using ProtoObject;

public class CAEHGGLMLKA : GMGHLOGLJHG
{
	public CAEHGGLMLKA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override async void IAEAODFINFO()
	{
		if (!(NHIMADMIKGI?.CHDPHFNHFNI ?? false))
		{
			JBPOEBBEHFG jBPOEBBEHFG = await EDALBOINACB();
			if (jBPOEBBEHFG != JBPOEBBEHFG.Success)
			{
				KJFBKFFEHOJ(jBPOEBBEHFG);
				return;
			}
		}
		KJFBKFFEHOJ(JBPOEBBEHFG.Success);
	}

	private async Task<JBPOEBBEHFG> EDALBOINACB()
	{
		if (!LBAGFFMFJLC.AALNBMMEKHM())
		{
			return JBPOEBBEHFG.Success;
		}
		JIACPKGLKAC jIACPKGLKAC = new JIACPKGLKAC();
		jIACPKGLKAC.IDCDOBMGOKG = LBAGFFMFJLC.BDFOCHGIHLA.GIHJMENPCML();
		global::NBJLOGKMIIH<DJBBBHPAODO> nBJLOGKMIIH = await OGFHOPDKPGI<DJBBBHPAODO, JIACPKGLKAC>(jIACPKGLKAC, FPDPCLKGMJF.DarkZone);
		if (nBJLOGKMIIH.CLPIBAHMDDP != OOBABDMOAKP.Success)
		{
			if (NHIMADMIKGI.CHDPHFNHFNI)
			{
				return JBPOEBBEHFG.Break;
			}
			return JBPOEBBEHFG.FailedBack;
		}
		ANMMIDNNNPL(nBJLOGKMIIH.DCAPJGFNDFA);
		return JBPOEBBEHFG.Success;
	}

	private void ANMMIDNNNPL(DJBBBHPAODO DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.IMBBDCEDKKC == null || DCAPJGFNDFA.IMBBDCEDKKC.Status != SLGInfo.Types.Status.Running)
		{
			if (DCAPJGFNDFA.IMBBDCEDKKC != null)
			{
				DMAIBPDOCDD.DBHMFICPLEC.HHLBIMBMJAP("战斗无需重建 " + JsonFormatter.ToDiagnosticString(DCAPJGFNDFA.IMBBDCEDKKC));
			}
			return;
		}
		try
		{
			DMAIBPDOCDD.DBHMFICPLEC.HHLBIMBMJAP("重建战斗");
			if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattleWithNeedNet) || !DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
			{
				DMAIBPDOCDD.DBHMFICPLEC.HHLBIMBMJAP("重新创建一场战斗");
				DMAIBPDOCDD.NODFGGCKOLL.ECBFFHPMMKE(DCAPJGFNDFA.IMBBDCEDKKC, LHENFEFLINE: true, DCAPJGFNDFA.MKFKIGOPDGB.RandomSeed);
			}
			else if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
			{
				DMAIBPDOCDD.BOIIKMNADAJ.FHCHCDJJMBC();
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}
}

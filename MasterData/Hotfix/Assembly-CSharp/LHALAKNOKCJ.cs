using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class LHALAKNOKCJ : PBPLEOGBFDJ
{
	public override uint KDGJFAHBBFC
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public virtual IPJEBGDPLAL FHHHHHIMABG => IPJEBGDPLAL.CashStage;

	public override void LKOLLIOIEBI()
	{
	}

	private void CDEAODLGKIO()
	{
		PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(DNMJAGKFBKD, null, EGNEOBEKBEO: false, KGLOKKNMGBF: true);
		pBAGCMJFFDJ.AGNDHMKHCAB = true;
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
	}

	public virtual HNOIJIAPLAD GNICACKNPHJ()
	{
		uint num = (uint)FHHHHHIMABG;
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(num);
		List<OBNDPEFMLBD> list = Singleton<KILGDGPEMBF>.Instance.PDDFAEPPAPA(dataById.FBCOBKDKNDG[0]);
		HNOIJIAPLAD result = null;
		for (int i = 0; i < list.Count; i++)
		{
			OBNDPEFMLBD oBNDPEFMLBD = list.get_Item(i);
			HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(oBNDPEFMLBD.IHCHOJFOAAJ);
			if (Singleton<KMGAMKPNMOB>.Instance.PPDCBHLDMGC(dataById2))
			{
				result = dataById2;
			}
		}
		return result;
	}

	public override bool IJMABHHNHPM()
	{
		if (Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u) < KDGJFAHBBFC)
		{
			return false;
		}
		return base.IJMABHHNHPM();
	}

	public override bool AFFJPPPMDLD(out string NOEFMOIEJAD)
	{
		NOEFMOIEJAD = "";
		if (!base.AFFJPPPMDLD(out NOEFMOIEJAD))
		{
			return false;
		}
		if (GNICACKNPHJ() == null)
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(360030);
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void AHCEJFLHAPO(int FBALCCPOKGO)
	{
		if (!FBALCCPOKGO.PDGJBGCPCDD())
		{
			DNMJAGKFBKD();
			return;
		}
		GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
		{
			NHGFCGPKFNB = CDEAODLGKIO
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
	}

	public override void HEDCNIKFCDC()
	{
		HNOIJIAPLAD hNOIJIAPLAD = GNICACKNPHJ();
		Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(hNOIJIAPLAD.IHCHOJFOAAJ, MHLAAJOOLII, (int FBALCCPOKGO) =>
		{
			if (!FBALCCPOKGO.PDGJBGCPCDD())
			{
				DNMJAGKFBKD();
			}
			else
			{
				GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
				{
					NHGFCGPKFNB = CDEAODLGKIO
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
			}
		});
	}
}

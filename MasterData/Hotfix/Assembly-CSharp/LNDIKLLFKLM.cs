using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class LNDIKLLFKLM : PBPLEOGBFDJ
{
	public override uint KDGJFAHBBFC => 20u;

	public HNOIJIAPLAD GNICACKNPHJ()
	{
		return HOMJKCMHFCE.AFEFBLCNOHI(EOGJLLIOGDC(), GCKPICGHAPN: true);
	}

	public override bool IJMABHHNHPM()
	{
		if (Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u) < 20)
		{
			return false;
		}
		return base.IJMABHHNHPM();
	}

	public override void HEDCNIKFCDC()
	{
		uint pAPNJOHELJJ = EOGJLLIOGDC();
		Singleton<KILGDGPEMBF>.Instance.ILPANFNFHNB(pAPNJOHELJJ, MHLAAJOOLII, (int FBALCCPOKGO) =>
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

	private void CDEAODLGKIO()
	{
		PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(DNMJAGKFBKD, null, EGNEOBEKBEO: false, KGLOKKNMGBF: true);
		pBAGCMJFFDJ.AGNDHMKHCAB = true;
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
	}

	public override void LKOLLIOIEBI()
	{
	}

	public override bool AFFJPPPMDLD(out string NOEFMOIEJAD)
	{
		NOEFMOIEJAD = "";
		if (!base.AFFJPPPMDLD(out NOEFMOIEJAD))
		{
			return false;
		}
		NIMPIBEONGO nIMPIBEONGO = KEOHCGODJBM().LILOEGPCCBE;
		if (nIMPIBEONGO == null || nIMPIBEONGO.GICFPAGICGE == 0)
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(360036);
			return false;
		}
		if (GNICACKNPHJ() == null)
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(360037);
			return false;
		}
		return true;
	}

	public uint EOGJLLIOGDC()
	{
		uint num = KEOHCGODJBM().LILOEGPCCBE?.GICFPAGICGE ?? 0;
		if (num == 0)
		{
			return 0u;
		}
		List<AFCKECHJEKA> list = HOMJKCMHFCE.ABBDJGLAEJA(LKPKEOCIFAI.EOBCIONHJNF.GetDataById(num).DDEBGGPJONC);
		uint result = 0u;
		foreach (AFCKECHJEKA item in list)
		{
			HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(item.IHCHOJFOAAJ);
			uint aCCGGGPIHAM = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.IHCHOJFOAAJ).ILCLKEOEEBF;
			bool flag = true;
			for (int i = 0; i < hNOIJIAPLAD.EODFAJBFABI.Count; i++)
			{
				if (Singleton<ANLAMDLLMCM>.Instance.GBDFBGAHJFO(aCCGGGPIHAM, 1 << i) <= 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				result = item.IHCHOJFOAAJ;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private void EDHBPPCNJMF(int FBALCCPOKGO)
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
}

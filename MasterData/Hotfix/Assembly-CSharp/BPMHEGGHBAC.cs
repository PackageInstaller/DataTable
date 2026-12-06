using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BPMHEGGHBAC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button LHPNPAALGIK;

	private Text DCLHIBHKHKB;

	private Text EGGFMCMCMOK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LHPNPAALGIK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpIcon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(IHCHOJFOAAJ);
		new MJHJCPICCOD(LHPNPAALGIK.transform).CCHABJBDALL(gFPDJEOLCMC);
		DCLHIBHKHKB.text = gFPDJEOLCMC.INPCDELNIBI().LOFOELMBDBM.EFBNCCHMFCE;
		RepeatedField<ALFOOBAFOFO> gDGPGPFDLCE = Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE;
		bool flag = false;
		foreach (ALFOOBAFOFO item in gDGPGPFDLCE)
		{
			if (item.FIIBMIKDFLK.Contains(IHCHOJFOAAJ))
			{
				if (flag)
				{
					EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC(823030);
					break;
				}
				flag = true;
				EGGFMCMCMOK.text = item.NFOHNMBCPAM();
			}
		}
		if (!flag)
		{
			EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC(823023);
		}
	}

	public BPMHEGGHBAC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}

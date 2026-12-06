using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLDGFKKLLHF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CEELPMIOIKL;

	private Image GCLAMIDCKEG;

	private Image DFPALKFMADL;

	private RectTransform AJDMOLIAKMJ;

	private RectTransform PBEGKGABFBE;

	private RectTransform DOIEIEEPGHE;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CEELPMIOIKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RewardIcon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		AJDMOLIAKMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBar");
		PBEGKGABFBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBar1");
		DOIEIEEPGHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBarFx");
	}

	public PLDGFKKLLHF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGBIEHDPONB(OIJFLKHENML OEDJAIAEONJ)
	{
		APCFNMEIDEM.KCDPEBICDPI((int)OEDJAIAEONJ.IHCHOJFOAAJ, GCLAMIDCKEG);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(CEELPMIOIKL.gameObject, OEDJAIAEONJ, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(OEDJAIAEONJ.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L), FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EFNODPDPDBH(float IMBDBDFDNLH)
	{
		DFPALKFMADL.fillAmount = IMBDBDFDNLH;
		bool flag = Math.Abs(DFPALKFMADL.fillAmount - 1f) < 1E-06f;
		AJDMOLIAKMJ.KJKHOEOBEPE(!flag);
		PBEGKGABFBE.KJKHOEOBEPE(flag);
	}

	public void FDFBBFEJIFM(bool HAGLNLAFGNA)
	{
		DOIEIEEPGHE.KJKHOEOBEPE(HAGLNLAFGNA);
	}
}

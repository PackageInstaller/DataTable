using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILIPAHOEOEF
{
	private int EJAMJEMBGDC = -1;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text NLEOHFMBJJE;

	private Image KIEGDLJAFDL;

	private RectTransform DLHOEBGHMMN;

	private RectTransform EOBGKDBDOME;

	private Text FCJGBLAINCN;

	private RectTransform EHFMBNFFIDJ;

	private Text CKFIFHNAHHI;

	private Image JIJCJEPJODI;

	private Animator IIELBLPBLKC;

	public void MHEEICBDOEE()
	{
	}

	public void EPHDMPNNAAB(float DJDIEELCCBG, float IPPLJAEKFGE)
	{
		CKFIFHNAHHI.text = (DJDIEELCCBG * IPPLJAEKFGE).ToString("F1") ?? "";
		JIJCJEPJODI.fillAmount = IPPLJAEKFGE;
	}

	public void AGMHIJEJGBC(bool BHPCIFBLKEN)
	{
		IIELBLPBLKC.SetBool("Bool", BHPCIFBLKEN);
	}

	public void KKLGEKJELFK(bool ECACABAAFDJ)
	{
		DLHOEBGHMMN.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void OHDMAJGCOJG(KeyCode CLPIBAHMDDP)
	{
		FCJGBLAINCN.KOBKKHFICPO(CLPIBAHMDDP);
	}

	public void PBKKBMGIMBF(bool ECACABAAFDJ)
	{
		EHFMBNFFIDJ.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private void NBOILJEKBNC()
	{
		KKLGEKJELFK(ECACABAAFDJ: false);
		PBKKBMGIMBF(ECACABAAFDJ: false);
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public ILIPAHOEOEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FPMFADEEDEC()
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.FPJOELHMMDK;
		float num2 = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.EMNDFIBKDBE(KPNIDJECOML.Energy);
		int num3 = ((num != 0) ? ((int)(num2 / (float)num)) : 0);
		if (EJAMJEMBGDC != num3)
		{
			EJAMJEMBGDC = num3;
			CAHHANAPPPC(num3);
		}
		float eBJKNHPFAMB = (num2 - (float)(num3 * num)) / (float)num;
		CEJBLEJPOOP(eBJKNHPFAMB);
	}

	public void OHFINPJHGHO()
	{
		CAHHANAPPPC(EJAMJEMBGDC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NLEOHFMBJJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Times");
		KIEGDLJAFDL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TimesProgress");
		DLHOEBGHMMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimesRoot");
		EOBGKDBDOME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Key");
		FCJGBLAINCN = MHCKECCEIAH.HHLHDJKKDAG(EOBGKDBDOME);
		EHFMBNFFIDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cd");
		CKFIFHNAHHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cd");
		JIJCJEPJODI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CdProgress");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		IIELBLPBLKC.keepAnimatorControllerStateOnDisable = true;
	}

	public void FAPAJDBFDFH(bool BHPCIFBLKEN)
	{
		IIELBLPBLKC.SetBool("Empty", BHPCIFBLKEN);
	}

	private void MKFILCAHEFO(uint CMIJCFHPPEM)
	{
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
		if (dataById == null || string.IsNullOrEmpty(dataById.HJANMMINPGN))
		{
			NBOILJEKBNC();
			FPMFADEEDEC();
			return;
		}
		Sprite sprite = APCFNMEIDEM.COHKDDICLKA(dataById.HJANMMINPGN);
		if (sprite != null)
		{
			GCLAMIDCKEG.NOKAKOLECDM(sprite);
		}
		PBKKBMGIMBF(ECACABAAFDJ: false);
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		FPMFADEEDEC();
	}

	public void LPGHBBNLIFA(uint CMIJCFHPPEM)
	{
		EOBGKDBDOME.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (CMIJCFHPPEM == 0)
		{
			NBOILJEKBNC();
		}
		else
		{
			MKFILCAHEFO(CMIJCFHPPEM);
		}
	}

	public void CAHHANAPPPC(int APJEAGOCGHJ)
	{
		if (APJEAGOCGHJ == 0)
		{
			NLEOHFMBJJE.text = $"<color=#EB3A3A>{APJEAGOCGHJ}</color>";
			FAPAJDBFDFH(BHPCIFBLKEN: true);
		}
		else
		{
			NLEOHFMBJJE.text = APJEAGOCGHJ.ToString();
			FAPAJDBFDFH(BHPCIFBLKEN: false);
		}
	}

	public void CEJBLEJPOOP(float EBJKNHPFAMB)
	{
		KIEGDLJAFDL.fillAmount = EBJKNHPFAMB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}

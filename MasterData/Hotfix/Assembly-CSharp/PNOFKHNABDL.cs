using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PNOFKHNABDL
{
	public delegate void IAAHOEHMDOO();

	private BADCBGPKNCM HDJIJGPCHHM;

	private int JFDBEBMJNEE;

	private IAAHOEHMDOO BKBDCGCKCFD;

	private List<MJHJCPICCOD> CPFJIIBIPEJ = new List<MJHJCPICCOD>();

	private bool HPACDJGFHPC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private Text ACHMCPDFFNM;

	private Text EGGFMCMCMOK;

	private Button GLPJIOOPPGJ;

	private Button OMFMGBIJFIM;

	private Button EJCIDDBOFNO;

	private Image EOAAGAGMPAC;

	private RectTransform MMCHBCCBLJP;

	private RectTransform GMJGMENDLDL;

	private Component GGDCGDIJKKA;

	private Animator EOBHELMIIEL;

	private Button HHLCCPMCHCB;

	private RectTransform CNADEPEPMNC;

	private RectTransform JLBLDNOCPGP;

	private RectTransform BFOOKOHMLPL;

	private RectTransform HMFCJOEIOIM;

	private RectTransform NBMMEGBMLDK;

	private RectTransform GJDPFKCKAHG;

	private Text GKJLGDPLPNL;

	private Image ONKMBNPAFIN;

	private RectTransform LBJAMBJGDIO;

	public void GCOIBHGFMOC()
	{
		if (CPFJIIBIPEJ != null)
		{
			for (int i = 0; i < CPFJIIBIPEJ.Count; i++)
			{
				CPFJIIBIPEJ.get_Item(i)?.MHEEICBDOEE();
			}
			CPFJIIBIPEJ.Clear();
		}
		HDJIJGPCHHM = null;
		BKBDCGCKCFD = null;
	}

	public void ABCGPNJLPFC()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HMFCJOEIOIM, ECACABAAFDJ: true);
		HNPDKPBBNJF.BOCNBCKMHOI(NBMMEGBMLDK, ECACABAAFDJ: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object PJIBLJBPEAO) =>
		{
			EOBHELMIIEL.SetTrigger("Fx");
		});
	}

	public void MJOIPNPBIKH(GameObject PJIBLJBPEAO)
	{
		Singleton<MGPGAIFINMN>.Instance.KHDBCLJDKGA(new uint[1] { HDJIJGPCHHM.BJHIGAPDGBP }, JKDCJPCOPMH);
	}

	private void JKDCJPCOPMH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			OOBMAFNFHCM();
			if (BKBDCGCKCFD != null)
			{
				BKBDCGCKCFD();
			}
		}
	}

	[CompilerGenerated]
	private void MEAFIBNBKGF(object PJIBLJBPEAO)
	{
		EOBHELMIIEL.SetTrigger("Fx");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
		EJCIDDBOFNO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLocked");
		EOAAGAGMPAC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Progress");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		GGDCGDIJKKA = EBPOFLJGDIC.GMBACJEEACH<Component>("mImage_Point");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		CNADEPEPMNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRewardSlot1");
		JLBLDNOCPGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRewardSlot2");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		NBMMEGBMLDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask1");
		GJDPFKCKAHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TicketIcon");
		GKJLGDPLPNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TicketNum");
		ONKMBNPAFIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TicketIcon");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	public PNOFKHNABDL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(GLPJIOOPPGJ).onClick = HJOFMIKCLFL;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = MJOIPNPBIKH;
		HDJIJGPCHHM = null;
		BKBDCGCKCFD = null;
		CPFJIIBIPEJ = new List<MJHJCPICCOD>();
	}

	public void PKBKGFGNFBL(BADCBGPKNCM HDJIJGPCHHM, IAAHOEHMDOO JJKNCOLEFOO, bool HPACDJGFHPC)
	{
		this.HDJIJGPCHHM = HDJIJGPCHHM;
		BKBDCGCKCFD = JJKNCOLEFOO;
		this.HPACDJGFHPC = HPACDJGFHPC;
		OOBMAFNFHCM();
	}

	public void HJOFMIKCLFL(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (int.TryParse(HDJIJGPCHHM.HDJGHIGNODI, out var result))
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(result);
			}
			else
			{
				LoggerHelper.Error("Invalid link ID format: " + HDJIJGPCHHM.HDJGHIGNODI);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM()
	{
		if (HDJIJGPCHHM == null || HDJIJGPCHHM.LIBJHDKCLGM == null)
		{
			return;
		}
		ACHMCPDFFNM.text = HDJIJGPCHHM.LOFOELMBDBM;
		AMFPGGLMNAH.text = HDJIJGPCHHM.MIEBFNKDPDE();
		EOAAGAGMPAC.fillAmount = HDJIJGPCHHM.OIKKCBJGPPP();
		EGGFMCMCMOK.text = HDJIJGPCHHM.JNKJGPLPKNN;
		LBJAMBJGDIO.KJKHOEOBEPE(!HPACDJGFHPC);
		HNPDKPBBNJF.BOCNBCKMHOI(HMFCJOEIOIM, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NBMMEGBMLDK, ECACABAAFDJ: false);
		GJDPFKCKAHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HDJIJGPCHHM.LIBJHDKCLGM.ELJDKKKMBPP != 0)
		{
			GJDPFKCKAHG.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num = HDJIJGPCHHM.LIBJHDKCLGM.ELJDKKKMBPP;
			ONKMBNPAFIN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(num));
			DDEFKNEELJK dataById = LKPKEOCIFAI.LBNNIDEPGFK.GetDataById(num);
			int num2 = 1;
			if (dataById != null)
			{
				num2 = (int)dataById.CBEOGLFFEKK;
			}
			GKJLGDPLPNL.text = $"{Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L)}/{num2}";
		}
		List<Tuple<uint, uint>> list = new List<Tuple<uint, uint>>();
		foreach (KeyValuePair<uint, uint> item in HDJIJGPCHHM.MKEOLDGOINF)
		{
			list.Add(Tuple.Create(item.Key, item.Value));
		}
		list.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) => (a.Item1 != 8000) ? 1 : (-1));
		int num3 = 0;
		foreach (Tuple<uint, uint> item2 in list)
		{
			num3++;
			MJHJCPICCOD mJHJCPICCOD = null;
			if (num3 - 1 < CPFJIIBIPEJ.Count)
			{
				mJHJCPICCOD = CPFJIIBIPEJ.get_Item(num3 - 1);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(BFOOKOHMLPL.transform, OCGOGGDCOFE: true);
				CPFJIIBIPEJ.Add(mJHJCPICCOD);
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(item2.Item1);
			mJHJCPICCOD.AGBIEHDPONB(oEDJAIAEONJ, (int)item2.Item2, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.HOODHEPCCMM.transform.SetAsLastSibling();
			mJHJCPICCOD.HOODHEPCCMM.gameObject.SetActive(value: true);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(mJHJCPICCOD.HOODHEPCCMM.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
		for (int num4 = num3; num4 < CPFJIIBIPEJ.Count; num4++)
		{
			if (CPFJIIBIPEJ.get_Item(num4) != null)
			{
				CPFJIIBIPEJ.get_Item(num4).HOODHEPCCMM.gameObject.SetActive(value: false);
			}
		}
		HNPDKPBBNJF.BOCNBCKMHOI(CNADEPEPMNC, HDJIJGPCHHM.MKEOLDGOINF.Count == 1);
		HNPDKPBBNJF.BOCNBCKMHOI(JLBLDNOCPGP, HDJIJGPCHHM.MKEOLDGOINF.Count == 0);
		HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(MMCHBCCBLJP, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GLPJIOOPPGJ.transform.parent, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HHLCCPMCHCB.transform.parent, ECACABAAFDJ: false);
		if (HDJIJGPCHHM.CEBFNMDHFAA)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL, ECACABAAFDJ: true);
			EOBHELMIIEL.SetBool("Finshed", value: true);
			return;
		}
		EOBHELMIIEL.SetBool("Finshed", value: false);
		if (HDJIJGPCHHM.PNPKGJGDIMB)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(HHLCCPMCHCB.transform.parent, ECACABAAFDJ: true);
		}
		else if (string.IsNullOrEmpty(HDJIJGPCHHM.HDJGHIGNODI))
		{
			HNPDKPBBNJF.BOCNBCKMHOI(MMCHBCCBLJP, ECACABAAFDJ: true);
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(GLPJIOOPPGJ.transform.parent, ECACABAAFDJ: true);
		}
	}
}

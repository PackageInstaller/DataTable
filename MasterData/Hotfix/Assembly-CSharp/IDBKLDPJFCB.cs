using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDBKLDPJFCB : EIJLNOGKPNE
{
	private uint KALELNHKEBM = 1u;

	private List<BEBJLKFCKDC> KMMFAPHPICP = new List<BEBJLKFCKDC>();

	private List<MJHJCPICCOD> DIDPAHPCLOO = new List<MJHJCPICCOD>();

	private List<uint> JCMCPPPCEDF = new List<uint>();

	private KODPINBNBEM JNENHIICPIH;

	private Animator CBKABDOEGFE;

	private bool MHIMOHKCHDD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MEBPPGBJCDB;

	private Image AGOKBDPADPF;

	private Text AMFPGGLMNAH;

	private Text ALECGJNLLNK;

	private Text NAIPOKEEICB;

	private ScrollListChild DGMOECDBBGA;

	private GFButton GLJLECKEDLM;

	private RectTransform GNKBEFFADIE;

	private RectTransform DNPOEILIAKM;

	private SuperGridScrollerController BNACCHHPDEI;

	private Button HHLCCPMCHCB;

	private Text DDIJEDOJOMC;

	private Text HOCBFALEKIO;

	private void MOFCONBGMND(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!IGIGMFBACPM())
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, checked(() =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFE36*/;
		}));
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void AGAJLEOLIGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!IGIGMFBACPM())
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, checked(() =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFE36*/;
		}));
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private uint BBGAEDPOPOM()
	{
		if (JNENHIICPIH != null && JNENHIICPIH.HMPNBAFFJKK != 0)
		{
			uint hMPNBAFFJKK = JNENHIICPIH.HMPNBAFFJKK;
			if (LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(hMPNBAFFJKK) != null && !Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(hMPNBAFFJKK))
			{
				return hMPNBAFFJKK;
			}
		}
		return AICAEPOFFCG();
	}

	[CompilerGenerated]
	private void KMECJCNFDFI()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFE36*/;
		}
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is JHAEHENEMAM jHAEHENEMAM && JFDBEBMJNEE < JCMCPPPCEDF.Count)
		{
			uint iHCHOJFOAAJ = JCMCPPPCEDF.get_Item(JFDBEBMJNEE);
			jHAEHENEMAM.MNCDGGGKNPH(iHCHOJFOAAJ);
		}
	}

	private void LCACKEEOODD()
	{
		NIMFIAEKFGM dataById = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(KALELNHKEBM);
		if (dataById != null)
		{
			RepeatedField<uint> source = dataById.PBBLNJONGKH;
			JCMCPPPCEDF = CPCHHGOFGPK.KNCONLNNDEP(source.ToList(), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BackV3);
			BNACCHHPDEI.NDHGHLJMJKB = JCMCPPPCEDF.Count;
			BNACCHHPDEI.FFBODONHIOJ();
			BNACCHHPDEI.CHMBEHKCGJE(0);
		}
	}

	private void FHFFPEKHGMJ()
	{
		if (MHIMOHKCHDD)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, MOFCONBGMND);
			Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, AGAJLEOLIGO);
			MHIMOHKCHDD = false;
		}
	}

	private uint AICAEPOFFCG()
	{
		List<NIMFIAEKFGM> list = LKPKEOCIFAI.PCCKOCJNBOJ.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i).BJHIGAPDGBP;
			if (!Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(num) && (!BLAOLLKKBDK(num) || !Singleton<MKEEOCNKMMM>.Instance.IPLBONLPFBP(num)))
			{
				return num;
			}
		}
		if (list.Count <= 0)
		{
			return KALELNHKEBM;
		}
		return list.get_Item(0).BJHIGAPDGBP;
	}

	public override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK();
	}

	private bool BLAOLLKKBDK(uint NPFIMMGKEMM)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(NPFIMMGKEMM).PBBLNJONGKH;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<MKEEOCNKMMM>.Instance.MHGFFEGFPMA(repeatedField[i]) != 2)
			{
				return false;
			}
		}
		return true;
	}

	private void KKGGKIDOGJK()
	{
		for (int num = DIDPAHPCLOO.Count - 1; num >= 0; num--)
		{
			DIDPAHPCLOO.get_Item(num).MHEEICBDOEE();
		}
		DIDPAHPCLOO.Clear();
	}

	public void BEMEONBGEAC(KODPINBNBEM LBAGFFMFJLC)
	{
		JNENHIICPIH = LBAGFFMFJLC;
	}

	public override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		BLNADMDHGNK();
	}

	private void CPAFDBFLNOH(uint IEILGMKCPBD)
	{
		KALELNHKEBM = IEILGMKCPBD;
		if (JNENHIICPIH != null)
		{
			JNENHIICPIH.HMPNBAFFJKK = IEILGMKCPBD;
		}
		FAJDLFCDJGP();
		BABBNBCLKHM();
		NHKBJCPKEBP();
		LCACKEEOODD();
		CBKABDOEGFE.SetTrigger("Switch");
	}

	[CompilerGenerated]
	private void FMJMBPHFJHA()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFE36*/;
		}
	}

	private void FAJDLFCDJGP()
	{
		foreach (BEBJLKFCKDC item in KMMFAPHPICP)
		{
			item.NKKEJDKGIKJ(item.BJHIGAPDGBP == KALELNHKEBM);
			bool flag = Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(item.BJHIGAPDGBP);
			bool flag2 = FEPNDAEEMAM(item.BJHIGAPDGBP);
			item.CPLMKGKHOAA(flag);
			item.LNNKGPBOHMF(flag2);
			item.LPPAJJGAGKC(flag ? 1 : (flag2 ? 2 : 0));
		}
	}

	public override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		PEFEECLIDJG();
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		JHAEHENEMAM iMBDBDFDNLH = new JHAEHENEMAM(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public override void MHEEICBDOEE()
	{
		CCKIFCANLOO();
		KKGGKIDOGJK();
		FHFFPEKHGMJ();
		base.MHEEICBDOEE();
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BLNADMDHGNK();
	}

	private void NKMKAMAAGBN()
	{
		foreach (NIMFIAEKFGM item in LKPKEOCIFAI.PCCKOCJNBOJ.GetList())
		{
			BEBJLKFCKDC bEBJLKFCKDC = new BEBJLKFCKDC(MEBPPGBJCDB.JBJILGPFMHJ());
			bEBJLKFCKDC.LPGHBBNLIFA(item.BJHIGAPDGBP);
			bEBJLKFCKDC.BIAOPJMJOEO(JANJCJEIHJC);
			KMMFAPHPICP.Add(bEBJLKFCKDC);
		}
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		FHFFPEKHGMJ();
	}

	private void GCHBGNMMMHH()
	{
		foreach (MJHJCPICCOD item in DIDPAHPCLOO)
		{
			item.HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PEFEECLIDJG();
	}

	private bool IBNBAJCHHJP(uint NPFIMMGKEMM)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(NPFIMMGKEMM).PBBLNJONGKH;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<MKEEOCNKMMM>.Instance.MHGFFEGFPMA(repeatedField[i]) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private void NHKBJCPKEBP()
	{
		NIMFIAEKFGM dataById = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(KALELNHKEBM);
		if (dataById != null)
		{
			List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.PDIFCPAFNNL);
			GCHBGNMMMHH();
			bool cEBFNMDHFAA = Singleton<MKEEOCNKMMM>.Instance.IPLBONLPFBP(KALELNHKEBM);
			int num = 0;
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				MJHJCPICCOD mJHJCPICCOD = KJFAOFOKOBD(num);
				mJHJCPICCOD.HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: true);
				mJHJCPICCOD.OEFDOBHINHI((uint)list.get_Item(num2).IMJMMNPMIEH, list.get_Item(num2).INBEPFFJIJG, 0L);
				mJHJCPICCOD.OEHACFHOMIH(cEBFNMDHFAA);
				num++;
			}
		}
	}

	private bool IGIGMFBACPM()
	{
		if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
		{
			return DDIJEDOJOMC != null;
		}
		return false;
	}

	private bool FEPNDAEEMAM(uint NPFIMMGKEMM)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(NPFIMMGKEMM).PBBLNJONGKH;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<MKEEOCNKMMM>.Instance.MHGFFEGFPMA(repeatedField[i]) != 2)
			{
				return false;
			}
		}
		if (!Singleton<MKEEOCNKMMM>.Instance.IPLBONLPFBP(NPFIMMGKEMM))
		{
			return false;
		}
		return true;
	}

	private void CCKIFCANLOO()
	{
		for (int num = KMMFAPHPICP.Count - 1; num >= 0; num--)
		{
			KMMFAPHPICP.get_Item(num).MHEEICBDOEE();
		}
		KMMFAPHPICP.Clear();
	}

	public override void ILPFDNLOLKC()
	{
		base.ILPFDNLOLKC();
		FHFFPEKHGMJ();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MEBPPGBJCDB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Tab");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NAIPOKEEICB = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_NumFull");
		DGMOECDBBGA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Reward");
		GLJLECKEDLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Claim");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		DNPOEILIAKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_No");
		BNACCHHPDEI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperScroll_QuestList");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		DDIJEDOJOMC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Reward");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
	}

	private void PEFEECLIDJG()
	{
		if (!MHIMOHKCHDD)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(6005u, MOFCONBGMND);
			Singleton<MessageSystemEx>.Instance.AddListener(6004u, AGAJLEOLIGO);
			MHIMOHKCHDD = true;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI(FIHPJMNDLKL.transform);
		CBKABDOEGFE = FIHPJMNDLKL.gameObject.GetComponent<Animator>();
		HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(394063);
		NKMKAMAAGBN();
		FAEGIFIGCJN();
		OJEBPCEDGBL();
		PEFEECLIDJG();
		CPAFDBFLNOH(BBGAEDPOPOM());
	}

	private MJHJCPICCOD KJFAOFOKOBD(int OGDJMLEPNMA)
	{
		if (OGDJMLEPNMA >= DIDPAHPCLOO.Count)
		{
			_ = DIDPAHPCLOO.Count;
			DIDPAHPCLOO.Add(new MJHJCPICCOD(DGMOECDBBGA.JBJILGPFMHJ()));
		}
		return DIDPAHPCLOO.get_Item(OGDJMLEPNMA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = OOHEMLBKHIA;
		MHCKECCEIAH.DCCGIKDBLPO(GLJLECKEDLM).onClick = AFMAEOONAGI;
	}

	private void AFMAEOONAGI(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<MKEEOCNKMMM>.Instance.CPCNBFMPLDE(KALELNHKEBM);
		}
	}

	private void OOHEMLBKHIA(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		NIMFIAEKFGM dataById = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(KALELNHKEBM);
		if (dataById == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		RepeatedField<uint> repeatedField = dataById.PBBLNJONGKH;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<MKEEOCNKMMM>.Instance.MHGFFEGFPMA(repeatedField[i]) == 1)
			{
				list.Add(repeatedField[i]);
			}
		}
		if (list.Count != 0)
		{
			Singleton<MKEEOCNKMMM>.Instance.KDJBMLGNOLJ(list.ToArray());
		}
	}

	private void BLNADMDHGNK()
	{
		if (IGIGMFBACPM())
		{
			FAJDLFCDJGP();
			BABBNBCLKHM();
			NHKBJCPKEBP();
			LCACKEEOODD();
		}
	}

	private void BABBNBCLKHM()
	{
		NIMFIAEKFGM dataById = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(KALELNHKEBM);
		if (dataById == null)
		{
			return;
		}
		int num = (int)dataById.AKHMGLPNDCP;
		JCCPKIKHAMA jCCPKIKHAMA = Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA();
		int num2 = ((jCCPKIKHAMA != null) ? Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(jCCPKIKHAMA.IEPFIONKBDG, MDNIILLFDAD: false, 0L) : 0);
		bool jLDANEKNAAH = false;
		RepeatedField<uint> repeatedField = dataById.PBBLNJONGKH;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<MKEEOCNKMMM>.Instance.MHGFFEGFPMA(repeatedField[i]) == 1)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		DDIJEDOJOMC.text = HOMJKCMHFCE.OEFJKLGKDEC(394088, num);
		int num3 = Mathf.Min(num2, num);
		ALECGJNLLNK.text = $"<color=\"#EFEFEF\"><size=50>{Mathf.Min(num2, num)}</size></color>/{num}";
		NAIPOKEEICB.text = num.ToString();
		AGOKBDPADPF.fillAmount = ((num > 0) ? ((float)num2 * 1f / (float)num) : 0f);
		NAIPOKEEICB.gameObject.KJKHOEOBEPE(num == num3);
		ALECGJNLLNK.gameObject.KJKHOEOBEPE(num != num3);
		bool flag = num <= 0 || num2 >= num;
		bool flag2 = flag && !Singleton<MKEEOCNKMMM>.Instance.IPLBONLPFBP(KALELNHKEBM);
		GLJLECKEDLM.gameObject.KJKHOEOBEPE(flag2);
		DNPOEILIAKM.gameObject.KJKHOEOBEPE(!flag);
		GNKBEFFADIE.gameObject.KJKHOEOBEPE(flag && !flag2);
		HHLCCPMCHCB?.transform?.parent?.parent.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void FAEGIFIGCJN()
	{
		BNACCHHPDEI.FNDPOPNPFMI = GMEFNBIMCGK;
		BNACCHHPDEI.PLPAJEHLGFB = LONFKADMIAH;
	}

	private void JANJCJEIHJC(uint IEILGMKCPBD)
	{
		if (IEILGMKCPBD == KALELNHKEBM)
		{
			return;
		}
		if (Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(IEILGMKCPBD))
		{
			if (Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(IEILGMKCPBD - 1))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(394140));
				return;
			}
			NIMFIAEKFGM dataById = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(IEILGMKCPBD - 1);
			JCCPKIKHAMA jCCPKIKHAMA = Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA();
			int num = ((jCCPKIKHAMA != null) ? Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(jCCPKIKHAMA.IEPFIONKBDG, MDNIILLFDAD: false, 0L) : 0);
			int num2 = ((dataById != null) ? ((int)dataById.AKHMGLPNDCP - num) : 0);
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(394139, num2));
		}
		else
		{
			CPAFDBFLNOH(IEILGMKCPBD);
		}
	}
}

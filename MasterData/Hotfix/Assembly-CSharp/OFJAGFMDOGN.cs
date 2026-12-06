using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OFJAGFMDOGN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool EALCPMALNGP;

	private int FDOLDIDPFDN = -1;

	private uint GJFJENDIOJI;

	private LFEPPEKACGB AIDJMDJKAOM;

	private uint GMKKKMFNPDE;

	private Color MEBHHMDJBKK = new Color(175f / 255f, 175f / 255f, 175f / 255f, 0.2f);

	private Color DKLKDAHJIKF = new Color(0f, 241f / 255f, 117f / 255f, 1f);

	private LuaBindingNew EBPOFLJGDIC;

	private Text HLPPFKJPFLJ;

	private Text ALECGJNLLNK;

	private Text NGAJAJELKEO;

	private Text KBADMONMIGD;

	private Button GDAFPBPJKPG;

	private GFButton HDHOGKDIEHM;

	private GFButton EKJJCGOMBKL;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button LIDFEFMDLJO;

	private Button MJJFIFEMOPC;

	private Button EKLHLCICAGO;

	private Button GHDMDAPFCCB;

	private Button NAOJFEMEPIJ;

	private Button AGPLEHHNMDL;

	private Button NCIKFBFOOAM;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform ENOCCJNCOLM;

	private RectTransform OKJNJOILMAL;

	private RectTransform OIALDDAMEEM;

	private RectTransform DLKGNKNFGEA;

	private RectTransform IEJHJIABFJL;

	private RectTransform IBPEFIJPJMF;

	private RectTransform HIOPHBGNIJC;

	private RectTransform IHLMDHMDNCO;

	private RectTransform KLMNLMBHHEI;

	private Animator KNLOEPNJDIK;

	private RectTransform PBHMMEDILKH;

	private Image AIJFDLDGAEE;

	private Image GCLAMIDCKEG;

	private GrabScreen MGHEEDMCHNN;

	private RectTransform ENINPNJOGFG;

	private Text AEAEMNGPIFA;

	private Text IIPGANJPIOF;

	private Text LNCNOHPMCPP;

	private RectTransform IJNPPJPDKPF;

	private Button JPEEFKIHBGL;

	private RectTransform NDKOJOFAAGL;

	private Text DFFOHNDADIB;

	private RectTransform ADILEONIOOI;

	private RectTransform BFECMAMMEGP;

	private Text NNDLPBCCKGK;

	private Text AIKHBBGPPJH;

	private GFButton HIGHIHJLPBI;

	private RectTransform JPOBOONGLLJ;

	private RectTransform FGLCFOLCJFK;

	private void LAFDJJHLCBI()
	{
		AIFHJFOPFIN aIFHJFOPFIN = new AIFHJFOPFIN();
		aIFHJFOPFIN.DOKEHGGFDAJ = false;
		aIFHJFOPFIN.ANDCNHLIADE = GMKKKMFNPDE;
		Singleton<IPEDFCLPJCD>.Instance.APFLLCOLBPC(aIFHJFOPFIN);
	}

	private void JGIKMJDFEHG()
	{
		IJKDCHLGEMB();
		HNPDKPBBNJF.BOCNBCKMHOI(MJJFIFEMOPC, ECACABAAFDJ: true);
	}

	private void NFBBHIJFLPB()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(IJNPPJPDKPF, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(IHLMDHMDNCO, ECACABAAFDJ: false);
		List<EOICOPLMKAL> list = Singleton<IPEDFCLPJCD>.Instance.ANCGNMMHFNI(GMKKKMFNPDE, 0);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == null)
			{
				continue;
			}
			uint num = list.get_Item(i).OMPKIALFHKL;
			uint num2 = Singleton<JPNCPBHPNLA>.Instance.DNGCDPOAHFN(num);
			if (num2 != 0 && num2 != num)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num2);
				if (eOICOPLMKAL != null)
				{
					list.set_Item(i, eOICOPLMKAL);
				}
			}
		}
		AKBJJOPGJOK.PIMFAIONHIB(IHLMDHMDNCO.GetComponent<ScrollListChild>(), list, null, AKBJJOPGJOK.AMGJIAEKMHG.MeDefend);
		HNPDKPBBNJF.BOCNBCKMHOI(IHLMDHMDNCO, ECACABAAFDJ: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HLPPFKJPFLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PvpMapTittle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NGAJAJELKEO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buy");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HDHOGKDIEHM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnTeamA");
		EKJJCGOMBKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnTeamB");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		LIDFEFMDLJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExitGame");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Edit");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Preview");
		AGPLEHHNMDL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Content");
		NCIKFBFOOAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Content1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		ENOCCJNCOLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot");
		OKJNJOILMAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DotItem");
		OIALDDAMEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Open");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		IEJHJIABFJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotUsedBg");
		IBPEFIJPJMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UesdBg");
		HIOPHBGNIJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Consume");
		IHLMDHMDNCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeamContent");
		KLMNLMBHHEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeamSwitch");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PBHMMEDILKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeamSwitchText");
		AIJFDLDGAEE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgR");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MGHEEDMCHNN = EBPOFLJGDIC.GMBACJEEACH<GrabScreen>("mGrabScreen_Root");
		ENINPNJOGFG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LastTime");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		IIPGANJPIOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MachineNum");
		LNCNOHPMCPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SeasonAttr");
		IJNPPJPDKPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Machine");
		JPEEFKIHBGL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LvUp");
		NDKOJOFAAGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LimitedUPTime");
		DFFOHNDADIB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyTime");
		ADILEONIOOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LimitedBuyTime");
		BFECMAMMEGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvUp");
		NNDLPBCCKGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalType");
		AIKHBBGPPJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UPType");
		HIGHIHJLPBI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RankAddition");
		JPOBOONGLLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MacineEffect");
		FGLCFOLCJFK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ViewSwitch");
	}

	private void JEIIPEMJPPA()
	{
		KeyValuePair<uint, bool> keyValuePair = Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.get_Item(FDOLDIDPFDN);
		HNPDKPBBNJF.BOCNBCKMHOI(OIALDDAMEEM, keyValuePair.Value);
		HNPDKPBBNJF.BOCNBCKMHOI(DLKGNKNFGEA, !keyValuePair.Value);
		if (keyValuePair.Value)
		{
			if (keyValuePair.Key != GJFJENDIOJI)
			{
				KNLOEPNJDIK.SetInteger("Action", 0);
			}
			else
			{
				KNLOEPNJDIK.SetInteger("Action", 2);
			}
		}
		else
		{
			KNLOEPNJDIK.SetInteger("Action", 0);
			Singleton<IPEDFCLPJCD>.Instance.DEHEHJOOCIO((int)AIDJMDJKAOM.DHEBALHNDKJ, 2);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(IEJHJIABFJL, keyValuePair.Key != GJFJENDIOJI);
		HNPDKPBBNJF.BOCNBCKMHOI(IBPEFIJPJMF, keyValuePair.Key == GJFJENDIOJI);
		HLPPFKJPFLJ.text = AIDJMDJKAOM.DGKHOLGDEGE.EFBNCCHMFCE;
		ALECGJNLLNK.text = Singleton<IPEDFCLPJCD>.Instance.NNHHFBKFNMO(GMKKKMFNPDE, 0).ToString();
		HNPDKPBBNJF.BOCNBCKMHOI(KLMNLMBHHEI, AIDJMDJKAOM.NIJHKKMNLPO.Count > 1);
		HNPDKPBBNJF.BOCNBCKMHOI(PBHMMEDILKH, AIDJMDJKAOM.NIJHKKMNLPO.Count > 1);
		AIJFDLDGAEE.sprite = APCFNMEIDEM.DJPIJMGCPPB("PVPPic/" + AIDJMDJKAOM.NEPJLIAPDPK);
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(AIDJMDJKAOM.JHJIMFFPCII);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(dataById.LCHJEDDDPLP);
		}
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC((int)(120126 + AIDJMDJKAOM.JAIKEODLIDN));
		AIKHBBGPPJH.text = "";
	}

	private void JKEJNBDKOMC()
	{
		RectTransform oKJNJOILMAL = OKJNJOILMAL;
		RectTransform eNOCCJNCOLM = ENOCCJNCOLM;
		HNPDKPBBNJF.BOCNBCKMHOI(oKJNJOILMAL, ECACABAAFDJ: false);
		for (int i = 0; i < Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.Count; i++)
		{
			GameObject gameObject;
			if (eNOCCJNCOLM.childCount > i + 1)
			{
				gameObject = eNOCCJNCOLM.transform.GetChild(i + 1).gameObject;
			}
			else
			{
				gameObject = Object.Instantiate(oKJNJOILMAL.gameObject);
				MHCKECCEIAH.AEADHDGMMFL(gameObject, eNOCCJNCOLM);
			}
			HNPDKPBBNJF.BOCNBCKMHOI(gameObject, ECACABAAFDJ: true);
			Image component = gameObject.transform.Find("ImgBg").GetComponent<Image>();
			component.color = MEBHHMDJBKK;
			GameObject gameObject2 = gameObject.transform.Find("Outline").gameObject;
			KeyValuePair<uint, bool> keyValuePair = Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.get_Item(i);
			HNPDKPBBNJF.BOCNBCKMHOI(gameObject2, keyValuePair.Key == GMKKKMFNPDE);
			if (keyValuePair.Key == GJFJENDIOJI)
			{
				component.color = DKLKDAHJIKF;
			}
			else
			{
				component.color = MEBHHMDJBKK;
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPVPDefenseTeamDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MJJFIFEMOPC).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LAFDJJHLCBI();
		};
		CPABNECANMF(KeyCode.Escape, NLHEFBAELJH);
		MPCNKJNKGOL();
	}

	private void IJKDCHLGEMB()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(EKLHLCICAGO.transform.parent, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NAOJFEMEPIJ.transform.parent, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NGAJAJELKEO, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GHDMDAPFCCB.transform.parent, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HIOPHBGNIJC, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(JPEEFKIHBGL, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(ADILEONIOOI, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NDKOJOFAAGL, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(BFECMAMMEGP, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(ADILEONIOOI, ECACABAAFDJ: false);
	}

	private void MPCNKJNKGOL()
	{
		Singleton<IPEDFCLPJCD>.Instance.GGPOIFBCKBB();
		GJFJENDIOJI = Singleton<IPEDFCLPJCD>.Instance.POHBCKDKLAP;
		GMKKKMFNPDE = GJFJENDIOJI;
		AIDJMDJKAOM = LKPKEOCIFAI.EPCHCJNLCCM.GetDataById(GJFJENDIOJI);
		EALCPMALNGP = true;
		HNPDKPBBNJF.BOCNBCKMHOI(FGLCFOLCJFK, Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.Count > 1);
	}

	[CompilerGenerated]
	private void DNLOLIPDEBL(GameObject PJIBLJBPEAO)
	{
		LAFDJJHLCBI();
	}

	private void IHNOLOGKFFD()
	{
		JEIIPEMJPPA();
		JKEJNBDKOMC();
		NFBBHIJFLPB();
		JGIKMJDFEHG();
		LODNKPAEEKB();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (EALCPMALNGP)
		{
			if (FDOLDIDPFDN < 0)
			{
				GFMFHNLGIII();
			}
			else
			{
				JMCLNBMIDCA(FDOLDIDPFDN);
			}
			EALCPMALNGP = false;
		}
	}

	private void LODNKPAEEKB()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HIGHIHJLPBI, ECACABAAFDJ: false);
	}

	private void GFMFHNLGIII()
	{
		uint num = Singleton<IPEDFCLPJCD>.Instance.DOLFJCJIEPM();
		int jFDBEBMJNEE = 0;
		for (int i = 0; i < Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.Count; i++)
		{
			if (Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.get_Item(i).Key == num)
			{
				jFDBEBMJNEE = i;
				break;
			}
		}
		JMCLNBMIDCA(jFDBEBMJNEE);
	}

	public OFJAGFMDOGN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void JMCLNBMIDCA(int JFDBEBMJNEE)
	{
		FDOLDIDPFDN = JFDBEBMJNEE;
		if (FDOLDIDPFDN < 0)
		{
			FDOLDIDPFDN = 0;
		}
		GMKKKMFNPDE = Singleton<IPEDFCLPJCD>.Instance.DJIBBPINFBN.get_Item(FDOLDIDPFDN).Key;
		AIDJMDJKAOM = LKPKEOCIFAI.EPCHCJNLCCM.GetDataById(GMKKKMFNPDE);
		IHNOLOGKFFD();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEPBDILMHEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class HMDOEMFCAOP
	{
		public uint NGOCNKHHEDF;

		public uint GAHPMJJMKDD;

		public Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> CDGBJPIFIIN;

		public HMDOEMFCAOP(uint KHLMPDEDEAD, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
		{
			CDGBJPIFIIN = MLMFBAEMDBM;
			NGOCNKHHEDF = KHLMPDEDEAD;
		}
	}

	public class HLJEEKKEEPI
	{
		private Text DCLHIBHKHKB;

		private Text ALECGJNLLNK;

		private Button LKOCLLANNLM;

		private ScrollListChild IKLOPAMNBPF;

		private Image GEIMLLHGDCC;

		private Image JBOALMDMKFM;

		private Text JEFNCPAIKOK;

		private Action<int> JKEHPFJFLLO;

		private int GBFDGLCHEBG;

		public void GCOIBHGFMOC()
		{
			LKOCLLANNLM.onClick.RemoveListener(LFOBCGNGCPB);
		}

		public void OCJHPGDFPFE(bool AEGBDPPNNHC)
		{
			LKOCLLANNLM.interactable = !AEGBDPPNNHC;
		}

		public HLJEEKKEEPI(Transform IIHMKDNGOAA, Action<int> CFDNLPJPICF)
		{
			JKEHPFJFLLO = CFDNLPJPICF;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
			component.DEEGNNPPAOH<Text>("mText_Num", out ALECGJNLLNK);
			component.DEEGNNPPAOH<Button>("mBtn_RogueSettlementChrItem", out LKOCLLANNLM);
			component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_GrpStage", out IKLOPAMNBPF);
			component.DEEGNNPPAOH<Image>("mImage_Char", out GEIMLLHGDCC);
			component.DEEGNNPPAOH<Image>("mImage_Line", out JBOALMDMKFM);
			LuaBindingNew component2 = IKLOPAMNBPF.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
			if (component2 != null)
			{
				component2.DEEGNNPPAOH<Text>("mText_Num", out JEFNCPAIKOK);
			}
			LKOCLLANNLM.onClick.AddListener(LFOBCGNGCPB);
		}

		public void PKBKGFGNFBL(int JFDBEBMJNEE, uint GLMHFKJLMDP, uint MFEDIPDEJIO, uint NLCJHAFHLMG)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			if (NLCJHAFHLMG != 0)
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
				GEIMLLHGDCC.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById2.CLPIBAHMDDP);
			}
			else
			{
				GEIMLLHGDCC.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
			}
			JBOALMDMKFM.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
			JEFNCPAIKOK.text = MFEDIPDEJIO.ToString();
			if (!IAGMCJFLOIF.GDFMBHJDOPB(GLMHFKJLMDP, MFEDIPDEJIO, out var HIHOPLBLHGM))
			{
				ICGIBJMKKJL.HCACLDKOOCC("not find preset, gunId:{0}, grade:{1}", GLMHFKJLMDP, MFEDIPDEJIO);
			}
			else
			{
				ALECGJNLLNK.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HIHOPLBLHGM).ToString();
			}
		}

		private void LFOBCGNGCPB()
		{
			JKEHPFJFLLO?.Invoke(GBFDGLCHEBG);
		}
	}

	public class EEMMLMJNEBA
	{
		public enum DBJEKGBIDPK
		{
			Locked,
			Unlock,
			Complete
		}

		private const string KLPKAHHIPML = "State";

		private Button GJPKIPBFFGJ;

		private Animator EOBHELMIIEL;

		private Action<int> JKEHPFJFLLO;

		private int GBFDGLCHEBG;

		private void LFOBCGNGCPB()
		{
			JKEHPFJFLLO?.Invoke(GBFDGLCHEBG);
		}

		public void LPPAJJGAGKC(DBJEKGBIDPK DCNCKLOKFJM)
		{
			EOBHELMIIEL?.SetInteger("State", (int)DCNCKLOKFJM);
		}

		public void OCJHPGDFPFE(bool AEGBDPPNNHC)
		{
			GJPKIPBFFGJ.interactable = !AEGBDPPNNHC;
		}

		public void GCOIBHGFMOC()
		{
			GJPKIPBFFGJ.onClick.RemoveListener(LFOBCGNGCPB);
		}

		public EEMMLMJNEBA(int JFDBEBMJNEE, Transform IIHMKDNGOAA, Action<int> CFDNLPJPICF)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
			component.DEEGNNPPAOH<Button>("mBtn_Action", out GJPKIPBFFGJ);
			JKEHPFJFLLO = CFDNLPJPICF;
			GJPKIPBFFGJ.onClick.AddListener(LFOBCGNGCPB);
		}
	}

	private Animator EOBHELMIIEL;

	private Button GDAFPBPJKPG;

	private ScrollListChild LDJJMLPDBOM;

	private SuperGridScrollerController JGEMGFBLDLH;

	private Button AHALFCEAADG;

	private Button NONDINHJAPC;

	private Button HJJLEPFBAKM;

	private Button KNJDMAGLCDA;

	private Button GHICMMNPMOA;

	private Button MGHAGOMOABH;

	private Text APCGOKGBMKG;

	private Text MOEDAPCIJMG;

	private Button ODBAMPINEPF;

	private Image IIFOGNJODMD;

	private Text BOJBMFKGDHI;

	private RectTransform JKOHDPMFACP;

	private Text GLLBONAPAIB;

	private UIRichText JMCCHBGLAMG;

	private RectTransform HIOPHBGNIJC;

	private Image CGKENPOKDAK;

	private Text KADEKAAFPIN;

	private Button NFHKGNKMNDK;

	private RectTransform NGAHDLCHJLE;

	private Text LKELMKFCCPJ;

	private RectTransform GKDDENBLEGI;

	private Text HDKDHJPCJEN;

	private Animator GPIJIJMOLKL;

	private Button GDCMHBBDIEF;

	private HMDOEMFCAOP ADDKIFNONCJ;

	private List<EEMMLMJNEBA> APOBHFKIFCH = new List<EEMMLMJNEBA>(6);

	private int KDBKJBIHIMA = -1;

	private int ILFOCCOEHEM = -1;

	private RepeatedField<FBGCLIOMHED> DJLFGDPMBPO;

	private EOICOPLMKAL BHADJBBLBDL;

	private uint IFIAOCGNNBN;

	private HOOKCBGHHLC MHCDEOOJCCM;

	private void FFJIENICOFH(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= APOBHFKIFCH.Count)
		{
			JFDBEBMJNEE = APOBHFKIFCH.Count - 1;
		}
		ILFOCCOEHEM = JFDBEBMJNEE;
		for (int i = 0; i < APOBHFKIFCH.Count; i++)
		{
			APOBHFKIFCH.get_Item(i).OCJHPGDFPFE(i == ILFOCCOEHEM);
		}
		LBLIEADLDHA();
	}

	[CompilerGenerated]
	private void MOPODMPHFIG(int CLPIBAHMDDP)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void ICNMENNOKGM()
	{
		FPJNGMHIONI bBMNEBPFMPL = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, 0u, 2u, (int CLPIBAHMDDP) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}, bBMNEBPFMPL);
	}

	private void CLADADELILG(int JFDBEBMJNEE)
	{
		KDBKJBIHIMA = JFDBEBMJNEE;
		uint gLMHFKJLMDP = DJLFGDPMBPO[KDBKJBIHIMA].OMPKIALFHKL;
		uint mFEDIPDEJIO = DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE;
		if (IAGMCJFLOIF.GDFMBHJDOPB(gLMHFKJLMDP, mFEDIPDEJIO, out var HIHOPLBLHGM))
		{
			BHADJBBLBDL = EOICOPLMKAL.PGNLCLGAJCO(HIHOPLBLHGM);
		}
		uint jFDBEBMJNEE = DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE;
		GPIJIJMOLKL.SetTrigger("Switch");
		FFJIENICOFH((int)jFDBEBMJNEE);
		BLNADMDHGNK();
	}

	public DEPBDILMHEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void GKHIABNLNHG(uint KOKKEMABOMA)
	{
		Transform transform = LDJJMLPDBOM.JBJILGPFMHJ();
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImage_ResourceIcon");
		HDKDHJPCJEN = component.GMBACJEEACH<Text>("mText_Num");
		aAKDAINNPBB.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		component.GMBACJEEACH<Button>("mBtn_Plus").gameObject.SetActive(value: false);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	private void BLNADMDHGNK()
	{
		APPFLJMAFAK();
		JGEMGFBLDLH.OOBMAFNFHCM();
		uint num = DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE;
		bool flag = num == 6;
		GPIJIJMOLKL.SetInteger("Activation", flag ? 1 : 0);
		for (int i = 0; i < APOBHFKIFCH.Count; i++)
		{
			if (flag)
			{
				APOBHFKIFCH.get_Item(i).LPPAJJGAGKC(EEMMLMJNEBA.DBJEKGBIDPK.Complete);
				continue;
			}
			if (num > i)
			{
				APOBHFKIFCH.get_Item(i).LPPAJJGAGKC(EEMMLMJNEBA.DBJEKGBIDPK.Unlock);
			}
			else
			{
				APOBHFKIFCH.get_Item(i).LPPAJJGAGKC(EEMMLMJNEBA.DBJEKGBIDPK.Locked);
			}
			APOBHFKIFCH.get_Item(i).OCJHPGDFPFE(i == ILFOCCOEHEM);
		}
		LBLIEADLDHA();
	}

	private void GKLOCCJHCMN(LoopGridViewItem HPPBJHDCLJE)
	{
		HLJEEKKEEPI iMBDBDFDNLH = new HLJEEKKEEPI(HPPBJHDCLJE.transform, CLADADELILG);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41103u, BNNMALFKLGH);
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		ODBAMPINEPF.onClick.RemoveListener(FJIBCINGEMN);
		NFHKGNKMNDK.onClick.RemoveListener(HENEFEOJKDA);
		JGEMGFBLDLH.NBMOCKPCHGI();
		foreach (EEMMLMJNEBA item in APOBHFKIFCH)
		{
			item.GCOIBHGFMOC();
		}
		APOBHFKIFCH.Clear();
		KDBKJBIHIMA = -1;
		ILFOCCOEHEM = -1;
	}

	private void LBLIEADLDHA()
	{
		if (ILFOCCOEHEM < 0)
		{
			return;
		}
		uint gLMHFKJLMDP = DJLFGDPMBPO[KDBKJBIHIMA].OMPKIALFHKL;
		uint num = DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE;
		APCGOKGBMKG.text = HOMJKCMHFCE.OEFJKLGKDEC(170000 + ILFOCCOEHEM + 1);
		NGAHDLCHJLE.gameObject.SetActive(ILFOCCOEHEM > num);
		HIOPHBGNIJC.gameObject.SetActive(ILFOCCOEHEM == num);
		NFHKGNKMNDK.gameObject.SetActive(ILFOCCOEHEM == num);
		if (ILFOCCOEHEM == num)
		{
			int num2 = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.EIHFHKJHIGM;
			int num3 = PBHNNFLPLEH.GMBACJEEACH().BMDHINEFKFN(gLMHFKJLMDP, num + 1);
			if (num2 >= num3)
			{
				KADEKAAFPIN.text = $"{num2}/{num3}";
			}
			else
			{
				KADEKAAFPIN.text = $"<color=#D44848>{num2}</color>/{num3}";
			}
		}
		LKELMKFCCPJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(102106), ILFOCCOEHEM);
		GKDDENBLEGI.gameObject.SetActive(ILFOCCOEHEM < num);
		long id = BHADJBBLBDL.MFEDIPDEJIO * 100 + ILFOCCOEHEM + 2;
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(id);
		IFIAOCGNNBN = BHADJBBLBDL.LGNLJKNIPJI(dataById.DOBLPHAOLEE[0]);
		MHCDEOOJCCM = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IFIAOCGNNBN);
		if (MHCDEOOJCCM != null)
		{
			MOEDAPCIJMG.text = MHCDEOOJCCM.LOFOELMBDBM.EFBNCCHMFCE;
			IIFOGNJODMD.sprite = APCFNMEIDEM.FJJMIHIFIEA(MHCDEOOJCCM.HJANMMINPGN);
			if (ILFOCCOEHEM >= BHADJBBLBDL.LLAAIHEOMDD)
			{
				uint num4 = BHADJBBLBDL.MIPAGLPKDPC(MHCDEOOJCCM.IHCHOJFOAAJ);
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num4);
				BOJBMFKGDHI.text = $"Lv.{dataById2.JJDBINEHHEK}";
				JKOHDPMFACP.gameObject.SetActive(value: true);
				GLLBONAPAIB.gameObject.SetActive(value: true);
				GLLBONAPAIB.text = $"Lv.{MHCDEOOJCCM.JJDBINEHHEK}";
			}
			else
			{
				BOJBMFKGDHI.text = $"Lv.{MHCDEOOJCCM.JJDBINEHHEK}";
				JKOHDPMFACP.gameObject.SetActive(value: false);
				GLLBONAPAIB.gameObject.SetActive(value: false);
			}
			EEEDIEHKNPC hEPFGNFKAMD = BHADJBBLBDL.HHIIIPLDFID(ILFOCCOEHEM + 1);
			JMCCHBGLAMG.text = BHADJBBLBDL.AGIJELEGHFM(MHCDEOOJCCM.BJHIGAPDGBP, MHCDEOOJCCM.OLCEPMPOFGP.EFBNCCHMFCE, hEPFGNFKAMD);
		}
	}

	[CompilerGenerated]
	private void JPDPIIAFPIH(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(381149));
		}
		DJLFGDPMBPO = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.AIHNOHMJAKL;
		JGEMGFBLDLH.OOBMAFNFHCM();
		ILFOCCOEHEM = (int)DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE;
		if (ILFOCCOEHEM >= 6)
		{
			ILFOCCOEHEM = 5;
		}
		BLNADMDHGNK();
	}

	private void FJIBCINGEMN()
	{
		if (BHADJBBLBDL != null && MHCDEOOJCCM != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkillInfoDialog, new CFAIHGELHLH.JKHJANAKHBA
			{
				DDNBHKNHDBN = MHCDEOOJCCM,
				GOIGHHDIENL = BHADJBBLBDL,
				IGOKDMINHEG = (BHADJBBLBDL == null),
				IKMMJOALFLE = ILFOCCOEHEM + 1,
				IBBFCAAOENK = false,
				AKHADBCJLLF = 2u
			});
		}
	}

	private void PMFPKGHKKNI()
	{
		int num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.EIHFHKJHIGM;
		foreach (FBGCLIOMHED item in DJLFGDPMBPO)
		{
			if (item.FFILLFGDAOE == 6)
			{
				continue;
			}
			int num2 = PBHNNFLPLEH.GMBACJEEACH().BMDHINEFKFN(item.OMPKIALFHKL, item.FFILLFGDAOE + 1);
			if (num2 > 0 && num >= num2)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381150), (object PDHMIFOADMN) =>
				{
					ICNMENNOKGM();
				}, (object p) =>
				{
				});
				return;
			}
		}
		ICNMENNOKGM();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
		component.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		component.DEEGNNPPAOH<ScrollListChild>("mList_Resource", out LDJJMLPDBOM);
		component.DEEGNNPPAOH<SuperGridScrollerController>("mList_Gun", out JGEMGFBLDLH);
		component.DEEGNNPPAOH<Button>("mBtn_Bone1", out AHALFCEAADG);
		component.DEEGNNPPAOH<Button>("mBtn_Bone2", out NONDINHJAPC);
		component.DEEGNNPPAOH<Button>("mBtn_Bone3", out HJJLEPFBAKM);
		component.DEEGNNPPAOH<Button>("mBtn_Bone4", out KNJDMAGLCDA);
		component.DEEGNNPPAOH<Button>("mBtn_Bone5", out GHICMMNPMOA);
		component.DEEGNNPPAOH<Button>("mBtn_Bone6", out MGHAGOMOABH);
		component.DEEGNNPPAOH<Text>("mText_StageName", out APCGOKGBMKG);
		component.DEEGNNPPAOH<Text>("mText_SkillName", out MOEDAPCIJMG);
		component.DEEGNNPPAOH<Button>("mBtn_Skill", out ODBAMPINEPF);
		component.DEEGNNPPAOH<Image>("mImg_SkillIcon", out IIFOGNJODMD);
		component.DEEGNNPPAOH<Text>("mText_LvBefore", out BOJBMFKGDHI);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Arrow", out JKOHDPMFACP);
		component.DEEGNNPPAOH<Text>("mText_LvAfter", out GLLBONAPAIB);
		component.DEEGNNPPAOH<UIRichText>("mText_SkillDesc", out JMCCHBGLAMG);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Consume", out HIOPHBGNIJC);
		component.DEEGNNPPAOH<Image>("mImg_ConsumeIcon", out CGKENPOKDAK);
		component.DEEGNNPPAOH<Text>("mText_ConsumeNum", out KADEKAAFPIN);
		component.DEEGNNPPAOH<Button>("mBtn_StageUp", out NFHKGNKMNDK);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Locked", out NGAHDLCHJLE);
		component.DEEGNNPPAOH<Text>("mText_LockTips", out LKELMKFCCPJ);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Complete", out GKDDENBLEGI);
		component.DEEGNNPPAOH<Animator>("mAni_Bone", out GPIJIJMOLKL);
		component.DEEGNNPPAOH<Button>("mBtn_Consume", out GDCMHBBDIEF);
	}

	private void APPFLJMAFAK()
	{
		if (!(HDKDHJPCJEN == null))
		{
			HDKDHJPCJEN.text = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.EIHFHKJHIGM.ToString();
		}
	}

	[CompilerGenerated]
	private void CDECPGBOCJL(object PDHMIFOADMN)
	{
		ICNMENNOKGM();
	}

	private void HENEFEOJKDA()
	{
		int num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.EIHFHKJHIGM;
		int num2 = PBHNNFLPLEH.GMBACJEEACH().BMDHINEFKFN(DJLFGDPMBPO[KDBKJBIHIMA].OMPKIALFHKL, DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE + 1);
		if (num < num2)
		{
			PDOCNHDPILG.LMNJKPJOPIG(381148);
			return;
		}
		FPJNGMHIONI bBMNEBPFMPL = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, DJLFGDPMBPO[KDBKJBIHIMA].OMPKIALFHKL, 0u, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(381149));
			}
			DJLFGDPMBPO = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.AIHNOHMJAKL;
			JGEMGFBLDLH.OOBMAFNFHCM();
			ILFOCCOEHEM = (int)DJLFGDPMBPO[KDBKJBIHIMA].FFILLFGDAOE;
			if (ILFOCCOEHEM >= 6)
			{
				ILFOCCOEHEM = 5;
			}
			BLNADMDHGNK();
		}, bBMNEBPFMPL);
	}

	protected override void FAGHHFMMNLH()
	{
		ADDKIFNONCJ = (HMDOEMFCAOP)MMCIMBBDCPD.CEGOMBCLFEM;
		ADDKIFNONCJ.CDGBJPIFIIN?.Invoke(this);
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		Singleton<MessageSystemEx>.Instance.AddListener(41103u, BNNMALFKLGH);
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		ODBAMPINEPF.onClick.AddListener(FJIBCINGEMN);
		NFHKGNKMNDK.onClick.AddListener(HENEFEOJKDA);
		LDJJMLPDBOM.PNIJEOPHBEE();
		DJLINFAFMOE dataById = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE);
		GKHIABNLNHG(dataById.MFEDIPDEJIO);
		CGKENPOKDAK.sprite = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.EDEEPCOKAAE();
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.GEHDGIPELJC);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(GDCMHBBDIEF.gameObject, dataById2, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		JGEMGFBLDLH.FNDPOPNPFMI = GKLOCCJHCMN;
		JGEMGFBLDLH.PLPAJEHLGFB = LHHHPBKIBJF;
		DJLFGDPMBPO = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.AIHNOHMJAKL;
		JGEMGFBLDLH.NDHGHLJMJKB = DJLFGDPMBPO.Count;
		APOBHFKIFCH.Add(new EEMMLMJNEBA(0, AHALFCEAADG.transform, FFJIENICOFH));
		APOBHFKIFCH.Add(new EEMMLMJNEBA(1, NONDINHJAPC.transform, FFJIENICOFH));
		APOBHFKIFCH.Add(new EEMMLMJNEBA(2, HJJLEPFBAKM.transform, FFJIENICOFH));
		APOBHFKIFCH.Add(new EEMMLMJNEBA(3, KNJDMAGLCDA.transform, FFJIENICOFH));
		APOBHFKIFCH.Add(new EEMMLMJNEBA(4, GHICMMNPMOA.transform, FFJIENICOFH));
		APOBHFKIFCH.Add(new EEMMLMJNEBA(5, MGHAGOMOABH.transform, FFJIENICOFH));
		CLADADELILG(0);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is HLJEEKKEEPI hLJEEKKEEPI)
		{
			FBGCLIOMHED fBGCLIOMHED = DJLFGDPMBPO[JFDBEBMJNEE];
			hLJEEKKEEPI.PKBKGFGNFBL(JFDBEBMJNEE, fBGCLIOMHED.OMPKIALFHKL, fBGCLIOMHED.FFILLFGDAOE, fBGCLIOMHED.OKKOOLHAJIJ);
			hLJEEKKEEPI.OCJHPGDFPFE(JFDBEBMJNEE == KDBKJBIHIMA);
		}
	}

	private void BNNMALFKLGH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		APPFLJMAFAK();
	}
}

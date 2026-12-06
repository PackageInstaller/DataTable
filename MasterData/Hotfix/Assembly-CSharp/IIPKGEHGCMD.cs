using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIPKGEHGCMD : AAKMOBMEIBK
{
	public sealed class AMJKJLJJLGK
	{
		public uint NGOCNKHHEDF;

		public JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN CKAMNIGDBJH;

		public AMJKJLJJLGK(uint KHLMPDEDEAD)
		{
			NGOCNKHHEDF = KHLMPDEDEAD;
		}
	}

	private class KMBFOMAKLDI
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

		public KMBFOMAKLDI(Transform IIHMKDNGOAA, Action<int> CFDNLPJPICF)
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
			LKOCLLANNLM.ABKMCKCGHPF(LFOBCGNGCPB);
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
			if (!IHNMOEOLPGL.NBALAEIFIEO().GDFMBHJDOPB(GLMHFKJLMDP, MFEDIPDEJIO, out var HIHOPLBLHGM))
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
			ICGIBJMKKJL.HCACLDKOOCC("index:{0}", GBFDGLCHEBG);
			JKEHPFJFLLO?.Invoke(GBFDGLCHEBG);
		}

		public void OCJHPGDFPFE(bool AEGBDPPNNHC)
		{
			LKOCLLANNLM.interactable = !AEGBDPPNNHC;
		}
	}

	private class FHPFBHBDCFJ
	{
		public enum NKDHJBPCIDP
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

		public void GCOIBHGFMOC()
		{
			GJPKIPBFFGJ.onClick.RemoveListener(LFOBCGNGCPB);
		}

		private void LFOBCGNGCPB()
		{
			JKEHPFJFLLO?.Invoke(GBFDGLCHEBG);
		}

		public void OCJHPGDFPFE(bool AEGBDPPNNHC)
		{
			GJPKIPBFFGJ.interactable = !AEGBDPPNNHC;
		}

		public FHPFBHBDCFJ(int JFDBEBMJNEE, Transform IIHMKDNGOAA, Action<int> CFDNLPJPICF)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
			component.DEEGNNPPAOH<Button>("mBtn_Action", out GJPKIPBFFGJ);
			JKEHPFJFLLO = CFDNLPJPICF;
			GJPKIPBFFGJ.ABKMCKCGHPF(LFOBCGNGCPB);
		}

		public void LPPAJJGAGKC(NKDHJBPCIDP DCNCKLOKFJM)
		{
			ICGIBJMKKJL.HCACLDKOOCC("state:{0}", DCNCKLOKFJM);
			EOBHELMIIEL?.SetInteger("State", (int)DCNCKLOKFJM);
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

	private ScrollListChild NEFNIJIMHJO;

	private AMJKJLJJLGK ADDKIFNONCJ;

	private List<FHPFBHBDCFJ> APOBHFKIFCH = new List<FHPFBHBDCFJ>(6);

	private int HGFJJBMMMNN = -1;

	[CompilerGenerated]
	private int PJPEFPCDDOD__BackingField = -1;

	private List<FBGCLIOMHED> DJLFGDPMBPO;

	private EOICOPLMKAL BHADJBBLBDL;

	private uint IFIAOCGNNBN;

	private HOOKCBGHHLC MHCDEOOJCCM;

	private KFJIBJKLGMP JCCKGPCDANN;

	private bool PJCPDPBONMD;

	private int ILFOCCOEHEM
	{
		[CompilerGenerated]
		get
		{
			return PJPEFPCDDOD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PJPEFPCDDOD__BackingField = value;
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		LuaBindingNew componentInChildren = component.JBJILGPFMHJ().GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		componentInChildren.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		componentInChildren.DEEGNNPPAOH<ScrollListChild>("mList_Resource", out LDJJMLPDBOM);
		componentInChildren.DEEGNNPPAOH<SuperGridScrollerController>("mList_Gun", out JGEMGFBLDLH);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Bone1", out AHALFCEAADG);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Bone2", out NONDINHJAPC);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Bone3", out HJJLEPFBAKM);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Bone4", out KNJDMAGLCDA);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Bone5", out GHICMMNPMOA);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Bone6", out MGHAGOMOABH);
		componentInChildren.DEEGNNPPAOH<Text>("mText_StageName", out APCGOKGBMKG);
		componentInChildren.DEEGNNPPAOH<Text>("mText_SkillName", out MOEDAPCIJMG);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Skill", out ODBAMPINEPF);
		componentInChildren.DEEGNNPPAOH<Image>("mImg_SkillIcon", out IIFOGNJODMD);
		componentInChildren.DEEGNNPPAOH<Text>("mText_LvBefore", out BOJBMFKGDHI);
		componentInChildren.DEEGNNPPAOH<RectTransform>("mTrans_Arrow", out JKOHDPMFACP);
		componentInChildren.DEEGNNPPAOH<Text>("mText_LvAfter", out GLLBONAPAIB);
		componentInChildren.DEEGNNPPAOH<UIRichText>("mText_SkillDesc", out JMCCHBGLAMG);
		componentInChildren.DEEGNNPPAOH<RectTransform>("mTrans_Consume", out HIOPHBGNIJC);
		componentInChildren.DEEGNNPPAOH<Image>("mImg_ConsumeIcon", out CGKENPOKDAK);
		componentInChildren.DEEGNNPPAOH<Text>("mText_ConsumeNum", out KADEKAAFPIN);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_StageUp", out NFHKGNKMNDK);
		componentInChildren.DEEGNNPPAOH<RectTransform>("mTrans_Locked", out NGAHDLCHJLE);
		componentInChildren.DEEGNNPPAOH<Text>("mText_LockTips", out LKELMKFCCPJ);
		componentInChildren.DEEGNNPPAOH<RectTransform>("mTrans_Complete", out GKDDENBLEGI);
		componentInChildren.DEEGNNPPAOH<Animator>("mAni_Bone", out GPIJIJMOLKL);
		componentInChildren.DEEGNNPPAOH<Button>("mBtn_Consume", out GDCMHBBDIEF);
		componentInChildren.DEEGNNPPAOH<ScrollListChild>("mScrollChildList_BuildPoint", out NEFNIJIMHJO);
	}

	public IIPKGEHGCMD(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	private void PMFPKGHKKNI()
	{
		int num = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL;
		foreach (FBGCLIOMHED item in DJLFGDPMBPO)
		{
			if (item.FFILLFGDAOE == 6)
			{
				continue;
			}
			uint num2 = FHCPLJEOFGN(DJLFGDPMBPO.get_Item(HGFJJBMMMNN));
			if (num2 != 0 && num >= num2)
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

	[CompilerGenerated]
	private unsafe void GFGMKJHGDED(int DCAPJGFNDFA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}

	private void BOKHMAMPPGE(ScrollListChild KPHLOFFFHHF, uint FEEMAKILMAO, uint OHGFDLGBBLE, bool DGNHFCONAAM)
	{
		LuaBindingNew component = KPHLOFFFHHF.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		Text text = component.GMBACJEEACH<Text>("mText_Name");
		Image image = component.GMBACJEEACH<Image>("mImg_Bg");
		Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImg_Icon");
		Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mTrans_Arrow");
		text.text = "+" + OHGFDLGBBLE;
		Color color = MCMDOCNFDEG.LJJHMIGICJE(FEEMAKILMAO);
		image.color = color;
		aAKDAINNPBB.NOKAKOLECDM(MCMDOCNFDEG.HDIKOIFJKPI(FEEMAKILMAO));
		aAKDAINNPBB2.KJKHOEOBEPE(DGNHFCONAAM);
	}

	private uint FHCPLJEOFGN(FBGCLIOMHED KDABDJKFIPN)
	{
		uint num = ADDKIFNONCJ.CKAMNIGDBJH.LIHAIAPLGMA;
		float num2 = 1f - (float)num / 1000f;
		return (uint)((float)LGFAIDCGEPJ.OGFHIEKPOKI(KDABDJKFIPN.OMPKIALFHKL, KDABDJKFIPN.FFILLFGDAOE).PNBLDENEGLI * num2);
	}

	protected override void KEINKKPOJNL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41103u, BNNMALFKLGH);
		base.KEINKKPOJNL();
	}

	private void HENEFEOJKDA()
	{
		int num = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL;
		FBGCLIOMHED fBGCLIOMHED = DJLFGDPMBPO.get_Item(HGFJJBMMMNN);
		uint num2 = FHCPLJEOFGN(fBGCLIOMHED);
		if (num < num2)
		{
			PDOCNHDPILG.LMNJKPJOPIG(381148);
		}
		else
		{
			if (PJCPDPBONMD)
			{
				return;
			}
			PJCPDPBONMD = true;
			OKPECGKGFLA.LHCOGPMPNBM(ADDKIFNONCJ.NGOCNKHHEDF, fBGCLIOMHED.OMPKIALFHKL, (int BPHHALPPCME) =>
			{
				PJCPDPBONMD = false;
				if (BPHHALPPCME == -1000001)
				{
					DJLFGDPMBPO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.BDFFMNOOPON(FGLDMNIDBMP: true);
					CLADADELILG(HGFJJBMMMNN);
				}
			});
		}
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

	protected override void KMOJODPFGFL()
	{
		base.KMOJODPFGFL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41103u, BNNMALFKLGH);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is KMBFOMAKLDI kMBFOMAKLDI)
		{
			FBGCLIOMHED fBGCLIOMHED = DJLFGDPMBPO.get_Item(JFDBEBMJNEE);
			kMBFOMAKLDI.PKBKGFGNFBL(JFDBEBMJNEE, fBGCLIOMHED.OMPKIALFHKL, fBGCLIOMHED.FFILLFGDAOE, fBGCLIOMHED.OKKOOLHAJIJ);
			kMBFOMAKLDI.OCJHPGDFPFE(JFDBEBMJNEE == HGFJJBMMMNN);
		}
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

	private void BNNMALFKLGH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		APPFLJMAFAK();
	}

	public override void JCIPJPLKGPA()
	{
		base.JCIPJPLKGPA();
		PMFPKGHKKNI();
	}

	private void LBLIEADLDHA()
	{
		if (ILFOCCOEHEM < 0)
		{
			return;
		}
		FBGCLIOMHED fBGCLIOMHED = DJLFGDPMBPO.get_Item(HGFJJBMMMNN);
		uint num = fBGCLIOMHED.FFILLFGDAOE;
		APCGOKGBMKG.text = HOMJKCMHFCE.OEFJKLGKDEC(170000 + ILFOCCOEHEM + 1);
		NGAHDLCHJLE.gameObject.SetActive(ILFOCCOEHEM > num);
		HIOPHBGNIJC.gameObject.SetActive(ILFOCCOEHEM == num);
		NFHKGNKMNDK.gameObject.SetActive(ILFOCCOEHEM == num);
		if (ILFOCCOEHEM == num)
		{
			int num2 = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL;
			uint num3 = FHCPLJEOFGN(fBGCLIOMHED);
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
			CHLAMKHMIIJ();
		}
	}

	[CompilerGenerated]
	private unsafe void ABJNKDNOOKN(object BPHHALPPCME)
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.GunStronger, JLDANEKNAAH: false);
		if (ADDKIFNONCJ.NGOCNKHHEDF == 0)
		{
			OKPECGKGFLA.MHHMADFPLIM(ADDKIFNONCJ.NGOCNKHHEDF, (int DCAPJGFNDFA) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Not a type handle*/;
			});
			return;
		}
		OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int DCAPJGFNDFA) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Not a type handle*/;
		});
	}

	[CompilerGenerated]
	private unsafe void BFHBFGHCIHK(int DCAPJGFNDFA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		ODBAMPINEPF.onClick.RemoveListener(FJIBCINGEMN);
		NFHKGNKMNDK.onClick.RemoveListener(HENEFEOJKDA);
		foreach (FHPFBHBDCFJ item in APOBHFKIFCH)
		{
			item.GCOIBHGFMOC();
		}
		APOBHFKIFCH.Clear();
		HGFJJBMMMNN = -1;
		ILFOCCOEHEM = -1;
	}

	private void APPFLJMAFAK()
	{
		if (!(HDKDHJPCJEN == null))
		{
			HDKDHJPCJEN.text = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL.ToString();
		}
	}

	[CompilerGenerated]
	private void FNIFOAOFKAF(object PDHMIFOADMN)
	{
		ICNMENNOKGM();
	}

	private void CLADADELILG(int JFDBEBMJNEE)
	{
		HGFJJBMMMNN = JFDBEBMJNEE;
		uint num = DJLFGDPMBPO.get_Item(HGFJJBMMMNN).OMPKIALFHKL;
		uint mFEDIPDEJIO = DJLFGDPMBPO.get_Item(HGFJJBMMMNN).FFILLFGDAOE;
		if (IHNMOEOLPGL.NBALAEIFIEO().GDFMBHJDOPB(num, mFEDIPDEJIO, out var HIHOPLBLHGM))
		{
			BHADJBBLBDL = EOICOPLMKAL.PGNLCLGAJCO(HIHOPLBLHGM);
		}
		uint num2 = ((DJLFGDPMBPO.get_Item(HGFJJBMMMNN).FFILLFGDAOE >= 6) ? (DJLFGDPMBPO.get_Item(HGFJJBMMMNN).FFILLFGDAOE - 1) : DJLFGDPMBPO.get_Item(HGFJJBMMMNN).FFILLFGDAOE);
		GPIJIJMOLKL.SetTrigger("Switch");
		ICGIBJMKKJL.HCACLDKOOCC($"gunId:{num}, vertebraIndex:{num2}");
		FFJIENICOFH((int)num2);
		BLNADMDHGNK();
	}

	private void GKLOCCJHCMN(LoopGridViewItem HPPBJHDCLJE)
	{
		KMBFOMAKLDI iMBDBDFDNLH = new KMBFOMAKLDI(HPPBJHDCLJE.transform, CLADADELILG);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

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

	public override void OHIGNNNJNEK(object BLBAOLKJKLI = null)
	{
		base.OHIGNNNJNEK(BLBAOLKJKLI);
		ADDKIFNONCJ = BLBAOLKJKLI as AMJKJLJJLGK;
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		ODBAMPINEPF.onClick.AddListener(FJIBCINGEMN);
		NFHKGNKMNDK.onClick.AddListener(HENEFEOJKDA);
		LDJJMLPDBOM.PNIJEOPHBEE();
		IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
		GKHIABNLNHG(iKNJDCOHGPN.PEOPIGNALKL);
		CGKENPOKDAK.sprite = APCFNMEIDEM.NKNPPPJIJLH(iKNJDCOHGPN.PEOPIGNALKL);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(iKNJDCOHGPN.PEOPIGNALKL);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(GDCMHBBDIEF.gameObject, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		JGEMGFBLDLH.FNDPOPNPFMI = GKLOCCJHCMN;
		JGEMGFBLDLH.PLPAJEHLGFB = LHHHPBKIBJF;
		DJLFGDPMBPO = iKNJDCOHGPN.EJCBONLLKJL.BDFFMNOOPON(FGLDMNIDBMP: true);
		JGEMGFBLDLH.NDHGHLJMJKB = DJLFGDPMBPO.Count;
		if (APOBHFKIFCH.Count == 0)
		{
			APOBHFKIFCH.Add(new FHPFBHBDCFJ(0, AHALFCEAADG.transform, FFJIENICOFH));
			APOBHFKIFCH.Add(new FHPFBHBDCFJ(1, NONDINHJAPC.transform, FFJIENICOFH));
			APOBHFKIFCH.Add(new FHPFBHBDCFJ(2, HJJLEPFBAKM.transform, FFJIENICOFH));
			APOBHFKIFCH.Add(new FHPFBHBDCFJ(3, KNJDMAGLCDA.transform, FFJIENICOFH));
			APOBHFKIFCH.Add(new FHPFBHBDCFJ(4, GHICMMNPMOA.transform, FFJIENICOFH));
			APOBHFKIFCH.Add(new FHPFBHBDCFJ(5, MGHAGOMOABH.transform, FFJIENICOFH));
		}
		CLADADELILG(0);
	}

	private void BLNADMDHGNK()
	{
		APPFLJMAFAK();
		JGEMGFBLDLH.OOBMAFNFHCM();
		uint num = DJLFGDPMBPO.get_Item(HGFJJBMMMNN).FFILLFGDAOE;
		ICGIBJMKKJL.HCACLDKOOCC("grade:{0}", APOBHFKIFCH.Count);
		bool flag = num == 6;
		GPIJIJMOLKL.SetInteger("Activation", flag ? 1 : 0);
		for (int i = 0; i < APOBHFKIFCH.Count; i++)
		{
			if (flag)
			{
				APOBHFKIFCH.get_Item(i).LPPAJJGAGKC(FHPFBHBDCFJ.NKDHJBPCIDP.Complete);
				continue;
			}
			if (num > i)
			{
				APOBHFKIFCH.get_Item(i).LPPAJJGAGKC(FHPFBHBDCFJ.NKDHJBPCIDP.Unlock);
			}
			else
			{
				APOBHFKIFCH.get_Item(i).LPPAJJGAGKC(FHPFBHBDCFJ.NKDHJBPCIDP.Locked);
			}
			APOBHFKIFCH.get_Item(i).OCJHPGDFPFE(i == ILFOCCOEHEM);
		}
		LBLIEADLDHA();
	}

	private unsafe void ICNMENNOKGM()
	{
		if (PJCPDPBONMD)
		{
			return;
		}
		PJCPDPBONMD = true;
		EOBHELMIIEL.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.GunStronger, JLDANEKNAAH: false);
			if (ADDKIFNONCJ.NGOCNKHHEDF == 0)
			{
				OKPECGKGFLA.MHHMADFPLIM(ADDKIFNONCJ.NGOCNKHHEDF, (int DCAPJGFNDFA) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Not a type handle*/;
				});
			}
			else
			{
				OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int DCAPJGFNDFA) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Not a type handle*/;
				});
			}
		});
	}

	[CompilerGenerated]
	private void EHNDPPEINJL(int BPHHALPPCME)
	{
		PJCPDPBONMD = false;
		if (BPHHALPPCME == -1000001)
		{
			DJLFGDPMBPO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.BDFFMNOOPON(FGLDMNIDBMP: true);
			CLADADELILG(HGFJJBMMMNN);
		}
	}

	private void CHLAMKHMIIJ()
	{
		NEFNIJIMHJO.PNIJEOPHBEE();
		FBGCLIOMHED fBGCLIOMHED = DJLFGDPMBPO.get_Item(HGFJJBMMMNN);
		IList<uint> item = IKNJDCOHGPN.GMBACJEEACH().FPGBCCEDOPI(fBGCLIOMHED).pointType;
		BPIILPDNIFM bPIILPDNIFM = LGFAIDCGEPJ.OGFHIEKPOKI(fBGCLIOMHED.OMPKIALFHKL, (uint)(ILFOCCOEHEM + 1)) ?? LGFAIDCGEPJ.OGFHIEKPOKI(fBGCLIOMHED.OMPKIALFHKL, (uint)ILFOCCOEHEM);
		if (bPIILPDNIFM != null)
		{
			for (int i = 0; i < item.Count; i++)
			{
				uint fEEMAKILMAO = item.get_Item(i);
				uint oHGFDLGBBLE = bPIILPDNIFM.DCHNJLEMICN[i];
				BOKHMAMPPGE(NEFNIJIMHJO, fEEMAKILMAO, oHGFDLGBBLE, fBGCLIOMHED.FFILLFGDAOE <= ILFOCCOEHEM);
			}
		}
	}
}

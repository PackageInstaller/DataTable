using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMNIEFFBKBI : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public struct MNFGKEBDIIH
	{
		public KLFLJLFKEHA OMKMEFEFCGA;

		public List<KLFLJLFKEHA> HEGGCIIMBKK;

		public List<int> NECDAFCDKAK;
	}

	public class BIDMJJIANPC
	{
		private GFButton FHAMHJLOFPI;

		private Action<BLHHADIKNPJ> PMMLMLDAFPC;

		private uint EKNBAELFKDA;

		private Transform KEIDFLJAFAF;

		private Transform APBOCGBPIAA;

		private Transform OLDBOEMPGAA;

		private Text HEKKHOILICA;

		public BLHHADIKNPJ KIIIGCEDBDI;

		private ScrollListChild NLFFCNIDPNL;

		private ScrollListChild HENIPEAPLJG;

		private List<GameObject> NKAHJDBMBCN = new List<GameObject>();

		private List<GameObject> FMMAFAMDNHO = new List<GameObject>();

		private Image BKOIDJAIBMC;

		private Animator OKFLJFIDGIM;

		public uint HMLOCELPAKD => EKNBAELFKDA;

		public void OKEAKDPIMEG(bool LHAKAMMMCHM)
		{
			FHAMHJLOFPI.interactable = !LHAKAMMMCHM;
			APBOCGBPIAA.KJKHOEOBEPE(LHAKAMMMCHM);
			OLDBOEMPGAA.KJKHOEOBEPE(LHAKAMMMCHM);
		}

		public void BBMFFFNGJKJ(Action<BLHHADIKNPJ> KJLINAEHFBG)
		{
			PMMLMLDAFPC = KJLINAEHFBG;
		}

		public void EABCIINFCBH(bool LHAKAMMMCHM)
		{
			KEIDFLJAFAF.KJKHOEOBEPE(LHAKAMMMCHM);
		}

		public BIDMJJIANPC(Transform PPJGFEAOAKE)
		{
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			FHAMHJLOFPI = PPJGFEAOAKE.GetComponent<GFButton>();
			OKFLJFIDGIM = PPJGFEAOAKE.GetComponent<Animator>();
			KEIDFLJAFAF = component.GMBACJEEACH<Transform>("mTransSel");
			HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
			NLFFCNIDPNL = component.GMBACJEEACH<ScrollListChild>("mGrpAttr");
			HENIPEAPLJG = component.GMBACJEEACH<ScrollListChild>("mGrpSpecail");
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImgIcon");
			APBOCGBPIAA = component.GMBACJEEACH<Transform>("mGrpHl");
			OLDBOEMPGAA = component.GMBACJEEACH<Transform>("mGrpSel");
			FHAMHJLOFPI.OFGHPEHAJFA(LFOBCGNGCPB);
		}

		public void PKBKGFGNFBL(BLHHADIKNPJ KBHGPEKAJLM, List<int> DMNNJOHAJNA)
		{
			KIIIGCEDBDI = KBHGPEKAJLM;
			EKNBAELFKDA = KBHGPEKAJLM.HMLOCELPAKD;
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(KBHGPEKAJLM.HMLOCELPAKD);
			HEKKHOILICA.text = dataById.DJALINLLLHN.EFBNCCHMFCE;
			NLFFCNIDPNL.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
			BKOIDJAIBMC.NOKAKOLECDM(APCFNMEIDEM.JAPCCMLLBPK(KBHGPEKAJLM.HMLOCELPAKD));
			foreach (GameObject item in NKAHJDBMBCN)
			{
				item.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			foreach (GameObject item2 in FMMAFAMDNHO)
			{
				item2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			for (int i = 0; i < dataById.OLPILAKGFEE.Count; i++)
			{
				LFAMKCIBPJF dataById2 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(dataById.OLPILAKGFEE[i]);
				Transform transform = null;
				if (NKAHJDBMBCN.Count > i)
				{
					transform = NKAHJDBMBCN.get_Item(i).transform;
				}
				else
				{
					transform = NLFFCNIDPNL.GHHMGPGKEBD(NLFFCNIDPNL.transform);
					NKAHJDBMBCN.Add(transform.gameObject);
				}
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				transform.Find("Img_Icon").GetComponent<Image>().sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById2.HJANMMINPGN);
			}
			bool flag = DMNNJOHAJNA != null && DMNNJOHAJNA.Count > 0;
			HENIPEAPLJG.KJKHOEOBEPE(flag);
			if (!flag)
			{
				return;
			}
			HENIPEAPLJG.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int j = 0; j < DMNNJOHAJNA.Count; j++)
			{
				if (LKPKEOCIFAI.NOOIBMODHPA.GetDataById(DMNNJOHAJNA.get_Item(j)) != null)
				{
					Transform transform2 = null;
					if (FMMAFAMDNHO.Count > j)
					{
						transform2 = FMMAFAMDNHO.get_Item(j).transform;
					}
					else
					{
						transform2 = HENIPEAPLJG.GHHMGPGKEBD(HENIPEAPLJG.transform);
						FMMAFAMDNHO.Add(transform2.gameObject);
					}
					transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
					LuaBindingNew component = transform2.GetComponent<LuaBindingNew>();
					Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mNone");
					Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mStrong");
					Transform aAKDAINNPBB3 = component.GMBACJEEACH<Transform>("mWeak");
					int num = FOPLKIKKCGG.MCGDCHDFKCB(dataById.AGOJPOMBPDK, DMNNJOHAJNA);
					aAKDAINNPBB.KJKHOEOBEPE(num == 0);
					aAKDAINNPBB2.KJKHOEOBEPE(num == 2);
					aAKDAINNPBB3.KJKHOEOBEPE(num == 1);
				}
			}
		}

		private void LFOBCGNGCPB()
		{
			PMMLMLDAFPC?.Invoke(KIIIGCEDBDI);
		}

		public void KONFHKKCECC()
		{
			OKFLJFIDGIM?.Rebind();
			OKFLJFIDGIM?.Update(1f);
		}
	}

	public class IKOFAPEMLOA
	{
		private Text HEKKHOILICA;

		private UIRichText FJNOOGMMLEM;

		private GameObject OCJJGAOBAFC;

		private ScrollListChild CMHFKLBHCLA;

		private List<GameObject> JBECHOJAPBC = new List<GameObject>();

		private List<GameObject> NOBBCNFAJCN = new List<GameObject>();

		private Transform ENBLAMIOACH;

		private ScrollListChild DGPEPDIAMFH;

		public const string IANNDNMFIHE = "UIRes/Sprites/GeneralUI/Icon_CD";

		public const string DKIENCHCLDM = "Icon_Hit_64";

		public void PKBKGFGNFBL(BGEEAGJOFJG DLOKNGCIAEL, JGBCBIELGPC AGKFGMOBHKO, List<int> DMNNJOHAJNA)
		{
			foreach (GameObject item in JBECHOJAPBC)
			{
				item.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			foreach (GameObject item2 in NOBBCNFAJCN)
			{
				item2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			foreach (GameObject item3 in JBECHOJAPBC)
			{
				item3.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(DLOKNGCIAEL.CIELNHAOMNP);
			if (AGKFGMOBHKO == null || dataById == null)
			{
				return;
			}
			Text hEKKHOILICA = HEKKHOILICA;
			string text = (HEKKHOILICA.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE + " " + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), DLOKNGCIAEL.OBOANGJFEJP.ToString()));
			hEKKHOILICA.text = text;
			string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(dataById.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false);
			FJNOOGMMLEM.text = EOICOPLMKAL.JGDNDCLHBNO(dataById.BJHIGAPDGBP, aHNGDJFGGCL);
			FJNOOGMMLEM.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			CMHFKLBHCLA.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMHFKLBHCLA.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
			int num = 0;
			if (DLOKNGCIAEL.KJPJCLPDAMB != 0)
			{
				Transform transform = null;
				if (JBECHOJAPBC.Count > num)
				{
					transform = JBECHOJAPBC.get_Item(num).transform;
				}
				else
				{
					transform = CMHFKLBHCLA.GHHMGPGKEBD(CMHFKLBHCLA.transform);
					JBECHOJAPBC.Add(transform.gameObject);
				}
				LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
				component.GMBACJEEACH<Text>("txtNum").text = DLOKNGCIAEL.KJPJCLPDAMB.ToString();
				component.GMBACJEEACH<Image>("imgCD").NOKAKOLECDM(APCFNMEIDEM.LJKFCBPIPDA("Icon_Hit_64"));
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				CMHFKLBHCLA.KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
			if (dataById.LMFMNLLOOPJ != 0)
			{
				Transform transform2 = null;
				if (JBECHOJAPBC.Count > num)
				{
					transform2 = JBECHOJAPBC.get_Item(num).transform;
				}
				else
				{
					transform2 = CMHFKLBHCLA.GHHMGPGKEBD(CMHFKLBHCLA.transform);
					JBECHOJAPBC.Add(transform2.gameObject);
				}
				num++;
				LuaBindingNew component2 = transform2.GetComponent<LuaBindingNew>();
				component2.GMBACJEEACH<Text>("txtNum").text = dataById.LMFMNLLOOPJ.ToString();
				component2.GMBACJEEACH<Image>("imgCD").NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/GeneralUI/Icon_CD"));
				CMHFKLBHCLA.KJKHOEOBEPE(JLDANEKNAAH: true);
				transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			bool flag = DMNNJOHAJNA != null && DMNNJOHAJNA.Count > 0;
			ENBLAMIOACH.KJKHOEOBEPE(flag);
			if (!flag)
			{
				return;
			}
			DGPEPDIAMFH.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int i = 0; i < DMNNJOHAJNA.Count; i++)
			{
				if (LKPKEOCIFAI.NOOIBMODHPA.GetDataById(DMNNJOHAJNA.get_Item(i)) != null)
				{
					Transform transform3 = null;
					if (NOBBCNFAJCN.Count > i)
					{
						transform3 = NOBBCNFAJCN.get_Item(i).transform;
					}
					else
					{
						transform3 = DGPEPDIAMFH.GHHMGPGKEBD(DGPEPDIAMFH.transform);
						NOBBCNFAJCN.Add(transform3.gameObject);
					}
					transform3.KJKHOEOBEPE(JLDANEKNAAH: true);
					LuaBindingNew component3 = transform3.GetComponent<LuaBindingNew>();
					Transform aAKDAINNPBB = component3.GMBACJEEACH<Transform>("mNone");
					Transform aAKDAINNPBB2 = component3.GMBACJEEACH<Transform>("mStrong");
					Transform aAKDAINNPBB3 = component3.GMBACJEEACH<Transform>("mWeak");
					int num2 = FOPLKIKKCGG.MCGDCHDFKCB(AGKFGMOBHKO.AGOJPOMBPDK, DMNNJOHAJNA);
					aAKDAINNPBB.KJKHOEOBEPE(num2 == 0);
					aAKDAINNPBB2.KJKHOEOBEPE(num2 == 2);
					aAKDAINNPBB3.KJKHOEOBEPE(num2 == 1);
				}
			}
		}

		public IKOFAPEMLOA(Transform PPJGFEAOAKE)
		{
			OCJJGAOBAFC = PPJGFEAOAKE.gameObject;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
			FJNOOGMMLEM = component.GMBACJEEACH<UIRichText>("mTextDesc");
			CMHFKLBHCLA = component.GMBACJEEACH<ScrollListChild>("mGrpSkillCD");
			ENBLAMIOACH = component.GMBACJEEACH<Transform>("mGrpSecial");
			DGPEPDIAMFH = component.GMBACJEEACH<ScrollListChild>("mGrpSecialChild");
		}

		public void GCOIBHGFMOC()
		{
			if (OCJJGAOBAFC != null)
			{
				UnityEngine.Object.Destroy(OCJJGAOBAFC);
			}
			foreach (GameObject item in JBECHOJAPBC)
			{
				UnityEngine.Object.Destroy(item);
			}
			JBECHOJAPBC.Clear();
			foreach (GameObject item2 in NOBBCNFAJCN)
			{
				UnityEngine.Object.Destroy(item2);
			}
			NOBBCNFAJCN.Clear();
		}
	}

	public class IPMAPIFKOAO
	{
		private Image GCLAMIDCKEG;

		private Text IOJBJAMMPDH;

		private Text MJMIPKLNPOA;

		private Transform EANLGNOHIBE;

		public void PKBKGFGNFBL(int JOAGHNNAEOK, uint HIIEBLHKJGL, uint APHANDKEJDG)
		{
			if (JOAGHNNAEOK > 0)
			{
				MJMIPKLNPOA.supportRichText = true;
				LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(JOAGHNNAEOK);
				if (dataById != null)
				{
					GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById.GPCAEFFCAME);
					IOJBJAMMPDH.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
					uint num = Math.Max(0u, HIIEBLHKJGL - APHANDKEJDG);
					MJMIPKLNPOA.text = $"{HIIEBLHKJGL} ({APHANDKEJDG}+<color=#f26c1c>{num}</color>)";
				}
			}
			else
			{
				LFAMKCIBPJF dataById2 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(JOAGHNNAEOK);
				if (dataById2 != null)
				{
					GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById2.GPCAEFFCAME);
					IOJBJAMMPDH.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
					MJMIPKLNPOA.text = HIIEBLHKJGL.ToString();
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			if (EANLGNOHIBE != null)
			{
				UnityEngine.Object.Destroy(EANLGNOHIBE.gameObject);
			}
		}

		public IPMAPIFKOAO(Transform IIHMKDNGOAA)
		{
			EANLGNOHIBE = IIHMKDNGOAA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
			IOJBJAMMPDH = component.GMBACJEEACH<Text>("mText_Target");
			MJMIPKLNPOA = component.GMBACJEEACH<Text>("mText_Score");
		}
	}

	public class BLHHADIKNPJ
	{
		[CompilerGenerated]
		private readonly uint IBIBLLDPBGK__BackingField;

		[CompilerGenerated]
		private readonly int FFNNJGBBPLC__BackingField;

		public uint HMLOCELPAKD
		{
			[CompilerGenerated]
			get
			{
				return IBIBLLDPBGK__BackingField;
			}
		}

		public int IIBBFIKLKGA
		{
			[CompilerGenerated]
			get
			{
				return FFNNJGBBPLC__BackingField;
			}
		}

		public BLHHADIKNPJ(uint CABMHIFLLGP, List<int> DMNNJOHAJNA)
		{
			IBIBLLDPBGK__BackingField = CABMHIFLLGP;
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
			FFNNJGBBPLC__BackingField = FOPLKIKKCGG.MCGDCHDFKCB(dataById.AGOJPOMBPDK, DMNNJOHAJNA);
		}
	}

	[CompilerGenerated]
	private sealed class MDFABNICOFP
	{
		public EIMCGCHFEJM skill;

		public PMNIEFFBKBI _003C_003E4__this;

		public MDFABNICOFP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void LOLAHEANDMD(int slot)
		{
			_003C_003E4__this.OAJDHKDPJLI(skill, slot);
		}
	}

	[CompilerGenerated]
	private readonly bool NGBFICMNKMC__BackingField;

	private List<IPMAPIFKOAO> DJGEKMHGNPA = new List<IPMAPIFKOAO>();

	private MNFGKEBDIIH PENPPFHAHML;

	private Button PJMPPHACKOG;

	private Button PGEFADJKPGF;

	private ScrollListChild AKOLDENHPKI;

	private SuperGridScrollerController MHPDJAFCECH;

	private ScrollListChild IGDFPIDDAAF;

	private List<IKOFAPEMLOA> CGBNNJMOOAL = new List<IKOFAPEMLOA>();

	private List<KBIDLMILKFJ.IEIBIMEIDIO> KDJMPDLIGEC = new List<KBIDLMILKFJ.IEIBIMEIDIO>();

	private List<BLHHADIKNPJ> ICDPCOLOHAE = new List<BLHHADIKNPJ>();

	private BLHHADIKNPJ JMBFNLFEIJL;

	private EIMCGCHFEJM HDHONNOFKNF;

	private KLFLJLFKEHA EJEEFIJMJHD;

	private List<KLFLJLFKEHA> HHMPOGJLIOI;

	private Button DALMJLFICPJ;

	private Button GMAIPDKJOHH;

	private Button FALLIEFHEIA;

	private Transform DHLPEAEHBLA;

	private Transform PLGHKBKFKLJ;

	private GFButton ICMDKEBIKAG;

	private UIPolygonImage COKMKOMEKCD;

	private UIPolygonImage DMPADMGDBGN;

	private ScrollListChild NLFFCNIDPNL;

	private Transform ALNPOGLCJML;

	private GKOIOCCLJFK HDDMGNAPEDH;

	private Transform PCMODLDAOPG;

	private Transform KDIPGKJLPIA;

	private Button AEKDKFJIEJP;

	private ScrollListChild FIAHBDDMPPL;

	private ScrollListChild OAICCBGJFBB;

	private List<GameObject> LKMEPFLJCFO = new List<GameObject>();

	private CanvasGroup FHJFBAHAKJM;

	private Text KPPJMBJHOID;

	private Text PJGKOPGJLKF;

	private Text ODDBMBEICHP;

	private TextImgColorList HEOPACOGNCF;

	private TextImgColorList JDEIHLCCMBF;

	private Text LAEMPBIJAEF;

	private Transform MMHIKMLILNB;

	private TextImgColorList LJIJHLMFLJJ;

	public override bool LIDLINKOLDF
	{
		[CompilerGenerated]
		get
		{
			return NGBFICMNKMC__BackingField;
		}
	}

	private void FNBIKEGNNHI()
	{
		EJEEFIJMJHD?.EJAFMJBCBCP();
		NEKONINAJEH();
		OKIHMPJCPOM();
		HIKBLMGNBEH();
		EFFLNCECLNG();
	}

	private void OKIHMPJCPOM()
	{
		MHPDJAFCECH.NDHGHLJMJKB = ICDPCOLOHAE.Count;
		MHPDJAFCECH.OOBMAFNFHCM();
	}

	private void KDJBNPPDGDN()
	{
		PDOCNHDPILG.MEHAAEBGLAJ(800119);
		DODGMFPNPMH();
		NEKONINAJEH();
		OKIHMPJCPOM();
		DILGLCBBIBK();
		HIKBLMGNBEH();
		EFFLNCECLNG();
	}

	private void LNMNPDDOKOJ()
	{
		EFFLNCECLNG();
		PJGKOPGJLKF.text = EJEEFIJMJHD.IMPMINEBNEM.ToString();
		LJIJHLMFLJJ.JPMGGLICMPB((EJEEFIJMJHD.IMPMINEBNEM > 0) ? 1 : 0);
	}

	private void GPPHFCCOBHM()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FBDDDMDKDBH()
	{
		PDOCNHDPILG.MEHAAEBGLAJ(80314);
		DODGMFPNPMH();
		NEKONINAJEH();
		OKIHMPJCPOM();
		DILGLCBBIBK();
		HIKBLMGNBEH();
		EFFLNCECLNG();
	}

	private bool ONICOKCLLBK(BIDMJJIANPC JHECIMBMKEC)
	{
		return JHECIMBMKEC.HMLOCELPAKD == HDHONNOFKNF.HMLOCELPAKD;
	}

	private void MCNBFGBCIDG(BLHHADIKNPJ KBHGPEKAJLM)
	{
		JMBFNLFEIJL = KBHGPEKAJLM;
		BGEEAGJOFJG dLOKNGCIAEL = EJEEFIJMJHD.FNIIHBAGMKJ.OIFPOFOGNOK(KBHGPEKAJLM.HMLOCELPAKD, EJEEFIJMJHD.LBPJFICJPJO == CAJHINBCBEJ.Normal);
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(KBHGPEKAJLM.HMLOCELPAKD);
		if (CGBNNJMOOAL.Count < 1)
		{
			IKOFAPEMLOA iKOFAPEMLOA = new IKOFAPEMLOA(IGDFPIDDAAF.GHHMGPGKEBD(IGDFPIDDAAF.transform));
			iKOFAPEMLOA.PKBKGFGNFBL(dLOKNGCIAEL, dataById, PENPPFHAHML.NECDAFCDKAK);
			CGBNNJMOOAL.Add(iKOFAPEMLOA);
		}
		else
		{
			CGBNNJMOOAL.get_Item(0).PKBKGFGNFBL(dLOKNGCIAEL, dataById, PENPPFHAHML.NECDAFCDKAK);
		}
		OKIHMPJCPOM();
		DILGLCBBIBK();
		EFFLNCECLNG();
	}

	private void EFFLNCECLNG()
	{
		KPPJMBJHOID.text = EJEEFIJMJHD.FNIIHBAGMKJ.NFOHNMBCPAM(EJEEFIJMJHD.IMPMINEBNEM);
	}

	private void PDAHMELGECF(EIMCGCHFEJM GNJGHNDIPMJ, int LIIAEDJDEMG)
	{
		if (GNJGHNDIPMJ == null || GNJGHNDIPMJ.HMLOCELPAKD == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(820012));
			return;
		}
		KCFIPHHEONJ.EILEKCIAFOI eILEKCIAFOI = new KCFIPHHEONJ.EILEKCIAFOI();
		eILEKCIAFOI.PHKHLAHNGKB = EJEEFIJMJHD.FNIIHBAGMKJ;
		eILEKCIAFOI.CBJNDIILHBB = LIIAEDJDEMG;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportAmmunitionAssemblyDialog, eILEKCIAFOI, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private EIMCGCHFEJM KHIBNBLOCIC(uint CABMHIFLLGP)
	{
		foreach (KLFLJLFKEHA item in HHMPOGJLIOI)
		{
			if (item.FNIIHBAGMKJ == null || item.LBPJFICJPJO != CAJHINBCBEJ.None)
			{
				continue;
			}
			foreach (EIMCGCHFEJM item2 in item.FNIIHBAGMKJ.OABOLLJOILE)
			{
				if (item2.HMLOCELPAKD != 0 && item2.HMLOCELPAKD == CABMHIFLLGP)
				{
					return item2;
				}
			}
		}
		return null;
	}

	[CompilerGenerated]
	private void PCMDAPFFHBF(EIMCGCHFEJM KFMKGGBNAFL, int FDCJLCGOHIJ)
	{
		PDAHMELGECF(KFMKGGBNAFL, FDCJLCGOHIJ);
	}

	private void HIKBLMGNBEH()
	{
		if (HDDMGNAPEDH == null)
		{
			ALNPOGLCJML = NLFFCNIDPNL.GHHMGPGKEBD();
			HDDMGNAPEDH = new GKOIOCCLJFK(ALNPOGLCJML);
		}
		HDDMGNAPEDH.PKBKGFGNFBL(EJEEFIJMJHD.FNIIHBAGMKJ);
		List<uint> list = CHBCOICEBKF.JOHNBBIBBNC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		int num = 6;
		for (int i = 1; i <= num; i++)
		{
			int num2 = i - 1;
			uint aPHANDKEJDG = list.get_Item(num2);
			uint hIIEBLHKJGL = EJEEFIJMJHD.FNIIHBAGMKJ.JMJGDAGECHD((uint)i);
			if (DJGEKMHGNPA.Count <= num2)
			{
				IPMAPIFKOAO iPMAPIFKOAO = new IPMAPIFKOAO(FIAHBDDMPPL.GHHMGPGKEBD(FIAHBDDMPPL.transform));
				iPMAPIFKOAO.PKBKGFGNFBL(i, hIIEBLHKJGL, aPHANDKEJDG);
				DJGEKMHGNPA.Add(iPMAPIFKOAO);
			}
			else
			{
				DJGEKMHGNPA.get_Item(num2).PKBKGFGNFBL(i, hIIEBLHKJGL, aPHANDKEJDG);
			}
		}
		foreach (GameObject item in LKMEPFLJCFO)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		List<BHFJJNGJIPC> list2 = global::CBJBMMNFNCJ<List<BHFJJNGJIPC>>.BPNNBLKPKGL();
		list2.Clear();
		EJEEFIJMJHD.DOOJCKAHGFE(list2);
		MMHIKMLILNB.KJKHOEOBEPE(list2.Count > 0);
		OAICCBGJFBB.KJKHOEOBEPE(list2.Count > 0);
		for (int j = 0; j < list2.Count; j++)
		{
			if (LKMEPFLJCFO.Count <= j)
			{
				GameObject gameObject = OAICCBGJFBB.GHHMGPGKEBD(OAICCBGJFBB.transform).gameObject;
				LKMEPFLJCFO.Add(gameObject);
			}
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(list2.get_Item(j).ANPBEKLNDJJ);
			if (dataById != null)
			{
				GameObject gameObject2 = LKMEPFLJCFO.get_Item(j);
				gameObject2.KJKHOEOBEPE(JLDANEKNAAH: true);
				LuaBindingNew component = gameObject2.GetComponent<LuaBindingNew>();
				component.GMBACJEEACH<Image>("mImgSkill").sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById.HJANMMINPGN);
				component.GMBACJEEACH<Text>("mSkillName").text = dataById.MOLMKCBPIAH.EFBNCCHMFCE + " " + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), list2.get_Item(j).PNMOFIJNKME.ToString());
				UIRichText uIRichText = component.GMBACJEEACH<UIRichText>("mSkillDesc");
				uIRichText.text = EOICOPLMKAL.JGDNDCLHBNO(AHNGDJFGGCL: FKMFKJHEBJL.EFNLGEADBIC(dataById.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false), CMIJCFHPPEM: dataById.BJHIGAPDGBP);
				uIRichText.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
		}
		global::CBJBMMNFNCJ<List<BHFJJNGJIPC>>.ReleaseGlobal(list2);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FNBIKEGNNHI();
	}

	protected override void FAGHHFMMNLH()
	{
		EBJFCANJLLO = false;
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, GPPHFCCOBHM);
		PENPPFHAHML = (MNFGKEBDIIH)MDOEPDEILIN;
		EJEEFIJMJHD = PENPPFHAHML.OMKMEFEFCGA;
		HHMPOGJLIOI = PENPPFHAHML.HEGGCIIMBKK;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PJMPPHACKOG = component.GMBACJEEACH<Transform>("mBtn_Close").GetComponent<UIContainer>().BAELAHFIHKD();
		PJMPPHACKOG.OFGHPEHAJFA(GPPHFCCOBHM);
		PGEFADJKPGF = component.GMBACJEEACH<Button>("mBgClose");
		PGEFADJKPGF.OFGHPEHAJFA(GPPHFCCOBHM);
		DALMJLFICPJ = component.GMBACJEEACH<Transform>("mBtnReplace").GetComponent<UIContainer>().BAELAHFIHKD();
		DALMJLFICPJ.OFGHPEHAJFA(FBDDDMDKDBH);
		GMAIPDKJOHH = component.GMBACJEEACH<Transform>("mBtnUse").GetComponent<UIContainer>().BAELAHFIHKD();
		GMAIPDKJOHH.OFGHPEHAJFA(KDJBNPPDGDN);
		FALLIEFHEIA = component.GMBACJEEACH<Transform>("mBtnDel").GetComponent<UIContainer>().BAELAHFIHKD();
		FALLIEFHEIA.OFGHPEHAJFA(AKKNFBHPNID);
		AEKDKFJIEJP = component.GMBACJEEACH<Transform>("mBtnAdjustChip").GetComponent<UIContainer>().BAELAHFIHKD();
		MHCKECCEIAH.DCCGIKDBLPO(AEKDKFJIEJP).onClick = ONMHMIMGEMN;
		AKOLDENHPKI = component.GMBACJEEACH<ScrollListChild>("mGrpTeamList");
		MHPDJAFCECH = component.GMBACJEEACH<SuperGridScrollerController>("mTransTeamDetailsList");
		IGDFPIDDAAF = component.GMBACJEEACH<ScrollListChild>("mTransTeamDetailsSkill");
		PLGHKBKFKLJ = component.GMBACJEEACH<Transform>("mSkillEmpty");
		DHLPEAEHBLA = component.GMBACJEEACH<Transform>("mSkillDetailContent");
		ICMDKEBIKAG = component.GMBACJEEACH<GFButton>("mBtnAttr");
		NLFFCNIDPNL = component.GMBACJEEACH<ScrollListChild>("mGrpAttr");
		COKMKOMEKCD = component.GMBACJEEACH<UIPolygonImage>("mImageAttrBase");
		DMPADMGDBGN = component.GMBACJEEACH<UIPolygonImage>("mImageAttCur");
		PCMODLDAOPG = component.GMBACJEEACH<Transform>("mTransChipDetails");
		KDIPGKJLPIA = component.GMBACJEEACH<Transform>("mTransTeamDetails");
		FIAHBDDMPPL = component.GMBACJEEACH<ScrollListChild>("mGrpChipAttr");
		OAICCBGJFBB = component.GMBACJEEACH<ScrollListChild>("mGrpBuffList");
		FHJFBAHAKJM = component.GMBACJEEACH<CanvasGroup>("mCanvasAttrHL");
		KPPJMBJHOID = component.GMBACJEEACH<Text>("mTextTitle");
		PJGKOPGJLKF = component.GMBACJEEACH<Text>("mTextForNum");
		ODDBMBEICHP = component.GMBACJEEACH<Text>("mTextDesType");
		LAEMPBIJAEF = component.GMBACJEEACH<Text>("mTextDesTitle");
		MMHIKMLILNB = component.GMBACJEEACH<Transform>("mGrpBuffTitle");
		JDEIHLCCMBF = component.GMBACJEEACH<TextImgColorList>("mImgType");
		LJIJHLMFLJJ = component.GMBACJEEACH<TextImgColorList>("mImgColor");
		HEOPACOGNCF = ODDBMBEICHP.GetComponent<TextImgColorList>();
		MHPDJAFCECH.FNDPOPNPFMI = NGEGCHMEKEN;
		MHPDJAFCECH.PLPAJEHLGFB = HAIMMMPNHME;
		MHCKECCEIAH.DCCGIKDBLPO(ICMDKEBIKAG).onClick = OFMDDCNFEAI;
		for (int i = 0; i < KLFLJLFKEHA.GOMKKBPMFPA; i++)
		{
			MDFABNICOFP CS_0024_003C_003E8__locals5 = new MDFABNICOFP();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.skill = EJEEFIJMJHD.FNIIHBAGMKJ.GBAGPFHFPKB(i + 1);
			KBIDLMILKFJ.IEIBIMEIDIO iEIBIMEIDIO = new KBIDLMILKFJ.IEIBIMEIDIO(AKOLDENHPKI.GHHMGPGKEBD(AKOLDENHPKI.transform), (int slot) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.OAJDHKDPJLI(CS_0024_003C_003E8__locals5.skill, slot);
			}, (EIMCGCHFEJM KFMKGGBNAFL, int FDCJLCGOHIJ) =>
			{
				PDAHMELGECF(KFMKGGBNAFL, FDCJLCGOHIJ);
			});
			iEIBIMEIDIO.LPGHBBNLIFA(EJEEFIJMJHD.FNIIHBAGMKJ, CS_0024_003C_003E8__locals5.skill, i + 1, PENPPFHAHML.NECDAFCDKAK);
			KDJMPDLIGEC.Add(iEIBIMEIDIO);
		}
		LNMNPDDOKOJ();
		HIKBLMGNBEH();
		OFMDDCNFEAI(null);
	}

	private void HAIMMMPNHME(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BIDMJJIANPC bIDMJJIANPC = OIAPNLFMIFI.DMLAAAJAFLL as BIDMJJIANPC;
		BLHHADIKNPJ kBHGPEKAJLM = ICDPCOLOHAE.get_Item(JFDBEBMJNEE);
		bIDMJJIANPC.BBMFFFNGJKJ(MCNBFGBCIDG);
		bIDMJJIANPC.PKBKGFGNFBL(kBHGPEKAJLM, PENPPFHAHML.NECDAFCDKAK);
		bIDMJJIANPC.OKEAKDPIMEG(CBLIDEMINAM(bIDMJJIANPC));
		bIDMJJIANPC.EABCIINFCBH(ONICOKCLLBK(bIDMJJIANPC));
	}

	private void DODGMFPNPMH()
	{
		HDHONNOFKNF.HMLOCELPAKD = JMBFNLFEIJL.HMLOCELPAKD;
		BGEEAGJOFJG bGEEAGJOFJG = EJEEFIJMJHD.FNIIHBAGMKJ.OIFPOFOGNOK(HDHONNOFKNF.HMLOCELPAKD, EJEEFIJMJHD.LBPJFICJPJO == CAJHINBCBEJ.Normal);
		if (bGEEAGJOFJG != null)
		{
			HDHONNOFKNF.CFJOMFNGNMJ = bGEEAGJOFJG.BJHIGAPDGBP;
		}
		else
		{
			Debug.LogError("找不到小队技能配置" + HDHONNOFKNF.HMLOCELPAKD);
		}
		HDHONNOFKNF.BBMCDCFNJII.Clear();
		foreach (uint item in HDHONNOFKNF.DHNKCLMLGLN())
		{
			HDHONNOFKNF.BBMCDCFNJII.Add(item);
		}
	}

	public PMNIEFFBKBI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void AKKNFBHPNID()
	{
		PDOCNHDPILG.MEHAAEBGLAJ(250011);
		HDHONNOFKNF.HMLOCELPAKD = 0u;
		HDHONNOFKNF.CFJOMFNGNMJ = 0u;
		HDHONNOFKNF.BBMCDCFNJII.Clear();
		if (EJEEFIJMJHD.FNIIHBAGMKJ.EPHBNLKMEBI() == 0)
		{
			EJEEFIJMJHD.FNIIHBAGMKJ.EOGCOOPNJFA.Clear();
			EJEEFIJMJHD.FNIIHBAGMKJ.FIIBMIKDFLK.Clear();
			Singleton<CHBCOICEBKF>.Instance.IHMCAOJECOH(EJEEFIJMJHD.FNIIHBAGMKJ);
		}
		NEKONINAJEH();
		OKIHMPJCPOM();
		DILGLCBBIBK();
		HIKBLMGNBEH();
		EFFLNCECLNG();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		FNBIKEGNNHI();
	}

	private void NEKONINAJEH()
	{
		foreach (KBIDLMILKFJ.IEIBIMEIDIO item in KDJMPDLIGEC)
		{
			item.OOBMAFNFHCM();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		foreach (KBIDLMILKFJ.IEIBIMEIDIO item in KDJMPDLIGEC)
		{
			item.GCOIBHGFMOC();
		}
		KDJMPDLIGEC.Clear();
		foreach (IPMAPIFKOAO item2 in DJGEKMHGNPA)
		{
			item2.GCOIBHGFMOC();
		}
		DJGEKMHGNPA.Clear();
		foreach (IKOFAPEMLOA item3 in CGBNNJMOOAL)
		{
			item3.GCOIBHGFMOC();
		}
		CGBNNJMOOAL.Clear();
		foreach (GameObject item4 in LKMEPFLJCFO)
		{
			if (item4 != null)
			{
				UnityEngine.Object.Destroy(item4);
			}
		}
		MHPDJAFCECH.NBMOCKPCHGI();
		MHPDJAFCECH.FNDPOPNPFMI = null;
		MHPDJAFCECH.PLPAJEHLGFB = null;
		HDDMGNAPEDH = null;
		if (ALNPOGLCJML != null)
		{
			UnityEngine.Object.Destroy(ALNPOGLCJML.gameObject);
		}
	}

	protected override void HEIOIBOCHLK()
	{
	}

	private void OFMDDCNFEAI(GameObject BPHHALPPCME)
	{
		ICMDKEBIKAG.interactable = false;
		FHJFBAHAKJM.alpha = 1f;
		foreach (KBIDLMILKFJ.IEIBIMEIDIO item in KDJMPDLIGEC)
		{
			item.JDNEABLJOJE(LHAKAMMMCHM: false);
		}
		PCMODLDAOPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		KDIPGKJLPIA.KJKHOEOBEPE(JLDANEKNAAH: false);
		HIKBLMGNBEH();
	}

	private void NGEGCHMEKEN(LoopGridViewItem OIAPNLFMIFI)
	{
		BIDMJJIANPC iMBDBDFDNLH = new BIDMJJIANPC(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private int HCNADBCEJDC(BLHHADIKNPJ ACCGGGPIHAM, BLHHADIKNPJ FMDHHEJLPML)
	{
		bool flag = ACCGGGPIHAM.HMLOCELPAKD == HDHONNOFKNF.HMLOCELPAKD;
		bool flag2 = FMDHHEJLPML.HMLOCELPAKD == HDHONNOFKNF.HMLOCELPAKD;
		if (flag && !flag2)
		{
			return -1;
		}
		if (!flag & flag2)
		{
			return 1;
		}
		return FMDHHEJLPML.IIBBFIKLKGA.CompareTo(ACCGGGPIHAM.IIBBFIKLKGA);
	}

	private void OAJDHKDPJLI(EIMCGCHFEJM GNJGHNDIPMJ, int LIIAEDJDEMG)
	{
		ICMDKEBIKAG.interactable = true;
		FHJFBAHAKJM.alpha = 0f;
		PCMODLDAOPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		KDIPGKJLPIA.KJKHOEOBEPE(JLDANEKNAAH: true);
		HDHONNOFKNF = GNJGHNDIPMJ;
		ICDPCOLOHAE.Clear();
		foreach (KBIDLMILKFJ.IEIBIMEIDIO item2 in KDJMPDLIGEC)
		{
			item2.JDNEABLJOJE(item2.DMNFLGOJGPC == LIIAEDJDEMG);
		}
		foreach (uint item3 in Singleton<CHBCOICEBKF>.Instance.HFADAPIOGHP)
		{
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(item3);
			if (dataById != null && dataById.IKOCPECAIFO == LIIAEDJDEMG)
			{
				BLHHADIKNPJ item = new BLHHADIKNPJ(item3, PENPPFHAHML.NECDAFCDKAK);
				ICDPCOLOHAE.Add(item);
			}
		}
		switch (LIIAEDJDEMG)
		{
		case 1:
			JDEIHLCCMBF.JPMGGLICMPB(0);
			HEOPACOGNCF.PNEEPLALPDA(0);
			ODDBMBEICHP.text = LKPKEOCIFAI.FJHELPGOLFH(6065).NHIJNFCHPLL.EFBNCCHMFCE;
			break;
		case 2:
			JDEIHLCCMBF.JPMGGLICMPB(1);
			HEOPACOGNCF.PNEEPLALPDA(1);
			ODDBMBEICHP.text = LKPKEOCIFAI.FJHELPGOLFH(6066).NHIJNFCHPLL.EFBNCCHMFCE;
			break;
		case 3:
			JDEIHLCCMBF.JPMGGLICMPB(1);
			HEOPACOGNCF.PNEEPLALPDA(1);
			ODDBMBEICHP.text = LKPKEOCIFAI.FJHELPGOLFH(6067).NHIJNFCHPLL.EFBNCCHMFCE;
			break;
		}
		ICDPCOLOHAE.Sort(HCNADBCEJDC);
		if (ICDPCOLOHAE.Count > 0)
		{
			MCNBFGBCIDG(ICDPCOLOHAE.get_Item(0));
			PLGHKBKFKLJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			DHLPEAEHBLA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			PLGHKBKFKLJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			DHLPEAEHBLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void ONMHMIMGEMN(GameObject BPHHALPPCME)
	{
		KLFLJLFKEHA eJEEFIJMJHD = EJEEFIJMJHD;
		if (eJEEFIJMJHD != null && eJEEFIJMJHD.FNIIHBAGMKJ.EPHBNLKMEBI() == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(820012));
			return;
		}
		FCBGDDIAMML.FHFIFPCCOBI fHFIFPCCOBI = new FCBGDDIAMML.FHFIFPCCOBI();
		fHFIFPCCOBI.PHKHLAHNGKB = EJEEFIJMJHD.FNIIHBAGMKJ;
		Singleton<KOOODOBOGBA>.Instance.JIKANDCEKAM(42029, fHFIFPCCOBI, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void DILGLCBBIBK()
	{
		GMAIPDKJOHH.KJKHOEOBEPE(HDHONNOFKNF.HMLOCELPAKD == 0);
		FALLIEFHEIA.KJKHOEOBEPE(JMBFNLFEIJL.HMLOCELPAKD == HDHONNOFKNF.HMLOCELPAKD);
		DALMJLFICPJ.KJKHOEOBEPE(HDHONNOFKNF.HMLOCELPAKD != 0 && JMBFNLFEIJL.HMLOCELPAKD != HDHONNOFKNF.HMLOCELPAKD);
	}

	private bool CBLIDEMINAM(BIDMJJIANPC JHECIMBMKEC)
	{
		return JHECIMBMKEC.HMLOCELPAKD == JMBFNLFEIJL.HMLOCELPAKD;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIAABPGHFNA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KFFOEIHKPHL
	{
		public int INLLLLLKLDA;

		[CompilerGenerated]
		private List<CLHFHGJABNF> EMHCDAKKCOC__BackingField = new List<CLHFHGJABNF>();

		public AIGAEGPNPIC FBCJNNLKDEM;

		public uint APAMODKKPAE;

		public List<CLHFHGJABNF> AEHOBKJIEPP
		{
			[CompilerGenerated]
			get
			{
				return EMHCDAKKCOC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EMHCDAKKCOC__BackingField = value;
			}
		}
	}

	public enum AIGAEGPNPIC
	{
		GunInfo,
		SkinInfo
	}

	private class PBOGANPKPJE : global::ILIPKMFINDP<AIGAEGPNPIC>
	{
		private Text DCLHIBHKHKB;

		public PBOGANPKPJE(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		}

		protected override void OHDNOGJGOEC(AIGAEGPNPIC GGFKMNJJDLE)
		{
			switch (GGFKMNJJDLE)
			{
			case AIGAEGPNPIC.GunInfo:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(653001);
				break;
			case AIGAEGPNPIC.SkinInfo:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(653002);
				break;
			}
		}

		protected override void IBFLLHDMMKE()
		{
			base.IBFLLHDMMKE();
			UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
		}
	}

	private class EMADECMCDAL : global::ONKMKGKDLOA<CIAABPGHFNA>
	{
		protected override void JCIJBBHKLCP()
		{
			OOBMAFNFHCM();
		}

		public override void OOBMAFNFHCM()
		{
			JPCDKDEOKMG.EIKOPMKIJBL();
			if (HHAPOIFGEMN.NCICHELCNFC())
			{
				HNPDKPBBNJF.EJIOKCJNFOL(JPCDKDEOKMG.MFPJBOMODDD, JPCDKDEOKMG.JJLBJHPBGCH != null && !JPCDKDEOKMG.JJLBJHPBGCH.OGDPLLNIDOE);
			}
			else
			{
				HNPDKPBBNJF.EJIOKCJNFOL(JPCDKDEOKMG.MFPJBOMODDD, JPCDKDEOKMG.JJLBJHPBGCH != null);
			}
		}

		public EMADECMCDAL(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
		}

		protected override void NIMKNBBCKNB()
		{
			OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private sealed class BHMMOBBNAAH
	{
		public uint gunId;

		public CIAABPGHFNA _003C_003E4__this;

		internal void KENPKOJHCFL(string s, UnityEngine.Object o, object arg)
		{
			GFSpineUI gFSpineUI = null;
			if (o is GameObject gameObject)
			{
				gFSpineUI = gameObject.GetComponent<GFSpineUI>();
				if (gFSpineUI != null)
				{
					gFSpineUI.DJIOLGHPPHJ = false;
					gFSpineUI.spine.enabled = true;
					gFSpineUI.DFGBMGNIAOB(NMBFAHLNFFF: false);
					string oAJMKJOAHPO = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(gunId).ENLMGGLOEFO;
					try
					{
						gFSpineUI.PBEDHJLFBHF(oAJMKJOAHPO);
					}
					catch (Exception)
					{
						gFSpineUI.PBEDHJLFBHF("default");
					}
					MHCKECCEIAH.CDGBJPIFIIN(gameObject, _003C_003E4__this.PMABDJPOHOI.gameObject);
					HNPDKPBBNJF.EJIOKCJNFOL(gFSpineUI, JLDANEKNAAH: false);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			_003C_003E4__this.PCALCJLCPKF.set_Item(gunId, gFSpineUI);
			_003C_003E4__this.KKNEGGHOHPI();
		}

		public BHMMOBBNAAH()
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
	}

	private CLHFHGJABNF AMNLAPCHKLM;

	private int HCFNMLPNLHF;

	private AIGAEGPNPIC IHHBGHJPBAK;

	private Color IBOIACJAHHA = new Color(101f / 255f, 121f / 255f, 130f / 255f, 248f / 255f);

	private Color OHCFFFKJFOI = new Color(1f, 1f, 1f, 1f);

	private NBMHIEOAJJH LMFMAKKDNMJ = new NBMHIEOAJJH();

	private NKGGOFPEMDB POHCPLOPHAC;

	private int KDAAKOENDAD;

	private List<CLHFHGJABNF> BHHFHOIMIOI;

	private MDPAEFIMPLO DNDDCGMIDHK;

	private EOICOPLMKAL JJLBJHPBGCH;

	private bool CADMBLFFCDM;

	private bool MGCDLKAFPGD;

	private Image PMFKFGHBLKK;

	private Dictionary<uint, GFSpineUI> PCALCJLCPKF = new Dictionary<uint, GFSpineUI>();

	private GFSpineUI GIIIEIIMCDK;

	private global::EPGIOMOOBAK<AIGAEGPNPIC, CIAABPGHFNA> BKHJBFEHBGD = new global::EPGIOMOOBAK<AIGAEGPNPIC, CIAABPGHFNA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Image JLAOPHIJGLJ;

	private Text DCLHIBHKHKB;

	private ScrollListChild FIILBPENNDM;

	private Text POLLHGLNHMB;

	private Text MPFPCAGOKMI;

	private Text JHJBBAADLPE;

	private Text ALECGJNLLNK;

	private Text AGNAHENLAMG;

	private Text GPFOHKGDHGD;

	private GFButton JCBJKLNHLGF;

	private GFButton FICGIPLBNBF;

	private GFButton DHLLOIBOPGB;

	private RectTransform OBOEPKHJEBJ;

	private TextFit BLMIMJDJCPA;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform FOOKMECADEC;

	private RectTransform GAHHEFOACKC;

	private RectTransform HBIPJNJFNCL;

	private RectTransform JHBOOCPFHCJ;

	private Animator KNLOEPNJDIK;

	private RectTransform ONAHKCACMHK;

	private RectTransform CMELPBOCLDG;

	private RectTransform JKJCBJOCCAC;

	private RectTransform DDKJEHBNIIB;

	private RectTransform FBKAGLHIGHE;

	private CriManaMovieCharacterForUI OLIGMHIJCPG;

	private RectTransform IKGKOHGJKND;

	private GFButton MFPJBOMODDD;

	private RectTransform CCPGECNEGHH;

	private Animator DAMIHNKGBJK;

	private GFButton JEPLCIEJPFF;

	private Animator HHHKFOMCMMM;

	private RectTransform HDNOCBKKKCH;

	private RectTransform BLNGEJBFBCF;

	private Text PMDKANDHOLN;

	private RectTransform HFDBCEHBAKL;

	private RectTransform PMABDJPOHOI;

	private ScrollListChild EGDLMFKGAEN;

	private RectTransform MPPKJKKNFKC;

	private RectTransform KNLIHBKGKHL;

	private RectTransform HJAJGPKHPPO;

	private GFButton GMLAMEDFBCP;

	private RectTransform KGIHAGFNAGG;

	private Image OHIHJJMNGJB;

	private HIDInputBindMainPage GGAELNJFDOA;

	private RectTransform HKDPGECDPMF;

	private LuaBindingNew GGDEBLBPBIF;

	private HIDInputBindMainPage ACHBOLABCFM;

	private RectTransform AEJKHIPKDNJ;

	private GFButton COGODCCAHMB;

	public CLHFHGJABNF JKNBBPAFLLH => AMNLAPCHKLM;

	public void OLBMAMDDNCF(bool PMOGLGNNNAA)
	{
		if (CADMBLFFCDM != PMOGLGNNNAA)
		{
			CADMBLFFCDM = PMOGLGNNNAA;
			if (CADMBLFFCDM)
			{
				KNLOEPNJDIK.SetTrigger("ShowAvatarOut");
				BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI.AKPGFBCHOBE();
			}
			else
			{
				KNLOEPNJDIK.SetTrigger("ShowAvatarIn");
				BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI.CCCEDIBMMAM();
			}
			HNPDKPBBNJF.EJIOKCJNFOL(HKDPGECDPMF, !CADMBLFFCDM);
		}
	}

	[CompilerGenerated]
	private bool ELOGGCIHJIN()
	{
		return HCFNMLPNLHF < KDAAKOENDAD - 1;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BOIMPFDMENM(HIDInputActionBinding NAPOICNDPCB)
	{
		KIJELAKJBPO(PBGNLEHEPMN: true);
	}

	private void GEJECEKPDGF(int JFDBEBMJNEE)
	{
		HCFNMLPNLHF = JFDBEBMJNEE;
		if (HCFNMLPNLHF < 0)
		{
			HCFNMLPNLHF = 0;
		}
		if (HCFNMLPNLHF > KDAAKOENDAD - 1)
		{
			HCFNMLPNLHF = KDAAKOENDAD - 1;
		}
		AMNLAPCHKLM = BHHFHOIMIOI.get_Item(HCFNMLPNLHF);
		BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI.PKBKGFGNFBL(this);
	}

	public void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(POHCPLOPHAC.DHMMAECJJPA.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			MCBFFEKHGCK();
			MHLBNNHMPOG(-1);
			LODNKPAEEKB();
		};
		MHCKECCEIAH.DCCGIKDBLPO(POHCPLOPHAC.KHOEHFIDBCE.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			OFFLLONIBPP();
			MHLBNNHMPOG(1);
			LODNKPAEEKB();
		};
		POHCPLOPHAC.EINGKOKPMLD(() => HCFNMLPNLHF > 0);
		POHCPLOPHAC.OCLLDACDFED(() => HCFNMLPNLHF < KDAAKOENDAD - 1);
		EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, (HIDInputActionBinding NAPOICNDPCB) =>
		{
			KIJELAKJBPO(PBGNLEHEPMN: true);
		});
		GGDEBLBPBIF.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, (HIDInputActionBinding NAPOICNDPCB) =>
		{
			KIJELAKJBPO(PBGNLEHEPMN: false);
		});
		MHCKECCEIAH.DCCGIKDBLPO(COGODCCAHMB).onClick = NEOPDOGAIGH;
		IJNKMCFGLIH(NMBFAHLNFFF: false);
		ACHBOLABCFM.IBNJIPPNIJI(HFAKLOGEFPC);
	}

	private void NEOPDOGAIGH(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.GDJKHEBFJDJ.TryGetValue(AMNLAPCHKLM.NMELFILMEOH[0], out var value))
		{
			MCBFFEKHGCK();
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(value.JDADJJMJOJI.First());
			CLHFHGJABNF value2 = (AMNLAPCHKLM = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN));
			BHHFHOIMIOI.set_Item(HCFNMLPNLHF, value2);
			BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI.OOBMAFNFHCM();
			LODNKPAEEKB();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void MGGIOMNHLJK(bool OLNJLCGMCGL)
	{
		if (OLNJLCGMCGL)
		{
			PMFKFGHBLKK.color = IBOIACJAHHA;
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			AEJKHIPKDNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			PMFKFGHBLKK.color = OHCFFFKJFOI;
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			AEJKHIPKDNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public CIAABPGHFNA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KFFOEIHKPHL kFFOEIHKPHL)
		{
			HCFNMLPNLHF = kFFOEIHKPHL.INLLLLLKLDA;
			BHHFHOIMIOI = kFFOEIHKPHL.AEHOBKJIEPP;
			IHHBGHJPBAK = kFFOEIHKPHL.FBCJNNLKDEM;
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI.CADMIGPKNIM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public void OFFLLONIBPP()
	{
		KNLOEPNJDIK.SetBool("Next", value: true);
	}

	private void EIKOPMKIJBL()
	{
		DGFPFGFLPFN(AMNLAPCHKLM.EIKDDGKKAMG);
		DCLHIBHKHKB.text = AMNLAPCHKLM.LOFOELMBDBM.EFBNCCHMFCE;
		COGODCCAHMB.KJKHOEOBEPE(Singleton<JPNCPBHPNLA>.Instance.NNBPKAJMANJ(AMNLAPCHKLM.NMELFILMEOH[0]));
		bool flag = false;
		if (AMNLAPCHKLM.NMELFILMEOH.Count > 0)
		{
			if (Singleton<DMDCDBLCFBL>.Instance.CIDNDEBBJJJ(AMNLAPCHKLM.PAPJDGEPNMB) == 1)
			{
				FBKAGLHIGHE.gameObject.SetActive(value: false);
				if (DNDDCGMIDHK == null)
				{
					DNDDCGMIDHK = new MDPAEFIMPLO(FIILBPENNDM.GHHMGPGKEBD());
				}
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AMNLAPCHKLM.NMELFILMEOH[0]);
				if (dataById != null)
				{
					NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById.NLICOIEBJDC);
					DNDDCGMIDHK.AMJFPFNAIMN(JMIBAFKJDJF: true);
					DNDDCGMIDHK.PKBKGFGNFBL(dataById2);
					POLLHGLNHMB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				}
			}
			else
			{
				if (DNDDCGMIDHK != null)
				{
					DNDDCGMIDHK.AMJFPFNAIMN(JMIBAFKJDJF: false);
				}
				flag = true;
				FBKAGLHIGHE.gameObject.SetActive(value: true);
				POLLHGLNHMB.text = "";
			}
		}
		else
		{
			FBKAGLHIGHE.gameObject.SetActive(value: false);
			POLLHGLNHMB.text = "";
		}
		JEPLCIEJPFF.gameObject.SetActive(flag);
		MPFPCAGOKMI.text = AMNLAPCHKLM.OPDEOLPMCNL.EFBNCCHMFCE;
		JHJBBAADLPE.text = AMNLAPCHKLM.HAKKDOLCDMC.EFBNCCHMFCE;
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			BLNGEJBFBCF.gameObject.SetActive(value: true);
			PMDKANDHOLN.text = AMNLAPCHKLM.DDHLNLDFPEM.EFBNCCHMFCE;
		}
		else
		{
			BLNGEJBFBCF.gameObject.SetActive(value: false);
		}
		ALECGJNLLNK.text = AMNLAPCHKLM.BPKJECDDBJM.EFBNCCHMFCE;
		AGNAHENLAMG.text = AMNLAPCHKLM.BNCOHIPLDBC.EFBNCCHMFCE;
		GPFOHKGDHGD.text = AMNLAPCHKLM.EIHBLNKMIKN.EFBNCCHMFCE;
		CMELPBOCLDG.gameObject.SetActive(!string.IsNullOrEmpty(AMNLAPCHKLM.BPKJECDDBJM.EFBNCCHMFCE));
		JKJCBJOCCAC.gameObject.SetActive(!string.IsNullOrEmpty(AMNLAPCHKLM.BNCOHIPLDBC.EFBNCCHMFCE));
		DDKJEHBNIIB.gameObject.SetActive(!string.IsNullOrEmpty(AMNLAPCHKLM.EIHBLNKMIKN.EFBNCCHMFCE));
		ONAHKCACMHK.gameObject.SetActive(!string.IsNullOrEmpty(AMNLAPCHKLM.BPKJECDDBJM.EFBNCCHMFCE) || !string.IsNullOrEmpty(AMNLAPCHKLM.BNCOHIPLDBC.EFBNCCHMFCE) || !string.IsNullOrEmpty(AMNLAPCHKLM.EIHBLNKMIKN.EFBNCCHMFCE));
		bool flag2 = false;
		if (AMNLAPCHKLM.NMELFILMEOH.Count > 0)
		{
			GAHHEFOACKC.gameObject.SetActive(AMNLAPCHKLM.HIFLCMEKELH && Singleton<CBKFICBBIIB>.Instance.OLJJFBLKAHE(AMNLAPCHKLM.NMELFILMEOH[0]) != 0);
			HDNOCBKKKCH.gameObject.SetActive(Singleton<CBKFICBBIIB>.Instance.PKOKPPMGBAH(AMNLAPCHKLM.NMELFILMEOH[0]) != 0);
			if (AMNLAPCHKLM.PAPJDGEPNMB == GLICENCLDEM.Gun)
			{
				flag2 = Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(AMNLAPCHKLM.NMELFILMEOH[0]);
				MGGIOMNHLJK(flag2);
			}
			else
			{
				MGGIOMNHLJK(OLNJLCGMCGL: false);
			}
		}
		else
		{
			GAHHEFOACKC.gameObject.SetActive(value: false);
		}
		JCBJKLNHLGF.gameObject.SetActive(AMNLAPCHKLM.HIFLCMEKELH && !flag2);
		FICGIPLBNBF.gameObject.SetActive(AMNLAPCHKLM.PCJPFBBKENH && !flag2);
		DHLLOIBOPGB.gameObject.SetActive(AMNLAPCHKLM.HDMONIPNJLL && !flag2);
		HBIPJNJFNCL.gameObject.SetActive(value: false);
		JHBOOCPFHCJ.gameObject.SetActive(value: false);
		CCPGECNEGHH.gameObject.SetActive((!flag && Singleton<CBKFICBBIIB>.Instance.KJOAFJPIJEI(AMNLAPCHKLM.NMELFILMEOH[0])) || Singleton<CBKFICBBIIB>.Instance.FMGEAHCJOCF(JJLBJHPBGCH));
		BLMIMJDJCPA.text = AMNLAPCHKLM.DBIHANGGOKD.EFBNCCHMFCE;
		JJLBJHPBGCH = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AMNLAPCHKLM.NMELFILMEOH[0]);
		if (HHAPOIFGEMN.NCICHELCNFC())
		{
			HNPDKPBBNJF.BOCNBCKMHOI(MFPJBOMODDD, JJLBJHPBGCH != null && !JJLBJHPBGCH.OGDPLLNIDOE);
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(MFPJBOMODDD, JJLBJHPBGCH != null);
		}
		DAMIHNKGBJK.SetBool("Unlock", Singleton<JPNCPBHPNLA>.Instance.FKNCOHJIEIO() && Singleton<JPNCPBHPNLA>.Instance.DPJGHDJDBJH(AMNLAPCHKLM.NMELFILMEOH[0]) != null);
		HFDBCEHBAKL.KJKHOEOBEPE(!flag && !flag2);
		if (!flag && !flag2)
		{
			KKNEGGHOHPI();
		}
	}

	private void BECGLGNGOJH()
	{
		if (AMNLAPCHKLM.NLCEOGLCJCH == GLICENCLDEM.Gun)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(KGIHAGFNAGG, JLDANEKNAAH: true);
		}
		else
		{
			IHHBGHJPBAK = AIGAEGPNPIC.GunInfo;
			HNPDKPBBNJF.EJIOKCJNFOL(KGIHAGFNAGG, JLDANEKNAAH: false);
		}
		HNPDKPBBNJF.EJIOKCJNFOL(MPPKJKKNFKC, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(KNLIHBKGKHL, JLDANEKNAAH: false);
		DHLLOIBOPGB.gameObject.SetActive(!string.IsNullOrEmpty(AMNLAPCHKLM.IBFFILGEKIN));
		POHCPLOPHAC = new NKGGOFPEMDB(FOOKMECADEC.transform, FOOKMECADEC.transform);
		POHCPLOPHAC.MNEMIAPDEKD();
		BKHJBFEHBGD.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
		BKHJBFEHBGD.MLOGMAKDOEA(IHHBGHJPBAK);
	}

	private void KIJELAKJBPO(bool PBGNLEHEPMN)
	{
		if (BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI is FPHBDLPDEPO)
		{
			if (PBGNLEHEPMN)
			{
				MGCDLKAFPGD = true;
			}
			OLBMAMDDNCF(PBGNLEHEPMN);
			IJNKMCFGLIH(PBGNLEHEPMN);
		}
	}

	public void DGFPFGFLPFN(string CLPIBAHMDDP)
	{
		PMFKFGHBLKK = JLAOPHIJGLJ;
		HNPDKPBBNJF.EJIOKCJNFOL(JLAOPHIJGLJ, JLDANEKNAAH: true);
		HNPDKPBBNJF.EJIOKCJNFOL(OHIHJJMNGJB, JLDANEKNAAH: false);
		PMFKFGHBLKK.sprite = APCFNMEIDEM.CEDEKFNOHFJ("Avatar", CLPIBAHMDDP);
	}

	[CompilerGenerated]
	private void IBGMEBDPIIL(HIDInputActionBinding NAPOICNDPCB)
	{
		KIJELAKJBPO(PBGNLEHEPMN: false);
	}

	public void MCBFFEKHGCK()
	{
		KNLOEPNJDIK.SetBool("Previous", value: true);
	}

	private global::ILIPKMFINDP<AIGAEGPNPIC> LEDMDHLNKCJ(AIGAEGPNPIC GGFKMNJJDLE)
	{
		return new PBOGANPKPJE(EGDLMFKGAEN.AGKMMNILDEP());
	}

	private void MALDCMAGMNB(AIGAEGPNPIC EOIJJAOADOC, AIGAEGPNPIC JEEJEINCEHB)
	{
	}

	public void NIPENDNBNGC(string CLPIBAHMDDP)
	{
		PMFKFGHBLKK = OHIHJJMNGJB;
		HNPDKPBBNJF.EJIOKCJNFOL(JLAOPHIJGLJ, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(OHIHJJMNGJB, JLDANEKNAAH: true);
		PMFKFGHBLKK.sprite = APCFNMEIDEM.CEDEKFNOHFJ("Avatar", CLPIBAHMDDP);
	}

	public void MHLBNNHMPOG(int NLICIHAFMDA)
	{
		GEJECEKPDGF(HCFNMLPNLHF + NLICIHAFMDA);
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterChrPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MFPJBOMODDD.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (!Singleton<JPNCPBHPNLA>.Instance.FKNCOHJIEIO())
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(15100L)));
			}
			else
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AMNLAPCHKLM.NMELFILMEOH[0]);
				if (eOICOPLMKAL == null)
				{
					eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(AMNLAPCHKLM.NMELFILMEOH[0]);
				}
				if (eOICOPLMKAL != null)
				{
					if (!Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF(AMNLAPCHKLM.NMELFILMEOH[0]))
					{
						EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AMNLAPCHKLM.NMELFILMEOH[0]);
						PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160214), eOICOPLMKAL2.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE));
					}
					else if (eOICOPLMKAL.OGDPLLNIDOE)
					{
						string text = "";
						for (int i = 0; i < eOICOPLMKAL.MAFGGLOJCLL.Count; i++)
						{
							uint num = eOICOPLMKAL.MAFGGLOJCLL[i];
							LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num);
							if (dataById != null)
							{
								text += dataById.BFMLOLHOLPC.EFBNCCHMFCE;
							}
						}
						PDOCNHDPILG.DLPJCGHFIBL(text);
					}
					else if (!CPCHHGOFGPK.NADKMOPHAHO())
					{
						CPCHHGOFGPK.HLOBHDPCLOL();
						Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(AMNLAPCHKLM.NMELFILMEOH[0]);
						Singleton<CBKFICBBIIB>.Instance.OEBODJAEJBB(OPAIOHOAACK.HallScene);
						Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
						Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
						if (LoungeHelper.JPDJAOLLJPE != null)
						{
							LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
						}
						LoungeHelper.MPLBKIPOCNF();
						Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
						Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
						if (Singleton<CBKFICBBIIB>.Instance.AGKEKLPDOEH() && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL != Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH())
						{
							Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), (PAKFDMOIIFN go) =>
							{
								Singleton<CBKFICBBIIB>.Instance.HJKOBMIENGD();
							});
							LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
						}
						else
						{
							Singleton<CBKFICBBIIB>.Instance.HJKOBMIENGD();
						}
					}
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(JCBJKLNHLGF.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrPlotPanelV2, AMNLAPCHKLM);
		};
		MHCKECCEIAH.DCCGIKDBLPO(FICGIPLBNBF.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
			{
				GLMHFKJLMDP = AMNLAPCHKLM.NMELFILMEOH[0],
				NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePassCollection,
				OPKMALFJPLH = 0u
			};
			FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(AMNLAPCHKLM.NMELFILMEOH[0], jKDLNFGCMHA);
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DHLLOIBOPGB.gameObject).onClick = (GameObject ACCGGGPIHAM) =>
		{
			if (AMNLAPCHKLM.IBFFILGEKIN != "")
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterReviewDialog, AMNLAPCHKLM);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(JEPLCIEJPFF.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, AMNLAPCHKLM);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GMLAMEDFBCP).onClick = (GameObject JLFPBEAAJPL) =>
		{
			OLBMAMDDNCF(PMOGLGNNNAA: false);
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (NCLIFGJMABN.HMPIAHGAOHN() && Singleton<NNIJOGMCHKA>.Instance.IPAOLJKABNI)
		{
			if (MGCDLKAFPGD)
			{
				MGCDLKAFPGD = false;
			}
			else if (CADMBLFFCDM)
			{
				KIJELAKJBPO(PBGNLEHEPMN: false);
			}
		}
	}

	[CompilerGenerated]
	private void JGBOCILEKDM(GameObject MDLJCPCEJCM)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, AMNLAPCHKLM);
	}

	[CompilerGenerated]
	private void GCELAHJONIN(GameObject MDLJCPCEJCM)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrPlotPanelV2, AMNLAPCHKLM);
	}

	private void DJLJEJGBBEN(GFSpineUI BBIPIEJEIIF)
	{
		if (!(BBIPIEJEIIF == null))
		{
			GIIIEIIMCDK = BBIPIEJEIIF;
			HNPDKPBBNJF.EJIOKCJNFOL(GIIIEIIMCDK, JLDANEKNAAH: true);
			GIIIEIIMCDK.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
		}
	}

	[CompilerGenerated]
	private void NCAEIKNAFJI(GameObject MDLJCPCEJCM)
	{
		OFFLLONIBPP();
		MHLBNNHMPOG(1);
		LODNKPAEEKB();
	}

	private global::ONKMKGKDLOA<CIAABPGHFNA> PAJLEMDGHCA(AIGAEGPNPIC GGFKMNJJDLE)
	{
		return GGFKMNJJDLE switch
		{
			AIGAEGPNPIC.GunInfo => (global::ONKMKGKDLOA<CIAABPGHFNA>)new EMADECMCDAL(MPPKJKKNFKC, this), 
			AIGAEGPNPIC.SkinInfo => new FPHBDLPDEPO(KNLIHBKGKHL, this), 
			_ => null, 
		};
	}

	private void IJNKMCFGLIH(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			ACHBOLABCFM.LOBPLAJMABN();
		}
		else
		{
			EIDPDFOLFJB();
		}
		HNPDKPBBNJF.EJIOKCJNFOL(GGDEBLBPBIF, NMBFAHLNFFF);
	}

	private CIAABPGHFNA OAHHLCAIPAH(AIGAEGPNPIC GGFKMNJJDLE)
	{
		return this;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (DNDDCGMIDHK != null)
		{
			DNDDCGMIDHK.MHEEICBDOEE();
			DNDDCGMIDHK = null;
		}
		foreach (KeyValuePair<uint, GFSpineUI> item in PCALCJLCPKF)
		{
			if (item.Value != null && item.Value.gameObject != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
			}
		}
		PCALCJLCPKF.Clear();
		BKHJBFEHBGD.GCOIBHGFMOC();
	}

	[CompilerGenerated]
	private bool HLJJMPNOGDK()
	{
		return HCFNMLPNLHF > 0;
	}

	private void KKNEGGHOHPI()
	{
		BHMMOBBNAAH CS_0024_003C_003E8__locals9 = new BHMMOBBNAAH();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.gunId = AMNLAPCHKLM.BJHIGAPDGBP;
		if (GIIIEIIMCDK != null)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(GIIIEIIMCDK, JLDANEKNAAH: false);
		}
		if (PCALCJLCPKF.TryGetValue(CS_0024_003C_003E8__locals9.gunId, out var value))
		{
			DJLJEJGBBEN(value);
			return;
		}
		PCALCJLCPKF.Add(CS_0024_003C_003E8__locals9.gunId, null);
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(AMNLAPCHKLM.PEJHJCMIFHL, (string s, UnityEngine.Object o, object arg) =>
		{
			GFSpineUI gFSpineUI = null;
			if (o is GameObject gameObject)
			{
				gFSpineUI = gameObject.GetComponent<GFSpineUI>();
				if (gFSpineUI != null)
				{
					gFSpineUI.DJIOLGHPPHJ = false;
					gFSpineUI.spine.enabled = true;
					gFSpineUI.DFGBMGNIAOB(NMBFAHLNFFF: false);
					string oAJMKJOAHPO = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(CS_0024_003C_003E8__locals9.gunId).ENLMGGLOEFO;
					try
					{
						gFSpineUI.PBEDHJLFBHF(oAJMKJOAHPO);
					}
					catch (Exception)
					{
						gFSpineUI.PBEDHJLFBHF("default");
					}
					MHCKECCEIAH.CDGBJPIFIIN(gameObject, CS_0024_003C_003E8__locals9._003C_003E4__this.PMABDJPOHOI.gameObject);
					HNPDKPBBNJF.EJIOKCJNFOL(gFSpineUI, JLDANEKNAAH: false);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.PCALCJLCPKF.set_Item(CS_0024_003C_003E8__locals9.gunId, gFSpineUI);
			CS_0024_003C_003E8__locals9._003C_003E4__this.KKNEGGHOHPI();
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FIILBPENNDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Duty");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		MPFPCAGOKMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_JPName");
		JHJBBAADLPE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CNName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AGNAHENLAMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Model");
		GPFOHKGDHGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_City");
		JCBJKLNHLGF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Plot");
		FICGIPLBNBF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Clothes");
		DHLLOIBOPGB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Animation");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		BLMIMJDJCPA = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Details");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		FOOKMECADEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ViewSwitch");
		GAHHEFOACKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlotRedPoint");
		HBIPJNJFNCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ClothsRedPoint");
		JHBOOCPFHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AnimRedPoint");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		CMELPBOCLDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Type");
		JKJCBJOCCAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ID");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		FBKAGLHIGHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconMeiling");
		OLIGMHIJCPG = EBPOFLJGDIC.GMBACJEEACH<CriManaMovieCharacterForUI>("mCriManaMovieCharacterForUI_BGVideo");
		IKGKOHGJKND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BGVideo");
		MFPJBOMODDD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDorm");
		CCPGECNEGHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DormRedPoint");
		DAMIHNKGBJK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Dorm");
		JEPLCIEJPFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Record");
		HHHKFOMCMMM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Record");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BLNGEJBFBCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNameKr");
		PMDKANDHOLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_KRName");
		HFDBCEHBAKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine");
		PMABDJPOHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineRoot");
		EGDLMFKGAEN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Tab");
		MPPKJKKNFKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GunInfoRoot");
		KNLIHBKGKHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinInfoRoot");
		HJAJGPKHPPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopUI");
		GMLAMEDFBCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Recover");
		KGIHAGFNAGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabRoot");
		OHIHJJMNGJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Skin");
		GGAELNJFDOA = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_ArchivesCenterChrPanelV2");
		HKDPGECDPMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPSHint");
		GGDEBLBPBIF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_GrpPlaceholder");
		ACHBOLABCFM = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindMainPage>("mHIDInputBindMainPage_GrpPlaceholder");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
	}

	[CompilerGenerated]
	private void NGPPDKFIHJP(GameObject MDLJCPCEJCM)
	{
		MCBFFEKHGCK();
		MHLBNNHMPOG(-1);
		LODNKPAEEKB();
	}

	[CompilerGenerated]
	private void ANHPHNFKDKP(GameObject ACCGGGPIHAM)
	{
		if (AMNLAPCHKLM.IBFFILGEKIN != "")
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterReviewDialog, AMNLAPCHKLM);
		}
	}

	[CompilerGenerated]
	private void EAHLHKHLJIN(GameObject MDLJCPCEJCM)
	{
		if (!Singleton<JPNCPBHPNLA>.Instance.FKNCOHJIEIO())
		{
			PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(15100L)));
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AMNLAPCHKLM.NMELFILMEOH[0]);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(AMNLAPCHKLM.NMELFILMEOH[0]);
		}
		if (eOICOPLMKAL == null)
		{
			return;
		}
		if (!Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF(AMNLAPCHKLM.NMELFILMEOH[0]))
		{
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AMNLAPCHKLM.NMELFILMEOH[0]);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160214), eOICOPLMKAL2.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE));
		}
		else if (eOICOPLMKAL.OGDPLLNIDOE)
		{
			string text = "";
			for (int i = 0; i < eOICOPLMKAL.MAFGGLOJCLL.Count; i++)
			{
				uint num = eOICOPLMKAL.MAFGGLOJCLL[i];
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num);
				if (dataById != null)
				{
					text += dataById.BFMLOLHOLPC.EFBNCCHMFCE;
				}
			}
			PDOCNHDPILG.DLPJCGHFIBL(text);
		}
		else
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(AMNLAPCHKLM.NMELFILMEOH[0]);
			Singleton<CBKFICBBIIB>.Instance.OEBODJAEJBB(OPAIOHOAACK.HallScene);
			Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
			Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
			if (LoungeHelper.JPDJAOLLJPE != null)
			{
				LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
			}
			LoungeHelper.MPLBKIPOCNF();
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
			Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
			if (Singleton<CBKFICBBIIB>.Instance.AGKEKLPDOEH() && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL != Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH())
			{
				Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), (PAKFDMOIIFN go) =>
				{
					Singleton<CBKFICBBIIB>.Instance.HJKOBMIENGD();
				});
				LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
			}
			else
			{
				Singleton<CBKFICBBIIB>.Instance.HJKOBMIENGD();
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		uint num = AMNLAPCHKLM.NMELFILMEOH[0];
		DAMIHNKGBJK.SetBool("Unlock", Singleton<JPNCPBHPNLA>.Instance.FKNCOHJIEIO() && Singleton<JPNCPBHPNLA>.Instance.DPJGHDJDBJH(num) != null);
	}

	[CompilerGenerated]
	private void JGNPNHKJNEO(GameObject MDLJCPCEJCM)
	{
		IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
		{
			GLMHFKJLMDP = AMNLAPCHKLM.NMELFILMEOH[0],
			NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePassCollection,
			OPKMALFJPLH = 0u
		};
		FGOOMGOBHMK oGPFOJIEJMD = new FGOOMGOBHMK(AMNLAPCHKLM.NMELFILMEOH[0], jKDLNFGCMHA);
		Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		BECGLGNGOJH();
		FJNHIPFPBME();
		EAIELJDFLDI();
		LODNKPAEEKB();
	}

	[CompilerGenerated]
	private void GIPNGBEOLEO(GameObject JLFPBEAAJPL)
	{
		OLBMAMDDNCF(PMOGLGNNNAA: false);
	}

	private void MPCNKJNKGOL()
	{
		if (BHHFHOIMIOI == null)
		{
			BHHFHOIMIOI = Singleton<DMDCDBLCFBL>.Instance.BLFNAHEDFHP(GLICENCLDEM.Gun);
		}
		KDAAKOENDAD = BHHFHOIMIOI.Count;
		HCFNMLPNLHF = Mathf.Clamp(HCFNMLPNLHF, 0, KDAAKOENDAD - 1);
		AMNLAPCHKLM = BHHFHOIMIOI.get_Item(HCFNMLPNLHF);
		JJLBJHPBGCH = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AMNLAPCHKLM.NMELFILMEOH[0]);
	}

	public void LODNKPAEEKB()
	{
		POHCPLOPHAC.DHMMAECJJPA.gameObject.SetActive(HCFNMLPNLHF > 0);
		POHCPLOPHAC.KHOEHFIDBCE.gameObject.SetActive(HCFNMLPNLHF < KDAAKOENDAD - 1);
	}
}

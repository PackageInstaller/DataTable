using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDFIBDDCFNE
{
	[CompilerGenerated]
	private sealed class JCKPBICBDPH
	{
		public int esCount;

		public NDFIBDDCFNE _003C_003E4__this;

		internal void OIDPFNMAOMF(GameObject o)
		{
			ANKHKMGHHOB.MPPHCNHDIFH(_003C_003E4__this.MNEADCHPGHP.transform, _003C_003E4__this.DOIGOCDGIPI, esCount);
		}

		public JCKPBICBDPH()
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

	private uint DOIGOCDGIPI;

	private uint PAKFFLHHJIK;

	private string AJHLLEMEALB;

	private List<Action> IDFBMBLBLPB;

	private Action PJKDAMJEFGD;

	private const int FDLONCPJKKI = 101;

	private const int MIOAOIILGII = 18;

	private const int KOCEOOHCNOF = 170001;

	private const int LHIPOIMOEHM = 8;

	private const int GACFAGOIICM = 201;

	private const int IMMFDJHPIDP = 202;

	private const int HJLJNMMBPBG = 1610000;

	private HIDInputActionBinding HPPMJJIFEIK;

	private EIANLEHIIDC KKGKMOFEDGD;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF IGBMCGNJLLI;

	private bool EFHJBHCJBAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button LJKCDPGOGCF;

	private RectTransform JEDCPFPIGPG;

	private Image PGMOMBPCCEA;

	private Image EJODPAHDAGL;

	private Text ALECGJNLLNK;

	private GFButton MNEADCHPGHP;

	private Animator EOBHELMIIEL;

	private RectTransform LCJBOPKNICI;

	private RectTransform IDKLLLFJAKC;

	private ScrollListChild AKKJKJJFCHO;

	public uint KKLFMJKNCEE => DOIGOCDGIPI;

	public void KEJPNJJNEFB(int OGDJMLEPNMA)
	{
		switch (OGDJMLEPNMA)
		{
		case 1:
			GHBBFDMOGBC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right);
			break;
		case 2:
			GHBBFDMOGBC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left);
			break;
		case 3:
			GHBBFDMOGBC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Up);
			break;
		case 4:
			GHBBFDMOGBC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Down);
			break;
		}
	}

	public void GHBBFDMOGBC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (!(IDKLLLFJAKC == null))
		{
			if (HPPMJJIFEIK != null)
			{
				EBPOFLJGDIC.JPHOEGPCOOL(HPPMJJIFEIK);
			}
			if (EKKHGACDHMG != NDLPBGGFIIO.HACJFDKDGEB.None)
			{
				HPPMJJIFEIK = EBPOFLJGDIC.HEGNACLEPMC(EKKHGACDHMG, IDKLLLFJAKC, IJHMGJPBLOJ);
			}
		}
	}

	[CompilerGenerated]
	private void HBJDJBKKDMA()
	{
		KJGHBNKDBKN();
	}

	[CompilerGenerated]
	private void KFCKPLOLKEN()
	{
		if (MNEADCHPGHP.MMEBGEMEKAN())
		{
			MNEADCHPGHP.MADLFDAGOMO(null);
		}
	}

	public void OMEMGCPKGEJ(int INBEPFFJIJG)
	{
		int num = 18;
		EJODPAHDAGL.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		HNPDKPBBNJF.EJIOKCJNFOL(JEDCPFPIGPG, JLDANEKNAAH: false);
		EFHJBHCJBAC = false;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
		ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(INBEPFFJIJG, 8);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(MNEADCHPGHP.gameObject, oIJFLKHENML, 0, FHLACNJDNDM: false, oIJFLKHENML.PAPJDGEPNMB == 6, 0uL, null, null, FGIKNNIFKND: false, IDLJBCFKIDJ: true);
	}

	private void MIECAMGGFKM()
	{
		if (KKGKMOFEDGD == null)
		{
			KKGKMOFEDGD = new EIANLEHIIDC(AKKJKJJFCHO.JBJILGPFMHJ());
			KKGKMOFEDGD.OCKHLIIHLLI(() =>
			{
				if (MNEADCHPGHP.MMEBGEMEKAN())
				{
					MNEADCHPGHP.MADLFDAGOMO(null);
				}
			}, () =>
			{
				KJGHBNKDBKN();
			}, IGBMCGNJLLI);
		}
		KKGKMOFEDGD.JHPBPHNNDNB();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LJKCDPGOGCF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Plus");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		PGMOMBPCCEA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ResRank");
		EJODPAHDAGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ResourceIcon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MNEADCHPGHP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelfButton");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		IDKLLLFJAKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsBtn");
		AKKJKJJFCHO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PsInfo");
	}

	private void IJHMGJPBLOJ()
	{
		if (EFHJBHCJBAC)
		{
			MIECAMGGFKM();
		}
		else if (MNEADCHPGHP.MMEBGEMEKAN())
		{
			MNEADCHPGHP.MADLFDAGOMO(null);
		}
	}

	[CompilerGenerated]
	private void HAOFOJMELIH(GameObject PJIBLJBPEAO)
	{
		KJGHBNKDBKN();
	}

	public void KJGHBNKDBKN()
	{
		if (PJKDAMJEFGD != null)
		{
			PJKDAMJEFGD();
		}
		else if (DOIGOCDGIPI == 101)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)PAKFFLHHJIK);
		}
	}

	public NDFIBDDCFNE(Transform NMMILDIJDLE, bool MDBOOEDJLKF, GameObject GFBECIFPJFE = null)
	{
		GameObject gameObject;
		if (GFBECIFPJFE != null)
		{
			gameObject = GFBECIFPJFE;
		}
		else
		{
			string oICLNGFHCKK = "UICommonFramework/ComBtnCurrencyItem_W.prefab";
			if (MDBOOEDJLKF)
			{
				oICLNGFHCKK = "UICommonFramework/ComBtnCurrencyItem_B.prefab";
			}
			gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK);
		}
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
		EBPOFLJGDIC.EKGIFIOJFDL();
	}

	public void OHFINPJHGHO(bool KMBPDBCIHCN)
	{
		if ((EOBHELMIIEL != null) & KMBPDBCIHCN)
		{
			EOBHELMIIEL.SetBool("CommandCenterW", value: false);
		}
		else if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetBool("CommandCenterW", value: true);
		}
		CNOJEBGJKCK(IDFBMBLBLPB);
	}

	public void HKDDEMNHEKJ(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF DOOKDDOEPED)
	{
		IGBMCGNJLLI = DOOKDDOEPED;
	}

	public bool HGCAGABGLKC()
	{
		switch (DOIGOCDGIPI)
		{
		case 101u:
		case 201u:
		case 202u:
		case 170001u:
		case 1610000u:
			return true;
		default:
		{
			int num = HOMJKCMHFCE.OMFPOKKFHHO(DOIGOCDGIPI).PAPJDGEPNMB;
			if (num == 130)
			{
				return true;
			}
			return false;
		}
		}
	}

	public void KGIDGMPLCJC(string DOLLMPLBIIJ)
	{
		ALECGJNLLNK.text = DOLLMPLBIIJ;
	}

	public void PKBKGFGNFBL(Dictionary<string, int> OEDJAIAEONJ, List<Action> KLFICENMIDJ = null)
	{
		PJKDAMJEFGD = null;
		DOIGOCDGIPI = (uint)OEDJAIAEONJ.get_Item("id");
		EJODPAHDAGL.sprite = APCFNMEIDEM.JDOODAFMHIC(DOIGOCDGIPI);
		if (OEDJAIAEONJ.ContainsKey("jumpID") && OEDJAIAEONJ.get_Item("jumpID") > 0)
		{
			PAKFFLHHJIK = (uint)OEDJAIAEONJ.get_Item("jumpID");
			HNPDKPBBNJF.EJIOKCJNFOL(JEDCPFPIGPG, JLDANEKNAAH: true);
			EFHJBHCJBAC = true;
			uint num = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(PAKFFLHHJIK)?.IDFIBFNELBG ?? 0;
			bool flag = false;
			if (num != 0)
			{
				flag = !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num);
			}
			HNPDKPBBNJF.EJIOKCJNFOL(LJKCDPGOGCF, !flag);
			EFHJBHCJBAC = !flag;
			ButtonEventTriggerListener.GMBACJEEACH(LJKCDPGOGCF).onClick = (GameObject PJIBLJBPEAO) =>
			{
				KJGHBNKDBKN();
			};
		}
		else
		{
			PAKFFLHHJIK = 0u;
			AJHLLEMEALB = "";
			HNPDKPBBNJF.EJIOKCJNFOL(JEDCPFPIGPG, JLDANEKNAAH: false);
			EFHJBHCJBAC = false;
		}
		IDFBMBLBLPB = KLFICENMIDJ;
		CNOJEBGJKCK(IDFBMBLBLPB);
		POMJIGLEFIN();
	}

	public void AMINDDCGHNC(Action JJKNCOLEFOO)
	{
		PJKDAMJEFGD = JJKNCOLEFOO;
		if (JJKNCOLEFOO != null)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(JEDCPFPIGPG, JLDANEKNAAH: true);
			HNPDKPBBNJF.EJIOKCJNFOL(LJKCDPGOGCF, JLDANEKNAAH: true);
			EFHJBHCJBAC = true;
			ButtonEventTriggerListener.GMBACJEEACH(LJKCDPGOGCF).onClick = (GameObject PJIBLJBPEAO) =>
			{
				KJGHBNKDBKN();
			};
		}
		else if (PAKFFLHHJIK == 0)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(JEDCPFPIGPG, JLDANEKNAAH: false);
			EFHJBHCJBAC = false;
		}
	}

	public void GPFAALGNKDL()
	{
		if (HPPMJJIFEIK != null)
		{
			EBPOFLJGDIC.JPHOEGPCOOL(HPPMJJIFEIK);
		}
	}

	public void PIFEODEPDGD(int INBEPFFJIJG)
	{
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
	}

	public void KGCKICPODNN()
	{
		if (HOMJKCMHFCE.OMFPOKKFHHO(DOIGOCDGIPI).PAPJDGEPNMB == LGKMAACCKOO.Stamina.GetHashCode())
		{
			int num = BNGMAKOMKFF.HGFLMPLBCBD(DOIGOCDGIPI);
			ALECGJNLLNK.text = num + "/" + BNGMAKOMKFF.NJCMLCPDGMK(DOIGOCDGIPI);
		}
	}

	public void LKOLLIOIEBI()
	{
		KGCKICPODNN();
	}

	public void BPIBDMKPIMN(GameObject BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ == null))
		{
			CABFAEFNFJI(BPNAMLNEDMJ.transform);
		}
	}

	public void EKADAJGDJMI(uint KOKKEMABOMA)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(LJKCDPGOGCF, JLDANEKNAAH: false);
		EFHJBHCJBAC = false;
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		EJODPAHDAGL.sprite = APCFNMEIDEM.JDOODAFMHIC(KOKKEMABOMA);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(MNEADCHPGHP.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
		GPFAALGNKDL();
	}

	private void POMJIGLEFIN()
	{
		if (KKGKMOFEDGD != null)
		{
			KKGKMOFEDGD.ILLIIPANEOH();
		}
	}

	public void CNOJEBGJKCK(List<Action> KLFICENMIDJ = null)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DOIGOCDGIPI);
		if (oIJFLKHENML == null)
		{
			return;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(DOIGOCDGIPI, MDNIILLFDAD: false, 0L);
		if (oIJFLKHENML.PAPJDGEPNMB == 130)
		{
			string s = oIJFLKHENML.GEBMKHDCGCH.Split(':')[2];
			LCJBOPKNICI.gameObject.SetActive(num >= int.Parse(s));
		}
		if (DOIGOCDGIPI == 9)
		{
			ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(num, 8) + "/" + MHCKECCEIAH.DCGHMCOFJIE(LKPKEOCIFAI.NFHGNKKDPII.AFCAEJHKBNB, 8);
		}
		else if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Stamina.GetHashCode())
		{
			ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(num, 8) + "/" + MHCKECCEIAH.DCGHMCOFJIE(BNGMAKOMKFF.NJCMLCPDGMK(DOIGOCDGIPI), 8);
			if (PAKFFLHHJIK != 0)
			{
				JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(PAKFFLHHJIK);
				FAFCPDMBAPK dataById2 = LKPKEOCIFAI.FMAENDIFGLI.GetDataById(dataById.MEEEPLDGHBJ);
				if (dataById2 != null)
				{
					uint num2 = dataById2.IDFIBFNELBG;
					if (num2 != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num2))
					{
						HNPDKPBBNJF.EJIOKCJNFOL(JEDCPFPIGPG, JLDANEKNAAH: false);
						EFHJBHCJBAC = false;
					}
				}
			}
		}
		else if (DOIGOCDGIPI == Singleton<KILGDGPEMBF>.Instance.CIPFMKBDCLF())
		{
			ODPMLOPLCLO dataById3 = LKPKEOCIFAI.DPBOFLCFKGI.GetDataById(DOIGOCDGIPI);
			int lGBKMADJNPD = 1;
			if (dataById3 != null)
			{
				lGBKMADJNPD = (int)dataById3.LFDNCLDHJIK;
			}
			ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(num, 8) + "/" + MHCKECCEIAH.DCGHMCOFJIE(lGBKMADJNPD, 8);
		}
		else if (DOIGOCDGIPI == LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH)
		{
			DDEFKNEELJK dataById4 = LKPKEOCIFAI.LBNNIDEPGFK.GetDataById(DOIGOCDGIPI);
			int lGBKMADJNPD2 = 1;
			if (dataById4 != null)
			{
				lGBKMADJNPD2 = (int)dataById4.CBEOGLFFEKK;
			}
			ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(num, 8) + "/" + MHCKECCEIAH.DCGHMCOFJIE(lGBKMADJNPD2, 8);
		}
		else if (DOIGOCDGIPI == LKPKEOCIFAI.NOLHIAKOPNH.LBCBCFACACE)
		{
			num = (int)Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ;
			ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(num, 8);
		}
		else
		{
			ALECGJNLLNK.text = MHCKECCEIAH.DCGHMCOFJIE(num, 8);
		}
		bool fHLACNJDNDM = HGCAGABGLKC();
		bool nIIFDJDJMNP = oIJFLKHENML.FJOHFBDLKDH.Count == 3 && oIJFLKHENML.FJOHFBDLKDH[1] > 0;
		if (MHJIIPMGNOD.CMGHOEPFCMF((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB) && ANKHKMGHHOB.KCEEHPEACBD())
		{
			JCKPBICBDPH CS_0024_003C_003E8__locals5 = new JCKPBICBDPH();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.esCount = num;
			MHCKECCEIAH.DCCGIKDBLPO(MNEADCHPGHP.gameObject).onClick = (GameObject o) =>
			{
				ANKHKMGHHOB.MPPHCNHDIFH(CS_0024_003C_003E8__locals5._003C_003E4__this.MNEADCHPGHP.transform, CS_0024_003C_003E8__locals5._003C_003E4__this.DOIGOCDGIPI, CS_0024_003C_003E8__locals5.esCount);
			};
		}
		else
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(MNEADCHPGHP.gameObject, oIJFLKHENML, num, fHLACNJDNDM, nIIFDJDJMNP, 0uL, (KLFICENMIDJ != null && KLFICENMIDJ.Count > 0) ? KLFICENMIDJ.get_Item(0) : null, (KLFICENMIDJ != null && KLFICENMIDJ.Count > 1) ? KLFICENMIDJ.get_Item(1) : null, FGIKNNIFKND: false, IDLJBCFKIDJ: true);
		}
	}

	[CompilerGenerated]
	private void AODEJMDBENI(GameObject PJIBLJBPEAO)
	{
		KJGHBNKDBKN();
	}
}

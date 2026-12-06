using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLFABKDGPCN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum GMHJLFEEDHI
	{
		FurniturePack = 1005,
		Furniture,
		Bauble,
		StoreItem,
		Customwall,
		AsmrItem,
		LobbyRecommend,
		ExclusiveFurniture
	}

	[CompilerGenerated]
	private sealed class OFJNNKKNLOD
	{
		public GLFABKDGPCN _003C_003E4__this;

		public uint toTagId;

		internal bool EPNGEOPCOMF(DFDIFPEGIKI i)
		{
			return i.DLLNHEHNJLO == toTagId;
		}

		public OFJNNKKNLOD()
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

	[CompilerGenerated]
	private sealed class DKOJLAEACHM
	{
		public AMIFOLALMAD data;

		public OFJNNKKNLOD CS_0024_003C_003E8__locals1;

		public DKOJLAEACHM()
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

	[CompilerGenerated]
	private sealed class GMDFMOBJKFL
	{
		public DFDIFPEGIKI item;

		public DKOJLAEACHM CS_0024_003C_003E8__locals2;

		internal void LLFLFHIHOLO()
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)CS_0024_003C_003E8__locals2.data.AKJFLNJEBCF))
			{
				if (!item.CDDJKLOJGNF)
				{
					CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals2.data.IHCHOJFOAAJ);
					return;
				}
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < CS_0024_003C_003E8__locals2.data.MNHAHNPNCGH)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273013L).NHIJNFCHPLL), DKPKAKAEJLO.FGFEBGGJAKA((uint)(CS_0024_003C_003E8__locals2.data.MNHAHNPNCGH - num))));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273017L).NHIJNFCHPLL));
				}
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(CS_0024_003C_003E8__locals2.data.AKJFLNJEBCF)));
			}
		}

		public GMDFMOBJKFL()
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

	[CompilerGenerated]
	private sealed class LBBJLLKEKAA
	{
		public uint tagId;

		internal bool KOOIEDLMHEB(DFDIFPEGIKI i)
		{
			if (i.DLLNHEHNJLO == tagId)
			{
				return i.JMPMDLNJKKJ();
			}
			return false;
		}

		public LBBJLLKEKAA()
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

	[CompilerGenerated]
	private sealed class JBJGEPKNBLD
	{
		public AIGPGMOFHLN lobbyHandmadeData;

		public JBJGEPKNBLD()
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

		internal bool FKIAEBBFOHB(uint a)
		{
			return a == lobbyHandmadeData.MICLJJNHJEA;
		}
	}

	[CompilerGenerated]
	private sealed class ILFBDAENLIM
	{
		public IOFINNGBLAP groupInfo;

		public ILFBDAENLIM()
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

		internal bool PAJNBAEPOPK(IOFINNGBLAP a)
		{
			return a.GCMHBFDIFJP == groupInfo.GCMHBFDIFJP;
		}
	}

	[CompilerGenerated]
	private sealed class MFCLJGOIIIH
	{
		public IOFINNGBLAP groupInfo;

		public MFCLJGOIIIH()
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

		internal bool KBNLILACJLJ(IOFINNGBLAP a)
		{
			return a.GKKGIDAEMFK == groupInfo.GKKGIDAEMFK;
		}
	}

	[CompilerGenerated]
	private sealed class CHCMGDNBKBK
	{
		public uint tagId;

		public CHCMGDNBKBK()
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

		internal bool GIGMGMCMHEJ(DFDIFPEGIKI i)
		{
			if (i.DLLNHEHNJLO == tagId)
			{
				return i.JMPMDLNJKKJ();
			}
			return false;
		}
	}

	private readonly List<int> JJGHNFOBFEM = new List<int> { 801823, 801824, 801825, 801826 };

	private uint HFANBCHLOLL;

	private uint OEJOIBPHBBM;

	private uint FFILGECDGGI;

	private uint FPPAAHBGDIC;

	private uint CPBOLAICCIM;

	private PKPHAFMGFLC KFKMHNDAEIC;

	private bool FEKDNPDCBEM;

	private uint JBLPAHPAFFA;

	private List<DFDIFPEGIKI> POADHNEFHEA = new List<DFDIFPEGIKI>();

	private DFDIFPEGIKI LDACHIEHMGH;

	private OJHLIMPHNPD HMNOHIPINDO;

	private List<NDKCOCJHDIA> NDEAIGKINMO = new List<NDKCOCJHDIA>();

	private List<LDLDDKKCPLH> OHIIDMNGFAJ;

	private int AGEAPAPNHHO;

	private int BNJPIKBEDDF;

	private int IMOKCOLKFMJ;

	private int AAPFONGCPOE;

	private int HMGPJOIKJPD;

	private uint GBJKJCJNKKI;

	private bool NDFLMEDGKKN;

	private List<IOFINNGBLAP> AIJHMFMHFKN = new List<IOFINNGBLAP>();

	private List<IOFINNGBLAP> MIPONJGKFIO = new List<IOFINNGBLAP>();

	private List<LDLDDKKCPLH> NFGMDOOFFON = new List<LDLDDKKCPLH>();

	private List<CLHCJFDJOKG> LLAHIBOPFFI = new List<CLHCJFDJOKG>();

	private bool OFDKENECHJI;

	private bool JDIINKLHLED;

	private List<uint> IPOEBBLGOPP = new List<uint>();

	private LDLDDKKCPLH DJMHCKDJLNG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PMJNMNCODMF;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private Text MCKDIJJNMLD;

	private Text LDIMAGLOLCN;

	private Text MDPHBEDHNFI;

	private Text PKFKHBDEMNG;

	private Text MJMIPKLNPOA;

	private Component ALECGJNLLNK;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Component MAOJDJMHDGC;

	private GFButton IOPAOFBCKEH;

	private Button HGOCLABGNOB;

	private Button FAJHGJIBLCM;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild MLJPFJFFIIA;

	private ScrollListChild EMDFAECEFCL;

	private RectTransform FEAMEJNNALG;

	private ScrollListChild KPFKBPOOFCD;

	private ScrollListChild EIOLKJPFNDD;

	private ScrollListChild CAGOOGALKNF;

	private SuperGridScrollerController JCMJAGCJNMC;

	private SuperGridScrollerController LNPIJLFEICP;

	private RectTransform NDMNNPLNCFO;

	private RectTransform MPIKLIPMCIC;

	private RectTransform PNBMKBMCKGC;

	private RectTransform HGAPPMNONNG;

	private RectTransform INBCAKFDNHC;

	private RectTransform EPMPLPGCNAN;

	private Animator KNLOEPNJDIK;

	private RectTransform FGPPPHHFMNE;

	private SuperGridScrollerController KLEDPHOGPJB;

	private RectTransform HHLPNJJLHIL;

	private GFButton GNNAAIDPEDB;

	private RectTransform OFDBLBPIFGG;

	private Animator OLNEBADPMAJ;

	private RectTransform EPPMIFBOLLL;

	public int CHPNOENFLAB
	{
		get
		{
			if (CPBOLAICCIM == 1006)
			{
				return AGEAPAPNHHO;
			}
			if (CPBOLAICCIM == 1009)
			{
				return HMGPJOIKJPD;
			}
			return IMOKCOLKFMJ;
		}
		set
		{
			if (CPBOLAICCIM == 1006)
			{
				AGEAPAPNHHO = value;
			}
			else if (CPBOLAICCIM == 1009)
			{
				HMGPJOIKJPD = value;
			}
			else
			{
				IMOKCOLKFMJ = value;
			}
		}
	}

	public int BIGKPIDLALL
	{
		get
		{
			if (CPBOLAICCIM == 1006)
			{
				return BNJPIKBEDDF;
			}
			return AAPFONGCPOE;
		}
		set
		{
			if (CPBOLAICCIM == 1006)
			{
				BNJPIKBEDDF = value;
			}
			else
			{
				AAPFONGCPOE = value;
			}
		}
	}

	private void NOHMLGMPPPA(LDMHPKLMNGJ GDAJDFOHILG)
	{
		LoopGridViewItem loopGridViewItem = LNPIJLFEICP.LKJODPPBHEN(BIGKPIDLALL);
		if (loopGridViewItem != null)
		{
			LDMHPKLMNGJ lDMHPKLMNGJ = loopGridViewItem.DMLAAAJAFLL as LDMHPKLMNGJ;
			lDMHPKLMNGJ?.GHFBIPNAGJM(LHAKAMMMCHM: true);
			if (lDMHPKLMNGJ != null && lDMHPKLMNGJ.DMLAAAJAFLL.LAFAKKGLMGN != 0)
			{
				NHNDJGAFAOK();
			}
		}
		GDAJDFOHILG.GHFBIPNAGJM(LHAKAMMMCHM: false);
		BIGKPIDLALL = GDAJDFOHILG.JFDBEBMJNEE;
		KLEDPHOGPJB.CHMBEHKCGJE(0);
		DCAENPBLMJP(OHIIDMNGFAJ);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH)
		{
			HFANBCHLOLL = lEAPIPKKACH.MICMKHPPDJB;
			OEJOIBPHBBM = lEAPIPKKACH.IALKBGCDBPM;
			FFILGECDGGI = lEAPIPKKACH.NINHHMJAJCI;
			FPPAAHBGDIC = lEAPIPKKACH.AEOFEGLOJEC;
			IMOKCOLKFMJ = (int)lEAPIPKKACH.CHPNOENFLAB;
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			HFANBCHLOLL = 1u;
			OEJOIBPHBBM = (uint)array[0];
			FFILGECDGGI = (uint)array[1];
			AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(OEJOIBPHBBM);
			HFANBCHLOLL = dataById.JABNBEOGMJE;
			IMOKCOLKFMJ = 0;
		}
		else
		{
			HFANBCHLOLL = 1u;
			OEJOIBPHBBM = 0u;
			FFILGECDGGI = 0u;
		}
		HMNOHIPINDO = new OJHLIMPHNPD(INBCAKFDNHC);
		HMNOHIPINDO.FAGHHFMMNLH();
		AGEAPAPNHHO = 0;
		BNJPIKBEDDF = 0;
		AAPFONGCPOE = 0;
		JCMJAGCJNMC.FNDPOPNPFMI = FDMFCALGNNG;
		JCMJAGCJNMC.PLPAJEHLGFB = LLDPJIMGEMN;
		LNPIJLFEICP.FNDPOPNPFMI = GAAMJNBJENC;
		LNPIJLFEICP.PLPAJEHLGFB = IJBBGIKBGPL;
		KLEDPHOGPJB.FNDPOPNPFMI = CGGPLNHNDLE;
		KLEDPHOGPJB.PLPAJEHLGFB = ANBKDGHKONP;
		FGPPPHHFMNE.KJKHOEOBEPE(JLDANEKNAAH: false);
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		UIRedPointWatcher.FNHOIPPPNIL(OFDBLBPIFGG, "Main/Store/WishList");
		BKLNOBHICGJ();
	}

	private void OICBBCENBPF(uint DLLNHEHNJLO, bool KOIOGLNOFPH = false)
	{
		LBBJLLKEKAA CS_0024_003C_003E8__locals5 = new LBBJLLKEKAA();
		CS_0024_003C_003E8__locals5.tagId = DLLNHEHNJLO;
		if (!KOIOGLNOFPH && CPBOLAICCIM == CS_0024_003C_003E8__locals5.tagId)
		{
			return;
		}
		CGJLJEEHEML(CPBOLAICCIM);
		LDACHIEHMGH = POADHNEFHEA.Find((DFDIFPEGIKI i) => i.DLLNHEHNJLO == CS_0024_003C_003E8__locals5.tagId && i.JMPMDLNJKKJ());
		AMIFOLALMAD dataById = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(CS_0024_003C_003E8__locals5.tagId);
		if (dataById == null)
		{
			return;
		}
		CPBOLAICCIM = CS_0024_003C_003E8__locals5.tagId;
		KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
		foreach (DFDIFPEGIKI item in POADHNEFHEA)
		{
			item.KBHKCIHMBBK(JJBLGHEKMCD: false);
		}
		LDACHIEHMGH.KBHKCIHMBBK(JJBLGHEKMCD: true);
		KFKMHNDAEIC = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(dataById.GOEBBCOMNFP[0]);
		HHLPNJJLHIL.KJKHOEOBEPE(Singleton<OILGONAIODM>.Instance.MPCIEECNKCH(KFKMHNDAEIC.IHCHOJFOAAJ));
		OHIIDMNGFAJ = Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(dataById.GOEBBCOMNFP[0]);
		IMEONFPJNNL(ref OHIIDMNGFAJ);
		DKLGEJOOMFE();
		KLEDPHOGPJB.CHMBEHKCGJE(0);
		DCAENPBLMJP(OHIIDMNGFAJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIStoreFurniturePanel, LDACHIEHMGH.BNMGLCDJFAD());
	}

	private void IIELHFIJFLE(List<LDLDDKKCPLH> APOCEFEPLFD)
	{
		NFGMDOOFFON.Clear();
		foreach (LDLDDKKCPLH item in APOCEFEPLFD)
		{
			NFGMDOOFFON.Add(item);
		}
		EPMPLPGCNAN.KJKHOEOBEPE(NFGMDOOFFON.Count <= 0);
		PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: true);
		KLEDPHOGPJB.NDHGHLJMJKB = NFGMDOOFFON.Count;
		KLEDPHOGPJB.CHCCOMGOCDF();
		EPPMIFBOLLL.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	[CompilerGenerated]
	private void IEAFBJCNDPO(object ACCGGGPIHAM)
	{
		FFILGECDGGI = JBLPAHPAFFA;
		OICBBCENBPF(CPBOLAICCIM, KOIOGLNOFPH: true);
		FEKDNPDCBEM = false;
	}

	public void DOAMDAAIHLE(KFEPGIMJBDM DMLAAAJAFLL)
	{
		Debug.Log($"点击物品id = {DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH},当前页面物品数量为{NFGMDOOFFON.Count}");
		List<uint> list = new List<uint>();
		foreach (LDLDDKKCPLH item in NFGMDOOFFON)
		{
			list.Add(item.IHCHOJFOAAJ);
		}
		JECDPFOCMEO.GHNKBIJFPIO gHNKBIJFPIO = new JECDPFOCMEO.GHNKBIJFPIO(DMLAAAJAFLL.MONHIAFDPBF.IHCHOJFOAAJ, list, JECDPFOCMEO.PJAFNBMCKMK.OneFurniture, KFKMHNDAEIC);
		if (MIPONJGKFIO.Count > 1 && BIGKPIDLALL == 0)
		{
			gHNKBIJFPIO.CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(800241);
		}
		else
		{
			int iMJMMNPMIEH = DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			IOFINNGBLAP iOFINNGBLAP = Singleton<ELCLECKEIGP>.Instance.AFBIAIEONAN((uint)iMJMMNPMIEH);
			gHNKBIJFPIO.CDJKJBGIPGF = iOFINNGBLAP.LMDHNAECLDI.EFBNCCHMFCE;
		}
		Singleton<OILGONAIODM>.Instance.KKGDBADGJNM((uint)DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFurnitureBuyPanel, gHNKBIJFPIO);
	}

	private void DKLGEJOOMFE()
	{
		MLJPFJFFIIA.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch ((GMHJLFEEDHI)CPBOLAICCIM)
		{
		case GMHJLFEEDHI.FurniturePack:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: true);
			HMNOHIPINDO.MHEEICBDOEE();
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: false);
			HMNOHIPINDO.GFOBIOMCPEM(OHIIDMNGFAJ, KFKMHNDAEIC);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case GMHJLFEEDHI.Furniture:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: false);
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: true);
			MLJPFJFFIIA.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNPIJLFEICP.KJKHOEOBEPE(JLDANEKNAAH: true);
			MPIKLIPMCIC.KJKHOEOBEPE(JLDANEKNAAH: false);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			GLEOADFGCPM();
			break;
		case GMHJLFEEDHI.Bauble:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: false);
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: true);
			MLJPFJFFIIA.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNPIJLFEICP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPIKLIPMCIC.KJKHOEOBEPE(JLDANEKNAAH: false);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			GLFPCGPOCOO();
			break;
		case GMHJLFEEDHI.StoreItem:
		case GMHJLFEEDHI.AsmrItem:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: false);
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: false);
			MLJPFJFFIIA.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNPIJLFEICP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPIKLIPMCIC.KJKHOEOBEPE(JLDANEKNAAH: true);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case GMHJLFEEDHI.Customwall:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: false);
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: true);
			MLJPFJFFIIA.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNPIJLFEICP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPIKLIPMCIC.KJKHOEOBEPE(JLDANEKNAAH: false);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			IGANAKGJLOP();
			break;
		case GMHJLFEEDHI.LobbyRecommend:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: true);
			HMNOHIPINDO.MHEEICBDOEE();
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: false);
			HMNOHIPINDO.IMHJODKLEHK(OHIIDMNGFAJ, KFKMHNDAEIC);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case GMHJLFEEDHI.ExclusiveFurniture:
			HMNOHIPINDO.AGHHMENBCAK(IDJOLHPECMD: false);
			HGAPPMNONNG.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: false);
			MLJPFJFFIIA.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNPIJLFEICP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPIKLIPMCIC.KJKHOEOBEPE(JLDANEKNAAH: false);
			PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	private void LLDPJIMGEMN(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (CPBOLAICCIM == 1006)
		{
			IOFINNGBLAP iOFINNGBLAP = AIJHMFMHFKN.get_Item(JFDBEBMJNEE);
			FDMOKKIIIOE obj = OIAPNLFMIFI.DMLAAAJAFLL as FDMOKKIIIOE;
			obj.PKBKGFGNFBL(iOFINNGBLAP, COCLHAOEPHJ, JFDBEBMJNEE);
			obj.GHFBIPNAGJM(JFDBEBMJNEE != CHPNOENFLAB);
			obj.CFKFBFGBCJP(string.Format("{0}/{1}", "FurnitureStoreRoot/Outfit", iOFINNGBLAP.CJNMMFEDMHE));
		}
		else if (CPBOLAICCIM == 1009)
		{
			uint num = IPOEBBLGOPP.get_Item(JFDBEBMJNEE);
			FDMOKKIIIOE fDMOKKIIIOE = OIAPNLFMIFI.DMLAAAJAFLL as FDMOKKIIIOE;
			fDMOKKIIIOE.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(JJGHNFOBFEM.get_Item((int)num)), COCLHAOEPHJ, JFDBEBMJNEE);
			fDMOKKIIIOE.GHFBIPNAGJM(JFDBEBMJNEE != CHPNOENFLAB);
			if (JFDBEBMJNEE == 0)
			{
				fDMOKKIIIOE.CFKFBFGBCJP("FurnitureStoreRoot/Customwall");
			}
			else
			{
				fDMOKKIIIOE.CFKFBFGBCJP(string.Format("{0}/{1}", "FurnitureStoreRoot/Customwall", num));
			}
		}
		else if (CPBOLAICCIM == 1007)
		{
			string dMLAAAJAFLL;
			if (OFDKENECHJI && JDIINKLHLED)
			{
				dMLAAAJAFLL = ((JFDBEBMJNEE != 0) ? HOMJKCMHFCE.OEFJKLGKDEC(800230) : HOMJKCMHFCE.OEFJKLGKDEC(800229));
			}
			else
			{
				dMLAAAJAFLL = ((!OFDKENECHJI) ? HOMJKCMHFCE.OEFJKLGKDEC(800230) : HOMJKCMHFCE.OEFJKLGKDEC(800229));
			}
			FDMOKKIIIOE obj2 = OIAPNLFMIFI.DMLAAAJAFLL as FDMOKKIIIOE;
			obj2.PKBKGFGNFBL(dMLAAAJAFLL, COCLHAOEPHJ, JFDBEBMJNEE);
			obj2.GHFBIPNAGJM(JFDBEBMJNEE != CHPNOENFLAB);
		}
	}

	private void BNFAIJCDGEK()
	{
		_ = KFKMHNDAEIC;
	}

	private void FDMFCALGNNG(LoopGridViewItem BPNAMLNEDMJ)
	{
		FDMOKKIIIOE iMBDBDFDNLH = new FDMOKKIIIOE(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void POHMCJOBCEN(PKPHAFMGFLC KNPPFIOIELF)
	{
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(KNPPFIOIELF.FGOJAPFIHAG);
	}

	private void IGANAKGJLOP()
	{
		IPOEBBLGOPP.Clear();
		IPOEBBLGOPP.Add(0u);
		foreach (LDLDDKKCPLH item in OHIIDMNGFAJ)
		{
			JBJGEPKNBLD CS_0024_003C_003E8__locals3 = new JBJGEPKNBLD();
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			CS_0024_003C_003E8__locals3.lobbyHandmadeData = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(dataById.HGPIFEECAEE);
			if (!IPOEBBLGOPP.Exists((uint a) => a == CS_0024_003C_003E8__locals3.lobbyHandmadeData.MICLJJNHJEA))
			{
				IPOEBBLGOPP.Add(CS_0024_003C_003E8__locals3.lobbyHandmadeData.MICLJJNHJEA);
			}
		}
		IPOEBBLGOPP.Sort();
		JCMJAGCJNMC.NDHGHLJMJKB = IPOEBBLGOPP.Count;
		JCMJAGCJNMC.FFBODONHIOJ();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		HMNOHIPINDO?.CADMIGPKNIM();
	}

	[CompilerGenerated]
	private void FFPDAGIAEPB(object BPHHALPPCME)
	{
		if (KFKMHNDAEIC != null)
		{
			DHCNKIKDGHN(KFKMHNDAEIC, AOLPHBJAMHO: false);
		}
	}

	private void JBGFNIKMEJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPHHALPPCME) =>
		{
			if (KFKMHNDAEIC != null)
			{
				DHCNKIKDGHN(KFKMHNDAEIC, AOLPHBJAMHO: false);
			}
		});
	}

	private void CGJLJEEHEML(uint DLLNHEHNJLO)
	{
		switch (DLLNHEHNJLO)
		{
		case 1006u:
			foreach (LDLDDKKCPLH item in OHIIDMNGFAJ)
			{
				Singleton<OILGONAIODM>.Instance.KKGDBADGJNM((uint)item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			}
			break;
		case 1005u:
			foreach (LDLDDKKCPLH item2 in OHIIDMNGFAJ)
			{
				CICEIHNEBKK cICEIHNEBKK = Singleton<ELCLECKEIGP>.Instance.PMCFBPINLCN(item2.NDNLKANMBJF().BJHIGAPDGBP);
				if (cICEIHNEBKK != null)
				{
					Singleton<OILGONAIODM>.Instance.EJBHNBPFOFN(cICEIHNEBKK.EJAINCBCOHJ);
				}
				else
				{
					Singleton<OILGONAIODM>.Instance.MMBCFMKAKAH(item2.NDNLKANMBJF().BJHIGAPDGBP);
				}
			}
			break;
		case 1009u:
			foreach (LDLDDKKCPLH item3 in OHIIDMNGFAJ)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item3.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
				Singleton<OILGONAIODM>.Instance.ANGLGHAECBN((uint)oIJFLKHENML.FJOHFBDLKDH[0]);
			}
			break;
		case 1007u:
			foreach (LDLDDKKCPLH item4 in OHIIDMNGFAJ)
			{
				JNOAAKJPKJL jNOAAKJPKJL = Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)item4.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
				Singleton<OILGONAIODM>.Instance.IMKPKDJFHKB(jNOAAKJPKJL.GCOIMLPPGIH);
			}
			break;
		case 0u:
			return;
		}
		if (DLLNHEHNJLO != 1012)
		{
			return;
		}
		foreach (LDLDDKKCPLH item5 in OHIIDMNGFAJ)
		{
			Singleton<OILGONAIODM>.Instance.KKGDBADGJNM((uint)item5.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		}
	}

	private void NHNDJGAFAOK()
	{
		if (CPBOLAICCIM != 1006)
		{
			return;
		}
		foreach (LDLDDKKCPLH item in NFGMDOOFFON)
		{
			Singleton<OILGONAIODM>.Instance.KKGDBADGJNM((uint)item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		}
	}

	private void DBOKPMKODDA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KFKMHNDAEIC != null)
		{
			DHCNKIKDGHN(KFKMHNDAEIC);
		}
	}

	private void MFEGALAEBFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MJNHLHOIFMD != null)
		{
			BNFAIJCDGEK();
		}
	}

	private void ALMGDGODGJN(List<LDLDDKKCPLH> APOCEFEPLFD, bool AOLPHBJAMHO = true)
	{
		int num = 0;
		for (int i = 0; i < APOCEFEPLFD.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH = APOCEFEPLFD.get_Item(i);
			if (lDLDDKKCPLH.AOJLKMGGJCD())
			{
				CLHCJFDJOKG cLHCJFDJOKG;
				if (LLAHIBOPFFI.Count <= num)
				{
					cLHCJFDJOKG = new CLHCJFDJOKG(FEAMEJNNALG);
					LLAHIBOPFFI.Add(cLHCJFDJOKG);
				}
				else
				{
					cLHCJFDJOKG = LLAHIBOPFFI.get_Item(num);
				}
				cLHCJFDJOKG.AGHHMENBCAK(IDJOLHPECMD: true);
				cLHCJFDJOKG.PKBKGFGNFBL(lDLDDKKCPLH);
				cLHCJFDJOKG.IONGEMLGIAF(CPBOLAICCIM, LDACHIEHMGH.CDDJKLOJGNF);
				num++;
			}
		}
	}

	private void AOFAAMLNKPD()
	{
		OFJNNKKNLOD CS_0024_003C_003E8__locals20 = new OFJNNKKNLOD();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		HGMMDLKIBHD dataById = LKPKEOCIFAI.ELPMJIAEALO.GetDataById(HFANBCHLOLL);
		if (dataById == null)
		{
			return;
		}
		List<AMIFOLALMAD> list = new List<AMIFOLALMAD>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (HOMJKCMHFCE.LCKCNCHCODK(dataById.BJHIGAPDGBP[i], HOMJKCMHFCE.AMIMOHLAOML.ShopSideTag))
			{
				list.Add(dataById2);
			}
		}
		list.Sort((AMIFOLALMAD a, AMIFOLALMAD b) => a.HDLBLNMJEIF.CompareTo(b.HDLBLNMJEIF));
		using (List<AMIFOLALMAD>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DKOJLAEACHM dKOJLAEACHM = new DKOJLAEACHM();
				dKOJLAEACHM.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals20;
				dKOJLAEACHM.data = enumerator.Current;
				GMDFMOBJKFL CS_0024_003C_003E8__locals19 = new GMDFMOBJKFL();
				CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2 = dKOJLAEACHM;
				CS_0024_003C_003E8__locals19.item = new DFDIFPEGIKI(NDMNNPLNCFO);
				CS_0024_003C_003E8__locals19.item.PKBKGFGNFBL(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.data, () =>
				{
					if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.data.AKJFLNJEBCF))
					{
						if (!CS_0024_003C_003E8__locals19.item.CDDJKLOJGNF)
						{
							CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OICBBCENBPF(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.data.IHCHOJFOAAJ);
						}
						else
						{
							long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
							if (num < CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.data.MNHAHNPNCGH)
							{
								PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273013L).NHIJNFCHPLL), DKPKAKAEJLO.FGFEBGGJAKA((uint)(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.data.MNHAHNPNCGH - num))));
							}
							else
							{
								PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273017L).NHIJNFCHPLL));
							}
						}
					}
					else
					{
						PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals2.data.AKJFLNJEBCF)));
					}
				});
				POADHNEFHEA.Add(CS_0024_003C_003E8__locals19.item);
			}
		}
		if (OEJOIBPHBBM != 0)
		{
			CS_0024_003C_003E8__locals20.toTagId = OEJOIBPHBBM;
			OEJOIBPHBBM = 0u;
		}
		else
		{
			CS_0024_003C_003E8__locals20.toTagId = list.get_Item(0).IHCHOJFOAAJ;
		}
		DFDIFPEGIKI dFDIFPEGIKI = POADHNEFHEA.Find((DFDIFPEGIKI dFDIFPEGIKI3) => dFDIFPEGIKI3.DLLNHEHNJLO == CS_0024_003C_003E8__locals20.toTagId);
		if (dFDIFPEGIKI != null && dFDIFPEGIKI.CDDJKLOJGNF)
		{
			DFDIFPEGIKI dFDIFPEGIKI2 = POADHNEFHEA.Find((DFDIFPEGIKI dFDIFPEGIKI3) => !dFDIFPEGIKI3.CDDJKLOJGNF);
			if (dFDIFPEGIKI2 != null)
			{
				CS_0024_003C_003E8__locals20.toTagId = dFDIFPEGIKI2.DLLNHEHNJLO;
			}
		}
		GBJKJCJNKKI = CS_0024_003C_003E8__locals20.toTagId;
	}

	public GLFABKDGPCN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CJOOFPOCMDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MJNHLHOIFMD != null)
		{
			GOPHIEEKEKN();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (OHIIDMNGFAJ != null)
		{
			DCAENPBLMJP(OHIIDMNGFAJ);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void ODBFJKCAEBD(List<LDLDDKKCPLH> OJGIGMPHAON, ref List<LDLDDKKCPLH> FLHCPLICFJD)
	{
		foreach (LDLDDKKCPLH item in OJGIGMPHAON)
		{
			int iMJMMNPMIEH = item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			IOFINNGBLAP iOFINNGBLAP = Singleton<ELCLECKEIGP>.Instance.AFBIAIEONAN((uint)iMJMMNPMIEH);
			uint num = AIJHMFMHFKN.get_Item(CHPNOENFLAB).GCMHBFDIFJP;
			if (BIGKPIDLALL == 0)
			{
				if (iOFINNGBLAP.GCMHBFDIFJP == num)
				{
					FLHCPLICFJD.Add(item);
				}
				continue;
			}
			uint num2 = MIPONJGKFIO.get_Item(BIGKPIDLALL).GKKGIDAEMFK;
			if (iOFINNGBLAP.GCMHBFDIFJP == num && iOFINNGBLAP.GKKGIDAEMFK == num2)
			{
				FLHCPLICFJD.Add(item);
			}
		}
	}

	private void JHMJLNJILNN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DJMHCKDJLNG = DKMPBDOFJNA.NGKDJOAJPGD as LDLDDKKCPLH;
		foreach (CLHCJFDJOKG item in LLAHIBOPFFI)
		{
			if (item.IIOABMACGMK.gameObject.activeInHierarchy)
			{
				item.Update();
			}
		}
	}

	private void CAHJGFAJPKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (NDKCOCJHDIA item in NDEAIGKINMO)
		{
			item.CAHJGFAJPKN();
		}
	}

	private void GOPHIEEKEKN()
	{
		if (POADHNEFHEA.Count > 0)
		{
			CHCMGDNBKBK CS_0024_003C_003E8__locals4 = new CHCMGDNBKBK();
			CS_0024_003C_003E8__locals4.tagId = 12u;
			if (POADHNEFHEA.Find((DFDIFPEGIKI i) => i.DLLNHEHNJLO == CS_0024_003C_003E8__locals4.tagId && i.JMPMDLNJKKJ()) == null)
			{
				CS_0024_003C_003E8__locals4.tagId = POADHNEFHEA.get_Item(0).DLLNHEHNJLO;
			}
			OICBBCENBPF(CS_0024_003C_003E8__locals4.tagId);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NBJDJKLPMFJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.NGKDJOAJPGD)
		{
			OLNEBADPMAJ.SetTrigger("Add");
		}
	}

	private void GLEOADFGCPM()
	{
		AIJHMFMHFKN.Clear();
		foreach (LDLDDKKCPLH item in OHIIDMNGFAJ)
		{
			ILFBDAENLIM CS_0024_003C_003E8__locals4 = new ILFBDAENLIM();
			int iMJMMNPMIEH = item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			CS_0024_003C_003E8__locals4.groupInfo = Singleton<ELCLECKEIGP>.Instance.AFBIAIEONAN((uint)iMJMMNPMIEH);
			if (CS_0024_003C_003E8__locals4.groupInfo == null)
			{
				Debug.LogError($"商品配置错误，检查商品id：{item.IHCHOJFOAAJ}，itemId = {iMJMMNPMIEH}");
			}
			else if (!AIJHMFMHFKN.Exists((IOFINNGBLAP a) => a.GCMHBFDIFJP == CS_0024_003C_003E8__locals4.groupInfo.GCMHBFDIFJP))
			{
				AIJHMFMHFKN.Add(CS_0024_003C_003E8__locals4.groupInfo);
			}
		}
		AIJHMFMHFKN.Sort((IOFINNGBLAP a, IOFINNGBLAP b) => a.GCMHBFDIFJP.CompareTo(b.GCMHBFDIFJP));
		JCMJAGCJNMC.NDHGHLJMJKB = AIJHMFMHFKN.Count;
		JCMJAGCJNMC.FFBODONHIOJ();
		KAAFDAODCBD();
	}

	public void DHCNKIKDGHN(PKPHAFMGFLC KNPPFIOIELF, bool AOLPHBJAMHO = true)
	{
	}

	private void DCAENPBLMJP(List<LDLDDKKCPLH> APOCEFEPLFD, int JFDBEBMJNEE = 0)
	{
		foreach (CLHCJFDJOKG item in LLAHIBOPFFI)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		POHMCJOBCEN(KFKMHNDAEIC);
		EPPMIFBOLLL.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch ((GMHJLFEEDHI)CPBOLAICCIM)
		{
		case GMHJLFEEDHI.FurniturePack:
			HMNOHIPINDO.COIGBCHDPAP(HMNOHIPINDO.KIJGLGBEKEI);
			break;
		case GMHJLFEEDHI.Furniture:
			GLEHKPABCDG(APOCEFEPLFD);
			break;
		case GMHJLFEEDHI.Bauble:
			HDCEBLOMHLL(APOCEFEPLFD);
			break;
		case GMHJLFEEDHI.StoreItem:
		case GMHJLFEEDHI.AsmrItem:
			ALMGDGODGJN(APOCEFEPLFD);
			break;
		case GMHJLFEEDHI.Customwall:
			FCIIKJOJLPF(APOCEFEPLFD);
			break;
		case GMHJLFEEDHI.LobbyRecommend:
			HMNOHIPINDO.JKPBMCLDIFP(HMNOHIPINDO.DLACMGAICMO);
			break;
		case GMHJLFEEDHI.ExclusiveFurniture:
			IIELHFIJFLE(APOCEFEPLFD);
			break;
		}
	}

	private void COCLHAOEPHJ(FDMOKKIIIOE OHMLDNOMLHJ)
	{
		KCJDCPCKNFE();
		LoopGridViewItem loopGridViewItem = JCMJAGCJNMC.LKJODPPBHEN(CHPNOENFLAB);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as FDMOKKIIIOE)?.GHFBIPNAGJM(LHAKAMMMCHM: true);
		}
		OHMLDNOMLHJ.GHFBIPNAGJM(LHAKAMMMCHM: false);
		CHPNOENFLAB = OHMLDNOMLHJ.JFDBEBMJNEE;
		KLEDPHOGPJB.CHMBEHKCGJE(0);
		if (CPBOLAICCIM == 1006)
		{
			BIGKPIDLALL = 0;
			KAAFDAODCBD();
			DCAENPBLMJP(OHIIDMNGFAJ);
		}
		else if (CPBOLAICCIM == 1007)
		{
			DCAENPBLMJP(OHIIDMNGFAJ);
		}
		else if (CPBOLAICCIM == 1009)
		{
			DCAENPBLMJP(OHIIDMNGFAJ);
		}
	}

	private void IJMOKFKIFMJ(KFEPGIMJBDM DMLAAAJAFLL)
	{
		Debug.Log($"点击物品id = {DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH}");
		List<uint> list = new List<uint>();
		foreach (LDLDDKKCPLH item in NFGMDOOFFON)
		{
			list.Add(item.IHCHOJFOAAJ);
		}
		JECDPFOCMEO.GHNKBIJFPIO gHNKBIJFPIO = new JECDPFOCMEO.GHNKBIJFPIO(DMLAAAJAFLL.MONHIAFDPBF.IHCHOJFOAAJ, list, JECDPFOCMEO.PJAFNBMCKMK.ExclusiveFurniture, KFKMHNDAEIC);
		gHNKBIJFPIO.CDJKJBGIPGF = LDACHIEHMGH.JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFurnitureBuyPanel, gHNKBIJFPIO);
		Singleton<OILGONAIODM>.Instance.KKGDBADGJNM((uint)DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
	}

	private void GLEHKPABCDG(List<LDLDDKKCPLH> APOCEFEPLFD)
	{
		NFGMDOOFFON.Clear();
		PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ODBFJKCAEBD(APOCEFEPLFD, ref NFGMDOOFFON);
		if (NFGMDOOFFON.Count <= 0)
		{
			EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: true);
		KLEDPHOGPJB.NDHGHLJMJKB = NFGMDOOFFON.Count;
		KLEDPHOGPJB.CHCCOMGOCDF();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!NDFLMEDGKKN)
		{
			NDFLMEDGKKN = true;
			OICBBCENBPF(GBJKJCJNKKI);
		}
	}

	private void CGGPLNHNDLE(LoopGridViewItem BPNAMLNEDMJ)
	{
		KFEPGIMJBDM iMBDBDFDNLH = new KFEPGIMJBDM(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void KAAFDAODCBD()
	{
		MIPONJGKFIO.Clear();
		foreach (LDLDDKKCPLH item in OHIIDMNGFAJ)
		{
			MFCLJGOIIIH CS_0024_003C_003E8__locals4 = new MFCLJGOIIIH();
			int iMJMMNPMIEH = item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			CS_0024_003C_003E8__locals4.groupInfo = Singleton<ELCLECKEIGP>.Instance.AFBIAIEONAN((uint)iMJMMNPMIEH);
			if (CS_0024_003C_003E8__locals4.groupInfo.GCMHBFDIFJP == AIJHMFMHFKN.get_Item(CHPNOENFLAB).GCMHBFDIFJP && !MIPONJGKFIO.Exists((IOFINNGBLAP a) => a.GKKGIDAEMFK == CS_0024_003C_003E8__locals4.groupInfo.GKKGIDAEMFK))
			{
				MIPONJGKFIO.Add(CS_0024_003C_003E8__locals4.groupInfo);
			}
		}
		MIPONJGKFIO.Sort((IOFINNGBLAP a, IOFINNGBLAP b) => a.GKKGIDAEMFK.CompareTo(b.GKKGIDAEMFK));
		if (MIPONJGKFIO.Count > 1)
		{
			IOFINNGBLAP iOFINNGBLAP = new IOFINNGBLAP();
			iOFINNGBLAP.LAFAKKGLMGN = 0u;
			iOFINNGBLAP.DLCFPCGIAJA = "LobbyFurniture_Sketch_All";
			iOFINNGBLAP.GCMHBFDIFJP = AIJHMFMHFKN.get_Item(CHPNOENFLAB).GCMHBFDIFJP;
			MIPONJGKFIO.Insert(0, iOFINNGBLAP);
		}
		LNPIJLFEICP.NDHGHLJMJKB = MIPONJGKFIO.Count;
		LNPIJLFEICP.FFBODONHIOJ();
	}

	private void AKMCLAHAGMC(KFEPGIMJBDM DMLAAAJAFLL)
	{
		Debug.Log($"点击物品id = {DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH}");
		List<uint> list = new List<uint>();
		foreach (LDLDDKKCPLH item in NFGMDOOFFON)
		{
			list.Add(item.IHCHOJFOAAJ);
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		Singleton<OILGONAIODM>.Instance.ANGLGHAECBN((uint)oIJFLKHENML.FJOHFBDLKDH[0]);
		JECDPFOCMEO.GHNKBIJFPIO gHNKBIJFPIO = new JECDPFOCMEO.GHNKBIJFPIO(DMLAAAJAFLL.MONHIAFDPBF.IHCHOJFOAAJ, list, JECDPFOCMEO.PJAFNBMCKMK.Customwall, KFKMHNDAEIC);
		gHNKBIJFPIO.CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(JJGHNFOBFEM.get_Item(CHPNOENFLAB));
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFurnitureBuyPanel, gHNKBIJFPIO);
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GNNAAIDPEDB).onClick = (GameObject go) =>
		{
			PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB = new PMFKKOLKOEO.LEAPIPKKACH
			{
				GDKHONMJFKM = DKFHFGLLLFP.WishList,
				IALKBGCDBPM = 18u
			};
			Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_WishList, lCHDHKPOFMB);
		};
		MLMKNPCIAIB(1381u, CJOOFPOCMDN);
		MLMKNPCIAIB(1601u, MFEGALAEBFD);
		MLMKNPCIAIB(1805u, CDLKNDOACBC);
		MLMKNPCIAIB(1383u, CAHJGFAJPKN);
		MLMKNPCIAIB(130004u, DBOKPMKODDA);
		MLMKNPCIAIB(1136u, JBGFNIKMEJL);
		MLMKNPCIAIB(130006u, FFBCKNGBBDP);
		MLMKNPCIAIB(130007u, NBJDJKLPMFJ);
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivityEnd, LKGAFLNJHPK);
		MLMKNPCIAIB(130009u, JHMJLNJILNN);
	}

	public void LOKFDJOPNJE(KFEPGIMJBDM DMLAAAJAFLL)
	{
		Debug.Log($"点击物品id = {DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH}");
		List<uint> list = new List<uint>();
		foreach (LDLDDKKCPLH item in OHIIDMNGFAJ)
		{
			int iMJMMNPMIEH = item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			JNOAAKJPKJL jNOAAKJPKJL = Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)iMJMMNPMIEH);
			if (OFDKENECHJI && JDIINKLHLED)
			{
				if (jNOAAKJPKJL != null && jNOAAKJPKJL.JDCOBDCNKLP.PAPJDGEPNMB - 1 == CHPNOENFLAB)
				{
					list.Add(item.IHCHOJFOAAJ);
				}
			}
			else if (jNOAAKJPKJL != null)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		JECDPFOCMEO.GHNKBIJFPIO gHNKBIJFPIO = new JECDPFOCMEO.GHNKBIJFPIO(DMLAAAJAFLL.MONHIAFDPBF.IHCHOJFOAAJ, list, JECDPFOCMEO.PJAFNBMCKMK.OneBauble, KFKMHNDAEIC);
		if (OFDKENECHJI && JDIINKLHLED)
		{
			if (CHPNOENFLAB == 0)
			{
				gHNKBIJFPIO.CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(800229);
			}
			else
			{
				gHNKBIJFPIO.CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(800230);
			}
		}
		else if (OFDKENECHJI)
		{
			gHNKBIJFPIO.CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(800229);
		}
		else if (JDIINKLHLED)
		{
			gHNKBIJFPIO.CDJKJBGIPGF = HOMJKCMHFCE.OEFJKLGKDEC(800230);
		}
		JNOAAKJPKJL jNOAAKJPKJL2 = Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)DMLAAAJAFLL.MONHIAFDPBF.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		Singleton<OILGONAIODM>.Instance.IMKPKDJFHKB(jNOAAKJPKJL2.GCOIMLPPGIH);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFurnitureBuyPanel, gHNKBIJFPIO);
	}

	private void GAAMJNBJENC(LoopGridViewItem BPNAMLNEDMJ)
	{
		LDMHPKLMNGJ iMBDBDFDNLH = new LDMHPKLMNGJ(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void FFBCKNGBBDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!FEKDNPDCBEM)
		{
			FEKDNPDCBEM = true;
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(106314), (object ACCGGGPIHAM) =>
			{
				FFILGECDGGI = JBLPAHPAFFA;
				OICBBCENBPF(CPBOLAICCIM, KOIOGLNOFPH: true);
				FEKDNPDCBEM = false;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	private void IMEONFPJNNL(ref List<LDLDDKKCPLH> APOCEFEPLFD)
	{
		APOCEFEPLFD.RemoveAll((LDLDDKKCPLH item) => !item.NHNONCOPGKP);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		MAOJDJMHDGC = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_ImgDeco");
		IOPAOFBCKEH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Discount");
		HGOCLABGNOB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Btn_Buy");
		FAJHGJIBLCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Btn_Activity");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MLJPFJFFIIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mScrollListChild_Content_2");
		KPFKBPOOFCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_3");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		JCMJAGCJNMC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTabList");
		LNPIJLFEICP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTypeList");
		NDMNNPLNCFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftTabContent");
		MPIKLIPMCIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComBuy");
		PNBMKBMCKGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFurnitureSkin");
		HGAPPMNONNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComBuy_1");
		INBCAKFDNHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFurnitureSuite");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FGPPPHHFMNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Screen");
		KLEDPHOGPJB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpFurnitureSkin");
		HHLPNJJLHIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishListEntrance");
		GNNAAIDPEDB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WishListEntrance");
		OFDBLBPIFGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishListRedPoint");
		OLNEBADPMAJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_WishListEntrance");
		EPPMIFBOLLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrFurniture");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AOFAAMLNKPD();
	}

	private void CDLKNDOACBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (CLHCJFDJOKG item in LLAHIBOPFFI)
		{
			if (item.IIOABMACGMK.gameObject.activeInHierarchy)
			{
				item.Update();
			}
		}
		if (CPBOLAICCIM != 1010 || DJMHCKDJLNG == null)
		{
			return;
		}
		IFDEINKBFDD iFDEINKBFDD = Singleton<COGHNFFEMCF>.Instance.GJJIIPPEIFO(DJMHCKDJLNG.IHCHOJFOAAJ);
		string fCMKJABEDAA = "";
		if (iFDEINKBFDD != null)
		{
			string text = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iFDEINKBFDD.KOPEKKOAHAD).NKJEENJHGMG.EFBNCCHMFCE;
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(900622, text);
		}
		if (Singleton<COGHNFFEMCF>.Instance.KBEPLPLPNDL(DJMHCKDJLNG.IHCHOJFOAAJ) && (!LobbyHelper.CPNLJKGNMAK() || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != 102))
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object d) =>
			{
				if (LobbyHelper.CPNLJKGNMAK() && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != 102)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(102u, FHLHNHNONFG: true);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF(102u);
				}
			});
		}
		DJMHCKDJLNG = null;
	}

	private void FCIIKJOJLPF(List<LDLDDKKCPLH> APOCEFEPLFD)
	{
		NFGMDOOFFON.Clear();
		foreach (LDLDDKKCPLH item in APOCEFEPLFD)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			AIGPGMOFHLN dataById2 = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(dataById.HGPIFEECAEE);
			if (CHPNOENFLAB == 0)
			{
				NFGMDOOFFON.Add(item);
				continue;
			}
			uint num = IPOEBBLGOPP.get_Item(CHPNOENFLAB);
			if (dataById2.MICLJJNHJEA == num)
			{
				NFGMDOOFFON.Add(item);
			}
		}
		EPMPLPGCNAN.KJKHOEOBEPE(NFGMDOOFFON.Count <= 0);
		PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: true);
		KLEDPHOGPJB.NDHGHLJMJKB = NFGMDOOFFON.Count;
		KLEDPHOGPJB.CHCCOMGOCDF();
	}

	private void IJBBGIKBGPL(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		IOFINNGBLAP dMLAAAJAFLL = MIPONJGKFIO.get_Item(JFDBEBMJNEE);
		LDMHPKLMNGJ obj = OIAPNLFMIFI.DMLAAAJAFLL as LDMHPKLMNGJ;
		obj.PKBKGFGNFBL(dMLAAAJAFLL, NOHMLGMPPPA, JFDBEBMJNEE);
		obj.GHFBIPNAGJM(JFDBEBMJNEE != BIGKPIDLALL);
	}

	private void GLFPCGPOCOO()
	{
		OFDKENECHJI = false;
		JDIINKLHLED = false;
		foreach (LDLDDKKCPLH item in OHIIDMNGFAJ)
		{
			int iMJMMNPMIEH = item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			JNOAAKJPKJL jNOAAKJPKJL = Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)iMJMMNPMIEH);
			if (jNOAAKJPKJL != null && jNOAAKJPKJL.JDCOBDCNKLP.PAPJDGEPNMB == 1)
			{
				OFDKENECHJI = true;
			}
			else if (jNOAAKJPKJL != null && jNOAAKJPKJL.JDCOBDCNKLP.PAPJDGEPNMB == 2)
			{
				JDIINKLHLED = true;
			}
		}
		if (OFDKENECHJI && JDIINKLHLED)
		{
			JCMJAGCJNMC.NDHGHLJMJKB = 2;
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			JCMJAGCJNMC.NDHGHLJMJKB = 1;
			JCMJAGCJNMC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		JCMJAGCJNMC.OOBMAFNFHCM();
		DCAENPBLMJP(OHIIDMNGFAJ);
	}

	private void KCJDCPCKNFE()
	{
		if (CPBOLAICCIM == 1006)
		{
			foreach (LDLDDKKCPLH item in NFGMDOOFFON)
			{
				Singleton<OILGONAIODM>.Instance.KKGDBADGJNM((uint)item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			}
			return;
		}
		if (CPBOLAICCIM == 1007)
		{
			foreach (LDLDDKKCPLH item2 in NFGMDOOFFON)
			{
				JNOAAKJPKJL jNOAAKJPKJL = Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)item2.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
				Singleton<OILGONAIODM>.Instance.IMKPKDJFHKB(jNOAAKJPKJL.GCOIMLPPGIH);
			}
			return;
		}
		if (CPBOLAICCIM != 1009 || CHPNOENFLAB == 0)
		{
			return;
		}
		foreach (LDLDDKKCPLH item3 in NFGMDOOFFON)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item3.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			Singleton<OILGONAIODM>.Instance.ANGLGHAECBN((uint)oIJFLKHENML.FJOHFBDLKDH[0]);
		}
	}

	[CompilerGenerated]
	private void PBIADBLEFEG(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HDCEBLOMHLL(List<LDLDDKKCPLH> APOCEFEPLFD)
	{
		NFGMDOOFFON.Clear();
		foreach (LDLDDKKCPLH item in APOCEFEPLFD)
		{
			int iMJMMNPMIEH = item.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			JNOAAKJPKJL jNOAAKJPKJL = Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)iMJMMNPMIEH);
			if (OFDKENECHJI && JDIINKLHLED)
			{
				if (jNOAAKJPKJL != null && jNOAAKJPKJL.JDCOBDCNKLP.PAPJDGEPNMB - 1 == CHPNOENFLAB)
				{
					NFGMDOOFFON.Add(item);
				}
			}
			else if (jNOAAKJPKJL != null)
			{
				NFGMDOOFFON.Add(item);
			}
		}
		EPMPLPGCNAN.KJKHOEOBEPE(NFGMDOOFFON.Count <= 0);
		PNBMKBMCKGC.KJKHOEOBEPE(JLDANEKNAAH: true);
		KLEDPHOGPJB.NDHGHLJMJKB = NFGMDOOFFON.Count;
		KLEDPHOGPJB.CHCCOMGOCDF();
	}

	private void LKGAFLNJHPK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == 0)
		{
			return;
		}
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(FPPAAHBGDIC);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.FOPMADAGIDE.Count; i++)
		{
			if (num == dataById.FOPMADAGIDE[i])
			{
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
				break;
			}
		}
	}

	private void ANBKDGHKONP(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		LDLDDKKCPLH lDLDDKKCPLH = NFGMDOOFFON.get_Item(JFDBEBMJNEE);
		KFEPGIMJBDM kFEPGIMJBDM = OIAPNLFMIFI.DMLAAAJAFLL as KFEPGIMJBDM;
		if (CPBOLAICCIM == 1006)
		{
			kFEPGIMJBDM.PKBKGFGNFBL(lDLDDKKCPLH);
			kFEPGIMJBDM.JMBIMIDECAE(DOAMDAAIHLE);
		}
		else if (CPBOLAICCIM == 1007)
		{
			int iMJMMNPMIEH = lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
			Singleton<OCOKBDONLOK>.Instance.IDKJOKAEBIE((uint)iMJMMNPMIEH);
			kFEPGIMJBDM.GEPCEIIKLAO(lDLDDKKCPLH);
			kFEPGIMJBDM.JMBIMIDECAE(LOKFDJOPNJE);
		}
		else if (CPBOLAICCIM == 1009)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			LKPKEOCIFAI.DAMPFBEGHME.GetDataById(dataById.HGPIFEECAEE);
			kFEPGIMJBDM.EILMEMEOHIB(lDLDDKKCPLH);
			kFEPGIMJBDM.JMBIMIDECAE(AKMCLAHAGMC);
		}
		else if (CPBOLAICCIM == 1012)
		{
			kFEPGIMJBDM.PKBKGFGNFBL(lDLDDKKCPLH);
			kFEPGIMJBDM.JMBIMIDECAE(IJMOKFKIFMJ);
		}
	}
}

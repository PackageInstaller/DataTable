using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using CriTimeline.Atom;
using CriWare;
using CriWare.CriTimeline.Atom;
using GF2.Message;
using Lobby.World;
using Lobby.World.Cameras;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public class BHCPPIICEPK : NNKPNGPMLDC
{
	public class MBIGNIIIGFK
	{
		public static string JJHIEGJDPCP = "LobbySceneParam";

		public uint CPODAAABELI;

		public bool APPCOPHKGAG;

		public bool PMLGCEHGLPJ;

		public Vector3 HGPJDIAPPIH;

		public float KJLBHJLGBHI;

		public bool JHLKLMPEMBJ;

		public bool FIAPOFKOEND;

		public bool LPBMFIFIBLN;

		public LODPNJFOIBN MGGCFIJCJAC;

		public object BLBAOLKJKLI;

		public bool HCMHGEJAGAN;

		public bool LKCKBFBHGHE;

		public bool JEOLLHJBFCF;

		public Action AIPADEINGEH;

		public bool FPKDIKNHGGK;

		public int GHGFIPMOBGN;

		public uint DMFEFNAJIPD;

		public uint PMGFDGHFHLB;

		public uint JEGOBGHDOMA;

		public KLDJMLMACHB KKLDDNLAGHN;

		public MBIGNIIIGFK()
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

	private enum PMAOHIMEFGP
	{
		FirstStep,
		Step0,
		Step1,
		Step2,
		Step3,
		Step4,
		Step5,
		Step6,
		Step7,
		Step8_BirthdayAvgPreload,
		LastStep
	}

	[CompilerGenerated]
	private sealed class CPNLNFILECN
	{
		public bool alCallback;

		public BHCPPIICEPK _003C_003E4__this;

		internal void AKEGJJICKOA()
		{
			alCallback = true;
			_003C_003E4__this.PHNMHDDIDCC?.OFCHJEBIIKP();
			_003C_003E4__this.PHNMHDDIDCC = null;
			PMAOHIMEFGP pMAOHIMEFGP = _003C_003E4__this.LPPHKECEJED;
			_003C_003E4__this.LPPHKECEJED = pMAOHIMEFGP + 1;
		}

		public CPNLNFILECN()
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
	private sealed class BCFMJIKAHJH
	{
		public BHCPPIICEPK _003C_003E4__this;

		public LODPNJFOIBN uIPanel;

		public object param;

		internal void MIKMPEELPED(DNJBEJGCEKM message)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (_003C_003E4__this.CPODAAABELI == (uint)message.NGKDJOAJPGD)
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, MIKMPEELPED);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(uIPanel, param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					_ = 6;
					/*Error near IL_0001: Unknown opcode: 0xE5*/;
				});
			}
		}

		public BCFMJIKAHJH()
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
	private sealed class BOKEDGOGFAH
	{
		public BHCPPIICEPK _003C_003E4__this;

		public Action loadCompleteCallback;

		public OOEDOMCFFAM clothesData;

		internal void GMODLHLFCJH(PAKFDMOIIFN obj)
		{
			if (obj == null)
			{
				LoggerHelper.Error("WelcomeTime ModelLoadedCallback obj is null");
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_003C_003E4__this.JLENIPNJEDM);
				_003C_003E4__this.JLENIPNJEDM = null;
				_003C_003E4__this.PLPHNLDMGKG = null;
				loadCompleteCallback?.Invoke();
				return;
			}
			_003C_003E4__this.IEEJGMOMNBP.FJCKNDEFDKB(KGLHBNLBMMA: true);
			GameObject lLJMDMEOLKJ = _003C_003E4__this.IEEJGMOMNBP.LLJMDMEOLKJ;
			BNBIEELLEML.IBMIDNOOKLF(_003C_003E4__this.PLPHNLDMGKG, _003C_003E4__this.IEEJGMOMNBP.LGFMNPMFJMC, "", clothesData, _003C_003E4__this.IEEJGMOMNBP.AMDALEJMMON);
			BNBIEELLEML.PBBKHEMLAHM(_003C_003E4__this.PLPHNLDMGKG, _003C_003E4__this.IEEJGMOMNBP.LGFMNPMFJMC, clothesData, _003C_003E4__this.IEEJGMOMNBP.AMDALEJMMON);
			BNBIEELLEML.KHIIIPDKHIF(_003C_003E4__this.PLPHNLDMGKG, _003C_003E4__this.IEEJGMOMNBP.FMNOBCJOIOC, clothesData, DCPGPOMFNNA: false);
			_003C_003E4__this.HMBEGOEKMFD(lLJMDMEOLKJ);
			CriLipsDeformerForAtomSourceEx componentInChildren = lLJMDMEOLKJ.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
			if (componentInChildren != null)
			{
				componentInChildren.sourceObj = lLJMDMEOLKJ;
				componentInChildren.FPPCFDJLJFN = true;
			}
			_003C_003E4__this.PLPHNLDMGKG.RebuildGraph();
			loadCompleteCallback?.Invoke();
		}

		public BOKEDGOGFAH()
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
	private sealed class HLBAKLJLGPL
	{
		public JAMFFPELABC welcomeData;

		public HLBAKLJLGPL()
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

		internal bool GLJEIAHPMIJ(EOICOPLMKAL i)
		{
			return i.OMPKIALFHKL == welcomeData.OMPKIALFHKL;
		}
	}

	[CompilerGenerated]
	private sealed class IHFEOFPLAFN
	{
		public uint currentGunId;

		internal bool KGBPFLAGEBD(JAMFFPELABC i)
		{
			return i.KOPEKKOAHAD == currentGunId;
		}

		public IHFEOFPLAFN()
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
	private sealed class FNEPKPAHEMI
	{
		public BHCPPIICEPK _003C_003E4__this;

		public Action completeCallback;

		internal void JLOJLHLKNOI(object obj)
		{
			LoggerHelper.Error("[LobbySceneLoading AVG3D] 生日关怀预加载超时，强制进入下一步");
			_003C_003E4__this.LNPHEABGPCD = null;
			completeCallback?.Invoke();
		}

		public FNEPKPAHEMI()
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
	private sealed class BJPEBOKIBPO
	{
		public BHCPPIICEPK _003C_003E4__this;

		public Action callback;

		internal void EHJHFHNJCHL()
		{
			_003C_003E4__this.NFFOGDHMNGE();
			_003C_003E4__this.AJCPKBEHMOC.AIPADEINGEH?.Invoke();
			callback?.Invoke();
		}

		public BJPEBOKIBPO()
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

		internal void MMKBHKKFMGB()
		{
			_003C_003E4__this.DLKEGMLOBBE();
		}
	}

	[CompilerGenerated]
	private sealed class ICAGKGBDGON
	{
		public PANJFFLBDGH festivalData;

		public Action callback;

		internal void MHKLGLLEFMJ()
		{
			MABCCGCJCPM CS_0024_003C_003E8__locals2 = new MABCCGCJCPM();
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			foreach (KeyValuePair<uint, int> item in festivalData.AGIAEBKPEIM)
			{
				dictionary.set_Item(item.Key, (uint)item.Value);
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L);
				int pPIGBLGBOPG = num + item.Value;
				INFDDHNFNAI iNFDDHNFNAI = new INFDDHNFNAI
				{
					CICBJAGANKJ = item.Key,
					GFJBMGCOCDC = (uint)dataById.PAPJDGEPNMB,
					MGACDLBOEFN = 1u,
					HGLHDPELNPL = (uint)item.Value,
					FPOADFJIGDO = (uint)num,
					PPIGBLGBOPG = (uint)pPIGBLGBOPG
				};
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.ItemLog, null, iNFDDHNFNAI);
			}
			CS_0024_003C_003E8__locals2.data = new LEPGKKFNMGO.DFMFNLNODJI
			{
				HCOFFINLOJP = dictionary,
				LCOENBNFJBE = 0u,
				BMCDMFEHDPM = () =>
				{
				}
			};
			callback?.Invoke();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object _) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyComReceiveSDialog, CS_0024_003C_003E8__locals2.data);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.JHPBPHNNDNB();
			});
		}

		public ICAGKGBDGON()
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
	private sealed class MABCCGCJCPM
	{
		public LEPGKKFNMGO.DFMFNLNODJI data;

		internal void FIEHENFFDPC(object _)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyComReceiveSDialog, data);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.JHPBPHNNDNB();
		}

		public MABCCGCJCPM()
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

	private int OCCOLFMGJJJ;

	private PMAOHIMEFGP LMBGNPDGEGF;

	private Scene ODNLOFMFFOB;

	private MBIGNIIIGFK AJCPKBEHMOC;

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	private LobbyHelper BPOHGHPBFNM;

	private uint CPODAAABELI;

	private bool ABNDHDKGNNK;

	private bool OPFFEBOOFKG;

	private bool GIIFILKPFMH;

	private GameObject MDFOCABKGMH;

	private bool HFOKPBKPODC;

	private bool GHPAMNGDCJM;

	private bool DPGEKOAFOKM;

	public GameObject MKNEBOECPAG;

	public Transform LIKHBKNCKHP;

	private GameObject PBDKLOGAKMD;

	private GameObject LKIBLGCHIHI;

	private RotationConstraint IBCOPGINJLI;

	private ManualRotationFollowConstraint EBKGJMEJOFG;

	private Light MACEAGDBDHK;

	private Light OGKAGOAALEL;

	private Light FBOHHOIFOGD;

	private SceneGaussianBlur JDCGLENBKDM;

	private GameObject PDKCKCNHOGD;

	private Volume NGIIIJKBPKB;

	private float KFGIIDGDDOP;

	private float GECKLEIGGMB;

	private Collider[] CHGMANKFDGL;

	private Collider[] CGNIGDILDLK;

	private Dictionary<uint, List<Collider>> DDNBCBJGILP = new Dictionary<uint, List<Collider>>();

	public WaterSystem HPFBLMNANLD;

	private GameObject JLENIPNJEDM;

	private bool PFBGGMGNNGK;

	private bool PBKIBOJIBON;

	private PlayableDirector PLPHNLDMGKG;

	private GPDCPOHFKPD IEEJGMOMNBP;

	private Action HLDOBNJEHCF;

	private float JIEAFOAACGL;

	private BIMHIAPDNGO BKAHBIGADPL;

	private bool APNMGFOCEHH;

	private AJKNCHEJGEA LNPHEABGPCD;

	private Vector3 DNCMOGJBHBO;

	private Vector3 LKAGHHNMFLK;

	private float EELGEHCCKCM;

	private static uint MHLPDNANIBE = 99999000u;

	private bool FGHMIECEFCI;

	private AJKNCHEJGEA MGDGHOCGCOO;

	private AJKNCHEJGEA PHNMHDDIDCC;

	private const uint DEAAECMEEFG = 5u;

	private AJKNCHEJGEA ODFAGEKGJMA;

	private const uint AKBPIBLPFEN = 5u;

	private AJKNCHEJGEA GMAGDCOBLHJ;

	private PMAOHIMEFGP LPPHKECEJED
	{
		get
		{
			return LMBGNPDGEGF;
		}
		set
		{
			LoggerHelper.Info($"Loading Step value = {value}");
			LMBGNPDGEGF = value;
		}
	}

	public Scene MMCMLCCGLMF
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0006: Stack underflow*/ < (float)(nint)checked((nuint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public MBIGNIIIGFK EKGPNAEPCPH => AJCPKBEHMOC;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public GameObject IACNPAKEEBE => JLENIPNJEDM;

	[CompilerGenerated]
	private void GJKCLJHABAK()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object ACCGGGPIHAM) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			IEEJGMOMNBP?.BGEOHDGJPOC();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
			JLENIPNJEDM = null;
			MLICAFOJDLO mLICAFOJDLO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
			if (mLICAFOJDLO != null)
			{
				mLICAFOJDLO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			mLICAFOJDLO?.AJOEJNHJNFB();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
			KIONKALNNGF(0.7f);
			CGBMGEDJEOK.GIHGGCIHBLK(30143);
			HLDOBNJEHCF?.Invoke();
		});
	}

	private void HMNCFNNCDMM()
	{
		Singleton<EFGLCGLPMEC>.Instance.JKNGMHNBDEN();
		OCCOLFMGJJJ++;
		Singleton<ELCLECKEIGP>.Instance.HHGHHKIFMMK(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<EFGLCGLPMEC>.Instance.BIOMKCMGCJK(PIILBGBALOM);
		OCCOLFMGJJJ++;
		if (LobbyHelper.AJNNEDLFFAO(109u))
		{
			Singleton<ELCLECKEIGP>.Instance.IDEICCIHJCF(PIILBGBALOM);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
		{
			OCCOLFMGJJJ++;
			Singleton<ELCLECKEIGP>.Instance.PKGMJMIIMDO(PIILBGBALOM);
			OCCOLFMGJJJ++;
			Singleton<ELCLECKEIGP>.Instance.HEIPOHGMKDC(PIILBGBALOM);
			OCCOLFMGJJJ++;
			Singleton<ELCLECKEIGP>.Instance.HEEEPONCIDG(PIILBGBALOM);
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGunControl) || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FIALNDPKNIC(0u);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NLDFGLOGCIC(0u);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BFIHLAJFNAA(0u);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				INFPEFNEJMB iNFPEFNEJMB = null;
				iNFPEFNEJMB = ((!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing) ? Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ : MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ);
				if (iNFPEFNEJMB != null)
				{
					switch (iNFPEFNEJMB.NAHEPDAHGII.OFDEJPEODKG)
					{
					case 1u:
					case 3u:
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FIALNDPKNIC(iNFPEFNEJMB.NAHEPDAHGII.LINDEKJLODC);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NLDFGLOGCIC(iNFPEFNEJMB.NAHEPDAHGII.DKLEGBBCFDO);
						break;
					case 2u:
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BFIHLAJFNAA(iNFPEFNEJMB.NAHEPDAHGII.LINDEKJLODC);
						break;
					}
				}
			}
		}
		else
		{
			OCCOLFMGJJJ++;
			Singleton<ELCLECKEIGP>.Instance.OHGKFMDBNFF(PIILBGBALOM);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
		{
			OCCOLFMGJJJ++;
			Singleton<FHBNACNALEO>.Instance.HPBHHHLIENN(PIILBGBALOM);
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			Singleton<FHBNACNALEO>.Instance.DKKMGAKNECP();
		}
		OCCOLFMGJJJ++;
		Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<JAFOLEPKFME>.Instance.GGEGOOGOIFA(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<ELCLECKEIGP>.Instance.OCOEBHDILBA(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<ELCLECKEIGP>.Instance.PBPOJAJCHNC(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<ELCLECKEIGP>.Instance.JKIMFKHPCBA(PIILBGBALOM);
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyMaylingConfig))
		{
			OCCOLFMGJJJ++;
			Singleton<INJOENDPKPA>.Instance.FNCCKCKLDPA(PIILBGBALOM);
		}
		OCCOLFMGJJJ++;
		Singleton<INJOENDPKPA>.Instance.LDLFKINPAHO(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<MNHIKANILBN>.Instance.HEHEPHNFKPG(PIILBGBALOM);
		Singleton<JOLLHDEEDJL>.Instance.IKFCEIBKCKJ();
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			OCCOLFMGJJJ++;
			Singleton<ELCLECKEIGP>.Instance.LFJLGILPLPD(PIILBGBALOM);
		}
		OCCOLFMGJJJ++;
		Singleton<ELCLECKEIGP>.Instance.PBDLKLEIFMM(PIILBGBALOM);
		OCCOLFMGJJJ++;
		Singleton<BKEHAFOPMIA>.Instance.AKKGDPEPKKC(PIILBGBALOM);
	}

	private void JMBKNGKJEBM()
	{
		if (HFOKPBKPODC)
		{
			return;
		}
		HFOKPBKPODC = true;
		BPOHGHPBFNM.curSelFlowerRoomId = Singleton<ELCLECKEIGP>.Instance.DEPJCCGLNBD();
		CPODAAABELI = AJCPKBEHMOC.CPODAAABELI;
		if (BPOHGHPBFNM.isHallScene)
		{
			if (BPOHGHPBFNM.isHallFlower)
			{
				CPODAAABELI = BPOHGHPBFNM.curSelFlowerRoomId;
			}
			else
			{
				CPODAAABELI = ((Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.FGGOFDJBDKM != 0) ? Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.FGGOFDJBDKM : 101u);
			}
		}
		else if (AJCPKBEHMOC.LKCKBFBHGHE)
		{
			CPODAAABELI = BPOHGHPBFNM.curSelFlowerRoomId;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.JMBKNGKJEBM(CPODAAABELI, this, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
			/*Error near IL_0003: Unknown opcode: 0xFD*/;
		});
	}

	public void BOPLODIKBHE(uint PAPJDGEPNMB)
	{
		MACEAGDBDHK.KJKHOEOBEPE(PAPJDGEPNMB == 0);
		OGKAGOAALEL.KJKHOEOBEPE(PAPJDGEPNMB == 1);
	}

	private void PIILBGBALOM(int CLPIBAHMDDP)
	{
		OCCOLFMGJJJ--;
		if (OPFFEBOOFKG && OCCOLFMGJJJ == 0)
		{
			Singleton<EFGLCGLPMEC>.Instance.CNAOCEDPNBH();
		}
	}

	private void NFFOGDHMNGE()
	{
		IEEJGMOMNBP?.BGEOHDGJPOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
		JLENIPNJEDM = null;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object ACCGGGPIHAM) =>
		{
			MLICAFOJDLO mLICAFOJDLO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
			if (mLICAFOJDLO != null)
			{
				mLICAFOJDLO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			mLICAFOJDLO?.AJOEJNHJNFB();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
			KIONKALNNGF(0.7f);
			CGBMGEDJEOK.GIHGGCIHBLK(30143);
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		if (AVG3DMainSystem.IMEHFOJFKKB != null && AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.PKDGPAJBEAC)
		{
			BIMHIAPDNGO metaData = AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData;
			if (metaData != null && metaData.BKBDAJIKDND != null)
			{
				transform = metaData.BKBDAJIKDND.transform;
			}
		}
		if (CHGMANKFDGL != null && FBOHHOIFOGD != null && transform != null)
		{
			if (FGHMIECEFCI)
			{
				FBOHHOIFOGD.intensity = 0f;
				FBOHHOIFOGD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				float num = 1.5f / KFGIIDGDDOP;
				if (ELCFKDAPBGK(transform, CHGMANKFDGL) || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == 103)
				{
					FBOHHOIFOGD.intensity = Mathf.Lerp(FBOHHOIFOGD.intensity, 0f, Time.deltaTime * num);
					if (Mathf.Abs(FBOHHOIFOGD.intensity) < 0.01f)
					{
						FBOHHOIFOGD.intensity = 0f;
						FBOHHOIFOGD.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
				else
				{
					FBOHHOIFOGD.KJKHOEOBEPE(JLDANEKNAAH: true);
					FBOHHOIFOGD.intensity = Mathf.Lerp(FBOHHOIFOGD.intensity, KFGIIDGDDOP, Time.deltaTime * num);
					if (Mathf.Abs(KFGIIDGDDOP - FBOHHOIFOGD.intensity) < 0.01f)
					{
						FBOHHOIFOGD.intensity = KFGIIDGDDOP;
					}
				}
			}
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (CGNIGDILDLK != null && MACEAGDBDHK != null && camera != null)
		{
			if (ELCFKDAPBGK(camera.transform, CGNIGDILDLK))
			{
				MACEAGDBDHK.intensity = 0f;
			}
			else
			{
				MACEAGDBDHK.intensity = GECKLEIGGMB;
			}
		}
		if (!(camera != null))
		{
			return;
		}
		foreach (KeyValuePair<uint, List<Collider>> item in DDNBCBJGILP)
		{
			if (ELCFKDAPBGK(camera.transform, item.Value))
			{
				BPOHGHPBFNM?.LobbySceneManager?.MIEBCLPOBFI(item.Key, NMBFAHLNFFF: true);
			}
			else
			{
				BPOHGHPBFNM?.LobbySceneManager?.MIEBCLPOBFI(item.Key, NMBFAHLNFFF: false);
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		Singleton<EFGLCGLPMEC>.Instance.NEOFFEPHPGL();
		base.MHEEICBDOEE();
		LADMPMOKIPE lADMPMOKIPE = new LADMPMOKIPE
		{
			DKNDMDDOHPM = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL,
			BAOEPAKCDLP = Singleton<AccountNetCmdHandler>.Instance.GetLevel(),
			FHGFCABIMMN = (uint)Mathf.RoundToInt(Time.time - JIEAFOAACGL),
			MEFIHLOFAKF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GGCGPPDNLDH(),
			MDFGBMIDPPF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.HFMHDBAGBCM(),
			COIMENLGOFL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IGJDPAEKGKH(),
			AOIMEDNJOKN = (uint)Mathf.RoundToInt(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LHEKGPGHEIK()),
			OBHOCPBIPGL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBJJCFGGFJI(),
			GENOLHNOMJE = (uint)Mathf.RoundToInt(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.HKLGGKFOOCH())
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyLogoutLog, null, lADMPMOKIPE);
		if (!BPOHGHPBFNM.isHallScene)
		{
			BPOHGHPBFNM.AFPJBABPMGM();
			ENFOKJHHGFG.BJOKFLCBFGL();
		}
		if (MDFOCABKGMH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MDFOCABKGMH);
			MDFOCABKGMH = null;
		}
		if (JLENIPNJEDM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
		}
		if (BKAHBIGADPL != null)
		{
			LNPHEABGPCD?.OFCHJEBIIKP();
			BKAHBIGADPL.NIJCKENBIHJ();
			BKAHBIGADPL = null;
		}
		ODFAGEKGJMA?.OFCHJEBIIKP();
		ODFAGEKGJMA = null;
		GMAGDCOBLHJ?.OFCHJEBIIKP();
		GMAGDCOBLHJ = null;
		BGHAECKPGPA.JILDAMEJFCK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GCOIBHGFMOC();
		Singleton<FHBNACNALEO>.Instance.HIEEPMPIBJD();
		Singleton<INJOENDPKPA>.Instance.HIEEPMPIBJD();
		Singleton<BNCAOIBMLMO>.Instance.HIEEPMPIBJD();
		Singleton<BKEHAFOPMIA>.Instance.HIEEPMPIBJD();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			Singleton<FHBNACNALEO>.Instance.KJLEHLDIGDH();
		}
	}

	public bool COMPJAGKDKN()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFestival))
		{
			return false;
		}
		if (AJCPKBEHMOC.FPKDIKNHGGK)
		{
			return true;
		}
		if (!AJCPKBEHMOC.JEOLLHJBFCF || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene || AJCPKBEHMOC.LPBMFIFIBLN || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != 101 || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isAmo3DSpecialPlot || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			return false;
		}
		if (!ELCLECKEIGP.DENMOBKFDLD)
		{
			return Singleton<ELCLECKEIGP>.Instance.COMPJAGKDKN;
		}
		return true;
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Singleton<EFGLCGLPMEC>.Instance.JPDHLFFMHFN();
		OCCOLFMGJJJ = 0;
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		ODNLOFMFFOB = SceneManager.GetSceneByName(name);
		AJCPKBEHMOC = DMLAAAJAFLL.CBPPBBIJIFP<MBIGNIIIGFK>(MBIGNIIIGFK.JJHIEGJDPCP);
		List<GameObject> list = new List<GameObject>();
		ODNLOFMFFOB.GetRootGameObjects(list);
		SceneManager.SetActiveScene(ODNLOFMFFOB);
		foreach (GameObject item in list)
		{
			switch (item.name)
			{
			case "_ArtNode":
			{
				MKNEBOECPAG = item;
				Transform transform4 = MKNEBOECPAG.transform.Find("_SceneEffect_GFPC");
				if (transform4 != null)
				{
					LIKHBKNCKHP = transform4;
					if (!(LIKHBKNCKHP != null))
					{
						break;
					}
					NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(103L);
					if (dataById != null && !string.IsNullOrEmpty(dataById.NBLFANHBDJI))
					{
						Transform transform5 = LIKHBKNCKHP.Find(dataById.NBLFANHBDJI);
						if (transform5 != null)
						{
							HPFBLMNANLD = transform5.gameObject.GetComponent<WaterSystem>();
						}
					}
				}
				else
				{
					Transform transform6 = MKNEBOECPAG.transform.Find("_SceneEffect_GFMB");
					if (transform6 != null)
					{
						LIKHBKNCKHP = transform6;
					}
				}
				break;
			}
			case "_PostEffect":
				PBDKLOGAKMD = item;
				break;
			case "_LightSetting":
			{
				LKIBLGCHIHI = item;
				Transform transform = LKIBLGCHIHI.transform.Find("main_light_fillface");
				if (transform != null)
				{
					IBCOPGINJLI = transform.GGIKAPJFCNL<RotationConstraint>();
					IBCOPGINJLI.constraintActive = false;
					FBOHHOIFOGD = transform.GetComponent<Light>();
					KFGIIDGDDOP = FBOHHOIFOGD.intensity;
				}
				MACEAGDBDHK = LKIBLGCHIHI.transform.Find("main_light")?.GetComponent<Light>();
				GECKLEIGGMB = MACEAGDBDHK.intensity;
				OGKAGOAALEL = LKIBLGCHIHI.transform.Find("main_light_insideCH")?.GetComponent<Light>();
				CHGMANKFDGL = LKIBLGCHIHI.transform.Find("SunSet_char_switch")?.GetComponentsInChildren<Collider>();
				CGNIGDILDLK = LKIBLGCHIHI.transform.Find("SunSet_mainlgtzero")?.GetComponentsInChildren<Collider>();
				Transform transform2 = LKIBLGCHIHI.transform.Find("SunSet_mainlgtotherzero");
				if (transform2 != null)
				{
					for (int i = 0; i < transform2.childCount; i++)
					{
						Transform child = transform2.GetChild(i);
						string[] array = child.name.Split('_');
						if (array.Length >= 2 && uint.TryParse(array[array.Length - 1], out var result))
						{
							if (!DDNBCBJGILP.ContainsKey(result))
							{
								DDNBCBJGILP.Add(result, new List<Collider>());
							}
							Collider[] componentsInChildren = child.GetComponentsInChildren<Collider>();
							DDNBCBJGILP.get_Item(result).AddRange(componentsInChildren);
						}
					}
				}
				Transform transform3 = LKIBLGCHIHI.transform.Find("_PostEffect");
				if (!(transform3 != null))
				{
					break;
				}
				PDKCKCNHOGD = transform3.gameObject;
				NGIIIJKBPKB = PDKCKCNHOGD.GetComponent<Volume>();
				if (!(NGIIIJKBPKB != null))
				{
					break;
				}
				foreach (VolumeComponent component in NGIIIJKBPKB.profile.components)
				{
					if (component is SceneGaussianBlur jDCGLENBKDM)
					{
						JDCGLENBKDM = jDCGLENBKDM;
					}
				}
				break;
			}
			}
		}
		BPOHGHPBFNM = new GameObject("[LobbyHelper]").AddComponent<LobbyHelper>();
		BPOHGHPBFNM.lobbyScene = this;
		BPOHGHPBFNM.isHallScene = AJCPKBEHMOC.JHLKLMPEMBJ;
		BPOHGHPBFNM.isHallFlower = AJCPKBEHMOC.FIAPOFKOEND;
		BPOHGHPBFNM.OtherPanel = AJCPKBEHMOC.LPBMFIFIBLN;
		BPOHGHPBFNM.isAmo3DSpecialPlot = AJCPKBEHMOC.HCMHGEJAGAN;
		BGHAECKPGPA.JFJNIHOINEF();
		Singleton<ELCLECKEIGP>.Instance.HBIBEKEAEEF();
	}

	public void GBFFNNMCGIO(uint FGGOFDJBDKM, bool LHAKAMMMCHM)
	{
		if (LIKHBKNCKHP != null)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
			if (dataById != null && !string.IsNullOrEmpty(dataById.NBLFANHBDJI))
			{
				LIKHBKNCKHP.Find(dataById.NBLFANHBDJI).KJKHOEOBEPE(LHAKAMMMCHM);
			}
		}
	}

	[CompilerGenerated]
	private void BINGHIOAABO(int IHIJNGMLPPK)
	{
		if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Party;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing = Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF;
		}
		else if (BPOHGHPBFNM.isAmo3DSpecialPlot)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Amo3DSpecialPlot;
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Normal;
		}
		LPPHKECEJED++;
	}

	public override void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		base.DKJLAHHEPNA(IMBDBDFDNLH);
		NADNHMPLMBJ(JDCGLENBKDM, PDKCKCNHOGD, IMBDBDFDNLH);
	}

	private bool ELCFKDAPBGK(Transform IEELGIJIDAL, List<Collider> KFMKIKCJELO)
	{
		foreach (Collider item in KFMKIKCJELO)
		{
			if (item.bounds.Contains(IEELGIJIDAL.position))
			{
				return true;
			}
		}
		return false;
	}

	private void AGAKNPJGKNF()
	{
		if (GMAGDCOBLHJ != null)
		{
			GMAGDCOBLHJ.OFCHJEBIIKP();
			GMAGDCOBLHJ = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(num);
		int dayOfWeek = (int)dateTime.DayOfWeek;
		uint num2 = NJLJGIPKOMP.CMICHFAEINJ() + 18000;
		uint num3;
		if (dayOfWeek == 1 && (long)dateTime.Hour < 5L)
		{
			num3 = num2;
		}
		else
		{
			int num4 = ((dayOfWeek != 1) ? ((8 - dayOfWeek) % 7) : 7);
			num3 = num2 + (uint)(num4 * 24 * 3600);
		}
		num3 += (uint)UnityEngine.Random.Range(2, 5);
		uint num5 = num3 - num;
		GMAGDCOBLHJ = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num5, (object BPHHALPPCME) =>
		{
			GMAGDCOBLHJ = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.LobbyWeekChange, null, null);
			AGAKNPJGKNF();
		});
	}

	[CompilerGenerated]
	private void ICGMIBIEFLM(object BPNAMLNEDMJ)
	{
		MGDGHOCGCOO = null;
		LPPHKECEJED++;
		LoggerHelper.Error("存在消息请求未回调的内容，先进大休息室");
	}

	[CompilerGenerated]
	private void HABNEKHLNMG(object ACCGGGPIHAM)
	{
		MLICAFOJDLO mLICAFOJDLO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
		if (mLICAFOJDLO != null)
		{
			mLICAFOJDLO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		mLICAFOJDLO?.AJOEJNHJNFB();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		KIONKALNNGF(0.7f);
		CGBMGEDJEOK.GIHGGCIHBLK(30143);
	}

	public override int CNPBKPOBKKB()
	{
		base.CNPBKPOBKKB();
		switch (LPPHKECEJED)
		{
		case PMAOHIMEFGP.FirstStep:
			if (BPOHGHPBFNM.isHallScene || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyParty) || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) != 1)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Normal;
				if (BPOHGHPBFNM.isHallScene)
				{
					CGBMGEDJEOK.GIHGGCIHBLK(30142);
				}
				LPPHKECEJED++;
			}
			else if (!ABNDHDKGNNK)
			{
				if (AJCPKBEHMOC.DMFEFNAJIPD != 0 && AJCPKBEHMOC.PMGFDGHFHLB != 0)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.AmoParty;
					Singleton<BNCAOIBMLMO>.Instance.JLGJHKCHNGK(AJCPKBEHMOC.DMFEFNAJIPD, AJCPKBEHMOC.PMGFDGHFHLB);
					LPPHKECEJED++;
				}
				else
				{
					Singleton<ELCLECKEIGP>.Instance.FIDHDFNDEDK((int IHIJNGMLPPK) =>
					{
						if (Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Party;
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing = Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF;
						}
						else if (BPOHGHPBFNM.isAmo3DSpecialPlot)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Amo3DSpecialPlot;
						}
						else
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode = LINLGPJHBJL.Normal;
						}
						LPPHKECEJED++;
					});
				}
				ABNDHDKGNNK = true;
			}
			return 10;
		case PMAOHIMEFGP.Step0:
			LPGHBBNLIFA();
			LPPHKECEJED++;
			return 15;
		case PMAOHIMEFGP.Step1:
			if (!OPFFEBOOFKG)
			{
				HMNCFNNCDMM();
				OPFFEBOOFKG = true;
				MGDGHOCGCOO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(6f, (object BPNAMLNEDMJ) =>
				{
					MGDGHOCGCOO = null;
					LPPHKECEJED++;
					LoggerHelper.Error("存在消息请求未回调的内容，先进大休息室");
				});
			}
			if (OCCOLFMGJJJ == 0)
			{
				Singleton<EFGLCGLPMEC>.Instance.CNAOCEDPNBH();
				MGDGHOCGCOO?.OFCHJEBIIKP();
				MGDGHOCGCOO = null;
				LPPHKECEJED++;
				LoggerHelper.Info("正常回调完成");
			}
			return 20;
		case PMAOHIMEFGP.Step2:
			MGDGHOCGCOO?.OFCHJEBIIKP();
			MGDGHOCGCOO = null;
			BNBIEELLEML.GGMBBFPLMHH();
			KBACKJDACKL();
			return 30;
		case PMAOHIMEFGP.Step3:
			JMBKNGKJEBM();
			return 40;
		case PMAOHIMEFGP.Step4:
			KDLDJPACBBD();
			return 50;
		case PMAOHIMEFGP.Step5:
			if (!BPOHGHPBFNM.isHallScene)
			{
				if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel) != null)
				{
					LPPHKECEJED++;
				}
			}
			else
			{
				LPPHKECEJED++;
			}
			return 60;
		case PMAOHIMEFGP.Step6:
			if (!DPGEKOAFOKM)
			{
				CPNLNFILECN CS_0024_003C_003E8__locals8 = new CPNLNFILECN();
				CS_0024_003C_003E8__locals8._003C_003E4__this = this;
				DPGEKOAFOKM = true;
				CS_0024_003C_003E8__locals8.alCallback = false;
				CDKNNPACAEM(() =>
				{
					CS_0024_003C_003E8__locals8.alCallback = true;
					CS_0024_003C_003E8__locals8._003C_003E4__this.PHNMHDDIDCC?.OFCHJEBIIKP();
					CS_0024_003C_003E8__locals8._003C_003E4__this.PHNMHDDIDCC = null;
					PMAOHIMEFGP pMAOHIMEFGP = CS_0024_003C_003E8__locals8._003C_003E4__this.LPPHKECEJED;
					CS_0024_003C_003E8__locals8._003C_003E4__this.LPPHKECEJED = pMAOHIMEFGP + 1;
				});
				if (!CS_0024_003C_003E8__locals8.alCallback)
				{
					PHNMHDDIDCC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(10f, (object BPNAMLNEDMJ) =>
					{
						PHNMHDDIDCC = null;
						LPPHKECEJED++;
						LoggerHelper.Error("LoadWelcomeTimelineAsset 10s超时未回调，强制进入下一步");
					});
				}
			}
			return 80;
		case PMAOHIMEFGP.Step7:
			if (Singleton<BMBOLPLPHGK>.Instance.HJJOBLKCDJA())
			{
				LoggerHelper.Info("[LobbyTutorial] Step6 GetHasReceiveSrvData");
				LPPHKECEJED++;
			}
			else if (!Singleton<BMBOLPLPHGK>.Instance.JDOOAPBLOHP())
			{
				LoggerHelper.Info("[LobbyTutorial] Step6 如果未收到引导消息，再请求一次 RequestTutorialInfo");
				Singleton<BMBOLPLPHGK>.Instance.FMPKMHAOHOM(DJBGJFBKOAB: true);
				Singleton<BMBOLPLPHGK>.Instance.FJMEKDNPGFL();
			}
			return 90;
		case PMAOHIMEFGP.Step8_BirthdayAvgPreload:
			MGPMHALPLHB(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xFD*/;
			});
			return 95;
		case PMAOHIMEFGP.LastStep:
			return 100;
		default:
			LPPHKECEJED = PMAOHIMEFGP.FirstStep;
			return base.CNPBKPOBKKB();
		}
	}

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		FAACJNEEKPB.EJEGKPANDLI(30f);
	}

	private void KDLDJPACBBD()
	{
		if (!GHPAMNGDCJM)
		{
			GHPAMNGDCJM = true;
			Singleton<JIHMNDGPNMF>.Instance.HKGNLLAFOJK("CommanderCtrl", AFNLGNILFPH);
		}
	}

	public void IIGEJMDBEAG(bool JLDANEKNAAH)
	{
		MKNEBOECPAG?.SetActive(JLDANEKNAAH);
		PBDKLOGAKMD?.SetActive(JLDANEKNAAH);
		BPOHGHPBFNM.KJKHOEOBEPE(JLDANEKNAAH);
		if (!JLDANEKNAAH)
		{
			JFIJHGMFIDH.IMEHFOJFKKB?.BFALFMAGNKB();
		}
	}

	public void EOCEEDOAGPE(uint FGGOFDJBDKM, bool LHAKAMMMCHM)
	{
		if (LIKHBKNCKHP != null)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
			if (dataById != null && !string.IsNullOrEmpty(dataById.IKPNDIKOGIO))
			{
				LIKHBKNCKHP.Find(dataById.IKPNDIKOGIO).KJKHOEOBEPE(LHAKAMMMCHM);
			}
		}
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		bool flag = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.LobbyWedding;
		if (JLDANEKNAAH || !AVG3DMainSystem.IMEHFOJFKKB.AAFAIEOHGEC() || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.HBBEAFADBMK || flag)
		{
			MKNEBOECPAG?.SetActive(JLDANEKNAAH);
			PBDKLOGAKMD?.SetActive(JLDANEKNAAH);
			LKIBLGCHIHI?.SetActive(JLDANEKNAAH);
			MDFOCABKGMH?.SetActive(JLDANEKNAAH);
			BPOHGHPBFNM.KJKHOEOBEPE(JLDANEKNAAH);
			BPOHGHPBFNM?.ModelMgr?.AMMPNGBHOLB(JLDANEKNAAH);
			if (!JLDANEKNAAH)
			{
				JFIJHGMFIDH.IMEHFOJFKKB?.BFALFMAGNKB();
			}
		}
	}

	private bool ELCFKDAPBGK(Transform IEELGIJIDAL, Collider[] KFMKIKCJELO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	public void OCCEEPFALPO()
	{
		if (!NFPCBJLKFBL)
		{
			NFPCBJLKFBL = true;
			SceneManager.SetActiveScene(ODNLOFMFFOB);
			KFLIDJDIOIC(JLDANEKNAAH: true);
		}
	}

	[CompilerGenerated]
	private unsafe void GFFMPGMMEBC()
	{
		BPOHGHPBFNM?.HDHBPLBCFEH();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.JHPBPHNNDNB();
		BPOHGHPBFNM.EventManager.KMFGKDFFKDC();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.FHGLCNABDNM();
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: true);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			Singleton<ELCLECKEIGP>.Instance.NEMNPOGCGCO();
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			Singleton<BNCAOIBMLMO>.Instance.NEMNPOGCGCO(AJCPKBEHMOC.DMFEFNAJIPD, AJCPKBEHMOC.PMGFDGHFHLB);
		}
		BEJFLHGFDDA content = new BEJFLHGFDDA
		{
			DKNDMDDOHPM = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL,
			BAOEPAKCDLP = Singleton<AccountNetCmdHandler>.Instance.GetLevel()
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyLoginLog, null, content);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>(true);
			Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallFlower)
			{
				uint curSelFlowerRoomId = BPOHGHPBFNM.curSelFlowerRoomId;
				HMFDHNJIIKM dataById = LKPKEOCIFAI.CNFPEGPJKOP.GetDataById(curSelFlowerRoomId);
				if (dataById != null)
				{
					if (dataById.CIFGCLAPDHI.Count >= 3)
					{
						camera.transform.position = new Vector3((float)dataById.CIFGCLAPDHI[0], (float)dataById.CIFGCLAPDHI[1], (float)dataById.CIFGCLAPDHI[2]);
					}
					if (dataById.LLKOLAIIBDB.Count >= 3)
					{
						camera.transform.eulerAngles = new Vector3((float)dataById.LLKOLAIIBDB[0], (float)dataById.LLKOLAIIBDB[1], (float)dataById.LLKOLAIIBDB[2]);
					}
					camera.fieldOfView = (float)dataById.LNCKHOIOCCK;
				}
			}
			else if (Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.FGGOFDJBDKM != 0)
			{
				camera.transform.position = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.DNCMOGJBHBO;
				camera.transform.eulerAngles = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.LGCOLNMHNPH;
				camera.fieldOfView = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.NEPKDKIAMII;
				Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
				transform.position = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.KMAACKLHOIP;
				transform.eulerAngles = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.IEHDPEODBCF;
			}
			EBKGJMEJOFG?.IALJMPCAFBC();
			DNCMOGJBHBO = camera.transform.position;
			LKAGHHNMFLK = camera.transform.eulerAngles;
			EELGEHCCKCM = camera.fieldOfView;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MCNJLOMGIPL>(LODPNJFOIBN.UICommandCenterBgChangePanel) == null)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.1f);
			}
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isAmo3DSpecialPlot)
		{
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL).PNBBJCIAHIB);
			bIMHIAPDNGO.JAGIHOMJNHF(() =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				//IL_0008: Invalid comparison between Unknown and I
				//IL_0011: Expected native int or pointer, but got F4
				//IL_0018: Invalid comparison between Unknown and I
				if ((int)/*Error near IL_0005: Stack underflow*/ <= *(byte*)(nint)/*Error near IL_0001: Stack underflow*/ >>> (int)/*Error near IL_0001: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: stloc 27 (out-of-bounds)*/;
				if ((nint)/*Error near IL_000d: Stack underflow*/ <= (nint)/*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (short)/*Error near IL_000e: Stack underflow*/;
				if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (Unsafe.Read<object>((void*)(nint)(*(float*)(nint)/*Error near IL_0011: Stack underflow*/)) == null)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_001a: Stack underflow*/ >= (nint)8)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ == /*Error near IL_001f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0021: Stack underflow*/ != /*Error near IL_0021: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0021: Unknown opcode: 0x24*/;
			});
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
		}
		if (AJCPKBEHMOC.LPBMFIFIBLN && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			HPGFHDHBGDF(AJCPKBEHMOC.MGGCFIJCJAC, AJCPKBEHMOC.BLBAOLKJKLI);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JFEMACNFDFG = 0u;
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD && AJCPKBEHMOC.JEGOBGHDOMA != 0)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(AJCPKBEHMOC.JEGOBGHDOMA);
			if (kOALNCOOKKG != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JFEMACNFDFG = 0u;
				kOALNCOOKKG.MALGHODLJGG(AJCPKBEHMOC.KKLDDNLAGHN);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JFEMACNFDFG = AJCPKBEHMOC.JEGOBGHDOMA;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FJKJLKDANFK = AJCPKBEHMOC.KKLDDNLAGHN;
			}
		}
		LBEPAJMKMNG(HAMJCPFIONN: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnEnterGame, null, null);
		COMPJAGKDKN();
	}

	private void HMNHILIAMNM()
	{
		if (ODFAGEKGJMA != null)
		{
			ODFAGEKGJMA.OFCHJEBIIKP();
			ODFAGEKGJMA = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = (((long)DKPKAKAEJLO.EEOAMDDGONL(num).Hour < 5L) ? (NJLJGIPKOMP.CMICHFAEINJ() + 18000) : (NJLJGIPKOMP.MLKPLLMDONJ() + 18000));
		num2 += (uint)UnityEngine.Random.Range(2, 5);
		uint num3 = num2 - num;
		ODFAGEKGJMA = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num3, (object BPHHALPPCME) =>
		{
			ODFAGEKGJMA = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.LobbyDayChange, null, null);
			HMNHILIAMNM();
		});
	}

	private void LBEPAJMKMNG(bool HAMJCPFIONN)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.CAPALPFCPFO(HAMJCPFIONN);
	}

	[CompilerGenerated]
	private void PLHKFCMKAAC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xFD*/;
	}

	private void MGPMHALPLHB(Action PNBGIHKAGOM)
	{
		FNEPKPAHEMI CS_0024_003C_003E8__locals7 = new FNEPKPAHEMI();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.completeCallback = PNBGIHKAGOM;
		if (!COMPJAGKDKN())
		{
			CS_0024_003C_003E8__locals7.completeCallback?.Invoke();
			return;
		}
		uint num = Singleton<ELCLECKEIGP>.Instance.APKGJAKJCKJ();
		if (num == 0)
		{
			CS_0024_003C_003E8__locals7.completeCallback?.Invoke();
			return;
		}
		if (!APNMGFOCEHH)
		{
			APNMGFOCEHH = true;
			PANJFFLBDGH dataById = LKPKEOCIFAI.JIPBKELBMME.GetDataById(num);
			BKAHBIGADPL = new BIMHIAPDNGO(dataById.IOEOPLEFHBJ)
			{
				FOPAOAMGKIC = "BirthdayCareInfo",
				HPPLELFEEAN = false,
				GJLMGFDKHII = false
			};
			LoggerHelper.Info($"[LobbySceneLoading AVG3D] 开始预加载生日关怀 AVG 资源, avgId={dataById.IOEOPLEFHBJ}");
			BKAHBIGADPL.KEJBAKJOBOF();
			LNPHEABGPCD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(15f, (object obj) =>
			{
				LoggerHelper.Error("[LobbySceneLoading AVG3D] 生日关怀预加载超时，强制进入下一步");
				CS_0024_003C_003E8__locals7._003C_003E4__this.LNPHEABGPCD = null;
				CS_0024_003C_003E8__locals7.completeCallback?.Invoke();
			});
		}
		BKAHBIGADPL.NHLOFGMLCAL();
		if (BKAHBIGADPL.HLNEKAGKFFF() && BKAHBIGADPL.DDBBDMFGOFN)
		{
			LNPHEABGPCD?.OFCHJEBIIKP();
			LNPHEABGPCD = null;
			LoggerHelper.Info("[LobbySceneLoading AVG3D] 生日关怀预加载完成");
			CS_0024_003C_003E8__locals7.completeCallback?.Invoke();
		}
	}

	private void CDKNNPACAEM(Action LMHELDDNCCD)
	{
		BOKEDGOGFAH CS_0024_003C_003E8__locals41 = new BOKEDGOGFAH();
		CS_0024_003C_003E8__locals41._003C_003E4__this = this;
		CS_0024_003C_003E8__locals41.loadCompleteCallback = LMHELDDNCCD;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyWelcome) || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene || LobbyHelper.PGNKHAHKBGE || AJCPKBEHMOC.LPBMFIFIBLN || (!LobbyHelper.hasWelcomeTimeline && !Singleton<ELCLECKEIGP>.Instance.EBKNMNIPJOG()) || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != 101 || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isAmo3DSpecialPlot || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty || COMPJAGKDKN())
		{
			CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			return;
		}
		LKPKEOCIFAI.FKNMLHNNPKI.ForcePreLoadAll();
		List<JAMFFPELABC> list = new List<JAMFFPELABC>();
		Dictionary<JAMFFPELABC, EOICOPLMKAL> dictionary = new Dictionary<JAMFFPELABC, EOICOPLMKAL>();
		using (List<JAMFFPELABC>.Enumerator enumerator = LKPKEOCIFAI.FKNMLHNNPKI.GetList().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				HLBAKLJLGPL CS_0024_003C_003E8__locals20 = new HLBAKLJLGPL();
				CS_0024_003C_003E8__locals20.welcomeData = enumerator.Current;
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL.Find((EOICOPLMKAL i) => i.OMPKIALFHKL == CS_0024_003C_003E8__locals20.welcomeData.OMPKIALFHKL);
				if (eOICOPLMKAL != null)
				{
					list.Add(CS_0024_003C_003E8__locals20.welcomeData);
					dictionary.set_Item(CS_0024_003C_003E8__locals20.welcomeData, eOICOPLMKAL);
				}
			}
		}
		if (list.Count == 0)
		{
			CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			return;
		}
		int num = -1;
		if (LobbyHelper.welcomeTimelineDataId != 0)
		{
			num = list.FindIndex((JAMFFPELABC i) => i.IHCHOJFOAAJ == LobbyHelper.welcomeTimelineDataId || i.KOPEKKOAHAD == LobbyHelper.welcomeTimelineDataId);
		}
		else
		{
			IHFEOFPLAFN CS_0024_003C_003E8__locals21 = new IHFEOFPLAFN();
			CS_0024_003C_003E8__locals21.currentGunId = Singleton<ELCLECKEIGP>.Instance.MMKHLOECEBH();
			CS_0024_003C_003E8__locals21.currentGunId = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(CS_0024_003C_003E8__locals21.currentGunId);
			num = list.FindIndex((JAMFFPELABC i) => i.KOPEKKOAHAD == CS_0024_003C_003E8__locals21.currentGunId);
		}
		if (num < 0 || num >= list.Count)
		{
			CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			return;
		}
		JAMFFPELABC jAMFFPELABC = list.get_Item(num);
		EOICOPLMKAL eOICOPLMKAL2 = dictionary.get_Item(jAMFFPELABC);
		uint num2 = ((1 != 0) ? eOICOPLMKAL2.KHPNDKKKENF.LOOJIMMPAKK : eOICOPLMKAL2.DECHLBKEAOK);
		CS_0024_003C_003E8__locals41.clothesData = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
		if (CS_0024_003C_003E8__locals41.clothesData == null)
		{
			CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			return;
		}
		JLENIPNJEDM = Singleton<JIHMNDGPNMF>.Instance.PABFNFAAMEK(CS_0024_003C_003E8__locals41.clothesData.KLDKNABOGDF, jAMFFPELABC.HKPFCJPBJHF);
		if (JLENIPNJEDM == null)
		{
			CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			return;
		}
		PLPHNLDMGKG = JLENIPNJEDM.GetComponent<PlayableDirector>();
		if (PLPHNLDMGKG == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
			JLENIPNJEDM = null;
			CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			return;
		}
		JLENIPNJEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		KBEBLHEANKM.CKHENGIOEJI(JLENIPNJEDM.transform, KBEBLHEANKM.HFBHJCMDEBI);
		PLPHNLDMGKG.extrapolationMode = DirectorWrapMode.None;
		PLPHNLDMGKG.Stop();
		NCOAAJCBNMI();
		PFBGGMGNNGK = false;
		IEEJGMOMNBP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.Welcome, eOICOPLMKAL2.OMPKIALFHKL, JLENIPNJEDM.transform, 0u, default(Vector3), default(Quaternion), MHLPDNANIBE, (Action<GPDCPOHFKPD>)((PAKFDMOIIFN obj) =>
		{
			if (obj == null)
			{
				LoggerHelper.Error("WelcomeTime ModelLoadedCallback obj is null");
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals41._003C_003E4__this.JLENIPNJEDM);
				CS_0024_003C_003E8__locals41._003C_003E4__this.JLENIPNJEDM = null;
				CS_0024_003C_003E8__locals41._003C_003E4__this.PLPHNLDMGKG = null;
				CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			}
			else
			{
				CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.FJCKNDEFDKB(KGLHBNLBMMA: true);
				GameObject lLJMDMEOLKJ = CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.LLJMDMEOLKJ;
				BNBIEELLEML.IBMIDNOOKLF(CS_0024_003C_003E8__locals41._003C_003E4__this.PLPHNLDMGKG, CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.LGFMNPMFJMC, "", CS_0024_003C_003E8__locals41.clothesData, CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.AMDALEJMMON);
				BNBIEELLEML.PBBKHEMLAHM(CS_0024_003C_003E8__locals41._003C_003E4__this.PLPHNLDMGKG, CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.LGFMNPMFJMC, CS_0024_003C_003E8__locals41.clothesData, CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.AMDALEJMMON);
				BNBIEELLEML.KHIIIPDKHIF(CS_0024_003C_003E8__locals41._003C_003E4__this.PLPHNLDMGKG, CS_0024_003C_003E8__locals41._003C_003E4__this.IEEJGMOMNBP.FMNOBCJOIOC, CS_0024_003C_003E8__locals41.clothesData, DCPGPOMFNNA: false);
				CS_0024_003C_003E8__locals41._003C_003E4__this.HMBEGOEKMFD(lLJMDMEOLKJ);
				CriLipsDeformerForAtomSourceEx componentInChildren = lLJMDMEOLKJ.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
				if (componentInChildren != null)
				{
					componentInChildren.sourceObj = lLJMDMEOLKJ;
					componentInChildren.FPPCFDJLJFN = true;
				}
				CS_0024_003C_003E8__locals41._003C_003E4__this.PLPHNLDMGKG.RebuildGraph();
				CS_0024_003C_003E8__locals41.loadCompleteCallback?.Invoke();
			}
		}), false, true, num2, (HBNAENDIDKG)null, false, false, true, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH, true);
	}

	private void BLPOPLGBMCC(PlayableDirector GJLMNAGABCP, string FCMKJABEDAA)
	{
		DLKEGMLOBBE();
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(ODNLOFMFFOB);
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FHLMMPFMAIN(fGGOFDJBDKM);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
				camera.transform.position = DNCMOGJBHBO;
				camera.transform.eulerAngles = LKAGHHNMFLK;
				camera.fieldOfView = EELGEHCCKCM;
				EBKGJMEJOFG?.IALJMPCAFBC();
			}
		}
	}

	[CompilerGenerated]
	private void PLLGPNOGOCH(object BPNAMLNEDMJ)
	{
		PHNMHDDIDCC = null;
		LPPHKECEJED++;
		LoggerHelper.Error("LoadWelcomeTimelineAsset 10s超时未回调，强制进入下一步");
	}

	private void LPGHBBNLIFA()
	{
		if (!BPOHGHPBFNM.isHallScene)
		{
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMainPanel);
		}
		else if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MCNJLOMGIPL>(LODPNJFOIBN.UICommandCenterBgChangePanel) == null)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.1f);
		}
		Singleton<BNBBMLJDNKF>.Instance.GEGFOLHEAAP();
		Singleton<BKEHAFOPMIA>.Instance.PPINNGNLLPA();
		HMNHILIAMNM();
		AGAKNPJGKNF();
	}

	private void HPGFHDHBGDF(LODPNJFOIBN MGGCFIJCJAC, object BLBAOLKJKLI)
	{
		BCFMJIKAHJH CS_0024_003C_003E8__locals9 = new BCFMJIKAHJH();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.uIPanel = MGGCFIJCJAC;
		CS_0024_003C_003E8__locals9.param = BLBAOLKJKLI;
		if (!BPOHGHPBFNM.FurnitureMgr.FHBLCJGIGMF(CPODAAABELI))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(CS_0024_003C_003E8__locals9.uIPanel, CS_0024_003C_003E8__locals9.param);
			return;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, (DNJBEJGCEKM message) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (CS_0024_003C_003E8__locals9._003C_003E4__this.CPODAAABELI == (uint)message.NGKDJOAJPGD)
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, CS_0024_003C_003E8__locals9.MIKMPEELPED);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(CS_0024_003C_003E8__locals9.uIPanel, CS_0024_003C_003E8__locals9.param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					_ = 6;
					/*Error near IL_0001: Unknown opcode: 0xE5*/;
				});
			}
		});
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.1f);
	}

	[CompilerGenerated]
	private void FFANENKONFM(object BPHHALPPCME)
	{
		GMAGDCOBLHJ = null;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.LobbyWeekChange, null, null);
		AGAKNPJGKNF();
	}

	public void NBHMHMBKFDF()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
			if (iNFPEFNEJMB != null && iNFPEFNEJMB.NAHEPDAHGII.AKAHFJHHCML != 0)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)iNFPEFNEJMB.NAHEPDAHGII.AKAHFJHHCML);
			}
		}
		else if (Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI) || PGCDLFJOLEL.OOCOIBFDPPE("WatchedMainScreenAvg") == 1)
		{
			HAAIGCBODJJ dataById = LKPKEOCIFAI.LNHFEOKDAHH.GetDataById(Singleton<EBENCENPCAO>.Instance.DICNNMOBLLA);
			if (dataById != null)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.IGFMMBDNPIB);
			}
		}
	}

	private void NCOAAJCBNMI()
	{
		if (!(PLPHNLDMGKG == null) && !(PLPHNLDMGKG.playableAsset == null))
		{
			KeyframeEventEmitter.LDBPIOJEBJH(PLPHNLDMGKG);
			KeyframeEventEmitter.OFIEPGNICCF(PLPHNLDMGKG, PLPHNLDMGKG.playableAsset.duration - 1.0);
			PLPHNLDMGKG.gameObject.GGIKAPJFCNL<KeyframeEventEmitter>().JFMLFAJCIFG += BLPOPLGBMCC;
		}
	}

	private void GEPCCHJCDKG(Action JJKNCOLEFOO, BIMHIAPDNGO HNPDEMHIBGI)
	{
		ICAGKGBDGON CS_0024_003C_003E8__locals8 = new ICAGKGBDGON();
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		uint num = Singleton<ELCLECKEIGP>.Instance.APKGJAKJCKJ(AJCPKBEHMOC.GHGFIPMOBGN);
		if (num == 0)
		{
			CS_0024_003C_003E8__locals8.callback?.Invoke();
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.ILLIIPANEOH();
		if (!AJCPKBEHMOC.FPKDIKNHGGK)
		{
			Singleton<ELCLECKEIGP>.Instance.CIDEGPHCNLM();
			Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyBirthday, new List<uint> { num });
		}
		CS_0024_003C_003E8__locals8.festivalData = LKPKEOCIFAI.JIPBKELBMME.GetDataById(num);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		Singleton<ELCLECKEIGP>.Instance.GEPCCHJCDKG(CS_0024_003C_003E8__locals8.festivalData.IOEOPLEFHBJ, AJCPKBEHMOC.FPKDIKNHGGK, () =>
		{
			MABCCGCJCPM CS_0024_003C_003E8__locals9 = new MABCCGCJCPM();
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			foreach (KeyValuePair<uint, int> item in CS_0024_003C_003E8__locals8.festivalData.AGIAEBKPEIM)
			{
				dictionary.set_Item(item.Key, (uint)item.Value);
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
				int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L);
				int pPIGBLGBOPG = num2 + item.Value;
				INFDDHNFNAI iNFDDHNFNAI = new INFDDHNFNAI
				{
					CICBJAGANKJ = item.Key,
					GFJBMGCOCDC = (uint)dataById.PAPJDGEPNMB,
					MGACDLBOEFN = 1u,
					HGLHDPELNPL = (uint)item.Value,
					FPOADFJIGDO = (uint)num2,
					PPIGBLGBOPG = (uint)pPIGBLGBOPG
				};
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.ItemLog, null, iNFDDHNFNAI);
			}
			CS_0024_003C_003E8__locals9.data = new LEPGKKFNMGO.DFMFNLNODJI
			{
				HCOFFINLOJP = dictionary,
				LCOENBNFJBE = 0u,
				BMCDMFEHDPM = () =>
				{
				}
			};
			CS_0024_003C_003E8__locals8.callback?.Invoke();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object _) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyComReceiveSDialog, CS_0024_003C_003E8__locals9.data);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.JHPBPHNNDNB();
			});
		}, num, HNPDEMHIBGI);
	}

	public Scene IFFHGPEIJDB()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ < (float)(nint)checked((nuint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void FGJBAACGMNF(bool JLDANEKNAAH)
	{
		LKIBLGCHIHI?.SetActive(JLDANEKNAAH);
		KNHCFMMCAAJ();
	}

	[CompilerGenerated]
	private void OPGPGLFFEHP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xFD*/;
	}

	private void HMBEGOEKMFD(GameObject GMGFIDINPKJ)
	{
		if (PLPHNLDMGKG == null || PLPHNLDMGKG.playableAsset == null || GMGFIDINPKJ == null)
		{
			return;
		}
		foreach (PlayableBinding output in PLPHNLDMGKG.playableAsset.outputs)
		{
			UnityEngine.Object sourceObject = output.sourceObject;
			if ((object)sourceObject == null)
			{
				continue;
			}
			if (!(sourceObject is CriAtomTriggerTrack criAtomTriggerTrack))
			{
				if (sourceObject is CriAtomTrack criAtomTrack)
				{
					CriAtomTrack criAtomTrack2 = criAtomTrack;
					NMLKIGKNAOM(criAtomTrack2.GetClips(), GMGFIDINPKJ);
				}
			}
			else
			{
				CriAtomTriggerTrack criAtomTriggerTrack2 = criAtomTriggerTrack;
				NMLKIGKNAOM(criAtomTriggerTrack2.GetClips(), GMGFIDINPKJ);
			}
		}
	}

	private void NMLKIGKNAOM(IEnumerable<TimelineClip> BIKLMOOONNP, GameObject GMGFIDINPKJ)
	{
		foreach (TimelineClip item in BIKLMOOONNP)
		{
			UnityEngine.Object asset = item.asset;
			if ((object)asset == null)
			{
				continue;
			}
			if (!(asset is CriAtomTriggerAsset criAtomTriggerAsset))
			{
				if (asset is CriAtomClip criAtomClip)
				{
					criAtomClip.sourceObject = GMGFIDINPKJ;
				}
			}
			else
			{
				criAtomTriggerAsset.sourceObject = GMGFIDINPKJ;
			}
		}
	}

	private void AFNLGNILFPH(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		BPOHGHPBFNM.ModelMgr.BCLBKFPDCKN(MHKAFCPGLBK as GameObject, CPODAAABELI, AJCPKBEHMOC.APPCOPHKGAG, AJCPKBEHMOC.PMLGCEHGLPJ, AJCPKBEHMOC.HGPJDIAPPIH, AJCPKBEHMOC.KJLBHJLGBHI, (GameObject PJIBLJBPEAO) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCommanderLoaded, null, null);
			LPPHKECEJED++;
		});
	}

	private void KBACKJDACKL()
	{
		if (!GIIFILKPFMH)
		{
			GIIFILKPFMH = true;
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(NEHNHAKBBHB.MBELAKBIKOC, JOBMGNOBDBF);
		}
	}

	public unsafe override void OGOCLLGKOKB()
	{
		LoggerHelper.Info($"[LobbyScene] LoadingEnd:加载房间完成 {Time.time}");
		JIEAFOAACGL = Time.time;
		base.OGOCLLGKOKB();
		LBEPAJMKMNG(HAMJCPFIONN: false);
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene && Singleton<AccountNetCmdHandler>.Instance.ICBDHEBJOFE())
		{
			Singleton<AccountNetCmdHandler>.Instance.PABNHBPPHCJ();
		}
		LobbyHelper.isSceneDayNightSwitching = false;
		KEAFADALDFI(() =>
		{
			BPOHGHPBFNM?.HDHBPLBCFEH();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.JHPBPHNNDNB();
			BPOHGHPBFNM.EventManager.KMFGKDFFKDC();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.FHGLCNABDNM();
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: true);
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				Singleton<ELCLECKEIGP>.Instance.NEMNPOGCGCO();
			}
			else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
			{
				Singleton<BNCAOIBMLMO>.Instance.NEMNPOGCGCO(AJCPKBEHMOC.DMFEFNAJIPD, AJCPKBEHMOC.PMGFDGHFHLB);
			}
			BEJFLHGFDDA content = new BEJFLHGFDDA
			{
				DKNDMDDOHPM = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL,
				BAOEPAKCDLP = Singleton<AccountNetCmdHandler>.Instance.GetLevel()
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyLoginLog, null, content);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.KJKHOEOBEPE(JLDANEKNAAH: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>(true);
				Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallFlower)
				{
					uint curSelFlowerRoomId = BPOHGHPBFNM.curSelFlowerRoomId;
					HMFDHNJIIKM dataById = LKPKEOCIFAI.CNFPEGPJKOP.GetDataById(curSelFlowerRoomId);
					if (dataById != null)
					{
						if (dataById.CIFGCLAPDHI.Count >= 3)
						{
							camera.transform.position = new Vector3((float)dataById.CIFGCLAPDHI[0], (float)dataById.CIFGCLAPDHI[1], (float)dataById.CIFGCLAPDHI[2]);
						}
						if (dataById.LLKOLAIIBDB.Count >= 3)
						{
							camera.transform.eulerAngles = new Vector3((float)dataById.LLKOLAIIBDB[0], (float)dataById.LLKOLAIIBDB[1], (float)dataById.LLKOLAIIBDB[2]);
						}
						camera.fieldOfView = (float)dataById.LNCKHOIOCCK;
					}
				}
				else if (Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.FGGOFDJBDKM != 0)
				{
					camera.transform.position = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.DNCMOGJBHBO;
					camera.transform.eulerAngles = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.LGCOLNMHNPH;
					camera.fieldOfView = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.NEPKDKIAMII;
					Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
					transform.position = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.KMAACKLHOIP;
					transform.eulerAngles = Singleton<ELCLECKEIGP>.Instance.AGKBNGOCHKH.IEHDPEODBCF;
				}
				EBKGJMEJOFG?.IALJMPCAFBC();
				DNCMOGJBHBO = camera.transform.position;
				LKAGHHNMFLK = camera.transform.eulerAngles;
				EELGEHCCKCM = camera.fieldOfView;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
				if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MCNJLOMGIPL>(LODPNJFOIBN.UICommandCenterBgChangePanel) == null)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.1f);
				}
			}
			else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isAmo3DSpecialPlot)
			{
				BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(Singleton<BNCAOIBMLMO>.Instance.PNFGEJOBMDL).PNBBJCIAHIB);
				bIMHIAPDNGO.JAGIHOMJNHF(() =>
				{
					//IL_0003: Invalid comparison between Unknown and I4
					//IL_0008: Invalid comparison between Unknown and I
					//IL_0011: Expected native int or pointer, but got F4
					//IL_0018: Invalid comparison between Unknown and I
					if ((int)/*Error near IL_0005: Stack underflow*/ <= *(byte*)(nint)/*Error near IL_0001: Stack underflow*/ >>> (int)/*Error near IL_0001: ldloc 1 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0005: stloc 27 (out-of-bounds)*/;
					if ((nint)/*Error near IL_000d: Stack underflow*/ <= (nint)/*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((short[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (short)/*Error near IL_000e: Stack underflow*/;
					if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (Unsafe.Read<object>((void*)(nint)(*(float*)(nint)/*Error near IL_0011: Stack underflow*/)) == null)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_001a: Stack underflow*/ >= (nint)8)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001f: Stack underflow*/ == /*Error near IL_001f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0021: Stack underflow*/ != /*Error near IL_0021: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0021: Unknown opcode: 0x24*/;
				});
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			}
			if (AJCPKBEHMOC.LPBMFIFIBLN && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
			{
				HPGFHDHBGDF(AJCPKBEHMOC.MGGCFIJCJAC, AJCPKBEHMOC.BLBAOLKJKLI);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JFEMACNFDFG = 0u;
			if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD && AJCPKBEHMOC.JEGOBGHDOMA != 0)
			{
				KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(AJCPKBEHMOC.JEGOBGHDOMA);
				if (kOALNCOOKKG != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JFEMACNFDFG = 0u;
					kOALNCOOKKG.MALGHODLJGG(AJCPKBEHMOC.KKLDDNLAGHN);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.JFEMACNFDFG = AJCPKBEHMOC.JEGOBGHDOMA;
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FJKJLKDANFK = AJCPKBEHMOC.KKLDDNLAGHN;
				}
			}
			LBEPAJMKMNG(HAMJCPFIONN: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnEnterGame, null, null);
			COMPJAGKDKN();
		});
	}

	[CompilerGenerated]
	private void EPNBBKBLKDA(object BPHHALPPCME)
	{
		ODFAGEKGJMA = null;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.LobbyDayChange, null, null);
		HMNHILIAMNM();
	}

	private void KIONKALNNGF(float BHCGKACPHII)
	{
		KFGIIDGDDOP = BHCGKACPHII;
	}

	[CompilerGenerated]
	private void BGENPMENPDH(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCommanderLoaded, null, null);
		LPPHKECEJED++;
	}

	private void DLKEGMLOBBE()
	{
		if (PLPHNLDMGKG == null || PFBGGMGNNGK)
		{
			return;
		}
		PFBGGMGNNGK = true;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object ACCGGGPIHAM) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				IEEJGMOMNBP?.BGEOHDGJPOC();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
				JLENIPNJEDM = null;
				MLICAFOJDLO mLICAFOJDLO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
				if (mLICAFOJDLO != null)
				{
					mLICAFOJDLO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				mLICAFOJDLO?.AJOEJNHJNFB();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
				KIONKALNNGF(0.7f);
				CGBMGEDJEOK.GIHGGCIHBLK(30143);
				HLDOBNJEHCF?.Invoke();
			});
		});
	}

	public override void KNHCFMMCAAJ()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.ECMGFKMDJDM?.KICLCIGJLAH();
		Singleton<GGMNGOPDEGJ>.Instance.MOLDBGCPHMJ = IMHJBDDPHGM;
	}

	public void HKIPAGLGMHL(bool BJJHBCELMJH)
	{
		FGHMIECEFCI = BJJHBCELMJH;
	}

	public override JMONJFCHFJH KJAGDOAGPCG()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			return null;
		}
		if (Singleton<FFCPJMPJBKK>.Instance.DAINLKPBGIF && DMAIBPDOCDD.GAHKHDMPEMM.GBCHMJMBCEP && NJKEDFPFDIH.OKKNLLJFFAN(DECABBAKEBH: false))
		{
			FBMILMFLJFI.DNEMEEEFBHE dNEMEEEFBHE = Singleton<FBMILMFLJFI>.Instance.KPKIGHFCJMA(IMHJBDDPHGM);
			KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF jKDLNFGCMHA = new KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF(41171u, null);
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(41171);
			OPAIOHOAACK iHDOLLGDFEG = Singleton<FBMILMFLJFI>.Instance.OCADIBCAEMA(gMLPMNKCHCO);
			dNEMEEEFBHE.KEFIJBLEDOJ.Add(new FBMILMFLJFI.DNEMEEEFBHE.CIGJBHLKEHP(gMLPMNKCHCO.NHKPCEKHMKG, jKDLNFGCMHA, iHDOLLGDFEG));
			Singleton<FFCPJMPJBKK>.Instance.DAINLKPBGIF = false;
		}
		return base.KJAGDOAGPCG();
	}

	[CompilerGenerated]
	private void LABLEJIDAMD(object ACCGGGPIHAM)
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		IEEJGMOMNBP?.BGEOHDGJPOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
		JLENIPNJEDM = null;
		MLICAFOJDLO mLICAFOJDLO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
		if (mLICAFOJDLO != null)
		{
			mLICAFOJDLO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		mLICAFOJDLO?.AJOEJNHJNFB();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		KIONKALNNGF(0.7f);
		CGBMGEDJEOK.GIHGGCIHBLK(30143);
		HLDOBNJEHCF?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		GIIFILKPFMH = false;
		HFOKPBKPODC = false;
		GHPAMNGDCJM = false;
	}

	private void JOBMGNOBDBF(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		MDFOCABKGMH = MHKAFCPGLBK as GameObject;
		LobbyCameraNode component = MDFOCABKGMH.GetComponent<LobbyCameraNode>();
		BPOHGHPBFNM.CameraMgr.CCKNOJOIDKN(component);
		if (BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE != null && FBOHHOIFOGD != null)
		{
			EBKGJMEJOFG = FBOHHOIFOGD.gameObject.GGIKAPJFCNL<ManualRotationFollowConstraint>();
			EBKGJMEJOFG.PGPOOPHHKOE(BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE.transform, IBCOPGINJLI, ManualRotationFollowConstraint.DKBHGJEIFNF.Full, ManualRotationFollowConstraint.PNAPPCMGIAF.CinemachineCameraUpdated, component?.cameraBrain, BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE);
		}
		if (BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE != null)
		{
			BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE.gameObject.GGIKAPJFCNL<CriAtomListener>();
		}
		LPPHKECEJED++;
	}

	private void KEAFADALDFI(Action JJKNCOLEFOO)
	{
		BJPEBOKIBPO CS_0024_003C_003E8__locals8 = new BJPEBOKIBPO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		if (COMPJAGKDKN())
		{
			MLICAFOJDLO mLICAFOJDLO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
			if (mLICAFOJDLO != null)
			{
				mLICAFOJDLO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
			KIONKALNNGF(0.7f);
			CGBMGEDJEOK.GIHGGCIHBLK(30142);
			BIMHIAPDNGO bKAHBIGADPL = BKAHBIGADPL;
			BKAHBIGADPL = null;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.ILLIIPANEOH();
			GEPCCHJCDKG(() =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.NFFOGDHMNGE();
				CS_0024_003C_003E8__locals8._003C_003E4__this.AJCPKBEHMOC.AIPADEINGEH?.Invoke();
				CS_0024_003C_003E8__locals8.callback?.Invoke();
			}, bKAHBIGADPL);
			return;
		}
		if (PLPHNLDMGKG == null)
		{
			CS_0024_003C_003E8__locals8.callback?.Invoke();
			return;
		}
		HLDOBNJEHCF = CS_0024_003C_003E8__locals8.callback;
		PLPHNLDMGKG.Play();
		if (Singleton<ELCLECKEIGP>.Instance.EBKNMNIPJOG())
		{
			Singleton<ELCLECKEIGP>.Instance.EOBFNPOFLIG();
		}
		GMGBEMGBALK.EAOPHKOBHBM lCHDHKPOFMB = new GMGBEMGBALK.EAOPHKOBHBM(GMGBEMGBALK.AGFDCMAILDC.LobbyWelcome, () =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.DLKEGMLOBBE();
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f);
		MLICAFOJDLO mLICAFOJDLO2 = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MLICAFOJDLO>(LODPNJFOIBN.UILobbyMainPanel);
		if (mLICAFOJDLO2 != null)
		{
			mLICAFOJDLO2.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		KIONKALNNGF(0.7f);
		CGBMGEDJEOK.GIHGGCIHBLK(30142);
	}
}

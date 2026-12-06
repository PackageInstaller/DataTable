using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using MiniGames.Bicycle;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NGNCPDILFCJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EINLFGEEMHA
	{
		public KODADNOCELN BJEDINIKPNH;

		public uint OMPKIALFHKL;

		public EINLFGEEMHA()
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
	private sealed class FOMCKGNCBMH
	{
		public BIMHIAPDNGO avg3DMetaData;

		public string stageStr;

		public NGNCPDILFCJ _003C_003E4__this;

		public Action<IMHOCDOPHBO> _003C_003E9__3;

		internal void DEPEENAPPJL()
		{
			_003C_003E4__this.NKNKNKECDHJ(avg3DMetaData, _003C_003E4__this.GHLOGIGOCEL, (IMHOCDOPHBO bs) =>
			{
				if (stageStr == "")
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
				}
				else
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: false);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: false);
				}
				avg3DMetaData.IBIDGAALIHO = false;
			});
		}

		public FOMCKGNCBMH()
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

		internal void ABEMMJJLNPC(IMHOCDOPHBO bs)
		{
			if (stageStr == "")
			{
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
			}
			else
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: false);
			}
			avg3DMetaData.IBIDGAALIHO = false;
		}
	}

	[CompilerGenerated]
	private sealed class AFJHIDNPEAH
	{
		public NGNCPDILFCJ _003C_003E4__this;

		public BIMHIAPDNGO oriAVG3DMetaData;

		public Action _003C_003E9__1;

		internal void IEAEJAMFEMO()
		{
			_003C_003E4__this.BGIENGOIMPO(_003C_003E4__this.GHLOGIGOCEL);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: true);
			}
		}

		internal void BFHLAMJAONK(BIMHIAPDNGO.EPGMMHNKFOJ info)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(_003C_003E4__this.GHLOGIGOCEL.PFGFLECNPJF);
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(oriAVG3DMetaData.BJHIGAPDGBP)
			{
				FOPAOAMGKIC = "LobbyDual"
			};
			oriAVG3DMetaData.ODHJCKIDCIC = false;
			oriAVG3DMetaData.LJBINKBABNK = false;
			bIMHIAPDNGO.ODHJCKIDCIC = true;
			bIMHIAPDNGO.OMOFLMAEAOG(oriAVG3DMetaData.IIENJIMFEAJ);
			bIMHIAPDNGO.GHLKLCGPOGA = oriAVG3DMetaData.GHLKLCGPOGA.ToList();
			bIMHIAPDNGO.OLBGFPPNGOG = oriAVG3DMetaData.OLBGFPPNGOG.ToList();
			bIMHIAPDNGO.HPPLELFEEAN = true;
			bIMHIAPDNGO.CGKAGBHOMPH = true;
			bIMHIAPDNGO.LOPKFJDJIAM = false;
			bIMHIAPDNGO.JAGIHOMJNHF(() =>
			{
				_003C_003E4__this.BGIENGOIMPO(_003C_003E4__this.GHLOGIGOCEL);
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: true);
				}
			});
			bIMHIAPDNGO.GCAEECLLDMD = true;
			if (bIMHIAPDNGO.OLBGFPPNGOG.Count == 1)
			{
				BicycleGameManager.ItemIndex = (uint)(bIMHIAPDNGO.OLBGFPPNGOG.get_Item(0) + 1);
			}
			else if (bIMHIAPDNGO.GHLKLCGPOGA.Count > 0)
			{
				BicycleGameManager.ItemIndex = bIMHIAPDNGO.GHLKLCGPOGA.get_Item(0) + 1;
			}
			Singleton<ELCLECKEIGP>.Instance.PNMNJGEOHOC(bIMHIAPDNGO);
			AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.EnableEndBlackScreen = false;
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
			Singleton<FBMILMFLJFI>.Instance.AHGFALNNMAI();
		}

		public AFJHIDNPEAH()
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
	private sealed class LEJOBOIMGLJ
	{
		public bool avgIsDay;

		public BIMHIAPDNGO dayNightMetaData;

		public NGNCPDILFCJ _003C_003E4__this;

		internal void AJAKLNIIAGM(object _)
		{
			LobbyHelper.EGGCOLENKMM((!avgIsDay) ? 1 : 0);
			Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			Singleton<ELCLECKEIGP>.Instance.BPGINKKCGEE(dayNightMetaData, "", () =>
			{
				NEJGBOMGDAO = true;
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
		}

		public LEJOBOIMGLJ()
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

		internal void KBAPDGMLDAH(object _)
		{
			NEJGBOMGDAO = false;
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
		}
	}

	private KIFAHDCJPML LDOLAPGHMPH;

	private KODADNOCELN ALJKBAOKHLI;

	private NOIEPNFADMM GHLOGIGOCEL;

	private uint AJOLKBDEEKI;

	private GameObject NKJHFEPNCEN;

	private float KGKEMAGEAHA;

	private static float EGKKBAGMHFO = 5.2f;

	private bool KPIIBPNOJAO;

	private bool CIBFAABOGKO;

	private AJKNCHEJGEA DGKOHBGDKOC;

	public static readonly string NKOPJAHAIPA = "LobbyPlotDataKey";

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private bool PKNMOBEAFIL;

	private static bool NEJGBOMGDAO;

	private uint EBGHHMIKNKK;

	public static string HPAIADEMOCE = "firstOpenPlotKey";

	private Dictionary<uint, bool> FLKHPEOCOMC = new Dictionary<uint, bool>();

	private Dictionary<uint, bool> OECJEOHEHNH = new Dictionary<uint, bool>();

	private List<uint> BBPGCBAGPAN = new List<uint>();

	private FLDOFCEJCDF OHKCIDEALPH;

	private PNBGLNAJCIB EOFDJKKNGMA;

	private PNBGLNAJCIB ELMLLHGIAMC;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button BLJOMMMLNOP;

	private Button AHPKDCHMMLK;

	private ScrollListChild FAALMOIFKAC;

	private Button GDAFPBPJKPG;

	private Image CNCEPMELENN;

	private Text ALLNCEDDPDP;

	private Text PDBODOOLDOD;

	private Text HKBFFCPCLEB;

	private ScrollListChild AFMMKGNDIPP;

	private Image FOBCCEGPHCE;

	private Text OIIGEEJHMMB;

	private SuperGridScrollerController ACMHOLFIKCH;

	private Animator KNLOEPNJDIK;

	private RectTransform DLKGNKNFGEA;

	private Button CNGKLLAMINE;

	private RectTransform MIDGMIOBCEK;

	private RectTransform MHFLPMJHAPD;

	private void GOGBCGHDIJP()
	{
		uint num = BNBIEELLEML.HHDLIAPMGCE(LDOLAPGHMPH, KLDJMLMACHB.IsoDualInteraction);
		if (num == 0)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(repeatedField[i]);
			if (dataById.GMPBGOIDFEN == null || dataById.GMPBGOIDFEN.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item in dataById.GMPBGOIDFEN)
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		if (dictionary.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DualConnectDoor, null, dictionary);
		}
	}

	[CompilerGenerated]
	private void KKHCKCKIKPH(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: false);
		DGKOHBGDKOC?.OFCHJEBIIKP();
		DGKOHBGDKOC?.CMDIPCEEPHO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomModelLoaded, ONEEAHCOMIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, OLHKPINNIDP);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.CLNMNLBBOLE();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.BLPDIPMOJAA(ALJKBAOKHLI);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41607u, ILIAFGBJKCO);
		UnityEngine.Object.Destroy(NKJHFEPNCEN);
	}

	[CompilerGenerated]
	private void CMJNMJADPCM()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: true);
		DitherSetting ditherSetting = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GHLOGIGOCEL.PFGFLECNPJF).LLJMDMEOLKJ.GGIKAPJFCNL<DitherSetting>();
		if (ditherSetting != null)
		{
			ditherSetting.OGAJPHOPEJG();
		}
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!CIBFAABOGKO)
			{
				AGEADCIAANH(GHLOGIGOCEL, 0u);
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(BLJOMMMLNOP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IDJEDIPGHHG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CNGKLLAMINE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AHPIKLDDPGC();
		};
	}

	private bool DNNAOFGBNHE(uint BHOGADKFOCF)
	{
		return !HOMJKCMHFCE.LCKCNCHCODK(BHOGADKFOCF, HOMJKCMHFCE.AMIMOHLAOML.LobbyIsoDualInteraction);
	}

	private void DODJAFFGIPK(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Not a type handle*/;
	}

	private void OLHKPINNIDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	[CompilerGenerated]
	private void CCOIJABHMHP(object BPHHALPPCME)
	{
		GOGBCGHDIJP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		BLJOMMMLNOP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChange");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CNCEPMELENN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FurnitureIcon");
		ALLNCEDDPDP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FurnitureName");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		AFMMKGNDIPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpConditionList");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		OIIGEEJHMMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RoomName");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		CNGKLLAMINE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDetails");
		MIDGMIOBCEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipB");
		MHFLPMJHAPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TipT");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		IPNFKGMIGKJ();
		MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, OLHKPINNIDP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomModelLoaded, ONEEAHCOMIJ);
		KPIIBPNOJAO = true;
		NEJGBOMGDAO = false;
		Singleton<MessageSystemEx>.Instance.AddListener(41607u, ILIAFGBJKCO);
		NKJHFEPNCEN = new GameObject();
		CIBFAABOGKO = true;
	}

	private void HMCMOKAKCLK(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		if (!(FJBGLHBOJJI.DMLAAAJAFLL is FLDOFCEJCDF fLDOFCEJCDF))
		{
			return;
		}
		if (LMOJOLOLOCJ < BBPGCBAGPAN.Count)
		{
			uint num = BBPGCBAGPAN.get_Item(LMOJOLOLOCJ);
			NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(num);
			fLDOFCEJCDF?.PKBKGFGNFBL(dataById, FLKHPEOCOMC.get_Item(num), BCJJIPCBBEC);
			fLDOFCEJCDF?.CBIPHMHCHHI(AJOLKBDEEKI != 0 && dataById.PFGFLECNPJF == AJOLKBDEEKI);
			FBFCHIFCLBO(dataById.IHCHOJFOAAJ);
			if (OHKCIDEALPH == null || OHKCIDEALPH == fLDOFCEJCDF)
			{
				HCCMCICOILE(fLDOFCEJCDF);
			}
		}
		else
		{
			fLDOFCEJCDF.NBOILJEKBNC();
		}
	}

	private void OHHFNOKKFBA(int DCCBKCJCAGN, BIMHIAPDNGO EIEOKOFKCDP)
	{
		AFJHIDNPEAH CS_0024_003C_003E8__locals12 = new AFJHIDNPEAH();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.oriAVG3DMetaData = EIEOKOFKCDP;
		if (EKLBHDIJDAD() != OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02)
		{
			return;
		}
		CS_0024_003C_003E8__locals12.oriAVG3DMetaData.IEIOOBBAIJF = (BIMHIAPDNGO.EPGMMHNKFOJ info) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(CS_0024_003C_003E8__locals12._003C_003E4__this.GHLOGIGOCEL.PFGFLECNPJF);
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(CS_0024_003C_003E8__locals12.oriAVG3DMetaData.BJHIGAPDGBP)
			{
				FOPAOAMGKIC = "LobbyDual"
			};
			CS_0024_003C_003E8__locals12.oriAVG3DMetaData.ODHJCKIDCIC = false;
			CS_0024_003C_003E8__locals12.oriAVG3DMetaData.LJBINKBABNK = false;
			bIMHIAPDNGO.ODHJCKIDCIC = true;
			bIMHIAPDNGO.OMOFLMAEAOG(CS_0024_003C_003E8__locals12.oriAVG3DMetaData.IIENJIMFEAJ);
			bIMHIAPDNGO.GHLKLCGPOGA = CS_0024_003C_003E8__locals12.oriAVG3DMetaData.GHLKLCGPOGA.ToList();
			bIMHIAPDNGO.OLBGFPPNGOG = CS_0024_003C_003E8__locals12.oriAVG3DMetaData.OLBGFPPNGOG.ToList();
			bIMHIAPDNGO.HPPLELFEEAN = true;
			bIMHIAPDNGO.CGKAGBHOMPH = true;
			bIMHIAPDNGO.LOPKFJDJIAM = false;
			bIMHIAPDNGO.JAGIHOMJNHF(() =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.BGIENGOIMPO(CS_0024_003C_003E8__locals12._003C_003E4__this.GHLOGIGOCEL);
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: true);
				}
			});
			bIMHIAPDNGO.GCAEECLLDMD = true;
			if (bIMHIAPDNGO.OLBGFPPNGOG.Count == 1)
			{
				BicycleGameManager.ItemIndex = (uint)(bIMHIAPDNGO.OLBGFPPNGOG.get_Item(0) + 1);
			}
			else if (bIMHIAPDNGO.GHLKLCGPOGA.Count > 0)
			{
				BicycleGameManager.ItemIndex = bIMHIAPDNGO.GHLKLCGPOGA.get_Item(0) + 1;
			}
			Singleton<ELCLECKEIGP>.Instance.PNMNJGEOHOC(bIMHIAPDNGO);
			AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.EnableEndBlackScreen = false;
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
			Singleton<FBMILMFLJFI>.Instance.AHGFALNNMAI();
		};
	}

	[CompilerGenerated]
	private int FOCLIAJMEJL(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		int num = ((!FLKHPEOCOMC.get_Item(MDLJCPCEJCM)) ? 2 : 0);
		int value = ((!FLKHPEOCOMC.get_Item(JNMGEKPDOCF)) ? 2 : 0);
		int num2 = ((!OECJEOHEHNH.get_Item(MDLJCPCEJCM)) ? 2 : 0);
		int value2 = ((!OECJEOHEHNH.get_Item(JNMGEKPDOCF)) ? 2 : 0);
		return num.CompareTo(value) * 4 + num2.CompareTo(value2) * 2 + MDLJCPCEJCM.CompareTo(JNMGEKPDOCF);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (KPIIBPNOJAO)
		{
			ACMHOLFIKCH.FNDPOPNPFMI = DODJAFFGIPK;
			ACMHOLFIKCH.PLPAJEHLGFB = HMCMOKAKCLK;
			int cCFNJIAIHMB = ((BBPGCBAGPAN.Count > 5) ? BBPGCBAGPAN.Count : 5);
			ACMHOLFIKCH.FHFAPLPACHG(cCFNJIAIHMB);
			ACMHOLFIKCH.OOBMAFNFHCM();
			ACMHOLFIKCH.GetComponent<ScrollRect>().onValueChanged.AddListener(GJGBLDKDAJI);
			KPIIBPNOJAO = false;
			GJGBLDKDAJI(Vector2.zero);
			DGKOHBGDKOC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				GOGBCGHDIJP();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
			});
		}
		else
		{
			GEKOHKNOFAM();
			ACMHOLFIKCH.OOBMAFNFHCM();
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
		DLODMMBEMDK(NGADOECMJMP: true);
		PKNMOBEAFIL = false;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		CIBFAABOGKO = true;
	}

	[CompilerGenerated]
	private void LJMLHJDBNOH(GameObject PJIBLJBPEAO)
	{
		AHPIKLDDPGC();
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		CIBFAABOGKO = false;
		if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.PKDGPAJBEAC)
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
		}
	}

	[CompilerGenerated]
	private void KDFOHPEDECP()
	{
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(ALJKBAOKHLI.JNDFOMBONDE, KLDJMLMACHB.IsoDualInteraction);
		PCGAMLDNAKI(GHLOGIGOCEL.IHCHOJFOAAJ);
		string[] array = GHLOGIGOCEL.JPDPPELEEBB.Split(',');
		float mEEPBPJJGMN = 0f;
		if (array.Length == 2)
		{
			float.Parse(array[0]);
			mEEPBPJJGMN = float.Parse(array[1]);
		}
		KGKEMAGEAHA = FAACJNEEKPB.FGPAGJDCKDG();
		FAACJNEEKPB.EJEGKPANDLI(mEEPBPJJGMN);
	}

	private void BFHJFJAJPAC()
	{
		if (!PKNMOBEAFIL)
		{
			return;
		}
		PKNMOBEAFIL = false;
		NEJGBOMGDAO = true;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GHLOGIGOCEL.NONLFBHJEGI);
		if (dataById != null && dataById.FJOHFBDLKDH != null && dataById.FJOHFBDLKDH.Length > 0)
		{
			FOMCKGNCBMH CS_0024_003C_003E8__locals20 = new FOMCKGNCBMH();
			CS_0024_003C_003E8__locals20._003C_003E4__this = this;
			int num = dataById.FJOHFBDLKDH[0];
			CS_0024_003C_003E8__locals20.avg3DMetaData = new BIMHIAPDNGO((uint)num)
			{
				FOPAOAMGKIC = "LobbyDual"
			};
			CS_0024_003C_003E8__locals20.stageStr = "";
			if (EBGHHMIKNKK != 0)
			{
				CS_0024_003C_003E8__locals20.stageStr = LKPKEOCIFAI.OOADFNOPMBA.GetDataById(EBGHHMIKNKK).AHCFNPDFKIC;
			}
			CS_0024_003C_003E8__locals20.avg3DMetaData.HPPLELFEEAN = true;
			CS_0024_003C_003E8__locals20.avg3DMetaData.CGKAGBHOMPH = true;
			CS_0024_003C_003E8__locals20.avg3DMetaData.LOPKFJDJIAM = false;
			CS_0024_003C_003E8__locals20.avg3DMetaData.GHLKLCGPOGA.Clear();
			CS_0024_003C_003E8__locals20.avg3DMetaData.GHLKLCGPOGA.AddRange(Singleton<BMJJNJKOHMM>.Instance.PPEFCBHADIC(num));
			CS_0024_003C_003E8__locals20.avg3DMetaData.MEKHENNLJOD(() =>
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.NKNKNKECDHJ(CS_0024_003C_003E8__locals20.avg3DMetaData, CS_0024_003C_003E8__locals20._003C_003E4__this.GHLOGIGOCEL, (IMHOCDOPHBO bs) =>
				{
					if (CS_0024_003C_003E8__locals20.stageStr == "")
					{
						Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lobby);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
					}
					else
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: false);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: false);
					}
					CS_0024_003C_003E8__locals20.avg3DMetaData.IBIDGAALIHO = false;
				});
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GHLOGIGOCEL.PFGFLECNPJF);
			CS_0024_003C_003E8__locals20.avg3DMetaData.AOGMLPPEDNC(() =>
			{
				Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(ALJKBAOKHLI.JNDFOMBONDE, KLDJMLMACHB.IsoDualInteraction);
				PCGAMLDNAKI(GHLOGIGOCEL.IHCHOJFOAAJ);
				string[] array = GHLOGIGOCEL.JPDPPELEEBB.Split(',');
				float mEEPBPJJGMN = 0f;
				if (array.Length == 2)
				{
					float.Parse(array[0]);
					mEEPBPJJGMN = float.Parse(array[1]);
				}
				KGKEMAGEAHA = FAACJNEEKPB.FGPAGJDCKDG();
				FAACJNEEKPB.EJEGKPANDLI(mEEPBPJJGMN);
			});
			CS_0024_003C_003E8__locals20.avg3DMetaData.JAGIHOMJNHF(() =>
			{
				BGIENGOIMPO(GHLOGIGOCEL);
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: true);
				}
				FAACJNEEKPB.EJEGKPANDLI(KGKEMAGEAHA);
			});
			DBNJFMLBKFA(CS_0024_003C_003E8__locals20.avg3DMetaData);
			CCJIHBLELGJ(CS_0024_003C_003E8__locals20.avg3DMetaData, CS_0024_003C_003E8__locals20.stageStr);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.CLNMNLBBOLE();
	}

	private void BGIENGOIMPO(NOIEPNFADMM KIHBGHPNPDC)
	{
		if (KIHBGHPNPDC != null && Enum.IsDefined(typeof(OPAIOHOAACK), KIHBGHPNPDC.AFBKCJNPEDL))
		{
			OPAIOHOAACK iHDOLLGDFEG = (OPAIOHOAACK)Enum.Parse(typeof(OPAIOHOAACK), KIHBGHPNPDC.AFBKCJNPEDL);
			Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(iHDOLLGDFEG);
		}
	}

	private void FBFCHIFCLBO(uint IHCHOJFOAAJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(NKOPJAHAIPA + IHCHOJFOAAJ, 1);
	}

	public NGNCPDILFCJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = false;
		IMMLLBMFILL = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM is EINLFGEEMHA eINLFGEEMHA)
		{
			ALJKBAOKHLI = eINLFGEEMHA.BJEDINIKPNH;
			LDOLAPGHMPH = ALJKBAOKHLI.JNDFOMBONDE;
		}
	}

	private void GEKOHKNOFAM()
	{
		NOIEPNFADMM nOIEPNFADMM = OHKCIDEALPH.COCHMNAMING;
		bool flag = nOIEPNFADMM.PKKACPLBJDE != 0;
		bool flag2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nOIEPNFADMM.PFGFLECNPJF) != null;
		bool flag3 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(nOIEPNFADMM.OPCDNGHFMDE) || !flag;
		bool flag4 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(nOIEPNFADMM.NONLFBHJEGI);
		if (EOFDJKKNGMA == null || ELMLLHGIAMC == null)
		{
			AFMMKGNDIPP.PNIJEOPHBEE();
			ELMLLHGIAMC = new PNBGLNAJCIB(AFMMKGNDIPP.JBJILGPFMHJ());
			EOFDJKKNGMA = new PNBGLNAJCIB(AFMMKGNDIPP.JBJILGPFMHJ());
		}
		if (flag)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nOIEPNFADMM.PKKACPLBJDE);
			ELMLLHGIAMC.LOMHLJLCIDK(dataById.LOFOELMBDBM.EFBNCCHMFCE, flag3);
		}
		ELMLLHGIAMC.IIOABMACGMK.KJKHOEOBEPE(flag);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nOIEPNFADMM.NONLFBHJEGI);
		EOFDJKKNGMA.LOMHLJLCIDK(dataById2.LOFOELMBDBM.EFBNCCHMFCE, flag4);
		AFMMKGNDIPP.KJKHOEOBEPE(flag2);
		LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(ALJKBAOKHLI.FCPGFIFHLFO);
		CNCEPMELENN.sprite = APCFNMEIDEM.HGJMPLEJCPI(dataById3.JPNDGMNCILK);
		ALLNCEDDPDP.text = dataById3.FOPCBDDHLAB.EFBNCCHMFCE;
		NGGBAOMODNK dataById4 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(ALJKBAOKHLI.FGGOFDJBDKM);
		OIIGEEJHMMB.text = dataById4.NAIMIILIFKG.EFBNCCHMFCE;
		HKBFFCPCLEB.text = JPKBLHJDOAI.MEKONCAOKFG(nOIEPNFADMM.CAJMEGLAOPE);
		PDBODOOLDOD.text = JPKBLHJDOAI.MEKONCAOKFG(nOIEPNFADMM.NCOPNCBIPHH);
		FOBCCEGPHCE.DMDCAAIMKDO(APCFNMEIDEM.FNKEFLJIMAK(nOIEPNFADMM.JDIFAAHDALI));
		bool flag5 = flag2 & flag3 & flag4;
		BLJOMMMLNOP.KJKHOEOBEPE(flag2 && !flag5);
		AHPKDCHMMLK.KJKHOEOBEPE(flag5);
		DLKGNKNFGEA.KJKHOEOBEPE(!flag2);
	}

	[CompilerGenerated]
	private void HJBBBKFCIMA()
	{
		BGIENGOIMPO(GHLOGIGOCEL);
	}

	private void NKNKNKECDHJ(BIMHIAPDNGO OCOBNKEAJOB, NOIEPNFADMM KIHBGHPNPDC, Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		if (KIHBGHPNPDC != null && Enum.IsDefined(typeof(OPAIOHOAACK), KIHBGHPNPDC.AFBKCJNPEDL))
		{
			OCOBNKEAJOB.IBIDGAALIHO = true;
			OPAIOHOAACK iHDOLLGDFEG = (OPAIOHOAACK)Enum.Parse(typeof(OPAIOHOAACK), KIHBGHPNPDC.AFBKCJNPEDL);
			Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN(iHDOLLGDFEG, NBMEINEPCOJ, JMJGIJNECIN: false);
		}
	}

	private void BCJJIPCBBEC(FLDOFCEJCDF DMLAAAJAFLL)
	{
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: false);
		OHKCIDEALPH = DMLAAAJAFLL;
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: true);
		GHLOGIGOCEL = DMLAAAJAFLL.COCHMNAMING;
		IMGHLAAAHKD();
		GEKOHKNOFAM();
		KNLOEPNJDIK.SetTrigger(GGKJCGLJEKO);
	}

	private void DBNJFMLBKFA(BIMHIAPDNGO OCOBNKEAJOB)
	{
		HOCIAPJBGFO dataById = LKPKEOCIFAI.ECFLMDEMPIA.GetDataById(OCOBNKEAJOB.BJHIGAPDGBP);
		if (dataById == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < dataById.MEKILAIFELI.Count; i++)
		{
			uint num2 = dataById.MEKILAIFELI[i];
			if (LKPKEOCIFAI.OOADFNOPMBA.GetDataById(num2).AOJILNDFOAJ)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			OHHFNOKKFBA(num, OCOBNKEAJOB);
		}
	}

	private void AGEADCIAANH(NOIEPNFADMM MJJDLJOKAIP, uint PAPNJOHELJJ)
	{
		if (MJJDLJOKAIP != null && PDOHBMDKNGL && !NEJGBOMGDAO)
		{
			GHLOGIGOCEL = MJJDLJOKAIP;
			uint num = MJJDLJOKAIP.PFGFLECNPJF;
			PKNMOBEAFIL = true;
			EBGHHMIKNKK = PAPNJOHELJJ;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.MCAEONPOEOJ(new List<uint> { num });
			uint gHBFIPLHELO = ALJKBAOKHLI.JNDFOMBONDE.ENJFAHGNLKK;
			uint num2 = GHLOGIGOCEL.OPCDNGHFMDE;
			(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(num);
			uint item = tuple.Item1;
			uint item2 = tuple.Item2;
			uint mKLADNKPGNO = ((num2 == item) ? item2 : 0u);
			if (GHLOGIGOCEL.PKKACPLBJDE == 0 && !Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(GHLOGIGOCEL.OPCDNGHFMDE))
			{
				num2 = item;
				mKLADNKPGNO = item2;
			}
			Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(num, gHBFIPLHELO, num2, mKLADNKPGNO, BFHJFJAJPAC, FJCGEGLFAMI: false, AMFICNDPLML: true, MGFANELHGJO: true);
		}
	}

	[CompilerGenerated]
	private void BHBAMGNDGDP(GameObject PJIBLJBPEAO)
	{
		if (!CIBFAABOGKO)
		{
			AGEADCIAANH(GHLOGIGOCEL, 0u);
		}
	}

	private void ILIAFGBJKCO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(GHLOGIGOCEL.OPCDNGHFMDE);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GHLOGIGOCEL.PFGFLECNPJF);
		uint gHBFIPLHELO = ALJKBAOKHLI.JNDFOMBONDE.ENJFAHGNLKK;
		uint gLMHFKJLMDP = GHLOGIGOCEL.PFGFLECNPJF;
		if (flag)
		{
			BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(gLMHFKJLMDP);
			uint num = eOICOPLMKAL.BOHJCMEPBHO;
			if (bIEKJCNGBCH != null)
			{
				num = bIEKJCNGBCH.ODIOMGCMBHK.DJJLILLNKDF;
			}
			if (num == GHLOGIGOCEL.OPCDNGHFMDE)
			{
				Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(gLMHFKJLMDP, gHBFIPLHELO, GHLOGIGOCEL.OPCDNGHFMDE, eOICOPLMKAL.GPACFMHGKKJ, null, FJCGEGLFAMI: false, AMFICNDPLML: true, MGFANELHGJO: true);
			}
		}
	}

	[CompilerGenerated]
	private void IBDGALABNFJ(GameObject PJIBLJBPEAO)
	{
		IDJEDIPGHHG();
	}

	[CompilerGenerated]
	private void PPGBGPGLMIC()
	{
		BGIENGOIMPO(GHLOGIGOCEL);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: true);
		}
		FAACJNEEKPB.EJEGKPANDLI(KGKEMAGEAHA);
	}

	private void IDJEDIPGHHG()
	{
		NOIEPNFADMM nOIEPNFADMM = OHKCIDEALPH.COCHMNAMING;
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(nOIEPNFADMM.PFGFLECNPJF) != null)
		{
			HGLEPJLHBAI.BOOIECFCHBG bOOIECFCHBG = new HGLEPJLHBAI.BOOIECFCHBG();
			bOOIECFCHBG.OMPKIALFHKL = OHKCIDEALPH.COCHMNAMING.PFGFLECNPJF;
			bOOIECFCHBG.DCMOEJEFPBL = BBPGCBAGPAN;
			bOOIECFCHBG.GKIHLOFIBPP = ALJKBAOKHLI;
			bOOIECFCHBG.CAJJPCKDJLG = AGEADCIAANH;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrUnlockActionDialog, bOOIECFCHBG);
		}
		else
		{
			PDOCNHDPILG.LMNJKPJOPIG(800118);
		}
	}

	private void ONEEAHCOMIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BFHJFJAJPAC();
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		DLODMMBEMDK(NGADOECMJMP: true);
		if (iNLAKKOIMAP == null || !(iNLAKKOIMAP.FOPAOAMGKIC == "LobbyDual"))
		{
			return;
		}
		Singleton<BMJJNJKOHMM>.Instance.EKKFPACFJGE(iNLAKKOIMAP.IIENJIMFEAJ, iNLAKKOIMAP.CDNHHGCEBPD);
		NEJGBOMGDAO = false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: false);
		uint gLMHFKJLMDP = GHLOGIGOCEL.PFGFLECNPJF;
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GHLOGIGOCEL.PFGFLECNPJF);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AGGJONELHOE(gLMHFKJLMDP))
		{
			gPDCPOHFKPD?.BGEOHDGJPOC();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.GHDKBELONEM(gLMHFKJLMDP);
		}
		else
		{
			uint gHBFIPLHELO = ALJKBAOKHLI.JNDFOMBONDE.ENJFAHGNLKK;
			uint num = GHLOGIGOCEL.OPCDNGHFMDE;
			(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(gLMHFKJLMDP);
			uint item = tuple.Item1;
			uint item2 = tuple.Item2;
			uint mKLADNKPGNO = ((num == item) ? item2 : 0u);
			if (GHLOGIGOCEL.PKKACPLBJDE == 0 && !Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(GHLOGIGOCEL.OPCDNGHFMDE))
			{
				num = item;
				mKLADNKPGNO = item2;
			}
			Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(gLMHFKJLMDP, gHBFIPLHELO, num, mKLADNKPGNO, () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: true);
				DitherSetting ditherSetting = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GHLOGIGOCEL.PFGFLECNPJF).LLJMDMEOLKJ.GGIKAPJFCNL<DitherSetting>();
				if (ditherSetting != null)
				{
					ditherSetting.OGAJPHOPEJG();
				}
			}, FJCGEGLFAMI: false, AMFICNDPLML: true, MGFANELHGJO: true);
		}
		Singleton<BMJJNJKOHMM>.Instance.EKKFPACFJGE(iNLAKKOIMAP.IIENJIMFEAJ, iNLAKKOIMAP.CDNHHGCEBPD);
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
		if (!PGCDLFJOLEL.LJKDKLIKALA(HPAIADEMOCE + GHLOGIGOCEL.IHCHOJFOAAJ))
		{
			PGCDLFJOLEL.JLMFMPLFJFL(HPAIADEMOCE + GHLOGIGOCEL.IHCHOJFOAAJ, 1);
			if (EBGHHMIKNKK == 0)
			{
				AHPIKLDDPGC();
			}
		}
	}

	private void PCGAMLDNAKI(uint IPOPMAMCKGL)
	{
		KBHEEGIJIBI sender = new KBHEEGIJIBI
		{
			HKPKIHEIFDO = IPOPMAMCKGL
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyDualStartLog, sender, null);
	}

	private void AHPIKLDDPGC()
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GHLOGIGOCEL.NONLFBHJEGI);
		if (dataById != null && dataById.FJOHFBDLKDH != null && dataById.FJOHFBDLKDH.Length > 0)
		{
			int pGOIBKFGLIA = dataById.FJOHFBDLKDH[0];
			CFJHFAAHOLE.CLIIIALLEJC cLIIIALLEJC = new CFJHFAAHOLE.CLIIIALLEJC();
			cLIIIALLEJC.PGOIBKFGLIA = (uint)pGOIBKFGLIA;
			cLIIIALLEJC.COCHMNAMING = GHLOGIGOCEL;
			cLIIIALLEJC.FNACMNIMDPC = AGEADCIAANH;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPlotSelectDetailsDialog, cLIIIALLEJC);
		}
	}

	private void IMGHLAAAHKD()
	{
		AHPKDCHMMLK.KJKHOEOBEPE(OHKCIDEALPH.DDFOJMHHHLA);
		BLJOMMMLNOP.KJKHOEOBEPE(!OHKCIDEALPH.ODFALBKOALN && !OHKCIDEALPH.DDFOJMHHHLA);
		CNGKLLAMINE.KJKHOEOBEPE(OHKCIDEALPH.DDFOJMHHHLA);
	}

	private void HCCMCICOILE(FLDOFCEJCDF DMLAAAJAFLL)
	{
		OHKCIDEALPH = DMLAAAJAFLL;
		OHKCIDEALPH?.CBIPHMHCHHI(AEGBDPPNNHC: true);
		GHLOGIGOCEL = DMLAAAJAFLL.COCHMNAMING;
		IMGHLAAAHKD();
		GEKOHKNOFAM();
	}

	private void CCJIHBLELGJ(BIMHIAPDNGO FPEHCHBININ, string GPCBNJNINGO)
	{
		LEJOBOIMGLJ CS_0024_003C_003E8__locals13 = new LEJOBOIMGLJ();
		CS_0024_003C_003E8__locals13.dayNightMetaData = FPEHCHBININ;
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		bool flag = CS_0024_003C_003E8__locals13.dayNightMetaData.AEMNNNLIDJP.POEAKFJMHPM == 0;
		CS_0024_003C_003E8__locals13.avgIsDay = CS_0024_003C_003E8__locals13.dayNightMetaData.AEMNNNLIDJP.POEAKFJMHPM == 1;
		bool flag2 = CS_0024_003C_003E8__locals13.dayNightMetaData.AEMNNNLIDJP.POEAKFJMHPM == 2;
		bool flag3 = LobbyHelper.ELPMFBDPLID();
		if (flag || CS_0024_003C_003E8__locals13.avgIsDay == flag3 || flag2 == !flag3)
		{
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals13.dayNightMetaData, GPCBNJNINGO);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			DLODMMBEMDK(NGADOECMJMP: false);
			return;
		}
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(CS_0024_003C_003E8__locals13.avgIsDay ? 802301 : 802302);
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(279050), fCMKJABEDAA, (object _) =>
		{
			LobbyHelper.EGGCOLENKMM((!CS_0024_003C_003E8__locals13.avgIsDay) ? 1 : 0);
			Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			Singleton<ELCLECKEIGP>.Instance.BPGINKKCGEE(CS_0024_003C_003E8__locals13.dayNightMetaData, "", () =>
			{
				NEJGBOMGDAO = true;
			});
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			CS_0024_003C_003E8__locals13._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
		}, (object _) =>
		{
			NEJGBOMGDAO = false;
			CS_0024_003C_003E8__locals13._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	private void IPNFKGMIGKJ()
	{
		uint num = BNBIEELLEML.HHDLIAPMGCE(LDOLAPGHMPH, KLDJMLMACHB.IsoDualInteraction);
		BBPGCBAGPAN.Clear();
		FLKHPEOCOMC.Clear();
		OECJEOHEHNH.Clear();
		foreach (uint item in LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num).BJHIGAPDGBP)
		{
			if (!DNNAOFGBNHE(item))
			{
				BBPGCBAGPAN.Add(item);
			}
		}
		foreach (uint item2 in BBPGCBAGPAN)
		{
			NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item2);
			bool value = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.LHMICMDKMDB) != null;
			int num2 = PGCDLFJOLEL.OOCOIBFDPPE(NKOPJAHAIPA + item2, 0);
			FLKHPEOCOMC.Add(item2, num2 == 0);
			OECJEOHEHNH.Add(item2, value);
		}
		BBPGCBAGPAN.Sort((uint MDLJCPCEJCM, uint JNMGEKPDOCF) =>
		{
			int num3 = ((!FLKHPEOCOMC.get_Item(MDLJCPCEJCM)) ? 2 : 0);
			int value2 = ((!FLKHPEOCOMC.get_Item(JNMGEKPDOCF)) ? 2 : 0);
			int num4 = ((!OECJEOHEHNH.get_Item(MDLJCPCEJCM)) ? 2 : 0);
			int value3 = ((!OECJEOHEHNH.get_Item(JNMGEKPDOCF)) ? 2 : 0);
			return num3.CompareTo(value2) * 4 + num4.CompareTo(value3) * 2 + MDLJCPCEJCM.CompareTo(JNMGEKPDOCF);
		});
	}

	private void HLKOFKAFDKK(int JPDJAPDBEJB, BIMHIAPDNGO EIEOKOFKCDP)
	{
		if (EKLBHDIJDAD() == OPAIOHOAACK.Lobby_Dual_Scene_LevaSSR02)
		{
			LoggerHelper.Info("[AVG3D] ModifyFunctionalSelection plot: " + JPDJAPDBEJB);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GHLOGIGOCEL.PFGFLECNPJF);
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(EIEOKOFKCDP.BJHIGAPDGBP)
			{
				FOPAOAMGKIC = "LobbyDual"
			};
			bIMHIAPDNGO.HPPLELFEEAN = true;
			bIMHIAPDNGO.CGKAGBHOMPH = true;
			bIMHIAPDNGO.LOPKFJDJIAM = false;
			bIMHIAPDNGO.JAGIHOMJNHF(() =>
			{
				BGIENGOIMPO(GHLOGIGOCEL);
			});
			bIMHIAPDNGO.GCAEECLLDMD = true;
			Singleton<ELCLECKEIGP>.Instance.PNMNJGEOHOC(bIMHIAPDNGO);
			AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.EnableEndBlackScreen = false;
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
			Singleton<FBMILMFLJFI>.Instance.AHGFALNNMAI();
		}
	}

	private OPAIOHOAACK EKLBHDIJDAD()
	{
		if (GHLOGIGOCEL == null)
		{
			return OPAIOHOAACK.None;
		}
		if (Enum.IsDefined(typeof(OPAIOHOAACK), GHLOGIGOCEL.AFBKCJNPEDL))
		{
			return (OPAIOHOAACK)Enum.Parse(typeof(OPAIOHOAACK), GHLOGIGOCEL.AFBKCJNPEDL);
		}
		return OPAIOHOAACK.None;
	}

	private void GJGBLDKDAJI(Vector2 HIBJHKBGELE)
	{
		int num = int.MaxValue;
		MIDGMIOBCEK.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHFLPMJHAPD.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < BBPGCBAGPAN.Count; i++)
		{
			uint key = BBPGCBAGPAN.get_Item(i);
			if (ACMHOLFIKCH.NFPCBJLKFBL(i))
			{
				num = i;
			}
			else if (FLKHPEOCOMC.get_Item(key))
			{
				if (i < num)
				{
					MIDGMIOBCEK.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				else
				{
					MHFLPMJHAPD.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
	}
}

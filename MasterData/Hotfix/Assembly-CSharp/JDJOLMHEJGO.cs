using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDJOLMHEJGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LIFDPAAMKIE
	{
		public JDJOLMHEJGO _003C_003E4__this;

		public LDLDDKKCPLH storeData;

		public uint storeId;

		internal void CPEIODDHFDI(GameObject go)
		{
			Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(storeId, _003C_003E4__this.BAGGKFHJPBG ? storeData.LCHJEDDDPLP : storeData.OLMPICICJNA, POGJDLICPKC: true);
		}

		internal void HMKLIEGLHFA(GameObject go)
		{
			_003C_003E4__this.LHCKNFDBEMK(storeData, KAAOJHDMIDH: false);
		}

		internal void MAPGHLBHFJP(GameObject go)
		{
			_003C_003E4__this.LHCKNFDBEMK(storeData, KAAOJHDMIDH: true);
		}

		public LIFDPAAMKIE()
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

	private POPLPIPDOPI GCBJDJGDFPH;

	private PJOLOJOBHBJ JNLMELJOLMH;

	private uint HALDDGIIAGJ;

	private GLJGNBHOECC IFKGGFIMDDG;

	private bool BAGGKFHJPBG = true;

	private List<LBNLMEEKMBK> IGNEFBMGKCG = new List<LBNLMEEKMBK>();

	private RectTransform LDIFFFDAIEJ;

	private NamePlateUpdateHelper FBCKANBOKOE;

	private PAJHHBEOKAA ANMKBEMKHIH;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton DIDKPAFLLDN;

	private GFButton CDOFAFGOJMG;

	private GFButton JJMAFFFGNIP;

	private GFButton OFHPKCMGIMJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private Button DLLAOGAKDIE;

	private ScrollListChild PGOOHAGAAGI;

	private RectTransform JNPAMFPAPFB;

	private GFButton PLBJEPNIECL;

	private GFButton HNCECJCGPHD;

	private GFButton GHDMDAPFCCB;

	private Image EDHJLBNGGBG;

	private RectTransform CMKLGAFEKJI;

	private Text NECEGBGMNMF;

	private Text MBKFGBHFBAO;

	private Text OHNPNPGEJAH;

	private Text OFHLAAHNBDO;

	private Image EAOPPNEGODN;

	private Image LMOJAIEHJMC;

	private RectTransform NIEIKMGILCG;

	private Button CHIGJAJLFPO;

	private RectTransform GPAJDKJLFFO;

	private ScrollListChild AHMMFECDHGH;

	private GFButton MJCMPNOJCGM;

	private Button FHJFKAMOAIG;

	private void CNHAFOPBFLF()
	{
		if (JNLMELJOLMH == null || !JNLMELJOLMH.OPNEMPPPBDM || GCBJDJGDFPH == null)
		{
			return;
		}
		foreach (LBNLMEEKMBK item in IGNEFBMGKCG)
		{
			item.CLOGBPAPLBC = GMMPPHLJNMG(item.ANMNDKFBGLL);
		}
		GCBJDJGDFPH.JCCHBOMJGDA(JNLMELJOLMH.ANMNDKFBGLL, IGNEFBMGKCG, OFAJAGCPGNG);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DIDKPAFLLDN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveArea");
		CDOFAFGOJMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Move");
		JJMAFFFGNIP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hide");
		OFHPKCMGIMJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Scale");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		DLLAOGAKDIE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnMove_PC");
		PGOOHAGAAGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpColor");
		JNPAMFPAPFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSwitch");
		PLBJEPNIECL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Money");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		EDHJLBNGGBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon_Now");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		NECEGBGMNMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNowNum");
		MBKFGBHFBAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeNum");
		OHNPNPGEJAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum1");
		OFHLAAHNBDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum2");
		EAOPPNEGODN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon1");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		NIEIKMGILCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		CHIGJAJLFPO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnEdit_PC");
		GPAJDKJLFFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNo");
		AHMMFECDHGH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_WallButtons");
		MJCMPNOJCGM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BackToFreeView");
		FHJFKAMOAIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnRotate_PC");
	}

	[CompilerGenerated]
	private void HGFFMHIFDCD(float NAPOICNDPCB)
	{
		IMMFOCGLPPD();
	}

	private void LKOHMMFMMDH(LDLDDKKCPLH FDNGKGCIFJB, bool MLHDOIKFABN)
	{
		BAGGKFHJPBG = MLHDOIKFABN;
		if (MLHDOIKFABN)
		{
			if (FDNGKGCIFJB.LCHJEDDDPLP == 0)
			{
				EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: false);
				NECEGBGMNMF.text = FDNGKGCIFJB.NPAELKKBLIA();
				NECEGBGMNMF.color = Color.white;
				MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.JOPFAHLGKHJ);
				MBKFGBHFBAO.text = FDNGKGCIFJB.KPMPIFBHACK();
			}
			else
			{
				EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: true);
				EDHJLBNGGBG.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.LCHJEDDDPLP);
				NECEGBGMNMF.text = FDNGKGCIFJB.DHOAIKPCDIK();
				bool flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(FDNGKGCIFJB.LCHJEDDDPLP, 0L) >= FDNGKGCIFJB.LJIKGLFJAPD;
				NECEGBGMNMF.color = (flag ? Color.white : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
				MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.JOPFAHLGKHJ);
				MBKFGBHFBAO.text = FDNGKGCIFJB.KPMPIFBHACK();
			}
		}
		else if (FDNGKGCIFJB.OLMPICICJNA == 0)
		{
			EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			NECEGBGMNMF.text = FDNGKGCIFJB.MDMAIPBEIOH();
			NECEGBGMNMF.color = Color.white;
			MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.OBEKMJGNOBK);
			MBKFGBHFBAO.text = FDNGKGCIFJB.OMBCFOGBHMF();
		}
		else
		{
			EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: true);
			EDHJLBNGGBG.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.OLMPICICJNA);
			NECEGBGMNMF.text = FDNGKGCIFJB.MBPJGOAIBLE();
			bool flag2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(FDNGKGCIFJB.OLMPICICJNA, 0L) >= FDNGKGCIFJB.PEADMHHFIIH;
			NECEGBGMNMF.color = (flag2 ? Color.white : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
			MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.OBEKMJGNOBK);
			MBKFGBHFBAO.text = FDNGKGCIFJB.OMBCFOGBHMF();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		bool interactable = !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ONDMAEANHEA;
		AHPKDCHMMLK.interactable = interactable;
		EFNGIBDCLCK.interactable = interactable;
		NLHEFBAELJH.interactable = interactable;
		JJMAFFFGNIP.interactable = interactable;
		OFHPKCMGIMJ.interactable = interactable;
		if (IFKGGFIMDDG == GLJGNBHOECC.Locked)
		{
			AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GPAJDKJLFFO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.NLJEKPCFGBG != null)
		{
			bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.AEELHJEDCJC;
			AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(flag);
			GPAJDKJLFFO.KJKHOEOBEPE(!flag);
		}
		else
		{
			AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GPAJDKJLFFO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void LJFBMJKMHNL()
	{
		JNLMELJOLMH = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.NLJEKPCFGBG;
		if (JNLMELJOLMH == null || !JNLMELJOLMH.OPNEMPPPBDM)
		{
			return;
		}
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(JNLMELJOLMH.FCPGFIFHLFO, ignoreEmpty: true);
		if (dataById == null || dataById.LEJCBAAFINL == 0)
		{
			return;
		}
		HALDDGIIAGJ = JNLMELJOLMH.ANMNDKFBGLL;
		IGNEFBMGKCG.Clear();
		NCKCOELMFJL dataById2 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById.LEJCBAAFINL);
		if (dataById2 != null)
		{
			foreach (uint item in dataById2.CBNANIEIDMO)
			{
				CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item);
				LBNLMEEKMBK lBNLMEEKMBK = new LBNLMEEKMBK();
				lBNLMEEKMBK.ANMNDKFBGLL = item;
				lBNLMEEKMBK.CLOGBPAPLBC = GMMPPHLJNMG(item);
				lBNLMEEKMBK.DKDGFOIHGJE = (uint)(HOMJKCMHFCE.OMFPOKKFHHO(dataById3.CICBJAGANKJ)?.IILPPJKCLIO ?? 0);
				lBNLMEEKMBK.CICPLLNPDCM = dataById3.EDCONHJIDOF;
				IGNEFBMGKCG.Add(lBNLMEEKMBK);
			}
		}
		IGNEFBMGKCG.Sort((LBNLMEEKMBK a, LBNLMEEKMBK b) => a.CICPLLNPDCM.CompareTo(b.CICPLLNPDCM));
		IGNEFBMGKCG.Insert(0, new LBNLMEEKMBK
		{
			ANMNDKFBGLL = 0u,
			CLOGBPAPLBC = GMMPPHLJNMG(0u),
			CICPLLNPDCM = 0u
		});
		if (GCBJDJGDFPH == null)
		{
			GCBJDJGDFPH = new POPLPIPDOPI(PGOOHAGAAGI.GHHMGPGKEBD());
		}
		GCBJDJGDFPH.AGHHMENBCAK(IDJOLHPECMD: true);
		GCBJDJGDFPH.JCCHBOMJGDA(HALDDGIIAGJ, IGNEFBMGKCG, OFAJAGCPGNG);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		CNHAFOPBFLF();
	}

	private AFFKAAPDEDD NBJEDCDFHAD()
	{
		PJOLOJOBHBJ pJOLOJOBHBJ = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.NLJEKPCFGBG;
		if (pJOLOJOBHBJ == null || !pJOLOJOBHBJ.EMNLNGLKPEI)
		{
			return null;
		}
		IReadOnlyDictionary<uint, AFFKAAPDEDD> readOnlyDictionary = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.JFHLFOGIKPD(pJOLOJOBHBJ.FGGOFDJBDKM);
		if (readOnlyDictionary == null || !readOnlyDictionary.TryGetValue(pJOLOJOBHBJ.IOFIAEPHKGL, out var value))
		{
			return null;
		}
		return value;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LJFBMJKMHNL();
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FKLBAKLBKGH)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<DIHHPLJBMMC>(false);
		}
		IMMFOCGLPPD();
	}

	protected override void FALCDMCOLAO()
	{
		if (FBCKANBOKOE != null)
		{
			FBCKANBOKOE.lateUpdate = null;
		}
		AHMMFECDHGH.PNIJEOPHBEE();
		LDIFFFDAIEJ = null;
		base.FALCDMCOLAO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.GOGGOFFBCEM(PLIBKCEDOMA: false);
	}

	private void FKHCAEOLGDE(uint ANMNDKFBGLL)
	{
		IFKGGFIMDDG = GMMPPHLJNMG(ANMNDKFBGLL);
		AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(IFKGGFIMDDG != GLJGNBHOECC.Locked);
		NIEIKMGILCG.KJKHOEOBEPE(IFKGGFIMDDG == GLJGNBHOECC.Locked);
		if (IFKGGFIMDDG != GLJGNBHOECC.Locked)
		{
			return;
		}
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		uint lCHBIFICKIB = 0u;
		uint num = dataById.BBHADLCJJBB;
		if (dataById.EJAINCBCOHJ != 0)
		{
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById.EJAINCBCOHJ);
			if (dataById2.APLNPAKBEMJ != 0)
			{
				dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById2.APLNPAKBEMJ);
			}
			num = dataById2?.BBHADLCJJBB ?? 0;
			lCHBIFICKIB = dataById2.EJAINCBCOHJ;
		}
		else if (dataById.EJAINCBCOHJ == 0 && dataById.EBGDFPKGDBA != 0)
		{
			uint num2 = 0u;
			HALIBMEIGFH dataById3 = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(dataById.EBGDFPKGDBA);
			if (dataById3 != null && dataById3.CBNANIEIDMO.Count > 1)
			{
				foreach (uint item in dataById3.CBNANIEIDMO)
				{
					CONDFODNIPL dataById4 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item);
					if (dataById4.EJAINCBCOHJ != 0)
					{
						num2 = dataById4.EJAINCBCOHJ;
						break;
					}
				}
			}
			if (num2 != 0)
			{
				num = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(num2)?.BBHADLCJJBB ?? 0;
				lCHBIFICKIB = num2;
			}
		}
		if (num != 0)
		{
			JELKHJJEHDL(num, lCHBIFICKIB);
		}
		else
		{
			NIEIKMGILCG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void OFAJAGCPGNG(CGPBBPIFECB OIAPNLFMIFI)
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ONDMAEANHEA)
		{
			FKHCAEOLGDE(OIAPNLFMIFI.HPDFJIDIINN.ANMNDKFBGLL);
			JNLMELJOLMH.ANMNDKFBGLL = OIAPNLFMIFI.HPDFJIDIINN.ANMNDKFBGLL;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void JELKHJJEHDL(uint KMAEHLLIODO, uint LCHBIFICKIB)
	{
		LIFDPAAMKIE CS_0024_003C_003E8__locals19 = new LIFDPAAMKIE();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.storeId = KMAEHLLIODO;
		uint iHCHOJFOAAJ = CS_0024_003C_003E8__locals19.storeId;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals19.storeId);
		if (lDLDDKKCPLH == null || !lDLDDKKCPLH.KGDOJPLMHGN())
		{
			iHCHOJFOAAJ = Singleton<ELCLECKEIGP>.Instance.LLGAEHOKBEM(CS_0024_003C_003E8__locals19.storeId);
		}
		CS_0024_003C_003E8__locals19.storeData = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ);
		if (CS_0024_003C_003E8__locals19.storeData == null)
		{
			return;
		}
		bool flag = CS_0024_003C_003E8__locals19.storeData.ECCLNGMKJJM != 0 && CS_0024_003C_003E8__locals19.storeData.NHNJCNKMKBO != 0;
		JNPAMFPAPFB.KJKHOEOBEPE(flag);
		if (flag)
		{
			PLBJEPNIECL.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.LHCKNFDBEMK(CS_0024_003C_003E8__locals19.storeData, KAAOJHDMIDH: true);
			});
			HNCECJCGPHD.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.LHCKNFDBEMK(CS_0024_003C_003E8__locals19.storeData, KAAOJHDMIDH: false);
			});
			LHCKNFDBEMK(CS_0024_003C_003E8__locals19.storeData, KAAOJHDMIDH: false);
		}
		else
		{
			LKOHMMFMMDH(CS_0024_003C_003E8__locals19.storeData, MLHDOIKFABN: true);
		}
		GHDMDAPFCCB.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(CS_0024_003C_003E8__locals19.storeId, CS_0024_003C_003E8__locals19._003C_003E4__this.BAGGKFHJPBG ? CS_0024_003C_003E8__locals19.storeData.LCHJEDDDPLP : CS_0024_003C_003E8__locals19.storeData.OLMPICICJNA, POGJDLICPKC: true);
		});
	}

	private void FEIKLIPGEEG(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.NHNNIHDMJJB();
	}

	private void LHCKNFDBEMK(LDLDDKKCPLH FDNGKGCIFJB, bool KAAOJHDMIDH)
	{
		LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.LCHJEDDDPLP);
		OFHLAAHNBDO.text = FDNGKGCIFJB.DHOAIKPCDIK();
		OFHLAAHNBDO.color = (FDNGKGCIFJB.JOPFAHLGKHJ ? BJELBPNBMGF.JPDCCPKBBJJ("ffce9f") : Color.white);
		CMKLGAFEKJI.KJKHOEOBEPE(FDNGKGCIFJB.OLMPICICJNA != 0);
		if (FDNGKGCIFJB.OLMPICICJNA != 0)
		{
			EAOPPNEGODN.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.OLMPICICJNA);
			OHNPNPGEJAH.text = FDNGKGCIFJB.MBPJGOAIBLE();
		}
		else
		{
			OHNPNPGEJAH.text = FDNGKGCIFJB.MDMAIPBEIOH();
		}
		OHNPNPGEJAH.color = (FDNGKGCIFJB.OBEKMJGNOBK ? BJELBPNBMGF.JPDCCPKBBJJ("ffce9f") : Color.white);
		PLBJEPNIECL.interactable = !KAAOJHDMIDH;
		HNCECJCGPHD.interactable = KAAOJHDMIDH;
		LKOHMMFMMDH(FDNGKGCIFJB, !KAAOJHDMIDH);
	}

	public GLJGNBHOECC GMMPPHLJNMG(uint ANMNDKFBGLL)
	{
		if (HALDDGIIAGJ == ANMNDKFBGLL)
		{
			return GLJGNBHOECC.Current;
		}
		if (ANMNDKFBGLL == 0)
		{
			return GLJGNBHOECC.HaveGot;
		}
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL, ignoreEmpty: true);
		if (dataById != null)
		{
			if (dataById.CICBJAGANKJ != 0)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) <= 0)
				{
					return GLJGNBHOECC.Locked;
				}
			}
			else if (dataById.EBGDFPKGDBA != 0)
			{
				IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.EBGDFPKGDBA);
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.CICBJAGANKJ, 0L) <= 0)
				{
					return GLJGNBHOECC.Locked;
				}
			}
			if (!Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(ANMNDKFBGLL))
			{
				return GLJGNBHOECC.HaveGot;
			}
			return GLJGNBHOECC.NewGot;
		}
		IHDMGCPOKLN dataById3 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(ANMNDKFBGLL);
		if (dataById3 != null)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.CICBJAGANKJ, 0L) <= 0)
			{
				return GLJGNBHOECC.Locked;
			}
			if (!Singleton<ELCLECKEIGP>.Instance.FDDMKHACAFN(ANMNDKFBGLL))
			{
				return GLJGNBHOECC.HaveGot;
			}
			return GLJGNBHOECC.NewGot;
		}
		return GLJGNBHOECC.None;
	}

	public JDJOLMHEJGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		GEDJJPDIMKK = true;
	}

	private void IMMFOCGLPPD()
	{
		AFFKAAPDEDD aFFKAAPDEDD = NBJEDCDFHAD();
		bool flag = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FKLBAKLBKGH;
		DIDKPAFLLDN.KJKHOEOBEPE(!flag);
		CDOFAFGOJMG.KJKHOEOBEPE(!flag);
		ANMKBEMKHIH?.AGHHMENBCAK(!flag);
		bool flag2 = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<CEEHLFGIPHO>(LODPNJFOIBN.UILobbyEditPanelV2)?.EDHGAMGAAIF ?? false;
		MJCMPNOJCGM.KJKHOEOBEPE(flag && !flag2);
		AHMMFECDHGH.KJKHOEOBEPE(aFFKAAPDEDD != null && !flag && !flag2);
		if (!((flag2 || aFFKAAPDEDD == null) | flag))
		{
			if (LDIFFFDAIEJ == null)
			{
				LDIFFFDAIEJ = (RectTransform)AHMMFECDHGH.JBJILGPFMHJ();
				RectTransform lDIFFFDAIEJ = LDIFFFDAIEJ;
				Vector2 anchorMin = (LDIFFFDAIEJ.anchorMax = new Vector2(0.5f, 0.5f));
				lDIFFFDAIEJ.anchorMin = anchorMin;
				LDIFFFDAIEJ.GetComponentInChildren<GFButton>(includeInactive: true).ABKMCKCGHPF(FJHCDFBMFCD);
			}
			Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
			Vector3 vector2 = aFFKAAPDEDD.JMMOANKCCOK + (aFFKAAPDEDD.BPCFJMHHOME * aFFKAAPDEDD.EJIPGJNPBFF.x + aFFKAAPDEDD.OFCFCINJNFK * aFFKAAPDEDD.EJIPGJNPBFF.y) * (OEOHBJGGFKH.NAHINAHLMEK * 0.5f);
			uint fCPGFIFHLFO = JDMKLIPEKKE.BFLHAAGGJGM(aFFKAAPDEDD.FELJPPCKCLO);
			Vector3 position = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(fCPGFIFHLFO)?.NIDCENICJGO()?.position ?? vector2;
			Vector3 vector3 = camera.WorldToViewportPoint(position);
			bool flag3 = vector3.z > 0f && vector3.x > 0f && vector3.x < 1f && vector3.y > 0f && vector3.y < 1f && Vector3.Dot(camera.transform.position - vector2, aFFKAAPDEDD.KNKFIMGAHNG) > 0f;
			LDIFFFDAIEJ.KJKHOEOBEPE(flag3);
			if (flag3)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)AHMMFECDHGH.transform, camera.WorldToScreenPoint(vector2), Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
				LDIFFFDAIEJ.anchoredPosition = localPoint;
			}
		}
	}

	private void FJHCDFBMFCD()
	{
		AFFKAAPDEDD aFFKAAPDEDD = NBJEDCDFHAD();
		if (aFFKAAPDEDD != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<MMACELLHDNP>(aFFKAAPDEDD);
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ONDMAEANHEA)
		{
			OBBAHOMKLNP();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AHMMFECDHGH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJCMPNOJCGM.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJCMPNOJCGM.ABKMCKCGHPF(() =>
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FKLBAKLBKGH)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<DIHHPLJBMMC>(true);
			}
		});
		FBCKANBOKOE = EBPOFLJGDIC.gameObject.PLEEIGGKEIJ<NamePlateUpdateHelper>();
		FBCKANBOKOE.lateUpdate = (float NAPOICNDPCB) =>
		{
			IMMFOCGLPPD();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		ButtonEventTriggerListener.GMBACJEEACH(JJMAFFFGNIP).onClick = FEIKLIPGEEG;
		ButtonEventTriggerListener.GMBACJEEACH(OFHPKCMGIMJ).onClick = ALPPGJJMPGJ;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			ANMKBEMKHIH = new PAJHHBEOKAA(DLLAOGAKDIE.transform);
			ANMKBEMKHIH.LMPAAOHKEHE();
			ANMKBEMKHIH.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(810168));
			ANMKBEMKHIH.AGHHMENBCAK(IDJOLHPECMD: true);
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(FHJFKAMOAIG.transform);
			pAJHHBEOKAA.NHAONKJBFNO("R");
			pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(810114));
			pAJHHBEOKAA.AGHHMENBCAK(IDJOLHPECMD: true);
			PJOLOJOBHBJ pJOLOJOBHBJ = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.NLJEKPCFGBG;
			if (pJOLOJOBHBJ != null && (pJOLOJOBHBJ.DIFPDBHBDAA != 0 || pJOLOJOBHBJ.IBABPPPKDJB == MLNEPHKNBIG.WallOrnament))
			{
				CHIGJAJLFPO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				PAJHHBEOKAA pAJHHBEOKAA2 = new PAJHHBEOKAA(CHIGJAJLFPO.transform);
				pAJHHBEOKAA2.HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse4"));
				pAJHHBEOKAA2.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(810169));
				pAJHHBEOKAA2.AGHHMENBCAK(IDJOLHPECMD: true);
			}
			else
			{
				CHIGJAJLFPO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void ALPPGJJMPGJ(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.AINFPDOBEKD();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.OJHJMOMDMGM();
	}
}

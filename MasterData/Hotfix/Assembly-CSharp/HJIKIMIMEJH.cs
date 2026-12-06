using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJIKIMIMEJH
{
	[CompilerGenerated]
	private sealed class FHPBMAGMMDO
	{
		public PGCEMCDNEJI data;

		internal void IONALCKIEOG(GameObject o)
		{
			Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE(data.HFECNFHCGGM);
		}

		public FHPBMAGMMDO()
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
	private sealed class EKGCNJONGEB
	{
		public HJIKIMIMEJH _003C_003E4__this;

		public string icon;

		internal void PBFGLMKFECF(string s, Object o, object arg)
		{
			if (o != null)
			{
				_003C_003E4__this.LAPLMAKOKHJ.sprite = o as Sprite;
			}
			else
			{
				_003C_003E4__this.LAPLMAKOKHJ.sprite = APCFNMEIDEM.LHBOAKNAHIG(icon);
			}
			_003C_003E4__this.LAPLMAKOKHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}

		public EKGCNJONGEB()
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
	private sealed class KOAFBLMGKJI
	{
		public PCODPEIDJAH gunData;

		public EKGCNJONGEB CS_0024_003C_003E8__locals1;

		internal void KMIJGAEMIFD(string s, Object o, object arg)
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.IMOFFHDIEAB.sprite = o as Sprite;
			}
			else
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.IMOFFHDIEAB.sprite = APCFNMEIDEM.KDGEMOJPHDK(gunData.CLPIBAHMDDP);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.IMOFFHDIEAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}

		public KOAFBLMGKJI()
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
	private sealed class DFOPMBFLCKI
	{
		public uint transId;

		public uint transNum;

		public HJIKIMIMEJH _003C_003E4__this;

		public DFOPMBFLCKI()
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
	private sealed class BEPAGNKPFGN
	{
		public MJHJCPICCOD comItem;

		public DFOPMBFLCKI CS_0024_003C_003E8__locals1;

		public BEPAGNKPFGN()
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

		internal void IOFFMPBOJLO(object o)
		{
			Animator component = comItem.IGPGPFPFPKL().GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger("FadeIn");
			}
			Transform transform = comItem.IGPGPFPFPKL().Find("GashaponCardDisplayItem_Conversion");
			if (transform != null)
			{
				transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.CNDBJDLPEDJ = null;
		}

		internal void JNGHLPNCLEG(object o)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals1.transId);
			comItem.AGBIEHDPONB(dataById, (int)CS_0024_003C_003E8__locals1.transNum, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			CS_0024_003C_003E8__locals1._003C_003E4__this.FEGPGCAIJKL = null;
		}
	}

	private PGCEMCDNEJI DMLAAAJAFLL;

	public int JGHOMMNALCB;

	private OIJFLKHENML LIBJHDKCLGM;

	private AJKNCHEJGEA CNDBJDLPEDJ;

	private AJKNCHEJGEA FEGPGCAIJKL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Image IMOFFHDIEAB;

	private Image NKBPHPBLOBB;

	private Image LAPLMAKOKHJ;

	private RectTransform DCHKHDIFMGF;

	private RectTransform ENAJDKGBOKF;

	private RectTransform OIIKMBDDICC;

	private RectTransform HMLDEHHIKGO;

	private RectTransform HIKGKINGCHD;

	private RectTransform KCMNPAAHEEN;

	private RectTransform IELPKPBMEJP;

	private RectTransform DDKJEHBNIIB;

	private RectTransform KFNGKILPOML;

	private RectTransform BOEJPKGECMD;

	private Image KBGJNDJIPAD;

	private RectTransform CKEHIKIBBNK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		IMOFFHDIEAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Character");
		NKBPHPBLOBB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityFrame");
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		DCHKHDIFMGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_New");
		ENAJDKGBOKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Again");
		OIIKMBDDICC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AgainItem");
		HMLDEHHIKGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Character");
		HIKGKINGCHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDuty");
		KCMNPAAHEEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpElement");
		IELPKPBMEJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewTag");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		KFNGKILPOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weapon");
		BOEJPKGECMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cast");
		KBGJNDJIPAD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DutyIcon");
		CKEHIKIBBNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpElement2");
	}

	public void MHEEICBDOEE()
	{
		if (CNDBJDLPEDJ != null)
		{
			CNDBJDLPEDJ.OFCHJEBIIKP();
			CNDBJDLPEDJ = null;
		}
		if (FEGPGCAIJKL != null)
		{
			FEGPGCAIJKL.OFCHJEBIIKP();
			FEGPGCAIJKL = null;
		}
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HJIKIMIMEJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void HJHOEAPPLPG()
	{
		if (DMLAAAJAFLL.MBDABOECGJH == 0)
		{
			DFOPMBFLCKI dFOPMBFLCKI = new DFOPMBFLCKI();
			dFOPMBFLCKI._003C_003E4__this = this;
			ENAJDKGBOKF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			IELPKPBMEJP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			dFOPMBFLCKI.transId = 0u;
			dFOPMBFLCKI.transNum = 0u;
			foreach (KeyValuePair<uint, uint> item in DMLAAAJAFLL.EMFJIGCCBJK)
			{
				dFOPMBFLCKI.transId = item.Key;
				dFOPMBFLCKI.transNum = item.Value;
			}
			ScrollListChild component = OIIKMBDDICC.GetComponent<ScrollListChild>();
			foreach (KeyValuePair<uint, uint> item2 in DMLAAAJAFLL.MHKEFAALEGD)
			{
				if (!(component != null))
				{
					continue;
				}
				BEPAGNKPFGN CS_0024_003C_003E8__locals12 = new BEPAGNKPFGN();
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = dFOPMBFLCKI;
				Transform iIHMKDNGOAA = component.GHHMGPGKEBD();
				CS_0024_003C_003E8__locals12.comItem = new MJHJCPICCOD(iIHMKDNGOAA);
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.Key);
				CS_0024_003C_003E8__locals12.comItem.AGBIEHDPONB(dataById, (int)item2.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, CS_0024_003C_003E8__locals12.comItem.HOODHEPCCMM, null, PPMBNIEFEDN.Common_R3);
				if (CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.transId == 0)
				{
					continue;
				}
				CNDBJDLPEDJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f + 0.15f * (float)JGHOMMNALCB, (object o) =>
				{
					Animator component2 = CS_0024_003C_003E8__locals12.comItem.IGPGPFPFPKL().GetComponent<Animator>();
					if (component2 != null)
					{
						component2.SetTrigger("FadeIn");
					}
					Transform transform = CS_0024_003C_003E8__locals12.comItem.IGPGPFPFPKL().Find("GashaponCardDisplayItem_Conversion");
					if (transform != null)
					{
						transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
						transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
					}
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.CNDBJDLPEDJ = null;
				});
				FEGPGCAIJKL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3.1f + 0.15f * (float)JGHOMMNALCB, (object o) =>
				{
					OIJFLKHENML dataById5 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.transId);
					CS_0024_003C_003E8__locals12.comItem.AGBIEHDPONB(dataById5, (int)CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.transNum, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.FEGPGCAIJKL = null;
				});
			}
			if (LIBJHDKCLGM.PAPJDGEPNMB == 10)
			{
				PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(LIBJHDKCLGM.FJOHFBDLKDH[0]);
				NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(pCODPEIDJAH.NLICOIEBJDC);
				KBGJNDJIPAD.sprite = APCFNMEIDEM.LHADNHFKEGP(dataById2.HJANMMINPGN);
				HIKGKINGCHD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				KCMNPAAHEEN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
			else if (LIBJHDKCLGM.PAPJDGEPNMB == 20)
			{
				HIKGKINGCHD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				KCMNPAAHEEN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				ENAJDKGBOKF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
		else
		{
			ENAJDKGBOKF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			IELPKPBMEJP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			if (LIBJHDKCLGM.PAPJDGEPNMB == 10)
			{
				PCODPEIDJAH pCODPEIDJAH2 = HOMJKCMHFCE.JCJLGIDCOMG(LIBJHDKCLGM.FJOHFBDLKDH[0]);
				NJEACMNLNFB dataById3 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(pCODPEIDJAH2.NLICOIEBJDC);
				KBGJNDJIPAD.sprite = APCFNMEIDEM.LHADNHFKEGP(dataById3.HJANMMINPGN);
				HIKGKINGCHD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				KCMNPAAHEEN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
			else if (LIBJHDKCLGM.PAPJDGEPNMB == 20)
			{
				EJNIMGOPKGL dataById4 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(LIBJHDKCLGM.FJOHFBDLKDH[0]);
				IELPKPBMEJP.gameObject.KLCJCELOAKB(Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)LIBJHDKCLGM.PAPJDGEPNMB, dataById4.IHCHOJFOAAJ, LBPHALIGJNP: true));
				HIKGKINGCHD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				KCMNPAAHEEN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, PGCEMCDNEJI DMLAAAJAFLL)
	{
		FHPBMAGMMDO CS_0024_003C_003E8__locals4 = new FHPBMAGMMDO();
		CS_0024_003C_003E8__locals4.data = DMLAAAJAFLL;
		JGHOMMNALCB = JFDBEBMJNEE;
		this.DMLAAAJAFLL = CS_0024_003C_003E8__locals4.data;
		LIBJHDKCLGM = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals4.data.HFECNFHCGGM);
		if (LIBJHDKCLGM != null)
		{
			KJIBCHGNCPB();
		}
		GFButton component = IIOABMACGMK.GetComponent<GFButton>();
		if (LIBJHDKCLGM.PAPJDGEPNMB == 10)
		{
			MHCKECCEIAH.DCCGIKDBLPO(component).onClick = (GameObject o) =>
			{
				Singleton<BAOMMGKLFOI>.Instance.NFGAIENEODE(CS_0024_003C_003E8__locals4.data.HFECNFHCGGM);
			};
		}
		else if (LIBJHDKCLGM.PAPJDGEPNMB == 20)
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(component.gameObject, LIBJHDKCLGM, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	public void GPAHFGCPCKK(int LLHOLOLDGHL)
	{
		JODIKCJCEIP.SetInteger("Color", LLHOLOLDGHL);
	}

	private void KJIBCHGNCPB()
	{
		EKGCNJONGEB CS_0024_003C_003E8__locals17 = new EKGCNJONGEB();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.icon = LIBJHDKCLGM.GPCAEFFCAME;
		IMOFFHDIEAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		LAPLMAKOKHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		if (LIBJHDKCLGM.PAPJDGEPNMB == 10)
		{
			KOAFBLMGKJI CS_0024_003C_003E8__locals13 = new KOAFBLMGKJI();
			CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals17;
			CS_0024_003C_003E8__locals13.gunData = HOMJKCMHFCE.JCJLGIDCOMG(LIBJHDKCLGM.FJOHFBDLKDH[0]);
			APCFNMEIDEM.NAPOIKEJFPP("Icon/Avatar/Avatar_Gacha_" + CS_0024_003C_003E8__locals13.gunData.CLPIBAHMDDP, (string s, Object o, object arg) =>
			{
				if (o != null)
				{
					CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1._003C_003E4__this.IMOFFHDIEAB.sprite = o as Sprite;
				}
				else
				{
					CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1._003C_003E4__this.IMOFFHDIEAB.sprite = APCFNMEIDEM.KDGEMOJPHDK(CS_0024_003C_003E8__locals13.gunData.CLPIBAHMDDP);
				}
				CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1._003C_003E4__this.IMOFFHDIEAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			});
			new PIIEKBFAJFM(CKEHIKIBBNK.GetComponent<UIContainer>().BAELAHFIHKD().transform).PKBKGFGNFBL(CS_0024_003C_003E8__locals13.gunData.FEEFMPNHIOM);
		}
		else if (LIBJHDKCLGM.PAPJDGEPNMB == 20)
		{
			APCFNMEIDEM.NAPOIKEJFPP("Icon/Weapon/" + CS_0024_003C_003E8__locals17.icon + "_1024", (string s, Object o, object arg) =>
			{
				if (o != null)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.LAPLMAKOKHJ.sprite = o as Sprite;
				}
				else
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.LAPLMAKOKHJ.sprite = APCFNMEIDEM.LHBOAKNAHIG(CS_0024_003C_003E8__locals17.icon);
				}
				CS_0024_003C_003E8__locals17._003C_003E4__this.LAPLMAKOKHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			});
		}
		JODIKCJCEIP.SetInteger("Color", LIBJHDKCLGM.LLHOLOLDGHL);
		HJHOEAPPLPG();
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Lenna.MiniGame;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCPKONMPCMM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, LGKMBNOLPKP
{
	private class CMPJFIGJHAF
	{
		public JPMLKOMOIAE BBIPLPPPFFN;

		public float FJGEBJEBPJG;

		public CMPJFIGJHAF()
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
	private sealed class AFKKILINGDL
	{
		public int min;

		public int sec;

		public GCPKONMPCMM _003C_003E4__this;

		internal void BMEEBGHHFLP(object o)
		{
			Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA + 1;
			min = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
			sec = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA >= Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN - LKPKEOCIFAI.FMPFNFEDJJM.PHGPIAOJIEN)
			{
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = "<color=#ff5e41>" + min.ToString("00") + ":" + sec.ToString("00") + "</color>";
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = OGHFECDKBND.JPDCCPKBBJJ("ff5e41");
			}
			else
			{
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = min.ToString("00") + ":" + sec.ToString("00");
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = Color.white;
			}
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA == Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN)
			{
				Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AMOHAPGEAIM);
			}
		}

		public AFKKILINGDL()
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
	private sealed class MCOGFJEMEKA
	{
		public CMPJFIGJHAF firstData;

		public GCPKONMPCMM _003C_003E4__this;

		public MCOGFJEMEKA()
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
	private sealed class DJPIKHAHAKP
	{
		public JPMLKOMOIAE item;

		public MCOGFJEMEKA CS_0024_003C_003E8__locals1;

		internal void MEEGPHIJFFM()
		{
			uint fJDAEBDFKKE = CS_0024_003C_003E8__locals1._003C_003E4__this.LACAEPKHALJ.Dequeue();
			item.HAOKOPNIJFP();
			item.PKBKGFGNFBL(fJDAEBDFKKE);
			CS_0024_003C_003E8__locals1.firstData.FJGEBJEBPJG = 0f;
		}

		public DJPIKHAHAKP()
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

	private MAILIGGMICF IOMJJOIODFH;

	private List<Transform> BHOPNJHJGIG = new List<Transform>();

	private List<Transform> KBBOBEOIFFA = new List<Transform>();

	private AJKNCHEJGEA LLLMAEJGGMD;

	private AJKNCHEJGEA GPPOCDOEIOO;

	private LuaBindingNew FIBJDCNKMFN;

	private NGBBALCMAON HNGHPAICMIA;

	private LuaBindingNew IOFDJDLEEPK;

	private LuaBindingNew INLFPEAIENB;

	private LuaBindingNew JKJPKJEPFMD;

	private uint JNBGDIEACLI = 1u;

	private uint KKGOAHLJLKN = 1u;

	private uint AEPEJBPFABH = 1u;

	private List<CODAEAABCDD> NGLAMFNPEHC = new List<CODAEAABCDD>();

	private List<LJPIDECHBCG> KNHKCIKNFBP = new List<LJPIDECHBCG>();

	private GameObject CFPHPBBHNIH;

	private PIEGPGMPLMB GEMDGMLOLHC;

	private AJKNCHEJGEA FIPHCMMAGEP;

	private int BMFCAGHBFBA;

	private KNOFINHNLHO ELKEGMCFACJ;

	private List<LJPIDECHBCG> ADMALLOLNHO = new List<LJPIDECHBCG>();

	private Queue<int> IMLPIGDFEBP = new Queue<int>();

	private LCMGDGHGFOE KENALIKMFFN;

	private List<JBCIKKMKMMK> NOKGEIJLHAN = new List<JBCIKKMKMMK>();

	private Queue<uint> LACAEPKHALJ = new Queue<uint>();

	private List<CMPJFIGJHAF> NHBFJAEEEIL = new List<CMPJFIGJHAF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text ALECGJNLLNK;

	private GFButton KEPGBCAEIPP;

	private GFButton DIDKPAFLLDN;

	private GFButton FGDIPMEJGHN;

	private ScrollListChild GODDGJANIGF;

	private RectTransform PNKIHHONPDC;

	private RectTransform JMNKPIDIBEA;

	private RectTransform DDKJEHBNIIB;

	private Image HBIICEPNCLH;

	private MiniShootJoystick JJHJPCAACPJ;

	private MiniShootJoystick KFFANPKJLOM;

	private LuaBindingNew OCAPOFNILNN;

	private LuaBindingNew FCGAKKFIPDE;

	private RectTransform PGOOGNAGKON;

	private RectTransform AICBLMBNLGD;

	private Text GAPBBEOBNKF;

	private ScrollListChild OKBCHOCOCOO;

	private ScrollListChild MOKBFNFJKLE;

	private ScrollListChild BAOJLNIGLHH;

	private void NAGPPPPAFDF(List<Transform> HGIIMIFPMCB, int DFEOLOMNKLF, Transform AGFCGOMDLIB, Transform NMMILDIJDLE)
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public void LEEPJONMOHH(int DFDGINAKJLM, int MIKJOIALAGJ)
	{
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			OBMCHEEFBLL aGLAPIMNKBO = NGLAMFNPEHC.get_Item(i).AGLAPIMNKBO;
			if (aGLAPIMNKBO.MDKNKKPMLJG == 5 && aGLAPIMNKBO.GPMBFPDHJKH[0] == DFDGINAKJLM)
			{
				NGLAMFNPEHC.get_Item(i).GACCFODAHDN(MIKJOIALAGJ);
			}
		}
	}

	private void EOOPGPMHCMD(int DFEOLOMNKLF, int CDKKKJCIMCJ)
	{
		AICBLMBNLGD.KJKHOEOBEPE(JLDANEKNAAH: false);
		PNKIHHONPDC.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAGPPPPAFDF(BHOPNJHJGIG, DFEOLOMNKLF, PNKIHHONPDC, JMNKPIDIBEA);
		NAGPPPPAFDF(KBBOBEOIFFA, CDKKKJCIMCJ, AICBLMBNLGD, JMNKPIDIBEA);
	}

	private void JFFNFMBICHP()
	{
		if (ELKEGMCFACJ == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = ELKEGMCFACJ.BJHIGAPDGBP;
		LAECBNELJDE();
		if (repeatedField.Count <= BMFCAGHBFBA)
		{
			return;
		}
		MDJHLEGLEKI dataById = LKPKEOCIFAI.CNOHMJJILFK.GetDataById(repeatedField[BMFCAGHBFBA]);
		if (dataById != null)
		{
			long num = dataById.DHKMMIGNLGM - Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA;
			if (num <= 0)
			{
				LoggerHelper.Error("EndWarning倒计时出现负数或者开始和结束时间一致了");
			}
			else
			{
				GPPOCDOEIOO = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(num, LGKGFEEBNJB);
			}
		}
	}

	private void IMPGIKHDKAN()
	{
		if (ELKEGMCFACJ == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = ELKEGMCFACJ.BJHIGAPDGBP;
		LAECBNELJDE();
		if (repeatedField.Count <= BMFCAGHBFBA)
		{
			return;
		}
		MDJHLEGLEKI dataById = LKPKEOCIFAI.CNOHMJJILFK.GetDataById(repeatedField[BMFCAGHBFBA]);
		if (dataById != null)
		{
			long num = dataById.POLIDOEFEMO - Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA;
			if (num <= 0)
			{
				LoggerHelper.Error("StartWarning倒计时出现负数或者开始和结束时间一致了");
			}
			else
			{
				GPPOCDOEIOO = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(num, PJGHFLFLMCE);
			}
		}
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	public void FDKEDBNANJA(int GOLBJICPKEE, int MPIPLOOAEOJ)
	{
		JJFIFMGOJLK(GOLBJICPKEE, MPIPLOOAEOJ);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KEPGBCAEIPP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Setting");
		DIDKPAFLLDN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveArea");
		FGDIPMEJGHN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveArea_1");
		GODDGJANIGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTips");
		PNKIHHONPDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HP");
		JMNKPIDIBEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HpList");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		JJHJPCAACPJ = EBPOFLJGDIC.GMBACJEEACH<MiniShootJoystick>("Joy_MoveArea");
		KFFANPKJLOM = EBPOFLJGDIC.GMBACJEEACH<MiniShootJoystick>("Joy_ShootArea");
		OCAPOFNILNN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLua_GrpInfo");
		FCGAKKFIPDE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLua_BuffItem");
		PGOOGNAGKON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffList");
		AICBLMBNLGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LimitHp");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		OKBCHOCOCOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_ChrTalk");
		MOKBFNFJKLE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Dir");
		BAOJLNIGLHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Danmu");
	}

	private void PJGHFLFLMCE(object BPNAMLNEDMJ = null)
	{
		FIBJDCNKMFN.KJKHOEOBEPE(JLDANEKNAAH: true);
		FIBJDCNKMFN.GMBACJEEACH<Text>("mText_Info").text = HOMJKCMHFCE.OEFJKLGKDEC(460019);
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
		JFFNFMBICHP();
	}

	private void MEPLOPMODKH()
	{
		for (int i = 0; i < NHBFJAEEEIL.Count; i++)
		{
			CMPJFIGJHAF cMPJFIGJHAF = NHBFJAEEEIL.get_Item(i);
			if (cMPJFIGJHAF.FJGEBJEBPJG >= (float)LKPKEOCIFAI.FMPFNFEDJJM.CKLNJODLDLC[1])
			{
				cMPJFIGJHAF.BBIPLPPPFFN.NAKBPBBOBFM(null);
			}
			else
			{
				cMPJFIGJHAF.FJGEBJEBPJG += Time.deltaTime;
			}
		}
		if (LACAEPKHALJ.Count <= 0)
		{
			return;
		}
		if (NHBFJAEEEIL.Count < 3)
		{
			uint fJDAEBDFKKE = LACAEPKHALJ.Dequeue();
			JPMLKOMOIAE jPMLKOMOIAE = new JPMLKOMOIAE(BAOJLNIGLHH.GHHMGPGKEBD());
			NHBFJAEEEIL.Add(new CMPJFIGJHAF
			{
				BBIPLPPPFFN = jPMLKOMOIAE,
				FJGEBJEBPJG = 0f
			});
			jPMLKOMOIAE.PKBKGFGNFBL(fJDAEBDFKKE);
			return;
		}
		MCOGFJEMEKA mCOGFJEMEKA = new MCOGFJEMEKA();
		mCOGFJEMEKA._003C_003E4__this = this;
		mCOGFJEMEKA.firstData = NHBFJAEEEIL.get_Item(0);
		if (!(mCOGFJEMEKA.firstData.FJGEBJEBPJG >= (float)LKPKEOCIFAI.FMPFNFEDJJM.CKLNJODLDLC[0]))
		{
			return;
		}
		DJPIKHAHAKP CS_0024_003C_003E8__locals12 = new DJPIKHAHAKP();
		CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = mCOGFJEMEKA;
		CS_0024_003C_003E8__locals12.item = CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.firstData.BBIPLPPPFFN;
		if (CS_0024_003C_003E8__locals12.item.ECMNJMAILOH())
		{
			uint fJDAEBDFKKE2 = LACAEPKHALJ.Dequeue();
			CS_0024_003C_003E8__locals12.item.HAOKOPNIJFP();
			CS_0024_003C_003E8__locals12.item.PKBKGFGNFBL(fJDAEBDFKKE2);
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.firstData.FJGEBJEBPJG = 0f;
			return;
		}
		CS_0024_003C_003E8__locals12.item.NAKBPBBOBFM(() =>
		{
			uint fJDAEBDFKKE3 = CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.LACAEPKHALJ.Dequeue();
			CS_0024_003C_003E8__locals12.item.HAOKOPNIJFP();
			CS_0024_003C_003E8__locals12.item.PKBKGFGNFBL(fJDAEBDFKKE3);
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.firstData.FJGEBJEBPJG = 0f;
		});
	}

	public void OFADMHEICCI(int NGNBKGPOOIK)
	{
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (NGLAMFNPEHC.get_Item(i).AGLAPIMNKBO.MDKNKKPMLJG == 4)
			{
				NGLAMFNPEHC.get_Item(i).PPPDNLEEKPE(NGNBKGPOOIK);
			}
		}
	}

	private void EAEFPKIHLJD()
	{
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(400078), JNBGDIEACLI);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LAECBNELJDE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(FICLBMKLCJH.RestartMiniShootGame, IEGCBHJKPBC);
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
		for (int i = 0; i < BHOPNJHJGIG.Count; i++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(BHOPNJHJGIG.get_Item(i));
		}
		BHOPNJHJGIG.Clear();
		for (int j = 0; j < KBBOBEOIFFA.Count; j++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(KBBOBEOIFFA.get_Item(j));
		}
		KBBOBEOIFFA.Clear();
		for (int k = 0; k < NGLAMFNPEHC.Count; k++)
		{
			NGLAMFNPEHC.get_Item(k).MHEEICBDOEE();
		}
		NGLAMFNPEHC.Clear();
		HNGHPAICMIA.NIJCKENBIHJ();
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KEPGBCAEIPP).onClick = NHCDENKNILC;
		JJHJPCAACPJ.GDCEDEJPNLN(IBDMHNIPKOL.Move);
		KFFANPKJLOM.GDCEDEJPNLN(IBDMHNIPKOL.Shoot);
	}

	public void HAPAKLGKGIA(int JDIOPLGDMBD, int INBEPFFJIJG)
	{
	}

	private void NHCDENKNILC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<LLDABKLNGOM>.Instance.ANCCLNOCFGF)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyStspShootPauseDialog);
		}
	}

	private void CIBHKKGJLFC()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(320000);
		DIDKPAFLLDN.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		FGDIPMEJGHN.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		IOFDJDLEEPK = Object.Instantiate(OCAPOFNILNN, OCAPOFNILNN.transform.parent);
		IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(460016);
		INLFPEAIENB = Object.Instantiate(OCAPOFNILNN, OCAPOFNILNN.transform.parent);
		INLFPEAIENB.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(460017);
		INLFPEAIENB.GMBACJEEACH<Text>("mText_Num").text = "0";
		JKJPKJEPFMD = Object.Instantiate(OCAPOFNILNN, OCAPOFNILNN.transform.parent);
		JKJPKJEPFMD.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(460018);
		EAEFPKIHLJD();
		OCAPOFNILNN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void DAGHJCPNICG()
	{
		LGKGFEEBNJB(null);
		BMFCAGHBFBA = 0;
		LAECBNELJDE();
		IMPGIKHDKAN();
	}

	public GCPKONMPCMM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void JGJOPCJFIDH()
	{
		base.JGJOPCJFIDH();
		if (!Singleton<LLDABKLNGOM>.Instance.ANCCLNOCFGF)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyStspShootPauseDialog);
		}
	}

	public void BDMJNEDNEBM(int IFPDFDCEJPI)
	{
		IMLPIGDFEBP.Enqueue(IFPDFDCEJPI);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		GLBNEOMEJAC();
		if (!Singleton<LLDABKLNGOM>.Instance.BJOCDONIKOC())
		{
			for (int i = 0; i < NGLAMFNPEHC.Count; i++)
			{
				NGLAMFNPEHC.get_Item(i).NKBKHDOBFOM(Time.deltaTime);
			}
			MEPLOPMODKH();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		IOMJJOIODFH = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(1034L);
		FIBJDCNKMFN = GODDGJANIGF.GHHMGPGKEBD().GetComponent<LuaBindingNew>();
		ELKEGMCFACJ = LKPKEOCIFAI.POAHFBJMMMN.GetDataById(Singleton<LLDABKLNGOM>.Instance.DBAOJAMOMGC);
		DAGHJCPNICG();
		KKGOAHLJLKN = CDLNHBMDPCC();
		Singleton<MessageSystemEx>.Instance.AddListener(FICLBMKLCJH.RestartMiniShootGame, IEGCBHJKPBC);
		CIBHKKGJLFC();
		AEPEJBPFABH = LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI).MLFBMALCFLC;
		EOOPGPMHCMD((int)IOMJJOIODFH.FNLEFMLEHNK, 0);
		JJFIFMGOJLK(0, 0);
		DBIEOIPJEMN(0);
		EKBDOEHHIKL(0);
		FIBJDCNKMFN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCGAKKFIPDE.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = 0;
		BNLOBILLBHO();
		NAEHOKCDHHC();
		HNGHPAICMIA = new NGBBALCMAON();
		HNGHPAICMIA.LPGHBBNLIFA(this, GEMDGMLOLHC);
	}

	private void LAECBNELJDE()
	{
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
	}

	private void GLBNEOMEJAC()
	{
		if (!CriWareAudioController.JGFCMPIDEGA() && KENALIKMFFN != null)
		{
			KENALIKMFFN.NAKBPBBOBFM();
		}
		if (IMLPIGDFEBP.Count > 0 && !CriWareAudioController.JGFCMPIDEGA())
		{
			int iFPDFDCEJPI = IMLPIGDFEBP.Dequeue();
			if (KENALIKMFFN == null)
			{
				KENALIKMFFN = new LCMGDGHGFOE(OKBCHOCOCOO.GHHMGPGKEBD());
			}
			KENALIKMFFN.PKBKGFGNFBL(iFPDFDCEJPI);
		}
	}

	private void IEGCBHJKPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JNBGDIEACLI = 1u;
		KKGOAHLJLKN = CDLNHBMDPCC();
		AEPEJBPFABH = LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI).MLFBMALCFLC;
		if (FIPHCMMAGEP != null)
		{
			FIPHCMMAGEP.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
		}
		DAGHJCPNICG();
		JJFIFMGOJLK(0, 0);
		DBIEOIPJEMN(0);
		EKBDOEHHIKL(0);
		JKJPKJEPFMD.GMBACJEEACH<Text>("mText_Num").text = OMMJIBKJKGE.ICMPJIKMONF;
		EAEFPKIHLJD();
		EOOPGPMHCMD((int)IOMJJOIODFH.FNLEFMLEHNK, 0);
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			NGLAMFNPEHC.get_Item(i).MHEEICBDOEE();
		}
		NGLAMFNPEHC.Clear();
		BNLOBILLBHO();
	}

	private void MGEPCCMJOFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
	}

	public void DBIEOIPJEMN(int HMJMLANKEED)
	{
		INLFPEAIENB.GMBACJEEACH<Text>("mText_Num").text = HMJMLANKEED.ToString();
		Singleton<LLDABKLNGOM>.Instance.FNKJCGMFGLF = HMJMLANKEED;
	}

	public void JOOJEAENBOE(List<Vector2> GDEJJHPFNBE)
	{
		if (NOKGEIJLHAN.Count > GDEJJHPFNBE.Count)
		{
			for (int i = GDEJJHPFNBE.Count; i < NOKGEIJLHAN.Count; i++)
			{
				NOKGEIJLHAN.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		for (int j = 0; j < GDEJJHPFNBE.Count; j++)
		{
			if (NOKGEIJLHAN.Count <= j)
			{
				JBCIKKMKMMK item = new JBCIKKMKMMK(MOKBFNFJKLE.GHHMGPGKEBD());
				NOKGEIJLHAN.Add(item);
			}
			JBCIKKMKMMK jBCIKKMKMMK = NOKGEIJLHAN.get_Item(j);
			jBCIKKMKMMK.PKBKGFGNFBL(GDEJJHPFNBE.get_Item(j));
			jBCIKKMKMMK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	public List<LJPIDECHBCG> FHFDDPKAPMB()
	{
		ADMALLOLNHO.Clear();
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (!NGLAMFNPEHC.get_Item(i).CEDIIINDDMP)
			{
				LJPIDECHBCG lJPIDECHBCG = new LJPIDECHBCG();
				lJPIDECHBCG.MCECGOJNAPA = NGLAMFNPEHC.get_Item(i).HCPOADIFHII.MCECGOJNAPA;
				lJPIDECHBCG.FMEKEKDLEIB = NGLAMFNPEHC.get_Item(i).HCPOADIFHII.FMEKEKDLEIB;
				lJPIDECHBCG.DHBFPKEJNMG = NGLAMFNPEHC.get_Item(i).LNOMBLCDEHF;
				lJPIDECHBCG.NOLFPLKOHNM = NGLAMFNPEHC.get_Item(i).NMFPAOODNBG;
				ADMALLOLNHO.Add(lJPIDECHBCG);
			}
		}
		return ADMALLOLNHO;
	}

	public void JEECHHBMPHO(LJPIDECHBCG HCPOADIFHII)
	{
		if (!LKPKEOCIFAI.GFCOCIHAIKB.GetDataById(HCPOADIFHII.MCECGOJNAPA).GJJNKLPFNPA)
		{
			return;
		}
		bool flag = false;
		int index = 0;
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (NGLAMFNPEHC.get_Item(i).HCPOADIFHII.MCECGOJNAPA == HCPOADIFHII.MCECGOJNAPA)
			{
				flag = true;
				index = i;
			}
		}
		if (!flag && HCPOADIFHII.AOJLKMGGJCD)
		{
			bool flag2 = false;
			for (int j = 0; j < NGLAMFNPEHC.Count; j++)
			{
				if (NGLAMFNPEHC.get_Item(j).CEDIIINDDMP)
				{
					CODAEAABCDD cODAEAABCDD = NGLAMFNPEHC.get_Item(j);
					cODAEAABCDD.IIOABMACGMK.SetAsLastSibling();
					flag2 = true;
					cODAEAABCDD.PKBKGFGNFBL(HCPOADIFHII);
					break;
				}
			}
			if (!flag2)
			{
				CODAEAABCDD cODAEAABCDD2 = new CODAEAABCDD(Object.Instantiate(FCGAKKFIPDE, PGOOGNAGKON).transform);
				NGLAMFNPEHC.Add(cODAEAABCDD2);
				cODAEAABCDD2.PKBKGFGNFBL(HCPOADIFHII);
				cODAEAABCDD2.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
		else if (flag)
		{
			CODAEAABCDD cODAEAABCDD3 = NGLAMFNPEHC.get_Item(index);
			if (HCPOADIFHII.AOJLKMGGJCD)
			{
				cODAEAABCDD3.PKBKGFGNFBL(HCPOADIFHII);
				return;
			}
			cODAEAABCDD3.CEDIIINDDMP = true;
			cODAEAABCDD3.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void AFKGFHLHAOA(float DFEOLOMNKLF, float CFKGIFJJKNC)
	{
		EOOPGPMHCMD((int)DFEOLOMNKLF, (int)CFKGIFJJKNC);
		if (DFEOLOMNKLF <= 0f)
		{
			Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AGCOJKGJIID);
		}
	}

	public void CFLNOIIGIGM(int HMIHMPPKAEK)
	{
		LACAEPKHALJ.Enqueue((uint)HMIHMPPKAEK);
	}

	private void NAEHOKCDHHC()
	{
		CFPHPBBHNIH = new GameObject();
		CFPHPBBHNIH.name = "TextFloatParent";
		CFPHPBBHNIH.transform.SetParent(DDKJEHBNIIB);
		CFPHPBBHNIH.transform.localScale = Vector3.one;
		CFPHPBBHNIH.transform.localPosition = Vector3.zero;
		GEMDGMLOLHC = new PIEGPGMPLMB(null);
		GEMDGMLOLHC.PKBKGFGNFBL(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, DDKJEHBNIIB, CFPHPBBHNIH.transform);
	}

	private void BNLOBILLBHO()
	{
		AFKKILINGDL CS_0024_003C_003E8__locals15 = new AFKKILINGDL();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		MGEPCCMJOFM(null);
		CS_0024_003C_003E8__locals15.min = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
		CS_0024_003C_003E8__locals15.sec = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
		IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = CS_0024_003C_003E8__locals15.min.ToString("00") + ":" + CS_0024_003C_003E8__locals15.sec.ToString("00");
		LLLMAEJGGMD = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA + 1;
			CS_0024_003C_003E8__locals15.min = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
			CS_0024_003C_003E8__locals15.sec = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA >= Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN - LKPKEOCIFAI.FMPFNFEDJJM.PHGPIAOJIEN)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = "<color=#ff5e41>" + CS_0024_003C_003E8__locals15.min.ToString("00") + ":" + CS_0024_003C_003E8__locals15.sec.ToString("00") + "</color>";
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = OGHFECDKBND.JPDCCPKBBJJ("ff5e41");
			}
			else
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = CS_0024_003C_003E8__locals15.min.ToString("00") + ":" + CS_0024_003C_003E8__locals15.sec.ToString("00");
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = Color.white;
			}
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA == Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN)
			{
				Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AMOHAPGEAIM);
			}
		}, null, Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN);
	}

	[CompilerGenerated]
	private void NNHDIPCFJPP(object BPHHALPPCME)
	{
		Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF++;
		List<int> list = new List<int>();
		List<uint> jFLFFFDNPMI = new List<uint>();
		Dictionary<EANMFCKPICK, List<int>> dLLEBNEJIMN = new Dictionary<EANMFCKPICK, List<int>>();
		ANGLGDCALJA.PDLONJBLECA(list, dLLEBNEJIMN, jFLFFFDNPMI);
		if (list.Count > 0)
		{
			Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().FKDCICCNLKE();
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyStspShootBuffSelDialog);
		}
		FIPHCMMAGEP.OFCHJEBIIKP();
		FIPHCMMAGEP = null;
	}

	public void EKBDOEHHIKL(int OAHCNFKCEAL)
	{
		OCGAJBLMNAC oCGAJBLMNAC = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
		if (oCGAJBLMNAC != null && !oCGAJBLMNAC.LADOMFNPHAO())
		{
			JKJPKJEPFMD.GMBACJEEACH<Text>("mText_Num").text = OAHCNFKCEAL.ToString();
			Singleton<LLDABKLNGOM>.Instance.NNLCPNPGPOO = OAHCNFKCEAL;
		}
	}

	public void IHFGDHGIMHD(OBPIFHLLOOA JFAFDFMNDAA)
	{
		PJGHFLFLMCE();
	}

	private void JJFIFMGOJLK(int GOLBJICPKEE, int MPIPLOOAEOJ)
	{
		while (MPIPLOOAEOJ >= AEPEJBPFABH)
		{
			JNBGDIEACLI++;
			EAEFPKIHLJD();
			Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL++;
			KEEKIBHJKDH dataById = LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI);
			if (dataById != null)
			{
				AEPEJBPFABH = dataById.MLFBMALCFLC;
			}
			else
			{
				AEPEJBPFABH = uint.MaxValue;
			}
			KKGOAHLJLKN = CDLNHBMDPCC();
		}
		uint num = KKGOAHLJLKN - (uint)((int)AEPEJBPFABH - MPIPLOOAEOJ);
		uint num2 = KKGOAHLJLKN;
		if (num2 == 0)
		{
			num2 = 1u;
		}
		HBIICEPNCLH.fillAmount = (float)num / (float)num2;
		bool flag = Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UILobbyStspShootBuffSelDialog);
		if (Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL <= 0 || flag || FIPHCMMAGEP != null)
		{
			return;
		}
		FIPHCMMAGEP = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF++;
			List<int> list = new List<int>();
			List<uint> jFLFFFDNPMI = new List<uint>();
			Dictionary<EANMFCKPICK, List<int>> dLLEBNEJIMN = new Dictionary<EANMFCKPICK, List<int>>();
			ANGLGDCALJA.PDLONJBLECA(list, dLLEBNEJIMN, jFLFFFDNPMI);
			if (list.Count > 0)
			{
				Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().FKDCICCNLKE();
				Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyStspShootBuffSelDialog);
			}
			FIPHCMMAGEP.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
		});
	}

	public void KABFGAGGGIN()
	{
	}

	private void LGKGFEEBNJB(object BPNAMLNEDMJ)
	{
		FIBJDCNKMFN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
		BMFCAGHBFBA++;
		IMPGIKHDKAN();
	}

	private uint CDLNHBMDPCC()
	{
		return (uint)(((int?)LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI)?.GOLBJICPKEE) ?? (-1));
	}

	public void CCIIHBPNODO(bool MPPODPFAKAE)
	{
		KENALIKMFFN?.GGEDAFGGFOG(MPPODPFAKAE);
	}
}

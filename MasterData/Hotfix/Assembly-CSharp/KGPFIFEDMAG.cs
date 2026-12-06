using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGPFIFEDMAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum MICAIOCOGJG
	{
		Gacha,
		SkinGacha
	}

	public class AFJLPMOOODD
	{
		public MICAIOCOGJG GNOGBJDCNBH;

		public uint BNGBDKFKIFH;

		public int PHDDELLNDNO;

		public MessageBoxAction KJLKDJOHGPB;

		public MessageBoxAction JOLABLNNLPK;

		public MessageBoxAction LDLNBGPNKMD;

		public AFJLPMOOODD(MICAIOCOGJG GNOGBJDCNBH, uint BNGBDKFKIFH, int PHDDELLNDNO, MessageBoxAction OOIGDGCLACK, MessageBoxAction GIGPFOJDCLM, MessageBoxAction AHIEMLFGBPD)
		{
			this.GNOGBJDCNBH = GNOGBJDCNBH;
			this.BNGBDKFKIFH = BNGBDKFKIFH;
			this.PHDDELLNDNO = PHDDELLNDNO;
			KJLKDJOHGPB = OOIGDGCLACK;
			JOLABLNNLPK = GIGPFOJDCLM;
			LDLNBGPNKMD = AHIEMLFGBPD;
		}
	}

	[CompilerGenerated]
	private sealed class MFCAOIEPJKM
	{
		public double diff;

		public KGPFIFEDMAG _003C_003E4__this;

		internal void ECLJGBPFHBG(object o1)
		{
			if ((double)BNGMAKOMKFF.DLLEKFKKMOH < diff)
			{
				_003C_003E4__this.JOLABLNNLPK?.Invoke(null);
				IJEJOMCEIAJ.OALOAIOFAPG(diff - (double)BNGMAKOMKFF.DLLEKFKKMOH);
				return;
			}
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)diff, (int JENJHNLHGFO) =>
			{
				if (_003C_003E4__this.LDLNBGPNKMD != null)
				{
					_003C_003E4__this.LDLNBGPNKMD(JENJHNLHGFO);
				}
			});
		}

		public MFCAOIEPJKM()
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
	private sealed class APBCNHGECDH
	{
		public KGPFIFEDMAG _003C_003E4__this;

		public KHLHEMECDPM stcData;

		internal void HDGGLGHLGPH()
		{
			_003C_003E4__this.CDIEOMKPJKJ(4u);
			string arg = stcData.LOFOELMBDBM.EFBNCCHMFCE;
			int lLHOLOLDGHL = stcData.LLHOLOLDGHL;
			PDOCNHDPILG.ECAIEABGGDH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(45023), arg), lLHOLOLDGHL);
		}

		internal void CBLCAAMCDLA()
		{
			_003C_003E4__this.CDIEOMKPJKJ(4u);
		}

		public APBCNHGECDH()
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

		internal void CHFJFLBNLHE()
		{
			_003C_003E4__this.CDIEOMKPJKJ(4u);
			GameObject gameObject = _003C_003E4__this.MLLNNPOCEDM;
			if ((object)gameObject != null)
			{
				gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			_003C_003E4__this.GJHNCCPHFDG = true;
		}
	}

	private MICAIOCOGJG GNOGBJDCNBH;

	private uint BNGBDKFKIFH;

	private int PHDDELLNDNO;

	private MessageBoxAction KJLKDJOHGPB;

	private MessageBoxAction JOLABLNNLPK;

	private MessageBoxAction LDLNBGPNKMD;

	private PPFOGGEBJNC IDPFLGLLMFL;

	private OIJFLKHENML CIFGJFNODDF;

	private double NILLEKKNNBA;

	private LDLDDKKCPLH HLIBCEHNJHK;

	private JDJKFDGCPJN GEFIEKLMCHL;

	private JDJKFDGCPJN CJHOKEMBKMF;

	private bool GJHNCCPHFDG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text MAEJBIBCOKK;

	private Text AEMLCJFLJDI;

	private Text FGAHOIFGAHH;

	private Text GAJCHKPOJOD;

	private Button GDAFPBPJKPG;

	private GFButton ODHIPBICGJH;

	private GFButton HNCECJCGPHD;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Button JBFMOOFOICK;

	private Button JGOCPJKCONC;

	private Button DOEPNICOOAI;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private Text DOAJLEEHMAH;

	private Image EFHBKKGAFDC;

	private RectTransform AIIOHDDPDCC;

	private RectTransform NLFMHDOKNOG;

	private RectTransform GHEMFKAMGKB;

	private RectTransform CMKLGAFEKJI;

	private Image GCLAMIDCKEG;

	private RectTransform NIEIKMGILCG;

	private Image LMOJAIEHJMC;

	private RectTransform DLABECIBKKA;

	private RectTransform EECDCFHJGBL;

	private RectTransform LBJAMBJGDIO;

	private RectTransform KPAMJKOGOPL;

	private Animator OGIJJHPOGNO;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void ICJMABHBHFB(object FFDCMPAHAMF)
	{
		JOLABLNNLPK?.Invoke(null);
	}

	[CompilerGenerated]
	private void DBKCNHIBKBP(object ACCGGGPIHAM)
	{
		OGIJJHPOGNO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void LNMBEHCPILP(GameObject PJIBLJBPEAO)
	{
		CDIEOMKPJKJ(2u);
		PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB = new PMFKKOLKOEO.LEAPIPKKACH(1u, 13u);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStorePanelV2, lCHDHKPOFMB);
	}

	private void GEHLLANEHBL(GameObject PJIBLJBPEAO)
	{
		OGIJJHPOGNO.SetTrigger("FadeOut");
		JMNKAHAFJKC(0.2f, (object ACCGGGPIHAM) =>
		{
			OGIJJHPOGNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	[CompilerGenerated]
	private void NAABLMMAGDJ(int JENJHNLHGFO)
	{
		KJLKDJOHGPB(JENJHNLHGFO);
	}

	[CompilerGenerated]
	private void KMKGLIGMJEJ(int JENJHNLHGFO)
	{
		if (LDLNBGPNKMD != null)
		{
			LDLNBGPNKMD(JENJHNLHGFO);
		}
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0016: Invalid comparison between I4 and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 6;
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (5f < 1.089632E-05f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = BELMFFBCGBO;
		ButtonEventTriggerListener.GMBACJEEACH(JBFMOOFOICK).onClick = GEHLLANEHBL;
		ButtonEventTriggerListener.GMBACJEEACH(ODHIPBICGJH).onClick = LNMBEHCPILP;
		ButtonEventTriggerListener.GMBACJEEACH(HNCECJCGPHD).onClick = BKCNMGOHIBG;
		IDPFLGLLMFL = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(BNGBDKFKIFH);
		if (IDPFLGLLMFL != null)
		{
			CIFGJFNODDF = HOMJKCMHFCE.OMFPOKKFHHO(IDPFLGLLMFL.HJIEKEMOAPE);
			string value = "-";
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CIFGJFNODDF.CGAJBPEBJML);
			if (lDLDDKKCPLH != null)
			{
				value = lDLDDKKCPLH.LJIKGLFJAPD.ToString();
			}
			else
			{
				LoggerHelper.Error("未知的商品ID：" + CIFGJFNODDF.CGAJBPEBJML + "!!");
			}
			NILLEKKNNBA = Convert.ToDouble(value) * (double)PHDDELLNDNO;
			string format = HOMJKCMHFCE.OEFJKLGKDEC(450095);
			uint num = ((GNOGBJDCNBH == MICAIOCOGJG.Gacha) ? 1u : 10u);
			string text = string.Format(format, NILLEKKNNBA, HOMJKCMHFCE.OMFPOKKFHHO(num).LOFOELMBDBM.EFBNCCHMFCE, PHDDELLNDNO, CIFGJFNODDF.LOFOELMBDBM.EFBNCCHMFCE);
			DOAJLEEHMAH.text = text;
			KEJFBFNAADL();
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		if (CIFGJFNODDF == null)
		{
			JOLABLNNLPK?.Invoke(null);
			return;
		}
		if (GNOGBJDCNBH == MICAIOCOGJG.Gacha)
		{
			double num = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
			if (num < NILLEKKNNBA)
			{
				MFCAOIEPJKM CS_0024_003C_003E8__locals9 = new MFCAOIEPJKM();
				CS_0024_003C_003E8__locals9._003C_003E4__this = this;
				CS_0024_003C_003E8__locals9.diff = NILLEKKNNBA - num;
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107089), CS_0024_003C_003E8__locals9.diff, PHDDELLNDNO, CIFGJFNODDF.LOFOELMBDBM.EFBNCCHMFCE), null, (object o1) =>
				{
					if ((double)BNGMAKOMKFF.DLLEKFKKMOH < CS_0024_003C_003E8__locals9.diff)
					{
						CS_0024_003C_003E8__locals9._003C_003E4__this.JOLABLNNLPK?.Invoke(null);
						IJEJOMCEIAJ.OALOAIOFAPG(CS_0024_003C_003E8__locals9.diff - (double)BNGMAKOMKFF.DLLEKFKKMOH);
					}
					else
					{
						Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)CS_0024_003C_003E8__locals9.diff, (int JENJHNLHGFO) =>
						{
							if (CS_0024_003C_003E8__locals9._003C_003E4__this.LDLNBGPNKMD != null)
							{
								CS_0024_003C_003E8__locals9._003C_003E4__this.LDLNBGPNKMD(JENJHNLHGFO);
							}
						});
					}
				}, (object FFDCMPAHAMF) =>
				{
					JOLABLNNLPK?.Invoke(null);
				});
				return;
			}
		}
		else if ((double)BNGMAKOMKFF.DLLEKFKKMOH < NILLEKKNNBA)
		{
			JOLABLNNLPK?.Invoke(null);
			IJEJOMCEIAJ.OALOAIOFAPG(NILLEKKNNBA - (double)BNGMAKOMKFF.DLLEKFKKMOH);
			return;
		}
		Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(CIFGJFNODDF.CGAJBPEBJML, (uint)PHDDELLNDNO, (int JENJHNLHGFO) =>
		{
			KJLKDJOHGPB(JENJHNLHGFO);
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BKCNMGOHIBG(GameObject PJIBLJBPEAO)
	{
		APBCNHGECDH CS_0024_003C_003E8__locals11 = new APBCNHGECDH();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		if (HLIBCEHNJHK == null)
		{
			return;
		}
		CDIEOMKPJKJ(3u);
		MNFAIDGAPKG.CIFHNBGDJJJ lCHDHKPOFMB = new MNFAIDGAPKG.CIFHNBGDJJJ(HLIBCEHNJHK, 0L, null, PIENLHHAGHK: true, () =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.CDIEOMKPJKJ(4u);
			GameObject gameObject = CS_0024_003C_003E8__locals11._003C_003E4__this.MLLNNPOCEDM;
			if ((object)gameObject != null)
			{
				gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			CS_0024_003C_003E8__locals11._003C_003E4__this.GJHNCCPHFDG = true;
		});
		CS_0024_003C_003E8__locals11.stcData = HLIBCEHNJHK.NDNLKANMBJF();
		switch (CS_0024_003C_003E8__locals11.stcData.FIPMIFJAMLE)
		{
		case EDICJCDNKOF.Normal:
		case EDICJCDNKOF.Monthcard:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
			break;
		case EDICJCDNKOF.GiftDrop:
		case EDICJCDNKOF.LoungeGift:
		case EDICJCDNKOF.GiftLevel:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
			break;
		case EDICJCDNKOF.GiftBatch:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
			break;
		case EDICJCDNKOF.WeaponSkin:
			if (CS_0024_003C_003E8__locals11.stcData.LCHEENAAGGA == 114)
			{
				CBLKCEHEMLA.IEKDLMKLIJL lCHDHKPOFMB2 = new CBLKCEHEMLA.IEKDLMKLIJL(HLIBCEHNJHK, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.CDIEOMKPJKJ(4u);
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreWeaponSkinSuiteBuyDialog, lCHDHKPOFMB2);
			}
			else if (HLIBCEHNJHK.HNBNOGKEIIL != null && HLIBCEHNJHK.HNBNOGKEIIL.Count > 0)
			{
				Action aNAMAJMJKBF = () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.CDIEOMKPJKJ(4u);
					string arg = CS_0024_003C_003E8__locals11.stcData.LOFOELMBDBM.EFBNCCHMFCE;
					int lLHOLOLDGHL = CS_0024_003C_003E8__locals11.stcData.LLHOLOLDGHL;
					PDOCNHDPILG.ECAIEABGGDH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(45023), arg), lLHOLOLDGHL);
				};
				MNFAIDGAPKG.CIFHNBGDJJJ lCHDHKPOFMB3 = new MNFAIDGAPKG.CIFHNBGDJJJ(HLIBCEHNJHK, 0L, null, PIENLHHAGHK: true, aNAMAJMJKBF);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB3);
			}
			break;
		default:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
			break;
		}
	}

	private void KEJFBFNAADL()
	{
		HBEHJGBBNDB dataById = LKPKEOCIFAI.PFCLPIBLOFE.GetDataById(2L);
		if (dataById == null)
		{
			return;
		}
		KKHJAKNHOIC dataById2 = LKPKEOCIFAI.MPEDPNJFBMG.GetDataById(IDPFLGLLMFL.PAPJDGEPNMB);
		List<FOJHPAKEMGD> list = new List<FOJHPAKEMGD>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			FOJHPAKEMGD dataById3 = LKPKEOCIFAI.GHKKHBMCDKO.GetDataById(item);
			if (dataById3.LAPKOJBNKMH.Contains(IDPFLGLLMFL.GBCOCBNBOJH) || (dataById2 != null && dataById3.LAPKOJBNKMH.Contains(dataById2.DHGNJLHHIJN)))
			{
				LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById3.LNBOMMMIEAB);
				if (lDLDDKKCPLH != null && lDLDDKKCPLH.AOJLKMGGJCD() && !lDLDDKKCPLH.GENMNOEKGOE() && !lDLDDKKCPLH.NGIAOPAAMNG() && !lDLDDKKCPLH.NABCGPPIHOL())
				{
					list.Add(dataById3);
				}
			}
		}
		if (list.Count == 0)
		{
			KPAMJKOGOPL.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		KPAMJKOGOPL.KJKHOEOBEPE(JLDANEKNAAH: true);
		list.Sort((FOJHPAKEMGD a, FOJHPAKEMGD b) => a.HDLBLNMJEIF.CompareTo(b.HDLBLNMJEIF));
		FOJHPAKEMGD fOJHPAKEMGD = list.get_Item(0);
		HLIBCEHNJHK = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(fOJHPAKEMGD.LNBOMMMIEAB);
		if (HLIBCEHNJHK == null)
		{
			return;
		}
		GEFIEKLMCHL = HLIBCEHNJHK.BPPHBOBFPNJ(2);
		CJHOKEMBKMF = HLIBCEHNJHK.BPPHBOBFPNJ(1);
		if (CJHOKEMBKMF.CFACBHFGIJJ && CJHOKEMBKMF.NCKMBNOAKOC)
		{
			JDJKFDGCPJN cJHOKEMBKMF = CJHOKEMBKMF;
			JDJKFDGCPJN gEFIEKLMCHL = GEFIEKLMCHL;
			GEFIEKLMCHL = cJHOKEMBKMF;
			CJHOKEMBKMF = gEFIEKLMCHL;
		}
		bool flag = GEFIEKLMCHL.CFACBHFGIJJ && CJHOKEMBKMF.CFACBHFGIJJ;
		CDIEOMKPJKJ(1u);
		KHLHEMECDPM kHLHEMECDPM = HLIBCEHNJHK.NDNLKANMBJF();
		DCLHIBHKHKB.text = HLIBCEHNJHK.LOFOELMBDBM;
		if (HLIBCEHNJHK.HNBNOGKEIIL.Count > 0)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(HLIBCEHNJHK.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(HLIBCEHNJHK.PMPFKPHJBBP, GCKPICGHAPN: true);
			if (oIJFLKHENML2 != null && oIJFLKHENML2.PAPJDGEPNMB == 12)
			{
				EFHBKKGAFDC.sprite = APCFNMEIDEM.JDOODAFMHIC(oIJFLKHENML.IHCHOJFOAAJ);
			}
			else if (oIJFLKHENML != null)
			{
				if (kHLHEMECDPM.FIPMIFJAMLE == EDICJCDNKOF.WeaponSkin)
				{
					EFHBKKGAFDC.sprite = APCFNMEIDEM.FBMOGCADFJD(oIJFLKHENML.HJANMMINPGN);
				}
				else if (!string.IsNullOrEmpty(HLIBCEHNJHK.HJANMMINPGN))
				{
					EFHBKKGAFDC.sprite = APCFNMEIDEM.NKNPPPJIJLH(HLIBCEHNJHK.HJANMMINPGN);
				}
				else if (oIJFLKHENML.PAPJDGEPNMB == 60)
				{
					APCFNMEIDEM.JEIEKOIDMOJ(oIJFLKHENML.HJANMMINPGN, EFHBKKGAFDC);
				}
				else
				{
					EFHBKKGAFDC.sprite = APCFNMEIDEM.JDOODAFMHIC(oIJFLKHENML.IHCHOJFOAAJ);
				}
			}
		}
		uint num = kHLHEMECDPM.ADMFKLMEHJJ;
		MIFDJNKHAEC.KJKHOEOBEPE(num != 0);
		if (num != 0)
		{
			uint num2 = kHLHEMECDPM.LIEJAKDPGMJ;
			uint num3 = ((kHLHEMECDPM.ADMFKLMEHJJ >= HLIBCEHNJHK.JFJCAGEAKFK) ? (kHLHEMECDPM.ADMFKLMEHJJ - HLIBCEHNJHK.JFJCAGEAKFK) : 0u);
			switch (num2)
			{
			case 1u:
				MIFDJNKHAEC.text = HOMJKCMHFCE.CEKDGPMKOLP(450036, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
				break;
			case 2u:
				MIFDJNKHAEC.text = HOMJKCMHFCE.CEKDGPMKOLP(450035, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
				break;
			case 3u:
				MIFDJNKHAEC.text = HOMJKCMHFCE.CEKDGPMKOLP(450034, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
				break;
			default:
				MIFDJNKHAEC.text = HOMJKCMHFCE.CEKDGPMKOLP(106050, $"{num3}/{kHLHEMECDPM.ADMFKLMEHJJ}");
				break;
			}
		}
		AIIOHDDPDCC.KJKHOEOBEPE(HLIBCEHNJHK.PAIJGOBEIGO);
		NLFMHDOKNOG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HLIBCEHNJHK.KFLGEBPKECI() == GMALPIDMFKE.Default)
		{
			NLFMHDOKNOG.KJKHOEOBEPE(HLIBCEHNJHK.JOPFAHLGKHJ || HLIBCEHNJHK.OBEKMJGNOBK);
			IJEJOMCEIAJ.MEIHNLPJNHI(ALECGJNLLNK, HLIBCEHNJHK);
		}
		GHEMFKAMGKB.KJKHOEOBEPE(HLIBCEHNJHK.LCHEENAAGGA != 116 && HLIBCEHNJHK.LCHEENAAGGA != 114 && HLIBCEHNJHK.LCHEENAAGGA != 1010 && !flag);
		MAEJBIBCOKK.KJKHOEOBEPE(JLDANEKNAAH: true);
		JDJKFDGCPJN jDJKFDGCPJN = (GEFIEKLMCHL.CFACBHFGIJJ ? GEFIEKLMCHL : CJHOKEMBKMF);
		if (GEFIEKLMCHL.CFACBHFGIJJ && GEFIEKLMCHL.NCKMBNOAKOC)
		{
			CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: false);
			MAEJBIBCOKK.text = jDJKFDGCPJN.EHEDKCFBMOH;
		}
		else
		{
			CMKLGAFEKJI.KJKHOEOBEPE(jDJKFDGCPJN.CFACBHFGIJJ);
			if (jDJKFDGCPJN.CFACBHFGIJJ)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(jDJKFDGCPJN.ODKBAMLOAGJ);
			}
			if (HLIBCEHNJHK.LJIKGLFJAPD == 0)
			{
				MAEJBIBCOKK.text = HOMJKCMHFCE.OEFJKLGKDEC(901056);
				CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else if (jDJKFDGCPJN.CFACBHFGIJJ)
			{
				MAEJBIBCOKK.text = jDJKFDGCPJN.EKOENOGDBJP;
			}
		}
		AEMLCJFLJDI.KJKHOEOBEPE(HLIBCEHNJHK.JOPFAHLGKHJ);
		AEMLCJFLJDI.text = HLIBCEHNJHK.KPMPIFBHACK();
		NIEIKMGILCG.KJKHOEOBEPE(flag);
		if (flag)
		{
			LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(CJHOKEMBKMF.ODKBAMLOAGJ);
			GAJCHKPOJOD.text = CJHOKEMBKMF.EKOENOGDBJP;
			bool flag2 = GEFIEKLMCHL.CFACBHFGIJJ && !GEFIEKLMCHL.NCKMBNOAKOC;
			DLABECIBKKA.KJKHOEOBEPE(flag2);
			if (flag2)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(GEFIEKLMCHL.ODKBAMLOAGJ);
			}
			EECDCFHJGBL.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ);
			LBJAMBJGDIO.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ);
			if (GEFIEKLMCHL.CFACBHFGIJJ)
			{
				FGAHOIFGAHH.text = (GEFIEKLMCHL.NCKMBNOAKOC ? GEFIEKLMCHL.EHEDKCFBMOH : GEFIEKLMCHL.EKOENOGDBJP);
			}
		}
		foreach (MPCAEBJJGFD item2 in HLIBCEHNJHK.HNBNOGKEIIL)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			OIJFLKHENML oIJFLKHENML3 = HOMJKCMHFCE.OMFPOKKFHHO(item2.IMJMMNPMIEH);
			if (oIJFLKHENML3.PAPJDGEPNMB == LGKMAACCKOO.GunWeapon.GetHashCode())
			{
				mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML3, 1, 0L, NNDHIEINDCA: true, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
			else
			{
				mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML3, item2.INBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		MAEJBIBCOKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum");
		AEMLCJFLJDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_BeforeNum");
		FGAHOIFGAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum_1");
		GAJCHKPOJOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum_2");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ODHIPBICGJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_More");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		JBFMOOFOICK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close_1");
		JGOCPJKCONC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PS");
		DOEPNICOOAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PS_1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		EFHBKKGAFDC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemIcon");
		AIIOHDDPDCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRecommend");
		NLFMHDOKNOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount");
		GHEMFKAMGKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCost");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NIEIKMGILCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		EECDCFHJGBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMoney");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		KPAMJKOGOPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gift");
		OGIJJHPOGNO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Gift");
	}

	public KGPFIFEDMAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is AFJLPMOOODD aFJLPMOOODD)
		{
			GNOGBJDCNBH = aFJLPMOOODD.GNOGBJDCNBH;
			BNGBDKFKIFH = aFJLPMOOODD.BNGBDKFKIFH;
			PHDDELLNDNO = aFJLPMOOODD.PHDDELLNDNO;
			KJLKDJOHGPB = aFJLPMOOODD.KJLKDJOHGPB;
			JOLABLNNLPK = aFJLPMOOODD.JOLABLNNLPK;
			LDLNBGPNKMD = aFJLPMOOODD.LDLNBGPNKMD;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0016: Invalid comparison between I4 and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 6;
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (5f < 1.089632E-05f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void CDIEOMKPJKJ(uint PKLHLHFFCLD)
	{
		if (HLIBCEHNJHK != null)
		{
			PELJFJFNCJG pELJFJFNCJG = new PELJFJFNCJG(BNGBDKFKIFH, HLIBCEHNJHK.IHCHOJFOAAJ, PKLHLHFFCLD, GEFIEKLMCHL?.EPGNAMCNAKN ?? 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GachaProductPushLog, null, pELJFJFNCJG);
		}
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (GJHNCCPHFDG)
		{
			OBBAHOMKLNP();
			JOLABLNNLPK?.Invoke(null);
		}
	}
}

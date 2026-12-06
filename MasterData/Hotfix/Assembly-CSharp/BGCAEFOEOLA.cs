using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BGCAEFOEOLA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CLECBAIABHH : NMLFELCLBME
	{
		private Button LGIJLGKEHGO;

		private RectTransform HDNOCBKKKCH;

		private Text DCLHIBHKHKB;

		public CPKIFNACGID DLPNOHGPCCJ;

		public override void OOBMAFNFHCM()
		{
			if (DLPNOHGPCCJ == CPKIFNACGID.SellList)
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(381135);
			}
			else if (DLPNOHGPCCJ == CPKIFNACGID.BuyList)
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(381134);
			}
		}

		public CLECBAIABHH(RectTransform IIHMKDNGOAA, CPKIFNACGID PAPJDGEPNMB)
			: base(IIHMKDNGOAA)
		{
			DLPNOHGPCCJ = PAPJDGEPNMB;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
			LGIJLGKEHGO = component.GMBACJEEACH<Button>("mBtn");
			HDNOCBKKKCH = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private class NCPGPALAMJI
	{
		private class ICLPLJNGNAH
		{
			private Transform IIHMKDNGOAA;

			private Text MDBOEIJIIGF;

			private Text JHLCGCEPODD;

			private GFButton DODANKLOPFJ;

			private GFButton BBFLFFAIFLJ;

			private Slider FDFENBKFLKN;

			private Text BALPIFAECBK;

			private int AHODKMPDNEP;

			private int HIDMHKCBMGC;

			[CompilerGenerated]
			private int CKJGOMMLIGN__BackingField;

			private Action<int> MMCHBFKHKHF;

			public int ODDJFLOFBKC
			{
				[CompilerGenerated]
				get
				{
					return CKJGOMMLIGN__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					CKJGOMMLIGN__BackingField = value;
				}
			}

			private void OJCDFMKMGAA(GameObject PJIBLJBPEAO)
			{
				int iMBDBDFDNLH = Mathf.Clamp(ODDJFLOFBKC - 1, AHODKMPDNEP, HIDMHKCBMGC);
				JOJKLMHPBEM(iMBDBDFDNLH);
				FDFENBKFLKN.value = ODDJFLOFBKC;
			}

			private void KEPHIOPCAGL(GameObject PJIBLJBPEAO)
			{
				int iMBDBDFDNLH = Mathf.Clamp(ODDJFLOFBKC + 1, AHODKMPDNEP, HIDMHKCBMGC);
				JOJKLMHPBEM(iMBDBDFDNLH);
				FDFENBKFLKN.value = ODDJFLOFBKC;
			}

			public void ONLICECEPJL(int HIDMHKCBMGC, int ILCDJPJKMIA = 0, int AHODKMPDNEP = 0)
			{
				this.HIDMHKCBMGC = HIDMHKCBMGC;
				this.AHODKMPDNEP = AHODKMPDNEP;
				MDBOEIJIIGF.text = AHODKMPDNEP.ToString();
				JHLCGCEPODD.text = HIDMHKCBMGC.ToString();
				int num = Mathf.Clamp(ILCDJPJKMIA, AHODKMPDNEP, HIDMHKCBMGC);
				FDFENBKFLKN.minValue = AHODKMPDNEP;
				FDFENBKFLKN.maxValue = HIDMHKCBMGC;
				FDFENBKFLKN.value = num;
				JOJKLMHPBEM(num);
			}

			public ICLPLJNGNAH(LuaBindingNew PEGKPGKABMP, Action<int> MMCHBFKHKHF)
			{
				IIHMKDNGOAA = PEGKPGKABMP.transform;
				MDBOEIJIIGF = PEGKPGKABMP.GMBACJEEACH<Text>("mText_Min");
				JHLCGCEPODD = PEGKPGKABMP.GMBACJEEACH<Text>("mText_Max");
				DODANKLOPFJ = PEGKPGKABMP.GMBACJEEACH<GFButton>("mBtn_Reduce");
				BBFLFFAIFLJ = PEGKPGKABMP.GMBACJEEACH<GFButton>("mBtn_Add");
				FDFENBKFLKN = PEGKPGKABMP.GMBACJEEACH<Slider>("mSlider_Bar");
				BALPIFAECBK = PEGKPGKABMP.GMBACJEEACH<Text>("mText_Des");
				MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = KEPHIOPCAGL;
				MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ).onClick = OJCDFMKMGAA;
				FDFENBKFLKN.onValueChanged.AddListener(IILEJJFJHEP);
				this.MMCHBFKHKHF = MMCHBFKHKHF;
			}

			public void FPNPPHIPMGF(bool ECACABAAFDJ)
			{
				IIHMKDNGOAA.KJKHOEOBEPE(ECACABAAFDJ);
			}

			private void IILEJJFJHEP(float IMBDBDFDNLH)
			{
				JOJKLMHPBEM((int)IMBDBDFDNLH);
			}

			public void OGGCIBGBFGL(string FGEANDDHBBM)
			{
				BALPIFAECBK.text = FGEANDDHBBM;
			}

			public void GCOIBHGFMOC()
			{
				MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = null;
				MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ).onClick = null;
				FDFENBKFLKN.onValueChanged.RemoveListener(IILEJJFJHEP);
				MMCHBFKHKHF = null;
			}

			private void JOJKLMHPBEM(int IMBDBDFDNLH)
			{
				if (IMBDBDFDNLH < AHODKMPDNEP || IMBDBDFDNLH > HIDMHKCBMGC)
				{
					ICGIBJMKKJL.HCACLDKOOCC("设置的值超出范围, value:{0}, min:{1}, max:{2}", ODDJFLOFBKC, AHODKMPDNEP, HIDMHKCBMGC);
					IMBDBDFDNLH = Mathf.Clamp(IMBDBDFDNLH, AHODKMPDNEP, HIDMHKCBMGC);
				}
				ODDJFLOFBKC = IMBDBDFDNLH;
				BBFLFFAIFLJ.interactable = ODDJFLOFBKC < HIDMHKCBMGC;
				DODANKLOPFJ.interactable = ODDJFLOFBKC > AHODKMPDNEP;
				MMCHBFKHKHF(ODDJFLOFBKC);
			}
		}

		[CompilerGenerated]
		private sealed class AGHDJHNKDOI
		{
			public bool sellGrade;

			public NCPGPALAMJI _003C_003E4__this;

			public AGHDJHNKDOI()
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

			internal void GBMJCHLBLDG(object d)
			{
				if (sellGrade)
				{
					_003C_003E4__this.OEKDKPILFBG?.Invoke(_003C_003E4__this.NCKJEFLCKJB, (uint)_003C_003E4__this.CCNOBMJLGBA.ODDJFLOFBKC, _003C_003E4__this.CDIPFANGEPI);
				}
				else
				{
					_003C_003E4__this.OEKDKPILFBG?.Invoke(_003C_003E4__this.NCKJEFLCKJB, _003C_003E4__this.IEHJMJLDENJ, _003C_003E4__this.CDIPFANGEPI);
				}
			}
		}

		private Transform IIHMKDNGOAA;

		private Text KOLGCLAAODI;

		private Text DFOLEKILEPC;

		private Image BLDFCICNGNG;

		private Image HGGPGBIDMOA;

		private Text GKDAMMHNMJI;

		private Image AKAENLCMLMC;

		private Image NDJLMJHLAGO;

		private RectTransform ADAHBEBOHOC;

		private Text JNGFGGOFEBF;

		private Image IHNBMGHHLED;

		private Text FKAHFHHLJGI;

		private ICLPLJNGNAH CCNOBMJLGBA;

		private RectTransform IACGLKGKHDH;

		private GFButton DNAKJMLCLPC;

		private GFButton GHDMDAPFCCB;

		private Text KADEKAAFPIN;

		private Image BEMGAHDHLNF;

		private RectTransform IAKGAIBFJJF;

		private GFButton NNFNDNINHCH;

		private GFButton MKLMFELELFM;

		private Image AKAMPHPKIKA;

		private Text BFNOJHKJPGD;

		private CPKIFNACGID NCKJEFLCKJB;

		private uint IEHJMJLDENJ;

		private DNPFAFFAJFE CDIPFANGEPI;

		private Action<CPKIFNACGID> OEJGMACPIOE;

		private Action<CPKIFNACGID, uint, DNPFAFFAJFE> OEKDKPILFBG;

		private void HGFBEMABCAM(GameObject PJIBLJBPEAO)
		{
			AGHDJHNKDOI CS_0024_003C_003E8__locals12 = new AGHDJHNKDOI();
			CS_0024_003C_003E8__locals12._003C_003E4__this = this;
			if (NCKJEFLCKJB != CPKIFNACGID.SellInfo)
			{
				OEKDKPILFBG?.Invoke(NCKJEFLCKJB, IEHJMJLDENJ, CDIPFANGEPI);
				return;
			}
			CS_0024_003C_003E8__locals12.sellGrade = CDIPFANGEPI == DNPFAFFAJFE.GradePoint;
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
			uint num = PBHNNFLPLEH.GMBACJEEACH().GFGAIOKMAHN;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			string format = HOMJKCMHFCE.OEFJKLGKDEC(381155);
			if (CS_0024_003C_003E8__locals12.sellGrade)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IEHJMJLDENJ);
				format = string.Format(arg1: LKPKEOCIFAI.IGFIMGIMHMH.GetDataById(IEHJMJLDENJ).KOCCBBHIAEB * CCNOBMJLGBA.ODDJFLOFBKC, format: format, arg0: (CCNOBMJLGBA.ODDJFLOFBKC > 1) ? $"{oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE}×{CCNOBMJLGBA.ODDJFLOFBKC}" : oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE, arg2: dataById.LOFOELMBDBM.EFBNCCHMFCE);
			}
			else
			{
				uint iEHJMJLDENJ = IEHJMJLDENJ;
				BJCCDKFBOBG dataById2 = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(iEHJMJLDENJ);
				format = string.Format(arg1: IAGMCJFLOIF.OBBBDHGMPFP(iEHJMJLDENJ), format: format, arg0: dataById2.LOFOELMBDBM.EFBNCCHMFCE, arg2: dataById.LOFOELMBDBM.EFBNCCHMFCE);
			}
			MessageBox.DIONNNOHNPO(fGEANDDHBBM, format, (object d) =>
			{
				if (CS_0024_003C_003E8__locals12.sellGrade)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.OEKDKPILFBG?.Invoke(CS_0024_003C_003E8__locals12._003C_003E4__this.NCKJEFLCKJB, (uint)CS_0024_003C_003E8__locals12._003C_003E4__this.CCNOBMJLGBA.ODDJFLOFBKC, CS_0024_003C_003E8__locals12._003C_003E4__this.CDIPFANGEPI);
				}
				else
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.OEKDKPILFBG?.Invoke(CS_0024_003C_003E8__locals12._003C_003E4__this.NCKJEFLCKJB, CS_0024_003C_003E8__locals12._003C_003E4__this.IEHJMJLDENJ, CS_0024_003C_003E8__locals12._003C_003E4__this.CDIPFANGEPI);
				}
			});
		}

		private void DAAAINCCMKI()
		{
			CCNOBMJLGBA.FPNPPHIPMGF(ECACABAAFDJ: false);
			ADAHBEBOHOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint iEHJMJLDENJ = IEHJMJLDENJ;
			BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(iEHJMJLDENJ);
			if (dataById != null)
			{
				BAKDEEOMEOF dataById2 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById.PAPJDGEPNMB);
				if (dataById2 != null)
				{
					KOLGCLAAODI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
					KOLGCLAAODI.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById.IILPPJKCLIO);
					DFOLEKILEPC.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
					BLDFCICNGNG.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(iEHJMJLDENJ));
					uint num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(dataById2.IHCHOJFOAAJ);
					GKDAMMHNMJI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381112), dataById2.LOFOELMBDBM.EFBNCCHMFCE, num);
					AKAENLCMLMC.DMDCAAIMKDO(IAGMCJFLOIF.NAPNGFLLBJN(iEHJMJLDENJ));
					AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					PJAOPECDDME dataById3 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById.LCHEENAAGGA);
					NDJLMJHLAGO.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(dataById3?.HJANMMINPGN));
					NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					uint kOKKEMABOMA = PBHNNFLPLEH.GMBACJEEACH().GFGAIOKMAHN;
					JNGFGGOFEBF.text = HOMJKCMHFCE.OEFJKLGKDEC(381136);
					IHNBMGHHLED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
					uint num2 = IAGMCJFLOIF.OBBBDHGMPFP(iEHJMJLDENJ);
					FKAHFHHLJGI.text = num2.ToString();
					AKAMPHPKIKA.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
					BFNOJHKJPGD.text = num2.ToString();
				}
			}
		}

		private void GEKCNFGGLHH(int IMBDBDFDNLH)
		{
			KBEGBLOHJBI dataById = LKPKEOCIFAI.IGFIMGIMHMH.GetDataById(IEHJMJLDENJ);
			BFNOJHKJPGD.text = (dataById.KOCCBBHIAEB * IMBDBDFDNLH).ToString();
			CCNOBMJLGBA.OGGCIBGBFGL($"{HOMJKCMHFCE.OEFJKLGKDEC(381139)}{IMBDBDFDNLH}");
		}

		private void JGKJIHJDMAF(GameObject PJIBLJBPEAO)
		{
			OEJGMACPIOE?.Invoke(NCKJEFLCKJB);
		}

		public void DMPODGEKBON(DNPFAFFAJFE CDIPFANGEPI)
		{
			CCNOBMJLGBA.FPNPPHIPMGF(ECACABAAFDJ: false);
			ADAHBEBOHOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			IACGLKGKHDH.KJKHOEOBEPE(JLDANEKNAAH: true);
			IAKGAIBFJJF.KJKHOEOBEPE(JLDANEKNAAH: false);
			uint iEHJMJLDENJ = IEHJMJLDENJ;
			JDGJMNINNHB dataById = LKPKEOCIFAI.PIMMOKNCMFC.GetDataById(iEHJMJLDENJ);
			uint num = dataById.OFKJHKMEIFI;
			BJCCDKFBOBG dataById2 = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(num);
			if (dataById2 == null)
			{
				return;
			}
			BAKDEEOMEOF dataById3 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById2.PAPJDGEPNMB);
			if (dataById3 != null)
			{
				KOLGCLAAODI.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				KOLGCLAAODI.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById2.IILPPJKCLIO);
				DFOLEKILEPC.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById2.PAICNDDONKG);
				BLDFCICNGNG.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(num));
				uint num2 = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(dataById3.IHCHOJFOAAJ);
				GKDAMMHNMJI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381112), dataById3.LOFOELMBDBM.EFBNCCHMFCE, num2);
				AKAENLCMLMC.DMDCAAIMKDO(IAGMCJFLOIF.NAPNGFLLBJN(num));
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				PJAOPECDDME dataById4 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById2.LCHEENAAGGA);
				NDJLMJHLAGO.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(dataById4?.HJANMMINPGN));
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint num3 = IAGMCJFLOIF.PCHPKIBLJMJ(dataById.OFKJHKMEIFI);
				uint kOKKEMABOMA = PBHNNFLPLEH.GMBACJEEACH().GFGAIOKMAHN;
				string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381097), num3);
				JNGFGGOFEBF.text = text;
				IHNBMGHHLED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				FKAHFHHLJGI.text = num3.ToString();
				int num4 = PBHNNFLPLEH.GMBACJEEACH().PNGNACJJFFJ;
				if (num4 < num3)
				{
					IOPAOCAIOJM(KADEKAAFPIN, num4, (int)num3);
				}
				else
				{
					KADEKAAFPIN.text = MHCKECCEIAH.GFMLNLHILGP((uint)num4, num3);
				}
				BEMGAHDHLNF.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
			}
		}

		public void FJCKNDEFDKB(CPKIFNACGID DLPNOHGPCCJ, uint IHCHOJFOAAJ, DNPFAFFAJFE CDIPFANGEPI)
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
			IEHJMJLDENJ = IHCHOJFOAAJ;
			NCKJEFLCKJB = DLPNOHGPCCJ;
			this.CDIPFANGEPI = CDIPFANGEPI;
			if (NCKJEFLCKJB == CPKIFNACGID.BuyInfo)
			{
				DMPODGEKBON(CDIPFANGEPI);
			}
			else if (NCKJEFLCKJB == CPKIFNACGID.SellInfo)
			{
				EEGKCLLAGGC(CDIPFANGEPI);
			}
		}

		public void EEGKCLLAGGC(DNPFAFFAJFE CDIPFANGEPI)
		{
			IACGLKGKHDH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IAKGAIBFJJF.KJKHOEOBEPE(JLDANEKNAAH: true);
			switch (CDIPFANGEPI)
			{
			case DNPFAFFAJFE.Chip:
				DAAAINCCMKI();
				break;
			case DNPFAFFAJFE.GradePoint:
				NBCLLMKEFDK();
				break;
			}
		}

		private void NBCLLMKEFDK()
		{
			CCNOBMJLGBA.FPNPPHIPMGF(ECACABAAFDJ: true);
			ADAHBEBOHOC.KJKHOEOBEPE(JLDANEKNAAH: false);
			NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IEHJMJLDENJ);
			if (oIJFLKHENML != null)
			{
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(IEHJMJLDENJ, 0L);
				KOLGCLAAODI.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
				KOLGCLAAODI.color = APCFNMEIDEM.ONJGAEDNGAH(oIJFLKHENML.IILPPJKCLIO);
				DFOLEKILEPC.text = JPKBLHJDOAI.MEKONCAOKFG(oIJFLKHENML.HPIFBBHAPHL);
				BLDFCICNGNG.DMDCAAIMKDO(APCFNMEIDEM.JDOODAFMHIC(IEHJMJLDENJ));
				GKDAMMHNMJI.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(381154)}{num}";
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				KBEGBLOHJBI dataById = LKPKEOCIFAI.IGFIMGIMHMH.GetDataById(IEHJMJLDENJ);
				uint kOKKEMABOMA = PBHNNFLPLEH.GMBACJEEACH().GFGAIOKMAHN;
				AKAMPHPKIKA.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				BFNOJHKJPGD.text = (dataById.KOCCBBHIAEB * CCNOBMJLGBA.ODDJFLOFBKC).ToString();
				CCNOBMJLGBA.ONLICECEPJL(num, num, 1);
				CCNOBMJLGBA.OGGCIBGBFGL($"{HOMJKCMHFCE.OEFJKLGKDEC(381139)}{CCNOBMJLGBA.ODDJFLOFBKC}");
			}
		}

		public NCPGPALAMJI(RectTransform IIHMKDNGOAA, Action<CPKIFNACGID> OEJGMACPIOE, Action<CPKIFNACGID, uint, DNPFAFFAJFE> OEKDKPILFBG)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			this.OEJGMACPIOE = OEJGMACPIOE;
			this.OEKDKPILFBG = OEKDKPILFBG;
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			KOLGCLAAODI = componentInChildren.GMBACJEEACH<Text>("mText_ChipName");
			GKDAMMHNMJI = componentInChildren.GMBACJEEACH<Text>("mText_SuitName");
			DFOLEKILEPC = componentInChildren.GMBACJEEACH<Text>("mText_ChipDes");
			JNGFGGOFEBF = componentInChildren.GMBACJEEACH<Text>("mText_ConsumeTip");
			KADEKAAFPIN = componentInChildren.GMBACJEEACH<Text>("mText_ConsumeNum");
			FKAHFHHLJGI = componentInChildren.GMBACJEEACH<Text>("mText_ChipPrice");
			DNAKJMLCLPC = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Leave");
			GHDMDAPFCCB = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Buy");
			BEMGAHDHLNF = componentInChildren.GMBACJEEACH<Image>("mImage_RogueCoinIcon");
			IHNBMGHHLED = componentInChildren.GMBACJEEACH<Image>("mImg_ResumeTip");
			AKAENLCMLMC = componentInChildren.GMBACJEEACH<Image>("mImage_SuitIcon");
			BLDFCICNGNG = componentInChildren.GMBACJEEACH<Image>("mImage_ChipIcon");
			HGGPGBIDMOA = componentInChildren.GMBACJEEACH<Image>("mImgDecoLogo");
			ADAHBEBOHOC = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_InfoPrice");
			NDJLMJHLAGO = componentInChildren.GMBACJEEACH<Image>("mImg_Tag");
			LuaBindingNew pEGKPGKABMP = componentInChildren.GMBACJEEACH<LuaBindingNew>("mBind_InfoBar");
			CCNOBMJLGBA = new ICLPLJNGNAH(pEGKPGKABMP, GEKCNFGGLHH);
			IACGLKGKHDH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Buy");
			IAKGAIBFJJF = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Sale");
			NNFNDNINHCH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_SellLeave");
			MKLMFELELFM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Sell");
			AKAMPHPKIKA = componentInChildren.GMBACJEEACH<Image>("mImg_SellGetItemIcon");
			BFNOJHKJPGD = componentInChildren.GMBACJEEACH<Text>("mText_SellGetItemNum");
			MHCKECCEIAH.DCCGIKDBLPO(DNAKJMLCLPC).onClick = JGKJIHJDMAF;
			MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = HGFBEMABCAM;
			MHCKECCEIAH.DCCGIKDBLPO(NNFNDNINHCH).onClick = JGKJIHJDMAF;
			MHCKECCEIAH.DCCGIKDBLPO(MKLMFELELFM).onClick = HGFBEMABCAM;
		}

		public void BNMIMODLHDJ()
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void IOPAOCAIOJM(Text IJNCLFCLNCI, int ACCGGGPIHAM, int FMDHHEJLPML)
		{
			if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xE9*/;
		}

		public void GCOIBHGFMOC()
		{
			OEJGMACPIOE = null;
			OEKDKPILFBG = null;
			MHCKECCEIAH.DCCGIKDBLPO(DNAKJMLCLPC).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(NNFNDNINHCH).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(MKLMFELELFM).onClick = null;
			CCNOBMJLGBA.GCOIBHGFMOC();
		}
	}

	private class OPNNNGFJNKI
	{
		private class NECLODHBIGM
		{
			[CompilerGenerated]
			private sealed class KDGMHILLHIB
			{
				public Action<uint, DNPFAFFAJFE> clickCallback;

				public uint shopItemId;

				public KDGMHILLHIB()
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

				internal void JBIILEAGKBO(GameObject go)
				{
					clickCallback(shopItemId, DNPFAFFAJFE.Chip);
				}
			}

			[CompilerGenerated]
			private sealed class DCEMLMNPGEJ
			{
				public Action<uint, DNPFAFFAJFE> clickCallback;

				public uint gradeItemId;

				internal void EEAPPEJHOLL(GameObject go)
				{
					clickCallback(gradeItemId, DNPFAFFAJFE.GradePoint);
				}

				public DCEMLMNPGEJ()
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
			private sealed class KOPJMPFADOL
			{
				public Action<uint, DNPFAFFAJFE> clickCallback;

				public uint chipId;

				internal void MPGDANFMADL(GameObject go)
				{
					clickCallback(chipId, DNPFAFFAJFE.Chip);
				}

				public KOPJMPFADOL()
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

			private Text KOLGCLAAODI;

			private GFButton FFMKONOGMHJ;

			private Transform OBOEPKHJEBJ;

			private Transform BHNFPHEOOOF;

			private Image CFGBJPGNJED;

			private Image DFHHFKMMNIG;

			private Image NDJLMJHLAGO;

			private Image IPLLMDAOLKH;

			private Image GBPKIOJKBPO;

			private Text CDNBMAPHDML;

			private string NKNEFHJFHCB = "Img_RogueStore_Qulity";

			public NECLODHBIGM(RectTransform IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				KOLGCLAAODI = componentInChildren.GMBACJEEACH<Text>("mText_ChipName");
				FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
				OBOEPKHJEBJ = componentInChildren.GMBACJEEACH<Transform>("mTrans_None");
				BHNFPHEOOOF = componentInChildren.GMBACJEEACH<Transform>("mTrans_Have");
				CFGBJPGNJED = componentInChildren.GMBACJEEACH<Image>("mImg_ChipIcon");
				DFHHFKMMNIG = componentInChildren.GMBACJEEACH<Image>("mImg_ChipSuitIcon");
				IPLLMDAOLKH = componentInChildren.GMBACJEEACH<Image>("mImg_RougeCoinIcon");
				CDNBMAPHDML = componentInChildren.GMBACJEEACH<Text>("mText_RougeCoinIcon");
				GBPKIOJKBPO = componentInChildren.GMBACJEEACH<Image>("mImg_Bg");
				NDJLMJHLAGO = componentInChildren.GMBACJEEACH<Image>("mImg_Tag");
			}

			public void DLHBNCPCGCN(HJLJFPGFOCL GNDLHCJGACJ, Action<uint, DNPFAFFAJFE> OBCBPFPFOEO)
			{
				KDGMHILLHIB CS_0024_003C_003E8__locals5 = new KDGMHILLHIB();
				CS_0024_003C_003E8__locals5.clickCallback = OBCBPFPFOEO;
				CS_0024_003C_003E8__locals5.shopItemId = GNDLHCJGACJ.BJHIGAPDGBP;
				JDGJMNINNHB dataById = LKPKEOCIFAI.PIMMOKNCMFC.GetDataById(CS_0024_003C_003E8__locals5.shopItemId);
				uint num = dataById.OFKJHKMEIFI;
				BJCCDKFBOBG dataById2 = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(num);
				if (dataById2 != null)
				{
					BHNFPHEOOOF.KJKHOEOBEPE(GNDLHCJGACJ.DDFILLABJKL != 0);
					OBOEPKHJEBJ.KJKHOEOBEPE(GNDLHCJGACJ.DDFILLABJKL == 0);
					FFMKONOGMHJ.interactable = GNDLHCJGACJ.DDFILLABJKL != 0;
					LKPKEOCIFAI.PIMMOKNCMFC.ForcePreLoadAll();
					uint num2 = IAGMCJFLOIF.PCHPKIBLJMJ(dataById.OFKJHKMEIFI);
					CDNBMAPHDML.text = num2.ToString();
					CDNBMAPHDML.color = ((PBHNNFLPLEH.GMBACJEEACH().PNGNACJJFFJ >= num2) ? Color.white : OGHFECDKBND.JPDCCPKBBJJ("D44848"));
					KOLGCLAAODI.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
					GBPKIOJKBPO.sprite = APCFNMEIDEM.LGJEJJEGPKH($"{NKNEFHJFHCB}{5 - dataById2.LLHOLOLDGHL}");
					CFGBJPGNJED.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(num));
					DFHHFKMMNIG.DMDCAAIMKDO(IAGMCJFLOIF.NAPNGFLLBJN(num));
					IPLLMDAOLKH.DMDCAAIMKDO(PBHNNFLPLEH.GMBACJEEACH().FLBBEBIGFCG());
					PJAOPECDDME dataById3 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById2.LCHEENAAGGA);
					NDJLMJHLAGO.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(dataById3.HJANMMINPGN));
					MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
					{
						CS_0024_003C_003E8__locals5.clickCallback(CS_0024_003C_003E8__locals5.shopItemId, DNPFAFFAJFE.Chip);
					};
					NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}

			public void ONOJLIGNEBD(uint PDLGHJCIOPD, int NDAJIFBFOHE, Action<uint, DNPFAFFAJFE> OBCBPFPFOEO)
			{
				DCEMLMNPGEJ CS_0024_003C_003E8__locals7 = new DCEMLMNPGEJ();
				CS_0024_003C_003E8__locals7.clickCallback = OBCBPFPFOEO;
				CS_0024_003C_003E8__locals7.gradeItemId = PDLGHJCIOPD;
				BHNFPHEOOOF.KJKHOEOBEPE(JLDANEKNAAH: true);
				OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				FFMKONOGMHJ.interactable = true;
				KBEGBLOHJBI dataById = LKPKEOCIFAI.IGFIMGIMHMH.GetDataById(CS_0024_003C_003E8__locals7.gradeItemId);
				CDNBMAPHDML.text = dataById.KOCCBBHIAEB.ToString();
				CDNBMAPHDML.color = Color.white;
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals7.gradeItemId);
				KOLGCLAAODI.text = $"{oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE}×{NDAJIFBFOHE}";
				GBPKIOJKBPO.sprite = APCFNMEIDEM.LGJEJJEGPKH($"{NKNEFHJFHCB}{5 - oIJFLKHENML.LLHOLOLDGHL}");
				CFGBJPGNJED.DMDCAAIMKDO(APCFNMEIDEM.JDOODAFMHIC(CS_0024_003C_003E8__locals7.gradeItemId));
				IPLLMDAOLKH.DMDCAAIMKDO(PBHNNFLPLEH.GMBACJEEACH().FLBBEBIGFCG());
				MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals7.clickCallback(CS_0024_003C_003E8__locals7.gradeItemId, DNPFAFFAJFE.GradePoint);
				};
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}

			public void JPAABHMJIIH(uint GNJBJFIDANB, Action<uint, DNPFAFFAJFE> OBCBPFPFOEO)
			{
				KOPJMPFADOL CS_0024_003C_003E8__locals9 = new KOPJMPFADOL();
				CS_0024_003C_003E8__locals9.clickCallback = OBCBPFPFOEO;
				CS_0024_003C_003E8__locals9.chipId = GNJBJFIDANB;
				BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(CS_0024_003C_003E8__locals9.chipId);
				if (dataById != null)
				{
					BHNFPHEOOOF.KJKHOEOBEPE(JLDANEKNAAH: true);
					OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
					FFMKONOGMHJ.interactable = true;
					LKPKEOCIFAI.NNINKFDACHD.GetDataById(CS_0024_003C_003E8__locals9.chipId);
					CDNBMAPHDML.text = IAGMCJFLOIF.OBBBDHGMPFP(CS_0024_003C_003E8__locals9.chipId).ToString();
					CDNBMAPHDML.color = Color.white;
					KOLGCLAAODI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
					GBPKIOJKBPO.sprite = APCFNMEIDEM.LGJEJJEGPKH($"{NKNEFHJFHCB}{5 - dataById.LLHOLOLDGHL}");
					CFGBJPGNJED.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(CS_0024_003C_003E8__locals9.chipId));
					DFHHFKMMNIG.DMDCAAIMKDO(IAGMCJFLOIF.NAPNGFLLBJN(CS_0024_003C_003E8__locals9.chipId));
					IPLLMDAOLKH.DMDCAAIMKDO(PBHNNFLPLEH.GMBACJEEACH().FLBBEBIGFCG());
					PJAOPECDDME dataById2 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById.LCHEENAAGGA);
					NDJLMJHLAGO.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(dataById2.HJANMMINPGN));
					MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
					{
						CS_0024_003C_003E8__locals9.clickCallback(CS_0024_003C_003E8__locals9.chipId, DNPFAFFAJFE.Chip);
					};
					NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}

		private class GHJNPAFPNDK
		{
			private Text DGPBBMGILFB;

			private Image GCLAMIDCKEG;

			private GFButton BHMBNPHKLKN;

			private uint KOKKEMABOMA;

			private Action<uint> ONMKNHDHAHB;

			public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Action<uint> ONMKNHDHAHB)
			{
				KOKKEMABOMA = IHCHOJFOAAJ;
				this.ONMKNHDHAHB = ONMKNHDHAHB;
				Sprite iFECOKPIPNB = APCFNMEIDEM.JDOODAFMHIC(KOKKEMABOMA);
				GCLAMIDCKEG.DMDCAAIMKDO(iFECOKPIPNB);
			}

			private void GDDFKIBFNCD(GameObject PJIBLJBPEAO)
			{
				ONMKNHDHAHB?.Invoke(KOKKEMABOMA);
			}

			public GHJNPAFPNDK(Transform IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DGPBBMGILFB = componentInChildren.GMBACJEEACH<Text>("mText_Coin");
				GCLAMIDCKEG = componentInChildren.GMBACJEEACH<Image>("mImg_Icon");
				BHMBNPHKLKN = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Self");
				MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = GDDFKIBFNCD;
			}

			public void OOBMAFNFHCM()
			{
				DGPBBMGILFB.text = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L).ToString();
			}
		}

		private Transform IIHMKDNGOAA;

		private Button NMOFHMIGCCH;

		private Button HBNFJLJDLNP;

		private ScrollListChild DENNFOKMKML;

		private SuperGridScrollerController CMKMNMPAKDE;

		private RectTransform ABDALNLHEPI;

		private readonly List<GHJNPAFPNDK> EIPHCFFEKOJ = new List<GHJNPAFPNDK>();

		private object JPCDKDEOKMG;

		[CompilerGenerated]
		private uint HDNLJHELHCP__BackingField;

		private CPKIFNACGID EJAMIIOLPOA;

		private readonly List<HJLJFPGFOCL> DJJPIPBELGF = new List<HJLJFPGFOCL>();

		private int KPDOIKNCPDE;

		private int LDPHKKHNCEC;

		private Action<CPKIFNACGID, uint, DNPFAFFAJFE> FJPNCCPGHLL;

		private Action MJEHBLPCCGB;

		private Action HNLONHNHEBM;

		public uint EGIBJECGAHC
		{
			[CompilerGenerated]
			get
			{
				return HDNLJHELHCP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HDNLJHELHCP__BackingField = value;
			}
		}

		[CompilerGenerated]
		private void LDKLPHDGEJG(object GLMFLEDLPEK)
		{
			MJEHBLPCCGB?.Invoke();
		}

		private void FCPADAMKFMA(uint IHCHOJFOAAJ)
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000a: Invalid comparison between Unknown and I8
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ > 7)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_000c: Stack underflow*/ <= (long)(ulong)/*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0012: Stack underflow*/& /*Error near IL_0012: Stack underflow*/;
			_ = 5.6949323E-16f;
			_ = 1.278945E-28f;
			/*Error near IL_001c: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		public void BNMIMODLHDJ()
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void JGKJIHJDMAF(GameObject PJIBLJBPEAO)
		{
			HNLONHNHEBM?.Invoke();
		}

		public void BLGIMLCIPHJ()
		{
			if (EJAMIIOLPOA == CPKIFNACGID.SellList)
			{
				KPDOIKNCPDE = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.EJDJJAOGPIC.Count;
				uint iHCHOJFOAAJ = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE).GEHDGIPELJC;
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
				LDPHKKHNCEC = KPDOIKNCPDE + ((num > 0) ? 1 : 0);
				CMKMNMPAKDE.FHFAPLPACHG(LDPHKKHNCEC);
				CMKMNMPAKDE.OOBMAFNFHCM();
				CMKMNMPAKDE.GetComponentInChildren<AutoScrollFade>()?.EMIDGKKCKEG();
				ABDALNLHEPI.KJKHOEOBEPE(LDPHKKHNCEC == 0);
				CMKMNMPAKDE.gameObject.KJKHOEOBEPE(LDPHKKHNCEC != 0);
			}
		}

		public void FJCKNDEFDKB(CPKIFNACGID DLPNOHGPCCJ, object DMLAAAJAFLL)
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EJAMIIOLPOA = DLPNOHGPCCJ;
			JPCDKDEOKMG = DMLAAAJAFLL;
			EGIBJECGAHC = 0u;
			foreach (GHJNPAFPNDK item in EIPHCFFEKOJ)
			{
				item.OOBMAFNFHCM();
			}
			switch (DLPNOHGPCCJ)
			{
			case CPKIFNACGID.BuyList:
				NMOFHMIGCCH.KJKHOEOBEPE(JLDANEKNAAH: true);
				AOOHCEOCMDM();
				break;
			case CPKIFNACGID.SellList:
				NMOFHMIGCCH.KJKHOEOBEPE(JLDANEKNAAH: false);
				BLGIMLCIPHJ();
				break;
			default:
				ICGIBJMKKJL.HCACLDKOOCC("预期外的Case");
				break;
			}
		}

		public void AOOHCEOCMDM()
		{
			if (EJAMIIOLPOA == CPKIFNACGID.BuyList)
			{
				DJJPIPBELGF.Clear();
				uint lCOENBNFJBE = (uint)JPCDKDEOKMG;
				FOJOOBLJPJM fOJOOBLJPJM = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE);
				if (fOJOOBLJPJM.NGKDJOAJPGD?.FLJMCLFIJNB != null)
				{
					IKNNCJCEMKE iKNNCJCEMKE = fOJOOBLJPJM.NGKDJOAJPGD.FLJMCLFIJNB;
					DJJPIPBELGF.AddRange(iKNNCJCEMKE.NBGJBKAKGMN);
					long num = PBHNNFLPLEH.GMBACJEEACH().LAIHDHEFKDE(HJMIAMGAJAI.ShopRefresh) - fOJOOBLJPJM.NGKDJOAJPGD.FLJMCLFIJNB.PCPHINAHBFJ;
					NMOFHMIGCCH.KJKHOEOBEPE(num > 0);
				}
				CMKMNMPAKDE.FHFAPLPACHG(DJJPIPBELGF.Count);
				CMKMNMPAKDE.OOBMAFNFHCM();
				CMKMNMPAKDE.GetComponentInChildren<AutoScrollFade>()?.EMIDGKKCKEG();
				ABDALNLHEPI.KJKHOEOBEPE(DJJPIPBELGF.Count == 0);
				CMKMNMPAKDE.gameObject.KJKHOEOBEPE(DJJPIPBELGF.Count != 0);
			}
		}

		public OPNNNGFJNKI(RectTransform IIHMKDNGOAA, Action<CPKIFNACGID, uint, DNPFAFFAJFE> FJPNCCPGHLL, Action MJEHBLPCCGB, Action HNLONHNHEBM)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			this.FJPNCCPGHLL = FJPNCCPGHLL;
			this.MJEHBLPCCGB = MJEHBLPCCGB;
			this.HNLONHNHEBM = HNLONHNHEBM;
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			NMOFHMIGCCH = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpRefresh ");
			HBNFJLJDLNP = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpLeave");
			DENNFOKMKML = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_CoinRoot");
			CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
			ABDALNLHEPI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Empty");
			DJLINFAFMOE dataById = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE);
			GHJNPAFPNDK gHJNPAFPNDK = new GHJNPAFPNDK(DENNFOKMKML.JBJILGPFMHJ());
			gHJNPAFPNDK.PKBKGFGNFBL(dataById.IMAICEODEPA, FCPADAMKFMA);
			GHJNPAFPNDK gHJNPAFPNDK2 = new GHJNPAFPNDK(DENNFOKMKML.JBJILGPFMHJ());
			gHJNPAFPNDK2.PKBKGFGNFBL(dataById.GEHDGIPELJC, FCPADAMKFMA);
			EIPHCFFEKOJ.Add(gHJNPAFPNDK);
			EIPHCFFEKOJ.Add(gHJNPAFPNDK2);
			MHCKECCEIAH.DCCGIKDBLPO(NMOFHMIGCCH).onClick = IIPMFMPDKFC;
			MHCKECCEIAH.DCCGIKDBLPO(HBNFJLJDLNP).onClick = JGKJIHJDMAF;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
			CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		}

		private void IGOPICOKBIJ(uint IHCHOJFOAAJ, DNPFAFFAJFE PAPJDGEPNMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEF*/;
		}

		private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
		{
			NECLODHBIGM iMBDBDFDNLH = new NECLODHBIGM(BPNAMLNEDMJ.HEBBAPGFALO);
			BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
		}

		private void BAKJLBOOAIM(uint IHCHOJFOAAJ, DNPFAFFAJFE PAPJDGEPNMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEF*/;
		}

		private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
		{
			if (EJAMIIOLPOA != CPKIFNACGID.BuyList)
			{
				ICGIBJMKKJL.HCACLDKOOCC("不应该出现此类情况, StoreType:{0}", EJAMIIOLPOA);
				return;
			}
			string fGEANDDHBBM = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(393019L).NHIJNFCHPLL.EFBNCCHMFCE;
			string fCMKJABEDAA = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381083L).NHIJNFCHPLL.EFBNCCHMFCE;
			MessageBox.DIONNNOHNPO(fGEANDDHBBM, fCMKJABEDAA, (object GLMFLEDLPEK) =>
			{
				MJEHBLPCCGB?.Invoke();
			});
		}

		private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem MHKAFCPGLBK)
		{
			NECLODHBIGM nECLODHBIGM = (NECLODHBIGM)MHKAFCPGLBK.DMLAAAJAFLL;
			if (EJAMIIOLPOA == CPKIFNACGID.BuyList)
			{
				HJLJFPGFOCL gNDLHCJGACJ = DJJPIPBELGF.get_Item(JFDBEBMJNEE);
				nECLODHBIGM.DLHBNCPCGCN(gNDLHCJGACJ, BAKJLBOOAIM);
			}
			else if (EJAMIIOLPOA == CPKIFNACGID.SellList)
			{
				int num = LDPHKKHNCEC - KPDOIKNCPDE;
				if (num == 0 || JFDBEBMJNEE > 0)
				{
					uint gNJBJFIDANB = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.EJDJJAOGPIC[JFDBEBMJNEE - num];
					nECLODHBIGM.JPAABHMJIIH(gNJBJFIDANB, IGOPICOKBIJ);
				}
				else
				{
					uint num2 = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE).GEHDGIPELJC;
					int nDAJIFBFOHE = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
					nECLODHBIGM.ONOJLIGNEBD(num2, nDAJIFBFOHE, IGOPICOKBIJ);
				}
			}
		}
	}

	public enum DNPFAFFAJFE
	{
		Chip,
		GradePoint
	}

	public enum CPKIFNACGID
	{
		BuyList,
		BuyInfo,
		SellList,
		SellInfo
	}

	public enum MFJAKCKNOGA
	{
		BuyChip,
		RefreshShop,
		EndShop,
		SellChip,
		SellGrade
	}

	public sealed class HDILGKJGLHO
	{
		public uint NGOCNKHHEDF;

		public uint NLFJFHKMJDB;

		public Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> CDGBJPIFIIN;

		public HDILGKJGLHO(uint KHLMPDEDEAD, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
		{
			CDGBJPIFIIN = MLMFBAEMDBM;
			NGOCNKHHEDF = KHLMPDEDEAD;
		}
	}

	private Text JHDIHPGMDDG;

	private Text NEPANOGJEJB;

	private RectTransform OOMFNDCEKIO;

	private RectTransform NIEIKMGILCG;

	private Animator IIELBLPBLKC;

	private ScrollListChild FIAINMNCOJN;

	private HDILGKJGLHO ADDKIFNONCJ;

	private readonly global::HPDPDBICJFG<CLECBAIABHH> MJPGHMECBDF = new global::HPDPDBICJFG<CLECBAIABHH>();

	private OPNNNGFJNKI PIAHLODIFLM;

	private NCPGPALAMJI PFFHDOKNIEG;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		Singleton<MessageSystemEx>.Instance.RemoveListener(28008u, HEDGOPKAPFA);
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private void OFCFOOPGLKI()
	{
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, 0u, 1u, (int FKDGMKKJAJA) =>
		{
			if (FKDGMKKJAJA == -1000001)
			{
				PIAHLODIFLM.AOOHCEOCMDM();
			}
		}, this);
	}

	public BGCAEFOEOLA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void EIJOJGIIHLP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.MKIHGGEICGG().Count > 0)
			{
				PDOCNHDPILG.NFNBMOCJFFN();
			}
			DLJBHKHHFLG(CPKIFNACGID.BuyList);
		}
	}

	[CompilerGenerated]
	private void NDIJNPCKKLI(int BLOKOFNGPFD)
	{
		if (BLOKOFNGPFD == -1000001)
		{
			NLDOADIGHNG();
		}
	}

	private void HEDGOPKAPFA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PIAHLODIFLM.AOOHCEOCMDM();
	}

	private void OKKMFCELPDI(uint IHCHOJFOAAJ)
	{
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, IHCHOJFOAAJ, 3u, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Handle with invalid row number.*/;
			}
			/*Error near IL_0019: Unknown opcode: 0xB1*/;
		}, this);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	public void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueStoreDialog);
	}

	private void GGMDADOHODD(CPKIFNACGID DLPNOHGPCCJ, uint IHCHOJFOAAJ, DNPFAFFAJFE CDIPFANGEPI)
	{
		switch (DLPNOHGPCCJ)
		{
		case CPKIFNACGID.BuyList:
			PIAHLODIFLM.BNMIMODLHDJ();
			PFFHDOKNIEG.FJCKNDEFDKB(CPKIFNACGID.BuyInfo, IHCHOJFOAAJ, CDIPFANGEPI);
			break;
		case CPKIFNACGID.SellList:
			PIAHLODIFLM.BNMIMODLHDJ();
			PFFHDOKNIEG.FJCKNDEFDKB(CPKIFNACGID.SellInfo, IHCHOJFOAAJ, CDIPFANGEPI);
			break;
		case CPKIFNACGID.BuyInfo:
			CGCMAMAOMAF(IHCHOJFOAAJ);
			break;
		case CPKIFNACGID.SellInfo:
			switch (CDIPFANGEPI)
			{
			case DNPFAFFAJFE.Chip:
				OKKMFCELPDI(IHCHOJFOAAJ);
				break;
			case DNPFAFFAJFE.GradePoint:
				ILFKFICNPHN(IHCHOJFOAAJ);
				break;
			}
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("超出预期的Case");
			break;
		}
	}

	[CompilerGenerated]
	private void HLEMHBPDGEF(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Handle with invalid row number.*/;
		}
		/*Error near IL_0019: Unknown opcode: 0xB1*/;
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JHDIHPGMDDG = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		NEPANOGJEJB = componentInChildren.GMBACJEEACH<Text>("mText_Info");
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
		OOMFNDCEKIO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		NIEIKMGILCG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		FIAINMNCOJN = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_Tab");
		CLECBAIABHH pKLEOMAJGNO = new CLECBAIABHH(FIAINMNCOJN.JBJILGPFMHJ() as RectTransform, CPKIFNACGID.BuyList);
		MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO);
		CLECBAIABHH pKLEOMAJGNO2 = new CLECBAIABHH(FIAINMNCOJN.JBJILGPFMHJ() as RectTransform, CPKIFNACGID.SellList);
		MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO2);
		MJPGHMECBDF.CPJBEGADIPP();
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		PIAHLODIFLM = new OPNNNGFJNKI(OOMFNDCEKIO, GGMDADOHODD, OFCFOOPGLKI, NDEJNAPFEKH);
		PFFHDOKNIEG = new NCPGPALAMJI(NIEIKMGILCG, DNCCFPAPMGL, GGMDADOHODD);
		Singleton<MessageSystemEx>.Instance.AddListener(28008u, HEDGOPKAPFA);
	}

	protected override void CGECMKLPJAO()
	{
		uint nGOCNKHHEDF = ADDKIFNONCJ.NGOCNKHHEDF;
		FOJOOBLJPJM fOJOOBLJPJM = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(nGOCNKHHEDF);
		JEHHFLALMDF dataById = LKPKEOCIFAI.OMLKJLIMFAL.GetDataById(fOJOOBLJPJM.BLDJLHNKEBF);
		JHDIHPGMDDG.text = dataById.CHBKPEIDKKI.EFBNCCHMFCE;
		NEPANOGJEJB.text = dataById.BJGOCKDBDIN.EFBNCCHMFCE;
	}

	private void DLJBHKHHFLG(CPKIFNACGID PAPJDGEPNMB)
	{
		PFFHDOKNIEG.BNMIMODLHDJ();
		switch (PAPJDGEPNMB)
		{
		case CPKIFNACGID.BuyList:
			PIAHLODIFLM.FJCKNDEFDKB(PAPJDGEPNMB, ADDKIFNONCJ.NGOCNKHHEDF);
			break;
		case CPKIFNACGID.SellList:
			PIAHLODIFLM.FJCKNDEFDKB(PAPJDGEPNMB, null);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("超出预期的Case");
			break;
		}
	}

	[CompilerGenerated]
	private void NFFCGNAMHGP(int FKDGMKKJAJA)
	{
		if (FKDGMKKJAJA == -1000001)
		{
			PIAHLODIFLM.AOOHCEOCMDM();
		}
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		CLECBAIABHH cLECBAIABHH = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM);
		DLJBHKHHFLG(cLECBAIABHH.DLPNOHGPCCJ);
	}

	private void NDEJNAPFEKH()
	{
		string fGEANDDHBBM = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(393019L).NHIJNFCHPLL.EFBNCCHMFCE;
		string fCMKJABEDAA = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381084L).NHIJNFCHPLL.EFBNCCHMFCE;
		MessageBox.DIONNNOHNPO(fGEANDDHBBM, fCMKJABEDAA, (object GLMFLEDLPEK) =>
		{
			PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, 0u, 2u, (int BLOKOFNGPFD) =>
			{
				if (BLOKOFNGPFD == -1000001)
				{
					NLDOADIGHNG();
				}
			}, this);
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	[CompilerGenerated]
	private void LEPGNOBPING(object GLMFLEDLPEK)
	{
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, 0u, 2u, (int BLOKOFNGPFD) =>
		{
			if (BLOKOFNGPFD == -1000001)
			{
				NLDOADIGHNG();
			}
		}, this);
	}

	[CompilerGenerated]
	private void DBELHCAOBFD(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Handle with invalid row number.*/;
		}
		/*Error near IL_0019: Unknown opcode: 0xB1*/;
	}

	protected override void FAGHHFMMNLH()
	{
		ADDKIFNONCJ = (HDILGKJGLHO)MMCIMBBDCPD.CEGOMBCLFEM;
		ADDKIFNONCJ.CDGBJPIFIIN?.Invoke(this);
		MJPGHMECBDF.MLOGMAKDOEA(0);
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, NDEJNAPFEKH);
	}

	private void CGCMAMAOMAF(uint IHCHOJFOAAJ)
	{
		JDGJMNINNHB dataById = LKPKEOCIFAI.PIMMOKNCMFC.GetDataById(IHCHOJFOAAJ);
		if (PBHNNFLPLEH.GMBACJEEACH().PNGNACJJFFJ < IAGMCJFLOIF.PCHPKIBLJMJ(dataById.OFKJHKMEIFI))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(381098));
			return;
		}
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, IHCHOJFOAAJ, 0u, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.MKIHGGEICGG().Count > 0)
				{
					PDOCNHDPILG.NFNBMOCJFFN();
				}
				DLJBHKHHFLG(CPKIFNACGID.BuyList);
			}
		}, this);
	}

	private void ILFKFICNPHN(uint INBEPFFJIJG)
	{
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.NGOCNKHHEDF, INBEPFFJIJG, 4u, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Handle with invalid row number.*/;
			}
			/*Error near IL_0019: Unknown opcode: 0xB1*/;
		}, this);
	}

	private void DNCCFPAPMGL(CPKIFNACGID PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case CPKIFNACGID.BuyInfo:
			DLJBHKHHFLG(CPKIFNACGID.BuyList);
			break;
		case CPKIFNACGID.SellInfo:
			DLJBHKHHFLG(CPKIFNACGID.SellList);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("超出预期的Case");
			break;
		}
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}
}

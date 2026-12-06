using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLJDGPGEKFC : AAKMOBMEIBK
{
	public sealed class KFMPOFGNCPC
	{
		public uint NGOCNKHHEDF;

		public KJGONKDLOBH.DAMLBNLCDNF.BHHOAIFIMDG KBDNCCKEGNE;

		public KFMPOFGNCPC()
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

	private class IBKJBAAFNPM
	{
		private class CJPFELKMBOH
		{
			[CompilerGenerated]
			private sealed class JIPAGAFFAJK
			{
				public Action<uint, BGCAEFOEOLA.DNPFAFFAJFE> clickCallback;

				public KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ Good;

				internal void JBIILEAGKBO(GameObject go)
				{
					clickCallback(Good.MFBEFLKHIHE, BGCAEFOEOLA.DNPFAFFAJFE.Chip);
				}

				public JIPAGAFFAJK()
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
			private sealed class MHFHHIIHPAL
			{
				public Action<uint, BGCAEFOEOLA.DNPFAFFAJFE> clickCallback;

				public uint chipId;

				public MHFHHIIHPAL()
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

				internal void MPGDANFMADL(GameObject go)
				{
					clickCallback(chipId, BGCAEFOEOLA.DNPFAFFAJFE.Chip);
				}
			}

			[CompilerGenerated]
			private sealed class GMCLGHGEKBL
			{
				public Action<uint, BGCAEFOEOLA.DNPFAFFAJFE> clickCallback;

				public uint gradeItemId;

				internal void EEAPPEJHOLL(GameObject go)
				{
					clickCallback(gradeItemId, BGCAEFOEOLA.DNPFAFFAJFE.GradePoint);
				}

				public GMCLGHGEKBL()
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

			private Transform GPCJCKIGILB;

			private Text MCKDIJJNMLD;

			private Transform PBGFHFJNLCL;

			private Text OEKHCABEHBI;

			private ScrollListChild IDKIGMLEKIJ;

			private Text FJEAONFIMDO;

			private Image GEJDEBKKECA;

			private List<FFPIGGNICOC> FOBIFDPPPIF = new List<FFPIGGNICOC>();

			private string NKNEFHJFHCB = "Img_RogueStore_Qulity";

			public void JPAABHMJIIH(uint GNJBJFIDANB, Action<uint, BGCAEFOEOLA.DNPFAFFAJFE> OBCBPFPFOEO)
			{
				MHFHHIIHPAL CS_0024_003C_003E8__locals6 = new MHFHHIIHPAL();
				CS_0024_003C_003E8__locals6.clickCallback = OBCBPFPFOEO;
				CS_0024_003C_003E8__locals6.chipId = GNJBJFIDANB;
				CFDCFBABLGI dataById = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(CS_0024_003C_003E8__locals6.chipId);
				if (dataById == null)
				{
					return;
				}
				BHNFPHEOOOF.KJKHOEOBEPE(JLDANEKNAAH: true);
				OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				FFMKONOGMHJ.interactable = true;
				FFMKONOGMHJ.enabled = true;
				CDNBMAPHDML.text = dataById.ODJFMEBCBCH.ToString();
				CDNBMAPHDML.color = Color.white;
				KOLGCLAAODI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				CFGBJPGNJED.DMDCAAIMKDO(MCMDOCNFDEG.NAOCIAMOKPF(CS_0024_003C_003E8__locals6.chipId));
				DFHHFKMMNIG.DMDCAAIMKDO(MCMDOCNFDEG.ABGJBFFJCKP(dataById.ICLJHEGOPKG));
				IPLLMDAOLKH.DMDCAAIMKDO(IKNJDCOHGPN.GMBACJEEACH().FLBBEBIGFCG());
				NDJLMJHLAGO.DMDCAAIMKDO(MCMDOCNFDEG.LKOOCFJJGBK(dataById.LCHEENAAGGA));
				MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals6.clickCallback(CS_0024_003C_003E8__locals6.chipId, BGCAEFOEOLA.DNPFAFFAJFE.Chip);
				};
				IDKIGMLEKIJ.PNIJEOPHBEE();
				for (int num = 0; num < dataById.PAPJDGEPNMB.Count; num++)
				{
					uint mDBGKGEPCJF = dataById.PAPJDGEPNMB[num];
					uint pLBJLNMMDCI = dataById.PLBJLNMMDCI[num];
					if (FFPIGGNICOC.PMEGHDFENGF(IDKIGMLEKIJ, mDBGKGEPCJF, pLBJLNMMDCI, out var JBMGLMIFHMB))
					{
						FOBIFDPPPIF.Add(JBMGLMIFHMB);
					}
				}
				GPCJCKIGILB.KJKHOEOBEPE(JLDANEKNAAH: false);
				PBGFHFJNLCL.KJKHOEOBEPE(JLDANEKNAAH: false);
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				GEJDEBKKECA.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById.LLHOLOLDGHL);
			}

			private void JBEJHCCNODH()
			{
				foreach (FFPIGGNICOC item in FOBIFDPPPIF)
				{
					item.MHEEICBDOEE();
				}
				FOBIFDPPPIF.Clear();
				IDKIGMLEKIJ.PNIJEOPHBEE();
			}

			public CJPFELKMBOH(RectTransform IIHMKDNGOAA)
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
				GPCJCKIGILB = componentInChildren.GMBACJEEACH<Transform>("mTrans_DiscountNum");
				MCKDIJJNMLD = componentInChildren.GMBACJEEACH<Text>("mText_Discount");
				PBGFHFJNLCL = componentInChildren.GMBACJEEACH<Transform>("mTrans_DiscountNumTop");
				OEKHCABEHBI = componentInChildren.GMBACJEEACH<Text>("mText_DiscountTop");
				IDKIGMLEKIJ = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_Point");
				FJEAONFIMDO = componentInChildren.GMBACJEEACH<Text>("mText_None");
				GEJDEBKKECA = componentInChildren.GMBACJEEACH<Image>("mImg_Line");
			}

			public void DLHBNCPCGCN(KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ DCPKOHGAGFB, uint MOCPFBGAAKB, Action<uint, BGCAEFOEOLA.DNPFAFFAJFE> OBCBPFPFOEO)
			{
				JIPAGAFFAJK CS_0024_003C_003E8__locals11 = new JIPAGAFFAJK();
				CS_0024_003C_003E8__locals11.clickCallback = OBCBPFPFOEO;
				CS_0024_003C_003E8__locals11.Good = DCPKOHGAGFB;
				CLHIMHMHKJI dataById = LKPKEOCIFAI.KPNOKEDLEBN.GetDataById(CS_0024_003C_003E8__locals11.Good.MFBEFLKHIHE);
				JBEJHCCNODH();
				bool flag = CS_0024_003C_003E8__locals11.Good.MPHEEEAHEIG != 0;
				string text = HOMJKCMHFCE.OEFJKLGKDEC(381080);
				switch (CS_0024_003C_003E8__locals11.Good.CIPEAMBIJIN)
				{
				case KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK.Chip:
				{
					DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
					uint num = CS_0024_003C_003E8__locals11.Good.HFECNFHCGGM;
					CFDCFBABLGI dataById3 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(num);
					DFHHFKMMNIG.NOKAKOLECDM(MCMDOCNFDEG.ABGJBFFJCKP(dataById3.ICLJHEGOPKG));
					KOLGCLAAODI.text = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
					CFGBJPGNJED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById3.HFECNFHCGGM));
					ELKMHGBIGDD dataById4 = LKPKEOCIFAI.LBOIHEKPNBC.GetDataById(dataById3.LCHEENAAGGA);
					NDJLMJHLAGO.DMDCAAIMKDO(MCMDOCNFDEG.LKOOCFJJGBK(dataById4.LCHEENAAGGA));
					GEJDEBKKECA.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById3.LLHOLOLDGHL);
					IDKIGMLEKIJ.PNIJEOPHBEE();
					for (int i = 0; i < dataById3.PAPJDGEPNMB.Count; i++)
					{
						uint mDBGKGEPCJF = dataById3.PAPJDGEPNMB[i];
						uint pLBJLNMMDCI = dataById3.PLBJLNMMDCI[i];
						if (FFPIGGNICOC.PMEGHDFENGF(IDKIGMLEKIJ, mDBGKGEPCJF, pLBJLNMMDCI, out var JBMGLMIFHMB))
						{
							FOBIFDPPPIF.Add(JBMGLMIFHMB);
						}
					}
					if (flag && IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FNBPIHNEPNK().Contains(num))
					{
						flag = false;
						text = HOMJKCMHFCE.OEFJKLGKDEC(382151);
					}
					break;
				}
				case KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK.Precious:
				{
					OKIMLLFDIBM dataById5 = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(CS_0024_003C_003E8__locals11.Good.HFECNFHCGGM);
					KOLGCLAAODI.text = dataById5.MOLMKCBPIAH.EFBNCCHMFCE;
					CFGBJPGNJED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById5.HFECNFHCGGM));
					DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
					NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
					OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById5.HFECNFHCGGM);
					GEJDEBKKECA.color = APCFNMEIDEM.ONJGAEDNGAH(oIJFLKHENML?.LLHOLOLDGHL ?? 0);
					break;
				}
				case KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK.Item:
				{
					string s = LKPKEOCIFAI.EHDLFFNCHIA.GetDataById(CS_0024_003C_003E8__locals11.Good.HFECNFHCGGM).BLBAOLKJKLI.Split(':').First();
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(uint.Parse(s));
					if (dataById2 != null)
					{
						KOLGCLAAODI.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
						CFGBJPGNJED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(CS_0024_003C_003E8__locals11.Good.HFECNFHCGGM));
						GEJDEBKKECA.color = APCFNMEIDEM.ONJGAEDNGAH(dataById2.LLHOLOLDGHL);
					}
					DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
					NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
					break;
				}
				}
				BHNFPHEOOOF.KJKHOEOBEPE(flag);
				OBOEPKHJEBJ.KJKHOEOBEPE(!flag);
				FFMKONOGMHJ.enabled = flag;
				FJEAONFIMDO.text = text;
				LKPKEOCIFAI.KPNOKEDLEBN.ForcePreLoadAll();
				IPLLMDAOLKH.DMDCAAIMKDO(IKNJDCOHGPN.GMBACJEEACH().FLBBEBIGFCG());
				GPCJCKIGILB.KJKHOEOBEPE(MOCPFBGAAKB != 0);
				PBGFHFJNLCL.KJKHOEOBEPE(MOCPFBGAAKB != 0);
				MCKDIJJNMLD.text = MOCPFBGAAKB.ToString();
				float num2 = (float)(0L - (long)MOCPFBGAAKB) / 1000f;
				uint num3 = dataById.LJIKGLFJAPD * (1000 - MOCPFBGAAKB) / 1000;
				CDNBMAPHDML.text = num3.ToString(CultureInfo.InvariantCulture);
				OEKHCABEHBI.text = num2.ToString("P0");
				MCKDIJJNMLD.text = dataById.LJIKGLFJAPD.ToString();
				CDNBMAPHDML.color = ((IKNJDCOHGPN.GMBACJEEACH().DOGGLNKNBCK >= num3 * 100 / 100) ? Color.white : OGHFECDKBND.JPDCCPKBBJJ("D44848"));
				MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals11.clickCallback(CS_0024_003C_003E8__locals11.Good.MFBEFLKHIHE, BGCAEFOEOLA.DNPFAFFAJFE.Chip);
				};
			}

			public void ONOJLIGNEBD(uint PDLGHJCIOPD, int NDAJIFBFOHE, Action<uint, BGCAEFOEOLA.DNPFAFFAJFE> OBCBPFPFOEO)
			{
				GMCLGHGEKBL CS_0024_003C_003E8__locals6 = new GMCLGHGEKBL();
				CS_0024_003C_003E8__locals6.clickCallback = OBCBPFPFOEO;
				CS_0024_003C_003E8__locals6.gradeItemId = PDLGHJCIOPD;
				BHNFPHEOOOF.KJKHOEOBEPE(JLDANEKNAAH: true);
				OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				GPCJCKIGILB.KJKHOEOBEPE(JLDANEKNAAH: false);
				PBGFHFJNLCL.KJKHOEOBEPE(JLDANEKNAAH: false);
				FFMKONOGMHJ.interactable = true;
				FFMKONOGMHJ.enabled = true;
				uint num = IKNJDCOHGPN.GMBACJEEACH().MFHLNIOHNNB.NEHAAJCANMG;
				uint num2 = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(num).ADHKDLPHCAL;
				CDNBMAPHDML.text = num2.ToString();
				CDNBMAPHDML.color = Color.white;
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals6.gradeItemId);
				KOLGCLAAODI.text = $"{oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE}×{NDAJIFBFOHE}";
				IDKIGMLEKIJ.PNIJEOPHBEE();
				CFGBJPGNJED.DMDCAAIMKDO(APCFNMEIDEM.JDOODAFMHIC(CS_0024_003C_003E8__locals6.gradeItemId));
				IPLLMDAOLKH.DMDCAAIMKDO(IKNJDCOHGPN.GMBACJEEACH().FLBBEBIGFCG());
				MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals6.clickCallback(CS_0024_003C_003E8__locals6.gradeItemId, BGCAEFOEOLA.DNPFAFFAJFE.GradePoint);
				};
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				DFHHFKMMNIG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}

		private class IFNDDMICIJL
		{
			private Text DGPBBMGILFB;

			private Image GCLAMIDCKEG;

			private GFButton BHMBNPHKLKN;

			private uint KOKKEMABOMA;

			private Action<uint> ONMKNHDHAHB;

			public IFNDDMICIJL(Transform IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				DGPBBMGILFB = componentInChildren.GMBACJEEACH<Text>("mText_Coin");
				GCLAMIDCKEG = componentInChildren.GMBACJEEACH<Image>("mImg_Icon");
				BHMBNPHKLKN = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Self");
				MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = GDDFKIBFNCD;
			}

			private void GDDFKIBFNCD(GameObject PJIBLJBPEAO)
			{
				ONMKNHDHAHB?.Invoke(KOKKEMABOMA);
			}

			public void OOBMAFNFHCM()
			{
				IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
				if (KOKKEMABOMA == iKNJDCOHGPN.PINOENKOCNO)
				{
					DGPBBMGILFB.text = IKNJDCOHGPN.GMBACJEEACH().DOGGLNKNBCK.ToString();
				}
				if (KOKKEMABOMA == iKNJDCOHGPN.PEOPIGNALKL)
				{
					DGPBBMGILFB.text = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL.ToString();
				}
			}

			public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Action<uint> ONMKNHDHAHB)
			{
				KOKKEMABOMA = IHCHOJFOAAJ;
				this.ONMKNHDHAHB = ONMKNHDHAHB;
				Sprite iFECOKPIPNB = APCFNMEIDEM.JDOODAFMHIC(KOKKEMABOMA);
				GCLAMIDCKEG.DMDCAAIMKDO(iFECOKPIPNB);
			}
		}

		private Transform IIHMKDNGOAA;

		private Button NMOFHMIGCCH;

		private Button HBNFJLJDLNP;

		private ScrollListChild DENNFOKMKML;

		private SuperGridScrollerController CMKMNMPAKDE;

		private RectTransform ABDALNLHEPI;

		private readonly List<IFNDDMICIJL> EIPHCFFEKOJ = new List<IFNDDMICIJL>();

		private object JPCDKDEOKMG;

		[CompilerGenerated]
		private uint HDNLJHELHCP__BackingField;

		private BGCAEFOEOLA.CPKIFNACGID EJAMIIOLPOA;

		private List<KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ> JNFMCAEFJHK = new List<KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ>();

		private int KPDOIKNCPDE;

		private int LDPHKKHNCEC;

		private Action<BGCAEFOEOLA.CPKIFNACGID, uint, BGCAEFOEOLA.DNPFAFFAJFE> FJPNCCPGHLL;

		private Action MJEHBLPCCGB;

		private Action HNLONHNHEBM;

		private Func<bool> OHIJDPNOKCM;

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

		private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem MHKAFCPGLBK)
		{
			CJPFELKMBOH cJPFELKMBOH = (CJPFELKMBOH)MHKAFCPGLBK.DMLAAAJAFLL;
			if (EJAMIIOLPOA == BGCAEFOEOLA.CPKIFNACGID.BuyList)
			{
				KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ mDDDAAEBCDJ = JNFMCAEFJHK.get_Item(JFDBEBMJNEE);
				uint mOCPFBGAAKB = POIJEJDPCDK(mDDDAAEBCDJ.CIPEAMBIJIN);
				cJPFELKMBOH.DLHBNCPCGCN(mDDDAAEBCDJ, mOCPFBGAAKB, BAKJLBOOAIM);
			}
			else if (EJAMIIOLPOA == BGCAEFOEOLA.CPKIFNACGID.SellList)
			{
				int num = LDPHKKHNCEC - KPDOIKNCPDE;
				if (num == 0 || JFDBEBMJNEE > 0)
				{
					uint gNJBJFIDANB = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FNBPIHNEPNK().get_Item(JFDBEBMJNEE - num);
					cJPFELKMBOH.JPAABHMJIIH(gNJBJFIDANB, IGOPICOKBIJ);
				}
				else
				{
					uint pDLGHJCIOPD = IKNJDCOHGPN.GMBACJEEACH().PEOPIGNALKL;
					int nDAJIFBFOHE = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL;
					cJPFELKMBOH.ONOJLIGNEBD(pDLGHJCIOPD, nDAJIFBFOHE, IGOPICOKBIJ);
				}
			}
		}

		private uint POIJEJDPCDK(KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK PAPJDGEPNMB)
		{
			uint lCOENBNFJBE = (uint)JPCDKDEOKMG;
			IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE).ILENIMLDAGC.ABBIAMLCMGM.TryGetValue((uint)PAPJDGEPNMB, out var value);
			return value;
		}

		[CompilerGenerated]
		private void GDODJEPIOCK(object GLMFLEDLPEK)
		{
			MJEHBLPCCGB?.Invoke();
		}

		private unsafe void BAKJLBOOAIM(uint IHCHOJFOAAJ, BGCAEFOEOLA.DNPFAFFAJFE PAPJDGEPNMB)
		{
			//IL_0009: Invalid comparison between F8 and I4
			//IL_000c: Invalid comparison between Unknown and I4
			//IL_001d: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 77 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
			if ((double)/*Error near IL_0008: Stack underflow*/ != 8.0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000e: Stack underflow*/ < 8)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: stloc 3 (out-of-bounds)*/;
			if (*(ushort*)(nint)/*Error near IL_0012: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nuint)unchecked((nint)null) > (nuint)6u)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_001f: Stack underflow*/ > *(long*)(nint)/*Error near IL_001b: ldloc 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0024: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0026: Stack underflow*/ <= /*Error near IL_0026: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public void AOOHCEOCMDM()
		{
			if (EJAMIIOLPOA == BGCAEFOEOLA.CPKIFNACGID.BuyList)
			{
				JNFMCAEFJHK.Clear();
				uint lCOENBNFJBE = (uint)JPCDKDEOKMG;
				GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE);
				if (gCKIFJJBDKO.ILENIMLDAGC != null)
				{
					KJGONKDLOBH.DAMLBNLCDNF.BHHOAIFIMDG iLENIMLDAGC = gCKIFJJBDKO.ILENIMLDAGC;
					JNFMCAEFJHK.AddRange(iLENIMLDAGC.KDNNCALAFPA);
					uint num = iLENIMLDAGC.FLJIBJPOFDB;
					NMOFHMIGCCH.KJKHOEOBEPE(num != 0);
				}
				CMKMNMPAKDE.FHFAPLPACHG(JNFMCAEFJHK.Count);
				CMKMNMPAKDE.OOBMAFNFHCM();
				CMKMNMPAKDE.GetComponentInChildren<AutoScrollFade>()?.EMIDGKKCKEG();
				ABDALNLHEPI.KJKHOEOBEPE(JNFMCAEFJHK.Count == 0);
				CMKMNMPAKDE.gameObject.KJKHOEOBEPE(JNFMCAEFJHK.Count != 0);
			}
		}

		public IBKJBAAFNPM(RectTransform IIHMKDNGOAA, Action<BGCAEFOEOLA.CPKIFNACGID, uint, BGCAEFOEOLA.DNPFAFFAJFE> FJPNCCPGHLL, Action MJEHBLPCCGB, Action HNLONHNHEBM, Func<bool> EEFLOEEKOON)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			this.FJPNCCPGHLL = FJPNCCPGHLL;
			this.MJEHBLPCCGB = MJEHBLPCCGB;
			this.HNLONHNHEBM = HNLONHNHEBM;
			OHIJDPNOKCM = EEFLOEEKOON;
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			NMOFHMIGCCH = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpRefresh ");
			HBNFJLJDLNP = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpLeave");
			DENNFOKMKML = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_CoinRoot");
			CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
			ABDALNLHEPI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Empty");
			IFNDDMICIJL iFNDDMICIJL = new IFNDDMICIJL(DENNFOKMKML.JBJILGPFMHJ());
			iFNDDMICIJL.PKBKGFGNFBL(IKNJDCOHGPN.GMBACJEEACH().PINOENKOCNO, FCPADAMKFMA);
			IFNDDMICIJL iFNDDMICIJL2 = new IFNDDMICIJL(DENNFOKMKML.JBJILGPFMHJ());
			iFNDDMICIJL2.PKBKGFGNFBL(IKNJDCOHGPN.GMBACJEEACH().PEOPIGNALKL, FCPADAMKFMA);
			EIPHCFFEKOJ.Add(iFNDDMICIJL);
			EIPHCFFEKOJ.Add(iFNDDMICIJL2);
			MHCKECCEIAH.DCCGIKDBLPO(NMOFHMIGCCH).onClick = IIPMFMPDKFC;
			MHCKECCEIAH.DCCGIKDBLPO(HBNFJLJDLNP).onClick = JGKJIHJDMAF;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
			CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		}

		private void JGKJIHJDMAF(GameObject PJIBLJBPEAO)
		{
			if (!OHIJDPNOKCM())
			{
				HNLONHNHEBM?.Invoke();
			}
		}

		private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
		{
			CJPFELKMBOH iMBDBDFDNLH = new CJPFELKMBOH(BPNAMLNEDMJ.HEBBAPGFALO);
			BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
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

		private unsafe void IGOPICOKBIJ(uint IHCHOJFOAAJ, BGCAEFOEOLA.DNPFAFFAJFE PAPJDGEPNMB)
		{
			//IL_0009: Invalid comparison between F8 and I4
			//IL_000c: Invalid comparison between Unknown and I4
			//IL_001d: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 77 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
			if ((double)/*Error near IL_0008: Stack underflow*/ != 8.0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000e: Stack underflow*/ < 8)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: stloc 3 (out-of-bounds)*/;
			if (*(ushort*)(nint)/*Error near IL_0012: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nuint)unchecked((nint)null) > (nuint)6u)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_001f: Stack underflow*/ > *(long*)(nint)/*Error near IL_001b: ldloc 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0024: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0026: Stack underflow*/ <= /*Error near IL_0026: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public void BNMIMODLHDJ()
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		public void FJCKNDEFDKB(BGCAEFOEOLA.CPKIFNACGID DLPNOHGPCCJ, object DMLAAAJAFLL)
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EJAMIIOLPOA = DLPNOHGPCCJ;
			JPCDKDEOKMG = DMLAAAJAFLL;
			EGIBJECGAHC = 0u;
			foreach (IFNDDMICIJL item in EIPHCFFEKOJ)
			{
				item.OOBMAFNFHCM();
			}
			switch (DLPNOHGPCCJ)
			{
			case BGCAEFOEOLA.CPKIFNACGID.BuyList:
				NMOFHMIGCCH.KJKHOEOBEPE(JLDANEKNAAH: true);
				AOOHCEOCMDM();
				break;
			case BGCAEFOEOLA.CPKIFNACGID.SellList:
				NMOFHMIGCCH.KJKHOEOBEPE(JLDANEKNAAH: false);
				BLGIMLCIPHJ();
				break;
			default:
				ICGIBJMKKJL.HCACLDKOOCC("预期外的Case");
				break;
			}
		}

		public void BLGIMLCIPHJ()
		{
			if (EJAMIIOLPOA == BGCAEFOEOLA.CPKIFNACGID.SellList)
			{
				int num = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL;
				KPDOIKNCPDE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FNBPIHNEPNK().Count;
				LDPHKKHNCEC = KPDOIKNCPDE + ((num > 0) ? 1 : 0);
				CMKMNMPAKDE.FHFAPLPACHG(LDPHKKHNCEC);
				CMKMNMPAKDE.OOBMAFNFHCM();
				CMKMNMPAKDE.GetComponentInChildren<AutoScrollFade>()?.EMIDGKKCKEG();
				ABDALNLHEPI.KJKHOEOBEPE(LDPHKKHNCEC == 0);
				CMKMNMPAKDE.gameObject.KJKHOEOBEPE(LDPHKKHNCEC != 0);
			}
		}

		private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
		{
			if (EJAMIIOLPOA != BGCAEFOEOLA.CPKIFNACGID.BuyList)
			{
				ICGIBJMKKJL.HCACLDKOOCC("不应该出现此类情况, StoreType:{0}", EJAMIIOLPOA);
			}
			else if (!OHIJDPNOKCM())
			{
				string fGEANDDHBBM = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(393019L).NHIJNFCHPLL.EFBNCCHMFCE;
				string fCMKJABEDAA = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381083L).NHIJNFCHPLL.EFBNCCHMFCE;
				MessageBox.DIONNNOHNPO(fGEANDDHBBM, fCMKJABEDAA, (object GLMFLEDLPEK) =>
				{
					MJEHBLPCCGB?.Invoke();
				});
			}
		}
	}

	private class DEADNNGHFEM
	{
		private class NCHDAOHDFCJ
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

			private void KEPHIOPCAGL(GameObject PJIBLJBPEAO)
			{
				int iMBDBDFDNLH = Mathf.Clamp(ODDJFLOFBKC + 1, AHODKMPDNEP, HIDMHKCBMGC);
				JOJKLMHPBEM(iMBDBDFDNLH);
				FDFENBKFLKN.value = ODDJFLOFBKC;
			}

			private void OJCDFMKMGAA(GameObject PJIBLJBPEAO)
			{
				int iMBDBDFDNLH = Mathf.Clamp(ODDJFLOFBKC - 1, AHODKMPDNEP, HIDMHKCBMGC);
				JOJKLMHPBEM(iMBDBDFDNLH);
				FDFENBKFLKN.value = ODDJFLOFBKC;
			}

			public void FPNPPHIPMGF(bool ECACABAAFDJ)
			{
				IIHMKDNGOAA.KJKHOEOBEPE(ECACABAAFDJ);
			}

			public NCHDAOHDFCJ(LuaBindingNew PEGKPGKABMP, Action<int> MMCHBFKHKHF)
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
		}

		[CompilerGenerated]
		private sealed class PJMBLPAODDA
		{
			public bool sellGrade;

			public DEADNNGHFEM _003C_003E4__this;

			public PJMBLPAODDA()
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
					_003C_003E4__this.OEKDKPILFBG?.Invoke(_003C_003E4__this.NCKJEFLCKJB, _003C_003E4__this.OKIPCCAJOFO, _003C_003E4__this.CDIPFANGEPI);
				}
			}
		}

		private Transform IIHMKDNGOAA;

		private Text KOLGCLAAODI;

		private Text DFOLEKILEPC;

		private Image BLDFCICNGNG;

		private Text GKDAMMHNMJI;

		private Transform GPCJCKIGILB;

		private Text MCKDIJJNMLD;

		private Image AKAENLCMLMC;

		private Image NDJLMJHLAGO;

		private RectTransform ADAHBEBOHOC;

		private Text JNGFGGOFEBF;

		private Image IHNBMGHHLED;

		private Text FKAHFHHLJGI;

		private NCHDAOHDFCJ CCNOBMJLGBA;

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

		private BGCAEFOEOLA.CPKIFNACGID NCKJEFLCKJB;

		private uint OKIPCCAJOFO;

		private BGCAEFOEOLA.DNPFAFFAJFE CDIPFANGEPI;

		private Action<BGCAEFOEOLA.CPKIFNACGID> OEJGMACPIOE;

		private Action<BGCAEFOEOLA.CPKIFNACGID, uint, BGCAEFOEOLA.DNPFAFFAJFE> OEKDKPILFBG;

		private Func<bool> PJCPDPBONMD;

		public void FJCKNDEFDKB(BGCAEFOEOLA.CPKIFNACGID DLPNOHGPCCJ, uint IHCHOJFOAAJ, BGCAEFOEOLA.DNPFAFFAJFE CDIPFANGEPI)
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
			OKIPCCAJOFO = IHCHOJFOAAJ;
			NCKJEFLCKJB = DLPNOHGPCCJ;
			this.CDIPFANGEPI = CDIPFANGEPI;
			if (NCKJEFLCKJB == BGCAEFOEOLA.CPKIFNACGID.BuyInfo)
			{
				DMPODGEKBON();
			}
			else if (NCKJEFLCKJB == BGCAEFOEOLA.CPKIFNACGID.SellInfo)
			{
				EEGKCLLAGGC(CDIPFANGEPI);
			}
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

		private void FGANEPKMLDE()
		{
			CCNOBMJLGBA.FPNPPHIPMGF(ECACABAAFDJ: true);
			ADAHBEBOHOC.KJKHOEOBEPE(JLDANEKNAAH: false);
			NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			uint num = IKNJDCOHGPN.GMBACJEEACH().PEOPIGNALKL;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
			if (oIJFLKHENML != null)
			{
				int num2 = IKNJDCOHGPN.GMBACJEEACH().DECPPPJCJJL;
				KOLGCLAAODI.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
				KOLGCLAAODI.color = APCFNMEIDEM.ONJGAEDNGAH(oIJFLKHENML.IILPPJKCLIO);
				DFOLEKILEPC.text = JPKBLHJDOAI.MEKONCAOKFG(oIJFLKHENML.HPIFBBHAPHL);
				BLDFCICNGNG.DMDCAAIMKDO(APCFNMEIDEM.JDOODAFMHIC(num));
				GKDAMMHNMJI.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(381154)}{num2}";
				GPCJCKIGILB.KJKHOEOBEPE(JLDANEKNAAH: false);
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				uint num3 = IKNJDCOHGPN.GMBACJEEACH().MFHLNIOHNNB.NEHAAJCANMG;
				uint num4 = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(num3).ADHKDLPHCAL;
				uint kOKKEMABOMA = IKNJDCOHGPN.GMBACJEEACH().PINOENKOCNO;
				AKAMPHPKIKA.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				BFNOJHKJPGD.text = (num4 * CCNOBMJLGBA.ODDJFLOFBKC).ToString();
				CCNOBMJLGBA.ONLICECEPJL(num2, num2, 1);
				CCNOBMJLGBA.OGGCIBGBFGL($"{HOMJKCMHFCE.OEFJKLGKDEC(381139)}{CCNOBMJLGBA.ODDJFLOFBKC}");
			}
		}

		private void GEKCNFGGLHH(int IMBDBDFDNLH)
		{
			uint num = IKNJDCOHGPN.GMBACJEEACH().MFHLNIOHNNB.NEHAAJCANMG;
			uint num2 = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(num).ADHKDLPHCAL;
			BFNOJHKJPGD.text = (num2 * IMBDBDFDNLH).ToString();
			CCNOBMJLGBA.OGGCIBGBFGL($"{HOMJKCMHFCE.OEFJKLGKDEC(381139)}{IMBDBDFDNLH}");
		}

		public void EEGKCLLAGGC(BGCAEFOEOLA.DNPFAFFAJFE CDIPFANGEPI)
		{
			IACGLKGKHDH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IAKGAIBFJJF.KJKHOEOBEPE(JLDANEKNAAH: true);
			switch (CDIPFANGEPI)
			{
			case BGCAEFOEOLA.DNPFAFFAJFE.Chip:
				MOFFBNNCNPC();
				break;
			case BGCAEFOEOLA.DNPFAFFAJFE.GradePoint:
				FGANEPKMLDE();
				break;
			}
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

		private void HGFBEMABCAM(GameObject PJIBLJBPEAO)
		{
			PJMBLPAODDA CS_0024_003C_003E8__locals12 = new PJMBLPAODDA();
			CS_0024_003C_003E8__locals12._003C_003E4__this = this;
			if (PJCPDPBONMD == null || PJCPDPBONMD())
			{
				return;
			}
			if (NCKJEFLCKJB != BGCAEFOEOLA.CPKIFNACGID.SellInfo)
			{
				OEKDKPILFBG?.Invoke(NCKJEFLCKJB, OKIPCCAJOFO, CDIPFANGEPI);
				return;
			}
			CS_0024_003C_003E8__locals12.sellGrade = CDIPFANGEPI == BGCAEFOEOLA.DNPFAFFAJFE.GradePoint;
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
			uint num = IKNJDCOHGPN.GMBACJEEACH().PINOENKOCNO;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			string format = HOMJKCMHFCE.OEFJKLGKDEC(381155);
			if (CS_0024_003C_003E8__locals12.sellGrade)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IKNJDCOHGPN.GMBACJEEACH().PEOPIGNALKL);
				uint num2 = IKNJDCOHGPN.GMBACJEEACH().MFHLNIOHNNB.NEHAAJCANMG;
				format = string.Format(arg1: LKPKEOCIFAI.DFFPLONAOGH.GetDataById(num2).ADHKDLPHCAL * CCNOBMJLGBA.ODDJFLOFBKC, format: format, arg0: (CCNOBMJLGBA.ODDJFLOFBKC > 1) ? $"{oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE}×{CCNOBMJLGBA.ODDJFLOFBKC}" : oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE, arg2: dataById.LOFOELMBDBM.EFBNCCHMFCE);
			}
			else
			{
				uint oKIPCCAJOFO = OKIPCCAJOFO;
				CFDCFBABLGI dataById2 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(oKIPCCAJOFO);
				format = string.Format(arg1: dataById2.ODJFMEBCBCH, format: format, arg0: dataById2.LOFOELMBDBM.EFBNCCHMFCE, arg2: dataById.LOFOELMBDBM.EFBNCCHMFCE);
			}
			MessageBox.DIONNNOHNPO(fGEANDDHBBM, format, (object d) =>
			{
				if (CS_0024_003C_003E8__locals12.sellGrade)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.OEKDKPILFBG?.Invoke(CS_0024_003C_003E8__locals12._003C_003E4__this.NCKJEFLCKJB, (uint)CS_0024_003C_003E8__locals12._003C_003E4__this.CCNOBMJLGBA.ODDJFLOFBKC, CS_0024_003C_003E8__locals12._003C_003E4__this.CDIPFANGEPI);
				}
				else
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.OEKDKPILFBG?.Invoke(CS_0024_003C_003E8__locals12._003C_003E4__this.NCKJEFLCKJB, CS_0024_003C_003E8__locals12._003C_003E4__this.OKIPCCAJOFO, CS_0024_003C_003E8__locals12._003C_003E4__this.CDIPFANGEPI);
				}
			});
		}

		public DEADNNGHFEM(RectTransform IIHMKDNGOAA, Action<BGCAEFOEOLA.CPKIFNACGID> OEJGMACPIOE, Action<BGCAEFOEOLA.CPKIFNACGID, uint, BGCAEFOEOLA.DNPFAFFAJFE> OEKDKPILFBG, Func<bool> PJCPDPBONMD)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			this.OEJGMACPIOE = OEJGMACPIOE;
			this.OEKDKPILFBG = OEKDKPILFBG;
			this.PJCPDPBONMD = PJCPDPBONMD;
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
			ADAHBEBOHOC = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_InfoPrice");
			NDJLMJHLAGO = componentInChildren.GMBACJEEACH<Image>("mImg_Tag");
			LuaBindingNew pEGKPGKABMP = componentInChildren.GMBACJEEACH<LuaBindingNew>("mBind_InfoBar");
			CCNOBMJLGBA = new NCHDAOHDFCJ(pEGKPGKABMP, GEKCNFGGLHH);
			IACGLKGKHDH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Buy");
			IAKGAIBFJJF = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Sale");
			NNFNDNINHCH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_SellLeave");
			MKLMFELELFM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Sell");
			AKAMPHPKIKA = componentInChildren.GMBACJEEACH<Image>("mImg_SellGetItemIcon");
			BFNOJHKJPGD = componentInChildren.GMBACJEEACH<Text>("mText_SellGetItemNum");
			GPCJCKIGILB = componentInChildren.GMBACJEEACH<Transform>("mTrans_DiscountNum");
			MCKDIJJNMLD = componentInChildren.GMBACJEEACH<Text>("mText_Discount");
			MHCKECCEIAH.DCCGIKDBLPO(DNAKJMLCLPC).onClick = JGKJIHJDMAF;
			MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = HGFBEMABCAM;
			MHCKECCEIAH.DCCGIKDBLPO(NNFNDNINHCH).onClick = JGKJIHJDMAF;
			MHCKECCEIAH.DCCGIKDBLPO(MKLMFELELFM).onClick = HGFBEMABCAM;
		}

		private void MOFFBNNCNPC()
		{
			CCNOBMJLGBA.FPNPPHIPMGF(ECACABAAFDJ: false);
			IACGLKGKHDH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IAKGAIBFJJF.KJKHOEOBEPE(JLDANEKNAAH: true);
			ADAHBEBOHOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint oKIPCCAJOFO = OKIPCCAJOFO;
			CFDCFBABLGI dataById = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(oKIPCCAJOFO);
			if (dataById != null)
			{
				KOLGCLAAODI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				KOLGCLAAODI.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById.IILPPJKCLIO);
				DFOLEKILEPC.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
				BLDFCICNGNG.DMDCAAIMKDO(MCMDOCNFDEG.NAOCIAMOKPF(oKIPCCAJOFO));
				int num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.ONFAMALKAMF(dataById.ICLJHEGOPKG);
				EBKDDIEBKNH dataById2 = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(dataById.ICLJHEGOPKG);
				if (dataById2 != null)
				{
					GKDAMMHNMJI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382160), dataById2.FGEANDDHBBM.EFBNCCHMFCE, num);
				}
				GKDAMMHNMJI.KJKHOEOBEPE(dataById2 != null);
				AKAENLCMLMC.DMDCAAIMKDO(MCMDOCNFDEG.ABGJBFFJCKP(dataById.ICLJHEGOPKG));
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				NDJLMJHLAGO.DMDCAAIMKDO(MCMDOCNFDEG.LKOOCFJJGBK(dataById.LCHEENAAGGA));
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint kOKKEMABOMA = IKNJDCOHGPN.GMBACJEEACH().PINOENKOCNO;
				JNGFGGOFEBF.text = HOMJKCMHFCE.OEFJKLGKDEC(381136);
				IHNBMGHHLED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				uint num2 = dataById.ODJFMEBCBCH;
				FKAHFHHLJGI.text = num2.ToString();
				GPCJCKIGILB.KJKHOEOBEPE(JLDANEKNAAH: false);
				AKAMPHPKIKA.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				BFNOJHKJPGD.text = num2.ToString();
			}
		}

		[CompilerGenerated]
		private bool JOOBJBDBFCK(KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ MDLJCPCEJCM)
		{
			return MDLJCPCEJCM.MFBEFLKHIHE == OKIPCCAJOFO;
		}

		public void BNMIMODLHDJ()
		{
			IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void JGKJIHJDMAF(GameObject PJIBLJBPEAO)
		{
			OEJGMACPIOE?.Invoke(NCKJEFLCKJB);
		}

		private uint POIJEJDPCDK(KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK PAPJDGEPNMB)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					_ = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
					/*Error near IL_0004: Invalid branch target*/;
				}
				/*Error near IL_001e: Read out of bounds.*/;
			}
		}

		private void DMPODGEKBON()
		{
			CCNOBMJLGBA.FPNPPHIPMGF(ECACABAAFDJ: false);
			ADAHBEBOHOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			IACGLKGKHDH.KJKHOEOBEPE(JLDANEKNAAH: true);
			IAKGAIBFJJF.KJKHOEOBEPE(JLDANEKNAAH: false);
			uint lCOENBNFJBE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.IMAHLBHBNAM;
			KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ mDDDAAEBCDJ = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE).ILENIMLDAGC.KDNNCALAFPA.First((KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ MDLJCPCEJCM) => MDLJCPCEJCM.MFBEFLKHIHE == OKIPCCAJOFO);
			CLHIMHMHKJI dataById = LKPKEOCIFAI.KPNOKEDLEBN.GetDataById(OKIPCCAJOFO);
			switch (mDDDAAEBCDJ.CIPEAMBIJIN)
			{
			case KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK.Chip:
			{
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint num = mDDDAAEBCDJ.HFECNFHCGGM;
				CFDCFBABLGI dataById3 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(num);
				AKAENLCMLMC.DMDCAAIMKDO(MCMDOCNFDEG.ABGJBFFJCKP(dataById3.ICLJHEGOPKG));
				int num2 = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.ONFAMALKAMF(dataById3.ICLJHEGOPKG);
				EBKDDIEBKNH dataById4 = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(dataById3.ICLJHEGOPKG, ignoreEmpty: true);
				if (dataById4 != null)
				{
					GKDAMMHNMJI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382160), dataById4.FGEANDDHBBM.EFBNCCHMFCE, num2);
				}
				GKDAMMHNMJI.KJKHOEOBEPE(dataById4 != null);
				KOLGCLAAODI.text = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
				NDJLMJHLAGO.DMDCAAIMKDO(MCMDOCNFDEG.LKOOCFJJGBK(dataById3.LCHEENAAGGA));
				KOLGCLAAODI.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
				KOLGCLAAODI.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById3.IILPPJKCLIO);
				DFOLEKILEPC.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById3.PAICNDDONKG);
				BLDFCICNGNG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(dataById3.HFECNFHCGGM));
				break;
			}
			case KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK.Precious:
			{
				OKIMLLFDIBM dataById5 = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(mDDDAAEBCDJ.HFECNFHCGGM);
				KOLGCLAAODI.text = dataById5.MOLMKCBPIAH.EFBNCCHMFCE;
				BLDFCICNGNG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(dataById5.HFECNFHCGGM));
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			}
			case KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK.Item:
			{
				string s = LKPKEOCIFAI.EHDLFFNCHIA.GetDataById(mDDDAAEBCDJ.HFECNFHCGGM).BLBAOLKJKLI.Split(':').First();
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(uint.Parse(s));
				if (dataById2 != null)
				{
					KOLGCLAAODI.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
					BLDFCICNGNG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(dataById2.IHCHOJFOAAJ));
					DFOLEKILEPC.text = dataById2.CBKAMNBKFLA;
				}
				GKDAMMHNMJI.KJKHOEOBEPE(JLDANEKNAAH: false);
				AKAENLCMLMC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				NDJLMJHLAGO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			}
			}
			uint num3 = POIJEJDPCDK(mDDDAAEBCDJ.CIPEAMBIJIN);
			uint num4 = dataById.LJIKGLFJAPD * (1000 - num3) / 1000;
			uint kOKKEMABOMA = IKNJDCOHGPN.GMBACJEEACH().PINOENKOCNO;
			string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381097), num4);
			GPCJCKIGILB.KJKHOEOBEPE(num3 != 0);
			MCKDIJJNMLD.text = ((float)(0L - (long)num3) / 1000f).ToString("P0");
			JNGFGGOFEBF.text = text;
			IHNBMGHHLED.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
			FKAHFHHLJGI.text = num4.ToString(CultureInfo.InvariantCulture);
			int num5 = IKNJDCOHGPN.GMBACJEEACH().DOGGLNKNBCK;
			if (num5 < num4)
			{
				IOPAOCAIOJM(KADEKAAFPIN, num5, (int)num4);
			}
			else
			{
				KADEKAAFPIN.text = MHCKECCEIAH.GFMLNLHILGP((uint)num5, num4);
			}
			BEMGAHDHLNF.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
		}
	}

	[CompilerGenerated]
	private sealed class JKEMBJAONOD
	{
		public NLJDGPGEKFC _003C_003E4__this;

		public Action callback;

		public JKEMBJAONOD()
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

		internal void BBKDGBMCINH(object o)
		{
			_003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.Store, JLDANEKNAAH: false);
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class ILJJKADPNME
	{
		public uint shopItemId;

		public NLJDGPGEKFC _003C_003E4__this;

		internal void OFGPIAKCHKH(int o)
		{
			_003C_003E4__this.PJCPDPBONMD = false;
			if (o == -1000001)
			{
				_003C_003E4__this.DLJBHKHHFLG(BGCAEFOEOLA.CPKIFNACGID.BuyList);
			}
		}

		public ILJJKADPNME()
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

		internal bool FHGANHDHFME(KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ x)
		{
			return x.MFBEFLKHIHE == shopItemId;
		}
	}

	private Text JHDIHPGMDDG;

	private Text NEPANOGJEJB;

	private RectTransform OOMFNDCEKIO;

	private RectTransform NIEIKMGILCG;

	private Animator IIELBLPBLKC;

	private ScrollListChild FIAINMNCOJN;

	private KFMPOFGNCPC ADDKIFNONCJ;

	private readonly global::HPDPDBICJFG<BGCAEFOEOLA.CLECBAIABHH> MJPGHMECBDF = new global::HPDPDBICJFG<BGCAEFOEOLA.CLECBAIABHH>();

	private IBKJBAAFNPM PIAHLODIFLM;

	private DEADNNGHFEM PFFHDOKNIEG;

	private KFJIBJKLGMP JCCKGPCDANN;

	private bool PJCPDPBONMD;

	private void HEDGOPKAPFA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PIAHLODIFLM.AOOHCEOCMDM();
	}

	[CompilerGenerated]
	private void POGKDEDPKDP(object GLMFLEDLPEK)
	{
		if (PJCPDPBONMD)
		{
			return;
		}
		PJCPDPBONMD = true;
		GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(ADDKIFNONCJ.NGOCNKHHEDF);
		if (!gCKIFJJBDKO.ILENIMLDAGC.CICLOEKMCDE)
		{
			OKPECGKGFLA.NPPMDDPLGLG(ADDKIFNONCJ.NGOCNKHHEDF, (int FMHACHFOGKM) =>
			{
				OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int MJBAAEDFIFN) =>
				{
					OBBAHOMKLNP();
					PJCPDPBONMD = false;
				});
			});
		}
		else if (!gCKIFJJBDKO.CHBHOPHEGHL)
		{
			OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int DCAPJGFNDFA) =>
			{
				PJCPDPBONMD = false;
				OBBAHOMKLNP();
			});
		}
		else
		{
			PJCPDPBONMD = false;
			OBBAHOMKLNP();
		}
	}

	private void DNCCFPAPMGL(BGCAEFOEOLA.CPKIFNACGID PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case BGCAEFOEOLA.CPKIFNACGID.BuyInfo:
			DLJBHKHHFLG(BGCAEFOEOLA.CPKIFNACGID.BuyList);
			break;
		case BGCAEFOEOLA.CPKIFNACGID.SellInfo:
			DLJBHKHHFLG(BGCAEFOEOLA.CPKIFNACGID.SellList);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("超出预期的Case");
			break;
		}
	}

	[CompilerGenerated]
	private unsafe void DANGCFGIAPH(int FBALCCPOKGO)
	{
		//IL_0005: Invalid comparison between I4 and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)(*(short*)(nint)/*Error near IL_0003: Stack underflow*/) < *(float*)7)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0xCC*/;
	}

	public override void JCIPJPLKGPA()
	{
		base.JCIPJPLKGPA();
		NDEJNAPFEKH();
	}

	protected override void KEINKKPOJNL()
	{
		JHDIHPGMDDG.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382157));
		NEPANOGJEJB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382158));
		JHDIHPGMDDG.KJKHOEOBEPE(JLDANEKNAAH: true);
		NEPANOGJEJB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void OBBAHOMKLNP(Action JJKNCOLEFOO = null)
	{
		JKEMBJAONOD CS_0024_003C_003E8__locals4 = new JKEMBJAONOD();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.Store, JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	public NLJDGPGEKFC(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	private unsafe void ILFKFICNPHN(uint INBEPFFJIJG)
	{
		if (PJCPDPBONMD)
		{
			return;
		}
		PJCPDPBONMD = true;
		OKPECGKGFLA.AEGDPBCLJGM(ADDKIFNONCJ.NGOCNKHHEDF, INBEPFFJIJG, (int FBALCCPOKGO) =>
		{
			//IL_0005: Invalid comparison between I4 and F4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)(*(short*)(nint)/*Error near IL_0003: Stack underflow*/) < *(float*)7)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000c: Unknown opcode: 0xCC*/;
		});
	}

	[CompilerGenerated]
	private void FAILJLMLMGF(int FKDGMKKJAJA)
	{
		PJCPDPBONMD = false;
		if (FKDGMKKJAJA == -1000001)
		{
			PIAHLODIFLM.AOOHCEOCMDM();
		}
	}

	private uint POIJEJDPCDK(KJGONKDLOBH.DAMLBNLCDNF.IGGHENNPAGK PAPJDGEPNMB)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				_ = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Invalid branch target*/;
			}
			/*Error near IL_001e: Read out of bounds.*/;
		}
	}

	[CompilerGenerated]
	private void JCJNEEFCCJP(int FMHACHFOGKM)
	{
		OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int MJBAAEDFIFN) =>
		{
			OBBAHOMKLNP();
			PJCPDPBONMD = false;
		});
	}

	private void NDEJNAPFEKH()
	{
		string fGEANDDHBBM = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(393019L).NHIJNFCHPLL.EFBNCCHMFCE;
		string fCMKJABEDAA = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381084L).NHIJNFCHPLL.EFBNCCHMFCE;
		MessageBox.DIONNNOHNPO(fGEANDDHBBM, fCMKJABEDAA, (object GLMFLEDLPEK) =>
		{
			if (!PJCPDPBONMD)
			{
				PJCPDPBONMD = true;
				GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(ADDKIFNONCJ.NGOCNKHHEDF);
				if (!gCKIFJJBDKO.ILENIMLDAGC.CICLOEKMCDE)
				{
					OKPECGKGFLA.NPPMDDPLGLG(ADDKIFNONCJ.NGOCNKHHEDF, (int FMHACHFOGKM) =>
					{
						OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int MJBAAEDFIFN) =>
						{
							OBBAHOMKLNP();
							PJCPDPBONMD = false;
						});
					});
				}
				else if (!gCKIFJJBDKO.CHBHOPHEGHL)
				{
					OKPECGKGFLA.DJKANPBGLGJ(ADDKIFNONCJ.NGOCNKHHEDF, (int DCAPJGFNDFA) =>
					{
						PJCPDPBONMD = false;
						OBBAHOMKLNP();
					});
				}
				else
				{
					PJCPDPBONMD = false;
					OBBAHOMKLNP();
				}
			}
		});
	}

	[CompilerGenerated]
	private void GDNHGOJDLON(int DCAPJGFNDFA)
	{
		PJCPDPBONMD = false;
		OBBAHOMKLNP();
	}

	private void CGCMAMAOMAF(uint IHCHOJFOAAJ)
	{
		ILJJKADPNME CS_0024_003C_003E8__locals7 = new ILJJKADPNME();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (PJCPDPBONMD)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.shopItemId = IHCHOJFOAAJ;
		CLHIMHMHKJI dataById = LKPKEOCIFAI.KPNOKEDLEBN.GetDataById(CS_0024_003C_003E8__locals7.shopItemId);
		int num = IKNJDCOHGPN.GMBACJEEACH().DOGGLNKNBCK;
		uint lCOENBNFJBE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.IMAHLBHBNAM;
		KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ mDDDAAEBCDJ = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE).ILENIMLDAGC.KDNNCALAFPA.First((KJGONKDLOBH.DAMLBNLCDNF.MDDDAAEBCDJ x) => x.MFBEFLKHIHE == CS_0024_003C_003E8__locals7.shopItemId);
		uint num2 = POIJEJDPCDK(mDDDAAEBCDJ.CIPEAMBIJIN);
		int num3 = (int)((float)dataById.LJIKGLFJAPD * (1f - (float)num2 / 1000f));
		if (num < num3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(381098));
			return;
		}
		PJCPDPBONMD = true;
		OKPECGKGFLA.BMNBGNGKINJ(IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.IMAHLBHBNAM, CS_0024_003C_003E8__locals7.shopItemId, (int o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.PJCPDPBONMD = false;
			if (o == -1000001)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.DLJBHKHHFLG(BGCAEFOEOLA.CPKIFNACGID.BuyList);
			}
		});
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		BGCAEFOEOLA.CLECBAIABHH cLECBAIABHH = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM);
		DLJBHKHHFLG(cLECBAIABHH.DLPNOHGPCCJ);
	}

	private bool EPJKINHMBLM()
	{
		GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(ADDKIFNONCJ.NGOCNKHHEDF);
		if (!PJCPDPBONMD && IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.JNLDNECLMAO != ADDKIFNONCJ.NGOCNKHHEDF)
		{
			return gCKIFJJBDKO.CHBHOPHEGHL;
		}
		return true;
	}

	public override void OHIGNNNJNEK(object BLBAOLKJKLI = null)
	{
		ADDKIFNONCJ = BLBAOLKJKLI as KFMPOFGNCPC;
		base.OHIGNNNJNEK(BLBAOLKJKLI);
		DLJBHKHHFLG(BGCAEFOEOLA.CPKIFNACGID.BuyList);
		MJPGHMECBDF.MLOGMAKDOEA(0);
		MJPGHMECBDF.CPJBEGADIPP();
	}

	protected override void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(28008u, HEDGOPKAPFA);
	}

	[CompilerGenerated]
	private void ANPLNBAAKIO(int MJBAAEDFIFN)
	{
		OBBAHOMKLNP();
		PJCPDPBONMD = false;
	}

	protected override void INBCAKGPCNG()
	{
		try
		{
			ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
			component.PNIJEOPHBEE();
			LuaBindingNew componentInChildren = component.JBJILGPFMHJ().GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			JHDIHPGMDDG = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			NEPANOGJEJB = componentInChildren.GMBACJEEACH<Text>("mText_Info");
			IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
			OOMFNDCEKIO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpList");
			NIEIKMGILCG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
			FIAINMNCOJN = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_Tab");
			BGCAEFOEOLA.CLECBAIABHH pKLEOMAJGNO = new BGCAEFOEOLA.CLECBAIABHH(FIAINMNCOJN.JBJILGPFMHJ() as RectTransform, BGCAEFOEOLA.CPKIFNACGID.BuyList);
			MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO);
			BGCAEFOEOLA.CLECBAIABHH pKLEOMAJGNO2 = new BGCAEFOEOLA.CLECBAIABHH(FIAINMNCOJN.JBJILGPFMHJ() as RectTransform, BGCAEFOEOLA.CPKIFNACGID.SellList);
			MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO2);
			MJPGHMECBDF.CPJBEGADIPP();
			MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
			PIAHLODIFLM = new IBKJBAAFNPM(OOMFNDCEKIO, GGMDADOHODD, OFCFOOPGLKI, NDEJNAPFEKH, EPJKINHMBLM);
			PFFHDOKNIEG = new DEADNNGHFEM(NIEIKMGILCG, DNCCFPAPMGL, GGMDADOHODD, EPJKINHMBLM);
			Singleton<MessageSystemEx>.Instance.AddListener(28008u, HEDGOPKAPFA);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	private void OFCFOOPGLKI()
	{
		GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(ADDKIFNONCJ.NGOCNKHHEDF);
		if (PJCPDPBONMD || IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.JNLDNECLMAO == ADDKIFNONCJ.NGOCNKHHEDF || gCKIFJJBDKO.CHBHOPHEGHL)
		{
			return;
		}
		PJCPDPBONMD = true;
		OKPECGKGFLA.DBHGKLBIEFC(ADDKIFNONCJ.NGOCNKHHEDF, (int FKDGMKKJAJA) =>
		{
			PJCPDPBONMD = false;
			if (FKDGMKKJAJA == -1000001)
			{
				PIAHLODIFLM.AOOHCEOCMDM();
			}
		});
	}

	[CompilerGenerated]
	private unsafe void GPCKMFAJPBI(int FBALCCPOKGO)
	{
		//IL_0005: Invalid comparison between I4 and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)(*(short*)(nint)/*Error near IL_0003: Stack underflow*/) < *(float*)7)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0xCC*/;
	}

	private void DLJBHKHHFLG(BGCAEFOEOLA.CPKIFNACGID PAPJDGEPNMB)
	{
		PFFHDOKNIEG.BNMIMODLHDJ();
		switch (PAPJDGEPNMB)
		{
		case BGCAEFOEOLA.CPKIFNACGID.BuyList:
			PIAHLODIFLM.FJCKNDEFDKB(PAPJDGEPNMB, ADDKIFNONCJ.NGOCNKHHEDF);
			break;
		case BGCAEFOEOLA.CPKIFNACGID.SellList:
			PIAHLODIFLM.FJCKNDEFDKB(PAPJDGEPNMB, null);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("超出预期的Case");
			break;
		}
	}

	private void GGMDADOHODD(BGCAEFOEOLA.CPKIFNACGID DLPNOHGPCCJ, uint EONGALBBLOO, BGCAEFOEOLA.DNPFAFFAJFE CDIPFANGEPI)
	{
		switch ((int)DLPNOHGPCCJ)
		{
		case 0:
			PIAHLODIFLM.BNMIMODLHDJ();
			PFFHDOKNIEG.FJCKNDEFDKB(BGCAEFOEOLA.CPKIFNACGID.BuyInfo, EONGALBBLOO, CDIPFANGEPI);
			break;
		case 2:
			PIAHLODIFLM.BNMIMODLHDJ();
			PFFHDOKNIEG.FJCKNDEFDKB(BGCAEFOEOLA.CPKIFNACGID.SellInfo, EONGALBBLOO, CDIPFANGEPI);
			break;
		case 1:
			CGCMAMAOMAF(EONGALBBLOO);
			break;
		case 3:
			switch (CDIPFANGEPI)
			{
			case BGCAEFOEOLA.DNPFAFFAJFE.Chip:
				OKKMFCELPDI(EONGALBBLOO);
				break;
			case BGCAEFOEOLA.DNPFAFFAJFE.GradePoint:
				ILFKFICNPHN(EONGALBBLOO);
				break;
			}
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC("超出预期的Case");
			break;
		}
	}

	private unsafe void OKKMFCELPDI(uint IHCHOJFOAAJ)
	{
		if (PJCPDPBONMD)
		{
			return;
		}
		PJCPDPBONMD = true;
		OKPECGKGFLA.GBMJHDGGKAL(ADDKIFNONCJ.NGOCNKHHEDF, IHCHOJFOAAJ, (int FBALCCPOKGO) =>
		{
			//IL_0005: Invalid comparison between I4 and F4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)(*(short*)(nint)/*Error near IL_0003: Stack underflow*/) < *(float*)7)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000c: Unknown opcode: 0xCC*/;
		});
	}
}

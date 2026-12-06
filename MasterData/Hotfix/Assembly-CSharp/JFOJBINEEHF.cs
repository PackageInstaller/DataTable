using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using DG.Tweening;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFOJBINEEHF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JKKFCDJEGIA
	{
		public DHIAMOMOGMN GHCNDBJCCOA;

		public MICJOAPKCJA EOIBBLGHGIA;

		public JKKFCDJEGIA(DHIAMOMOGMN HJIMFJILCOB, MICJOAPKCJA BENPJJMDONO)
		{
			GHCNDBJCCOA = HJIMFJILCOB;
			EOIBBLGHGIA = BENPJJMDONO;
		}
	}

	[CompilerGenerated]
	private sealed class HINGKCBMGPO
	{
		public JFOJBINEEHF _003C_003E4__this;

		public uint levelTo;

		public uint targetMaxPoint;

		public uint targetPoint;

		internal void KELMJGKJLOI()
		{
			if (levelTo >= _003C_003E4__this.OIOFEJELBEM)
			{
				_003C_003E4__this.ALECGJNLLNK.text = targetMaxPoint + "/" + targetMaxPoint;
			}
			else
			{
				_003C_003E4__this.ALECGJNLLNK.text = targetPoint + "/" + targetMaxPoint;
			}
		}

		internal void GECKBAHFHBA()
		{
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("LevelUp");
			if (levelTo >= _003C_003E4__this.OIOFEJELBEM)
			{
				_003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240813));
				_003C_003E4__this.LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(240812);
			}
			else
			{
				_003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), levelTo.ToString());
			}
		}

		public HINGKCBMGPO()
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
	private sealed class MHNIBCEGBBI
	{
		public string showSecString;

		public MHNIBCEGBBI()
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

		internal void GDGDKPAMBJG(EOICOPLMKAL x)
		{
			PDOCNHDPILG.IKBGAKPBCHH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240901), showSecString));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IGPOHNKGCPM
	{
		public Transform parent;

		public int usedIndex;

		public JFOJBINEEHF _003C_003E4__this;
	}

	[CompilerGenerated]
	private sealed class CCBMEBFNAAI
	{
		public string showSecString;

		public CCBMEBFNAAI()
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

		internal void IIIKCFPCBMO(EOICOPLMKAL x)
		{
			PDOCNHDPILG.IKBGAKPBCHH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240901), showSecString));
		}
	}

	private AJKNCHEJGEA BLODFOFOHJI;

	private EJJKNHGDALD DGCBONIKJAP;

	private JKKFCDJEGIA DMHMHLHLOHF;

	private Dictionary<uint, JFDMGCFOLLO> BMDPGAMLKLC = new Dictionary<uint, JFDMGCFOLLO>();

	private DHIAMOMOGMN EGAKNMHMLDD;

	private MICJOAPKCJA NHOOCEEHBMI;

	private CMJAILHEAFH GHOLFLPHOCB;

	private uint GFAIIOOIIFB;

	private uint IAKGCPIIGDE;

	private NODFEJPDEFA HPIDJHEBGOF;

	private uint PANNLOEHBHE;

	private List<uint> FPPJMGDELCO = new List<uint>();

	private RepeatedField<uint> JMBNPCGDKAB = new RepeatedField<uint>();

	private int FICIMEKFODH;

	private RepeatedField<PGCEMCDNEJI> JJEECMPIIBH = new RepeatedField<PGCEMCDNEJI>();

	private RepeatedField<PGCEMCDNEJI> HJOFGFFOPGK = new RepeatedField<PGCEMCDNEJI>();

	private Sequence BNEMDEOCLOC;

	private uint OIOFEJELBEM;

	private uint HKMABOEJBDL;

	private List<MFGDPCEMNDN> IDCFNOBCMAD = new List<MFGDPCEMNDN>();

	private List<PPCNDINAAPJ> MJBCIIPPNMC = new List<PPCNDINAAPJ>();

	private List<MJHJCPICCOD> CCFGDAPFIFF = new List<MJHJCPICCOD>();

	private bool BDCMNBKMFIP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BGHJINEDLEI;

	private Text GAPBBEOBNKF;

	private Text ALECGJNLLNK;

	private Text BMMKDFJOHKN;

	private Text LAKMFLNPHIH;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text JNPILGNPHGO;

	private Button EKLHLCICAGO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild FEAMEJNNALG;

	private RectTransform EDKBGHAIHEI;

	private Text HFNPHAELKID;

	private Animator KNLOEPNJDIK;

	private RectTransform CMKLGAFEKJI;

	private RectTransform GKNLJMHOCOC;

	private Image BNLEHOCDDHL;

	private Image AGOKBDPADPF;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NABPEJGNHFA;

	private RectTransform OOMFNDCEKIO;

	private RectTransform ABDALNLHEPI;

	private RectTransform FGENBFKEOCA;

	private RectTransform PLJBPGHCCPJ;

	private Button PFJOKGKEEPH;

	private RectTransform GKLDGIDNHIH;

	private RectTransform LFNONDBHKCB;

	private RectTransform NGGKGLBBIFF;

	private RectTransform CGJCPJELPAD;

	private RectTransform FLPKHBEKEOA;

	private RectTransform MPNGEKEOLGD;

	private RectTransform JPKHHLGNJPB;

	private Text FEKDEDNNMKH;

	private Image PGKHNEBGABN;

	private Text GMAMHLIHFJP;

	private void HJNJCLJDMAM(uint GOBBPPNDMLM, uint GMLINCINJON, uint IKCELIJJJPJ, uint EDHLICIEOEO, uint BCKJAFJBHIA, uint ACMIPPJGMKE, uint BHLHFNNEOGB)
	{
		HINGKCBMGPO CS_0024_003C_003E8__locals41 = new HINGKCBMGPO();
		CS_0024_003C_003E8__locals41._003C_003E4__this = this;
		CS_0024_003C_003E8__locals41.targetMaxPoint = BHLHFNNEOGB;
		CS_0024_003C_003E8__locals41.targetPoint = ACMIPPJGMKE;
		CS_0024_003C_003E8__locals41.levelTo = BCKJAFJBHIA;
		float lHIFDONGDFH = (float)IKCELIJJJPJ * 1f / (float)EDHLICIEOEO * 1f;
		float num = (float)CS_0024_003C_003E8__locals41.targetPoint * 1f / (float)CS_0024_003C_003E8__locals41.targetMaxPoint * 1f;
		bool flag = CS_0024_003C_003E8__locals41.levelTo - GMLINCINJON != 0;
		if (CS_0024_003C_003E8__locals41.levelTo < OIOFEJELBEM)
		{
			BNLEHOCDDHL.fillAmount = ((!flag) ? num : 1f);
			BNEMDEOCLOC = FLDPHCBCHLC.HPLKAKHPFFE(AGOKBDPADPF, BNLEHOCDDHL, flag, lHIFDONGDFH, num, () =>
			{
				if (CS_0024_003C_003E8__locals41.levelTo >= CS_0024_003C_003E8__locals41._003C_003E4__this.OIOFEJELBEM)
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.ALECGJNLLNK.text = CS_0024_003C_003E8__locals41.targetMaxPoint + "/" + CS_0024_003C_003E8__locals41.targetMaxPoint;
				}
				else
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.ALECGJNLLNK.text = CS_0024_003C_003E8__locals41.targetPoint + "/" + CS_0024_003C_003E8__locals41.targetMaxPoint;
				}
			}, () =>
			{
				CS_0024_003C_003E8__locals41._003C_003E4__this.KNLOEPNJDIK.SetTrigger("LevelUp");
				if (CS_0024_003C_003E8__locals41.levelTo >= CS_0024_003C_003E8__locals41._003C_003E4__this.OIOFEJELBEM)
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240813));
					CS_0024_003C_003E8__locals41._003C_003E4__this.LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(240812);
				}
				else
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), CS_0024_003C_003E8__locals41.levelTo.ToString());
				}
			}, 0.5f);
			BNEMDEOCLOC.Play();
		}
		else if (flag)
		{
			num = 1f;
			BNLEHOCDDHL.fillAmount = num;
			BNEMDEOCLOC = FLDPHCBCHLC.HPLKAKHPFFE(AGOKBDPADPF, BNLEHOCDDHL, flag, lHIFDONGDFH, num, () =>
			{
				if (CS_0024_003C_003E8__locals41.levelTo >= CS_0024_003C_003E8__locals41._003C_003E4__this.OIOFEJELBEM)
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.ALECGJNLLNK.text = CS_0024_003C_003E8__locals41.targetMaxPoint + "/" + CS_0024_003C_003E8__locals41.targetMaxPoint;
				}
				else
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.ALECGJNLLNK.text = CS_0024_003C_003E8__locals41.targetPoint + "/" + CS_0024_003C_003E8__locals41.targetMaxPoint;
				}
			}, () =>
			{
				CS_0024_003C_003E8__locals41._003C_003E4__this.KNLOEPNJDIK.SetTrigger("LevelUp");
				if (CS_0024_003C_003E8__locals41.levelTo >= CS_0024_003C_003E8__locals41._003C_003E4__this.OIOFEJELBEM)
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240813));
					CS_0024_003C_003E8__locals41._003C_003E4__this.LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(240812);
				}
				else
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), CS_0024_003C_003E8__locals41.levelTo.ToString());
				}
			}, 0.5f);
			BNEMDEOCLOC?.Play();
		}
		else
		{
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), CS_0024_003C_003E8__locals41.levelTo.ToString());
			ALECGJNLLNK.text = CS_0024_003C_003E8__locals41.targetMaxPoint + "/" + CS_0024_003C_003E8__locals41.targetMaxPoint;
			LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(240812);
		}
		if (flag)
		{
			CMKLGAFEKJI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			HDJPGNBMGBG(MLAEJJNBIAI: true);
			LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(240811);
		}
	}

	private void AFDMBDHAJEP()
	{
		IGPOHNKGCPM iGPOHNKGCPM = default;
		iGPOHNKGCPM._003C_003E4__this = this;
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			int num2 = DMAIBPDOCDD.CNEGNMJOJDI.IKLGCNDLEOE((uint)num);
			switch (num)
			{
			case 3:
				if (num2 == 0)
				{
					LFNONDBHKCB.KJKHOEOBEPE(JLDANEKNAAH: false);
					break;
				}
				LFNONDBHKCB.KJKHOEOBEPE(JLDANEKNAAH: true);
				MIFDJNKHAEC.text = $"{num2}";
				break;
			case 2:
				if (num2 == 0)
				{
					NGGKGLBBIFF.KJKHOEOBEPE(JLDANEKNAAH: false);
					break;
				}
				NGGKGLBBIFF.KJKHOEOBEPE(JLDANEKNAAH: true);
				PHFCKFEONJG.text = $"{num2}";
				break;
			case 1:
				if (num2 == 0)
				{
					CGJCPJELPAD.KJKHOEOBEPE(JLDANEKNAAH: false);
					break;
				}
				CGJCPJELPAD.KJKHOEOBEPE(JLDANEKNAAH: true);
				JNPILGNPHGO.text = $"{num2}";
				break;
			}
		}
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		foreach (PGCEMCDNEJI item in JJEECMPIIBH)
		{
			list.Add(item);
		}
		list.Sort(HAKMCENIAJE);
		List<PGCEMCDNEJI> list2 = new List<PGCEMCDNEJI>();
		foreach (PGCEMCDNEJI item2 in HJOFGFFOPGK)
		{
			list2.Add(item2);
		}
		list2.Sort(HAKMCENIAJE);
		int num3 = list.Count + list2.Count;
		PLJBPGHCCPJ.gameObject.BOCNBCKMHOI(num3 != 0);
		FGENBFKEOCA.gameObject.BOCNBCKMHOI(num3 == 0);
		iGPOHNKGCPM.parent = FEAMEJNNALG.transform;
		for (int j = 0; j < iGPOHNKGCPM.parent.childCount; j++)
		{
			iGPOHNKGCPM.parent.GetChild(j).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		iGPOHNKGCPM.usedIndex = 0;
		foreach (PGCEMCDNEJI item3 in list)
		{
			IOGNEJJKPPA(item3, ref iGPOHNKGCPM).PEOIGCAJMMG(NFEFMONHJEO: true);
		}
		foreach (PGCEMCDNEJI item4 in list2)
		{
			IOGNEJJKPPA(item4, ref iGPOHNKGCPM).PEOIGCAJMMG(NFEFMONHJEO: false);
		}
		MPCAEBJJGFD mPCAEBJJGFD = null;
		foreach (PGCEMCDNEJI item5 in list)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item5.HFECNFHCGGM);
			if (dataById == null || dataById.PAPJDGEPNMB != 21 || item5.EMFJIGCCBJK == null || item5.EMFJIGCCBJK.Count <= 0)
			{
				continue;
			}
			uint num4 = 0u;
			uint num5 = 0u;
			foreach (KeyValuePair<uint, uint> item6 in item5.EMFJIGCCBJK)
			{
				num4 = item6.Key;
				num5 = item6.Value;
			}
			if (mPCAEBJJGFD == null)
			{
				mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.IMJMMNPMIEH = (int)num4;
			}
			if (mPCAEBJJGFD.IMJMMNPMIEH == num4)
			{
				mPCAEBJJGFD.INBEPFFJIJG += (int)num5;
			}
			else
			{
				LoggerHelper.Error("配件分解道具非唯一道具，与原定需求已不吻合，需要更改设计！！！");
			}
		}
		foreach (PGCEMCDNEJI item7 in list2)
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item7.HFECNFHCGGM);
			if (dataById2 == null || dataById2.PAPJDGEPNMB != 21 || item7.EMFJIGCCBJK == null || item7.EMFJIGCCBJK.Count <= 0)
			{
				continue;
			}
			uint num6 = 0u;
			uint num7 = 0u;
			foreach (KeyValuePair<uint, uint> item8 in item7.EMFJIGCCBJK)
			{
				num6 = item8.Key;
				num7 = item8.Value;
			}
			if (mPCAEBJJGFD == null)
			{
				mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.IMJMMNPMIEH = (int)num6;
			}
			if (mPCAEBJJGFD.IMJMMNPMIEH == num6)
			{
				mPCAEBJJGFD.INBEPFFJIJG += (int)num7;
			}
			else
			{
				LoggerHelper.Error("配件分解道具非唯一道具，与原定需求已不吻合，需要更改设计！！！");
			}
		}
		if (mPCAEBJJGFD != null && mPCAEBJJGFD.INBEPFFJIJG > 0)
		{
			JPKHHLGNJPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(mPCAEBJJGFD.IMJMMNPMIEH);
			if (dataById3 != null)
			{
				FEKDEDNNMKH.text = HOMJKCMHFCE.OEFJKLGKDEC(320116, dataById3.LOFOELMBDBM.EFBNCCHMFCE);
				PGKHNEBGABN.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById3.IHCHOJFOAAJ);
				GMAMHLIHFJP.text = mPCAEBJJGFD.INBEPFFJIJG.ToString();
			}
		}
		else
		{
			JPKHHLGNJPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void FIBCDJCMIGN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(PFJOKGKEEPH).onClick = null;
		if (BNEMDEOCLOC != null)
		{
			BNEMDEOCLOC.Kill();
			BNEMDEOCLOC = null;
		}
		LIBEKANHKCI();
		KNLOEPNJDIK.JMOKFINGEAO("FadeIn_2");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DMHMHLHLOHF = (JKKFCDJEGIA)MMCIMBBDCPD.CEGOMBCLFEM;
		if (DMHMHLHLOHF != null)
		{
			DGCBONIKJAP = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
			EGAKNMHMLDD = DMHMHLHLOHF.GHCNDBJCCOA;
			NHOOCEEHBMI = DMHMHLHLOHF.EOIBBLGHGIA;
			GHOLFLPHOCB = EGAKNMHMLDD.BFNMHCFDELN;
			GFAIIOOIIFB = EGAKNMHMLDD.BJJDGJBHGNC;
			IAKGCPIIGDE = EGAKNMHMLDD.NIGNAOPNOIE;
			HPIDJHEBGOF = EGAKNMHMLDD.OJAABOLCFIE;
			JMBNPCGDKAB = EGAKNMHMLDD.OEPENBAPFAH;
			JJEECMPIIBH = EGAKNMHMLDD.OJAKCAPLHAF;
			HJOFGFFOPGK = EGAKNMHMLDD.LAPPJAEGAHA;
			PANNLOEHBHE = (uint)EGAKNMHMLDD.FMGBEOFMIDM;
			if (DMAIBPDOCDD.BNNAOFANOEO != null && DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE != null)
			{
				FICIMEKFODH = DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.FFBNCHHMOPD;
			}
		}
		if (GFAIIOOIIFB == 0)
		{
			GFAIIOOIIFB = 10101u;
		}
		BMDPGAMLKLC = FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF;
		for (int i = 0; i < LKPKEOCIFAI.IEFIELMJMHN.Count; i++)
		{
			KCHHBJBMPMF dataByIndex = LKPKEOCIFAI.IEFIELMJMHN.GetDataByIndex(i);
			if (OIOFEJELBEM <= dataByIndex.KJCIKGFCDEP)
			{
				OIOFEJELBEM = dataByIndex.KJCIKGFCDEP;
				HKMABOEJBDL = dataByIndex.KMOKIHPCHLI;
			}
		}
	}

	private void MBKJMCHIMMD(PGCEMCDNEJI CNHPEMECIPD, MJHJCPICCOD HMAGLJGIBPF)
	{
		NIBDDEKOMCL dataById = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(CNHPEMECIPD.HFECNFHCGGM, ignoreEmpty: true);
		if (dataById != null)
		{
			MJHJCPICCOD.KGBALLOEHNG nLAAMLBEDBF = MJHJCPICCOD.LAMMHPFMGNJ(dataById, CNHPEMECIPD.MBDABOECGJH);
			HMAGLJGIBPF.BFDNIMKCBJB(nLAAMLBEDBF, null);
		}
		else
		{
			PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(CNHPEMECIPD.DADPFNOEOJC);
			if (pACDLCIAFCK != null && pACDLCIAFCK.CCHKHABFNNM == CNHPEMECIPD.HFECNFHCGGM)
			{
				PACDLCIAFCK mMPKPAEKMHG = new PACDLCIAFCK((uint)HOMJKCMHFCE.OMFPOKKFHHO(CNHPEMECIPD.HFECNFHCGGM).FJOHFBDLKDH[0]);
				HMAGLJGIBPF.EDBLIIGIEDE(mMPKPAEKMHG, FEGCIFHONOH: false);
				Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(HMAGLJGIBPF.IBLKJPFNKJE.gameObject, HOMJKCMHFCE.OMFPOKKFHHO(CNHPEMECIPD.HFECNFHCGGM), (int)CNHPEMECIPD.MBDABOECGJH, FHLACNJDNDM: false, NIIFDJDJMNP: false, CNHPEMECIPD.DADPFNOEOJC);
			}
			else
			{
				HMAGLJGIBPF.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CNHPEMECIPD.HFECNFHCGGM), (int)CNHPEMECIPD.MBDABOECGJH, (long)CNHPEMECIPD.DADPFNOEOJC, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}
		if (CNHPEMECIPD.EMFJIGCCBJK.Count <= 0)
		{
			return;
		}
		uint iHCHOJFOAAJ = 0u;
		uint iNBEPFFJIJG = 0u;
		foreach (KeyValuePair<uint, uint> item in CNHPEMECIPD.EMFJIGCCBJK)
		{
			iHCHOJFOAAJ = item.Key;
			iNBEPFFJIJG = item.Value;
		}
		HMAGLJGIBPF.MDNMPHICDCM(iHCHOJFOAAJ, iNBEPFFJIJG);
	}

	private void HOEDIIMGDGE()
	{
		FLPKHBEKEOA.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		PFJOKGKEEPH.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHCKECCEIAH.DCCGIKDBLPO(PFJOKGKEEPH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FIBCDJCMIGN();
		};
	}

	private void OFCKHDDFPLI()
	{
		uint num = 0u;
		if (DGCBONIKJAP != null)
		{
			foreach (CACGJCOJEBI item in DGCBONIKJAP?.MIILBLCEIFN)
			{
				num += (uint)item.FMGBEOFMIDM;
			}
		}
		num = ((num >= PANNLOEHBHE) ? (num - PANNLOEHBHE) : 0u);
		uint num2 = ELDHIKJAECJ(num);
		uint num3 = 0u;
		if (num2 + 1 >= OIOFEJELBEM)
		{
			num3 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(OIOFEJELBEM).KMOKIHPCHLI;
			num3 -= LKPKEOCIFAI.IEFIELMJMHN.GetDataById(OIOFEJELBEM - 1).KMOKIHPCHLI;
		}
		else
		{
			num3 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2 + 1).KMOKIHPCHLI;
			if (num2 != 0)
			{
				num3 -= LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2).KMOKIHPCHLI;
			}
		}
		uint num4 = num + PANNLOEHBHE;
		uint num5 = ELDHIKJAECJ(num4);
		uint num6 = 0u;
		if (num5 + 1 >= OIOFEJELBEM)
		{
			num6 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(OIOFEJELBEM).KMOKIHPCHLI;
			num6 -= LKPKEOCIFAI.IEFIELMJMHN.GetDataById(OIOFEJELBEM - 1).KMOKIHPCHLI;
		}
		else
		{
			num6 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num5 + 1).KMOKIHPCHLI;
			if (num5 != 0)
			{
				num6 -= LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num5).KMOKIHPCHLI;
			}
		}
		if (num2 != 0)
		{
			num -= LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2).KMOKIHPCHLI;
		}
		if (num5 != 0)
		{
			num4 -= LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num5).KMOKIHPCHLI;
		}
		CMKLGAFEKJI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		NICIHOJBKLF(PANNLOEHBHE, num2, num, num3, num5, num4, num6);
		if (PANNLOEHBHE != 0)
		{
			HJNJCLJDMAM(PANNLOEHBHE, num2, num, num3, num5, num4, num6);
		}
		DMAIBPDOCDD.IDLJLMKJJJA.DGNOIAMIIEE<EJJKNHGDALD>().JFAKNMMMKPG = num5 > num2;
	}

	private int HAKMCENIAJE(PGCEMCDNEJI KEICOCCKMNG, PGCEMCDNEJI HEGECDAFIBO)
	{
		int num = PNMAGHPIBFF(KEICOCCKMNG);
		int num2 = PNMAGHPIBFF(HEGECDAFIBO);
		int value = PNMAGHPIBFF(KEICOCCKMNG);
		int num3 = PNMAGHPIBFF(HEGECDAFIBO);
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		return num3.CompareTo(value);
	}

	private int PNMAGHPIBFF(PGCEMCDNEJI CNHPEMECIPD)
	{
		_ = 4;
		/*Error near IL_0001: Not a type handle*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!BDCMNBKMFIP)
		{
			return;
		}
		foreach (MFGDPCEMNDN item in IDCFNOBCMAD)
		{
			CCBMEBFNAAI CS_0024_003C_003E8__locals5 = new CCBMEBFNAAI();
			CS_0024_003C_003E8__locals5.showSecString = LIPIFHMGLGA(0L);
			uint key = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(item.BPPJFDEBFFM.OMPKIALFHKL);
			if (DGCBONIKJAP != null && DGCBONIKJAP.IHEBDBKJMIA.TryGetValue(key, out var value) && value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > 0)
			{
				CS_0024_003C_003E8__locals5.showSecString = LIPIFHMGLGA(value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			}
			if (!(CS_0024_003C_003E8__locals5.showSecString == LIPIFHMGLGA(0L)))
			{
				item.PKBKGFGNFBL(item.BPPJFDEBFFM, (EOICOPLMKAL x) =>
				{
					PDOCNHDPILG.IKBGAKPBCHH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240901), CS_0024_003C_003E8__locals5.showSecString));
				});
				item.FBACLELAHMH(CS_0024_003C_003E8__locals5.showSecString);
			}
		}
	}

	private void LIBEKANHKCI()
	{
		BDCMNBKMFIP = false;
		OHAICBILKJI();
		FJJOIAIDANB();
		AFDMBDHAJEP();
		INJKFJBHLOM();
	}

	private void NICIHOJBKLF(uint GOBBPPNDMLM, uint GMLINCINJON, uint IKCELIJJJPJ, uint EDHLICIEOEO, uint BCKJAFJBHIA, uint ACMIPPJGMKE, uint BHLHFNNEOGB)
	{
		if (GMLINCINJON >= OIOFEJELBEM)
		{
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240813));
			ALECGJNLLNK.text = BHLHFNNEOGB + "/" + BHLHFNNEOGB;
			KNLOEPNJDIK.SetTrigger("LevelFull");
			LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(240812);
			GKNLJMHOCOC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			AGOKBDPADPF.fillAmount = 1f;
			return;
		}
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), GMLINCINJON.ToString());
		ALECGJNLLNK.text = IKCELIJJJPJ + "/" + EDHLICIEOEO;
		if (GOBBPPNDMLM != 0)
		{
			GKNLJMHOCOC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			BMMKDFJOHKN.text = "+" + GOBBPPNDMLM;
		}
		else
		{
			GKNLJMHOCOC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		}
		AGOKBDPADPF.fillAmount = (float)IKCELIJJJPJ * 1f / (float)EDHLICIEOEO * 1f;
		if (BCKJAFJBHIA > GMLINCINJON)
		{
			BNLEHOCDDHL.fillAmount = 1f;
		}
		else
		{
			BNLEHOCDDHL.fillAmount = (float)IKCELIJJJPJ * 1f / (float)EDHLICIEOEO * 1f;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public JFOJBINEEHF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void FJJOIAIDANB()
	{
		Transform transform = EMDFAECEFCL.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (DGCBONIKJAP == null)
		{
			OOMFNDCEKIO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			ABDALNLHEPI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			return;
		}
		for (int j = 0; j < DGCBONIKJAP?.GPODPILMPAC.Count; j++)
		{
			uint num = (DGCBONIKJAP?.GPODPILMPAC.get_Item(j)).BJJDGJBHGNC;
			if (num != EGAKNMHMLDD.BJJDGJBHGNC)
			{
				continue;
			}
			bool flag = GHOLFLPHOCB == CMJAILHEAFH.DarkZoneFinishWin;
			if (!flag)
			{
				continue;
			}
			APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(num);
			if (dataById != null)
			{
				Transform transform2 = null;
				transform2 = ((transform.childCount <= j + 1) ? EMDFAECEFCL.GHHMGPGKEBD() : transform.GetChild(j + 1));
				PPCNDINAAPJ pPCNDINAAPJ = null;
				if (j >= MJBCIIPPNMC.Count)
				{
					pPCNDINAAPJ = new PPCNDINAAPJ(transform2);
					MJBCIIPPNMC.Add(pPCNDINAAPJ);
				}
				else
				{
					pPCNDINAAPJ = MJBCIIPPNMC.get_Item(j);
				}
				PPCNDINAAPJ pPCNDINAAPJ2 = pPCNDINAAPJ;
				bool oGLKPEKPCIA = flag;
				int num2 = j;
				EJJKNHGDALD dGCBONIKJAP = DGCBONIKJAP;
				pPCNDINAAPJ2.PKBKGFGNFBL(dataById, oGLKPEKPCIA, num2 == ((dGCBONIKJAP != null) ? new int?(dGCBONIKJAP.GPODPILMPAC.Count - 1) : ((int?)null)));
				transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		OOMFNDCEKIO.gameObject.BOCNBCKMHOI(MJBCIIPPNMC.Count != 0);
		ABDALNLHEPI.gameObject.BOCNBCKMHOI(MJBCIIPPNMC.Count == 0);
	}

	private void CPBLINEGOGM()
	{
		HDJPGNBMGBG();
		OFCKHDDFPLI();
		DKFPKEMANBI();
	}

	private unsafe void INJKFJBHLOM()
	{
		EKLHLCICAGO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject go) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		};
	}

	private void OHAICBILKJI()
	{
		foreach (MFGDPCEMNDN item in IDCFNOBCMAD)
		{
			item?.PMIBPHFKOAG(LHAKAMMMCHM: false);
		}
	}

	private void OPHDMAMLECJ()
	{
		if (DGCBONIKJAP != null)
		{
			IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((uint)(DGCBONIKJAP?.MMDABBJGEAC).Value);
			if (dataById != null)
			{
				BGHJINEDLEI.text = HOMJKCMHFCE.OEFJKLGKDEC(240802) + " " + dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
		else
		{
			BGHJINEDLEI.text = HOMJKCMHFCE.OEFJKLGKDEC(103201);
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

	[CompilerGenerated]
	private void KPIHIMEGEPH(object BPNAMLNEDMJ)
	{
		HOEDIIMGDGE();
	}

	private void DKFPKEMANBI()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GKLDGIDNHIH.KJKHOEOBEPE(JLDANEKNAAH: true);
		int num = 0;
		uint num2 = 0u;
		for (int j = 0; j < FPBFKNMHPJF.HJDOGMMOIGF.ELOEFPBIGNP.Count; j++)
		{
			MHNIBCEGBBI CS_0024_003C_003E8__locals4 = new MHNIBCEGBBI();
			uint key = FPBFKNMHPJF.HJDOGMMOIGF.ELOEFPBIGNP.get_Item(j);
			EOICOPLMKAL eOICOPLMKAL = BMDPGAMLKLC.get_Item(key).GOIGHHDIENL;
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num + 1) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num + 1));
			MFGDPCEMNDN mFGDPCEMNDN = null;
			if (num >= IDCFNOBCMAD.Count)
			{
				mFGDPCEMNDN = new MFGDPCEMNDN(transform2);
				IDCFNOBCMAD.Add(mFGDPCEMNDN);
			}
			else
			{
				mFGDPCEMNDN = IDCFNOBCMAD.get_Item(num);
			}
			CS_0024_003C_003E8__locals4.showSecString = LIPIFHMGLGA(0L);
			uint key2 = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(eOICOPLMKAL.OMPKIALFHKL);
			if (DGCBONIKJAP != null && DGCBONIKJAP.IHEBDBKJMIA.TryGetValue(key2, out var value) && value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > 0)
			{
				CS_0024_003C_003E8__locals4.showSecString = LIPIFHMGLGA(value - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			}
			else
			{
				num2++;
			}
			mFGDPCEMNDN.PKBKGFGNFBL(eOICOPLMKAL, (EOICOPLMKAL x) =>
			{
				PDOCNHDPILG.IKBGAKPBCHH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240901), CS_0024_003C_003E8__locals4.showSecString));
			});
			mFGDPCEMNDN.LIKGCMKHOBI(OCPGAGIICGK: true);
			mFGDPCEMNDN.PMIBPHFKOAG(LHAKAMMMCHM: true);
			mFGDPCEMNDN.EDNMLHDGCLB(JMIBAFKJDJF: false);
			mFGDPCEMNDN.LNOHEANCAAC(JMIBAFKJDJF: true);
			mFGDPCEMNDN.OKODODIHFCF(JMIBAFKJDJF: true);
			mFGDPCEMNDN.FBACLELAHMH(CS_0024_003C_003E8__locals4.showSecString);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		if (num2 >= 4)
		{
			MPNGEKEOLGD.KJKHOEOBEPE(JLDANEKNAAH: false);
			BDCMNBKMFIP = false;
		}
		else
		{
			MPNGEKEOLGD.KJKHOEOBEPE(JLDANEKNAAH: true);
			BDCMNBKMFIP = true;
		}
	}

	private void FPLPJPNJKAH()
	{
		if (BLODFOFOHJI != null)
		{
			BLODFOFOHJI.OFCHJEBIIKP();
			BLODFOFOHJI = null;
		}
		BLODFOFOHJI = JMNKAHAFJKC(1.8f, (object BPNAMLNEDMJ) =>
		{
			HOEDIIMGDGE();
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EDKBGHAIHEI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		FLPKHBEKEOA.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		OPHDMAMLECJ();
		CPBLINEGOGM();
		FPLPJPNJKAH();
		CGBMGEDJEOK.FHDBJEBELGP(63);
	}

	[CompilerGenerated]
	private void BEFDLFCFHOD(GameObject PJIBLJBPEAO)
	{
		FIBCDJCMIGN();
	}

	[CompilerGenerated]
	private MJHJCPICCOD IOGNEJJKPPA(PGCEMCDNEJI OIAPNLFMIFI, ref IGPOHNKGCPM P_1)
	{
		Transform transform = null;
		transform = ((P_1.parent.childCount <= P_1.usedIndex + 1) ? FEAMEJNNALG.GHHMGPGKEBD() : P_1.parent.GetChild(P_1.usedIndex + 1));
		MJHJCPICCOD mJHJCPICCOD = null;
		if (P_1.usedIndex >= CCFGDAPFIFF.Count)
		{
			mJHJCPICCOD = new MJHJCPICCOD(transform);
			CCFGDAPFIFF.Add(mJHJCPICCOD);
		}
		else
		{
			mJHJCPICCOD = CCFGDAPFIFF.get_Item(P_1.usedIndex);
		}
		MBKJMCHIMMD(OIAPNLFMIFI, mJHJCPICCOD);
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		int usedIndex = P_1.usedIndex + 1;
		P_1.usedIndex = usedIndex;
		return mJHJCPICCOD;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (BLODFOFOHJI != null)
		{
			BLODFOFOHJI.OFCHJEBIIKP();
			BLODFOFOHJI = null;
		}
		if (BNEMDEOCLOC != null)
		{
			BNEMDEOCLOC.Kill();
			BNEMDEOCLOC = null;
		}
		OIOFEJELBEM = 0u;
		HKMABOEJBDL = 0u;
		IDCFNOBCMAD.Clear();
		MJBCIIPPNMC.Clear();
		CCFGDAPFIFF.Clear();
		BDCMNBKMFIP = false;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(PFJOKGKEEPH).onClick = null;
	}

	private void HDJPGNBMGBG(bool MLAEJJNBIAI = false)
	{
		DLKGNKNFGEA.gameObject.BOCNBCKMHOI(!MLAEJJNBIAI);
		NABPEJGNHFA.gameObject.BOCNBCKMHOI(MLAEJJNBIAI);
	}

	private uint ELDHIKJAECJ(uint ACMIPPJGMKE)
	{
		uint num = 0u;
		for (int i = 1; i <= LKPKEOCIFAI.IEFIELMJMHN.Count; i++)
		{
			KCHHBJBMPMF dataById = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(i);
			if (ACMIPPJGMKE >= dataById.KMOKIHPCHLI && num < dataById.KJCIKGFCDEP)
			{
				num = dataById.KJCIKGFCDEP;
			}
		}
		return num;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BGHJINEDLEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Difficulty");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BMMKDFJOHKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAdd");
		LAKMFLNPHIH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Unlock");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		JNPILGNPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_3");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_2");
		EDKBGHAIHEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDeco");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		GKNLJMHOCOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NumAdd");
		BNLEHOCDDHL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressAdd");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		FGENBFKEOCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextEmpty");
		PLJBPGHCCPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemList");
		PFJOKGKEEPH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseFirstPanel");
		GKLDGIDNHIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AvatarImgBg");
		LFNONDBHKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward1");
		NGGKGLBBIFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward2");
		CGJCPJELPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward3");
		FLPKHBEKEOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNext");
		MPNGEKEOLGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AvatarInfo");
		JPKHHLGNJPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartTrans");
		FEKDEDNNMKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponPartTransTip");
		PGKHNEBGABN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponPartTransItem");
		GMAMHLIHFJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponPartTransItem");
	}

	private string LIPIFHMGLGA(long LCGKGEJGOFJ)
	{
		long num = LCGKGEJGOFJ / 3600;
		long num2 = LCGKGEJGOFJ % 3600 / 60;
		long num3 = LCGKGEJGOFJ % 60;
		return $"{num:D2}:{num2:D2}:{num3:D2}";
	}
}

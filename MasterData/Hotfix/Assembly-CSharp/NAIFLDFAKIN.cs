using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAIFLDFAKIN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private PACDLCIAFCK HGCCOLKLDEG;

	private const string LFLEKLFKMAL = "UIChrWeaponPartsManyPolarityDialog_useChip";

	private const string CGBHCPINEOK = "UIChrWeaponPartsManyPolarityDialog_usePartsMat";

	private const string HCNLJMHDLEL = "UIChrWeaponPartsManyPolarityDialog_autoStop";

	private int MHLAAJOOLII = 10;

	private bool OKEKDMDMIJO = true;

	private bool OLNGMDKCDFJ = true;

	private bool INHKBKKAONH = true;

	private int ILDEBEKHMED = 10;

	private int OOCLKNAEDCK = 1;

	private List<KBOECLIODMD> NHLMKNCIDKD = new List<KBOECLIODMD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Button DODANKLOPFJ;

	private Button MEINNPALLAK;

	private Image GBPKIOJKBPO;

	private Text EHJJHDDOCPM;

	private Slider LBCGMCHCKOF;

	private GFInputField HBOEBCIJFGA;

	private GFButton LNAKFGKKMCP;

	private GFButton GLIKJEEEFHH;

	private ScrollListChild DKLLAGOHCIC;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	protected override void FALCDMCOLAO()
	{
		PGCDLFJOLEL.HOFNHGOGACB("UIChrWeaponPartsManyPolarityDialog_useChip", OKEKDMDMIJO);
		PGCDLFJOLEL.HOFNHGOGACB("UIChrWeaponPartsManyPolarityDialog_usePartsMat", OLNGMDKCDFJ);
		PGCDLFJOLEL.HOFNHGOGACB("UIChrWeaponPartsManyPolarityDialog_autoStop", INHKBKKAONH);
		base.FALCDMCOLAO();
	}

	private void DGABLIKEJAH()
	{
		if (OKEKDMDMIJO)
		{
			NHLMKNCIDKD.get_Item(0).LPPAJJGAGKC(GHOJBHNHIPO() ? 1 : 2);
		}
		else
		{
			NHLMKNCIDKD.get_Item(0).LPPAJJGAGKC(0);
		}
		NHLMKNCIDKD.get_Item(1).LPPAJJGAGKC(OLNGMDKCDFJ ? 1 : 0);
		NHLMKNCIDKD.get_Item(2).LPPAJJGAGKC(INHKBKKAONH ? 1 : 0);
		HBOEBCIJFGA.text = MHLAAJOOLII.ToString();
		if (MHLAAJOOLII * HGIHBNCJGNO() <= BNGMAKOMKFF.PEOPPCIPEDO)
		{
			EHJJHDDOCPM.text = BNGMAKOMKFF.PEOPPCIPEDO + "/" + MHLAAJOOLII * HGIHBNCJGNO();
		}
		else
		{
			EHJJHDDOCPM.text = string.Format("<color=#FF5E41>{1}</color>/{0}", MHLAAJOOLII * HGIHBNCJGNO(), BNGMAKOMKFF.PEOPPCIPEDO);
		}
		MEINNPALLAK.NPHPGCCJMMO(MHLAAJOOLII < ILDEBEKHMED);
		DODANKLOPFJ.NPHPGCCJMMO(MHLAAJOOLII > OOCLKNAEDCK);
		GLIKJEEEFHH.NPHPGCCJMMO(MHLAAJOOLII < ILDEBEKHMED);
		LNAKFGKKMCP.NPHPGCCJMMO(MHLAAJOOLII > OOCLKNAEDCK);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void GLJPKMJJOFL(GameObject PJIBLJBPEAO)
	{
		LBCGMCHCKOF.value = Math.Min(ILDEBEKHMED, MHLAAJOOLII + 1);
	}

	[CompilerGenerated]
	private void CNBLHHBKEFC(int FBALCCPOKGO)
	{
		OBBAHOMKLNP();
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPartsManyPolarityLoadingPanel);
			});
		}
	}

	[CompilerGenerated]
	private void CNHEBBBMHAK(GameObject PJIBLJBPEAO)
	{
		LBCGMCHCKOF.value = Math.Max(OOCLKNAEDCK, MHLAAJOOLII - 1);
	}

	public void CFHIPHDPNFF(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			OKEKDMDMIJO = !OKEKDMDMIJO;
			OGCFGLDABJK();
			return;
		case 1:
			OLNGMDKCDFJ = !OLNGMDKCDFJ;
			break;
		}
		if (JFDBEBMJNEE == 2)
		{
			INHKBKKAONH = !INHKBKKAONH;
		}
		DGABLIKEJAH();
	}

	[CompilerGenerated]
	private void HDKCCCCLDPL(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void HGFFMHIFDCD(GameObject PJIBLJBPEAO)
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

	private void MBKCLKNOFBH()
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PPBLPOHELCD.MIMEEBGKCPD, MDNIILLFDAD: false, 0L);
		long count = LKPKEOCIFAI.BHFFHJAGMDH.Count;
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		List<uint> list = new List<uint>();
		for (int i = 0; i < count; i++)
		{
			EFGPIEMLHEO dataByIndex = LKPKEOCIFAI.BHFFHJAGMDH.GetDataByIndex(i);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataByIndex.CICBJAGANKJ);
			dictionary.Add(dataById.IHCHOJFOAAJ, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.IHCHOJFOAAJ, 0L));
		}
		foreach (PACDLCIAFCK item in Singleton<IDIKFEAIMIJ>.Instance.HPOFIPHPHCM(HGCCOLKLDEG.IHCHOJFOAAJ))
		{
			if (item.LLHOLOLDGHL < 5)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		HMMENDLDKDO hMMENDLDKDO = new HMMENDLDKDO();
		hMMENDLDKDO.BJHIGAPDGBP = HGCCOLKLDEG.IHCHOJFOAAJ;
		hMMENDLDKDO.MCOPEIJFHOA = INHKBKKAONH;
		hMMENDLDKDO.IBBMHJNHDDI.Clear();
		for (int j = 0; j < MHLAAJOOLII; j++)
		{
			POAIGCCCKBB pOAIGCCCKBB = new POAIGCCCKBB();
			if (OKEKDMDMIJO && num >= HGCCOLKLDEG.KOGFCKLPDMK)
			{
				num = (int)(num - HGCCOLKLDEG.KOGFCKLPDMK);
				pOAIGCCCKBB.GGMMCNGHAFF = HGCCOLKLDEG.KOGFCKLPDMK;
			}
			int num2 = (int)HGCCOLKLDEG.AGCBELNGGNE.GOLBJICPKEE;
			foreach (uint item2 in dictionary.Keys.ToList())
			{
				if (dictionary.get_Item(item2) > 0)
				{
					uint num3 = HODLICAOFIJ.BPKBCHOEDGM(item2);
					int num4 = (int)Mathf.Min(dictionary.get_Item(item2), num2 / num3);
					if (num4 > 0)
					{
						num2 = (int)(num2 - num4 * num3);
						dictionary.get_Item(item2) -= num4;
						pOAIGCCCKBB.OLDCFFCHHMK.Add(item2, (uint)num4);
					}
				}
			}
			if (num2 > 0)
			{
				if (!OLNGMDKCDFJ)
				{
					break;
				}
				while (num2 > 0 && list.Count > 0)
				{
					uint num5 = list.get_Item(0);
					list.RemoveAt(0);
					PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(num5);
					if (KHPKFLGFBFA(pACDLCIAFCK))
					{
						num2 -= pACDLCIAFCK.GHLCEBEECEN();
						pOAIGCCCKBB.FKFHDCDGCHC.Add(num5);
					}
				}
			}
			if (num2 > 0)
			{
				break;
			}
			hMMENDLDKDO.IBBMHJNHDDI.Add(pOAIGCCCKBB);
		}
		if (hMMENDLDKDO.IBBMHJNHDDI.Count <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(102238));
			return;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hMMENDLDKDO, (int FBALCCPOKGO) =>
		{
			OBBAHOMKLNP();
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPartsManyPolarityLoadingPanel);
				});
			}
		});
	}

	[CompilerGenerated]
	private void JDDNPMBDFIO(float PKDJIHDKIIE)
	{
		MHLAAJOOLII = (int)Mathf.Floor(PKDJIHDKIIE);
		DGABLIKEJAH();
	}

	[CompilerGenerated]
	private void FENJDGOEBMJ(object BPHHALPPCME)
	{
		MBKCLKNOFBH();
	}

	[CompilerGenerated]
	private void KNIKNOFKBMA(string PKDJIHDKIIE)
	{
		if (string.IsNullOrEmpty(HBOEBCIJFGA.text) || int.Parse(HBOEBCIJFGA.text) < 1)
		{
			HBOEBCIJFGA.text = "1";
		}
		HBOEBCIJFGA.text = Math.Min(ILDEBEKHMED, int.Parse(HBOEBCIJFGA.text)).ToString();
		MHLAAJOOLII = int.Parse(HBOEBCIJFGA.text);
		LBCGMCHCKOF.value = MHLAAJOOLII;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = NLGFIHFAMCC;
		for (int num = 0; num < 3; num++)
		{
			NHLMKNCIDKD.Add(new KBOECLIODMD(DKLLAGOHCIC.GHHMGPGKEBD(), num, this));
		}
		LBCGMCHCKOF.maxValue = ILDEBEKHMED;
		LBCGMCHCKOF.minValue = OOCLKNAEDCK;
		LBCGMCHCKOF.onValueChanged.RemoveAllListeners();
		LBCGMCHCKOF.onValueChanged.AddListener((float PKDJIHDKIIE) =>
		{
			MHLAAJOOLII = (int)Mathf.Floor(PKDJIHDKIIE);
			DGABLIKEJAH();
		});
		HBOEBCIJFGA.onValueChanged.RemoveAllListeners();
		HBOEBCIJFGA.onValueChanged.AddListener((string PKDJIHDKIIE) =>
		{
			if (string.IsNullOrEmpty(HBOEBCIJFGA.text) || int.Parse(HBOEBCIJFGA.text) < 1)
			{
				HBOEBCIJFGA.text = "1";
			}
			HBOEBCIJFGA.text = Math.Min(ILDEBEKHMED, int.Parse(HBOEBCIJFGA.text)).ToString();
			MHLAAJOOLII = int.Parse(HBOEBCIJFGA.text);
			LBCGMCHCKOF.value = MHLAAJOOLII;
		});
		ButtonEventTriggerListener.GMBACJEEACH(MEINNPALLAK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LBCGMCHCKOF.value = Math.Min(ILDEBEKHMED, MHLAAJOOLII + 1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(DODANKLOPFJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LBCGMCHCKOF.value = Math.Max(OOCLKNAEDCK, MHLAAJOOLII - 1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(LNAKFGKKMCP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LBCGMCHCKOF.value = OOCLKNAEDCK;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GLIKJEEEFHH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LBCGMCHCKOF.value = ILDEBEKHMED;
		};
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IBFNELNNCPO.Cash.GetHashCode());
		GBPKIOJKBPO.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
		OGCFGLDABJK();
	}

	private void NLGFIHFAMCC(GameObject PJIBLJBPEAO)
	{
		if (BNGMAKOMKFF.PEOPPCIPEDO < MHLAAJOOLII * HGIHBNCJGNO())
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(2L);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), dataById.LOFOELMBDBM.EFBNCCHMFCE));
		}
		else if (OKEKDMDMIJO)
		{
			if (!GHOJBHNHIPO())
			{
				string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(310061);
				string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(254011);
				MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eMidBtn, (object BPHHALPPCME) =>
				{
					MBKCLKNOFBH();
				});
			}
			else
			{
				MBKCLKNOFBH();
			}
		}
		else
		{
			MBKCLKNOFBH();
		}
	}

	public NAIFLDFAKIN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		HGCCOLKLDEG = BLBAOLKJKLI.CEGOMBCLFEM as PACDLCIAFCK;
		MHLAAJOOLII = 10;
		ILDEBEKHMED = 10;
		OOCLKNAEDCK = 1;
		if (PGCDLFJOLEL.DJBIKILEOPP("UIChrWeaponPartsManyPolarityDialog_useChip"))
		{
			OKEKDMDMIJO = PGCDLFJOLEL.HMJGALHBBFB("UIChrWeaponPartsManyPolarityDialog_useChip");
		}
		if (PGCDLFJOLEL.DJBIKILEOPP("UIChrWeaponPartsManyPolarityDialog_usePartsMat"))
		{
			OLNGMDKCDFJ = PGCDLFJOLEL.HMJGALHBBFB("UIChrWeaponPartsManyPolarityDialog_usePartsMat");
		}
		if (PGCDLFJOLEL.DJBIKILEOPP("UIChrWeaponPartsManyPolarityDialog_autoStop"))
		{
			INHKBKKAONH = PGCDLFJOLEL.HMJGALHBBFB("UIChrWeaponPartsManyPolarityDialog_autoStop");
		}
	}

	private bool KHPKFLGFBFA(PACDLCIAFCK JJMOIGJDDKD)
	{
		if (JJMOIGJDDKD == null)
		{
			return false;
		}
		if (JJMOIGJDDKD.IHCHOJFOAAJ != HGCCOLKLDEG.IHCHOJFOAAJ && JJMOIGJDDKD.JJDBINEHHEK <= 1 && JJMOIGJDDKD.GOLBJICPKEE == 0 && JJMOIGJDDKD.DBJAPJGPCKD == 0)
		{
			return !JJMOIGJDDKD.OCPCPAPOHFG;
		}
		return false;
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
	private void BKLJKNAIALC(GameObject PJIBLJBPEAO)
	{
		LBCGMCHCKOF.value = OOCLKNAEDCK;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private uint HGIHBNCJGNO()
	{
		uint num = 0u;
		uint mPLFCIFJOIB = HGCCOLKLDEG.AGCBELNGGNE.GOLBJICPKEE;
		num += HGCCOLKLDEG.FAHFOACJENL(mPLFCIFJOIB);
		if (OKEKDMDMIJO && GHOJBHNHIPO())
		{
			num += HGCCOLKLDEG.KOGFCKLPDMK * PPBLPOHELCD.ENEOJAGGKLO;
		}
		return num;
	}

	[CompilerGenerated]
	private void ENNLOEJKGGN(GameObject PJIBLJBPEAO)
	{
		LBCGMCHCKOF.value = ILDEBEKHMED;
	}

	private bool GHOJBHNHIPO()
	{
		return Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PPBLPOHELCD.MIMEEBGKCPD, MDNIILLFDAD: false, 0L) >= HGCCOLKLDEG.KOGFCKLPDMK;
	}

	private void OGCFGLDABJK()
	{
		long val = BNGMAKOMKFF.PEOPPCIPEDO / HGIHBNCJGNO();
		ILDEBEKHMED = (int)Math.Min(val, 10L);
		ILDEBEKHMED = Math.Max(ILDEBEKHMED, 1);
		MHLAAJOOLII = Math.Min(ILDEBEKHMED, MHLAAJOOLII);
		LBCGMCHCKOF.maxValue = ILDEBEKHMED;
		NMOACOHKBKM.text = ILDEBEKHMED.ToString();
		IEPKCLBBHAJ.text = OOCLKNAEDCK.ToString();
		OIDNECEHAJK(MHLAAJOOLII);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Increase");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		LBCGMCHCKOF = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Line");
		HBOEBCIJFGA = EBPOFLJGDIC.GMBACJEEACH<GFInputField>("mInputField_Num");
		LNAKFGKKMCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Min");
		GLIKJEEEFHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Max");
		DKLLAGOHCIC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSetList");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
	}

	[CompilerGenerated]
	private void ONGMNDALGAK(GameObject PJIBLJBPEAO)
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

	private void OIDNECEHAJK(int INBEPFFJIJG)
	{
		if (!Mathf.Approximately(MHLAAJOOLII, LBCGMCHCKOF.value))
		{
			LBCGMCHCKOF.value = INBEPFFJIJG;
		}
		else
		{
			DGABLIKEJAH();
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCMBDIAFGOI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum BGGACEOIAHP
	{
		None,
		Red,
		Green
	}

	[CompilerGenerated]
	private sealed class JOLDGBIJPBO
	{
		public Dictionary<int, int> itemNums;

		public JOLDGBIJPBO()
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

		internal void GINDGDGOEGL(int id, int num)
		{
			if (!itemNums.ContainsKey(id))
			{
				itemNums.Add(id, num);
			}
			else
			{
				itemNums.get_Item(id) += num;
			}
		}
	}

	private EOICOPLMKAL BHADJBBLBDL;

	private CCLIEPEBJPB EFFHJMDBPBN;

	private AJKNCHEJGEA DIDKOCFPCGN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Image PBBOFFKLMCP;

	private Text AEAEMNGPIFA;

	private ScrollListChild PPOCIDJDMMH;

	private ScrollListChild FEBMJDCNIBK;

	private Button MDOKDHOMPNJ;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JJCPGGJILIH()
	{
		JOLDGBIJPBO CS_0024_003C_003E8__locals5 = new JOLDGBIJPBO();
		CS_0024_003C_003E8__locals5.itemNums = new Dictionary<int, int>();
		Action<int, int> action = (int id, int num4) =>
		{
			if (!CS_0024_003C_003E8__locals5.itemNums.ContainsKey(id))
			{
				CS_0024_003C_003E8__locals5.itemNums.Add(id, num4);
			}
			else
			{
				CS_0024_003C_003E8__locals5.itemNums.get_Item(id) += num4;
			}
		};
		if (BHADJBBLBDL != null)
		{
			uint num = BHADJBBLBDL.LDGIGHCJCIM;
			for (int num2 = 2; num2 <= BHADJBBLBDL.JJDBINEHHEK; num2++)
			{
				DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(num2);
				num += dataById.GOLBJICPKEE;
			}
			action(25, (int)num);
			EGOFILAPJBI eGOFILAPJBI = BHADJBBLBDL.PBAAJKLCKNC;
			foreach (uint item in LKPKEOCIFAI.NGFAJPHFKHK.GetDataById(eGOFILAPJBI.NHDPDEKMOBN).BJHIGAPDGBP)
			{
				EGOFILAPJBI dataById2 = LKPKEOCIFAI.IBLFLNPPHKJ.GetDataById(item);
				if (dataById2.MJIONNECADD >= eGOFILAPJBI.MJIONNECADD)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item2 in dataById2.HKFMKBEHIHI)
				{
					action((int)item2.Key, (int)item2.Value);
				}
			}
			foreach (ulong item3 in LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(BHADJBBLBDL.IHCHOJFOAAJ).NNIJEJPPICE)
			{
				foreach (ulong item4 in LKPKEOCIFAI.JEDPJBHPDEI.GetDataById((long)item3).DHHMCAOGLEP)
				{
					if (!Singleton<IPOOJMGOLIE>.Instance.OHBNONBGLIB(BHADJBBLBDL, (long)item4))
					{
						continue;
					}
					foreach (KeyValuePair<uint, uint> item5 in LKPKEOCIFAI.MACLPPJGCGI.GetDataById((long)item4).HJIEKEMOAPE)
					{
						action((int)item5.Key, (int)item5.Value);
					}
				}
			}
			if (BHADJBBLBDL.DKNLBJLDEBP != null)
			{
				CAJICNPLGGM dataById3 = LKPKEOCIFAI.LFDPPCLJOMP.GetDataById(BHADJBBLBDL.DKNLBJLDEBP.PMIPILNEJPJ);
				action(2, (int)dataById3.PEOPPCIPEDO);
				action(49, (int)dataById3.GOLBJICPKEE);
			}
		}
		if (EFFHJMDBPBN != null)
		{
			uint arg = EFFHJMDBPBN.ILCPEGGEOLG();
			action(8301, (int)arg);
		}
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>();
		foreach (KeyValuePair<int, int> item6 in CS_0024_003C_003E8__locals5.itemNums)
		{
			if (item6.Value > 0)
			{
				list.Add(new MPCAEBJJGFD
				{
					IMJMMNPMIEH = item6.Key,
					INBEPFFJIJG = item6.Value
				});
			}
		}
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			new MJHJCPICCOD(FEBMJDCNIBK.GHHMGPGKEBD()).OEFDOBHINHI((uint)list.get_Item(num3).IMJMMNPMIEH, list.get_Item(num3).INBEPFFJIJG, 0L);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	[CompilerGenerated]
	private void ADIHDHGJFCD(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void PFGNIPBMFKJ(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC((BHADJBBLBDL == null) ? 595014 : 595012), null, KIDDODKFDKF);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	public static BGGACEOIAHP DCEKPFLGIDC()
	{
		ABODIJCIPCF aBODIJCIPCF = HMJBLFCBCGG();
		if (aBODIJCIPCF == null)
		{
			return BGGACEOIAHP.None;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = aBODIJCIPCF.ONICPOLHFEP - num;
		if (num2 > 3 * NJLJGIPKOMP.EOLEFNJOFFN)
		{
			return BGGACEOIAHP.Green;
		}
		if (num2 > 0)
		{
			return BGGACEOIAHP.Red;
		}
		return BGGACEOIAHP.None;
	}

	[CompilerGenerated]
	private void EJEBGJHKHEM(int FBALCCPOKGO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		PBBOFFKLMCP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Time");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		FEBMJDCNIBK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Reward");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	public static ABODIJCIPCF HMJBLFCBCGG()
	{
		ABODIJCIPCF result = null;
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById != null && dataById.PAPJDGEPNMB == 38)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private void MOEICOJFBHI(object BPNAMLNEDMJ = null)
	{
		ABODIJCIPCF aBODIJCIPCF = HMJBLFCBCGG();
		if (aBODIJCIPCF == null || aBODIJCIPCF.ONICPOLHFEP <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(260526);
		}
		else
		{
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(595003), NJLJGIPKOMP.DPNHHMCGAOC(aBODIJCIPCF.ONICPOLHFEP));
		}
		Color color;
		if (DCEKPFLGIDC() == BGGACEOIAHP.Green)
		{
			ColorUtility.TryParseHtmlString("#C9C8CE", out color);
		}
		else
		{
			ColorUtility.TryParseHtmlString("#FF5E41", out color);
		}
		AEAEMNGPIFA.color = color;
		PBBOFFKLMCP.color = color;
	}

	private void KIDDODKFDKF(object BLBAOLKJKLI)
	{
		if (DCEKPFLGIDC() == BGGACEOIAHP.None)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260044));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		KKDFBMPGCFL kKDFBMPGCFL = new KKDFBMPGCFL();
		if (BHADJBBLBDL != null)
		{
			kKDFBMPGCFL.OMPKIALFHKL = (uint)BHADJBBLBDL.IHCHOJFOAAJ;
		}
		if (EFFHJMDBPBN != null)
		{
			kKDFBMPGCFL.HOHEFNPLCLH = EFFHJMDBPBN.IHCHOJFOAAJ;
		}
		kKDFBMPGCFL.KPHCPDGPJBC = HMJBLFCBCGG().BJHIGAPDGBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kKDFBMPGCFL, (int FBALCCPOKGO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	public static bool BFBBPMNBLOJ(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		return GCJKPDLBMCJ.CBLHHMLLKCE > 1;
	}

	private void OJMJNLKDBKG()
	{
		PPOCIDJDMMH.PNIJEOPHBEE();
		if (BHADJBBLBDL != null)
		{
			if (BHADJBBLBDL.JJDBINEHHEK > 1)
			{
				new DCBLJNPLOGN(PPOCIDJDMMH.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(595004), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(595005), BHADJBBLBDL.JJDBINEHHEK), HOMJKCMHFCE.OEFJKLGKDEC(595006));
			}
			if (BHADJBBLBDL.DKNLBJLDEBP != null)
			{
				new DCBLJNPLOGN(PPOCIDJDMMH.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(595007), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(595005), BHADJBBLBDL.DKNLBJLDEBP.PMIPILNEJPJ), HOMJKCMHFCE.OEFJKLGKDEC(595008));
			}
			RepeatedField<ulong> repeatedField = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(BHADJBBLBDL.IHCHOJFOAAJ).NNIJEJPPICE;
			RepeatedField<ulong> repeatedField2 = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById((long)repeatedField[0]).DHHMCAOGLEP;
			if (Singleton<IPOOJMGOLIE>.Instance.OHBNONBGLIB(BHADJBBLBDL, (long)repeatedField2[0]))
			{
				new DCBLJNPLOGN(PPOCIDJDMMH.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(595009));
			}
		}
		else if (EFFHJMDBPBN != null)
		{
			new DCBLJNPLOGN(PPOCIDJDMMH.GHHMGPGKEBD()).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(595013), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(595005), EFFHJMDBPBN.CBLHHMLLKCE), HOMJKCMHFCE.OEFJKLGKDEC(595006));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DIDKOCFPCGN.OFCHJEBIIKP();
		DIDKOCFPCGN = null;
	}

	[CompilerGenerated]
	private void OEOILPCELMA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = PFGNIPBMFKJ;
		DIDKOCFPCGN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, MOEICOJFBHI, null, -1);
		MOEICOJFBHI();
		OJMJNLKDBKG();
		JJCPGGJILIH();
	}

	public LCMBDIAFGOI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		HKNCKPKBLFA hKNCKPKBLFA = BLBAOLKJKLI.CEGOMBCLFEM as HKNCKPKBLFA;
		BHADJBBLBDL = hKNCKPKBLFA.HFFBNOLPGEK;
		EFFHJMDBPBN = hKNCKPKBLFA.GCJKPDLBMCJ;
	}

	public static bool OKLBBBMIAJF(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK.ONEEIDFCMPI)
		{
			return false;
		}
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(HFFBNOLPGEK.IHCHOJFOAAJ);
		if (dataById == null)
		{
			return false;
		}
		RepeatedField<ulong> repeatedField = dataById.NNIJEJPPICE;
		RepeatedField<ulong> repeatedField2 = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById((long)repeatedField[0]).DHHMCAOGLEP;
		if (Singleton<IPOOJMGOLIE>.Instance.OHBNONBGLIB(HFFBNOLPGEK, (long)repeatedField2[0]))
		{
			return true;
		}
		if (HFFBNOLPGEK.JJDBINEHHEK > 1)
		{
			return true;
		}
		return false;
	}
}

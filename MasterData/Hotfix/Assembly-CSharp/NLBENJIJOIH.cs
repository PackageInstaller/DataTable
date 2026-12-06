using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLBENJIJOIH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IKFGINDILCH
	{
		public List<uint> canFetchList;

		internal int PFFIKEEPPFL(GKKMIAGNAHD a, GKKMIAGNAHD b)
		{
			bool flag = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(a.IHCHOJFOAAJ);
			bool flag2 = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(b.IHCHOJFOAAJ);
			if (flag != flag2)
			{
				return flag.CompareTo(flag2);
			}
			bool flag3 = canFetchList.Contains(a.IHCHOJFOAAJ);
			bool flag4 = canFetchList.Contains(b.IHCHOJFOAAJ);
			if (flag3 != flag4)
			{
				return flag4.CompareTo(flag3);
			}
			int num = a.IEELGIJIDAL.CompareTo(b.IEELGIJIDAL);
			if (num == 0)
			{
				return a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
			}
			return num;
		}

		public IKFGINDILCH()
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
	private sealed class PMJIAIKMINN
	{
		public List<uint> canFetchList;

		internal int MMCCJMEKHEE(GKKMIAGNAHD a, GKKMIAGNAHD b)
		{
			bool flag = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(a.IHCHOJFOAAJ);
			bool flag2 = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(b.IHCHOJFOAAJ);
			if (flag != flag2)
			{
				return flag.CompareTo(flag2);
			}
			bool flag3 = canFetchList.Contains(a.IHCHOJFOAAJ);
			bool flag4 = canFetchList.Contains(b.IHCHOJFOAAJ);
			if (flag3 != flag4)
			{
				return flag4.CompareTo(flag3);
			}
			int num = a.IEELGIJIDAL.CompareTo(b.IEELGIJIDAL);
			if (num == 0)
			{
				return a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
			}
			return num;
		}

		public PMJIAIKMINN()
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

	private uint NCDFOAHBOGM;

	private uint BJLLKJOPPKB;

	private List<PEKFEJEGECM> CPFEJPEKJDL = new List<PEKFEJEGECM>();

	private List<LDANNLKNONO> JFAOLFPBIBK = new List<LDANNLKNONO>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Text MLNJNFOBGLK;

	private Text ELNNKHBNAJJ;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect ODDKEKFADEO;

	private Button NMLEDDFACCG;

	private SmoothMask JIOGBBNINNP;

	private UICountdown PCLDJIPGNJB;

	private Text ACHMCPDFFNM;

	private Text JBGPMNDGBGO;

	private ScrollListChild MOHFKMKNHBH;

	private ScrollListChild JMEABBCGGIJ;

	private void OIAHFPGFKME()
	{
		MLMKNPCIAIB(42200u, APEHCDKOCDL);
		MLMKNPCIAIB(42203u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (!Singleton<HAICIEFCEOB>.Instance.LABJAOOPEEP())
			{
				OBBAHOMKLNP();
			}
		});
	}

	private void APEHCDKOCDL(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		foreach (PEKFEJEGECM item in CPFEJPEKJDL)
		{
			item.OOBMAFNFHCM();
		}
		List<uint> list = Singleton<HAICIEFCEOB>.Instance.PNDIDJCGLDF();
		NMLEDDFACCG.KJKHOEOBEPE(list.Count > 0);
		NAONFEFHBJC();
		PCLDJIPGNJB.ONOAKCNHNOI(260008);
		PCLDJIPGNJB.GMBABDPHHIL(Singleton<HAICIEFCEOB>.Instance.POOGHFMFHID());
		foreach (LDANNLKNONO item2 in JFAOLFPBIBK)
		{
			item2.HHKHLMHEOOK();
		}
		LFAPHKHMGAG();
	}

	[CompilerGenerated]
	private void NKBFMMPPIPK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!Singleton<HAICIEFCEOB>.Instance.LABJAOOPEEP())
		{
			OBBAHOMKLNP();
		}
	}

	public NLBENJIJOIH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		APEHCDKOCDL();
	}

	private void HNLKNMDFNDE()
	{
		uint num = Singleton<HAICIEFCEOB>.Instance.MGPKEEGHDLB();
		APNFFNDDIIK dataById = LKPKEOCIFAI.JLKGPJGJDLH.GetDataById(num);
		ACHMCPDFFNM.text = dataById?.FGEANDDHBBM?.EFBNCCHMFCE ?? "";
		if (num == 0)
		{
			ELNNKHBNAJJ.text = "";
		}
		else if (dataById == null)
		{
			ELNNKHBNAJJ.text = "";
		}
		else
		{
			ELNNKHBNAJJ.text = dataById.DGHIOOJCBNJ.EFBNCCHMFCE;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BNIKEJEGCGO();
		ODDPBPEFMEH();
		HNLKNMDFNDE();
		OIAHFPGFKME();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MLNJNFOBGLK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AccumulateCount");
		ELNNKHBNAJJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RightHint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		PCLDJIPGNJB = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Time");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		JBGPMNDGBGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetListTitle");
		MOHFKMKNHBH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Back");
		JMEABBCGGIJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Fore");
	}

	protected override void FALCDMCOLAO()
	{
		foreach (PEKFEJEGECM item in CPFEJPEKJDL)
		{
			item.MHEEICBDOEE();
		}
		CPFEJPEKJDL.Clear();
		foreach (LDANNLKNONO item2 in JFAOLFPBIBK)
		{
			item2.GCOIBHGFMOC();
		}
		JFAOLFPBIBK.Clear();
		base.FALCDMCOLAO();
	}

	private void NAONFEFHBJC()
	{
		uint num = Singleton<HAICIEFCEOB>.Instance.NPHOPELMIEJ();
		JIOGBBNINNP.FillAmount = 1f * (float)Math.Min(num, NCDFOAHBOGM) / (float)NCDFOAHBOGM;
		MLNJNFOBGLK.text = HOMJKCMHFCE.OEFJKLGKDEC(260426, num);
	}

	private void BNIKEJEGCGO()
	{
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				List<uint> list = Singleton<HAICIEFCEOB>.Instance.PNDIDJCGLDF();
				if (list.Count != 0)
				{
					Singleton<HAICIEFCEOB>.Instance.IDJEBOCOIAF(list, (int rtCode) =>
					{
						if (rtCode.PDGJBGCPCDD())
						{
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						}
					});
				}
			}
		};
	}

	private void ODDPBPEFMEH()
	{
		IKFGINDILCH CS_0024_003C_003E8__locals3 = new IKFGINDILCH();
		BJLLKJOPPKB = Singleton<HAICIEFCEOB>.Instance.MGPKEEGHDLB();
		if (BJLLKJOPPKB == 0)
		{
			return;
		}
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(BJLLKJOPPKB);
		if (dataById == null)
		{
			return;
		}
		List<GKKMIAGNAHD> list = new List<GKKMIAGNAHD>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item);
			list.Add(dataById2);
		}
		list.Sort((GKKMIAGNAHD a, GKKMIAGNAHD b) =>
		{
			int num4 = a.IEELGIJIDAL.CompareTo(b.IEELGIJIDAL);
			return (num4 == 0) ? a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ) : num4;
		});
		if (list.Count == 0)
		{
			return;
		}
		NCDFOAHBOGM = list.get_Item(list.Count - 1).IEELGIJIDAL;
		int num = 0;
		foreach (GKKMIAGNAHD item2 in list)
		{
			if (num >= JFAOLFPBIBK.Count)
			{
				JFAOLFPBIBK.Add(new LDANNLKNONO(JMEABBCGGIJ.GHHMGPGKEBD(), MOHFKMKNHBH.GHHMGPGKEBD()));
			}
			JFAOLFPBIBK.get_Item(num).PKBKGFGNFBL(item2, NCDFOAHBOGM);
			num++;
		}
		int num2 = 0;
		CS_0024_003C_003E8__locals3.canFetchList = Singleton<HAICIEFCEOB>.Instance.PNDIDJCGLDF();
		list.Sort((GKKMIAGNAHD a, GKKMIAGNAHD b) =>
		{
			bool flag = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(a.IHCHOJFOAAJ);
			bool flag2 = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(b.IHCHOJFOAAJ);
			if (flag != flag2)
			{
				return flag.CompareTo(flag2);
			}
			bool flag3 = CS_0024_003C_003E8__locals3.canFetchList.Contains(a.IHCHOJFOAAJ);
			bool flag4 = CS_0024_003C_003E8__locals3.canFetchList.Contains(b.IHCHOJFOAAJ);
			if (flag3 != flag4)
			{
				return flag4.CompareTo(flag3);
			}
			int num4 = a.IEELGIJIDAL.CompareTo(b.IEELGIJIDAL);
			return (num4 == 0) ? a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ) : num4;
		});
		foreach (GKKMIAGNAHD item3 in list)
		{
			if (num2 >= CPFEJPEKJDL.Count)
			{
				CPFEJPEKJDL.Add(new PEKFEJEGECM(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			CPFEJPEKJDL.get_Item(num2).PKBKGFGNFBL(item3.IHCHOJFOAAJ);
			CPFEJPEKJDL.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: true);
			num2++;
		}
		for (int num3 = num2; num3 < CPFEJPEKJDL.Count; num3++)
		{
			CPFEJPEKJDL.get_Item(num3).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	[CompilerGenerated]
	private void ABGBGLKKJKL(GameObject BPHHALPPCME)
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
	private void MCGFDPLBOKN(GameObject BPHHALPPCME)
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

	private void LFAPHKHMGAG()
	{
		PMJIAIKMINN CS_0024_003C_003E8__locals3 = new PMJIAIKMINN();
		if (BJLLKJOPPKB == 0)
		{
			return;
		}
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(BJLLKJOPPKB);
		if (dataById == null)
		{
			return;
		}
		List<GKKMIAGNAHD> list = new List<GKKMIAGNAHD>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item);
			list.Add(dataById2);
		}
		CS_0024_003C_003E8__locals3.canFetchList = Singleton<HAICIEFCEOB>.Instance.PNDIDJCGLDF();
		list.Sort((GKKMIAGNAHD a, GKKMIAGNAHD b) =>
		{
			bool flag = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(a.IHCHOJFOAAJ);
			bool flag2 = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(b.IHCHOJFOAAJ);
			if (flag != flag2)
			{
				return flag.CompareTo(flag2);
			}
			bool flag3 = CS_0024_003C_003E8__locals3.canFetchList.Contains(a.IHCHOJFOAAJ);
			bool flag4 = CS_0024_003C_003E8__locals3.canFetchList.Contains(b.IHCHOJFOAAJ);
			if (flag3 != flag4)
			{
				return flag4.CompareTo(flag3);
			}
			int num3 = a.IEELGIJIDAL.CompareTo(b.IEELGIJIDAL);
			return (num3 == 0) ? a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ) : num3;
		});
		int num = 0;
		foreach (GKKMIAGNAHD item2 in list)
		{
			if (num >= CPFEJPEKJDL.Count)
			{
				CPFEJPEKJDL.Add(new PEKFEJEGECM(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			CPFEJPEKJDL.get_Item(num).PKBKGFGNFBL(item2.IHCHOJFOAAJ);
			CPFEJPEKJDL.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: true);
			num++;
		}
		for (int num2 = num; num2 < CPFEJPEKJDL.Count; num2++)
		{
			CPFEJPEKJDL.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}

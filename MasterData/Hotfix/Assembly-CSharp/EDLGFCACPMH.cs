using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDLGFCACPMH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum JLGFLBCLEIK
	{
		Level = 1,
		Participation
	}

	[CompilerGenerated]
	private sealed class IEHJAGEADOI
	{
		public int index;

		public EDLGFCACPMH _003C_003E4__this;

		public IEHJAGEADOI()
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

		internal void CGAPBANLOCM(int val)
		{
			_003C_003E4__this.HNCAGCBCKOL(index);
		}
	}

	private List<string> KFEPFKHJEID;

	private List<AGOFPLGPKPD> MLPIIEGPDIE;

	private List<FBNEFEHDJBM> GBIOJMAMKGI;

	private List<MJJEOLEIJAL> NBHGPPDGPEE;

	private int NKNKCKNBOAA = -1;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private RectTransform HFGHFMJGDEH;

	private RectTransform CDDHEEFMKBJ;

	private RectTransform MLFEFOEBGHP;

	private RectTransform PBFFOIMNKEI;

	private RectTransform BJINCIKANEG;

	private Button NMLEDDFACCG;

	private RectTransform MKHIDAGGAKH;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CDDHEEFMKBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabList");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardList");
		PBFFOIMNKEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_InvolvedRewardList");
		BJINCIKANEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content2");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
	}

	private void GEDGHGGLLAH()
	{
		List<uint> list = null;
		if (NKNKCKNBOAA == 1)
		{
			list = Singleton<IPEDFCLPJCD>.Instance.PNGGOLCKIFP();
		}
		else if (NKNKCKNBOAA == 2)
		{
			list = Singleton<IPEDFCLPJCD>.Instance.JMPIBJBFJJE();
		}
		MKHIDAGGAKH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NMLEDDFACCG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (list != null)
		{
			MKHIDAGGAKH.EJIOKCJNFOL(list.Count > 0);
			NMLEDDFACCG.EJIOKCJNFOL(list.Count > 0);
			if (NKNKCKNBOAA - 1 < MLPIIEGPDIE.Count)
			{
				MLPIIEGPDIE.get_Item(NKNKCKNBOAA - 1).OHCIPMJEGKO(list.Count > 0);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<IPEDFCLPJCD>.Instance.JHPKNADMDKK();
	}

	public EDLGFCACPMH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void HNCAGCBCKOL(int JFDBEBMJNEE)
	{
		if (NKNKCKNBOAA != JFDBEBMJNEE)
		{
			NKNKCKNBOAA = JFDBEBMJNEE;
			for (int i = 0; i < MLPIIEGPDIE.Count; i++)
			{
				MLPIIEGPDIE.get_Item(i).LIFGEAPPCNK(i + 1 != JFDBEBMJNEE);
			}
			HNPDKPBBNJF.BOCNBCKMHOI(MLFEFOEBGHP, NKNKCKNBOAA == 1);
			HNPDKPBBNJF.BOCNBCKMHOI(PBFFOIMNKEI, NKNKCKNBOAA == 2);
			GEDGHGGLLAH();
		}
	}

	[CompilerGenerated]
	private void ONDHIPNJFHI(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			LoggerHelper.Error("[OnClickClaimAll] error");
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		foreach (FBNEFEHDJBM item in GBIOJMAMKGI)
		{
			item.GIADJNADKKK();
		}
		foreach (MJJEOLEIJAL item2 in NBHGPPDGPEE)
		{
			item2.GIADJNADKKK();
		}
		if (NKNKCKNBOAA - 1 < MLPIIEGPDIE.Count)
		{
			MLPIIEGPDIE.get_Item(NKNKCKNBOAA - 1).OHCIPMJEGKO(KGLHBNLBMMA: false);
		}
		MKHIDAGGAKH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NMLEDDFACCG.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	[CompilerGenerated]
	private void MCDMFIDCGLC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Unknown opcode: 0xE1*/;
	}

	protected override void FALCDMCOLAO()
	{
		foreach (FBNEFEHDJBM item in GBIOJMAMKGI)
		{
			item.GCOIBHGFMOC();
		}
		GBIOJMAMKGI.Clear();
		foreach (MJJEOLEIJAL item2 in NBHGPPDGPEE)
		{
			item2.GCOIBHGFMOC();
		}
		NBHGPPDGPEE.Clear();
		foreach (AGOFPLGPKPD item3 in MLPIIEGPDIE)
		{
			item3.MHEEICBDOEE();
		}
		MLPIIEGPDIE.Clear();
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void MNLDBPNKOLI(GameObject PJIBLJBPEAO)
	{
		HPHCGNMLDHC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject GO) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HPHCGNMLDHC();
		};
		KFEPFKHJEID = new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(120215),
			HOMJKCMHFCE.OEFJKLGKDEC(120216)
		};
		MLPIIEGPDIE = new List<AGOFPLGPKPD>();
		GBIOJMAMKGI = new List<FBNEFEHDJBM>();
		NBHGPPDGPEE = new List<MJJEOLEIJAL>();
		NKNKCKNBOAA = -1;
		int num = -1;
		for (int num2 = 0; num2 < 2; num2++)
		{
			MLPIIEGPDIE.Add(null);
		}
		for (int num3 = 1; num3 <= 2; num3++)
		{
			IEHJAGEADOI CS_0024_003C_003E8__locals4 = new IEHJAGEADOI();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.index = num3;
			AGOFPLGPKPD aGOFPLGPKPD = new AGOFPLGPKPD(CDDHEEFMKBJ.GetComponent<ScrollListChild>().GHHMGPGKEBD(), new FADFLBJMJCN
			{
				JGHOMMNALCB = num3,
				MOLMKCBPIAH = KFEPFKHJEID.get_Item(num3 - 1),
				BPNKIHNBAED = (int val) =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.HNCAGCBCKOL(CS_0024_003C_003E8__locals4.index);
				}
			});
			MLPIIEGPDIE.set_Item(num3 - 1, aGOFPLGPKPD);
			List<uint> list = null;
			switch (num3)
			{
			case 1:
				list = Singleton<IPEDFCLPJCD>.Instance.PNGGOLCKIFP();
				break;
			case 2:
				list = Singleton<IPEDFCLPJCD>.Instance.JMPIBJBFJJE();
				break;
			}
			if (list != null && list.Count > 0)
			{
				aGOFPLGPKPD.OHCIPMJEGKO(KGLHBNLBMMA: true);
				if (num == -1)
				{
					num = num3;
				}
			}
		}
		num = ((num == -1) ? 1 : num);
		HNCAGCBCKOL(num);
		List<GPPGLDLEKPD> list2 = Singleton<IPEDFCLPJCD>.Instance.JCEMNEHOGBP();
		if (list2 != null)
		{
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				GBIOJMAMKGI.Add(null);
			}
			for (int num5 = 0; num5 < list2.Count; num5++)
			{
				FBNEFEHDJBM fBNEFEHDJBM = new FBNEFEHDJBM(HFGHFMJGDEH, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0003: Unknown opcode: 0xE1*/;
				});
				GBIOJMAMKGI.set_Item(num5, fBNEFEHDJBM);
				fBNEFEHDJBM.PKBKGFGNFBL(list2.get_Item(num5));
			}
		}
		List<GPPGLDLEKPD> list3 = Singleton<IPEDFCLPJCD>.Instance.PDPICFEIKOG();
		if (list3 == null)
		{
			return;
		}
		for (int num6 = 0; num6 < list3.Count; num6++)
		{
			NBHGPPDGPEE.Add(null);
		}
		for (int num7 = 0; num7 < list3.Count; num7++)
		{
			MJJEOLEIJAL mJJEOLEIJAL = new MJJEOLEIJAL(BJINCIKANEG, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Unknown opcode: 0xE1*/;
			});
			NBHGPPDGPEE.set_Item(num7, mJJEOLEIJAL);
			mJJEOLEIJAL.PKBKGFGNFBL(list3.get_Item(num7));
		}
	}

	private void HPHCGNMLDHC()
	{
		if (NKNKCKNBOAA != 1 && NKNKCKNBOAA != 2)
		{
			return;
		}
		List<uint> list = null;
		if (NKNKCKNBOAA == 1)
		{
			list = Singleton<IPEDFCLPJCD>.Instance.PNGGOLCKIFP();
		}
		else if (NKNKCKNBOAA == 2)
		{
			list = Singleton<IPEDFCLPJCD>.Instance.JMPIBJBFJJE();
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		Singleton<IPEDFCLPJCD>.Instance.HGELJFBBNLM(list.ToArray(), (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO != -1000001)
			{
				LoggerHelper.Error("[OnClickClaimAll] error");
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				foreach (FBNEFEHDJBM item in GBIOJMAMKGI)
				{
					item.GIADJNADKKK();
				}
				foreach (MJJEOLEIJAL item2 in NBHGPPDGPEE)
				{
					item2.GIADJNADKKK();
				}
				if (NKNKCKNBOAA - 1 < MLPIIEGPDIE.Count)
				{
					MLPIIEGPDIE.get_Item(NKNKCKNBOAA - 1).OHCIPMJEGKO(KGLHBNLBMMA: false);
				}
				MKHIDAGGAKH.EJIOKCJNFOL(JMIBAFKJDJF: false);
				NMLEDDFACCG.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		});
	}

	[CompilerGenerated]
	private void IDLNPODIIIB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Unknown opcode: 0xE1*/;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class DLGBJNLGMKC
{
	public enum JDJKBNCLDNN
	{
		None = -1,
		Idle,
		Running,
		Error,
		ClockWise,
		CounterWise
	}

	[CompilerGenerated]
	private sealed class JENDNDCPEOC
	{
		public Dictionary<uint, int> dic;

		public JENDNDCPEOC()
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

		internal int ECGMPDGHHAF(BOFOBHMNACH a, BOFOBHMNACH b)
		{
			return dic.get_Item(a.FJBHLDKGPEO).CompareTo(dic.get_Item(b.FJBHLDKGPEO));
		}
	}

	public uint LMFLKLGDPKG;

	public uint FCKBHMEHCKK;

	private List<BOFOBHMNACH> NKGDBHCILKB = new List<BOFOBHMNACH>();

	private Dictionary<long, Animator> IGHEOBAAGNJ = new Dictionary<long, Animator>();

	private JPIBEPHOMCD HKOOHPHPEJH;

	private CCNHLBBPHCM FCMCHMNHCNH;

	public bool FMPHAGONONG;

	private JDJKBNCLDNN AMDENPJBNDF = JDJKBNCLDNN.None;

	private List<DCDGFNLILCJ> BLPDDCJLJIN = new List<DCDGFNLILCJ>();

	private Action ACOMHBOCJJH;

	public void DLOBFFLFBOI(BOFOBHMNACH KENJFFOBAGF)
	{
		NKGDBHCILKB.Add(KENJFFOBAGF);
		if (HKOOHPHPEJH == null)
		{
			HKOOHPHPEJH = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<JPIBEPHOMCD>();
			FCMCHMNHCNH = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<BGNNJEKBEJL>();
		}
	}

	private bool PHBFILDBMMK()
	{
		bool flag = false;
		for (int i = 0; i < 2; i++)
		{
			if (!FCMCHMNHCNH.BEPLNHDONMN(NKGDBHCILKB.get_Item(i).BHHDFGNPJGE.GPNEDNDNELJ))
			{
				flag = true;
			}
		}
		return !flag;
	}

	public DLGBJNLGMKC(uint NCBFACLCOGC, uint IHCHOJFOAAJ)
	{
		LMFLKLGDPKG = NCBFACLCOGC;
		FCKBHMEHCKK = IHCHOJFOAAJ;
	}

	public void NIJCKENBIHJ()
	{
		NKGDBHCILKB.Clear();
	}

	private BOFOBHMNACH NPGOECBIJKN(long IHCHOJFOAAJ)
	{
		foreach (BOFOBHMNACH item in NKGDBHCILKB)
		{
			if (item.GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public void OPGJJGADKEL()
	{
		if (NKGDBHCILKB.Count > 0)
		{
			JENDNDCPEOC CS_0024_003C_003E8__locals4 = new JENDNDCPEOC();
			List<uint> list = NKGDBHCILKB.get_Item(0).NFHMEOMJJGL(FCKBHMEHCKK);
			CS_0024_003C_003E8__locals4.dic = new Dictionary<uint, int>();
			for (int i = 0; i < list.Count; i++)
			{
				CS_0024_003C_003E8__locals4.dic.Add(list.get_Item(i), i);
			}
			NKGDBHCILKB.Sort((BOFOBHMNACH a, BOFOBHMNACH b) => CS_0024_003C_003E8__locals4.dic.get_Item(a.FJBHLDKGPEO).CompareTo(CS_0024_003C_003E8__locals4.dic.get_Item(b.FJBHLDKGPEO)));
		}
		for (int num = 0; num < NKGDBHCILKB.Count; num++)
		{
			NKGDBHCILKB.get_Item(num).EELMEFMIJCN((uint)num);
			if (NKGDBHCILKB.get_Item(num).GCHCBHBKPML && num != 0)
			{
				if (num == NKGDBHCILKB.Count - 1)
				{
					if (NKGDBHCILKB.Count > 1 && !LLJFDGICFEA(NKGDBHCILKB.get_Item(num), NKGDBHCILKB.get_Item(num - 1)))
					{
						FMPHAGONONG = true;
						break;
					}
				}
				else if (NKGDBHCILKB.Count > 2 && !LLJFDGICFEA(NKGDBHCILKB.get_Item(num), NKGDBHCILKB.get_Item(num - 1)))
				{
					FMPHAGONONG = true;
					break;
				}
			}
			FMPHAGONONG = false;
		}
	}

	public void Update()
	{
		if (AMDENPJBNDF == JDJKBNCLDNN.Running)
		{
			foreach (DCDGFNLILCJ item in BLPDDCJLJIN)
			{
				if (!item.EJDNGDNKGOK())
				{
					return;
				}
			}
			BLPDDCJLJIN.Clear();
			ACOMHBOCJJH?.Invoke();
			ACOMHBOCJJH = null;
		}
		LPPAJJGAGKC((PHBFILDBMMK() || FMPHAGONONG) ? JDJKBNCLDNN.Error : JDJKBNCLDNN.Idle);
	}

	private void LPPAJJGAGKC(JDJKBNCLDNN BLDCAGLHICC)
	{
		if (AMDENPJBNDF == BLDCAGLHICC)
		{
			return;
		}
		foreach (BOFOBHMNACH item in NKGDBHCILKB)
		{
			if (BLDCAGLHICC == JDJKBNCLDNN.Error)
			{
				if (!item.GCHCBHBKPML)
				{
					item.ODHFJABEONB(BLDCAGLHICC);
				}
			}
			else
			{
				item.ODHFJABEONB(BLDCAGLHICC);
			}
		}
		AMDENPJBNDF = BLDCAGLHICC;
	}

	public bool HGOFPJALDMF()
	{
		return AMDENPJBNDF == JDJKBNCLDNN.Running;
	}

	public bool CCAEILPGCID()
	{
		if (!PHBFILDBMMK())
		{
			return !FMPHAGONONG;
		}
		return false;
	}

	private JDJKBNCLDNN OBAJNFKKENH()
	{
		if (!FMPHAGONONG)
		{
			PHBFILDBMMK();
		}
		return JDJKBNCLDNN.Error;
	}

	public void CDDIIKKOFHM(IReadOnlyList<CPLDBCPDIDO> JNPKKNPHAOK, Action JJKNCOLEFOO)
	{
		if (!CCAEILPGCID())
		{
			JJKNCOLEFOO?.Invoke();
			return;
		}
		float gMLNMKJCLGK = 3.35f;
		if (DOIAAKIFOEE.AJMJMLOJEIL == DOIAAKIFOEE.JEIFNAKHAIM.BattleTwiceSpeed)
		{
			gMLNMKJCLGK = 3.3f;
		}
		else if (DOIAAKIFOEE.AJMJMLOJEIL == DOIAAKIFOEE.JEIFNAKHAIM.BattleThriceSpeed)
		{
			gMLNMKJCLGK = 3.5f;
		}
		BLPDDCJLJIN.Clear();
		ACOMHBOCJJH = JJKNCOLEFOO;
		foreach (CPLDBCPDIDO item in JNPKKNPHAOK)
		{
			HCMEGELGGDA hCMEGELGGDA = HKOOHPHPEJH.EPNMLFLMPJF(item.IEBJBCIMBDM);
			if (!hCMEGELGGDA.LADOMFNPHAO)
			{
				BLPDDCJLJIN.Add(hCMEGELGGDA.BEBAEGFKLFI(item, gMLNMKJCLGK));
			}
		}
		LPPAJJGAGKC(JDJKBNCLDNN.Running);
	}

	public void FAGHHFMMNLH()
	{
		OPGJJGADKEL();
		if (!FMPHAGONONG)
		{
			LPPAJJGAGKC(JDJKBNCLDNN.Idle);
		}
		else
		{
			LPPAJJGAGKC(JDJKBNCLDNN.Error);
		}
	}

	public bool LLJFDGICFEA(BOFOBHMNACH CDPGMELOBOD, BOFOBHMNACH NLOLBLLNCEK)
	{
		if (CDPGMELOBOD.GCHCBHBKPML)
		{
			int num = CDPGMELOBOD.COCLHGNNFOK();
			int num2 = ((num % 360 >= 0) ? (num % 360) : (num % 360 + 360));
			int num3 = NLOLBLLNCEK.COCLHGNNFOK();
			int num4 = ((num3 % 360 >= 0) ? (num3 % 360) : (num3 % 360 + 360));
			if (NLOLBLLNCEK.LHDBHFGNLEJ() == HDDFCIKLGMI.Normal)
			{
				return num2 == num4;
			}
			if (NLOLBLLNCEK.LHDBHFGNLEJ() == HDDFCIKLGMI.Left)
			{
				return num2 == num4 + 90;
			}
			return num2 == num4 - 90;
		}
		return true;
	}
}

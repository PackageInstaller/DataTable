using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DDMKOEDEEMA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AKJFBHIEOCD
	{
		public uint KOKKEMABOMA;

		public int CLAJAFLEIKJ;

		public List<ulong> FOOHLJKFGOH;

		public Action<List<ulong>> FFEFOLFDGBN;

		public AKJFBHIEOCD()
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

	private struct DBLABAIFEBB
	{
		public NJEDNGHNLKB BBIPLPPPFFN;

		public IIMIJKPMDCF JNEKBOOAMMN;

		public uint DMPHBCMIKDG;

		public bool JCEFFJLBOAA;

		public int FGJNLDPGLHB;

		public int NHPBMHOLNIJ;
	}

	[CompilerGenerated]
	private sealed class DKCHDHIPNJB
	{
		public DDMKOEDEEMA _003C_003E4__this;

		public int itemIndex;

		internal void GPBKMEBHAED()
		{
			_003C_003E4__this.DEAOBIKIEBF(itemIndex);
		}

		public DKCHDHIPNJB()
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

	private uint KOKKEMABOMA;

	private int CLAJAFLEIKJ;

	private Action<List<ulong>> FFEFOLFDGBN;

	private List<ulong> MEKJNBGGOHF;

	private readonly HashSet<ulong> FOOHLJKFGOH = new HashSet<ulong>();

	private readonly List<DBLABAIFEBB> GOMFHHFBMNN = new List<DBLABAIFEBB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController DGCPPIEOFKP;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Button LKGODIOEMCD;

	private Text ALECGJNLLNK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		LKGODIOEMCD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirmDisabled");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is AKJFBHIEOCD aKJFBHIEOCD)
		{
			KOKKEMABOMA = aKJFBHIEOCD.KOKKEMABOMA;
			CLAJAFLEIKJ = aKJFBHIEOCD.CLAJAFLEIKJ;
			MEKJNBGGOHF = aKJFBHIEOCD.FOOHLJKFGOH;
			FFEFOLFDGBN = aKJFBHIEOCD.FFEFOLFDGBN;
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject BPHHALPPCME) =>
		{
			DHKANLEIBBF();
		};
		MHCKECCEIAH.DCCGIKDBLPO(LKGODIOEMCD).onClick = (GameObject BPHHALPPCME) =>
		{
			GAMNANNEMOF();
		};
		if (DGCPPIEOFKP != null)
		{
			DGCPPIEOFKP.FNDPOPNPFMI = GKLOCCJHCMN;
			DGCPPIEOFKP.PLPAJEHLGFB = LONFKADMIAH;
		}
		HLJGLJDHNLF();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject BPHHALPPCME)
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

	private void GAMNANNEMOF()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018085));
	}

	private void CDFJCICFDIE()
	{
		FOOHLJKFGOH.Clear();
		if (CLAJAFLEIKJ <= 0)
		{
			return;
		}
		if (MEKJNBGGOHF == null)
		{
			int num = Math.Min(CLAJAFLEIKJ, GOMFHHFBMNN.Count);
			for (int i = 0; i < num; i++)
			{
				ulong num2 = ((GOMFHHFBMNN.get_Item(i).BBIPLPPPFFN != null) ? GOMFHHFBMNN.get_Item(i).BBIPLPPPFFN.MEGFONCMLPG : 0);
				if (num2 != 0L)
				{
					FOOHLJKFGOH.Add(num2);
				}
			}
			return;
		}
		HashSet<ulong> hashSet = new HashSet<ulong>(MEKJNBGGOHF);
		for (int j = 0; j < GOMFHHFBMNN.Count; j++)
		{
			if (FOOHLJKFGOH.Count >= CLAJAFLEIKJ)
			{
				break;
			}
			ulong num3 = ((GOMFHHFBMNN.get_Item(j).BBIPLPPPFFN != null) ? GOMFHHFBMNN.get_Item(j).BBIPLPPPFFN.MEGFONCMLPG : 0);
			if (num3 != 0L && hashSet.Contains(num3))
			{
				FOOHLJKFGOH.Add(num3);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KIKGMCFNCCN()
	{
		bool flag = CLAJAFLEIKJ > 0 && FOOHLJKFGOH.Count >= CLAJAFLEIKJ;
		AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(flag);
		LKGODIOEMCD.transform.parent.KJKHOEOBEPE(!flag);
		string text = FOOHLJKFGOH.Count.ToString();
		if (FOOHLJKFGOH.Count < CLAJAFLEIKJ)
		{
			text = "<color=#FF6637>" + text + "</color>";
		}
		string arg = HOMJKCMHFCE.OEFJKLGKDEC(2018087);
		ALECGJNLLNK.text = $"{arg}  ({text}/{CLAJAFLEIKJ})";
	}

	public DDMKOEDEEMA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void GKOIGODOEPP(GameObject BPHHALPPCME)
	{
		GAMNANNEMOF();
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

	private void GKLOCCJHCMN(LoopGridViewItem HPPBJHDCLJE)
	{
		HPPBJHDCLJE.DMLAAAJAFLL = new OADJNMMFDII(HPPBJHDCLJE.HEBBAPGFALO);
	}

	protected override void FALCDMCOLAO()
	{
		if (DGCPPIEOFKP != null)
		{
			DGCPPIEOFKP.FNDPOPNPFMI = null;
			DGCPPIEOFKP.PLPAJEHLGFB = null;
			DGCPPIEOFKP.NDHGHLJMJKB = 0;
		}
		GOMFHHFBMNN.Clear();
		FOOHLJKFGOH.Clear();
		FFEFOLFDGBN = null;
		base.FALCDMCOLAO();
	}

	private void DHKANLEIBBF()
	{
		if (CLAJAFLEIKJ <= 0 || FOOHLJKFGOH.Count < CLAJAFLEIKJ)
		{
			return;
		}
		List<ulong> list = new List<ulong>(CLAJAFLEIKJ);
		for (int i = 0; i < GOMFHHFBMNN.Count; i++)
		{
			ulong num = ((GOMFHHFBMNN.get_Item(i).BBIPLPPPFFN != null) ? GOMFHHFBMNN.get_Item(i).BBIPLPPPFFN.MEGFONCMLPG : 0);
			if (num != 0L && FOOHLJKFGOH.Contains(num))
			{
				list.Add(num);
			}
		}
		FFEFOLFDGBN?.Invoke(list);
		OBBAHOMKLNP();
	}

	public static void EFBHMJPKEEN(uint PNNMKIICJPD, int CLAJAFLEIKJ, List<ulong> MEKJNBGGOHF, IList<BMJKLEPDHBI> DMBANKANKKK)
	{
		if (PNNMKIICJPD == 0 || CLAJAFLEIKJ <= 0 || DMBANKANKKK == null)
		{
			return;
		}
		List<DBLABAIFEBB> list = new List<DBLABAIFEBB>();
		CGPNBCEIDFD(PNNMKIICJPD, list);
		list.Sort(FGLPOGKJFMG);
		List<DBLABAIFEBB> list2 = new List<DBLABAIFEBB>(CLAJAFLEIKJ);
		if (MEKJNBGGOHF != null && MEKJNBGGOHF.Count > 0)
		{
			HashSet<ulong> hashSet = new HashSet<ulong>(MEKJNBGGOHF);
			for (int i = 0; i < list.Count; i++)
			{
				if (list2.Count >= CLAJAFLEIKJ)
				{
					break;
				}
				ulong num = ((list.get_Item(i).BBIPLPPPFFN != null) ? list.get_Item(i).BBIPLPPPFFN.MEGFONCMLPG : 0);
				if (num != 0L && hashSet.Contains(num))
				{
					list2.Add(list.get_Item(i));
				}
			}
		}
		if (list2.Count < CLAJAFLEIKJ)
		{
			HashSet<ulong> hashSet2 = new HashSet<ulong>();
			for (int j = 0; j < list2.Count; j++)
			{
				ulong num2 = ((list2.get_Item(j).BBIPLPPPFFN != null) ? list2.get_Item(j).BBIPLPPPFFN.MEGFONCMLPG : 0);
				if (num2 != 0L)
				{
					hashSet2.Add(num2);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (list2.Count >= CLAJAFLEIKJ)
				{
					break;
				}
				ulong num3 = ((list.get_Item(k).BBIPLPPPFFN != null) ? list.get_Item(k).BBIPLPPPFFN.MEGFONCMLPG : 0);
				if (num3 != 0L && !hashSet2.Contains(num3))
				{
					list2.Add(list.get_Item(k));
				}
			}
		}
		if (list2.Count != CLAJAFLEIKJ)
		{
			return;
		}
		for (int l = 0; l < list2.Count; l++)
		{
			NJEDNGHNLKB bBIPLPPPFFN = list2.get_Item(l).BBIPLPPPFFN;
			if (bBIPLPPPFFN == null || bBIPLPPPFFN.MEGFONCMLPG == 0L)
			{
				return;
			}
		}
		for (int m = 0; m < list2.Count; m++)
		{
			NJEDNGHNLKB bBIPLPPPFFN2 = list2.get_Item(m).BBIPLPPPFFN;
			DMBANKANKKK.Add(new BMJKLEPDHBI
			{
				NLCEOGLCJCH = list2.get_Item(m).JNEKBOOAMMN,
				ALPBFMIOKNP = bBIPLPPPFFN2.MEGFONCMLPG,
				DMPHBCMIKDG = list2.get_Item(m).DMPHBCMIKDG,
				PLOJGEPEHHL = 1u
			});
		}
	}

	private static void CGPNBCEIDFD(uint PNNMKIICJPD, List<DBLABAIFEBB> PLDNADKNAIA)
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		int CJNEODFGAGP = 0;
		IJPOHLEABLN(mHJIIPMGNOD.HPEGFJANGJD, IIMIJKPMDCF.PlayerStorage, PNNMKIICJPD, PLDNADKNAIA, ref CJNEODFGAGP);
		IJPOHLEABLN(mHJIIPMGNOD.BHKAGMELBKC, IIMIJKPMDCF.PlayerAttachmentStorage, PNNMKIICJPD, PLDNADKNAIA, ref CJNEODFGAGP);
		IJPOHLEABLN(mHJIIPMGNOD.DBHFPEFLLHG, IIMIJKPMDCF.PlayerBag, PNNMKIICJPD, PLDNADKNAIA, ref CJNEODFGAGP);
	}

	private static void IJPOHLEABLN(IList<JIBNNNKHFIB> NFKHNKCGMMP, IIMIJKPMDCF NMPOIDPIJLB, uint PNNMKIICJPD, List<DBLABAIFEBB> PLDNADKNAIA, ref int CJNEODFGAGP)
	{
		if (NFKHNKCGMMP == null)
		{
			return;
		}
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			NJEDNGHNLKB nJEDNGHNLKB = NFKHNKCGMMP.get_Item(i)?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA == PNNMKIICJPD && nJEDNGHNLKB.PLOJGEPEHHL > 0)
			{
				int num = nJEDNGHNLKB.JDCCMEEPBMJ();
				int num2 = nJEDNGHNLKB.JIJPHBCMPGO();
				PLDNADKNAIA.Add(new DBLABAIFEBB
				{
					BBIPLPPPFFN = nJEDNGHNLKB,
					JNEKBOOAMMN = NMPOIDPIJLB,
					DMPHBCMIKDG = (uint)i,
					JCEFFJLBOAA = (num2 > 0 && num >= 0 && num <= num2),
					FGJNLDPGLHB = num,
					NHPBMHOLNIJ = CJNEODFGAGP++
				});
			}
		}
	}

	private static int FGLPOGKJFMG(DBLABAIFEBB ACCGGGPIHAM, DBLABAIFEBB FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.JCEFFJLBOAA != FMDHHEJLPML.JCEFFJLBOAA)
		{
			if (!ACCGGGPIHAM.JCEFFJLBOAA)
			{
				return 1;
			}
			return -1;
		}
		if (ACCGGGPIHAM.JCEFFJLBOAA && ACCGGGPIHAM.FGJNLDPGLHB != FMDHHEJLPML.FGJNLDPGLHB)
		{
			return ACCGGGPIHAM.FGJNLDPGLHB.CompareTo(FMDHHEJLPML.FGJNLDPGLHB);
		}
		return ACCGGGPIHAM.NHPBMHOLNIJ.CompareTo(FMDHHEJLPML.NHPBMHOLNIJ);
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject BPHHALPPCME)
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

	private void DEAOBIKIEBF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= GOMFHHFBMNN.Count || GOMFHHFBMNN.get_Item(JFDBEBMJNEE).BBIPLPPPFFN == null)
		{
			return;
		}
		ulong num = GOMFHHFBMNN.get_Item(JFDBEBMJNEE).BBIPLPPPFFN.MEGFONCMLPG;
		if (num == 0L)
		{
			return;
		}
		if (FOOHLJKFGOH.Contains(num))
		{
			FOOHLJKFGOH.Remove(num);
		}
		else
		{
			if (FOOHLJKFGOH.Count >= CLAJAFLEIKJ)
			{
				return;
			}
			FOOHLJKFGOH.Add(num);
		}
		if (DGCPPIEOFKP != null)
		{
			DGCPPIEOFKP.OOBMAFNFHCM(JFDBEBMJNEE);
		}
		KIKGMCFNCCN();
	}

	private void HLJGLJDHNLF()
	{
		GOMFHHFBMNN.Clear();
		if (KOKKEMABOMA != 0)
		{
			CGPNBCEIDFD(KOKKEMABOMA, GOMFHHFBMNN);
		}
		GOMFHHFBMNN.Sort(FGLPOGKJFMG);
		CDFJCICFDIE();
		KIKGMCFNCCN();
		if (!(DGCPPIEOFKP == null))
		{
			DGCPPIEOFKP.NDHGHLJMJKB = GOMFHHFBMNN.Count;
			DGCPPIEOFKP.OOBMAFNFHCM();
			if (GOMFHHFBMNN.Count > 0)
			{
				DGCPPIEOFKP.ABIEAFHLELM = 1f;
			}
		}
	}

	[CompilerGenerated]
	private void MOCAPGKPBPK(GameObject BPHHALPPCME)
	{
		DHKANLEIBBF();
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		DKCHDHIPNJB CS_0024_003C_003E8__locals4 = new DKCHDHIPNJB();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (HPPBJHDCLJE.DMLAAAJAFLL is OADJNMMFDII oADJNMMFDII && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GOMFHHFBMNN.Count)
		{
			DBLABAIFEBB dBLABAIFEBB = GOMFHHFBMNN.get_Item(JFDBEBMJNEE);
			CS_0024_003C_003E8__locals4.itemIndex = JFDBEBMJNEE;
			bool aEGBDPPNNHC = dBLABAIFEBB.BBIPLPPPFFN != null && FOOHLJKFGOH.Contains(dBLABAIFEBB.BBIPLPPPFFN.MEGFONCMLPG);
			oADJNMMFDII.PKBKGFGNFBL(dBLABAIFEBB.BBIPLPPPFFN, aEGBDPPNNHC, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.DEAOBIKIEBF(CS_0024_003C_003E8__locals4.itemIndex);
			});
		}
	}

	[CompilerGenerated]
	private void NPONELLBBMF(GameObject BPHHALPPCME)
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
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class JJCICNFLNMA
{
	private sealed class MEDODOCDCDB
	{
		public long OCEDFOJPDOB;

		public uint EEIHHPDOLBF;

		public int GLPNIJAHMOE;

		public int GPJHINEIGFN;

		public HIHIFAFGBPG AGFIKNHOFOB;

		public float OCFFEBIJCPL;

		public MEDODOCDCDB()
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

	private sealed class PFACGJHJMPC
	{
		public float OCFFEBIJCPL;

		public bool CGLBKAOEDLC;

		public int KPPMHPDJMIM = -1;

		public uint ADBENEHBPHM;

		public HIHIFAFGBPG AGFIKNHOFOB;
	}

	[CompilerGenerated]
	private sealed class OOOFAFDGKIE
	{
		public JJCICNFLNMA _003C_003E4__this;

		public MNIPMAJMEDJ dataCtrl;

		public OOOFAFDGKIE()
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
	private sealed class DNEDJLAODDK
	{
		public uint itemId;

		public OOOFAFDGKIE CS_0024_003C_003E8__locals1;

		internal void NNJMMKMOFHL(int errorCode)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CGFJPNOKFNM(CS_0024_003C_003E8__locals1.dataCtrl, itemId, errorCode);
		}

		public DNEDJLAODDK()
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

	private const float JDBDFFIMMBK = 5f;

	private readonly Dictionary<int, MEDODOCDCDB> LENAJFAFKEM = new Dictionary<int, MEDODOCDCDB>();

	private readonly Dictionary<uint, PFACGJHJMPC> EJAJCJFCKDC = new Dictionary<uint, PFACGJHJMPC>();

	private readonly HashSet<int> FOGMCOIFPCN = new HashSet<int>();

	private readonly List<IKLFLDNFNEF> HAFONGICNOC = new List<IKLFLDNFNEF>();

	private Func<int, HIHIFAFGBPG, FPMEMJGMAJF, bool> NEKLENDBONO;

	public void DLJAACGAIHP()
	{
		BHFJEOOGDDK.DIDMDJHKFGF.KPOBJBNKLJP();
	}

	private void OHLOEGODPDG(int JHEDMNCMIJJ, long EAABEFLHINP)
	{
		if (LENAJFAFKEM.TryGetValue(JHEDMNCMIJJ, out var value) && value.OCEDFOJPDOB == EAABEFLHINP)
		{
			LENAJFAFKEM.Remove(JHEDMNCMIJJ);
		}
	}

	private static OICLOEOFAIC GOFHOHHCGMK()
	{
		return DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.IANCPPGHFHE;
	}

	private void HPGLPMFJFFD(uint KOKKEMABOMA)
	{
		if (EJAJCJFCKDC.TryGetValue(KOKKEMABOMA, out var value))
		{
			if (value.KPPMHPDJMIM >= 0)
			{
				FOGMCOIFPCN.Remove(value.KPPMHPDJMIM);
			}
			EJAJCJFCKDC.Remove(KOKKEMABOMA);
		}
	}

	public void DIJGLNENFNF()
	{
		BHFJEOOGDDK.EJDDOCIFCPO.KPOBJBNKLJP();
	}

	public void EGGLLANPOLE(MNIPMAJMEDJ OOBAGENFGBB)
	{
		INDKDOMMHDL();
		if (LENAJFAFKEM.Count > 0)
		{
			KFPAMDKEAOP(OOBAGENFGBB);
		}
		OGKCAJBAGAJ(OOBAGENFGBB);
		NGBCCJJBPIC(OOBAGENFGBB);
	}

	public bool PDGMMFKBKDH(MNIPMAJMEDJ OOBAGENFGBB, uint KOKKEMABOMA)
	{
		HIHIFAFGBPG OEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
		if (OOBAGENFGBB == null || EJAJCJFCKDC.ContainsKey(KOKKEMABOMA) || OOBAGENFGBB.EAADLLMIFJM(KOKKEMABOMA, FOGMCOIFPCN, out var JHEDMNCMIJJ, out var OEDJAIAEONJ2) != JIBKDGBOLCD.Ready || !OOBAGENFGBB.GNFKABCONJI(JHEDMNCMIJJ, out OEDJAIAEONJ) || !OOBAGENFGBB.FFJGICEFCIA(JHEDMNCMIJJ, OEDJAIAEONJ2, out var HGLHDPELNPL) || !HGLHDPELNPL)
		{
			return false;
		}
		GAAAIFEDHHI(JHEDMNCMIJJ, OEDJAIAEONJ2, OOBAGENFGBB.LCCIKPOOPAF());
		BLFNOFPEFDI(JHEDMNCMIJJ, OEDJAIAEONJ);
		EBLFAAPMEPG();
		return true;
	}

	public void GAAAIFEDHHI(int JHEDMNCMIJJ, HIHIFAFGBPG OEDJAIAEONJ, int POPHCCGNKDI)
	{
		OICLOEOFAIC oICLOEOFAIC = GOFHOHHCGMK();
		if (oICLOEOFAIC != null)
		{
			OICLOEOFAIC.GMINLADIIJL gMINLADIIJL = DIPOFELIHGA(JHEDMNCMIJJ, POPHCCGNKDI);
			if (gMINLADIIJL != OICLOEOFAIC.GMINLADIIJL.None)
			{
				oICLOEOFAIC.MBKJMCHIMMD(gMINLADIIJL, 0L, OEDJAIAEONJ.KOKKEMABOMA);
			}
		}
	}

	public void LBDMOBCDADP()
	{
		BHFJEOOGDDK.CDJMABNCJGJ.KPOBJBNKLJP();
		BHFJEOOGDDK.BFBIGBECFIO.KPOBJBNKLJP();
		HMOPJNMENCB();
	}

	private void CGFJPNOKFNM(MNIPMAJMEDJ OOBAGENFGBB, uint KOKKEMABOMA, int JENJHNLHGFO)
	{
		if (JENJHNLHGFO != -1000001)
		{
			HPGLPMFJFFD(KOKKEMABOMA);
			NGBCCJJBPIC(OOBAGENFGBB);
		}
		else
		{
			OGKCAJBAGAJ(OOBAGENFGBB);
		}
	}

	public void GEDENDLEKLD(Func<int, HIHIFAFGBPG, FPMEMJGMAJF, bool> ADMJCCANIED)
	{
		NEKLENDBONO = ADMJCCANIED;
	}

	public void POHAAFAEIGC(MNIPMAJMEDJ OOBAGENFGBB, long FJLPDJOIEAI)
	{
		if (FJLPDJOIEAI <= 0)
		{
			return;
		}
		OICLOEOFAIC oICLOEOFAIC = GOFHOHHCGMK();
		if (oICLOEOFAIC != null && oICLOEOFAIC.IGLHLMKCOCJ != OICLOEOFAIC.GMINLADIIJL.None)
		{
			int num = JIAPCIMLHDB(oICLOEOFAIC.IGLHLMKCOCJ, OOBAGENFGBB.LCCIKPOOPAF());
			if (num >= 0 && OOBAGENFGBB.GNFKABCONJI(num, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && OOBAGENFGBB.LKJDGJLBFOC(FJLPDJOIEAI, out var OEDJAIAEONJ2) && OEDJAIAEONJ2.KOKKEMABOMA == OEDJAIAEONJ.KOKKEMABOMA && OOBAGENFGBB.DENFFFGGLFF(FJLPDJOIEAI, out var CHKEMPKIOCP, out var MFKPKHGPOCK) && CHKEMPKIOCP == IFMPPNOEGIK.Backpack)
			{
				INDKDOMMHDL();
				LENAJFAFKEM.set_Item(num, new MEDODOCDCDB
				{
					OCEDFOJPDOB = FJLPDJOIEAI,
					EEIHHPDOLBF = OEDJAIAEONJ.IMMJDDPMPDO,
					GLPNIJAHMOE = OEDJAIAEONJ2.INBEPFFJIJG,
					GPJHINEIGFN = MFKPKHGPOCK,
					AGFIKNHOFOB = OEDJAIAEONJ,
					OCFFEBIJCPL = Time.unscaledTime + 5f
				});
			}
		}
	}

	public void JLDDKOAJMIB(MNIPMAJMEDJ OOBAGENFGBB)
	{
		OOBAGENFGBB.GNBPCLFKHOE();
		LPJAFAACCED(OOBAGENFGBB);
		BHFJEOOGDDK.PEMFMLEEJDL.KPOBJBNKLJP();
		EBLFAAPMEPG();
	}

	private static int JIAPCIMLHDB(OICLOEOFAIC.GMINLADIIJL GJNHNHOHALC, int POPHCCGNKDI)
	{
		int num = (int)(GJNHNHOHALC - 1);
		if (num < 0 || num >= POPHCCGNKDI)
		{
			return -1;
		}
		return num;
	}

	public void FENGCPNDDMN(int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK)
	{
		if (BGDOLMNJGOA >= 0 && KMGKMBGJOCK != LCBANOFJPJE.None)
		{
			BHFJEOOGDDK.CFJHOLLCAJI.KPOBJBNKLJP(BGDOLMNJGOA, KMGKMBGJOCK);
		}
	}

	public void LPJAFAACCED(MNIPMAJMEDJ OOBAGENFGBB)
	{
		int num = OOBAGENFGBB.LCCIKPOOPAF();
		for (int i = 0; i < num; i++)
		{
			GAAAIFEDHHI(i, OOBAGENFGBB.BKOBNJGOFMI(i), num);
		}
	}

	private void HMOPJNMENCB()
	{
		if (HAFONGICNOC.Count != 0)
		{
			IKLFLDNFNEF[] array = HAFONGICNOC.ToArray();
			HAFONGICNOC.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				BHFJEOOGDDK.LGIMMOIAEJC.KPOBJBNKLJP(array[i]);
			}
		}
	}

	private void AIIEANHEMPL()
	{
		if (EJAJCJFCKDC.Count == 0)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		List<uint> list = new List<uint>(EJAJCJFCKDC.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			if (EJAJCJFCKDC.TryGetValue(num, out var value) && unscaledTime >= value.OCFFEBIJCPL)
			{
				HPGLPMFJFFD(num);
			}
		}
	}

	public void CAOEOKHOKBJ(long FJLPDJOIEAI)
	{
		if (FJLPDJOIEAI <= 0 || LENAJFAFKEM.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(LENAJFAFKEM.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int key = list.get_Item(i);
			if (LENAJFAFKEM.TryGetValue(key, out var value) && value.OCEDFOJPDOB == FJLPDJOIEAI)
			{
				LENAJFAFKEM.Remove(key);
			}
		}
	}

	private static OICLOEOFAIC.GMINLADIIJL DIPOFELIHGA(int JHEDMNCMIJJ, int POPHCCGNKDI)
	{
		if (JHEDMNCMIJJ < 0 || JHEDMNCMIJJ >= POPHCCGNKDI)
		{
			return OICLOEOFAIC.GMINLADIIJL.None;
		}
		return (OICLOEOFAIC.GMINLADIIJL)(JHEDMNCMIJJ + 1);
	}

	public void INCIGDOHMLA(MNIPMAJMEDJ OOBAGENFGBB)
	{
		OOBAGENFGBB.GNBPCLFKHOE();
		LPJAFAACCED(OOBAGENFGBB);
		BHFJEOOGDDK.JCLKIFIJIJN.KPOBJBNKLJP();
		EBLFAAPMEPG();
	}

	private void OGKCAJBAGAJ(MNIPMAJMEDJ OOBAGENFGBB)
	{
		if (OOBAGENFGBB == null || EJAJCJFCKDC.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>(EJAJCJFCKDC.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			if (EJAJCJFCKDC.TryGetValue(num, out var value) && value.CGLBKAOEDLC && value.KPPMHPDJMIM >= 0 && OOBAGENFGBB.GNFKABCONJI(value.KPPMHPDJMIM, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && OEDJAIAEONJ.KOKKEMABOMA == value.ADBENEHBPHM)
			{
				BLFNOFPEFDI(value.KPPMHPDJMIM, value.AGFIKNHOFOB);
				HPGLPMFJFFD(num);
			}
		}
	}

	public void IIGLPPAFNIC(int BGDOLMNJGOA, IReadOnlyList<LCBANOFJPJE> AFADNNPCCOB)
	{
		if (AFADNNPCCOB != null)
		{
			for (int i = 0; i < AFADNNPCCOB.Count; i++)
			{
				FENGCPNDDMN(BGDOLMNJGOA, AFADNNPCCOB.get_Item(i));
			}
		}
	}

	public void NMLBKHIBCHC(int JHEDMNCMIJJ)
	{
		LENAJFAFKEM.Remove(JHEDMNCMIJJ);
	}

	private void INDKDOMMHDL()
	{
		if (LENAJFAFKEM.Count == 0)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		List<int> list = new List<int>(LENAJFAFKEM.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int key = list.get_Item(i);
			if (LENAJFAFKEM.TryGetValue(key, out var value) && unscaledTime >= value.OCFFEBIJCPL)
			{
				LENAJFAFKEM.Remove(key);
			}
		}
	}

	public void ABJPHGNCBMP(MNIPMAJMEDJ OOBAGENFGBB, IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (MFKPKHGPOCK >= 0)
		{
			bool flag = OOBAGENFGBB.GNBPCLFKHOE();
			LPJAFAACCED(OOBAGENFGBB);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
			BHFJEOOGDDK.GAANNDBMILB.KPOBJBNKLJP(CHKEMPKIOCP, MFKPKHGPOCK, ABPIIJDOEPO);
			if (flag || CHKEMPKIOCP == IFMPPNOEGIK.Backpack)
			{
				EBLFAAPMEPG();
			}
		}
	}

	public void EBLFAAPMEPG()
	{
		BHFJEOOGDDK.BFBIGBECFIO.KPOBJBNKLJP();
		HMOPJNMENCB();
	}

	public void GBAJPOGPCLG()
	{
		BHFJEOOGDDK.PEMFMLEEJDL.KPOBJBNKLJP();
		BHFJEOOGDDK.EJDDOCIFCPO.KPOBJBNKLJP();
		BHFJEOOGDDK.BFBIGBECFIO.KPOBJBNKLJP();
		HMOPJNMENCB();
	}

	public void CGFHBJPMIHB(int MFKPKHGPOCK)
	{
		BHFJEOOGDDK.DOBHJJPLMMK.KPOBJBNKLJP(MFKPKHGPOCK);
	}

	private void NGBCCJJBPIC(MNIPMAJMEDJ OOBAGENFGBB)
	{
		OOOFAFDGKIE oOOFAFDGKIE = new OOOFAFDGKIE();
		oOOFAFDGKIE._003C_003E4__this = this;
		oOOFAFDGKIE.dataCtrl = OOBAGENFGBB;
		if (oOOFAFDGKIE.dataCtrl == null || EJAJCJFCKDC.Count == 0)
		{
			return;
		}
		AIIEANHEMPL();
		List<uint> list = new List<uint>(EJAJCJFCKDC.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			DNEDJLAODDK CS_0024_003C_003E8__locals11 = new DNEDJLAODDK();
			CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = oOOFAFDGKIE;
			CS_0024_003C_003E8__locals11.itemId = list.get_Item(i);
			if (!EJAJCJFCKDC.TryGetValue(CS_0024_003C_003E8__locals11.itemId, out var value))
			{
				continue;
			}
			JIBKDGBOLCD jIBKDGBOLCD = CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.dataCtrl.EAADLLMIFJM(CS_0024_003C_003E8__locals11.itemId, FOGMCOIFPCN, out var JHEDMNCMIJJ, out var OEDJAIAEONJ);
			if (jIBKDGBOLCD == JIBKDGBOLCD.Rejected)
			{
				HPGLPMFJFFD(CS_0024_003C_003E8__locals11.itemId);
			}
			else if (!value.CGLBKAOEDLC && jIBKDGBOLCD == JIBKDGBOLCD.Ready)
			{
				value.CGLBKAOEDLC = true;
				value.KPPMHPDJMIM = JHEDMNCMIJJ;
				value.ADBENEHBPHM = OEDJAIAEONJ.KOKKEMABOMA;
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.dataCtrl.GNFKABCONJI(JHEDMNCMIJJ, out value.AGFIKNHOFOB);
				FOGMCOIFPCN.Add(JHEDMNCMIJJ);
				if (NEKLENDBONO == null || !NEKLENDBONO(JHEDMNCMIJJ, OEDJAIAEONJ, (int errorCode) =>
				{
					CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.CGFJPNOKFNM(CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.dataCtrl, CS_0024_003C_003E8__locals11.itemId, errorCode);
				}))
				{
					HPGLPMFJFFD(CS_0024_003C_003E8__locals11.itemId);
				}
			}
		}
	}

	private void BLFNOFPEFDI(int JHEDMNCMIJJ, HIHIFAFGBPG JOBGLOJBABF)
	{
		if (JHEDMNCMIJJ < 0)
		{
			return;
		}
		for (int i = 0; i < HAFONGICNOC.Count; i++)
		{
			if (HAFONGICNOC.get_Item(i).KKGEHCPMFDC.DMPHBCMIKDG == JHEDMNCMIJJ)
			{
				return;
			}
		}
		HAFONGICNOC.Add(new IKLFLDNFNEF(new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
			DMPHBCMIKDG = JHEDMNCMIJJ
		}, NNECEICMGNO: true, JOBGLOJBABF));
	}

	public void OLHMOPNGLOC(MNIPMAJMEDJ OOBAGENFGBB, uint KOKKEMABOMA)
	{
		if (OOBAGENFGBB == null || KOKKEMABOMA == 0)
		{
			return;
		}
		AIIEANHEMPL();
		if (EJAJCJFCKDC.TryGetValue(KOKKEMABOMA, out var value))
		{
			if (!value.CGLBKAOEDLC)
			{
				value.OCFFEBIJCPL = Time.unscaledTime + 5f;
			}
		}
		else
		{
			EJAJCJFCKDC.Add(KOKKEMABOMA, new PFACGJHJMPC
			{
				OCFFEBIJCPL = Time.unscaledTime + 5f
			});
		}
		NGBCCJJBPIC(OOBAGENFGBB);
	}

	private void KFPAMDKEAOP(MNIPMAJMEDJ OOBAGENFGBB)
	{
		List<int> list = new List<int>(LENAJFAFKEM.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			if (!LENAJFAFKEM.TryGetValue(num, out var value))
			{
				continue;
			}
			OOBAGENFGBB.GNFKABCONJI(num, out var OEDJAIAEONJ);
			HIHIFAFGBPG OEDJAIAEONJ2;
			if (OEDJAIAEONJ.AFFJPPPMDLD && OEDJAIAEONJ.KOKKEMABOMA != value.EEIHHPDOLBF)
			{
				BLFNOFPEFDI(num, value.AGFIKNHOFOB);
				LENAJFAFKEM.Remove(num);
			}
			else if (OOBAGENFGBB.LKJDGJLBFOC(value.OCEDFOJPDOB, out OEDJAIAEONJ2) && OEDJAIAEONJ2.AFFJPPPMDLD)
			{
				if (OEDJAIAEONJ2.INBEPFFJIJG < value.GLPNIJAHMOE)
				{
					BHFJEOOGDDK.LGIMMOIAEJC.KPOBJBNKLJP(new IKLFLDNFNEF(new EKOFJMJNECE
					{
						ENADOCEEBKN = AEMMAGNNCEO.MainBag,
						DMPHBCMIKDG = value.GPJHINEIGFN
					}, NNECEICMGNO: true, value.AGFIKNHOFOB));
					BLFNOFPEFDI(num, value.AGFIKNHOFOB);
					LENAJFAFKEM.Remove(num);
				}
				else if (!OEDJAIAEONJ.AFFJPPPMDLD)
				{
					LENAJFAFKEM.Remove(num);
				}
			}
			else
			{
				BLFNOFPEFDI(num, value.AGFIKNHOFOB);
				LENAJFAFKEM.Remove(num);
			}
		}
	}

	public void EJFGGCMCBLK()
	{
		LENAJFAFKEM.Clear();
		EJAJCJFCKDC.Clear();
		FOGMCOIFPCN.Clear();
		HAFONGICNOC.Clear();
	}
}

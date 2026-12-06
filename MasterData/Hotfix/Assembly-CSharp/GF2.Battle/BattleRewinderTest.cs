using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Battle;

public class BattleRewinderTest : MonoBehaviour
{
	private bool MFDFNPFFGCB;

	private MHNFOAMPANH OFENJNLCMIF;

	private bool OPLDADGIBBF;

	public int Count;

	public int Index;

	private bool FCPBMNIGLBI;

	public string GNFCOGGNDKE => $"当前存档{Index + 1} / 总存档数{Count}";

	private void FNLOGFGLAKM()
	{
		MFDFNPFFGCB = true;
	}

	[CompilerGenerated]
	private void PEAGCEFEMLK()
	{
		Count = OFENJNLCMIF.MNCHPOIGCFG;
		Index = OFENJNLCMIF.MINCOOPPMND;
		OFENJNLCMIF = null;
	}

	private void GFJECEEFECJ()
	{
		OPLDADGIBBF = true;
	}

	private bool KALBDICFNBP()
	{
		return Index >= Count - 1;
	}

	private void BPNKIHNBAED(MHNFOAMPANH BBGEAJDJGMJ)
	{
		OFENJNLCMIF = BBGEAJDJGMJ;
		Count = BBGEAJDJGMJ.MNCHPOIGCFG;
		Index = BBGEAJDJGMJ.MINCOOPPMND;
	}

	private void PKNKELPGNKM(int OGDJMLEPNMA)
	{
		OFENJNLCMIF?.PKNKELPGNKM(OGDJMLEPNMA, () =>
		{
			Count = OFENJNLCMIF.MNCHPOIGCFG;
			Index = OFENJNLCMIF.MINCOOPPMND;
		});
	}

	private void KOEODCJFJFN()
	{
		PKNKELPGNKM(Index - 1);
	}

	private bool OJCFAOEFNPO()
	{
		return Index <= 0;
	}

	private void Update()
	{
		if (MFDFNPFFGCB)
		{
			Singleton<HPBJMNKEBKL>.Instance.CAHMCGHBHOM(BPNKIHNBAED);
			MFDFNPFFGCB = false;
		}
		if (OPLDADGIBBF)
		{
			OPLDADGIBBF = false;
			HPBJMNKEBKL.DNKBFHFCBEJ.AJKGDOEHCON();
		}
		if (FCPBMNIGLBI)
		{
			FCPBMNIGLBI = false;
			HPBJMNKEBKL.DNKBFHFCBEJ.AMKHGNBFLJD();
		}
	}

	private void KHHAIAPMDAF()
	{
		OFENJNLCMIF?.KHHAIAPMDAF();
		OFENJNLCMIF = null;
	}

	private bool PBOKLHOGIGG()
	{
		return OFENJNLCMIF != null;
	}

	private void IFKKDMHOMGO()
	{
		FCPBMNIGLBI = true;
	}

	private void KEDKDBNFCJF()
	{
		PKNKELPGNKM(Index + 1);
	}

	public BattleRewinderTest()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void FLKHFKCODLD()
	{
		OFENJNLCMIF?.FLKHFKCODLD(() =>
		{
			Count = OFENJNLCMIF.MNCHPOIGCFG;
			Index = OFENJNLCMIF.MINCOOPPMND;
			OFENJNLCMIF = null;
		});
	}

	[CompilerGenerated]
	private void NHGHFNBGNMC()
	{
		Count = OFENJNLCMIF.MNCHPOIGCFG;
		Index = OFENJNLCMIF.MINCOOPPMND;
	}

	private void JFGLAIOEFKA()
	{
		OFENJNLCMIF = HPBJMNKEBKL.DNKBFHFCBEJ.IEGKKLDIBID();
		if (OFENJNLCMIF != null)
		{
			Index = OFENJNLCMIF.MINCOOPPMND;
			Count = OFENJNLCMIF.MNCHPOIGCFG;
		}
	}
}

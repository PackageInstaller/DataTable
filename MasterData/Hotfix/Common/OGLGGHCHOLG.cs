using System;
using System.Runtime.CompilerServices;

public struct OGLGGHCHOLG : IEquatable<OGLGGHCHOLG>
{
	public enum JMDCJDPOLLM : byte
	{
		SINGLE,
		GENERIC_OBJECT,
		TABLE_DATA,
		PB_OBJECT,
		GRID_OBJECT
	}

	public static OGLGGHCHOLG GFCEJIIKLAD = new OGLGGHCHOLG(JMDCJDPOLLM.SINGLE, -1L, 0);

	public static OGLGGHCHOLG EKFGGKADCED = new OGLGGHCHOLG(JMDCJDPOLLM.SINGLE, 0L, 0);

	public int OBNIGNBCFLG;

	public ushort HLIOCEBEBPA;

	public JMDCJDPOLLM NLCEOGLCJCH;

	public override int GetHashCode()
	{
		return ((int)NLCEOGLCJCH * 397) ^ OBNIGNBCFLG.GetHashCode();
	}

	public OGLGGHCHOLG(JMDCJDPOLLM PAPJDGEPNMB, long OCCJCKJDFNO, ushort OICKGKPMONH)
	{
		NLCEOGLCJCH = PAPJDGEPNMB;
		HLIOCEBEBPA = OICKGKPMONH;
		OBNIGNBCFLG = checked((int)OCCJCKJDFNO);
	}

	[SpecialName]
	public static bool IBNIKKECHNI(OGLGGHCHOLG MDANKFBCFDK, OGLGGHCHOLG KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(OGLGGHCHOLG MDANKFBCFDK, OGLGGHCHOLG KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public bool Equals(OGLGGHCHOLG FAGMGGJEEDO)
	{
		if (NLCEOGLCJCH == FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return OBNIGNBCFLG == FAGMGGJEEDO.OBNIGNBCFLG;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is OGLGGHCHOLG fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}
}

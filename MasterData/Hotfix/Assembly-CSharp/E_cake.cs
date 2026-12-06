using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct E_cake
{
	[Header("从0开始")]
	public int level;

	public int index;

	public override int GetHashCode()
	{
		return level + index;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		E_cake e_cake = (E_cake)BPNAMLNEDMJ;
		if (level.Equals(e_cake.level) && index.Equals(e_cake.index))
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(E_cake NEBKGLLPBPC, E_cake DKHAJKOJBHF)
	{
		return !DPCKPIFHMEG(NEBKGLLPBPC, DKHAJKOJBHF);
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(E_cake NEBKGLLPBPC, E_cake DKHAJKOJBHF)
	{
		if (NEBKGLLPBPC.level == DKHAJKOJBHF.level && NEBKGLLPBPC.index == DKHAJKOJBHF.index && NEBKGLLPBPC.index == DKHAJKOJBHF.index)
		{
			return true;
		}
		return false;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class JPCGFLHOBKB
{
	[CompilerGenerated]
	private sealed class HENIGFHFNEK
	{
		public uint avgId;

		public HENIGFHFNEK()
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

		internal bool OOEEPBIHJEE(uint id)
		{
			return id != avgId;
		}
	}

	public const int BLJIOGBOKNK = 5;

	private const string ANBIIANIJMB = "GF.DarKov.AVG.Debug.RecentAvgIds";

	public static IReadOnlyList<uint> MGFIPGBLDGB()
	{
		List<uint> list = new List<uint>(5);
		string[] array = PlayerPrefs.GetString("GF.DarKov.AVG.Debug.RecentAvgIds", string.Empty).Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result) && result != 0 && !list.Contains(result))
			{
				list.Add(result);
				if (list.Count >= 5)
				{
					break;
				}
			}
		}
		return list;
	}

	public static void CFAGEAGKLIM(uint KANBFHACCCK)
	{
		HENIGFHFNEK CS_0024_003C_003E8__locals4 = new HENIGFHFNEK();
		CS_0024_003C_003E8__locals4.avgId = KANBFHACCCK;
		if (CS_0024_003C_003E8__locals4.avgId != 0)
		{
			List<uint> list = (from id in MGFIPGBLDGB()
				where id != CS_0024_003C_003E8__locals4.avgId
				select id).Take(4).ToList();
			list.Insert(0, CS_0024_003C_003E8__locals4.avgId);
			PlayerPrefs.SetString("GF.DarKov.AVG.Debug.RecentAvgIds", string.Join(",", list));
			PlayerPrefs.Save();
		}
	}
}

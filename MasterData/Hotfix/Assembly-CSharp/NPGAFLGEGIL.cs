using System;
using System.Collections.Generic;
using GF.DarKov.ECS;

public class NPGAFLGEGIL
{
	private Dictionary<int, List<HAHOIMCJGLJ>> MMACDCPCKPG;

	private Dictionary<int, List<DecoPerformFxParam>> BOKKGMDLPKD;

	public void GNHHLAEPCMF()
	{
		if (BOKKGMDLPKD == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<DecoPerformFxParam>> item in BOKKGMDLPKD)
		{
			List<DecoPerformFxParam> value = item.Value;
			if (value == null || value.Count <= 0)
			{
				continue;
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (!value.get_Item(num).isCreateWithoutAsset)
				{
					value.RemoveAt(num);
				}
			}
		}
	}

	public NPGAFLGEGIL()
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

	public bool HPLEJNFMHJN(int DCNCKLOKFJM, out List<HAHOIMCJGLJ> BLBAOLKJKLI)
	{
		if (MMACDCPCKPG == null)
		{
			BLBAOLKJKLI = null;
			return false;
		}
		return MMACDCPCKPG.TryGetValue(DCNCKLOKFJM, out BLBAOLKJKLI);
	}

	public void NHADGMBGJIC<T>(T DCNCKLOKFJM, DecoPerformFxParam BLBAOLKJKLI) where T : Enum
	{
		NHADGMBGJIC(DCNCKLOKFJM.GetHashCode(), BLBAOLKJKLI);
	}

	public void HBLIAAAFPEH()
	{
		MMACDCPCKPG?.Clear();
		BOKKGMDLPKD?.Clear();
	}

	public void NHADGMBGJIC<T>(T DCNCKLOKFJM, HAHOIMCJGLJ BLBAOLKJKLI) where T : Enum
	{
		NHADGMBGJIC(DCNCKLOKFJM.GetHashCode(), BLBAOLKJKLI);
	}

	public void NHADGMBGJIC(int DCNCKLOKFJM, DecoPerformFxParam BLBAOLKJKLI)
	{
		if (BOKKGMDLPKD == null)
		{
			BOKKGMDLPKD = new Dictionary<int, List<DecoPerformFxParam>>();
		}
		List<DecoPerformFxParam> value = null;
		if (!BOKKGMDLPKD.TryGetValue(DCNCKLOKFJM, out value))
		{
			value = new List<DecoPerformFxParam>();
			BOKKGMDLPKD.Add(DCNCKLOKFJM, value);
		}
		foreach (DecoPerformFxParam item in value)
		{
			if (item.dzAssetID == BLBAOLKJKLI.dzAssetID)
			{
				return;
			}
		}
		value.Add(BLBAOLKJKLI);
	}

	public void NHADGMBGJIC(int DCNCKLOKFJM, HAHOIMCJGLJ BLBAOLKJKLI)
	{
		if (MMACDCPCKPG == null)
		{
			MMACDCPCKPG = new Dictionary<int, List<HAHOIMCJGLJ>>();
		}
		List<HAHOIMCJGLJ> value = null;
		if (!MMACDCPCKPG.TryGetValue(DCNCKLOKFJM, out value))
		{
			value = new List<HAHOIMCJGLJ>();
			MMACDCPCKPG.Add(DCNCKLOKFJM, value);
		}
		value.Add(BLBAOLKJKLI);
	}

	public bool IHMLDBBNCBO()
	{
		if (MMACDCPCKPG != null)
		{
			return MMACDCPCKPG.Count > 0;
		}
		return false;
	}

	public bool HPLEJNFMHJN(int DCNCKLOKFJM, out List<DecoPerformFxParam> BLBAOLKJKLI)
	{
		if (BOKKGMDLPKD == null)
		{
			BLBAOLKJKLI = null;
			return false;
		}
		return BOKKGMDLPKD.TryGetValue(DCNCKLOKFJM, out BLBAOLKJKLI);
	}
}

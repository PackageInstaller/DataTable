using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public sealed class LHGCLLBFHPI
{
	[CompilerGenerated]
	private sealed class OAENHAEICDA
	{
		public uint configId;

		public uint itemId;

		public uint guid;

		public Predicate<KIDLKBDFPBL> filter;

		public OAENHAEICDA()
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

		internal bool NMMAJIIHFAG(KIDLKBDFPBL entry)
		{
			if (entry.CMFNKEPCOID(configId, itemId, guid))
			{
				return filter(entry);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class HLIDGMDKHCF
	{
		public uint configId;

		public uint itemId;

		public uint guid;

		internal bool AEEHHNHOOAI(KIDLKBDFPBL entry)
		{
			return entry.CMFNKEPCOID(configId, itemId, guid);
		}

		public HLIDGMDKHCF()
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

	private List<KIDLKBDFPBL> NMKEGALAFNC = new List<KIDLKBDFPBL>();

	[CompilerGenerated]
	private bool JHJDAMNAGII__BackingField;

	public bool CJMIODAMPAK
	{
		[CompilerGenerated]
		get
		{
			return JHJDAMNAGII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHJDAMNAGII__BackingField = value;
		}
	}

	public IReadOnlyList<KIDLKBDFPBL> DAMPCBNJJKK => NMKEGALAFNC.AsReadOnly();

	public int PLOJGEPEHHL(uint IMMJDDPMPDO, uint KOKKEMABOMA, uint FODFCDFMHCG, Predicate<KIDLKBDFPBL> MODJLNFBHEH)
	{
		OAENHAEICDA CS_0024_003C_003E8__locals8 = new OAENHAEICDA();
		CS_0024_003C_003E8__locals8.configId = IMMJDDPMPDO;
		CS_0024_003C_003E8__locals8.itemId = KOKKEMABOMA;
		CS_0024_003C_003E8__locals8.guid = FODFCDFMHCG;
		CS_0024_003C_003E8__locals8.filter = MODJLNFBHEH;
		return Enumerable.Count(NMKEGALAFNC, (KIDLKBDFPBL entry) => entry.CMFNKEPCOID(CS_0024_003C_003E8__locals8.configId, CS_0024_003C_003E8__locals8.itemId, CS_0024_003C_003E8__locals8.guid) && CS_0024_003C_003E8__locals8.filter(entry));
	}

	public void NIJCKENBIHJ()
	{
		NMKEGALAFNC.Clear();
		CJMIODAMPAK = false;
	}

	public void KLHCJCNOCMH()
	{
		CJMIODAMPAK = false;
	}

	public void CHGIIMOMCCP(IEnumerable<KIDLKBDFPBL> MHIBAOFGPKA)
	{
		List<KIDLKBDFPBL> list = MHIBAOFGPKA.ToList();
		Dictionary<uint, ANKIMELBECF> dictionary = new Dictionary<uint, ANKIMELBECF>();
		foreach (KIDLKBDFPBL item in list)
		{
			if (item.HJPKPEDKABM != ANKIMELBECF.CustomRoom)
			{
				if (dictionary.TryGetValue(item.FELJPPCKCLO, out var value) && value != item.HJPKPEDKABM)
				{
					throw new InvalidOperationException("Conflicting appearance wall formats: " + item.FELJPPCKCLO);
				}
				dictionary.set_Item(item.FELJPPCKCLO, item.HJPKPEDKABM);
			}
		}
		NMKEGALAFNC = list;
		CJMIODAMPAK = true;
	}

	public EOHEFDGIHFI JJJALFFELEN(uint IMMJDDPMPDO, uint KOKKEMABOMA, uint FODFCDFMHCG, int BIEHAJENLNA)
	{
		HLIDGMDKHCF CS_0024_003C_003E8__locals6 = new HLIDGMDKHCF();
		CS_0024_003C_003E8__locals6.configId = IMMJDDPMPDO;
		CS_0024_003C_003E8__locals6.itemId = KOKKEMABOMA;
		CS_0024_003C_003E8__locals6.guid = FODFCDFMHCG;
		return new EOHEFDGIHFI(CJMIODAMPAK, BIEHAJENLNA, NMKEGALAFNC.Where((KIDLKBDFPBL entry) => entry.CMFNKEPCOID(CS_0024_003C_003E8__locals6.configId, CS_0024_003C_003E8__locals6.itemId, CS_0024_003C_003E8__locals6.guid)).ToList());
	}

	public static bool KEAAOHPOLCA(IEnumerable<KIDLKBDFPBL> MHIBAOFGPKA, Func<uint, uint, int> IGHHDKDALGI)
	{
		Dictionary<(uint, uint), int> dictionary = new Dictionary<(uint, uint), int>();
		foreach (KIDLKBDFPBL item in MHIBAOFGPKA)
		{
			if (item.HFECNFHCGGM != 0 || item.OEEJMMKLOLE != 0)
			{
				(uint, uint) key = ((item.OEEJMMKLOLE == 0) ? item.HFECNFHCGGM : 0u, item.OEEJMMKLOLE);
				dictionary.TryGetValue(key, out var value);
				dictionary.set_Item(key, ++value);
				int num = IGHHDKDALGI(key.Item1, key.Item2);
				if (item.OEEJMMKLOLE != 0)
				{
					num = Math.Min(1, num);
				}
				if (value > num)
				{
					return false;
				}
			}
		}
		return true;
	}
}

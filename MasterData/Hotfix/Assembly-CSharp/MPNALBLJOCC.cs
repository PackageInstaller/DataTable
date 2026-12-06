using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarKov.UI;
using UnityEngine;

public static class MPNALBLJOCC
{
	[CompilerGenerated]
	private static bool IEPGFJFFLLM__BackingField;

	private static HashSet<KeyCode> PDDHMFNIBAK;

	public static bool AKFILBIDBPJ
	{
		[CompilerGenerated]
		get
		{
			return IEPGFJFFLLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IEPGFJFFLLM__BackingField = value;
		}
	}

	public static void PPFHOKGMFEE(bool PHAKLJLMPGA)
	{
		AKFILBIDBPJ = PHAKLJLMPGA;
	}

	public static bool JKFAJCGJKKH(out GJHMGFHCJNA PIJDKKJKNKE)
	{
		PIJDKKJKNKE = null;
		if (!Input.anyKeyDown)
		{
			return false;
		}
		LKPKEOCIFAI.LEIACMPBMJO.ForcePreLoadAll();
		List<GJHMGFHCJNA> list = LKPKEOCIFAI.LEIACMPBMJO.GetList();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GJHMGFHCJNA gJHMGFHCJNA = list.get_Item(i);
			if (gJHMGFHCJNA != null && gJHMGFHCJNA.EGOIPEKFEBE != 0 && Input.GetKeyDown((KeyCode)gJHMGFHCJNA.EGOIPEKFEBE))
			{
				PIJDKKJKNKE = gJHMGFHCJNA;
				return true;
			}
		}
		return false;
	}

	public static List<InputKeyToken> PPAKHDABCIA(IList<uint> DINJHJCCOKC)
	{
		List<InputKeyToken> list = new List<InputKeyToken>();
		if (DINJHJCCOKC == null || DINJHJCCOKC.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < DINJHJCCOKC.Count; i++)
		{
			if (i > 0)
			{
				list.Add(new InputKeyToken
				{
					type = EDBCJCMPAHC.Separator,
					text = "+"
				});
			}
			uint num = DINJHJCCOKC.get_Item(i);
			GJHMGFHCJNA dataById = LKPKEOCIFAI.LEIACMPBMJO.GetDataById(num, ignoreEmpty: true);
			if (dataById != null && !string.IsNullOrEmpty(dataById.JOFJPNIFPFM))
			{
				Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.JOFJPNIFPFM);
				if (sprite != null)
				{
					list.Add(new InputKeyToken
					{
						type = EDBCJCMPAHC.Icon,
						icon = sprite,
						clickable = false
					});
					continue;
				}
			}
			string text = ((dataById?.LOFOELMBDBM != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : num.ToString());
			list.Add(new InputKeyToken
			{
				type = EDBCJCMPAHC.Key,
				text = text,
				clickable = false
			});
		}
		return list;
	}

	private static void ACGJBPHADOG()
	{
		if (PDDHMFNIBAK != null)
		{
			return;
		}
		PDDHMFNIBAK = new HashSet<KeyCode>();
		LKPKEOCIFAI.LEIACMPBMJO.ForcePreLoadAll();
		List<GJHMGFHCJNA> list = LKPKEOCIFAI.LEIACMPBMJO.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GJHMGFHCJNA gJHMGFHCJNA = list.get_Item(i);
			if (gJHMGFHCJNA != null && gJHMGFHCJNA.JLAHAPMMLPB && gJHMGFHCJNA.EGOIPEKFEBE != 0)
			{
				PDDHMFNIBAK.Add((KeyCode)gJHMGFHCJNA.EGOIPEKFEBE);
			}
		}
	}

	public static bool DCGMCDPPBOF(out uint PPMNMOGCDIH)
	{
		PPMNMOGCDIH = 0u;
		if (!JKFAJCGJKKH(out var PIJDKKJKNKE) || PIJDKKJKNKE == null || !PIJDKKJKNKE.JLAHAPMMLPB)
		{
			return false;
		}
		PPMNMOGCDIH = PIJDKKJKNKE.EGOIPEKFEBE;
		return true;
	}

	public static bool PEOIGEAMBGO(KeyCode ENOPGNALLNL)
	{
		if (ENOPGNALLNL == KeyCode.None)
		{
			return false;
		}
		return LKPKEOCIFAI.LEIACMPBMJO.GetDataById((uint)ENOPGNALLNL, ignoreEmpty: true)?.JLAHAPMMLPB ?? false;
	}
}

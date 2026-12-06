using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PPBPPDOLGAN : LBMGEGBDLAJ
{
	private const int NFBEKOEDDJD = 1000;

	[CompilerGenerated]
	private int BDNKLMNHJPP__BackingField;

	[CompilerGenerated]
	private IReadOnlyList<int> FHLABIJKKGJ__BackingField;

	[CompilerGenerated]
	private int DLDMDNCJNPM__BackingField;

	[CompilerGenerated]
	private IReadOnlyList<int> AMDPLJFNECD__BackingField;

	public int NCHHLPCIGNA
	{
		[CompilerGenerated]
		get
		{
			return BDNKLMNHJPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDNKLMNHJPP__BackingField = value;
		}
	}

	public IReadOnlyList<int> KBEDENFJCFP
	{
		[CompilerGenerated]
		get
		{
			return FHLABIJKKGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHLABIJKKGJ__BackingField = value;
		}
	}

	public int FBMOCIEIFCL
	{
		[CompilerGenerated]
		get
		{
			return DLDMDNCJNPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLDMDNCJNPM__BackingField = value;
		}
	}

	public IReadOnlyList<int> ILDPMKOPAKI
	{
		[CompilerGenerated]
		get
		{
			return AMDPLJFNECD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AMDPLJFNECD__BackingField = value;
		}
	}

	public int JCEIKGCIKJM(int JIEJHICIENN)
	{
		if (KBEDENFJCFP.Count == 0)
		{
			return NCHHLPCIGNA;
		}
		int index = Math.Min(JIEJHICIENN, KBEDENFJCFP.Count - 1);
		return NCHHLPCIGNA - KBEDENFJCFP.get_Item(index);
	}

	private static int[] HBLKLLEOBBG(string FCMKJABEDAA, int CMIJCFHPPEM, string CPHCEFHNNBM, out int JOBJBBLOBDP)
	{
		JOBJBBLOBDP = 1000;
		if (string.IsNullOrEmpty(FCMKJABEDAA))
		{
			return Array.Empty<int>();
		}
		string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		if (array.Length == 0)
		{
			NKPCJIMOOLG.NHADPLDNKPF($"[散射] 技能ID:{CMIJCFHPPEM} {CPHCEFHNNBM}解析后无有效数据, 使用默认系数:{1000}, 无递减");
			return Array.Empty<int>();
		}
		if (!int.TryParse(array[0], out JOBJBBLOBDP))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"[散射] 技能ID:{CMIJCFHPPEM} {CPHCEFHNNBM}第1个参数解析失败:{array[0]}, 使用默认系数:{1000}");
			JOBJBBLOBDP = 1000;
		}
		if (array.Length <= 1)
		{
			return Array.Empty<int>();
		}
		int[] array2 = new int[array.Length - 1];
		for (int i = 1; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out array2[i - 1]))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"[散射] 技能ID:{CMIJCFHPPEM} {CPHCEFHNNBM}第{i + 1}个参数解析失败:{array[i]}, 使用0");
				array2[i - 1] = 0;
			}
		}
		return array2;
	}

	public int PNNOHKDJCJO(int JIEJHICIENN)
	{
		if (ILDPMKOPAKI.Count == 0)
		{
			return FBMOCIEIFCL;
		}
		int index = Math.Min(JIEJHICIENN, ILDPMKOPAKI.Count - 1);
		return FBMOCIEIFCL - ILDPMKOPAKI.get_Item(index);
	}

	public void LPGHBBNLIFA(HOOKCBGHHLC LKALAAJENMF)
	{
		KBEDENFJCFP = HBLKLLEOBBG(LKALAAJENMF.FDCGGBBONOA, (int)LKALAAJENMF.IHCHOJFOAAJ, "SpecilScript", out var JOBJBBLOBDP);
		NCHHLPCIGNA = JOBJBBLOBDP;
		ILDPMKOPAKI = HBLKLLEOBBG(LKALAAJENMF.MEJOFNCHJJB, (int)LKALAAJENMF.IHCHOJFOAAJ, "SpecilScriptParam", out var JOBJBBLOBDP2);
		FBMOCIEIFCL = JOBJBBLOBDP2;
	}
}

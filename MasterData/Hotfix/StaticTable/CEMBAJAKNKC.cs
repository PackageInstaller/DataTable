using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CEMBAJAKNKC
{
	[CompilerGenerated]
	private readonly uint MJJGLICACOB__BackingField;

	[CompilerGenerated]
	private readonly uint DMHAMGDNCPF__BackingField;

	[CompilerGenerated]
	private readonly uint HIJLMDHJHNH__BackingField;

	[CompilerGenerated]
	private readonly uint MLMHKHDKCMO__BackingField;

	[CompilerGenerated]
	private readonly uint HNJPLNPKOCH__BackingField;

	[CompilerGenerated]
	private readonly uint PBAJLJOOBON__BackingField;

	[CompilerGenerated]
	private readonly PMMEGACFICO BBBFIJEJAJJ__BackingField;

	[CompilerGenerated]
	private readonly HLMAJGIONKJ LPLNKHGEBAA__BackingField = HLMAJGIONKJ.XNegative;

	[CompilerGenerated]
	private readonly GOIOPNCBFHB HONJHMEBIEG__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<uint> IGHAJIJFKFA__BackingField;

	public uint PMOOCKOEDPL
	{
		[CompilerGenerated]
		get
		{
			return MJJGLICACOB__BackingField;
		}
	}

	public uint KMNKMNIONNC
	{
		[CompilerGenerated]
		get
		{
			return DMHAMGDNCPF__BackingField;
		}
	}

	public uint FAIJHKGGILC
	{
		[CompilerGenerated]
		get
		{
			return HIJLMDHJHNH__BackingField;
		}
	}

	public uint EEBDJABGIKP
	{
		[CompilerGenerated]
		get
		{
			return MLMHKHDKCMO__BackingField;
		}
	}

	public uint KIGNHKAAOFE
	{
		[CompilerGenerated]
		get
		{
			return HNJPLNPKOCH__BackingField;
		}
	}

	public uint EPMHCKALLEN
	{
		[CompilerGenerated]
		get
		{
			return PBAJLJOOBON__BackingField;
		}
	}

	public PMMEGACFICO BHCMJGBGEMG
	{
		[CompilerGenerated]
		get
		{
			return BBBFIJEJAJJ__BackingField;
		}
	}

	public HLMAJGIONKJ CNBJIGCNCDL
	{
		[CompilerGenerated]
		get
		{
			return LPLNKHGEBAA__BackingField;
		}
	}

	public GOIOPNCBFHB HGHNBPAPJCF
	{
		[CompilerGenerated]
		get
		{
			return HONJHMEBIEG__BackingField;
		}
	}

	public IReadOnlyList<uint> AGFJNGBDOJH
	{
		[CompilerGenerated]
		get
		{
			return IGHAJIJFKFA__BackingField;
		}
	}

	public CEMBAJAKNKC(string BPLFOBPCFBO)
	{
		List<uint> list = (List<uint>)(IGHAJIJFKFA__BackingField = new List<uint>());
		string[] array = BPLFOBPCFBO.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length < 6)
		{
			return;
		}
		MJJGLICACOB__BackingField = uint.Parse(array[0]);
		DMHAMGDNCPF__BackingField = uint.Parse(array[1]);
		uint.TryParse(array[2], out var result);
		HIJLMDHJHNH__BackingField = result;
		uint.TryParse(array[3], out var result2);
		MLMHKHDKCMO__BackingField = result2;
		uint.TryParse(array[4], out var result3);
		HNJPLNPKOCH__BackingField = result3;
		uint.TryParse(array[5], out var result4);
		PBAJLJOOBON__BackingField = result4;
		int.TryParse(array[6], out var result5);
		BBBFIJEJAJJ__BackingField = (PMMEGACFICO)result5;
		uint.TryParse(array[7], out var result6);
		LPLNKHGEBAA__BackingField = (HLMAJGIONKJ)result6;
		if (array.Length < 9)
		{
			return;
		}
		if (uint.TryParse(array[8], out var result7))
		{
			HONJHMEBIEG__BackingField = (GOIOPNCBFHB)result7;
			return;
		}
		string[] array2 = array[8].Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i].Length > 0)
			{
				string[] array3 = array2[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (!list.Contains(uint.Parse(array3[0])))
				{
					list.Add(uint.Parse(array3[0]));
				}
			}
		}
		if (array.Length >= 10 && uint.TryParse(array[9], out var result8))
		{
			HONJHMEBIEG__BackingField = (GOIOPNCBFHB)result8;
		}
	}

	public static HLMAJGIONKJ CPPFDLEJPLA(int GIIBIKCJBNB, int MIBKFFBACOL, int GDABEKIOEOO, int LGCDGLKBLCD)
	{
		HLMAJGIONKJ result = HLMAJGIONKJ.XPositive;
		int num = GIIBIKCJBNB - GDABEKIOEOO;
		int num2 = MIBKFFBACOL - LGCDGLKBLCD;
		int num3 = CGEMHMDNGBH.GILFOBPFLDA(num);
		int num4 = CGEMHMDNGBH.GILFOBPFLDA(num2);
		if (CGEMHMDNGBH.GILFOBPFLDA(num) == CGEMHMDNGBH.GILFOBPFLDA(num2))
		{
			if (num != 0)
			{
				if (num > 0 && num2 > 0)
				{
					result = HLMAJGIONKJ.XNegative;
				}
				else if (num < 0 && num2 > 0)
				{
					result = HLMAJGIONKJ.ZNegative;
				}
				else if (num > 0 && num2 < 0)
				{
					result = HLMAJGIONKJ.ZPositive;
				}
				else if (num < 0 && num2 < 0)
				{
					result = HLMAJGIONKJ.XPositive;
				}
			}
		}
		else if (num3 > num4)
		{
			result = ((num > 0) ? HLMAJGIONKJ.XNegative : HLMAJGIONKJ.XPositive);
		}
		else if (num3 < num4)
		{
			result = ((num2 <= 0) ? HLMAJGIONKJ.ZPositive : HLMAJGIONKJ.ZNegative);
		}
		return result;
	}

	public static void KEIIBGGFMHC(HLMAJGIONKJ MAFGBGEHLBJ, ref int MDLJCPCEJCM, ref int JNMGEKPDOCF)
	{
		MDLJCPCEJCM = 0;
		JNMGEKPDOCF = 0;
		switch (MAFGBGEHLBJ)
		{
		case HLMAJGIONKJ.ZNegative:
			JNMGEKPDOCF = 1;
			break;
		case HLMAJGIONKJ.ZPositive:
			JNMGEKPDOCF = -1;
			break;
		case HLMAJGIONKJ.XNegative:
			MDLJCPCEJCM = 1;
			break;
		case HLMAJGIONKJ.XPositive:
			MDLJCPCEJCM = -1;
			break;
		}
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BDPBNDNFJPO
{
	public uint BJHIGAPDGBP;

	public bool AKDLELACIFF;

	[CompilerGenerated]
	private bool KFDBOGAIKNA__BackingField;

	public string MOLMKCBPIAH;

	public string OCLJNEHJJDN;

	public string BNOPGDJMHKF;

	public string PMKPIBAPPDK;

	public uint OENBIMHBMAG;

	public bool AMOAPPGEFKK;

	[CompilerGenerated]
	private uint PDPMDLFAKGG__BackingField;

	public string AKJKPPFFHOF;

	public uint DCHHJACMGCA;

	public Dictionary<uint, uint> BKFANBEDHJN = new Dictionary<uint, uint>();

	public List<uint> PPFCBACKJLJ = new List<uint>();

	public bool IGEOKNILOCF
	{
		[CompilerGenerated]
		get
		{
			return KFDBOGAIKNA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KFDBOGAIKNA__BackingField = value;
		}
	}

	public uint MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	public bool CJDBGAAANPA => !IGEOKNILOCF;

	public BDPBNDNFJPO(uint IHCHOJFOAAJ)
	{
		GPLIILIHENO dataById = LKPKEOCIFAI.JLIIKACHLGF.GetDataById(IHCHOJFOAAJ);
		GHBJPMNBCGM dataById2 = LKPKEOCIFAI.KCEKNANFPAO.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		MOLMKCBPIAH = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ).MOLMKCBPIAH.EFBNCCHMFCE;
		AKJKPPFFHOF = dataById.ANEJBKCCPGG;
		if (dataById2 != null && uint.TryParse(dataById2.LCNPMFILNFG, out var result))
		{
			MCECGOJNAPA = result;
			if (MCECGOJNAPA == 6 && dataById2.HIBCFGCOBEH.TryGetValue(4u, out var value))
			{
				AMOLJFDNBBA dataById3 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(value);
				AKJKPPFFHOF = dataById3.LOKLNIFDLHI;
			}
		}
		DCHHJACMGCA = dataById.DCHHJACMGCA;
	}

	public static string PNFPMEIBKDM(uint AICMEPIPLBN, uint JJDBINEHHEK = 4u)
	{
		GPLIILIHENO dataById = LKPKEOCIFAI.JLIIKACHLGF.GetDataById(AICMEPIPLBN);
		string format = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		string result = "";
		switch (dataById.CGPBKDAGEHO)
		{
		case 4u:
		{
			if (LKPKEOCIFAI.GECKAOLFKLM.GetDataById(AICMEPIPLBN).KEBPCGHDCNO.TryGetValue(JJDBINEHHEK, out var value4))
			{
				return string.Format(format, value4);
			}
			break;
		}
		case 5u:
		{
			if (LKPKEOCIFAI.LBKJBMCNJAH.GetDataById(AICMEPIPLBN).IGOPINPCECC.TryGetValue(JJDBINEHHEK, out var value5))
			{
				return string.Format(format, value5);
			}
			break;
		}
		default:
		{
			GHBJPMNBCGM dataById2 = LKPKEOCIFAI.KCEKNANFPAO.GetDataById(AICMEPIPLBN);
			switch (uint.Parse(dataById2.LCNPMFILNFG))
			{
			case 5u:
			{
				if (dataById2.HIBCFGCOBEH.TryGetValue(JJDBINEHHEK, out var value2))
				{
					uint num2 = value2;
					return LKPKEOCIFAI.ABGIDPJPBIM.GetDataById(num2).JNKJGPLPKNN.EFBNCCHMFCE;
				}
				break;
			}
			case 6u:
			{
				if (dataById2.HIBCFGCOBEH.TryGetValue(JJDBINEHHEK, out var value))
				{
					uint num = value;
					return LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num).JNKJGPLPKNN.EFBNCCHMFCE;
				}
				break;
			}
			}
			string text = "";
			if (dataById2.HIBCFGCOBEH.TryGetValue(JJDBINEHHEK, out var value3))
			{
				text = value3.ToString();
			}
			string[] array = text.Split('|');
			switch (array.Length)
			{
			case 1:
				result = string.Format(format, array[0]);
				break;
			case 2:
				result = string.Format(format, array[0], array[1]);
				break;
			case 3:
				result = string.Format(format, array[0], array[1], array[2]);
				break;
			}
			return result;
		}
		}
		return "";
	}

	public int IPCKAMJCENM()
	{
		return (int)DCHHJACMGCA;
	}
}

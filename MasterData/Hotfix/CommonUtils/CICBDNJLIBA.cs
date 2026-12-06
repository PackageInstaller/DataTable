using System;
using System.Collections.Generic;
using UnityEngine;

public class CICBDNJLIBA
{
	private const string BHEDKCEKOGN = "*";

	private const int ACJGJPECNJC = 1073741824;

	public static int LLNIPFNNAND(string IANNFBPEMEH)
	{
		int result = 0;
		if (!IANNFBPEMEH.DMILCPDEDKK("*"))
		{
			int.TryParse(IANNFBPEMEH, out result);
			return result;
		}
		int.TryParse(IANNFBPEMEH.Substring(1), out result);
		return result | 0x40000000;
	}

	public static (int, int, int, int) BOMJHHJLOMC(string IMJEPJKHLDA, char DCLLIBPBALE = ',')
	{
		string[] array = IMJEPJKHLDA.Split(DCLLIBPBALE);
		return array.Length switch
		{
			1 => PFKCCELFGFF(array[0]), 
			2 => PFKCCELFGFF(array[0], array[1]), 
			3 => PFKCCELFGFF(array[0], array[1], array[3]), 
			4 => PFKCCELFGFF(array[0], array[1], array[3], array[4]), 
			_ => PFKCCELFGFF(), 
		};
	}

	public static (int, int, int, int, int, int, int) NEHOMHFKGCJ(string IMJEPJKHLDA, char DCLLIBPBALE = ',')
	{
		string[] array = IMJEPJKHLDA.Split(DCLLIBPBALE);
		return array.Length switch
		{
			1 => KCJEILCJPDL(array[0]), 
			2 => KCJEILCJPDL(array[0], array[1]), 
			3 => KCJEILCJPDL(array[0], array[1], array[3]), 
			4 => KCJEILCJPDL(array[0], array[1], array[3], array[4]), 
			5 => KCJEILCJPDL(array[0], array[1], array[3], array[4], array[5]), 
			6 => KCJEILCJPDL(array[0], array[1], array[3], array[4], array[5], array[6]), 
			7 => KCJEILCJPDL(array[0], array[1], array[3], array[4], array[5], array[6], array[7]), 
			_ => KCJEILCJPDL(), 
		};
	}

	public static (int, int, int, int, int, int, int) KCJEILCJPDL(string MHPIMALBJPF = null, string FJIEFLGFHPN = null, string LKPMNNJAEAN = null, string GPLKMPANOAI = null, string EMMKOOFLKNK = null, string JFGPHPBHLJB = null, string MFKIPLKMMIE = null)
	{
		int result;
		int result2;
		int result3;
		int result4;
		int result5;
		int result6;
		int result7;
		return ValueTuple.Create(int.TryParse(MHPIMALBJPF, out result) ? result : 0, int.TryParse(FJIEFLGFHPN, out result2) ? result2 : 0, int.TryParse(LKPMNNJAEAN, out result3) ? result3 : 0, int.TryParse(GPLKMPANOAI, out result4) ? result4 : 0, int.TryParse(EMMKOOFLKNK, out result5) ? result5 : 0, int.TryParse(JFGPHPBHLJB, out result6) ? result6 : 0, int.TryParse(MFKIPLKMMIE, out result7) ? result7 : 0);
	}

	public static Vector2 BIBGCPJCHAE(string CPFMCLAGOKB, char AAHNLIKANLP = ',')
	{
		string[] array = CPFMCLAGOKB.Split(AAHNLIKANLP);
		if (array == null || array.Length == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Vector2数据不能为空 ID=" + CPFMCLAGOKB);
			return Vector2.zero;
		}
		if (array.Length != 2)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Vector2数据格式不规范 ID=" + CPFMCLAGOKB);
			return Vector2.zero;
		}
		Vector2 result = new Vector2(0f, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			switch (i)
			{
			case 0:
				result.x = Convert.ToSingle(array[i]);
				break;
			case 1:
				result.y = Convert.ToSingle(array[i]);
				break;
			}
		}
		return result;
	}

	public static void LCKBDCGFPHC(int IMBDBDFDNLH, List<int> OGJPBPCGEEF = null)
	{
		if (OGJPBPCGEEF != null)
		{
			while (IMBDBDFDNLH != 0)
			{
				int num = GGBANAKMPHB((uint)IMBDBDFDNLH);
				OGJPBPCGEEF.Add(num + 1);
				IMBDBDFDNLH &= IMBDBDFDNLH - 1;
			}
		}
	}

	public static string[] OOFFACBKCIG(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		if (!string.IsNullOrEmpty(CPFMCLAGOKB))
		{
			return CPFMCLAGOKB.Split(MGCLHLKDPGF);
		}
		return new string[0];
	}

	public static float[] NOJGLEINOLA(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		float[] result = new float[0];
		if (string.IsNullOrEmpty(CPFMCLAGOKB))
		{
			return result;
		}
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		result = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float result2 = 0f;
			if (!string.IsNullOrEmpty(array[i]) && float.TryParse(array[i], out result2))
			{
				result[i] = result2;
			}
		}
		return result;
	}

	public static Vector3 OKHGMPLBBNJ(string IANNFBPEMEH, char AENCBKPIHBC, float DHJEMCICAMD = 0f)
	{
		string[] array = IANNFBPEMEH.Split(AENCBKPIHBC);
		float result = 0f;
		return new Vector3((array.Length != 0 && float.TryParse(array[0], out result)) ? result : DHJEMCICAMD, (array.Length > 1 && float.TryParse(array[1], out result)) ? result : DHJEMCICAMD, (array.Length > 2 && float.TryParse(array[2], out result)) ? result : DHJEMCICAMD);
	}

	public static List<float> BGCOCFBPMOL(string CPFMCLAGOKB, char AAHNLIKANLP = ',')
	{
		List<float> list = new List<float>();
		string[] array = CPFMCLAGOKB.Split(AAHNLIKANLP);
		for (int i = 0; i < array.Length; i++)
		{
			float result = 0f;
			if (!string.IsNullOrEmpty(array[i]) && float.TryParse(array[i], out result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public CICBDNJLIBA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static uint[] NFIPLDJNMIJ(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		uint[] result = new uint[0];
		if (string.IsNullOrEmpty(CPFMCLAGOKB))
		{
			return result;
		}
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		result = new uint[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			uint result2 = 0u;
			if (!string.IsNullOrEmpty(array[i]) && uint.TryParse(array[i], out result2))
			{
				result[i] = result2;
			}
		}
		return result;
	}

	public static Vector3 OKJAINPAFEM(string CPFMCLAGOKB, char AAHNLIKANLP = ',')
	{
		string[] array = CPFMCLAGOKB.Split(AAHNLIKANLP);
		if (array == null || array.Length == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Vector3数据不能为空 ID=" + CPFMCLAGOKB);
			return Vector3.zero;
		}
		if (array.Length != 3)
		{
			NKPCJIMOOLG.HCACLDKOOCC("Vector3数据格式不规范 ID=" + CPFMCLAGOKB);
			return Vector3.zero;
		}
		Vector3 result = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			switch (i)
			{
			case 0:
				result.x = Convert.ToSingle(array[i]);
				break;
			case 1:
				result.y = Convert.ToSingle(array[i]);
				break;
			case 2:
				result.z = Convert.ToSingle(array[i]);
				break;
			}
		}
		return result;
	}

	public static int LPGDHNPMNID(int IANNFBPEMEH)
	{
		if ((IANNFBPEMEH & 0x40000000) == 0)
		{
			return IANNFBPEMEH;
		}
		IANNFBPEMEH &= -1073741825;
		return IANNFBPEMEH;
	}

	public static int[] KPHHGDBFBEB(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		int[] result = new int[0];
		if (string.IsNullOrEmpty(CPFMCLAGOKB))
		{
			return result;
		}
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		result = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int result2 = 0;
			if (!string.IsNullOrEmpty(array[i]) && int.TryParse(array[i], out result2))
			{
				result[i] = result2;
			}
		}
		return result;
	}

	public static int GGBANAKMPHB(uint IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == 0)
		{
			return 32;
		}
		int num = 0;
		while ((IMBDBDFDNLH & 1) == 0)
		{
			IMBDBDFDNLH >>= 1;
			num++;
		}
		return num;
	}

	public static List<int> CMBLJLNPHMB(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		List<int> list = new List<int>();
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (!string.IsNullOrEmpty(array[i]) && int.TryParse(array[i], out result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public static (int, int, int, int) PFKCCELFGFF(string MHPIMALBJPF = null, string FJIEFLGFHPN = null, string LKPMNNJAEAN = null, string GPLKMPANOAI = null)
	{
		int result;
		int result2;
		int result3;
		int result4;
		return ValueTuple.Create(int.TryParse(MHPIMALBJPF, out result) ? result : 0, int.TryParse(FJIEFLGFHPN, out result2) ? result2 : 0, int.TryParse(LKPMNNJAEAN, out result3) ? result3 : 0, int.TryParse(GPLKMPANOAI, out result4) ? result4 : 0);
	}
}

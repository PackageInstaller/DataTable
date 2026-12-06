using System.Collections.Generic;
using AVG3DSystem;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public static class BGHAECKPGPA
{
	public static GameObject BCDCJOFIDFE;

	public static void JFJNIHOINEF(GameObject BHNHDJKABDL = null)
	{
		string lJOKKHADJFE = "Assets/AVG3D/AVG3DSystem.prefab";
		BCDCJOFIDFE = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		if (BCDCJOFIDFE != null)
		{
			BCDCJOFIDFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			AVG3DMainSystem component = BCDCJOFIDFE.GetComponent<AVG3DMainSystem>();
			if (component != null)
			{
				component.name = "AVG3DSystem";
				if (BHNHDJKABDL != null)
				{
					component.transform.SetParent(BHNHDJKABDL.transform);
				}
				component.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			LoggerHelper.Error("AVG3DSystemGo is null");
		}
	}

	public static void JILDAMEJFCK()
	{
		if (BCDCJOFIDFE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BCDCJOFIDFE);
		}
	}

	public static List<string> FCOBIMCNKJM(string NJLELAOLJLP)
	{
		List<string> list = new List<string>();
		int startIndex = 0;
		while (true)
		{
			int num = NJLELAOLJLP.IndexOf('{', startIndex);
			if (num == -1)
			{
				break;
			}
			int num2 = NJLELAOLJLP.IndexOf('}', num);
			if (num2 == -1)
			{
				break;
			}
			string item = NJLELAOLJLP.Substring(num + 1, num2 - num - 1);
			list.Add(item);
			startIndex = num2 + 1;
		}
		return list;
	}
}

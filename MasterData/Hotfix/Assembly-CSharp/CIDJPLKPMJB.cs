using System.Collections.Generic;

public struct CIDJPLKPMJB : LKBDKDBONLE
{
	public int FJGEBJEBPJG;

	public List<uint> HFECNFHCGGM;

	public List<int> DLNMMODBIIJ;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		int result = 0;
		List<uint> list = new List<uint>();
		List<int> list2 = new List<int>();
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("ESBuildObj Param 无法解析出读条时间, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 3)
		{
			ICGIBJMKKJL.JDBICMFCDPD("ESBuildObj Param 无法解析出道具id, param:" + BLBAOLKJKLI);
		}
		else
		{
			string[] array2 = array[1].Split(',');
			string[] array3 = array[2].Split(',');
			ICGIBJMKKJL.IIKAEJAGLLB(array2.Length == array3.Length, "ESBuildObj Param 解析出来的道具长度和数量长度不匹配,param:" + BLBAOLKJKLI);
			for (int i = 0; i < array2.Length; i++)
			{
				if (!uint.TryParse(array2[i], out var result2))
				{
					ICGIBJMKKJL.JDBICMFCDPD("ESBuildObj Param 无法解析出道具id, param:" + BLBAOLKJKLI);
				}
				if (!int.TryParse(array3[i], out var result3))
				{
					ICGIBJMKKJL.JDBICMFCDPD("ESBuildObj Param 无法解析出道具数量, param:" + BLBAOLKJKLI);
				}
				list.Add(result2);
				list2.Add(result3);
			}
		}
		FJGEBJEBPJG = result;
		HFECNFHCGGM = list;
		DLNMMODBIIJ = list2;
	}
}

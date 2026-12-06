using System.Collections.Generic;

public struct CHNDDOJEHAD : LKBDKDBONLE
{
	public uint KOHHPOAAGGL;

	public int FJGEBJEBPJG;

	public List<uint> HFECNFHCGGM;

	public List<int> DLNMMODBIIJ;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		uint result = 0u;
		int result2 = 0;
		List<uint> list = new List<uint>();
		List<int> list2 = new List<int>();
		string[] array = BLBAOLKJKLI.Split(';');
		if (array.Length < 1 || !uint.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsEnemyCage Param 无法解析出EnemyGroupId, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !int.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsEnemyCage Param 无法解析出AttackCount, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 4)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsEnemyCage Param 无法解析出道具id, param:" + BLBAOLKJKLI);
		}
		else
		{
			string[] array2 = array[2].Split(',');
			string[] array3 = array[3].Split(',');
			ICGIBJMKKJL.IIKAEJAGLLB(array2.Length == array3.Length, "ESBuildObj Param 解析出来的道具长度和数量长度不匹配,param:" + BLBAOLKJKLI);
			for (int i = 0; i < array2.Length; i++)
			{
				if (!uint.TryParse(array2[i], out var result3))
				{
					ICGIBJMKKJL.JDBICMFCDPD("ESBuildObj Param 无法解析出道具id, param:" + BLBAOLKJKLI);
				}
				if (!int.TryParse(array3[i], out var result4))
				{
					ICGIBJMKKJL.JDBICMFCDPD("ESBuildObj Param 无法解析出道具数量, param:" + BLBAOLKJKLI);
				}
				list.Add(result3);
				list2.Add(result4);
			}
		}
		KOHHPOAAGGL = result;
		FJGEBJEBPJG = result2;
		HFECNFHCGGM = list;
		DLNMMODBIIJ = list2;
	}
}

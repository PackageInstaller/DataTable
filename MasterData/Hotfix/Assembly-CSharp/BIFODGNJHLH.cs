using System.Collections.Generic;

public struct BIFODGNJHLH : LKBDKDBONLE
{
	public List<EEICMLOMBMA> LJAKGIDAJHP;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		LJAKGIDAJHP = new List<EEICMLOMBMA>();
		if (array.Length < 1)
		{
			if (!KOGHHNJMGHO.JBDHNJBNNEA(string.Empty, out var DGOMDDPAONH) && IAFIIOHONGP.MKAAGLIIIPI("EsAreaMark:" + BLBAOLKJKLI))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsAreaMark Param[0] 无法解析为搜索范围，已生成一个默认范围, param:" + BLBAOLKJKLI);
			}
			LJAKGIDAJHP.Add(DGOMDDPAONH);
			return;
		}
		string[] array2 = array[0].Split('&');
		for (int i = 0; i < array2.Length; i++)
		{
			if (!KOGHHNJMGHO.JBDHNJBNNEA(array2[i], out var DGOMDDPAONH2) && IAFIIOHONGP.MKAAGLIIIPI("EsAreaMark:" + BLBAOLKJKLI))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsAreaMark Param[0] 无法解析为搜索范围，已生成一个默认范围, param:" + BLBAOLKJKLI);
			}
			LJAKGIDAJHP.Add(DGOMDDPAONH2);
		}
	}
}

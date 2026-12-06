using System.Collections.Generic;

public struct INNDGOEEGMA : LKBDKDBONLE
{
	public List<uint> HFECNFHCGGM;

	public List<int> DLNMMODBIIJ;

	public uint CDMPNDFNAMH;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		List<uint> list = new List<uint>();
		List<int> list2 = new List<int>();
		uint result = 0u;
		if (array.Length < 2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsPuzzleItem Param 无法解析出道具id和num, param:" + BLBAOLKJKLI);
		}
		else
		{
			string[] array2 = array[0].Split(',');
			string[] array3 = array[1].Split(',');
			ICGIBJMKKJL.IIKAEJAGLLB(array2.Length == array3.Length, "EsPuzzleItem Param 解析出来的道具长度和数量长度不匹配,param:" + BLBAOLKJKLI);
			for (int i = 0; i < array2.Length; i++)
			{
				if (!uint.TryParse(array2[i], out var result2))
				{
					ICGIBJMKKJL.JDBICMFCDPD("EsPuzzleItem Param 无法解析出道具id, param:" + BLBAOLKJKLI);
				}
				if (!int.TryParse(array3[i], out var result3))
				{
					ICGIBJMKKJL.JDBICMFCDPD("EsPuzzleItem Param 无法解析出道具数量, param:" + BLBAOLKJKLI);
				}
				list.Add(result2);
				list2.Add(result3);
			}
		}
		if (array.Length < 3 || !uint.TryParse(array[2], out result))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Interact);
		}
		CDMPNDFNAMH = result;
		HFECNFHCGGM = list;
		DLNMMODBIIJ = list2;
	}
}

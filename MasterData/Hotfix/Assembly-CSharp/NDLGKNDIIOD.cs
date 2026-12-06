public struct NDLGKNDIIOD : LKBDKDBONLE
{
	public int FJGEBJEBPJG;

	public uint HFECNFHCGGM;

	public int DLNMMODBIIJ;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		int result = 0;
		uint result2 = 0u;
		int result3 = 0;
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("ESDoor Param 无法解析出读条时间, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !uint.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("ESDoor Param 无法解析出道具id, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 3 || !int.TryParse(array[2], out result3))
		{
			ICGIBJMKKJL.JDBICMFCDPD("ESDoor Param 无法解析出道具数量, param:" + BLBAOLKJKLI);
		}
		FJGEBJEBPJG = result;
		HFECNFHCGGM = result2;
		DLNMMODBIIJ = result3;
	}
}

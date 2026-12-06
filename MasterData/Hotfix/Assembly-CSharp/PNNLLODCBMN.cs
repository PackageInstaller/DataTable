public struct PNNLLODCBMN : LKBDKDBONLE
{
	public uint JMMBCAFFMFE;

	public uint BBEMADFJCNO;

	public int BLJIOGBOKNK;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		uint result = 0u;
		uint result2 = 0u;
		int result3 = 0;
		if (array.Length < 1 || !uint.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsSpawner Param 无法解析出怪物id, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !uint.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsSpawner Param 无法解析出刷怪间隔, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 3 || !int.TryParse(array[2], out result3))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsSpawner Param 无法解析出最大数量, param:" + BLBAOLKJKLI);
		}
		JMMBCAFFMFE = result;
		BBEMADFJCNO = result2;
		BLJIOGBOKNK = result3;
	}
}

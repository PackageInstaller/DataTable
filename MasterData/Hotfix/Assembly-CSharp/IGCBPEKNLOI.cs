public struct IGCBPEKNLOI : LKBDKDBONLE
{
	public uint KEHBMNINLGN;

	public int FJGEBJEBPJG;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		uint result = 0u;
		int result2 = 0;
		if (array.Length < 1 || !uint.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsShooter Param 无法解析出pathId, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !int.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsShooter Param 无法解析出time, param:" + BLBAOLKJKLI);
		}
		KEHBMNINLGN = result;
		FJGEBJEBPJG = result2;
	}
}

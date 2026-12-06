public struct IPHMCBPGNIG : LKBDKDBONLE
{
	public int FJGEBJEBPJG;

	public int BJJDGJBHGNC;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		int result = 0;
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsExtractionPoint Param 无法解析出读条时间, param:" + BLBAOLKJKLI);
		}
		FJGEBJEBPJG = result;
	}
}

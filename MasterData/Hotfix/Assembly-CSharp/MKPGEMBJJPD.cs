public struct MKPGEMBJJPD : LKBDKDBONLE
{
	public int HOKLCKOPNHN;

	public int CNJHOKGCOHM;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		int result = 0;
		int result2 = 0;
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsAlarm Param 无法解析出SpreadRadius, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !int.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsAlarm Param 无法解析出AlertValue, param:" + BLBAOLKJKLI);
		}
		HOKLCKOPNHN = result;
		CNJHOKGCOHM = result2;
	}
}

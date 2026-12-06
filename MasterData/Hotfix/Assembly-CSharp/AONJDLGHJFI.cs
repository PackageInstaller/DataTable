public struct AONJDLGHJFI : LKBDKDBONLE
{
	public int IONGNCKDGBP;

	public int EAEOCKOMKAO;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		int result = 0;
		int result2 = 0;
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsCamera Param 无法解析出Angle, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !int.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsCamera Param 无法解析出Radius, param:" + BLBAOLKJKLI);
		}
		IONGNCKDGBP = result;
		EAEOCKOMKAO = result2;
	}
}

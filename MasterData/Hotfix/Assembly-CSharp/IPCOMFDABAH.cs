public struct IPCOMFDABAH : LKBDKDBONLE
{
	public int MOMEFAKPFBL;

	public string POCDOGDOJGI;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		string pOCDOGDOJGI = string.Empty;
		int result = 0;
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsGuideObj Param 无法解析出hintId,, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsGuideObj Param 无法解析出iconName, param:" + BLBAOLKJKLI);
		}
		else
		{
			pOCDOGDOJGI = array[1];
		}
		POCDOGDOJGI = pOCDOGDOJGI;
		MOMEFAKPFBL = result;
	}
}

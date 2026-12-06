using UnityEngine;

public struct MPGANAOANLC : LKBDKDBONLE
{
	public Vector3 NDJJHOAGHHO;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(',');
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		if (array.Length < 1 || !int.TryParse(array[0], out result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsTeleportPoint Param 无法解析出X, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 2 || !int.TryParse(array[1], out result2))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsTeleportPoint Param 无法解析出Y, param:" + BLBAOLKJKLI);
		}
		if (array.Length < 3 || !int.TryParse(array[2], out result3))
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsTeleportPoint Param 无法解析出Z, param:" + BLBAOLKJKLI);
		}
		NDJJHOAGHHO = new Vector3(result, result2, result3);
	}
}

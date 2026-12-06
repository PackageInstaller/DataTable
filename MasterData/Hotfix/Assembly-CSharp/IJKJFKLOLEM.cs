using UnityEngine;

public struct IJKJFKLOLEM : LKBDKDBONLE
{
	public Vector3 KJBNMNGKGMI;

	public Vector3 AJPPLAIOBDC;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		if (array.Length < 1)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DownPos, param:" + BLBAOLKJKLI);
		}
		else
		{
			string[] array2 = array[0].Split(',');
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			if (array2.Length < 1 || !int.TryParse(array2[0], out result))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DownPos.X, param:" + BLBAOLKJKLI);
			}
			if (array2.Length < 2 || !int.TryParse(array2[1], out result2))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DownPos.Y, param:" + BLBAOLKJKLI);
			}
			if (array2.Length < 3 || !int.TryParse(array2[2], out result3))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DownPos.Z, param:" + BLBAOLKJKLI);
			}
			vector = new Vector3(result, result2, result3);
		}
		if (array.Length < 2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出UpPos, param:" + BLBAOLKJKLI);
		}
		else
		{
			string[] array3 = array[1].Split(',');
			int result4 = 0;
			int result5 = 0;
			int result6 = 0;
			if (array3.Length < 1 || !int.TryParse(array3[0], out result4))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出UpPos.X, param:" + BLBAOLKJKLI);
			}
			if (array3.Length < 2 || !int.TryParse(array3[1], out result5))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出UpPos.Y, param:" + BLBAOLKJKLI);
			}
			if (array3.Length < 3 || !int.TryParse(array3[2], out result6))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出UpPos.Z, param:" + BLBAOLKJKLI);
			}
			vector2 = new Vector3(result4, result5, result6);
		}
		if (vector.y > vector2.y)
		{
			KJBNMNGKGMI = vector2;
			AJPPLAIOBDC = vector;
		}
		else
		{
			KJBNMNGKGMI = vector;
			AJPPLAIOBDC = vector2;
		}
	}
}

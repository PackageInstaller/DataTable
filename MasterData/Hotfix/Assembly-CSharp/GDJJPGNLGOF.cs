using UnityEngine;

public struct GDJJPGNLGOF : LKBDKDBONLE
{
	public Vector3 OHILDPHIANB;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(';');
		Vector3 oHILDPHIANB = Vector3.zero;
		_ = Vector3.zero;
		if (array.Length < 1)
		{
			ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DestPos, param:" + BLBAOLKJKLI);
		}
		else
		{
			string[] array2 = array[0].Split(',');
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			if (array2.Length < 1 || !int.TryParse(array2[0], out result))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DestPos.X, param:" + BLBAOLKJKLI);
			}
			if (array2.Length < 2 || !int.TryParse(array2[1], out result2))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DestPos.Y, param:" + BLBAOLKJKLI);
			}
			if (array2.Length < 3 || !int.TryParse(array2[2], out result3))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsElevatorTrans Param 无法解析出DestPos.Z, param:" + BLBAOLKJKLI);
			}
			oHILDPHIANB = new Vector3(result, result2, result3);
		}
		OHILDPHIANB = oHILDPHIANB;
	}
}

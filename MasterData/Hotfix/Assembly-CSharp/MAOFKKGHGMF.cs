using System.Collections.Generic;
using UnityEngine;

public class MAOFKKGHGMF : EMNHBDCDFIO
{
	protected override bool DBBMHJOOPKL(List<Vector3> PAHMFFGHPAP, List<Vector3> NIGBFLNEENF, float ILELGOOFCFG)
	{
		if (PAHMFFGHPAP.Count > 2)
		{
			Vector3 fEJNILNCPEL = PAHMFFGHPAP.get_Item(1) - PAHMFFGHPAP.get_Item(0);
			for (int i = 1; i < PAHMFFGHPAP.Count - 1; i++)
			{
				Vector3 vector = PAHMFFGHPAP.get_Item(i + 1) - PAHMFFGHPAP.get_Item(i);
				if (GLOHNDDICHG.LCLBDHIFHHC(fEJNILNCPEL, vector) > 45f)
				{
					return true;
				}
				fEJNILNCPEL = vector;
			}
		}
		if (CMGOBCPAJAC(NIGBFLNEENF))
		{
			return true;
		}
		return ILELGOOFCFG < JOPHHGNACBO.KHEOJPKDDPJ.MaxWalkDistance;
	}
}

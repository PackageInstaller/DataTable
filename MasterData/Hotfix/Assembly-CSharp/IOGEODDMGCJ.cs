using System.Collections.Generic;
using UnityEngine;

public class IOGEODDMGCJ : LBDJCGMCLHL
{
	public GBKHGKCNLLH.ICBOBKCDFBF[] HCGOICAFHMJ;

	public IHHGMOJMEBP MPGDGALNHOB;

	public IAJKGPBALMF KEKGDAEMPKO;

	public HashSet<int> OFAJLEAGGAI = new HashSet<int>();

	public bool LHMBJEGNMBN
	{
		get
		{
			if (HCGOICAFHMJ != null)
			{
				return HCGOICAFHMJ.Length != 0;
			}
			return false;
		}
	}

	public GBKHGKCNLLH.ICBOBKCDFBF HJOOGFPJGEP
	{
		get
		{
			if (!LHMBJEGNMBN)
			{
				return null;
			}
			return HCGOICAFHMJ[0];
		}
	}

	public float EAEOCKOMKAO
	{
		get
		{
			if (!LHMBJEGNMBN)
			{
				return 0f;
			}
			GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = HCGOICAFHMJ[0];
			return iCBOBKCDFBF.NLCEOGLCJCH switch
			{
				JJHIGFGHGMP.Cube => Mathf.Max(iCBOBKCDFBF.OCIPEFDNGOB.x, iCBOBKCDFBF.OCIPEFDNGOB.y, iCBOBKCDFBF.OCIPEFDNGOB.z) * 0.5f, 
				JJHIGFGHGMP.Cylinder => Mathf.Max(iCBOBKCDFBF.OCIPEFDNGOB.x, iCBOBKCDFBF.OCIPEFDNGOB.y * 0.5f), 
				_ => iCBOBKCDFBF.OCIPEFDNGOB.x, 
			};
		}
	}

	public override void GGMBBFPLMHH()
	{
	}

	public override void NIJCKENBIHJ()
	{
	}
}

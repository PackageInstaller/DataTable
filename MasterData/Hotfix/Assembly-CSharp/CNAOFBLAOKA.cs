using UnityEngine;

public class CNAOFBLAOKA : DAKMALAAHCL
{
	public CNAOFBLAOKA(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > 77)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override bool Update(float GCNNILCAMAF, MHBCEFDFAKJ OEHBJHOIKDN)
	{
		Vector3 vector = (OEHBJHOIKDN.BMPKMJAHGJB = OEHBJHOIKDN.IHELOPKHICE.position);
		Vector3 position2 = OEHBJHOIKDN.KMGLONODFKG.position;
		Vector3 b = vector;
		Vector3 mAFGBGEHLBJ = position2 - vector;
		float z = Vector3.Distance(position2, b);
		OEHBJHOIKDN.NMEMPNFCFNJ(mAFGBGEHLBJ);
		OEHBJHOIKDN.JHBDBMCLKCK(new Vector3(1f, 1f, z));
		return base.Update(GCNNILCAMAF, OEHBJHOIKDN);
	}
}

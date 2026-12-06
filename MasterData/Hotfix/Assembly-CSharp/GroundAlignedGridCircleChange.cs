using System;

[Serializable]
public struct GroundAlignedGridCircleChange
{
	public INEEKPEHJPK operation;

	public GroundAlignedGridCircleData circle;

	public static GroundAlignedGridCircleChange LDLOOKIHCMO(GroundAlignedGridCircleData LJCDACMECBD)
	{
		return new GroundAlignedGridCircleChange(INEEKPEHJPK.Add, LJCDACMECBD);
	}

	public static GroundAlignedGridCircleChange Update(GroundAlignedGridCircleData LJCDACMECBD)
	{
		return new GroundAlignedGridCircleChange(INEEKPEHJPK.Update, LJCDACMECBD);
	}

	public GroundAlignedGridCircleChange(INEEKPEHJPK JKFKNACPHGC, GroundAlignedGridCircleData LJCDACMECBD)
	{
		operation = JKFKNACPHGC;
		circle = LJCDACMECBD;
	}

	public static GroundAlignedGridCircleChange BPHECINOEEH(int PPDAEEAFCEN)
	{
		return new GroundAlignedGridCircleChange(INEEKPEHJPK.Remove, new GroundAlignedGridCircleData
		{
			circleId = PPDAEEAFCEN
		});
	}
}

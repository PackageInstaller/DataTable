internal sealed class ALOBIJCMCFE : MNAHPEBPHPP
{
	public ALOBIJCMCFE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public override BBLCPFOAICF MMLBKJCAOIJ(uint NDJODELPCEN)
	{
		LONLIAKFGHO dataById = LKPKEOCIFAI.AMBGHBOMHKO.GetDataById(NDJODELPCEN);
		if (!uint.TryParse(dataById.EIJHCFIFEOE, out var result))
		{
			return null;
		}
		if (!uint.TryParse(dataById.MOMDNMIEKKE, out var result2))
		{
			return null;
		}
		return new EIHEFFGGBLH((BMAAECOBFBE)result, result2);
	}
}

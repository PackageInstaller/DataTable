public class JGNFDDKPHJH
{
	public static uint CJBCDCHHFMI(uint MDLJCPCEJCM)
	{
		MDLJCPCEJCM &= 0x55555555;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM >> 1)) & 0x33333333;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM >> 2)) & 0xF0F0F0F;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM >> 4)) & 0xFF00FF;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM >> 8)) & 0xFFFF;
		return MDLJCPCEJCM;
	}

	public JGNFDDKPHJH()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static uint FKJJIBDCKGB(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM << 8)) & 0xFF00FF;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM << 4)) & 0xF0F0F0F;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM << 2)) & 0x33333333;
		MDLJCPCEJCM = (MDLJCPCEJCM | (MDLJCPCEJCM << 1)) & 0x55555555;
		JNMGEKPDOCF = (JNMGEKPDOCF | (JNMGEKPDOCF << 8)) & 0xFF00FF;
		JNMGEKPDOCF = (JNMGEKPDOCF | (JNMGEKPDOCF << 4)) & 0xF0F0F0F;
		JNMGEKPDOCF = (JNMGEKPDOCF | (JNMGEKPDOCF << 2)) & 0x33333333;
		JNMGEKPDOCF = (JNMGEKPDOCF | (JNMGEKPDOCF << 1)) & 0x55555555;
		return MDLJCPCEJCM | (JNMGEKPDOCF << 1);
	}

	public static void NNOLFMOIGAI(uint GLMFLEDLPEK, out uint MDLJCPCEJCM, out uint JNMGEKPDOCF)
	{
		MDLJCPCEJCM = CJBCDCHHFMI(GLMFLEDLPEK);
		JNMGEKPDOCF = CJBCDCHHFMI(GLMFLEDLPEK >> 1);
	}
}

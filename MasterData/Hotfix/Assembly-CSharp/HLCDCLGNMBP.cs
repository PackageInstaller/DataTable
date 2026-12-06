public static class HLCDCLGNMBP
{
	public static ulong AMDHIMNFKFJ(ulong MDLJCPCEJCM, ulong JNMGEKPDOCF)
	{
		ulong num = MDLJCPCEJCM & 0xFFFFFFFFu;
		ulong num2 = MDLJCPCEJCM >> 32;
		ulong num3 = JNMGEKPDOCF & 0xFFFFFFFFu;
		ulong num4 = JNMGEKPDOCF >> 32;
		ulong num5 = num * num3;
		ulong num6 = num2 * num3;
		ulong num7 = num * num4;
		ulong num8 = num2 * num4;
		ulong num9 = (num5 >> 32) + (num6 & 0xFFFFFFFFu) + num7;
		return num8 + (num6 >> 32) + (num9 >> 32);
	}

	public static int FDDDOJBPILC(ulong IMBDBDFDNLH)
	{
		IMBDBDFDNLH -= (IMBDBDFDNLH >> 1) & 0x5555555555555555L;
		IMBDBDFDNLH = (IMBDBDFDNLH & 0x3333333333333333L) + ((IMBDBDFDNLH >> 2) & 0x3333333333333333L);
		IMBDBDFDNLH = (IMBDBDFDNLH + (IMBDBDFDNLH >> 4)) & 0xF0F0F0F0F0F0F0FL;
		return (int)(IMBDBDFDNLH * 72340172838076673L >> 56);
	}
}

public static class JMNFKNJAPJP
{
	public static bool IGGEBPGCEDO(this CGNOBJICPKD ACCGGGPIHAM, CGNOBJICPKD FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == CGNOBJICPKD.None || FMDHHEJLPML == CGNOBJICPKD.None)
		{
			return false;
		}
		if (ACCGGGPIHAM == CGNOBJICPKD.Full || FMDHHEJLPML == CGNOBJICPKD.Full)
		{
			return true;
		}
		bool num = ACCGGGPIHAM == CGNOBJICPKD.Upper || ACCGGGPIHAM == CGNOBJICPKD.Arm;
		bool flag = FMDHHEJLPML == CGNOBJICPKD.Upper || FMDHHEJLPML == CGNOBJICPKD.Arm;
		if (num & flag)
		{
			return true;
		}
		if (ACCGGGPIHAM == CGNOBJICPKD.Lower)
		{
			return FMDHHEJLPML == CGNOBJICPKD.Lower;
		}
		return false;
	}
}

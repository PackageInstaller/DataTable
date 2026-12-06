internal static class OELPNCEHFFN
{
	private const uint NJEGGHLOAOI = 268435456u;

	private const uint ACMIHFDEDGE = 536870912u;

	private const uint ECJGKAJLCKA = 805306368u;

	private const uint MBJLNPNCJOD = 1073741824u;

	private const uint ANJFAKFAOBD = 2147483648u;

	private const uint HGNMADBBNEL = 4026531840u;

	private const uint JBFIDFHDPCO = 268435455u;

	public const uint MNPDEBHDBAG = 536870912u;

	public static bool IJGMGDJEFKI(uint CECFCELDKHO)
	{
		uint PFFMPCEFEEN;
		if (CECFCELDKHO != 536870912)
		{
			return JPIANJJIKJM(CECFCELDKHO, out PFFMPCEFEEN);
		}
		return true;
	}

	public static uint CCOJLPCHDJC(uint BELEJMIPJMO)
	{
		return 0x10000000 | BELEJMIPJMO;
	}

	public static bool JPIANJJIKJM(uint CECFCELDKHO, out uint PFFMPCEFEEN)
	{
		PFFMPCEFEEN = 0u;
		if ((CECFCELDKHO & 0xF0000000u) != 536870912)
		{
			return false;
		}
		PFFMPCEFEEN = CECFCELDKHO & 0xFFFFFFF;
		return PFFMPCEFEEN != 0;
	}

	public static uint NBMCFDKOGDO(uint PFFMPCEFEEN)
	{
		return 0x20000000 | PFFMPCEFEEN;
	}

	public static uint DMDLFEDPPDD(uint BELEJMIPJMO)
	{
		return 0x80000000u | BELEJMIPJMO;
	}

	public static bool CEELNCEJBIG(uint CECFCELDKHO)
	{
		return (CECFCELDKHO & 0xF0000000u) == 805306368;
	}

	public static bool HOHJNDDIPMC(uint CECFCELDKHO, out uint MDGKPNMCALN)
	{
		MDGKPNMCALN = 0u;
		if ((CECFCELDKHO & 0x40000000) != 1073741824 || (CECFCELDKHO & 0x80000000u) == 2147483648u)
		{
			return false;
		}
		MDGKPNMCALN = CECFCELDKHO & 0xBFFFFFFFu;
		return MDGKPNMCALN != 0;
	}

	public static uint OGDOEIAEDJA(uint MDGKPNMCALN)
	{
		return 0x40000000 | MDGKPNMCALN;
	}

	public static uint CGIENHDBKFE(ulong COGHMMDJFOF)
	{
		return (uint)(0x30000000 | ((int)COGHMMDJFOF & 0xFFFFFFF));
	}
}

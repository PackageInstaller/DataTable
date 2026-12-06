public struct NIHEHJGOLNK : LKBDKDBONLE
{
	public uint PMBMNCFAIHG;

	public int PLIIEIMIMMA;

	public bool AFFJPPPMDLD;

	public void MCJIKJFDIIN(string BLBAOLKJKLI)
	{
		PMBMNCFAIHG = 0u;
		PLIIEIMIMMA = -1;
		AFFJPPPMDLD = false;
		if (!string.IsNullOrWhiteSpace(BLBAOLKJKLI))
		{
			string[] array = BLBAOLKJKLI.Split(';');
			uint result = 0u;
			int result2 = 0;
			if (array.Length < 1 || !uint.TryParse(array[0].Trim(), out result))
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Interact);
			}
			if (array.Length < 2 || !int.TryParse(array[1].Trim(), out result2))
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Interact);
			}
			PMBMNCFAIHG = result;
			PLIIEIMIMMA = result2;
			AFFJPPPMDLD = true;
		}
	}
}

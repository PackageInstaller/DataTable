public class BMFCIODIGAC
{
	public readonly bool LOILLEENKPO;

	public readonly int ABJMHMEFHOE;

	public readonly int CLPHKJHCDLA;

	public readonly int BGNGHDPGLFL;

	public readonly int GGJPKHGAGKD;

	public readonly int PLOJGEPEHHL;

	public BMFCIODIGAC(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 1;
		if (!LOILLEENKPO)
		{
			return;
		}
		int.TryParse(NDICKOOIFJM[0], out ABJMHMEFHOE);
		CLPHKJHCDLA = ((NDICKOOIFJM.Length > 1 && int.TryParse(NDICKOOIFJM[1], out var result)) ? result : 0);
		if (NDICKOOIFJM.Length > 2)
		{
			int[] array = NDICKOOIFJM[2].MNPKAMFPDKC(FOLNGIKNDAM.CKOIMEADDLI);
			foreach (int num in array)
			{
				BGNGHDPGLFL |= 1 << num - 1;
			}
		}
		GGJPKHGAGKD = ((NDICKOOIFJM.Length > 3 && int.TryParse(NDICKOOIFJM[3], out var result2)) ? result2 : 0);
		PLOJGEPEHHL = ((NDICKOOIFJM.Length > 4 && int.TryParse(NDICKOOIFJM[4], out var result3)) ? result3 : 0);
	}
}

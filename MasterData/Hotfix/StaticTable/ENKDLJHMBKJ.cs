using GF2.Data;

public struct ENKDLJHMBKJ
{
	public bool NGKEDGBDNKO = false;

	public DKEKACDPGJM EECICCNCEBN = DKEKACDPGJM.None;

	public DevelopProperty MAGEJNCFCBP = DevelopProperty.None;

	public PFOKKIECJCM GHOAMHPMIDO = default;

	public CJIFBEMGNMA GMMDDKGEFAI = CJIFBEMGNMA.Deascending;

	public PFOKKIECJCM ECFJNJHLJDG = default;

	public FDKDANCBOMP ABCEBBGMEJM = null;

	public ENKDLJHMBKJ(string HNJHMECDHGH)
	{
		if (!string.IsNullOrEmpty(HNJHMECDHGH))
		{
			string[] array = HNJHMECDHGH.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			EECICCNCEBN = array[0].CDDOOMEOCPC<DKEKACDPGJM>();
			GHOAMHPMIDO = new PFOKKIECJCM(array[1]);
			if (!GHOAMHPMIDO.NPIFCIFMACE && GHOAMHPMIDO.DNKINNAGKKE == 0 && !string.IsNullOrEmpty(array[1]))
			{
				MAGEJNCFCBP = array[1].FGGNFGFHFCG();
			}
			NGKEDGBDNKO = true;
			GMMDDKGEFAI = array[2].CDDOOMEOCPC<CJIFBEMGNMA>();
			ECFJNJHLJDG = new PFOKKIECJCM(array[3]);
			if (array.Length > 4 && int.TryParse(array[4], out var result) && result > 0)
			{
				ABCEBBGMEJM = new FDKDANCBOMP(result, array);
			}
		}
	}
}

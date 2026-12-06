using UnityEngine;

internal sealed class BMJIFEOLFKO
{
	internal const float GNBNHMPABFF = 0.01f;

	private const float DDJPHELILOH = 1E-06f;

	private int PELDIOPELGG = -1;

	private Vector3 KKINJNOHONA;

	private bool NNAPGEACLGI;

	public void FIGIGBIBCDI(Vector3 DAGIGOHFAGF)
	{
		KKINJNOHONA = DAGIGOHFAGF;
		NNAPGEACLGI = true;
	}

	public bool MMBEAFHMPEJ(AALDJFEKHMN BCEIOAPBEGC, Vector3 DAGIGOHFAGF)
	{
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.KKPGGMDKBDO(DAGIGOHFAGF, 0.01f))
		{
			return false;
		}
		FIGIGBIBCDI(DAGIGOHFAGF);
		return true;
	}

	public void GGMBBFPLMHH()
	{
		PELDIOPELGG = -1;
		KKINJNOHONA = default;
		NNAPGEACLGI = false;
	}

	public bool DOOPBLDOBBH(Vector3 DAGIGOHFAGF)
	{
		if (NNAPGEACLGI)
		{
			return (DAGIGOHFAGF - KKINJNOHONA).sqrMagnitude > 1E-06f;
		}
		return true;
	}

	public bool FCLDLILCAIB(AALDJFEKHMN BCEIOAPBEGC, int BFGIIHKNDPM, out JEBJGKIKIBA PMPFKPHJBBP)
	{
		PMPFKPHJBBP = default;
		if (BCEIOAPBEGC == null || BFGIIHKNDPM == PELDIOPELGG)
		{
			return false;
		}
		PELDIOPELGG = BFGIIHKNDPM;
		PMPFKPHJBBP = BCEIOAPBEGC.MCHLOJKMMPI();
		return true;
	}

	public void KDJFFBDBDMD(int BFGIIHKNDPM)
	{
		PELDIOPELGG = BFGIIHKNDPM;
	}
}

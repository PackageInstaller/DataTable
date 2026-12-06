using System.Collections.Generic;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.OnDisplacementEnd)]
internal class HGHKPBLJNIF : ENBCHGELAGL
{
	public List<NCNLJOAEJGK> LPKNPCOLKDJ;

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.OnDisplacementEnd;

	public void PKBKGFGNFBL(Unique HLENOEFFOKD, IEnumerable<NCNLJOAEJGK> LJOKKHADJFE = null)
	{
		PGLIFEADPLM = HLENOEFFOKD;
		CJFMKBOELMI = HLENOEFFOKD;
		LPKNPCOLKDJ = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		if (LJOKKHADJFE != null)
		{
			LPKNPCOLKDJ.AddRange(LJOKKHADJFE);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (LPKNPCOLKDJ != null)
		{
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(LPKNPCOLKDJ);
			LPKNPCOLKDJ = null;
		}
	}
}

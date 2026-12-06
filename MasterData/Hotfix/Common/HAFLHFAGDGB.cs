using System.Collections.Generic;
using GF2.Battle.Meta;

[IEODEIBLCDF(CEHLJPFLKEE.OnWeaponElementRestraint)]
internal class HAFLHFAGDGB : ENBCHGELAGL
{
	public ulong AIEENGEABHG;

	public int DKHBOGAMFFE;

	public int HCJPPENCLFB;

	public readonly List<uint> OJKMBFHFDFN = new List<uint>();

	public override FIEGMODNALK HEHPKOOKAIL => FIEGMODNALK.OnWeaponElementRestraint;

	public void PKBKGFGNFBL(Unique KLEKEKBHFIK, Unique GEEIOAEFEIG, ulong ECHDFDEMOHA, int FGBALLEPPIP, int CPGODOAFLFF, uint EPEFKAGCIHA)
	{
		PGLIFEADPLM = KLEKEKBHFIK;
		CJFMKBOELMI = GEEIOAEFEIG;
		AIEENGEABHG = ECHDFDEMOHA;
		DKHBOGAMFFE = CPGODOAFLFF;
		HCJPPENCLFB = FGBALLEPPIP;
		OJKMBFHFDFN.Add(EPEFKAGCIHA);
	}

	public override void Clear()
	{
		base.Clear();
		AIEENGEABHG = 0uL;
		DKHBOGAMFFE = 0;
		HCJPPENCLFB = 0;
		OJKMBFHFDFN.Clear();
	}
}

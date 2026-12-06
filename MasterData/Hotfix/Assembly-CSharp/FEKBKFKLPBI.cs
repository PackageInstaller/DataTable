using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class FEKBKFKLPBI : INFLCLFKHBA
{
	public bool DLDHEFJEILI => true;

	public bool GEMALDFBFGH => true;

	public Dictionary<GKOADLMBFME.AFMNHHPKPNN, IReadOnlyList<NLCEEFABNJI>> MEAAENBMNKN()
	{
		Dictionary<GKOADLMBFME.AFMNHHPKPNN, IReadOnlyList<NLCEEFABNJI>> dictionary = new Dictionary<GKOADLMBFME.AFMNHHPKPNN, IReadOnlyList<NLCEEFABNJI>>();
		dictionary.set_Item(GKOADLMBFME.AFMNHHPKPNN.Gun, (IReadOnlyList<NLCEEFABNJI>)new NLCEEFABNJI[11]
		{
			new GKOADLMBFME.IECAOHANCMF(),
			new GKOADLMBFME.BJLIHOGFKLN(),
			new GKOADLMBFME.EHIMIJHPHMK(),
			new GKOADLMBFME.ILMBMDNCJJI(),
			new GKOADLMBFME.KEEBHNKBBNP(),
			new GKOADLMBFME.KMMGENPHNAK(),
			new GKOADLMBFME.NEFEIELEECI(),
			new GKOADLMBFME.HKINEGEJFEL(),
			new GKOADLMBFME.GGAJJJGABCG(),
			new GKOADLMBFME.OMAHBGADCHM(),
			new GKOADLMBFME.FMBGABLPBHK()
		});
		dictionary.set_Item(GKOADLMBFME.AFMNHHPKPNN.Projectile, (IReadOnlyList<NLCEEFABNJI>)new NLCEEFABNJI[5]
		{
			new GKOADLMBFME.MBBAEKFPHGK(),
			new GKOADLMBFME.KEEBHNKBBNP(),
			new GKOADLMBFME.ENLPHLCGCHO(),
			new GKOADLMBFME.GGAJJJGABCG(),
			new GKOADLMBFME.PNEFHKBIJFO()
		});
		dictionary.set_Item(GKOADLMBFME.AFMNHHPKPNN.Skill, (IReadOnlyList<NLCEEFABNJI>)new NLCEEFABNJI[7]
		{
			new GKOADLMBFME.EGEOJBOBKDJ(),
			new GKOADLMBFME.MBBAEKFPHGK(),
			new GKOADLMBFME.KEEBHNKBBNP(),
			new GKOADLMBFME.NEMOFMBIBIE(),
			new GKOADLMBFME.GGAJJJGABCG(),
			new GKOADLMBFME.EPEOJEJPAMP(),
			new GKOADLMBFME.GONPHPJAGKI()
		});
		dictionary.set_Item(GKOADLMBFME.AFMNHHPKPNN.SkillSelf, (IReadOnlyList<NLCEEFABNJI>)new NLCEEFABNJI[7]
		{
			new GKOADLMBFME.IECAOHANCMF(),
			new GKOADLMBFME.APPPLKAIFAA(),
			new GKOADLMBFME.MBBAEKFPHGK(),
			new GKOADLMBFME.KEEBHNKBBNP(),
			new GKOADLMBFME.KMMGENPHNAK(),
			new GKOADLMBFME.GGAJJJGABCG(),
			new GKOADLMBFME.GONPHPJAGKI()
		});
		return dictionary;
	}

	public Vector3 KGPJDCNBIID(in JLIIENHGJKO NJLELAOLJLP)
	{
		if (NJLELAOLJLP.BOIFPAPMNNH)
		{
			if (!NJLELAOLJLP.PLKJEKMJGBH)
			{
				return NJLELAOLJLP.LPINMPAOFEG;
			}
			return NJLELAOLJLP.LNPKIPJIFGC;
		}
		if (NJLELAOLJLP.BMPHMDODEFF)
		{
			if (NJLELAOLJLP.LPINMPAOFEG.sqrMagnitude <= 1E-06f)
			{
				return NJLELAOLJLP.HOBODOHGLLF;
			}
			float maxRadiansDelta = NJLELAOLJLP.FMHFMICHAHG * ((float)Math.PI / 180f) * NJLELAOLJLP.NOINMHMPKMJ;
			return Vector3.RotateTowards(NJLELAOLJLP.LPINMPAOFEG, NJLELAOLJLP.HOBODOHGLLF, maxRadiansDelta, 0f);
		}
		return NJLELAOLJLP.LPINMPAOFEG;
	}

	public FEKBKFKLPBI()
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

	private Vector3 OKMFGGCHPHC(in JLIIENHGJKO NJLELAOLJLP)
	{
		return KGPJDCNBIID(in NJLELAOLJLP);
	}

	Vector3 INFLCLFKHBA.KGPJDCNBIID(in JLIIENHGJKO NJLELAOLJLP)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OKMFGGCHPHC
		return this.OKMFGGCHPHC(in NJLELAOLJLP);
	}
}

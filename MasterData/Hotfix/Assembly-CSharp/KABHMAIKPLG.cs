using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class KABHMAIKPLG : FMABEJIKOKB, KJKCOMAABEA, GEPNBLDKMLJ
{
	private BDMBBEEBBJP DNCPDCJEAIG;

	[CompilerGenerated]
	private fix64 IKEJJAEGGMI__BackingField;

	[CompilerGenerated]
	private bool HCOPCHMGKMF__BackingField;

	private float DBIOKGKGJIM;

	public fix64 DHJPNEAFOLG
	{
		[CompilerGenerated]
		get
		{
			return IKEJJAEGGMI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKEJJAEGGMI__BackingField = value;
		}
	}

	public bool MIINAJAPLHL
	{
		[CompilerGenerated]
		get
		{
			return HCOPCHMGKMF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HCOPCHMGKMF__BackingField = value;
		}
	}

	public void BHMFPGBDHBB(float CLADEHMHDOH = 5f)
	{
		DBIOKGKGJIM = Time.timeSinceLevelLoad + CLADEHMHDOH;
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		fix64 fix65 = MOHALEILIJB(ref FFABEPFMOEI);
		if (fix64.IBNIKKECHNI(DHJPNEAFOLG, fix65))
		{
			DHJPNEAFOLG = fix65;
			DNCPDCJEAIG.DIMLPEDMIBI.DBFNAPFGDDE(HBEDBKCMDME.BMKHKCLJPMK(fix65.AEGDKGKFIEC()), EBBOKNPMCDD: true);
		}
	}

	public override void Destroy()
	{
	}

	public virtual bool PJCFKGGBMIJ()
	{
		return DHJPNEAFOLG.MOKLNBFLMFP() <= 0;
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		DBIOKGKGJIM = 0f;
	}

	public KABHMAIKPLG(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		DHJPNEAFOLG = fix64.MEKONCAOKFG(1f);
	}

	public override void Init()
	{
	}

	private fix64 MOHALEILIJB(ref fix64 FFABEPFMOEI)
	{
		if (MIINAJAPLHL)
		{
			return fix64.MEKONCAOKFG(1);
		}
		if (Time.timeSinceLevelLoad > DBIOKGKGJIM)
		{
			return FFABEPFMOEI;
		}
		return fix64.MEKONCAOKFG(1);
	}
}

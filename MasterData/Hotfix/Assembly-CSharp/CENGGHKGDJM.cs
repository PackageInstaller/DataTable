using UnityEngine;

public class CENGGHKGDJM : FCPEIKLHALJ
{
	public MonsterBase IGHOKCLHMJE;

	public Vector3 EEOEMPLLCFG;

	private Vector3 ILHBEDONNOL = new Vector3(0f, 0f, -1f);

	public override void HMIFNPKNFHN(MonsterBase IGHOKCLHMJE)
	{
		base.HMIFNPKNFHN(IGHOKCLHMJE);
		this.IGHOKCLHMJE = IGHOKCLHMJE;
		int count = ABJMFPKFPCC.PCKKJKAIPJN.Count;
		for (int i = 0; i < count; i++)
		{
			if (ABJMFPKFPCC.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().PHHAECLGLDO)
			{
				IGHOKCLHMJE.GDIJMOKCDPD(0f);
				IGHOKCLHMJE.GDIJMOKCDPD(120f);
				IGHOKCLHMJE.GDIJMOKCDPD(240f);
			}
		}
	}

	public void BHMEPLNKGKA(MonsterBase IGHOKCLHMJE)
	{
		if (ABJMFPKFPCC.OICPBBBMPPH <= 0f)
		{
			EEOEMPLLCFG = ILHBEDONNOL;
			AEDFNKOPEKF = true;
		}
		else
		{
			AEDFNKOPEKF = false;
		}
	}

	public CENGGHKGDJM(FIOBGBFIHDB ABJMFPKFPCC)
		: base(ABJMFPKFPCC)
	{
		EEOEMPLLCFG = new Vector3(0f, 0f, -1f);
		GBLJEPILGAB = 0;
	}

	public override void BHJJHABHLIL(MonsterBase IGHOKCLHMJE)
	{
		base.BHJJHABHLIL(IGHOKCLHMJE);
		IGHOKCLHMJE.isPalsyed = true;
		if (EEOEMPLLCFG == ILHBEDONNOL)
		{
			EEOEMPLLCFG = IGHOKCLHMJE.rigidbody.velocity;
		}
		IGHOKCLHMJE.rigidbody.velocity = Vector2.zero;
		BHMEPLNKGKA(IGHOKCLHMJE);
	}
}

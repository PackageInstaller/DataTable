using UnityEngine;

public class FDFAAEKJIHN : FCPEIKLHALJ
{
	public MonsterBase IGHOKCLHMJE;

	public FDFAAEKJIHN(FIOBGBFIHDB ABJMFPKFPCC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -52;
		/*Error near IL_0004: Unknown opcode: 0xFE3A*/;
	}

	public override void HMIFNPKNFHN(MonsterBase IGHOKCLHMJE)
	{
		base.HMIFNPKNFHN(IGHOKCLHMJE);
		this.IGHOKCLHMJE = IGHOKCLHMJE;
		int count = ABJMFPKFPCC.PCKKJKAIPJN.Count;
		for (int i = 0; i < count; i++)
		{
			if (ABJMFPKFPCC.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().JPDPHOGDIGI)
			{
				PoisonCloud component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.Poisoning, IGHOKCLHMJE.transform.position, Quaternion.identity).GetComponent<PoisonCloud>();
				component.elementProperty = new FIOBGBFIHDB(ABJMFPKFPCC.JKJFFNKCNIF);
				component.elementProperty.EDNHLIPEAFN = ABJMFPKFPCC.EDNHLIPEAFN;
				component.elementProperty.OICPBBBMPPH = ABJMFPKFPCC.OICPBBBMPPH;
				component.elementProperty.DJBFJOBJEHN = ABJMFPKFPCC.DJBFJOBJEHN;
				component.elementProperty.OAGHCNJHBFJ = ABJMFPKFPCC.OAGHCNJHBFJ;
				component.elementProperty.CAGJLCGHNGI = ABJMFPKFPCC.CAGJLCGHNGI;
				component.elementProperty.PCKKJKAIPJN = ABJMFPKFPCC.PCKKJKAIPJN;
			}
		}
	}

	public override void BHJJHABHLIL(MonsterBase IGHOKCLHMJE)
	{
		if (ABJMFPKFPCC != null)
		{
			MEKBCNDEDFP += Time.deltaTime;
			_ = ABJMFPKFPCC.CAGJLCGHNGI;
			_ = 0f;
			if (MEKBCNDEDFP >= 1f / ABJMFPKFPCC.CAGJLCGHNGI)
			{
				IGHOKCLHMJE.NHMNKCHKFHM(GBLJEPILGAB);
				MEKBCNDEDFP -= 1f / ABJMFPKFPCC.CAGJLCGHNGI;
				ABJMFPKFPCC.OICPBBBMPPH -= 1f / ABJMFPKFPCC.CAGJLCGHNGI;
			}
			BHMEPLNKGKA();
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

public class KBOAENIGFPA : FCPEIKLHALJ
{
	public MonsterBase IGHOKCLHMJE;

	public override void BHMEPLNKGKA()
	{
		if (ABJMFPKFPCC.OICPBBBMPPH <= 0f)
		{
			IGHOKCLHMJE.velocityRate = 1f;
			AEDFNKOPEKF = true;
		}
		else
		{
			AEDFNKOPEKF = false;
		}
	}

	public override void BHJJHABHLIL(MonsterBase IGHOKCLHMJE)
	{
		if (ABJMFPKFPCC != null)
		{
			MEKBCNDEDFP += Time.deltaTime;
			_ = ABJMFPKFPCC.CAGJLCGHNGI;
			_ = 0f;
			IGHOKCLHMJE.velocityRate = 0.6f;
			HCKOPDOEHLO(IGHOKCLHMJE);
			if (MEKBCNDEDFP >= 1f / ABJMFPKFPCC.CAGJLCGHNGI)
			{
				MEKBCNDEDFP -= 1f / ABJMFPKFPCC.CAGJLCGHNGI;
				ABJMFPKFPCC.OICPBBBMPPH -= 1f / ABJMFPKFPCC.CAGJLCGHNGI;
			}
			BHMEPLNKGKA();
		}
	}

	public KBOAENIGFPA(FIOBGBFIHDB ABJMFPKFPCC, MonsterBase BDEHJCMAHPG)
		: base(ABJMFPKFPCC)
	{
		IGHOKCLHMJE = BDEHJCMAHPG;
	}

	public void HCKOPDOEHLO(MonsterBase IGHOKCLHMJE)
	{
		if (SingleTon<PlayerComponents>.IMEHFOJFKKB == null || SingleTon<PlayerComponents>.IMEHFOJFKKB.skills == null)
		{
			return;
		}
		List<JECAKIAOABP> skills = SingleTon<PlayerComponents>.IMEHFOJFKKB.skills;
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills.get_Item(i).JKJFFNKCNIF == 6 && skills.get_Item(i).EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().ANNOEKLGFAO)
			{
				IGHOKCLHMJE.velocityRate = 0.4f;
			}
		}
	}
}

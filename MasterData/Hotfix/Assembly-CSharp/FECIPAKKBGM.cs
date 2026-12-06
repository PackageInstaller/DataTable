using UnityEngine;

public class FECIPAKKBGM : NNPGLAJLNAD, LNCHMBEDHHA
{
	public const int GDLCPKBOKAK = -1;

	private int KJKFHLIFMCG = -1;

	public override CGNOBJICPKD OHECJJNOFJH => CGNOBJICPKD.Full;

	public string FLBFKNJAJHJ
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	protected override void HEDCNIKFCDC()
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.Skill);
		KJKFHLIFMCG = JMPFMEIHELG.OOCOIBFDPPE("SkillSlot");
		EPMHCKALLEN();
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		int num = JMPFMEIHELG.OOCOIBFDPPE("SkillSlot");
		if (num != KJKFHLIFMCG)
		{
			KJKFHLIFMCG = num;
			EPMHCKALLEN();
		}
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.Skill);
		KJKFHLIFMCG = -1;
	}

	private void CLADAMEOKNK()
	{
		JMPFMEIHELG.HOFNHGOGACB("IsSkill", IMBDBDFDNLH: false);
	}

	private void EPMHCKALLEN()
	{
		if (KJKFHLIFMCG >= 0)
		{
			if (!OMENOJDAHHI.CMICIHCEDJD.TryGetValue(KJKFHLIFMCG, out var value))
			{
				Debug.LogError($"Skill animation tag is not configured, slot:{KJKFHLIFMCG}");
			}
			else
			{
				PADJHECFOCO(value, 0, 0.1f);
			}
		}
	}
}

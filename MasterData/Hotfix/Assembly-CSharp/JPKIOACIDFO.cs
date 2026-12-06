using UnityEngine;

public class JPKIOACIDFO : NNPGLAJLNAD, OMMJFDDFHCO
{
	private int KJKFHLIFMCG = -1;

	public override CGNOBJICPKD OHECJJNOFJH
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private void CLADAMEOKNK()
	{
		JMPFMEIHELG.HOFNHGOGACB("IsHalfSkill", IMBDBDFDNLH: false);
	}

	public bool JJCOBDLMEKD()
	{
		return JMPFMEIHELG.HMJGALHBBFB("IsHalfSkill");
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

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		DGDOKEJAEMN(GOEDKIPMIBO.BONLNAAJLPO, JKNJPNHNFMA.OONPPDDLLNL.IOKNADIGOCO);
		KJKFHLIFMCG = JMPFMEIHELG.OOCOIBFDPPE("SkillSlot");
		EPMHCKALLEN();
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
				PADJHECFOCO(value, 1, 0.1f);
			}
		}
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		CLLKJOLDFEE(GOEDKIPMIBO.BONLNAAJLPO);
		JMPFMEIHELG.HOFNHGOGACB("IsHalfSkill", IMBDBDFDNLH: false);
		base.AKACFDCEELM(FNMMBOGECDA);
	}

	public string[] FBFMMNDCNNC()
	{
		return new string[1] { "IsHalfSkill" };
	}
}

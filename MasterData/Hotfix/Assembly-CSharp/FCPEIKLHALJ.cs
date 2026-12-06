using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public abstract class FCPEIKLHALJ
{
	public int GBLJEPILGAB = 1;

	public float MEKBCNDEDFP;

	public FIOBGBFIHDB ABJMFPKFPCC;

	public bool AEDFNKOPEKF;

	public unsafe virtual void BHMEPLNKGKA()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		if ((float)/*Error near IL_0006: Stack underflow*/ != (float)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Invalid field token*/;
	}

	public virtual void GBNLNMMHKLB(float LMPKNNDBFFF)
	{
		ABJMFPKFPCC.OICPBBBMPPH = LMPKNNDBFFF;
	}

	public virtual void BHJJHABHLIL(MonsterBase IGHOKCLHMJE)
	{
		if (ABJMFPKFPCC != null && !AEDFNKOPEKF)
		{
			MEKBCNDEDFP += Time.deltaTime;
			if (ABJMFPKFPCC.CAGJLCGHNGI == 0f)
			{
				LoggerHelper.Error("元素伤害频率不能为0！！！");
			}
			if (MEKBCNDEDFP >= 1f / ABJMFPKFPCC.CAGJLCGHNGI)
			{
				IGHOKCLHMJE.NHMNKCHKFHM(GBLJEPILGAB);
				MEKBCNDEDFP -= 1f / ABJMFPKFPCC.CAGJLCGHNGI;
				ABJMFPKFPCC.OICPBBBMPPH -= 1f / ABJMFPKFPCC.CAGJLCGHNGI;
			}
		}
	}

	public virtual void HMIFNPKNFHN(MonsterBase IGHOKCLHMJE)
	{
		if (ABJMFPKFPCC != null)
		{
			AEDFNKOPEKF = true;
			MEKBCNDEDFP = 0f;
		}
	}

	public FCPEIKLHALJ(FIOBGBFIHDB ABJMFPKFPCC)
	{
		this.ABJMFPKFPCC = new FIOBGBFIHDB(ABJMFPKFPCC.JKJFFNKCNIF);
		this.ABJMFPKFPCC.EDNHLIPEAFN = ABJMFPKFPCC.EDNHLIPEAFN;
		this.ABJMFPKFPCC.OICPBBBMPPH = ABJMFPKFPCC.OICPBBBMPPH;
		this.ABJMFPKFPCC.DJBFJOBJEHN = ABJMFPKFPCC.DJBFJOBJEHN;
		this.ABJMFPKFPCC.OAGHCNJHBFJ = ABJMFPKFPCC.OAGHCNJHBFJ;
		this.ABJMFPKFPCC.CAGJLCGHNGI = ABJMFPKFPCC.CAGJLCGHNGI;
		this.ABJMFPKFPCC.PCKKJKAIPJN = ABJMFPKFPCC.PCKKJKAIPJN;
		GBLJEPILGAB += (int)ABJMFPKFPCC.OAGHCNJHBFJ;
		AEDFNKOPEKF = false;
		MEKBCNDEDFP = 0f;
	}
}

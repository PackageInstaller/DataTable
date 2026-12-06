using System.Collections.Generic;
using System.Text;
using GF2.Battle.Meta;

[AKKEFECJKHH]
internal class CBMEPEOPAGE : NBHGBMOLMBH
{
	public IReadOnlyList<int> MNLOBDNHMLN;

	public string CCBIKANMHGI;

	public Unique PKEJOBCGOLJ;

	[AKKEFECJKHH]
	public IReadOnlyList<uint> EDAKDFAHPEE;

	protected override void FJMPDHPGCLH()
	{
		MNLOBDNHMLN = null;
		CCBIKANMHGI = null;
		PKEJOBCGOLJ = default;
		EDAKDFAHPEE = null;
	}

	public override string JBGCBJKFMMD(JHIPCCLDIPC JGKAHBPHPFO)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (MNLOBDNHMLN != null)
		{
			stringBuilder.Append("buffIds:").Append(string.Join("|", MNLOBDNHMLN));
		}
		stringBuilder.Append(" 寄存变量:").Append(CCBIKANMHGI).Append(" 齐射技能:");
		if (EDAKDFAHPEE != null)
		{
			stringBuilder.Append(string.Join(",", EDAKDFAHPEE));
		}
		return stringBuilder.ToString();
	}

	protected override PJMGLJMCBAL AAEKKHJGJPG()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

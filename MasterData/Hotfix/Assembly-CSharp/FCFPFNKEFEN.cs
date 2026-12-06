using System.Collections.Generic;

public class FCFPFNKEFEN : CBGDCPAEKOF
{
	public override byte IAFJDOGNNLM
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override List<MLMMPABNOGP> FDDGLFNJIBK(byte[] DMLAAAJAFLL)
	{
		if (AJOLKBDEEKI == 0)
		{
			MLDAFJNLOII(DMLAAAJAFLL);
		}
		if (BONCLPDJIMF == null)
		{
			GHPEODIDHAF(DMLAAAJAFLL);
		}
		if (HBOJFENGGDK == null)
		{
			DIPKFPOAKJL(DMLAAAJAFLL);
		}
		if (AMJGFMFCEPA == null)
		{
			AMJGFMFCEPA = NGGCPPGNKOP(APIHEGEFPBA: true);
		}
		return base.FDDGLFNJIBK(DMLAAAJAFLL);
	}

	protected override void EGOGAPGDKJL(MLMMPABNOGP NNCOHMGCOJD, ref List<byte> DMLAAAJAFLL)
	{
		if (AMJGFMFCEPA == null)
		{
			AMJGFMFCEPA = NGGCPPGNKOP(APIHEGEFPBA: false);
		}
		base.EGOGAPGDKJL(NNCOHMGCOJD, ref DMLAAAJAFLL);
	}

	private Dictionary<uint, uint> NGGCPPGNKOP(bool APIHEGEFPBA)
	{
		uint mIGNINMBJFH = MGBILBPFPJF.MLDAFJNLOII(AJOLKBDEEKI, CBIHNIOPCKJ);
		List<uint> list = MGBILBPFPJF.PKJJFFIGDBB(AJOLKBDEEKI, mIGNINMBJFH, BONCLPDJIMF, HBOJFENGGDK);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			uint num = (uint)i;
			if (APIHEGEFPBA)
			{
				dictionary.Add(num, list.get_Item(i));
			}
			else if (!dictionary.ContainsKey(list.get_Item(i)))
			{
				dictionary.Add(list.get_Item(i), num);
			}
		}
		return dictionary;
	}
}

using System.Collections.Generic;

public class NBNMGHAKPOK : LMEBKAJBLKH
{
	private readonly Queue<DCDGFNLILCJ> LJPGLEGGOOL = new Queue<DCDGFNLILCJ>();

	private DCDGFNLILCJ ACGEEBHFAAC;

	public bool JGGNPPHGFLI;

	private FOLIEOFGDCF OGAHJJLDFAI;

	private bool GFFCMAFOLLD()
	{
		return LJPGLEGGOOL.Count > 0;
	}

	public NBNMGHAKPOK(FOLIEOFGDCF HLENOEFFOKD)
	{
		OGAHJJLDFAI = HLENOEFFOKD;
	}

	public void BFJDOMEGHFN()
	{
		if (ACGEEBHFAAC != null && !ACGEEBHFAAC.EJDNGDNKGOK())
		{
			OGAHJJLDFAI.JILALONNJLE.PPLFOJFOEFD.LMJEEKKJPBE();
		}
		NIJCKENBIHJ();
	}

	private void GDBBJCACCJM()
	{
		if (ACGEEBHFAAC != null && ACGEEBHFAAC.EJDNGDNKGOK())
		{
			ACGEEBHFAAC = null;
		}
	}

	private bool FOMPFFHJJJM()
	{
		GDBBJCACCJM();
		if (ACGEEBHFAAC == null && GFFCMAFOLLD())
		{
			KMDEGGEEDPL();
			ACGEEBHFAAC.DGFCIHCNDKP();
			return true;
		}
		return false;
	}

	public bool IOMFMLDBLNF()
	{
		if (LJPGLEGGOOL.Count == 0)
		{
			if (ACGEEBHFAAC != null)
			{
				return ACGEEBHFAAC.EJDNGDNKGOK();
			}
			return true;
		}
		return false;
	}

	public void PMGDPILBKOB(DCDGFNLILCJ FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null)
		{
			return;
		}
		if (!JGGNPPHGFLI && !IOMFMLDBLNF())
		{
			NKPCJIMOOLG.HCACLDKOOCC("当前存在未结束的动作!");
		}
		if (FJIJPJEHALB.NCHPFOOOJIJ())
		{
			LJPGLEGGOOL.Enqueue(FJIJPJEHALB);
			if (FOMPFFHJJJM())
			{
				ACGEEBHFAAC.Update();
				GDBBJCACCJM();
			}
		}
		else
		{
			NKPCJIMOOLG.NHADPLDNKPF($"角色{FJIJPJEHALB.GPBNJHGOAIM()}已经标记为死亡,收到意外指令{FJIJPJEHALB.GetType()}");
			FJIJPJEHALB.HOBJOPKIAIN(JEOCDBIGPGD: false);
		}
	}

	public void Update()
	{
		do
		{
			FOMPFFHJJJM();
			if (ACGEEBHFAAC != null && !ACGEEBHFAAC.EJDNGDNKGOK())
			{
				ACGEEBHFAAC.Update();
			}
			GDBBJCACCJM();
		}
		while (ACGEEBHFAAC == null && GFFCMAFOLLD());
	}

	public void NIJCKENBIHJ()
	{
		foreach (DCDGFNLILCJ item in LJPGLEGGOOL)
		{
			item.CMDIPCEEPHO();
		}
		LJPGLEGGOOL.Clear();
		ACGEEBHFAAC?.CMDIPCEEPHO();
		ACGEEBHFAAC = null;
	}

	private void KMDEGGEEDPL()
	{
		ACGEEBHFAAC = LJPGLEGGOOL.Dequeue();
	}
}

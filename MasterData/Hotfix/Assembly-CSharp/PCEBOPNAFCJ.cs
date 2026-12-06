using System.Collections.Generic;
using GF.DarKov.AVG;

internal sealed class PCEBOPNAFCJ
{
	private readonly List<DarKovAVGBacklogEntry> BPFIAEGFEME = new List<DarKovAVGBacklogEntry>();

	private DarKovAVGBacklogEntry GHNIFPKMKKM;

	public IReadOnlyList<DarKovAVGBacklogEntry> LDLNLDKLPCA => BPFIAEGFEME;

	public int PLOJGEPEHHL => BPFIAEGFEME.Count;

	public bool OCNGOBCFBFB => GHNIFPKMKKM != null;

	public IReadOnlyList<DarKovAVGBacklogEntry> GDOEKGIEMNB()
	{
		if (GHNIFPKMKKM == null)
		{
			return BPFIAEGFEME;
		}
		List<DarKovAVGBacklogEntry> list = new List<DarKovAVGBacklogEntry>(BPFIAEGFEME.Count + 1);
		list.AddRange(BPFIAEGFEME);
		list.Add(GHNIFPKMKKM);
		return list;
	}

	public void CGJBMMNBHOB()
	{
		GHNIFPKMKKM = null;
	}

	public void MKBEBOFGGKC()
	{
		if (GHNIFPKMKKM != null)
		{
			BPFIAEGFEME.Add(GHNIFPKMKKM);
			GHNIFPKMKKM = null;
		}
	}

	public void DPKIFEBIKEK()
	{
		BPFIAEGFEME.Clear();
		GHNIFPKMKKM = null;
	}

	public void CKBOKHNDKOO(string DDDBJCFCICI, string EFAOABPGIJN)
	{
		BPFIAEGFEME.Add(new DarKovAVGBacklogEntry(NPKCMHBECDP.Selection, DDDBJCFCICI, string.Empty, EFAOABPGIJN));
	}

	public void HHMDONFPJEE(string DDDBJCFCICI, DarKovAVGDialogueLine ODKPJDPIGOE)
	{
		if (ODKPJDPIGOE == null)
		{
			GHNIFPKMKKM = null;
			return;
		}
		string cDDHFHBBCMD;
		if (string.IsNullOrWhiteSpace(ODKPJDPIGOE.displayName))
		{
			cDDHFHBBCMD = (string.IsNullOrWhiteSpace(ODKPJDPIGOE.speaker) ? "旁白" : ODKPJDPIGOE.speaker);
		}
		else
		{
			cDDHFHBBCMD = ODKPJDPIGOE.displayName;
		}
		GHNIFPKMKKM = new DarKovAVGBacklogEntry(NPKCMHBECDP.Dialogue, DDDBJCFCICI, cDDHFHBBCMD, ODKPJDPIGOE.text);
	}
}

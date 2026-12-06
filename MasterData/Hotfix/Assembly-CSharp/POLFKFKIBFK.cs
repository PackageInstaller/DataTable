using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class POLFKFKIBFK
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private readonly MKHGICGKFKH GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private readonly List<int> JJKBEAIEPPH__BackingField;

	[CompilerGenerated]
	private readonly List<int> FCPJNOGHGAO__BackingField;

	[CompilerGenerated]
	private readonly List<int> JJIFELONEBC__BackingField;

	[CompilerGenerated]
	private readonly List<int> LGNCMMPLPAA__BackingField;

	public uint MNNAJCJBGPO;

	private readonly HashSet<int> HEPFKFJKOJK = new HashSet<int>();

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
	}

	public MKHGICGKFKH NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
	}

	public List<int> EIJHCFIFEOE
	{
		[CompilerGenerated]
		get
		{
			return JJKBEAIEPPH__BackingField;
		}
	}

	public List<int> MOMDNMIEKKE
	{
		[CompilerGenerated]
		get
		{
			return FCPJNOGHGAO__BackingField;
		}
	}

	public List<int> PNKOHEKIGCP
	{
		[CompilerGenerated]
		get
		{
			return JJIFELONEBC__BackingField;
		}
	}

	public List<int> ICEANNMBOCO
	{
		[CompilerGenerated]
		get
		{
			return LGNCMMPLPAA__BackingField;
		}
	}

	private void OKFANIEHMFO(string GDOIMPJOAPF)
	{
		if (string.IsNullOrWhiteSpace(GDOIMPJOAPF))
		{
			return;
		}
		string[] array = GDOIMPJOAPF.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length != 2 || !int.TryParse(array2[0], out var result) || result != 1)
			{
				continue;
			}
			string[] array3 = array2[1].Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				if (int.TryParse(array3[j], out var result2) && result2 > 0)
				{
					HEPFKFJKOJK.Add(result2);
				}
			}
		}
	}

	public bool IFKHIOIJJHC(int IHCHOJFOAAJ)
	{
		if (NLCEOGLCJCH == MKHGICGKFKH.EsTargetEnemyKill)
		{
			return HEPFKFJKOJK.Contains(IHCHOJFOAAJ);
		}
		if (!EIJHCFIFEOE.Contains(IHCHOJFOAAJ) && !MOMDNMIEKKE.Contains(IHCHOJFOAAJ) && !PNKOHEKIGCP.Contains(IHCHOJFOAAJ))
		{
			return ICEANNMBOCO.Contains(IHCHOJFOAAJ);
		}
		return true;
	}

	public POLFKFKIBFK(uint IHCHOJFOAAJ, MKHGICGKFKH PAPJDGEPNMB, int BLCLOBPBEPG, List<int> BGHNGDJOPPC, List<int> MLFAICGELIL, List<int> MOJFFFDCIOM, List<int> BJLEOIPFPBO, string GDOIMPJOAPF = null)
	{
		EEHILFMHHOH__BackingField = IHCHOJFOAAJ;
		GGIBMDEDJKI__BackingField = PAPJDGEPNMB;
		MNNAJCJBGPO = (uint)Math.Max(BLCLOBPBEPG, 1);
		JJKBEAIEPPH__BackingField = BGHNGDJOPPC;
		FCPJNOGHGAO__BackingField = MLFAICGELIL;
		JJIFELONEBC__BackingField = MOJFFFDCIOM;
		LGNCMMPLPAA__BackingField = BJLEOIPFPBO;
		if (PAPJDGEPNMB == MKHGICGKFKH.EsTargetEnemyKill)
		{
			OKFANIEHMFO(GDOIMPJOAPF);
		}
	}
}

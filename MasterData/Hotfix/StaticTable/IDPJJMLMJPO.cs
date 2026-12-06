using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IDPJJMLMJPO : HCJBDCOCNMO
{
	[CompilerGenerated]
	private uint GFMHJIJKMOC__BackingField;

	[CompilerGenerated]
	private int MEDCBNBNKBJ__BackingField;

	public IReadOnlyList<(uint BuffId, uint CellId)> BKNKKNBBGNM = Array.Empty<(uint, uint)>();

	public uint IMMLAELBCLA
	{
		[CompilerGenerated]
		get
		{
			return GFMHJIJKMOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFMHJIJKMOC__BackingField = value;
		}
	}

	public int ECPHDCOPOIK
	{
		[CompilerGenerated]
		get
		{
			return MEDCBNBNKBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MEDCBNBNKBJ__BackingField = value;
		}
	}

	private void LPDLGLBDOAJ(string FCMKJABEDAA)
	{
		if (string.IsNullOrEmpty(FCMKJABEDAA))
		{
			return;
		}
		string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		List<(uint, uint)> list = new List<(uint, uint)>(array.Length);
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array3.Length == 2 && uint.TryParse(array3[0], out var result) && uint.TryParse(array3[1], out var result2))
			{
				list.Add((result, result2));
			}
		}
		BKNKKNBBGNM = list;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		IMMLAELBCLA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[1].BBIDCLOJABF());
		ECPHDCOPOIK = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		if (AGPGLEMOGIM.Length > 3)
		{
			LPDLGLBDOAJ(AGPGLEMOGIM[3]);
		}
	}
}

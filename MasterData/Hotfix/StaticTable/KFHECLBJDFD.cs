using System;
using System.Collections.Generic;

public class KFHECLBJDFD : HCJBDCOCNMO
{
	public int[] FGIHGMPLHCM = Array.Empty<int>();

	public int[] CHJJDNNLJGM = Array.Empty<int>();

	public int APPDBAJLLFG;

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		FGIHGMPLHCM = GLNBIGACHDK((AGPGLEMOGIM.Length > 1) ? AGPGLEMOGIM[1] : string.Empty);
		CHJJDNNLJGM = GLNBIGACHDK((AGPGLEMOGIM.Length > 2) ? AGPGLEMOGIM[2] : string.Empty);
		APPDBAJLLFG = 3;
		if (AGPGLEMOGIM.Length > 3 && !string.IsNullOrEmpty(AGPGLEMOGIM[3]))
		{
			if (!int.TryParse(AGPGLEMOGIM[3], out var result) || (result != 1 && result != 2 && result != 3))
			{
				NKPCJIMOOLG.HCACLDKOOCC("StayStageCell camp relation must be 1, 2, or 3, got: " + AGPGLEMOGIM[3]);
				APPDBAJLLFG = 0;
			}
			else
			{
				APPDBAJLLFG = result;
			}
		}
	}

	public bool NHMNKCHKFHM(int OFOAMMBLHFG)
	{
		for (int i = 0; i < FGIHGMPLHCM.Length; i++)
		{
			if (FGIHGMPLHCM[i] == OFOAMMBLHFG)
			{
				return true;
			}
		}
		if (CHJJDNNLJGM.Length == 0)
		{
			return false;
		}
		LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById((uint)OFOAMMBLHFG);
		if (dataById == null)
		{
			return false;
		}
		for (int j = 0; j < CHJJDNNLJGM.Length; j++)
		{
			if (CHJJDNNLJGM[j] == dataById.FODFFADPLDA)
			{
				return true;
			}
		}
		return false;
	}

	private static int[] GLNBIGACHDK(string AOFIBJHNADB)
	{
		if (string.IsNullOrEmpty(AOFIBJHNADB))
		{
			return Array.Empty<int>();
		}
		string[] array = AOFIBJHNADB.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		int[] result2 = ((list.Count > 0) ? list.ToArray() : Array.Empty<int>());
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return result2;
	}
}

using System.Collections.Generic;
using UnityEngine;

public static class BCNJPCAJFPE
{
	private const int DPLNKOCJMGA = 1;

	public static void PADJHECFOCO(int CFOJAGIBLJB, GameObject GMGFIDINPKJ, uint PFBLOBDFEIH, uint[] JKBPPJFLFLL, uint BFBLPGCMEBF, List<uint> PMKNHHLIELO)
	{
		if (CFOJAGIBLJB == 0 || !Application.isPlaying)
		{
			return;
		}
		HMPMFFELAPA.KPCECKEDIJD(PFBLOBDFEIH, BFBLPGCMEBF, out var NEIECDLMAOC, out var LIGKODKEHFE);
		MINFKMCIPBJ dataById = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(1L, ignoreEmpty: true);
		string text = ((dataById == null) ? string.Empty : dataById.JKHGACPNEMP);
		string text2 = ((dataById == null) ? string.Empty : dataById.ELNHEKLHDIE);
		string[] array;
		string[] array2;
		if (JKBPPJFLFLL != null && JKBPPJFLFLL.Length != 0)
		{
			int num = JKBPPJFLFLL.Length;
			array = new string[num];
			array2 = new string[num];
			for (int i = 0; i < num; i++)
			{
				uint oBPCDBEKMAJ = JKBPPJFLFLL[i];
				uint nBILAPPPOIN = ((PMKNHHLIELO != null && PMKNHHLIELO.Count > i) ? PMKNHHLIELO.get_Item(i) : 0u);
				HMPMFFELAPA.BKNDLJMLFAO(oBPCDBEKMAJ, nBILAPPPOIN, out var MAIOGAJDLBD, out var GKEEAHPHADA);
				array[i] = (string.IsNullOrEmpty(MAIOGAJDLBD) ? text : MAIOGAJDLBD);
				array2[i] = (string.IsNullOrEmpty(GKEEAHPHADA) ? text2 : GKEEAHPHADA);
			}
		}
		else
		{
			array = new string[1] { text };
			array2 = new string[1] { text2 };
		}
		CGBMGEDJEOK.GIHGGCIHBLK(CFOJAGIBLJB, GMGFIDINPKJ, NEIECDLMAOC, LIGKODKEHFE, array, array2, 1f, OEHIBBCOGFI: true);
	}

	public static void OFCHJEBIIKP(int CFOJAGIBLJB, GameObject GMGFIDINPKJ)
	{
		if (CFOJAGIBLJB != 0)
		{
			CGBMGEDJEOK.BGDBJAEOCMN(CFOJAGIBLJB, GMGFIDINPKJ);
		}
	}
}

using CommonFrameWork;
using UnityEngine;

public class OOECKAGMNDL : NEMEANFGFJM
{
	public override void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ)
	{
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"listMonopolyPointResourcesDatas can't find data! id = {IHCHOJFOAAJ}");
		}
		else if (!string.IsNullOrEmpty(dataById.OEHBJHOIKDN))
		{
			if (null == GLJNNIENOBL)
			{
				string lJOKKHADJFE = KNEIEALBCIK.OPGMMCKPDLJ + "/" + dataById.OEHBJHOIKDN + ".prefab";
				GLJNNIENOBL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			}
			PMCPLKKFLPK(NMMILDIJDLE);
		}
	}
}

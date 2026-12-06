using CommonFrameWork;
using UnityEngine;

public class JECCAIJADGL : NEMEANFGFJM
{
	public override void NALMLFBHNBK()
	{
		if (!(null == GLJNNIENOBL))
		{
			GLJNNIENOBL.SetActive(value: false);
			GLJNNIENOBL.transform.SetParent(null);
		}
	}

	public override void GCOIBHGFMOC()
	{
		if (null != GLJNNIENOBL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GLJNNIENOBL);
		}
		GLJNNIENOBL = null;
	}

	public override void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ)
	{
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			Debug.LogError($"找不到MonopolyPointResourcesDatas表数据! id = {IHCHOJFOAAJ}");
		}
		else if (!string.IsNullOrEmpty(dataById.BGNGHDPGLFL))
		{
			if (null == GLJNNIENOBL)
			{
				string lJOKKHADJFE = KNEIEALBCIK.MKOAPFHOOAG + "/" + dataById.BGNGHDPGLFL + ".prefab";
				GLJNNIENOBL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			}
			if (PMCPLKKFLPK(NMMILDIJDLE))
			{
				GLJNNIENOBL.transform.SetAsLastSibling();
			}
		}
	}
}

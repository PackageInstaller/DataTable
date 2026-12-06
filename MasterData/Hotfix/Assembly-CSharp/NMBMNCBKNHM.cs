using System;
using System.Runtime.CompilerServices;
using IWanna;
using UnityEngine;

public class NMBMNCBKNHM : GPKCGBMBCFN, BBDLMJHBGNJ, KEACCMCJOOH
{
	[CompilerGenerated]
	private Action DANBDNCODGE__BackingField;

	private bool DLPLOAGPAPN;

	private JBEAJBNGAHC BGFANJAPAOK = new JBEAJBNGAHC();

	public Action LCJPHCHEHGO
	{
		[CompilerGenerated]
		get
		{
			return DANBDNCODGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DANBDNCODGE__BackingField = value;
		}
	}

	private DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.EMLIFKNOFMP;

	public void KDJGOAOGOLM()
	{
		KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
		BFBOFABHFJK.GCOIBHGFMOC(this);
	}

	public void DGFCIHCNDKP()
	{
		DLPLOAGPAPN = true;
		IWannaGameSave.Instance.GameSave.DBPBGJDHFNK();
		KNMCDFIADBI.IMEHFOJFKKB.HBADCEFODGB(this);
	}

	public bool AEACLBMCOGB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static NMBMNCBKNHM KIOMHMGBHLJ(int LOKMLJIFKIO, float GMLNMKJCLGK, IWannaActorBase IELGBEFJPII, Transform NDCIOOKGBDN, Action NBMEINEPCOJ)
	{
		NMBMNCBKNHM nMBMNCBKNHM = BFBOFABHFJK.KIOMHMGBHLJ<NMBMNCBKNHM>();
		nMBMNCBKNHM.LCJPHCHEHGO = NBMEINEPCOJ;
		nMBMNCBKNHM.BGFANJAPAOK.LOKMLJIFKIO = LOKMLJIFKIO;
		nMBMNCBKNHM.BGFANJAPAOK.GMLNMKJCLGK = GMLNMKJCLGK;
		nMBMNCBKNHM.BGFANJAPAOK.ACCPPFCJFKG = (NDCIOOKGBDN.right * ((NDCIOOKGBDN.transform.lossyScale.x > 0f) ? 1 : (-1))).normalized;
		nMBMNCBKNHM.BGFANJAPAOK.OPADFCOKLIM = NDCIOOKGBDN.position;
		nMBMNCBKNHM.BGFANJAPAOK.IELGBEFJPII = IELGBEFJPII;
		return nMBMNCBKNHM;
	}

	public void NIJCKENBIHJ()
	{
		GGMBBFPLMHH();
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DLPLOAGPAPN)
		{
			MBBBKJALPHC.JCOAMEFCCJG<Actor>(JCBJLMJPPFG.IWannaBullet, -1, (AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ as IWannaStage).Context.IAGBMBEDEGG, BGFANJAPAOK.OPADFCOKLIM, Vector3.one, Quaternion.identity, BGFANJAPAOK);
			DLPLOAGPAPN = false;
			KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
			LCJPHCHEHGO?.Invoke();
			BFBOFABHFJK.GCOIBHGFMOC(this);
		}
	}

	public void GGMBBFPLMHH()
	{
		LCJPHCHEHGO = null;
		DLPLOAGPAPN = false;
		BGFANJAPAOK.IELGBEFJPII = null;
	}
}

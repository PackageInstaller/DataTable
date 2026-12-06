using System.Collections.Generic;
using GF.DarKov.LevelFlow;

public sealed class DMKPIGEOJHI
{
	private readonly PICOMPLALFC PAMCFGKHPAC = new PICOMPLALFC();

	private PNLDJGDFHDC NHHOOKNLIMG = new MJMDPLKPABN();

	private bool DMKFEKFOPOJ;

	public bool LMHOKOBOIBH => DMKFEKFOPOJ;

	public bool IPGBNGJNMAB(DarKovLevelFlowData CMNDEBBHFHG)
	{
		if (CMNDEBBHFHG != null && CMNDEBBHFHG.stops.Count > 0)
		{
			return NKOCNEDMPNE(CMNDEBBHFHG) >= CMNDEBBHFHG.stops.Count;
		}
		return false;
	}

	public int NKOCNEDMPNE(DarKovLevelFlowData CMNDEBBHFHG)
	{
		if (CMNDEBBHFHG == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < CMNDEBBHFHG.stops.Count; i++)
		{
			DarKovLevelStopData darKovLevelStopData = CMNDEBBHFHG.stops.get_Item(i);
			if (darKovLevelStopData == null || !NHHOOKNLIMG.KIOGBHNNFGI(darKovLevelStopData.mapId))
			{
				break;
			}
			num++;
		}
		return num;
	}

	public void NGMBOOFIABE()
	{
		DMKFEKFOPOJ = true;
		NHHOOKNLIMG = PAMCFGKHPAC;
	}

	public void NGMBOOFIABE(HashSet<uint> OFOOODBHHEE)
	{
		DMKFEKFOPOJ = true;
		PNLDJGDFHDC nHHOOKNLIMG;
		if (OFOOODBHHEE != null && OFOOODBHHEE.Count != 0)
		{
			PNLDJGDFHDC pNLDJGDFHDC = new EPMLGEPFINE(PAMCFGKHPAC, OFOOODBHHEE);
			nHHOOKNLIMG = pNLDJGDFHDC;
		}
		else
		{
			PNLDJGDFHDC pNLDJGDFHDC = PAMCFGKHPAC;
			nHHOOKNLIMG = pNLDJGDFHDC;
		}
		NHHOOKNLIMG = nHHOOKNLIMG;
	}

	public bool HDHMNLCCAAO(DarKovLevelFlowData CMNDEBBHFHG, int JFDBEBMJNEE)
	{
		if (CMNDEBBHFHG == null)
		{
			return true;
		}
		for (int i = JFDBEBMJNEE + 1; i < CMNDEBBHFHG.stops.Count; i++)
		{
			DarKovLevelStopData darKovLevelStopData = CMNDEBBHFHG.stops.get_Item(i);
			if (darKovLevelStopData != null && !NHHOOKNLIMG.KIOGBHNNFGI(darKovLevelStopData.mapId))
			{
				return false;
			}
		}
		return true;
	}

	public void KPGHJBAGKMD(DarKovLevelStopData OAFLBHNHBCL)
	{
		if (OAFLBHNHBCL != null)
		{
			NHHOOKNLIMG.LFKFHDEHDAP(OAFLBHNHBCL.mapId);
		}
	}

	public void HAAMPEGKDPK(PNLDJGDFHDC AOEIKJKPOFL)
	{
		if (AOEIKJKPOFL == null)
		{
			HHKGJNIJMMI();
			return;
		}
		DMKFEKFOPOJ = !(AOEIKJKPOFL is MJMDPLKPABN);
		NHHOOKNLIMG = AOEIKJKPOFL;
	}

	public void KGMHJINBNED()
	{
		NHHOOKNLIMG.KGMHJINBNED();
	}

	public void HHKGJNIJMMI()
	{
		DMKFEKFOPOJ = false;
		NHHOOKNLIMG = new MJMDPLKPABN();
	}

	public bool FDFBHIIGNBC(DarKovLevelStopData OAFLBHNHBCL)
	{
		if (OAFLBHNHBCL != null)
		{
			return NHHOOKNLIMG.KIOGBHNNFGI(OAFLBHNHBCL.mapId);
		}
		return false;
	}
}

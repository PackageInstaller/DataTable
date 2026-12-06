using System;
using CommonFrameWork;
using GF2.Message;

public class CHAIBNCPGLL : CMDAPDGHJKG
{
	private BDMBBEEBBJP PLJIMODMACH;

	private Action<HOMOEOCDEBP> EFOEMKLEFFE;

	public void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000070u, LGHBJKPJLFG);
	}

	public void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000070u, LGHBJKPJLFG);
	}

	public CHAIBNCPGLL(BDMBBEEBBJP PLJIMODMACH, Action<HOMOEOCDEBP> EFOEMKLEFFE)
	{
		this.PLJIMODMACH = PLJIMODMACH;
		this.EFOEMKLEFFE = EFOEMKLEFFE;
		FGJBANIBOHB();
	}

	public HOMOEOCDEBP DHIHBJODJLA()
	{
		if (global::ADHEAPEAPHH<uint>.MEKONCAOKFG(PLJIMODMACH.EFNIKCHMADF.BFNMHCFDELN) == 0)
		{
			return HOMOEOCDEBP.Inactive;
		}
		return HOMOEOCDEBP.ActiveAndEnable;
	}

	private void LGHBJKPJLFG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		EFOEMKLEFFE(DHIHBJODJLA());
	}
}

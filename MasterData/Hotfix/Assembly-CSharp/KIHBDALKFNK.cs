using System;
using CommonFrameWork;
using UnityEngine;

public class KIHBDALKFNK : Singleton<KIHBDALKFNK>
{
	private DPNJNJEFLBL CIBNOCJKLMP;

	public void BCAPDAOGDPO()
	{
		CIBNOCJKLMP?.BCAPDAOGDPO();
	}

	public void Update()
	{
		CIBNOCJKLMP?.Update();
	}

	public void GCOIBHGFMOC()
	{
		CIBNOCJKLMP?.GCOIBHGFMOC();
		CIBNOCJKLMP = null;
	}

	public void KOIIFKGKKCG(Action KJMCLJOLHCA)
	{
		if (CIBNOCJKLMP != null)
		{
			CIBNOCJKLMP.LCJPHCHEHGO -= KJMCLJOLHCA;
		}
		else
		{
			Debug.LogError("m_BattleCompleteRunner is null");
		}
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		if (CIBNOCJKLMP == null)
		{
			CIBNOCJKLMP = new DPNJNJEFLBL(LBAGFFMFJLC);
		}
	}

	public void GAHHGNJJIBJ(CNKOIKJPFCE ILAPCPLMOOD)
	{
		CIBNOCJKLMP?.GAHHGNJJIBJ(ILAPCPLMOOD);
	}

	public void HBMHGDEGEKE(Action KJMCLJOLHCA)
	{
		if (CIBNOCJKLMP != null)
		{
			CIBNOCJKLMP.LCJPHCHEHGO += KJMCLJOLHCA;
		}
		else
		{
			Debug.LogError("m_BattleCompleteRunner is null");
		}
	}
}

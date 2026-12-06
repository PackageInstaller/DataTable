using System.Collections.Generic;
using CommonFrameWork;

public class CMCHANKHLPE
{
	public uint KOKKEMABOMA;

	public int DLFEAJKFHMC;

	public uint EFPLLKFBLOI;

	public CKFNGKJICJG HMEADPFGPBP;

	public CMCHANKHLPE(uint PJKJJMPGAJL)
	{
		KOKKEMABOMA = PJKJJMPGAJL;
		if (KOKKEMABOMA != 0)
		{
			DLFEAJKFHMC = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L);
			return;
		}
		DLFEAJKFHMC = 0;
		EFPLLKFBLOI = 0u;
	}

	public void GHFPCCLJOIL(List<uint> DFLCFELFHKC)
	{
		EFPLLKFBLOI = 0u;
		if (KOKKEMABOMA == 0)
		{
			return;
		}
		foreach (uint item in DFLCFELFHKC)
		{
			if (item == KOKKEMABOMA)
			{
				EFPLLKFBLOI++;
			}
		}
	}

	public void IKPCCILKCGD(uint EHOFLEMBJPN)
	{
		if (EHOFLEMBJPN == KOKKEMABOMA)
		{
			HMEADPFGPBP = CKFNGKJICJG.Current;
		}
		else if (KOKKEMABOMA == 0)
		{
			HMEADPFGPBP = CKFNGKJICJG.CanSet;
		}
		else if (DLFEAJKFHMC > 0 && EFPLLKFBLOI < DLFEAJKFHMC)
		{
			HMEADPFGPBP = CKFNGKJICJG.CanSet;
		}
		else if (DLFEAJKFHMC > 0 && EFPLLKFBLOI == DLFEAJKFHMC)
		{
			HMEADPFGPBP = CKFNGKJICJG.FullSet;
		}
		else
		{
			HMEADPFGPBP = CKFNGKJICJG.Locked;
		}
	}
}

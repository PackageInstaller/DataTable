using System.Collections.Generic;
using Activities.ActivityKittyCafe;

public struct EOJKAMKPIBI
{
	public uint EEIHHPDOLBF;

	private ActivityKittyCafeModel KAPLDNKJLPK;

	private List<ActivityKittyCafeModel> AEHHCFNDDCP;

	public ActivityKittyCafeModel NEHBBOFEANJ => KAPLDNKJLPK;

	public List<ActivityKittyCafeModel> MDLGNGKMKMI => AEHHCFNDDCP;

	public void Update()
	{
		KAPLDNKJLPK.CNBDHNELMMC();
	}

	public EOJKAMKPIBI(ActivityKittyCafeModel GIPMCPJCEIM)
	{
		this = default;
		KAPLDNKJLPK = GIPMCPJCEIM;
	}

	public void NDEBOBNOKMC(ActivityKittyCafeModel GIPMCPJCEIM)
	{
		AEHHCFNDDCP.Remove(GIPMCPJCEIM);
	}

	public bool KLLEFMKBLHA(ActivityKittyCafeModel KKCFBHOKALP)
	{
		if (!NPMPEAJFIBP(KKCFBHOKALP))
		{
			return false;
		}
		return true;
	}

	private bool NPMPEAJFIBP(ActivityKittyCafeModel GIPMCPJCEIM)
	{
		if (AEHHCFNDDCP.Contains(GIPMCPJCEIM))
		{
			return false;
		}
		AEHHCFNDDCP.Add(GIPMCPJCEIM);
		return true;
	}

	public int HMKPNMDKPFJ()
	{
		return AEHHCFNDDCP.Count;
	}
}

using LogEngine;
using UnityEngine;

public class GGGPKFPMJDL<T> : GDOFNOAKFPP
{
	protected KDEONMIHJCC DPHKIJKNJMH;

	protected float LOLHOKDHOGP;

	protected float OOIOGHDLJLN;

	protected float EDMPMCPBMOP;

	protected T JAOKMEFKOKJ;

	protected bool HDEGKOKPEDJ;

	protected float MAMHEBJEOJH;

	protected BODCMFOBNKE IPLAMFNAGIK;

	public float IMBDBDFDNLH => LOLHOKDHOGP + EDMPMCPBMOP * (OOIOGHDLJLN - LOLHOKDHOGP);

	public bool IDHNLKIIHLM => HDEGKOKPEDJ;

	public GGGPKFPMJDL(KDEONMIHJCC PAPJDGEPNMB, float ODLGJBEFNKN, float DMBANKANKKK, BODCMFOBNKE CKMJDBDIOAE, float GMLNMKJCLGK)
	{
		DPHKIJKNJMH = PAPJDGEPNMB;
		LOLHOKDHOGP = ODLGJBEFNKN;
		OOIOGHDLJLN = DMBANKANKKK;
		EDMPMCPBMOP = 0f;
		IPLAMFNAGIK = CKMJDBDIOAE;
		MAMHEBJEOJH = GMLNMKJCLGK;
		HDEGKOKPEDJ = false;
	}

	public void OFCHJEBIIKP()
	{
		HDEGKOKPEDJ = true;
	}

	public void GCOIBHGFMOC()
	{
		OFCHJEBIIKP();
		IPLAMFNAGIK = null;
	}

	public void Update()
	{
		if (!HDEGKOKPEDJ)
		{
			switch (DPHKIJKNJMH)
			{
			case KDEONMIHJCC.Lerp:
				EDMPMCPBMOP += MAMHEBJEOJH * Time.deltaTime;
				break;
			case KDEONMIHJCC.Immediately:
				EDMPMCPBMOP = 1f;
				break;
			}
			if (EDMPMCPBMOP >= 1f)
			{
				EDMPMCPBMOP = 1f;
				HDEGKOKPEDJ = true;
			}
			if (IPLAMFNAGIK != null)
			{
				IPLAMFNAGIK(this);
			}
		}
	}

	public bool HPLEJNFMHJN<T1>(out T1 IMBDBDFDNLH)
	{
		if (JAOKMEFKOKJ is T1 val)
		{
			IMBDBDFDNLH = val;
			return true;
		}
		IMBDBDFDNLH = default;
		return false;
	}

	public bool AOFGIMOJMBC<T1>(T1 IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH is T jAOKMEFKOKJ)
		{
			JAOKMEFKOKJ = jAOKMEFKOKJ;
			return true;
		}
		LoggerHelper.Error($"!! type = {GetType()} paramError Need = {typeof(T)}  input = {typeof(T1)}");
		return false;
	}

	public virtual void GGMBBFPLMHH(KDEONMIHJCC PAPJDGEPNMB, object DMBANKANKKK, float GMLNMKJCLGK)
	{
		DPHKIJKNJMH = PAPJDGEPNMB;
		LOLHOKDHOGP = IMBDBDFDNLH;
		OOIOGHDLJLN = (float)DMBANKANKKK;
		EDMPMCPBMOP = 0f;
		MAMHEBJEOJH = GMLNMKJCLGK;
		HDEGKOKPEDJ = LOLHOKDHOGP == OOIOGHDLJLN;
	}
}

public abstract class FMABEJIKOKB : BFOGILIOFDO, NPMIPJEKLAP
{
	private bool KPGAKHIKMJC;

	protected BDMBBEEBBJP GIHKAGKCKEL;

	public bool JHPBPHNNDNB
	{
		get
		{
			return KPGAKHIKMJC;
		}
		set
		{
			KPGAKHIKMJC = value;
			KEINKKPOJNL(KPGAKHIKMJC);
		}
	}

	public abstract void Destroy();

	protected virtual void KEINKKPOJNL(bool NMBFAHLNFFF)
	{
	}

	public abstract void Init();

	public FMABEJIKOKB(BDMBBEEBBJP AGFOOEIJDHF)
	{
		GIHKAGKCKEL = AGFOOEIJDHF;
	}

	public static T IHKLFBDIPGC<T>(BDMBBEEBBJP LHNLBNABPBD) where T : FMABEJIKOKB, new()
	{
		return new T
		{
			GIHKAGKCKEL = LHNLBNABPBD
		};
	}
}

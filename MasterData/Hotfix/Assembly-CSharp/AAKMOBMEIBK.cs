using UnityEngine;

public abstract class AAKMOBMEIBK
{
	protected Transform DBJOIDADKOE;

	public bool JHPBPHNNDNB
	{
		get
		{
			if (DBJOIDADKOE == null)
			{
				return false;
			}
			return DBJOIDADKOE.gameObject.activeSelf;
		}
		set
		{
			if (!(DBJOIDADKOE == null))
			{
				DBJOIDADKOE.gameObject.SetActive(value);
				if (value)
				{
					KEINKKPOJNL();
				}
				else
				{
					KMOJODPFGFL();
				}
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		INBCAKGPCNG();
	}

	public AAKMOBMEIBK(Transform PPJGFEAOAKE, KFJIBJKLGMP NLHAGIKOHLB)
	{
		DBJOIDADKOE = PPJGFEAOAKE;
		DBJOIDADKOE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected virtual void INBCAKGPCNG()
	{
	}

	public virtual void OHIGNNNJNEK(object BLBAOLKJKLI = null)
	{
		JHPBPHNNDNB = true;
	}

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
	}

	public virtual void JCIPJPLKGPA()
	{
	}

	protected virtual void KEINKKPOJNL()
	{
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	protected virtual void KMOJODPFGFL()
	{
	}
}

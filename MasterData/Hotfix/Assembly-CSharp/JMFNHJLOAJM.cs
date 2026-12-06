using System;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;

public class JMFNHJLOAJM : IHOLFPCHAGL
{
	[CompilerGenerated]
	private AMGPMBCLBIO OKCJANNEIFN__BackingField;

	[CompilerGenerated]
	private OAFLPPPGJKF AEIKFCMHBND__BackingField;

	[CompilerGenerated]
	private int LAECMHHFDFF__BackingField;

	private Action CLBLKEGJNCF;

	public bool JEKKLONAJKK
	{
		get
		{
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				return false;
			}
			return !current.IsPointerOverGameObject();
		}
		set
		{
		}
	}

	public AMGPMBCLBIO OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKCJANNEIFN__BackingField = value;
		}
	}

	public OAFLPPPGJKF PGLFKGMIOIB
	{
		[CompilerGenerated]
		get
		{
			return AEIKFCMHBND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AEIKFCMHBND__BackingField = value;
		}
	}

	public int HPFDHLGBAFD
	{
		[CompilerGenerated]
		get
		{
			return LAECMHHFDFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAECMHHFDFF__BackingField = value;
		}
	}

	public void BCAPDAOGDPO()
	{
		if (JEKKLONAJKK)
		{
			if (CLBLKEGJNCF == null)
			{
				JEKKLONAJKK = false;
			}
			else
			{
				CLBLKEGJNCF();
			}
		}
	}

	public JMFNHJLOAJM(AMGPMBCLBIO JJHIEGJDPCP, OAFLPPPGJKF PEDPBELODOD, Action EKKHGACDHMG, int KBOMBCDDAMK = 0)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
		PGLFKGMIOIB = PEDPBELODOD;
		HPFDHLGBAFD = KBOMBCDDAMK;
		CLBLKEGJNCF = EKKHGACDHMG;
	}
}

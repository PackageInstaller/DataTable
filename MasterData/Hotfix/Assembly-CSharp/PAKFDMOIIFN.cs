using System;
using CommonFrameWork;
using Framework.Model;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public class PAKFDMOIIFN
{
	private bool EGDCFHHCCAI;

	private DitherSetting OJACEAKHKDI;

	public CPEHLOJBOFN PAPJDGEPNMB;

	public bool BFANDOFGJBP;

	public string LJOKKHADJFE;

	public uint GHOANJEJADK;

	public GameObject LLJMDMEOLKJ;

	public Transform MJKGBIBNEHC;

	public ModelLgpBehaviour FMNOBCJOIOC;

	public ModelBonesGroup EJCKGNGCMLF;

	public Action<PAKFDMOIIFN> JBBIPFANPKH;

	protected bool ACGENNOBIBO;

	public virtual bool HKIAHPPIIPP => ACGENNOBIBO;

	public Transform PPJGFEAOAKE
	{
		get
		{
			if (LLJMDMEOLKJ == null)
			{
				return null;
			}
			return LLJMDMEOLKJ.transform;
		}
	}

	public virtual void CDGBJPIFIIN(Transform NMMILDIJDLE)
	{
		MJKGBIBNEHC = NMMILDIJDLE;
	}

	public virtual void CIAEDPEJOJI(string ADFAFGDMBLM)
	{
	}

	public void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		EGDCFHHCCAI = OLNJLCGMCGL;
		FJIKJLHJPHK();
	}

	public virtual void GHHMGPGKEBD()
	{
		if (!(LLJMDMEOLKJ != null))
		{
			ACGENNOBIBO = false;
		}
	}

	protected void FJIKJLHJPHK()
	{
		if (!(LLJMDMEOLKJ == null) && LLJMDMEOLKJ.activeInHierarchy)
		{
			OJACEAKHKDI = LLJMDMEOLKJ.GGIKAPJFCNL<DitherSetting>();
			OJACEAKHKDI.shouldHolographic = EGDCFHHCCAI;
			OJACEAKHKDI.holographicIntensity = (EGDCFHHCCAI ? 0.33f : 0f);
			OJACEAKHKDI.holographicWidth = 10f;
			OJACEAKHKDI.APNGOKOPEDD();
		}
	}

	public PAKFDMOIIFN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void FJCKNDEFDKB(bool KGLHBNLBMMA)
	{
		if (!(LLJMDMEOLKJ == null))
		{
			LLJMDMEOLKJ.SetActive(KGLHBNLBMMA);
		}
	}

	public virtual void BGEOHDGJPOC()
	{
		if (LLJMDMEOLKJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
			ACGENNOBIBO = false;
			JBBIPFANPKH = null;
		}
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MIJGPIOECCC
{
	[CompilerGenerated]
	private uint PODCBBBFBJM__BackingField;

	[CompilerGenerated]
	private NJJIFINPNME JBDEHHEHJEE__BackingField;

	[CompilerGenerated]
	private bool OEKEMBLNAPC__BackingField;

	[CompilerGenerated]
	private List<uint> PJDNOGHDLEI__BackingField = new List<uint>();

	[CompilerGenerated]
	private uint PEBGFMLDCGA__BackingField;

	[CompilerGenerated]
	private uint GPMCHABMGGF__BackingField;

	[CompilerGenerated]
	private uint GNJPMDKBCDJ__BackingField;

	[CompilerGenerated]
	private bool OKJMBMKNIAL__BackingField;

	[CompilerGenerated]
	private uint GMGOOEDJOJA__BackingField;

	public uint EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PODCBBBFBJM__BackingField = value;
		}
	}

	public NJJIFINPNME AEDEGIPMMPG
	{
		[CompilerGenerated]
		get
		{
			return JBDEHHEHJEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBDEHHEHJEE__BackingField = value;
		}
	}

	public bool IGIGMFBACPM
	{
		[CompilerGenerated]
		get
		{
			return OEKEMBLNAPC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OEKEMBLNAPC__BackingField = value;
		}
	}

	public List<uint> IEENCDAKLJJ
	{
		[CompilerGenerated]
		get
		{
			return PJDNOGHDLEI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PJDNOGHDLEI__BackingField = value;
		}
	}

	public uint OMDOIKFEDDI
	{
		[CompilerGenerated]
		get
		{
			return PEBGFMLDCGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEBGFMLDCGA__BackingField = value;
		}
	}

	public uint LJHELKJOAOD
	{
		[CompilerGenerated]
		get
		{
			return GPMCHABMGGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GPMCHABMGGF__BackingField = value;
		}
	}

	public uint JNOOCBHKNPD
	{
		[CompilerGenerated]
		get
		{
			return GNJPMDKBCDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNJPMDKBCDJ__BackingField = value;
		}
	}

	public bool OGKNKBKNBDH
	{
		[CompilerGenerated]
		get
		{
			return OKJMBMKNIAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKJMBMKNIAL__BackingField = value;
		}
	}

	public uint EJDJCCBLGBO
	{
		[CompilerGenerated]
		get
		{
			return GMGOOEDJOJA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GMGOOEDJOJA__BackingField = value;
		}
	}

	public void BFGDLCJNHGK(EDHAHGGNAJJ HMEBFOMHJON)
	{
		if (EEKPIJAHOFK == HMEBFOMHJON.BJHIGAPDGBP)
		{
			IGIGMFBACPM = HMEBFOMHJON.IGIGMFBACPM;
			OMDOIKFEDDI = HMEBFOMHJON.OMDOIKFEDDI;
			LJHELKJOAOD = HMEBFOMHJON.LJHELKJOAOD;
			OGKNKBKNBDH = HMEBFOMHJON.IGKJPPLFDPA;
			JNOOCBHKNPD = HMEBFOMHJON.JNOOCBHKNPD;
			EJDJCCBLGBO = HMEBFOMHJON.EJDJCCBLGBO;
		}
	}

	public void LPGHBBNLIFA(EDHAHGGNAJJ HMEBFOMHJON)
	{
		EEKPIJAHOFK = HMEBFOMHJON.BJHIGAPDGBP;
		IEENCDAKLJJ.Clear();
		for (int i = 0; i < HMEBFOMHJON.NNLNCDFHMCM.Count; i++)
		{
			uint item = EFBEMALADAI.IPMFNFCKLAE(HMEBFOMHJON.NNLNCDFHMCM[i]);
			IEENCDAKLJJ.Add(item);
		}
		BFGDLCJNHGK(HMEBFOMHJON);
	}

	public bool GBBEGEEJPOA()
	{
		if (EJDJCCBLGBO != 0)
		{
			return true;
		}
		if (AEDEGIPMMPG != null && AEDEGIPMMPG.JCMDCMCCMAA == POCDCOEICMC.PlayerSide)
		{
			OPMNBKMCBHA oPMNBKMCBHA = AEDEGIPMMPG.PBHFMDPNICM<OPMNBKMCBHA>();
			if (oPMNBKMCBHA != null && oPMNBKMCBHA.CHBHOGIHKEB(NAPFNNDCNOA.Defend))
			{
				return true;
			}
		}
		return false;
	}

	public void HHLCIDJMEBG(uint OPJCIJGPBFD)
	{
		OMDOIKFEDDI = OPJCIJGPBFD;
	}

	public void ODHNOBELGNM(NJJIFINPNME PLBJLNMMDCI)
	{
		AEDEGIPMMPG = PLBJLNMMDCI;
	}

	public void EBGKELPLPEC(uint BLJABADIBLL)
	{
		JNOOCBHKNPD = BLJABADIBLL;
	}

	public void PHMFILOOHDF(bool CBEPJGGIKFO)
	{
		IGIGMFBACPM = CBEPJGGIKFO;
		if (!IGIGMFBACPM)
		{
			AEDEGIPMMPG.EEHAHEKMKAH(this);
		}
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Unity.Mathematics;

public class FPBCEDOHOLD
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	public bool IMNLMHBBMGK;

	public uint ELOKNFPNKHI;

	[CompilerGenerated]
	private ulong NEEBBMGPBFL__BackingField;

	[CompilerGenerated]
	private uint NMKFCMABFAI__BackingField;

	[CompilerGenerated]
	private FPBCEDOHOLD CJEHHKIILPM__BackingField;

	[CompilerGenerated]
	private List<FPBCEDOHOLD> CPLEFICJCKA__BackingField = new List<FPBCEDOHOLD>();

	private bool DGNGELLBIIO;

	private ulong OHMBEAILAPA;

	private uint FLGEFKKDKAN;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public uint IICDABKOBMN => Singleton<IKLGPGLPCHM>.Instance.JAKAINHIGOB(BJHIGAPDGBP);

	public ulong DNKINNAGKKE
	{
		[CompilerGenerated]
		get
		{
			return NEEBBMGPBFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEEBBMGPBFL__BackingField = value;
		}
	}

	public uint BBHEKFMDPOI
	{
		[CompilerGenerated]
		get
		{
			return NMKFCMABFAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMKFCMABFAI__BackingField = value;
		}
	}

	public FPBCEDOHOLD KGBJHCMHADB
	{
		[CompilerGenerated]
		get
		{
			return CJEHHKIILPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CJEHHKIILPM__BackingField = value;
		}
	}

	public List<FPBCEDOHOLD> FEBMOFCHEKK
	{
		[CompilerGenerated]
		get
		{
			return CPLEFICJCKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPLEFICJCKA__BackingField = value;
		}
	}

	public MMHMPMJMHHN JKBFIAPPDKF => MJCIAHCLPGD(BJHIGAPDGBP);

	public uint NLCEOGLCJCH => JKBFIAPPDKF?.PAPJDGEPNMB ?? 0;

	public static MMHMPMJMHHN MJCIAHCLPGD(uint IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.PBKIOJKNIAI.GetDataById(IHCHOJFOAAJ);
	}

	public bool AJIIKBKJPND()
	{
		if (JKBFIAPPDKF.IICGPCLBPMP != 0)
		{
			return BBHEKFMDPOI < JKBFIAPPDKF.IICGPCLBPMP;
		}
		return true;
	}

	public void PFECLLKDPBG()
	{
		if (JKBFIAPPDKF.IICGPCLBPMP == 0)
		{
			BBHEKFMDPOI++;
		}
		else
		{
			BBHEKFMDPOI = math.min(BBHEKFMDPOI + 1, JKBFIAPPDKF.IICGPCLBPMP);
		}
	}

	public static uint HPNBPLOHCPH(uint IHCHOJFOAAJ)
	{
		return MJCIAHCLPGD(IHCHOJFOAAJ)?.ODJFMEBCBCH?.KBPCOLMMOPB() ?? 0;
	}

	public void CHICPFEAFOL()
	{
		DGNGELLBIIO = false;
		OHMBEAILAPA = 0uL;
		FLGEFKKDKAN = 0u;
		foreach (FPBCEDOHOLD item in FEBMOFCHEKK)
		{
			item.CHICPFEAFOL();
		}
	}

	public void HLIFMPEAOFM()
	{
		if (!DGNGELLBIIO)
		{
			return;
		}
		DNKINNAGKKE = OHMBEAILAPA;
		BBHEKFMDPOI = FLGEFKKDKAN;
		CHICPFEAFOL();
		foreach (FPBCEDOHOLD item in FEBMOFCHEKK)
		{
			item.HLIFMPEAOFM();
		}
	}

	public void HEFNMPNECFI(ulong IMBDBDFDNLH)
	{
		DNKINNAGKKE = IMBDBDFDNLH;
	}

	public FPBCEDOHOLD(uint IHCHOJFOAAJ, ulong IMBDBDFDNLH = 0uL, bool POGCDBJPGOA = false, uint POPCLDAHDHC = 0u, uint CENDBBIOEPM = 0u)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		DNKINNAGKKE = IMBDBDFDNLH;
		IMNLMHBBMGK = POGCDBJPGOA;
		ELOKNFPNKHI = POPCLDAHDHC;
		BBHEKFMDPOI = CENDBBIOEPM;
		if (POGCDBJPGOA || JKBFIAPPDKF == null)
		{
			return;
		}
		string[] array = JKBFIAPPDKF.MPOLADIEAHM.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				FPBCEDOHOLD fPBCEDOHOLD = new FPBCEDOHOLD(result, IMBDBDFDNLH, POGCDBJPGOA: false, 0u, CENDBBIOEPM);
				fPBCEDOHOLD.CDGBJPIFIIN(this);
				FEBMOFCHEKK.Add(fPBCEDOHOLD);
			}
		}
	}

	public void AAFCEDKPNEI()
	{
		DGNGELLBIIO = true;
		OHMBEAILAPA = DNKINNAGKKE;
		FLGEFKKDKAN = BBHEKFMDPOI;
		foreach (FPBCEDOHOLD item in FEBMOFCHEKK)
		{
			item.AAFCEDKPNEI();
		}
	}

	public void BBDMNEJOPDM(uint IHCHOJFOAAJ = 0u, uint INBEPFFJIJG = 0u)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		ELOKNFPNKHI = INBEPFFJIJG;
	}

	public void HLCPDEAFGKA(uint INBEPFFJIJG = 0u)
	{
		BBHEKFMDPOI = INBEPFFJIJG;
	}

	public void CDGBJPIFIIN(FPBCEDOHOLD FKPCIPALPIM)
	{
		KGBJHCMHADB = FKPCIPALPIM;
	}

	public void CAAENNAIEPL()
	{
		DNKINNAGKKE = 0uL;
	}
}

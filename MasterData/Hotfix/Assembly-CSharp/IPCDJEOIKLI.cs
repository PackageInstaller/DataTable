using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public abstract class IPCDJEOIKLI : KMCFPLPHIFL
{
	[CompilerGenerated]
	private GJIINNKMKIG IGFACIHNPMN__BackingField;

	protected bool KNHNCJJEKEA;

	public int MFNBFLGODBK;

	public int GONAFGFMIOF;

	public bool AAKKHGHEFEL = true;

	private bool NGMPGOOPPBF = true;

	protected bool ACMDFIGEGKA;

	protected bool CKFGPOGDBDE;

	public GJIINNKMKIG MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public abstract int AGHNAALGNHN { get; }

	public abstract bool CNLDHFJMBID { get; }

	public abstract DFEIFKEFNDM GEHJGFLHBMA { get; }

	public abstract int JBAADMBMJJE { get; protected set; }

	public virtual IReadOnlyList<uint> JGJEOPLGMCP
	{
		get
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0003: Stack underflow*/ > 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public virtual bool DPGLIJKECEC => KNHNCJJEKEA;

	public bool KHDOHAOPMGH => NGMPGOOPPBF;

	public bool MHJJLCKLMPF => ACMDFIGEGKA;

	public bool COEBHLJIKDJ => CKFGPOGDBDE;

	public virtual bool EEBEKJOMPBJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void FKPJDBCLCJD(List<uint> FNMKOGOHBDM, uint NJPNPGHBKHF = 0u)
	{
		FNMKOGOHBDM.Clear();
	}

	public virtual bool MJBJMCNKJGE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual string DPEHLDFGJAK()
	{
		return GEHJGFLHBMA.KKNBBONEELM;
	}

	public virtual void KDDHOFEFDAE(bool GFDABLKFBKG)
	{
		ACMDFIGEGKA = GFDABLKFBKG;
	}

	public virtual bool JOHBJOCILIJ()
	{
		return true;
	}

	public virtual void MLAGAGELGDO()
	{
		AEMIODFJKKJ.EDGGOOJDABA(COCLHGNNFOK());
		AEMIODFJKKJ.MOLMKCBPIAH = $"{GetType().Name}_{GPNEDNDNELJ}";
		if (fix64.GJFPPBMKEJA(BHHDFGNPJGE.KLCPEBDGJAM, fix64.MEKONCAOKFG(3)))
		{
			AEMIODFJKKJ.BMPKMJAHGJB = new Vector3(AMPNKEIAONA.x, 0f, AMPNKEIAONA.z);
		}
		else
		{
			AEMIODFJKKJ.BMPKMJAHGJB = new Vector3(AMPNKEIAONA.x, 3f, AMPNKEIAONA.z);
		}
	}

	public virtual void FCHGPGONDMM(bool JMIBAFKJDJF)
	{
		AAKKHGHEFEL = JMIBAFKJDJF;
		JFKCMFNJCOC();
	}

	public virtual bool KDDFEDAEPEP(GEDOJPFMCMG IOJPEFJHEJM)
	{
		return DICOCKOFKEC.GHFMBLLLJDA(JAKMPLHCMEK(IOJPEFJHEJM));
	}

	protected override void JFKCMFNJCOC()
	{
		AEMIODFJKKJ.FPNPPHIPMGF(AAKKHGHEFEL && !CPBHCKIFHKK);
	}

	protected CKHMMHGLJBM JAKMPLHCMEK(GEDOJPFMCMG IOJPEFJHEJM)
	{
		return new CKHMMHGLJBM
		{
			NJNFKCHMIMO = IOJPEFJHEJM.NLCEOGLCJCH,
			GONAFGFMIOF = (uint)GONAFGFMIOF,
			MFNBFLGODBK = (uint)MFNBFLGODBK
		};
	}

	public virtual void HJLAILMBGDN(bool NBOOLLJEGFM)
	{
		CKFGPOGDBDE = NBOOLLJEGFM;
	}

	public IPCDJEOIKLI(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, uint JCMPGFFGENB, FEEBKCEFLHH EIGDNKPHKAF, GJIINNKMKIG DMLAAAJAFLL)
		: base(LBAGFFMFJLC, IHCHOJFOAAJ, JCMPGFFGENB, EIGDNKPHKAF)
	{
		MDOEPDEILIN = DMLAAAJAFLL;
		NGMPGOOPPBF = true;
	}

	public abstract IReadOnlyList<uint> FCOPDLPJDHK();

	public virtual string BNEBDJHJPKJ()
	{
		return JPKBLHJDOAI.MEKONCAOKFG(GEHJGFLHBMA.EFDKONBCKGP);
	}

	public virtual bool JPCFCKBPKGH(long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual int COCLHGNNFOK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void CCJDPBMHPLI(BHJKFCLIGPC JOFKDJEAKKC, List<uint> FNMKOGOHBDM)
	{
		FNMKOGOHBDM.Clear();
	}

	public virtual void FMGDOJANIPK()
	{
		NGMPGOOPPBF = false;
	}

	public virtual uint BLPOIEEMNDJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class AIAHGAOHOON : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.1f;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

	private Dictionary<uint, MapField<int, int>> PPDCGICACAB = new Dictionary<uint, MapField<int, int>>();

	public bool KIINJDJJPCF => true;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
	}

	public IGGNGIGKCGC BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public float FJGEBJEBPJG
	{
		[CompilerGenerated]
		get
		{
			return OGIKMMLFLHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGIKMMLFLHP__BackingField = value;
		}
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return LKKLICGMOFE;
	}

	public void BCAPDAOGDPO()
	{
		foreach (BDMBBEEBBJP item in LKKLICGMOFE)
		{
			if (PPDCGICACAB.get_Item(item.EJNJEKKMDMC) == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item2 in PPDCGICACAB.get_Item(item.EJNJEKKMDMC))
			{
				item.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().HPBNKJPDKIC(item2.Key, item2.Value);
				if (item.EOOGFICNNAN == CCPAMCMKACC.Character)
				{
					FPBFKNMHPJF.HJDOGMMOIGF.AMCMEOJFLBO(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ, (uint)item2.Key, (uint)item2.Value);
				}
			}
		}
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public AIAHGAOHOON(EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		foreach (EFGBCNGCECE.DOPEEDDNIJF.IFGONIBCFOF item in CBJNHMPKKCN.JEHLDNKADFH.CABMPIEELCM)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item.BJHIGAPDGBP, out var PLJIMODMACH))
			{
				if (!LKKLICGMOFE.Contains(PLJIMODMACH))
				{
					PLJIMODMACH.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
					LKKLICGMOFE.Add(PLJIMODMACH);
				}
				PPDCGICACAB.Add(PLJIMODMACH.EJNJEKKMDMC, item.NAIBLNPMDLM.OPPJLAANDMD);
			}
		}
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (FJGEBJEBPJG > 0f)
		{
			FJGEBJEBPJG -= PHLIBECGKMO;
			if (FJGEBJEBPJG <= 0f)
			{
				BFNMHCFDELN = IGGNGIGKCGC.End;
			}
		}
	}
}

using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;

public class FPPBKMKHCGN : KJHCBGLKHPJ, IAOOPEPOJDO, KJKCOMAABEA
{
	private bool MGBINOPPBOB;

	private bool GCKKNMIPLKB;

	private float CBJMBGJMGIC;

	public BDMBBEEBBJP MAOHHLJACDI => DIMLPEDMIBI.MAOHHLJACDI;

	public uint LHLFAGFGPJG => MAOHHLJACDI.JIKEGFMPGMP;

	public bool CMMIDOMAAOA
	{
		get
		{
			if (GCKKNMIPLKB)
			{
				return MGBINOPPBOB;
			}
			return false;
		}
	}

	public float PIGHEIJEGCP()
	{
		return CBJMBGJMGIC;
	}

	public override void Init()
	{
	}

	public override void Destroy()
	{
		if (CMMIDOMAAOA)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000052u, this);
			Singleton<MessageSystemEx>.Instance.SendMessage(2000072u, MAOHHLJACDI);
		}
	}

	private void BNBBELHDDJH(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (CBJMBGJMGIC > 0f)
		{
			CBJMBGJMGIC -= fix64.EPKDOJLJKKD(PHLIBECGKMO, FFABEPFMOEI).AEGDKGKFIEC();
			if (CBJMBGJMGIC < 0f)
			{
				CBJMBGJMGIC = 0f;
			}
		}
	}

	void KJKCOMAABEA.GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BNBBELHDDJH
		this.BNBBELHDDJH(PHLIBECGKMO, FFABEPFMOEI);
	}

	private void GGIGJGFFMEG(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.Visible:
		{
			bool kGLHBNLBMMA = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			FCHGPGONDMM(kGLHBNLBMMA);
			break;
		}
		case GNGCBBDALLC.ShowExplosionCountdown:
		{
			bool iDJOLHPECMD = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			CBJMBGJMGIC = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.MLFAICGELIL);
			BMLFLMGKHIN(iDJOLHPECMD);
			break;
		}
		case GNGCBBDALLC.MoveEventBegin:
			if (CMMIDOMAAOA)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(2000072u, MAOHHLJACDI);
			}
			break;
		case GNGCBBDALLC.MoveEventEnd:
			if (CMMIDOMAAOA)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(2000071u, MAOHHLJACDI);
			}
			break;
		}
	}

	void IAOOPEPOJDO.PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GGIGJGFFMEG
		this.GGIGJGFFMEG(ref IPGDKGJKDNO);
	}

	public FPPBKMKHCGN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	public void KIPHNMDNMFL()
	{
		if (CMMIDOMAAOA)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000051u, this);
			Singleton<MessageSystemEx>.Instance.SendMessage(2000071u, MAOHHLJACDI);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000052u, this);
			Singleton<MessageSystemEx>.Instance.SendMessage(2000072u, MAOHHLJACDI);
		}
	}

	private void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA != GCKKNMIPLKB)
		{
			GCKKNMIPLKB = KGLHBNLBMMA;
			KIPHNMDNMFL();
		}
	}

	private void BMLFLMGKHIN(bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD != MGBINOPPBOB)
		{
			MGBINOPPBOB = IDJOLHPECMD;
			KIPHNMDNMFL();
		}
	}
}

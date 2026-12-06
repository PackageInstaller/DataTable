using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class PBFKFALPJKI : KJHCBGLKHPJ, IAOOPEPOJDO
{
	private static uint FFJDHOPBHAB;

	[CompilerGenerated]
	private uint ICEAHIIDAJF__BackingField;

	[CompilerGenerated]
	private BDMBBEEBBJP LAHACOPINKM__BackingField;

	[CompilerGenerated]
	private int IAOOJEPLJFI__BackingField;

	private bool FFFNEHDEHAB;

	private bool GCKKNMIPLKB;

	public uint LHLFAGFGPJG
	{
		[CompilerGenerated]
		get
		{
			return ICEAHIIDAJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICEAHIIDAJF__BackingField = value;
		}
	}

	public BDMBBEEBBJP MCJPFDOOONA
	{
		[CompilerGenerated]
		get
		{
			return LAHACOPINKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAHACOPINKM__BackingField = value;
		}
	}

	public int HODOGMMDILM
	{
		[CompilerGenerated]
		get
		{
			return IAOOJEPLJFI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IAOOJEPLJFI__BackingField = value;
		}
	}

	public void FEFCMDCNIAL(BJLNBCNBIFD EMCGIHIOLLI, bool DAMAIGOPPAD = false)
	{
		HODOGMMDILM = (int)EMCGIHIOLLI;
		FFFNEHDEHAB = DAMAIGOPPAD;
		if (DAMAIGOPPAD)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(1000009u, ADPGECBFCEN);
		}
	}

	private void ADPGECBFCEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GCKKNMIPLKB)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000036u, this);
		}
	}

	private void KCGGKIBBOOC(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		sbyte b = checked((sbyte)/*Error near IL_0003: Stack underflow*/);
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)b)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -1;
		/*Error near IL_0007: Invalid branch target*/;
	}

	public PBFKFALPJKI(BDMBBEEBBJP EIPIMJNNHOG)
	{
		LHLFAGFGPJG = FFJDHOPBHAB++;
		MCJPFDOOONA = EIPIMJNNHOG;
	}

	public PBFKFALPJKI(BDMBBEEBBJP EIPIMJNNHOG, BJLNBCNBIFD EMCGIHIOLLI, bool DAMAIGOPPAD = false)
	{
		LHLFAGFGPJG = FFJDHOPBHAB++;
		MCJPFDOOONA = EIPIMJNNHOG;
		FEFCMDCNIAL(EMCGIHIOLLI, DAMAIGOPPAD);
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.Visible:
			FCHGPGONDMM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.SoundFieldStateChanged:
		{
			float num = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			Singleton<MessageSystemEx>.Instance.SendMessage(2000055u, this, num);
			break;
		}
		}
	}

	public void FHKNPPKHMJF(bool KGLHBNLBMMA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000036u, this);
	}

	public override void Destroy()
	{
		if (FFFNEHDEHAB)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(1000009u, ADPGECBFCEN);
		}
		if (HODOGMMDILM == 6)
		{
			MCJPFDOOONA.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().MODICEEOPPK(101, INNNEHDBJEC);
			MCJPFDOOONA.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().MODICEEOPPK(2, KCGGKIBBOOC);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1000039u, this);
	}

	public override void Init()
	{
		if (HODOGMMDILM == 6)
		{
			MCJPFDOOONA.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().BKLNOBHICGJ(101, INNNEHDBJEC);
			MCJPFDOOONA.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().BKLNOBHICGJ(2, KCGGKIBBOOC);
		}
	}

	public PBFKFALPJKI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	private void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA != GCKKNMIPLKB)
		{
			GCKKNMIPLKB = KGLHBNLBMMA;
			if (KGLHBNLBMMA)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000036u, this);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000039u, this);
			}
		}
	}

	public void KHDONKCMHDL(bool KGLHBNLBMMA)
	{
		FCHGPGONDMM(KGLHBNLBMMA);
	}

	private void INNNEHDBJEC(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		sbyte b = checked((sbyte)/*Error near IL_0003: Stack underflow*/);
		if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)b)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -1;
		/*Error near IL_0007: Invalid branch target*/;
	}
}

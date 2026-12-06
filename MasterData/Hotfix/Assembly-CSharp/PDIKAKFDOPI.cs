using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class PDIKAKFDOPI : EFCONHDMOAA, CMENKALMHHI
{
	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private float AFLKGPCMMBH__BackingField;

	[CompilerGenerated]
	private MHJEANKGOCI FJHHADOLMPE__BackingField;

	private object[] PCCOADKMDPB;

	[CompilerGenerated]
	private IEMMGDHLGMF EALECKGLFOP__BackingField;

	public int BJHIGAPDGBP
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

	public float FHGFCABIMMN
	{
		[CompilerGenerated]
		get
		{
			return AFLKGPCMMBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFLKGPCMMBH__BackingField = value;
		}
	}

	public MHJEANKGOCI IOAPDOPANGH
	{
		[CompilerGenerated]
		get
		{
			return FJHHADOLMPE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FJHHADOLMPE__BackingField = value;
		}
	}

	public IEMMGDHLGMF BKFGFCLMKJH
	{
		[CompilerGenerated]
		get
		{
			return EALECKGLFOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EALECKGLFOP__BackingField = value;
		}
	}

	public PDIKAKFDOPI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE2*/;
	}

	public override float JFDGPGHLCKL()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xF7*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 1;
		/*Error near IL_0020: Not a type handle*/;
	}

	public void BNMIMODLHDJ()
	{
	}

	public override float EKPALGJNNIE()
	{
		return 3f;
	}

	public void CLMHKIKNFKA()
	{
	}

	protected override void BNFHAFJAGEO()
	{
	}

	public void ENGADFKMDHK()
	{
		if (BKFGFCLMKJH.LNKLGGMAOFM == 1)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000007u, null);
		}
		BKFGFCLMKJH?.KDNELANHBIB();
	}

	public void PADJHECFOCO()
	{
		if (!BKFGFCLMKJH.EJDNGDNKGOK)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000025u, this, BKFGFCLMKJH);
			if (BKFGFCLMKJH.LNKLGGMAOFM == 1 && DMAIBPDOCDD.LJDOEGJAKGD.HJCJMIMBNKL(out var BDCDDLKOJBD))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000007u, BDCDDLKOJBD, (BKFGFCLMKJH as GIPCFFELAGP).DNCPGAPJMHA);
			}
		}
	}

	public override void NLIODEOLIOF(JGPBBPNAOMA FCMKJABEDAA)
	{
		if (FCMKJABEDAA is KFMHDCDLMCB kFMHDCDLMCB)
		{
			BKFGFCLMKJH = kFMHDCDLMCB.DMLAAAJAFLL as IEMMGDHLGMF;
			if (BKFGFCLMKJH.LNKLGGMAOFM == 1 || BKFGFCLMKJH.LNKLGGMAOFM == 5)
			{
				FHGFCABIMMN = float.MaxValue;
			}
			else
			{
				FHGFCABIMMN = (float)LKPKEOCIFAI.FNDKCHDODEH.JGKLLKECJJO * 0.001f;
			}
			BJHIGAPDGBP = kFMHDCDLMCB.BJHIGAPDGBP;
		}
	}
}

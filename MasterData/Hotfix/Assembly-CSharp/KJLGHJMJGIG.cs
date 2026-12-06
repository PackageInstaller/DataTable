using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class KJLGHJMJGIG : OKHOKLCELFG
{
	public const int KOAIDFDGCAE = 3;

	public const int BEGIPKDNHEN = 3;

	[CompilerGenerated]
	private EMBIHDHHBCA CNNNNECDMNN__BackingField;

	[CompilerGenerated]
	private EMBIHDHHBCA HNPMBBHAGKE__BackingField;

	private readonly BDMBBEEBBJP JCHMDFLIJAF;

	public EMBIHDHHBCA OEEEHIDKFEH
	{
		[CompilerGenerated]
		get
		{
			return CNNNNECDMNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CNNNNECDMNN__BackingField = value;
		}
	}

	public EMBIHDHHBCA IIPAKGMNHMG
	{
		[CompilerGenerated]
		get
		{
			return HNPMBBHAGKE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HNPMBBHAGKE__BackingField = value;
		}
	}

	public override void DGMAMOADDMF(POJIACKEABB MGBBGFCFODI, bool BODBEFLKLJN)
	{
		if (!BODBEFLKLJN)
		{
			if (MGBBGFCFODI.BMCFLALCNDC.DKKOPMLCIEB == 0)
			{
				NCPPEMMHLJF.OBNKPJEOBEJ(MGBBGFCFODI, JCHMDFLIJAF);
			}
			if (MGBBGFCFODI.BMCFLALCNDC.JFLLDILENKN == 1)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000002u, JCHMDFLIJAF.JIKEGFMPGMP, MGBBGFCFODI);
			}
		}
		if (OEEEHIDKFEH.MGENFCLAJHM(MGBBGFCFODI))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000003u, OEEEHIDKFEH);
		}
		IIPAKGMNHMG.MGENFCLAJHM(MGBBGFCFODI);
		BDAIFJHHKDL.KPOBJBNKLJP();
	}

	public override void DBLAOCIOKJC(POJIACKEABB MGBBGFCFODI)
	{
		if (MGBBGFCFODI.BMCFLALCNDC.DKKOPMLCIEB == 1)
		{
			NCPPEMMHLJF.OBNKPJEOBEJ(MGBBGFCFODI, JCHMDFLIJAF);
		}
	}

	public override void OONPKLNIDAK()
	{
		OEEEHIDKFEH.GGMBBFPLMHH();
		if (OEEEHIDKFEH != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000003u, OEEEHIDKFEH);
		}
		IIPAKGMNHMG.GGMBBFPLMHH();
	}

	public override void GKOJPPCEKFM()
	{
		OEEEHIDKFEH.GGMBBFPLMHH();
		IIPAKGMNHMG.GGMBBFPLMHH();
		if (OEEEHIDKFEH != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000003u, OEEEHIDKFEH);
		}
		BDAIFJHHKDL.KPOBJBNKLJP();
	}

	public KJLGHJMJGIG(BDMBBEEBBJP BDCDDLKOJBD)
	{
		JCHMDFLIJAF = BDCDDLKOJBD;
		OEEEHIDKFEH = new EMBIHDHHBCA(3);
		IIPAKGMNHMG = new EMBIHDHHBCA(3);
	}

	public override void PIFBJAJLBLM(POJIACKEABB MGBBGFCFODI)
	{
	}

	public override void PAGEJLGANJH(POJIACKEABB ONADPPEKBPM)
	{
		if (OEEEHIDKFEH.FAGOKMANKME(ONADPPEKBPM))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000003u, OEEEHIDKFEH);
		}
		IIPAKGMNHMG.FAGOKMANKME(ONADPPEKBPM);
	}
}

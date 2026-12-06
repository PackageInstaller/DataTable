using System.Collections.Generic;
using CommonFrameWork;

public sealed class KBAEBOOMBBO : global::ANCBEFNHEDD<BIHGAKEABAH>
{
	public static global::OCKAAAOJGID<IReadOnlyList<JCEEGBFFOHL>> AIMJNFHFIIJ = new global::OCKAAAOJGID<IReadOnlyList<JCEEGBFFOHL>>();

	private const float PCOIBFHGGPB = 2.2f;

	private readonly Queue<List<JCEEGBFFOHL>> MJFIFIGHFPK = new Queue<List<JCEEGBFFOHL>>();

	private AJKNCHEJGEA LBAICEAMMPO;

	private bool MDHKHJMLLIM;

	private void NIJCKENBIHJ()
	{
		AIMJNFHFIIJ.MODICEEOPPK(KGCAKNEOCGF);
		MDHKHJMLLIM = false;
		LBAICEAMMPO?.CMDIPCEEPHO();
		LBAICEAMMPO = null;
		MJFIFIGHFPK.Clear();
		AJEIKDPGGEK?.PLKINBGCIJI();
	}

	public unsafe override void IMMBAAMFMKB()
	{
		//IL_0005: Invalid comparison between F8 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(double*)(nint)/*Error near IL_0003: Stack underflow*/ > (double)/*Error near IL_0003: ldarga 18 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		_ = 1;
		/*Error near IL_000b: Invalid branch target*/;
	}

	private void KIABNODMGPK()
	{
		if (!MDHKHJMLLIM || LBAICEAMMPO != null || AJEIKDPGGEK == null)
		{
			return;
		}
		while (MJFIFIGHFPK.Count > 0)
		{
			List<JCEEGBFFOHL> mJBEIBBKNIN = MJFIFIGHFPK.Dequeue();
			if (AJEIKDPGGEK.MONHCAFLHEC(mJBEIBBKNIN))
			{
				LBAICEAMMPO = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(2.2f, BPIDHHMAGBH);
				break;
			}
		}
	}

	public override void OONPKLNIDAK()
	{
		NIJCKENBIHJ();
		base.OONPKLNIDAK();
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		AIMJNFHFIIJ.BKLNOBHICGJ(KGCAKNEOCGF);
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		NIJCKENBIHJ();
	}

	public override void OIEOBHAPMEJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void BPIDHHMAGBH(object DMLAAAJAFLL)
	{
		LBAICEAMMPO = null;
		AJEIKDPGGEK?.PLKINBGCIJI();
		KIABNODMGPK();
	}

	public override void CBNHIAGIGNK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void KGCAKNEOCGF(IReadOnlyList<JCEEGBFFOHL> MJBEIBBKNIN)
	{
		if (MJBEIBBKNIN != null && MJBEIBBKNIN.Count != 0)
		{
			MJFIFIGHFPK.Enqueue(new List<JCEEGBFFOHL>(MJBEIBBKNIN));
			KIABNODMGPK();
		}
	}

	private void FANBMNGPLKC()
	{
		MDHKHJMLLIM = false;
		LBAICEAMMPO?.GGEDAFGGFOG();
	}

	public unsafe override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		//IL_0005: Invalid comparison between F8 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(double*)(nint)/*Error near IL_0003: Stack underflow*/ > (double)/*Error near IL_0003: ldarga 18 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		_ = 1;
		/*Error near IL_000b: Invalid branch target*/;
	}
}

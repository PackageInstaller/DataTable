using System.Collections.Generic;
using CommonFrameWork;

public sealed class KFDEELLIOMK : global::ANCBEFNHEDD<JLHCEONNOBA>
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
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAD*/;
	}

	private void BPIDHHMAGBH(object DMLAAAJAFLL)
	{
		LBAICEAMMPO = null;
		AJEIKDPGGEK?.PLKINBGCIJI();
		KIABNODMGPK();
	}

	public unsafe override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAD*/;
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

	public override void CBNHIAGIGNK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	public void KGCAKNEOCGF(IReadOnlyList<JCEEGBFFOHL> MJBEIBBKNIN)
	{
		if (MJBEIBBKNIN != null && MJBEIBBKNIN.Count != 0)
		{
			MJFIFIGHFPK.Enqueue(new List<JCEEGBFFOHL>(MJBEIBBKNIN));
			KIABNODMGPK();
		}
	}

	public override void OIEOBHAPMEJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	private void FANBMNGPLKC()
	{
		MDHKHJMLLIM = false;
		LBAICEAMMPO?.GGEDAFGGFOG();
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		AIMJNFHFIIJ.BKLNOBHICGJ(KGCAKNEOCGF);
	}

	public override void OONPKLNIDAK()
	{
		NIJCKENBIHJ();
		base.OONPKLNIDAK();
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		NIJCKENBIHJ();
	}
}

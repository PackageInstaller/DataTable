using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class EHBCFMLBOJH : global::GHFAAMMIEKH<HCDKNGFJNDC>
{
	[CompilerGenerated]
	private sealed class FDCKGJCEIJA
	{
		public EHBCFMLBOJH _003C_003E4__this;

		public bool m_VideoMode;

		internal void FCAADEPEKHA()
		{
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(5001221u, _003C_003E4__this.FDGBMNHFJAL, true);
			if (m_VideoMode)
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB(1f);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101142u, _003C_003E4__this.FDGBMNHFJAL, true);
		}

		public FDCKGJCEIJA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const string DPIGNFCONPB = "MissileLaunch";

	private int HAAIEJPKAOB;

	private DOIAAKIFOEE.JEIFNAKHAIM JDOKHGDMPGH;

	public EHBCFMLBOJH(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		FDCKGJCEIJA CS_0024_003C_003E8__locals5 = new FDCKGJCEIJA();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL);
		uint nNJECBHICFN = dataById.NKNFAGMNEIB.NNJECBHICFN;
		_ = dataById.NKNFAGMNEIB.KMPCGEKKDIH;
		PBBJJBLMJEA dataById2 = LKPKEOCIFAI.BCCOCJHLDCL.GetDataById(nNJECBHICFN);
		CS_0024_003C_003E8__locals5.m_VideoMode = false;
		GCCMBJHLAPG gCCMBJHLAPG = Singleton<GCCMBJHLAPG>.Instance;
		Singleton<MessageSystemEx>.Instance.AddListener(101145u, IMPMCJKJDOF);
		Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: false);
		gCCMBJHLAPG.PADJHECFOCO(dataById2.HKPFCJPBJHF, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(5001221u, CS_0024_003C_003E8__locals5._003C_003E4__this.FDGBMNHFJAL, true);
			if (CS_0024_003C_003E8__locals5.m_VideoMode)
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KOGKHLGEGIB(1f);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101142u, CS_0024_003C_003E8__locals5._003C_003E4__this.FDGBMNHFJAL, true);
		});
		JDOKHGDMPGH = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
		if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (HAAIEJPKAOB > 0)
		{
			HAAIEJPKAOB--;
			if (HAAIEJPKAOB == 0)
			{
				KIKIGOOBEJP();
			}
		}
	}

	[CompilerGenerated]
	private void DNOJBONILGC()
	{
		Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
		HAAIEJPKAOB = 2;
		if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, JDOKHGDMPGH);
		}
	}

	private void IMPMCJKJDOF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101145u, IMPMCJKJDOF);
		Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: false);
		Singleton<GCCMBJHLAPG>.Instance.PADJHECFOCO("MissileLaunch", () =>
		{
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
			HAAIEJPKAOB = 2;
			if (JDOKHGDMPGH != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, JDOKHGDMPGH);
			}
		});
	}
}

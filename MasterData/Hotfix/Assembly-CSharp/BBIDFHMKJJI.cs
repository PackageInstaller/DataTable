using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public sealed class BBIDFHMKJJI
{
	[CompilerGenerated]
	private sealed class CEMDOJPPAAI
	{
		public BBIDFHMKJJI _003C_003E4__this;

		public int current;

		public CEMDOJPPAAI()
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

		internal void OINLEPDOLEI(int code)
		{
			_003C_003E4__this.CIKNPBBHOLN(current, code);
		}
	}

	private readonly GBOPGKBJMFI AGFOOEIJDHF;

	private bool GDOHPHAFIEO;

	private bool OENNHHMNBJE;

	private bool CBEEEHKKEAH;

	private bool OHEOPFMJGDN;

	private int NNKCDGBGHOM;

	public bool MFFKCLHGHJH => GDOHPHAFIEO;

	public bool LJGEGGLEGPB
	{
		get
		{
			if (IFDFPIGHBAG.JGOBFFOHCHL != null)
			{
				return !OHEOPFMJGDN;
			}
			return false;
		}
	}

	public void NIJCKENBIHJ(string MOCNOCHBIGD)
	{
		if (GDOHPHAFIEO && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovStageFinish] cleared reason={MOCNOCHBIGD} delivered={CBEEEHKKEAH} queued={OHEOPFMJGDN}");
		}
		GDOHPHAFIEO = false;
		CBEEEHKKEAH = false;
		OHEOPFMJGDN = false;
		NNKCDGBGHOM++;
	}

	public BBIDFHMKJJI(GBOPGKBJMFI AGFOOEIJDHF)
	{
		this.AGFOOEIJDHF = AGFOOEIJDHF;
	}

	public void Update()
	{
		if (OHEOPFMJGDN && LJGEGGLEGPB)
		{
			KJEECLPKBHF kJEECLPKBHF = AGFOOEIJDHF.BJABODABJCD;
			if (kJEECLPKBHF == null || !kJEECLPKBHF.KAIFIAHFFKI)
			{
				OHEOPFMJGDN = false;
				KPOBJBNKLJP("queued");
			}
		}
	}

	private void PCAFDGOBADG(HGFPFOLGCFJ BHEKFOOEJFF)
	{
		NIJCKENBIHJ("Finished");
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HGFPFOLGCFJ>(AFKDMDMGOAJ.MsgScDarkovFinishStage, PCAFDGOBADG);
	}

	public bool LOICCCNFFCA(bool OMLFDMBPECE, string IMJEPJKHLDA)
	{
		if (!LJGEGGLEGPB)
		{
			return false;
		}
		GDOHPHAFIEO = true;
		OENNHHMNBJE = OMLFDMBPECE;
		CBEEEHKKEAH = false;
		OHEOPFMJGDN = false;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovStageFinish] request win={OMLFDMBPECE} source={IMJEPJKHLDA}");
		}
		KPOBJBNKLJP(IMJEPJKHLDA);
		return true;
	}

	public void BGEOHDGJPOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HGFPFOLGCFJ>(AFKDMDMGOAJ.MsgScDarkovFinishStage, PCAFDGOBADG);
		NIJCKENBIHJ("Destroy");
	}

	public void IMDACMEBAHI()
	{
		if (GDOHPHAFIEO && !CBEEEHKKEAH)
		{
			OHEOPFMJGDN = true;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovStageFinish] resend queued on reconnect win={OENNHHMNBJE}");
			}
		}
	}

	private void CIKNPBBHOLN(int HNLGLPAGMKK, int CLPIBAHMDDP)
	{
		if (HNLGLPAGMKK == NNKCDGBGHOM && GDOHPHAFIEO && CLPIBAHMDDP == -1000001)
		{
			CBEEEHKKEAH = true;
			OHEOPFMJGDN = false;
		}
	}

	private void KPOBJBNKLJP(string IMJEPJKHLDA)
	{
		CEMDOJPPAAI CS_0024_003C_003E8__locals4 = new CEMDOJPPAAI();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.current = ++NNKCDGBGHOM;
		AEFFGEDCGJO dKMPBDOFJNA = new AEFFGEDCGJO
		{
			EJDNGDNKGOK = OENNHHMNBJE
		};
		if (Singleton<OLOPEGPBALI>.Instance.KOBCNEKLFNO(dKMPBDOFJNA, (int code) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.CIKNPBBHOLN(CS_0024_003C_003E8__locals4.current, code);
		}) == 0)
		{
			OHEOPFMJGDN = true;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovStageFinish] send blocked, queued win={OENNHHMNBJE} source={IMJEPJKHLDA}");
			}
		}
	}
}

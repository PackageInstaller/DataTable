using System;
using System.Runtime.CompilerServices;

[AKKEFECJKHH]
internal class IGDGBFIFMOB : Exception
{
	private const string CDEODNDJGJB = "***事件执行达到[2]阶溢出，逻辑层出现重大逻辑BUG***";

	[CompilerGenerated]
	private int BNIOLDMCNPP__BackingField;

	[CompilerGenerated]
	private string GIEODPMABAH__BackingField;

	public int EGMMPPMFOHG
	{
		[CompilerGenerated]
		get
		{
			return BNIOLDMCNPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNIOLDMCNPP__BackingField = value;
		}
	}

	public string FAAPOLCAPJC
	{
		[CompilerGenerated]
		get
		{
			return GIEODPMABAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIEODPMABAH__BackingField = value;
		}
	}

	public override string FDGEILFLDCM => string.Format("{0}，EventId={1} History：{2}", "***事件执行达到[2]阶溢出，逻辑层出现重大逻辑BUG***", EGMMPPMFOHG, FAAPOLCAPJC);

	public IGDGBFIFMOB(int ABKJENFFECL, string OCLPDBMDHPB = "")
		: base("***事件执行达到[2]阶溢出，逻辑层出现重大逻辑BUG***")
	{
		EGMMPPMFOHG = ABKJENFFECL;
		FAAPOLCAPJC = OCLPDBMDHPB;
	}

	public IGDGBFIFMOB(EGEACALNNBJ ABKJENFFECL, string OCLPDBMDHPB = "")
		: base("***事件执行达到[2]阶溢出，逻辑层出现重大逻辑BUG***")
	{
		EGMMPPMFOHG = ABKJENFFECL.EGMMPPMFOHG;
		FAAPOLCAPJC = OCLPDBMDHPB;
	}
}

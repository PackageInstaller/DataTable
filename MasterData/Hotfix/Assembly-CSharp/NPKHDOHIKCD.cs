using System.Runtime.CompilerServices;

public class NPKHDOHIKCD : ACBGLJFICDH
{
	public enum CHNOBBMIAOB
	{
		None,
		SavePoint
	}

	[CompilerGenerated]
	private string ACLAECOIADJ__BackingField;

	[CompilerGenerated]
	private CHNOBBMIAOB GGIBMDEDJKI__BackingField;

	public override string BJHIGAPDGBP => "ScenarioLabel";

	public string MCJDABPMAJE
	{
		[CompilerGenerated]
		get
		{
			return ACLAECOIADJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			ACLAECOIADJ__BackingField = value;
		}
	}

	public CHNOBBMIAOB NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public string GOLAOIABNFD
	{
		get
		{
			if (string.IsNullOrEmpty(FOCEDAMJHHB(MINCEENPJJJ.Arg2, "")))
			{
				return "";
			}
			return MINCEENPJJJ.Arg2.MJNCBIBBBIA();
		}
	}

	public override void MLPLHOKHBLE(KFLHJODDAMO KABEFJGNOMD)
	{
	}

	protected override void EPAEMFLAKDN()
	{
		MCJDABPMAJE = CEDHCJMBJNH(MINCEENPJJJ.Command);
		NLCEOGLCJCH = FOCEDAMJHHB(MINCEENPJJJ.Arg1, CHNOBBMIAOB.None);
	}
}

using System.ComponentModel;
using System.Runtime.CompilerServices;

public abstract class PBJAJBIMAAO
{
	public enum JACBCGINKAF
	{
		[Description("此方案关卡指定点位或范围（与关卡老师沟通，可能需要以方案ID或其他标识做对应）")]
		StageSpecifiedPointOrRange,
		[Description("god自己（用于全体全场技能）")]
		GodSelf,
		[Description("全体player1人形（指定全体人型单位，多次释放）")]
		AllPlayer1Humans,
		[Description("全体player2enemy（指定体敌方单位，多次释放）")]
		AllPlayer2Enemies,
		[Description("随机1名player1人形")]
		RandomOnePlayer1Human,
		[Description("随机1名player2enemy, 如无单位,释放目标player2god")]
		RandomOnePlayer2Enemy,
		[Description("后续补充，如指定属性的排序，单位类型要求等")]
		ToBeExtended
	}

	[CompilerGenerated]
	private JACBCGINKAF BJHDEBGKLND__BackingField;

	[CompilerGenerated]
	private AMDOJEEFOOJ GGIBMDEDJKI__BackingField;

	public JACBCGINKAF OBNEDAOBMNM
	{
		[CompilerGenerated]
		get
		{
			return BJHDEBGKLND__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BJHDEBGKLND__BackingField = value;
		}
	}

	public AMDOJEEFOOJ NLCEOGLCJCH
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

	public virtual void NPDMGKJOMDO(string[] MFBDKBMPAEI)
	{
		NLCEOGLCJCH = MFBDKBMPAEI[0].CDDOOMEOCPC<AMDOJEEFOOJ>();
		OBNEDAOBMNM = MFBDKBMPAEI[1].CDDOOMEOCPC<JACBCGINKAF>();
		DJMDNNDCPKK(MFBDKBMPAEI);
	}

	protected abstract void DJMDNNDCPKK(string[] FCMKJABEDAA);
}

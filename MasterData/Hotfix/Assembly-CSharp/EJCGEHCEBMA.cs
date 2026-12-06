using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;

public class EJCGEHCEBMA : MHBKGGJEDMD
{
	private AVG3DCommand_ToggleUI NHNOKHDEBNM;

	public EIEIEILNICM OKDLBOBNMEI;

	public bool HAMJCPFIONN;

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.OKJCMOOOPLC(this);
	}

	public EJCGEHCEBMA(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			NHNOKHDEBNM = KILDIENPFIK as AVG3DCommand_ToggleUI;
			OKDLBOBNMEI = NHNOKHDEBNM.UIElementType;
			HAMJCPFIONN = NHNOKHDEBNM.isVisible;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		switch (OKDLBOBNMEI)
		{
		case EIEIEILNICM.SkipButton:
			KABEFJGNOMD.AKFBPHIKGDJ.NPDAPFPACPI = HAMJCPFIONN;
			break;
		case EIEIEILNICM.SkipAllButton:
			KABEFJGNOMD.AKFBPHIKGDJ.HDHJJDOJLOG = HAMJCPFIONN;
			break;
		case EIEIEILNICM.ReviewButton:
			KABEFJGNOMD.AKFBPHIKGDJ.CAEEIDKOHMD = HAMJCPFIONN;
			break;
		case EIEIEILNICM.AutoPlayButton:
			KABEFJGNOMD.AKFBPHIKGDJ.LMAKKJFFLEA = false;
			break;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DToggleUI, this, null);
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}
}

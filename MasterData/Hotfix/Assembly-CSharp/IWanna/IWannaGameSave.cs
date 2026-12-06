using System;

namespace IWanna;

[Serializable]
public class IWannaGameSave
{
	public static IWannaGameSave Instance;

	private IWannaStageGroupSaveContext mSaveContext;

	public IWannaStageGroupSaveContext GameSave => mSaveContext;

	public IWannaStageSaveContext CurrentStageSave => AGLDLKEJFPJ(CurrentStageId);

	public uint CurrentStageId => (AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ as IWannaStage).StageId;

	public void FKBEHNIDJED()
	{
		Instance = null;
	}

	public void GGMBBFPLMHH()
	{
		mSaveContext.LPGHBBNLIFA();
	}

	public IWannaGameSave()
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

	public void LPGHBBNLIFA(uint PAPNJOHELJJ)
	{
		Instance = this;
		mSaveContext = new IWannaStageGroupSaveContext();
		mSaveContext.StartStage = PAPNJOHELJJ;
		mSaveContext.LPGHBBNLIFA();
	}

	public IWannaStageSaveContext AGLDLKEJFPJ(uint PAPNJOHELJJ)
	{
		return GameSave.AGLDLKEJFPJ(PAPNJOHELJJ);
	}
}

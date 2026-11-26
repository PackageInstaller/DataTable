using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.InsertionDialogue.Dialogues;

public class StoryLeftInsertionDialogueArg : InsertionDialogueArgBase
{
	public override EDialogueModule module
	{
		get
		{
			return EDialogueModule.LeftSide;
		}
		set
		{
		}
	}

	public override EDialogueSource source
	{
		get
		{
			return EDialogueSource.Story;
		}
		set
		{
		}
	}

	public override bool isValid => freedomDialogId != 0;

	public int freedomDialogId { get; private set; }

	public IExternalCallbackParam freedomDialogueCbParam { get; private set; }

	public void Initialize(int freedomDialogueCfgId, IExternalCallbackParam freedomDialogueCbParam = null)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(freedomDialogueCfgId);
		if (!(data == null) && data.storyType == 2 && AzurWorld.FreedomDialogMgr.CheckFreedomDialogIsNew(freedomDialogueCfgId))
		{
			freedomDialogId = freedomDialogueCfgId;
			this.freedomDialogueCbParam = freedomDialogueCbParam;
		}
	}

	public override void OnReset()
	{
		freedomDialogId = 0;
		freedomDialogueCbParam = null;
	}

	public override string ToString()
	{
		return $"StoryLeftInsertionDialogueArg,module:{module},source:{source},storyId:{freedomDialogId}";
	}
}

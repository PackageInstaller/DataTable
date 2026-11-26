using System;
using Azur.Gameplay.InsertionDialogue.Dialogues;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.InsertionDialogue;

internal class DialogueFactory : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	internal IInsertionDialogue CreateDialogue(InsertionDialogueArgBase arg, Action<IInsertionDialogue> stoppedCb)
	{
		if (arg is StoryLeftInsertionDialogueArg arg2)
		{
			return CreateStoryLeftDialogue(arg2, stoppedCb);
		}
		if (arg is BattleInsertionDialogueArg arg3)
		{
			return CreateBattleDialogue(arg3, stoppedCb);
		}
		return null;
	}

	private StoryLeftInsertionDialogue CreateStoryLeftDialogue(StoryLeftInsertionDialogueArg arg, Action<IInsertionDialogue> stoppedCb)
	{
		StoryLeftInsertionDialogue storyLeftInsertionDialogue = ClassManager.Get<StoryLeftInsertionDialogue>();
		storyLeftInsertionDialogue.Initialize(arg, stoppedCb);
		return storyLeftInsertionDialogue;
	}

	private BattleInsertionDialogue CreateBattleDialogue(BattleInsertionDialogueArg arg, Action<IInsertionDialogue> stoppedCb)
	{
		BattleInsertionDialogue battleInsertionDialogue = ClassManager.Get<BattleInsertionDialogue>();
		battleInsertionDialogue.Initialize(arg, stoppedCb);
		return battleInsertionDialogue;
	}

	public void OnReset()
	{
	}
}

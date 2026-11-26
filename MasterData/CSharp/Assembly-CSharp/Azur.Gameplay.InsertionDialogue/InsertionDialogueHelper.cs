using System;
using Azur.Gameplay.InsertionDialogue.Dialogues;
using Azur.Gameplay.Story;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.InsertionDialogue;

public static class InsertionDialogueHelper
{
	public static bool PlayStoryLeftInsertionDialogue(int storyId, Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = null, Action<StoryReturnParam> loadCompleteCb = null, Action<StoryReturnParam> sectionBeginCb = null, Action<StoryReturnParam> sectionEndCb = null)
	{
		StoryLeftInsertionDialogueArg storyLeftInsertionDialogueArg = ClassManager.Get<StoryLeftInsertionDialogueArg>();
		FreedomDialogStoryCallbackParam freedomDialogStoryCallbackParam = ClassManager.Get<FreedomDialogStoryCallbackParam>();
		storyLeftInsertionDialogueArg.Initialize(storyId, freedomDialogStoryCallbackParam);
		if (!storyLeftInsertionDialogueArg.isValid)
		{
			ClassManager.Free(freedomDialogStoryCallbackParam);
			ClassManager.Free(storyLeftInsertionDialogueArg);
			return false;
		}
		StoryRealEndCallbackParam realEndCallbackParam = new StoryRealEndCallbackParam
		{
			stopTag = 0,
			endParam = new StoryReturnParam()
		};
		freedomDialogStoryCallbackParam.Initialize(realEndCallbackParam, storyRealEndCallback, sectionBeginCb, sectionEndCb);
		bool result = AzurWorld.InsertionDialogueCoordinator.TryPlay(storyLeftInsertionDialogueArg);
		ClassManager.Free(storyLeftInsertionDialogueArg);
		return result;
	}
}

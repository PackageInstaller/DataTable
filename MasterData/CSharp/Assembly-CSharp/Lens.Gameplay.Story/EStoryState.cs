namespace Lens.Gameplay.Story;

public enum EStoryState
{
	None,
	CallPlayStory,
	PrepareProcessStart,
	PrepareProcessEnd,
	StoryStartMask,
	LoadPrefabStart,
	LoadPrefabError,
	LoadPrefabEnd,
	InitSectionStart,
	InitSectionEnd,
	OpenStoryUI,
	InitNoUIEnv,
	StoryCameraSwitch,
	PlaySectionStart,
	PlaySectionEnd,
	EndProcessStart,
	StoryCameraRevert,
	CloseStoryUI,
	CleanupNoUIEnv,
	StoryEndMask,
	RecoverProcessStart,
	RecoverProcessEnd,
	StoryRealEnd
}

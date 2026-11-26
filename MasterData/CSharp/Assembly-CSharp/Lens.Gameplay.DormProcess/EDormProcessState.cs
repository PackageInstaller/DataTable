namespace Lens.Gameplay.DormProcess;

public enum EDormProcessState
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

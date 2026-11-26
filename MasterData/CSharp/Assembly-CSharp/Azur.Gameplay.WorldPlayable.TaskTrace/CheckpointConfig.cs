using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldPlayable.TaskTrace;

[Serializable]
public class CheckpointConfig
{
	[Name("GameplayTag", 0)]
	public BBParameter<GameplayTag> checkpointTag;

	[Name("是否使用剧情", 0)]
	public bool playStory;

	[Name("检查点剧情", 0)]
	[ShowIf("playStory", 1, false)]
	public BBParameter<int> checkpointDialogue;

	[Name("检查点Timeline", 0)]
	[ShowIf("playStory", 0, false)]
	public BBParameter<string> checkpointTimeline;

	[Name("检查点音效", 0)]
	[ShowIf("playStory", 0, false)]
	public BBParameter<string> audioName_Checkpoint;

	public CheckpointData GetData()
	{
		return new CheckpointData
		{
			checkpointTag = checkpointTag.value,
			playStory = playStory,
			checkpointDialogue = checkpointDialogue.value,
			checkpointTimeline = checkpointTimeline.value,
			audioName_Checkpoint = audioName_Checkpoint.value
		};
	}
}

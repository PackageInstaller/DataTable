using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Story.NpcDialog;

namespace Lens.Gameplay.Story;

[Serializable]
public struct FreedomDialogData
{
	public int id;

	public int groupId;

	public string speakerName;

	public string dialogContent;

	public DialogUIStyle uiStyle;

	public int nextId;

	public string soundEventName;

	public int heroId;

	public string heroEmotionId;

	public EVoiceNpcType voiceNpcType;

	public List<int> voiceNpcId;
}

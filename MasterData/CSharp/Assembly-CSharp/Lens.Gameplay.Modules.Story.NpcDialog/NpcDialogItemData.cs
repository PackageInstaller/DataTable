using System.Collections.Generic;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public struct NpcDialogItemData
{
	public int id;

	public string speakerName;

	public string dialogContent;

	public DialogUIStyle uiStyle;

	public bool isBlackFadeIn;

	public bool isBlackFadeOut;

	public int nextId;

	public string voiceEventId;

	public int heroId;

	public string heroEmotionId;

	public string sound;

	public int tagId;

	public ENpcDialogType npcDialogType;

	public EVoiceNpcType voiceNpcType;

	public List<int> voiceNpcId;

	public List<NpcDialogOption> options;

	public List<float> playerPosition;

	public List<float> playerRotation;

	public List<NpcDialogTurnData> turnConfigs;

	public List<NpcDialogAnimData> animConfigs;

	public ENpcDialogExpand expandId;

	public string expandParams;

	public bool HasOptions()
	{
		if (options != null)
		{
			return options.Count > 0;
		}
		return false;
	}

	public bool HasSceneSetup()
	{
		return true;
	}
}

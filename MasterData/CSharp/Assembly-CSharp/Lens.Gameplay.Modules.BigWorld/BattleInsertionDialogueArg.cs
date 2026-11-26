using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleInsertionDialogueArg : InsertionDialogueArgBase
{
	public int entityId;

	public TDBattleMessageUnitrule rule;

	public string sfxPath;

	public string dynamicText;

	public float time;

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
			return EDialogueSource.Battle;
		}
		set
		{
		}
	}

	public override bool isValid => rule != null;

	public override void OnReset()
	{
		entityId = 0;
		rule = default;
		sfxPath = null;
		dynamicText = null;
		time = 0f;
	}
}

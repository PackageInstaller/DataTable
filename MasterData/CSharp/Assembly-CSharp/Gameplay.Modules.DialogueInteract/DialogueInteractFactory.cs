using Azur.Gameplay.Log;
using Gameplay.Modules.DialogueInteract.Datas;
using Lens.Framework;

namespace Gameplay.Modules.DialogueInteract;

public class DialogueInteractFactory
{
	public static BaseDialogueInteract CreateDialogueInteract(DialogueInteractType dialogueInteractType, DialogueInteractData dialogueInteractData)
	{
		BaseDialogueInteract baseDialogueInteract = CreateDialogueInteract(dialogueInteractType);
		if (baseDialogueInteract != null)
		{
			baseDialogueInteract.DialogueInteractData = dialogueInteractData;
		}
		return baseDialogueInteract;
	}

	private static BaseDialogueInteract CreateDialogueInteract(DialogueInteractType dialogueInteractType)
	{
		BaseDialogueInteract result = null;
		switch (dialogueInteractType)
		{
		case DialogueInteractType.BranchInteract:
			return ClassManager.Get<BranchInteract>();
		case DialogueInteractType.HomeDormRoleGiftFurniture:
			return ClassManager.Get<HomeDormRoleGiftFurnitureInteract>();
		case DialogueInteractType.HomeDormRoleDailyTopic:
			return ClassManager.Get<HomeDormRoleDailyTopicInteract>();
		case DialogueInteractType.HomeDormRoleOrderedNextFurnitureExceptDoubleType:
			return ClassManager.Get<HomeDormRoleOrderedNextFurnitureExceptDoubleTypeInteract>();
		case DialogueInteractType.HomeDormRoleChangePajamas:
			return ClassManager.Get<HomeDormRoleChangePajamasInteract>();
		case DialogueInteractType.HomeDormRoleDoubleInteraction:
			return ClassManager.Get<HomeDormRoleDoubleInteractionInteract>();
		case DialogueInteractType.HomeDormRoleFinishSleeping:
			return ClassManager.Get<HomeDormRoleFinishSleepingInteract>();
		case DialogueInteractType.HomeDormRoleFinishWashing:
			return ClassManager.Get<HomeDormRoleFinishWashingInteract>();
		case DialogueInteractType.HomeDormRoleStopDialogue:
			return ClassManager.Get<HomeDormRoleStopDialogueInteract>();
		case DialogueInteractType.HomeDormRoleSwitch2TargetFurniture:
			return ClassManager.Get<HomeDormRoleSwitch2TargetFurnitureInteract>();
		case DialogueInteractType.HomeDormRoleChangePajamasThenGoToTargetFurniture:
			return ClassManager.Get<HomeDormRoleChangePajamasThenGoToTargetFurnitureInteract>();
		default:
			MJLog.LogError("{0}没有对应的交互类型", dialogueInteractType, ELogModule.Home);
			return result;
		}
	}
}

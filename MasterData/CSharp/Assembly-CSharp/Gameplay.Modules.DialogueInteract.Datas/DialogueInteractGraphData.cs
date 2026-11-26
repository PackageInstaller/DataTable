using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.DialogueInteract.Datas;

public class DialogueInteractGraphData : ScriptableObject
{
	public List<DialogueInteractData> FirstLayerDialogueInteractDataList = new List<DialogueInteractData>();
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.DialogueInteract.Datas;

[Serializable]
public class DialogueInteractData
{
	public int Layer;

	public int Priority;

	public DialogueInteractType InteractType;

	public string InteractParamString = "";

	[SerializeReference]
	public List<DialogueInteractData> NextDialogueInteractDataList = new List<DialogueInteractData>();
}

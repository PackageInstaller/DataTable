using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BlendTreeTemplate : MotionTemplate
{
	[SerializeReference]
	public MotionTemplate[] childMotions = new MotionTemplate[0];
}

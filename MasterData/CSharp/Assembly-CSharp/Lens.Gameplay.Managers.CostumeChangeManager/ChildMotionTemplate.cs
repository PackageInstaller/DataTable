using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class ChildMotionTemplate : MotionTemplate
{
	public string module;

	public string aniName;

	public string matchNum;

	public List<OverrideClipMotionTemplate> overrideClipMotions = new List<OverrideClipMotionTemplate>();
}

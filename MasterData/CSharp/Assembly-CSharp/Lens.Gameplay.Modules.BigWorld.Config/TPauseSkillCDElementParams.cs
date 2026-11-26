using System;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("技能CD暂停")]
public class TPauseSkillCDElementParams : TElementParams
{
	[InspectorName("持续时长(ms)")]
	public int duration;

	public override EElementType EElementType => EElementType.PauseSkillCD;

	public override Type RuntimeType => typeof(PauseSkillCDElement);
}

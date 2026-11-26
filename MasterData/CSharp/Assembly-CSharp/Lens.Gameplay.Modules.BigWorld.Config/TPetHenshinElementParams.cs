using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("宠物变身")]
public class TPetHenshinElementParams : TElementParams
{
	public int targetPetConfigID;

	public int endSkillID;

	public override EElementType EElementType => EElementType.PetHensin;

	public override Type RuntimeType => typeof(PetHenshinElement);
}

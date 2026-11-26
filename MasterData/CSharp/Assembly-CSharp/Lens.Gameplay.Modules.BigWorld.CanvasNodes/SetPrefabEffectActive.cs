using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Description("设置预制体特效、模型开关")]
[Name("设置预制体特效、模型开关", 0)]
public class SetPrefabEffectActive : ActionTask
{
	[Name("是否激活", 0)]
	public bool active;

	[Name("特效名称", 0)]
	public List<string> effectNames;

	[Name("mesh名称", 0)]
	public List<string> meshNames;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		PresentationUtility.SyncSetPrefabEffectActive(entity, active, effectNames, meshNames);
		EndAction(success: true);
	}
}

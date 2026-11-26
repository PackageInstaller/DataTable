using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("添加交互", 0)]
[Description("给指定entity添加交互")]
public class AddInteractAction : InteractOneBaseAction
{
	[Name("目标entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("配置ID", 0)]
	public BBParameter<int> configId;

	protected override string info => $"{targetEntity}添加交互<b><color=#FF6C6C>[{configId}]</color></b>";

	protected override bool OnPlay()
	{
		EntityHandle entityHandle = ((targetEntity.value.entity != null) ? targetEntity.value.entity : null);
		if (entityHandle != null)
		{
			AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, configId.value);
			return true;
		}
		return false;
	}
}

using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("LookAtTarget-通用IK看向目标", 0)]
[Description("通过ik组件实现；entityId不填即取消lookAt；目标点名字不填，默认参数读取unit表")]
public class LookAtTargetNew : CommonOneBaseAction
{
	[BlackboardOnly]
	[Name("目标EntityId", 0)]
	public BBParameter<int> lookatEntity;

	[Name("目标点名字", 0)]
	public BBParameter<string> lookAtBoneName;

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return true;
		}
		if (lookatEntity == null || lookatEntity.value == 0)
		{
			entity.entity.Transmit(ETransmitType.DisableLookAtIK, null);
			return true;
		}
		LookAtTargetData lookAtTargetData = new LookAtTargetData();
		lookAtTargetData.lookAtType = LookAtTargetData.LookAtType.LookEntityId;
		lookAtTargetData.lookatBoneName = lookAtBoneName.value;
		lookAtTargetData.lookAtEntityId = lookatEntity.value;
		entity.entity.Transmit(ETransmitType.EnableLookAtIK, lookAtTargetData);
		return true;
	}
}

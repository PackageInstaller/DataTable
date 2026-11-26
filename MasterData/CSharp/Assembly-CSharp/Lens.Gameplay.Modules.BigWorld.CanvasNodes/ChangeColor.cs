using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/Common")]
[Name("换色", 0)]
[Description("通过指定路劲下的配置改变实体指定部位的颜色")]
public class ChangeColor : ActionTask
{
	[Name("功能开关", 0)]
	public BBParameter<bool> isOpen;

	[Name("配置路径", 0)]
	public BBParameter<string> path;

	[Name("融合时间", 0)]
	public BBParameter<float> lerpTime;

	protected override void OnExecute()
	{
		ChangeMaterialParamData changeMaterialParamData = ClassManager.Get<ChangeMaterialParamData>();
		changeMaterialParamData.isOpen = isOpen.value;
		changeMaterialParamData.cfgPath = path.value;
		changeMaterialParamData.lerpTime = lerpTime.value;
		entity.entity.Transmit(ETransmitType.ChangeMaterialParam, changeMaterialParamData);
		ClassManager.Free(changeMaterialParamData);
		EndAction();
	}
}

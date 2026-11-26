using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设置弱响应参数", 0)]
[Description("设置弱响应行为参数")]
public class SetWeakReactionParam : EntityOneBaseAction
{
	public BBParameter<float> cd;

	public BBParameter<float> radius;

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		SetWeakReactionParamArgs setWeakReactionParamArgs = ClassManager.Get<SetWeakReactionParamArgs>();
		setWeakReactionParamArgs.cd = cd.value;
		setWeakReactionParamArgs.radius = radius.value;
		aliveEntity.Transmit(ETransmitType.SetWeakReactionParam, setWeakReactionParamArgs);
		setWeakReactionParamArgs.Free();
		return true;
	}
}

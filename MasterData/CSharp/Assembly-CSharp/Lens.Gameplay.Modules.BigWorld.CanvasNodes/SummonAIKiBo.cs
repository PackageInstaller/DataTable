using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo/KiBoPVE/Action")]
[Description("召唤AI奇波")]
[Name("召唤AI奇波", 0)]
public class SummonAIKiBo : ActionTask
{
	public int configID;

	public int groupID;

	public int index;

	public int level;

	[Name("召唤出的奇波", 0)]
	public BBParameter<EntityHandle> summonedEntity;

	protected override void OnExecute()
	{
		if (!Macro.IsKiboRingSimulator)
		{
			Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
			Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
			KiboVersusAIUtility.CreateRobotKiBoEntity(KiboDuelAPI.GetPos(groupID, index), qua: Quaternion.LookRotation(endPos - endPos2), petId: configID, campType: ECampType.Red, level: level, kiBoShowEnd: OnKiBoShowEnd, cardIndex: index, useSimulatorData: Macro.IsKiboDuelSimulator);
		}
	}

	private void OnKiBoShowEnd(EntityHandle obj)
	{
		summonedEntity.value = obj;
		obj.GetEntity<AliveEntity>().ai.StartGraph();
		EndAction(success: true);
	}
}

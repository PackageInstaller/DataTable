using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("收集战场中心数据")]
[Name("收集战场中心数据(原地)", 0)]
public class BattleFiedlCenterDataGenerator : ActionTask
{
	[Name("设置战场中心点数据", 0)]
	public BBParameter<Vector3> centerPos;

	[Name("设置战场中心点旋转数据", 0)]
	public BBParameter<Vector3> centerRot;

	private EntityHandle m_battleFieldEntity;

	protected override string info => "收集战场中心数据";

	protected override void OnExecute()
	{
		base.OnExecute();
		EndAction(success: true);
	}
}

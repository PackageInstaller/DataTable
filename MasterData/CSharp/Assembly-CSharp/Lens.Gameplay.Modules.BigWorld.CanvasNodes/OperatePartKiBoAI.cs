using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("操作巢穴的奇波和boss逻辑")]
[Name("操作巢穴的奇波和boss逻辑", 0)]
public class OperatePartKiBoAI : ActionTask
{
	[Name("操作符是否停止", 0)]
	public bool isStop;

	protected override string info
	{
		get
		{
			if (!isStop)
			{
				return "重启巢穴的奇波和boss逻辑";
			}
			return "停止巢穴的奇波和boss逻辑";
		}
	}

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		KiBoFieldEntity kiBoFieldEntity = entity.GetEntity<KiBoFieldEntity>();
		if (kiBoFieldEntity != null)
		{
			EntityLogicOperateArgs entityLogicOperateArgs = ClassManager.Get<EntityLogicOperateArgs>();
			if (isStop)
			{
				entityLogicOperateArgs.operateType = EntityLogicOperateType.Set;
				entityLogicOperateArgs.targetEntityTypes = new List<EEntityType>
				{
					EEntityType.KiBo,
					EEntityType.KiBoMonster,
					EEntityType.KiBoBoss,
					EEntityType.KiBoAiFriend
				};
			}
			else
			{
				entityLogicOperateArgs.operateType = EntityLogicOperateType.Clear;
			}
			kiBoFieldEntity.Transmit(ETransmitType.EntityTypeArrayLogicOperate, entityLogicOperateArgs);
			ClassManager.Free(entityLogicOperateArgs);
		}
		EndAction();
	}
}

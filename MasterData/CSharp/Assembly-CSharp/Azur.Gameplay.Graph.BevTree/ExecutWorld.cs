using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("执行具体解谜完毕事件")]
[Name("宠物解谜技能处理完毕", 0)]
public class ExecutWorld : CommonOneBaseAction
{
	public enum ExecuteType
	{
		[InspectorName("宠物解谜技能释放完毕")]
		PuzzleEnd = 1
	}

	[Name("大世界事件执行", 0)]
	public ExecuteType executeType = ExecuteType.PuzzleEnd;

	[Name("是否等待反馈", 0)]
	public bool needStayWait;

	protected override string info => "宠物解谜处理完毕后处理";

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return false;
		}
		if (executeType == ExecuteType.PuzzleEnd && entity.entity is PetEntity petEntity)
		{
			petEntity.data.SetPetState(0);
		}
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId < 0 && (!needStayWait || !entity.GetEntity<AliveEntity>().data.gameplayTagContainer.HasTag("Puzzle.Pet.Wait")))
		{
			DisPuzzleFinish();
			entity.GetEntity<AliveEntity>().data.gameplayTagContainer.RemoveTag("Puzzle.Pet");
		}
		return true;
	}

	private void DisPuzzleFinish()
	{
		EntityManager.PetDecryptFinish(entity.entity.data.entityId);
	}

	protected override void OnStop()
	{
		DisPuzzleFinish();
	}
}

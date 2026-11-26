using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskEntityEquipPet : TaskEntityBase
{
	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		TaskEquipPetData contentData = GetContentData<TaskEquipPetData>();
		int teamIndex = contentData.teamIndex;
		int petConfigId = contentData.petConfigId;
		ulong heroByFormationPosIndex = AzurWorld.formationMgr.GetHeroByFormationPosIndex(teamIndex);
		PetData petItemByConfigId = AzurWorld.petMgr.GetPetItemByConfigId(petConfigId);
		if (petItemByConfigId != null)
		{
			AzurWorld.heroMgr.ReqWearPet(heroByFormationPosIndex, petItemByConfigId.guid, null);
		}
		else
		{
			MJLog.LogError("[TaskExec][Action][EquipPet] 策划配置错误, 或者GM指令跳过任务导致宠物丢失无法装配, 需要策划检查配置!! 配置ID:{0}", petConfigId);
		}
		StepOver();
		Complate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}
}

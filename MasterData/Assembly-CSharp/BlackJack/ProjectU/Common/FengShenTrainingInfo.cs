using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenTrainingInfo
{
	public Dictionary<FengShenTrainingPropertyType, int> Properties = new Dictionary<FengShenTrainingPropertyType, int>();

	public Dictionary<FengShenTrainingPropertyType, int> PropertiesDailyBase = new Dictionary<FengShenTrainingPropertyType, int>();

	public List<FengShenTrainingInstructionInfo> InstructionInfos = new List<FengShenTrainingInstructionInfo>();

	public List<FengShenTrainingExecInstructionInfo> ExecInstructionInfos = new List<FengShenTrainingExecInstructionInfo>();

	[CompilerGenerated]
	private int _0024IFA;

	public List<int> TrainingSkillIds = new List<int>();

	[CompilerGenerated]
	private int _0024jFA;

	public List<FengShenEffectGroupInfo> EventEffectGroups = new List<FengShenEffectGroupInfo>();

	public int TrainingEventCD
	{
		[CompilerGenerated]
		get
		{
			return _0024IFA;
		}
		[CompilerGenerated]
		set
		{
			_0024IFA = value;
		}
	}

	public int UsedTrainingSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024jFA;
		}
		[CompilerGenerated]
		set
		{
			_0024jFA = value;
		}
	}

	public FengShenTrainingInfo _0024kib()
	{
		FengShenTrainingInfo fengShenTrainingInfo = new FengShenTrainingInfo();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in Properties)
		{
			fengShenTrainingInfo.Properties.Add(property.Key, property.Value);
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in PropertiesDailyBase)
		{
			fengShenTrainingInfo.PropertiesDailyBase.Add(item.Key, item.Value);
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in InstructionInfos)
		{
			fengShenTrainingInfo.InstructionInfos.Add(new FengShenTrainingInstructionInfo
			{
				Id = instructionInfo.Id,
				LifeTime = instructionInfo.LifeTime
			});
		}
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in ExecInstructionInfos)
		{
			fengShenTrainingInfo.ExecInstructionInfos.Add(new FengShenTrainingExecInstructionInfo
			{
				Id = execInstructionInfo.Id,
				Index = execInstructionInfo.Index,
				IsTrainingEvent = execInstructionInfo.IsTrainingEvent
			});
		}
		fengShenTrainingInfo.TrainingEventCD = TrainingEventCD;
		foreach (int trainingSkillId in TrainingSkillIds)
		{
			fengShenTrainingInfo.TrainingSkillIds.Add(trainingSkillId);
		}
		fengShenTrainingInfo.UsedTrainingSkillId = UsedTrainingSkillId;
		foreach (FengShenEffectGroupInfo eventEffectGroup in EventEffectGroups)
		{
			fengShenTrainingInfo.EventEffectGroups.Add(new FengShenEffectGroupInfo
			{
				GroupId = eventEffectGroup.GroupId,
				LifeTime = eventEffectGroup.LifeTime
			});
		}
		return fengShenTrainingInfo;
	}
}

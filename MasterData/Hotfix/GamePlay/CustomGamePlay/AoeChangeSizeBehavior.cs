#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.ChangeAoeSize)]
public class AoeChangeSizeBehavior : AoeBenchMarkBehavior
{
	public float ChangeSpeedPerExecute;

	public float ChangeTimePerExecute;

	private float _lastExecuteTime;

	private float _changeTotalSpeed;

	private float _changeTotalTime;

	private bool bIsInitFinish;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		if (paramA.Count < 2)
		{
			Log.Error("[Aoe]ChangeSizeBehavior Config ParamA is Wrong,Please Check Excel,AoeID:" + aoeSpawnParameter.AoeId);
		}
		ChangeSpeedPerExecute = (float)paramA[0] / 1000f;
		ChangeTimePerExecute = (float)paramA[1] / 1000f;
	}

	public override void OnReset()
	{
		_lastExecuteTime = 0f;
		_changeTotalSpeed = 0f;
		_changeTotalTime = 0f;
		bIsInitFinish = false;
	}

	public override void DoExecute(EAoeBehaviorType executeType)
	{
		if (OwnerWorld != null)
		{
			_lastExecuteTime = (float)OwnerWorld.CommandFrame * OwnerWorld.ConstantCommandFrameInterval;
			_changeTotalSpeed = ChangeSpeedPerExecute;
			_changeTotalTime = ChangeTimePerExecute;
			bIsInitFinish = true;
		}
	}

	protected override void OnUpdate()
	{
		UpdateChangeSize();
	}

	private void UpdateChangeSize()
	{
		if (OwnerWorld != null && bIsInitFinish && !((float)OwnerWorld.CommandFrame * OwnerWorld.ConstantCommandFrameInterval - _lastExecuteTime >= _changeTotalTime))
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
			if (entity != null)
			{
				AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
				AoeModel aoeModel = singletonComponent.GetAoeModelInfoWithEntity(entity.ID);
				aoeModel.Radius += _changeTotalSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
				singletonComponent.SetAoeModelInfoWithEntity(entity.ID, ref aoeModel);
			}
		}
	}
}

using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ChainLightning : IResetable
{
	public FChainLightningModel ChainLightningModel;

	public World OwnerWorld;

	public uint OwnerEntityId;

	public uint CasterEntityId;

	public uint StartEntityId;

	public uint LastStayEntityId;

	public uint CurrentStayEntityId;

	public float3 CurrentStayPosition;

	public int ResidueJumpTimes;

	public bool bIsNeedForceDestroy;

	public float JumpDelayTime;

	public float JumpDelayTimeHandle;

	public List<uint> AlreadyJumpEntityList = new List<uint>();

	public ChainLightningSearchNextTarget? SearchNextTarget;

	public ChainLightningApplyEffectToCurrentEntity? ApplyEffectToCurrentEntity;

	public ChainLightningCheckNeedRecycle? CheckNeedRecycle;

	public List<int> EffectParamA = new List<int>();

	public List<int> EffectParamB = new List<int>();

	public List<int> EffectParamC = new List<int>();

	public void Init(World world, FChainLightningModelInitParam initParam)
	{
		OwnerWorld = world;
		bIsNeedForceDestroy = false;
		ChainLightningConfig chainLightningConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbChainLightningConfig.DataMap[initParam.ChainLightningId];
		FChainLightningModel chainLightningModel = new FChainLightningModel
		{
			ChainLightningId = initParam.ChainLightningId,
			MaxJumpTimes = chainLightningConfig.MaxJumpTimes,
			SingleJumpDelayTime = (float)chainLightningConfig.SingleJumpDelayTime / 1000f,
			JumpSearchFuncID = chainLightningConfig.JumpSearchFuncId,
			JumpSearchSortType = chainLightningConfig.JumpSearchSortType
		};
		ChainLightningModel = chainLightningModel;
		EffectParamA.AddRange(chainLightningConfig.EffectParamA);
		EffectParamB.AddRange(chainLightningConfig.EffectParamB);
		EffectParamC.AddRange(chainLightningConfig.EffectParamC);
		SearchNextTarget = ChainLightningFuncLibrary.SearchNextTargetFunc[1];
		ApplyEffectToCurrentEntity = ChainLightningFuncLibrary.ApplyEffectToEntityFunc[chainLightningConfig.ApplyEffectId];
		CheckNeedRecycle = ChainLightningFuncLibrary.CheckRecycleFunc[1];
		OwnerEntityId = initParam.OwnerEntityId;
		CasterEntityId = initParam.CasterEntityId;
		StartEntityId = initParam.StartEntityId;
		CurrentStayEntityId = StartEntityId;
		LastStayEntityId = StartEntityId;
		AlreadyJumpEntityList.Add(StartEntityId);
		if (world.GetEntity(CurrentStayEntityId) != null)
		{
			CurrentStayPosition = world.GetEntity(CurrentStayEntityId).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		}
		ResidueJumpTimes = ChainLightningModel.MaxJumpTimes;
		JumpDelayTime = ChainLightningModel.SingleJumpDelayTime;
	}

	public void Reset()
	{
		ChainLightningModel = default;
		EffectParamA.Clear();
		EffectParamB.Clear();
		EffectParamC.Clear();
		AlreadyJumpEntityList.Clear();
	}
}

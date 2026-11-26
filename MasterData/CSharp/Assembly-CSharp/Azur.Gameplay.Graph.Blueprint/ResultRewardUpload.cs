using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("收取奖励", 0)]
[Category("世界/玩法")]
[Description("解密或机关玩法结束，在进行操作或者直接进行的一个阶段，进行奖励释放")]
public class ResultRewardUpload : WorldFlowNode
{
	[Name("使用传入的Entity", 0)]
	public bool useInputEntity;

	[Name("结算额外数据类型", 0)]
	[GatherPortsCallback]
	public EFinishExtraContextType finishExtraContextType;

	[Name("领取的玩法完成奖励对应索引", 0)]
	public List<BBParameter<int>> playableFinishRewards;

	private FlowInput m_rewardResult;

	private FlowOutput m_OutResult;

	private EntityInput<EntityHandle> m_inputEntity;

	private ValueInput<uint> m_ResultData;

	private ValueInput<int> m_RewardPlayableId;

	[Name("解谜奇波entity", 0)]
	private ValueInput<EntityHandle> m_PuzzleKiboEntity;

	[Name("解谜奇波entity uuid", 0)]
	private ValueInput<ulong> m_PuzzleKiboEntityUuid;

	[Name("解谜属性", 0)]
	private ValueInput<int> m_PuzzleAttr;

	private Flow m_InputFlow;

	private RewardPresentationComponent m_RewardPresentationComponent;

	protected override void RegisterPorts()
	{
		m_rewardResult = AddFlowInput("RewardResult", OnInputRewardResult);
		m_OutResult = AddFlowOutput("RewardOver");
		m_inputEntity = AddEntityInput<EntityHandle>("Drop Entity");
		m_ResultData = AddValueInput<uint>("结算数据(如果有)");
		m_RewardPlayableId = AddValueInput<int>("玩法奖励掉落物中心对象id");
		if (finishExtraContextType == EFinishExtraContextType.KiboPuzzle)
		{
			m_PuzzleKiboEntity = AddValueInput<EntityHandle>("解谜奇波Entity");
			m_PuzzleKiboEntityUuid = AddValueInput<ulong>("解谜奇波Entity UUID");
			m_PuzzleAttr = AddValueInput<int>("解谜属性");
		}
	}

	protected override void OnStop()
	{
		if (m_RewardPresentationComponent != null)
		{
			RewardPresentationComponent rewardPresentationComponent = m_RewardPresentationComponent;
			rewardPresentationComponent.onRewardControlOver = (Action)Delegate.Remove(rewardPresentationComponent.onRewardControlOver, new Action(OnRewardPresentationControlOver));
		}
	}

	private void OnInputRewardResult(Flow f)
	{
		m_InputFlow = f;
		EntityHandle value = m_inputEntity.value;
		if (value != null && AzurWorld.TaskMgr.CheckIsTaskSpecialNpc(value.entity.data.entityId))
		{
			m_OutResult?.Call(m_InputFlow);
			return;
		}
		if (graphTarget != null && graphTarget is IDynamicContent dynamicContent && !useInputEntity)
		{
			int num = 0;
			num = dynamicContent.ContainerObjId;
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
			if (serverData != null && serverData.complete)
			{
				m_OutResult?.Call(m_InputFlow);
				return;
			}
			ExtWorldContext worldExtraContext = GetWorldExtraContext();
			if (value == null)
			{
				AzurWorld.service.map.TryInteractObject(num, 0, isAddList: false, WorldObjInteractType.InteractNormal, isCache: false, OnNetMsgCallback, 0, 0, worldExtraContext);
			}
			else
			{
				AzurWorld.service.map.TryInteractObject(num, value.entity.data.entityId, isAddList: false, WorldObjInteractType.InteractNormal, isCache: false, OnNetMsgCallback, 0, 0, worldExtraContext);
			}
			return;
		}
		if (graphTarget != null)
		{
			PlayableUnit playableUnitWithIPlayableObject = PlayableGraphHelper.GetPlayableUnitWithIPlayableObject(graphTarget, out var iPlayableObject);
			if (playableUnitWithIPlayableObject != null)
			{
				if (iPlayableObject == null)
				{
					ValueInput<int> rewardPlayableId = m_RewardPlayableId;
					if (rewardPlayableId != null && rewardPlayableId.value >= 0)
					{
						iPlayableObject = playableUnitWithIPlayableObject.FindIPlayableObject(m_RewardPlayableId.value);
					}
				}
				m_RewardPresentationComponent = playableUnitWithIPlayableObject.GetComponent<RewardPresentationComponent>();
				if (m_RewardPresentationComponent != null)
				{
					RewardPresentationComponent rewardPresentationComponent = m_RewardPresentationComponent;
					rewardPresentationComponent.onRewardControlOver = (Action)Delegate.Remove(rewardPresentationComponent.onRewardControlOver, new Action(OnRewardPresentationControlOver));
					RewardPresentationComponent rewardPresentationComponent2 = m_RewardPresentationComponent;
					rewardPresentationComponent2.onRewardControlOver = (Action)Delegate.Combine(rewardPresentationComponent2.onRewardControlOver, new Action(OnRewardPresentationControlOver));
				}
				List<int> list = CollectionPool<List<int>, int>.Get();
				list.Clear();
				if (playableFinishRewards == null || playableFinishRewards.Count == 0)
				{
					list.Add(0);
				}
				else
				{
					foreach (BBParameter<int> playableFinishReward in playableFinishRewards)
					{
						if (playableFinishReward != null && playableFinishReward.value >= 0)
						{
							list.Add(playableFinishReward.value);
						}
					}
				}
				PlayableUnitHelper.ClaimPlayableFinishRewards(playableUnitWithIPlayableObject, list, iPlayableObject?.id ?? (-1));
				CollectionPool<List<int>, int>.Release(list);
				if (m_RewardPresentationComponent == null)
				{
					m_OutResult?.Call(m_InputFlow);
				}
				return;
			}
		}
		if (m_inputEntity.value == null)
		{
			return;
		}
		int num2 = 0;
		if (value.entity is WorldEntity worldEntity)
		{
			num2 = worldEntity.worldData.worldMapId;
		}
		ObjectServerData serverData2 = AzurWorld.service.map.GetServerData(num2);
		if (serverData2 != null && serverData2.complete)
		{
			m_OutResult?.Call(m_InputFlow);
			return;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num2);
		if (TDWorldmapTable.IsDynamicObject(num2) && worldMapUnit == null)
		{
			AzurWorld.service.map.m_Server.DeleteDynamicObject(num2);
			WorldAdapter.ShowFlyMsg("ui_data_update", isWordsKey: true);
		}
		else if (worldMapUnit != null && worldMapUnit is WorldChestEnemy worldChestEnemy)
		{
			worldChestEnemy?.OnChestTriggered();
			m_OutResult?.Call(m_InputFlow);
		}
		else
		{
			ExtWorldContext worldExtraContext2 = GetWorldExtraContext();
			AzurWorld.service.map.TryInteractObject(num2, value.entity.data.entityId, isAddList: false, WorldObjInteractType.InteractNormal, isCache: false, OnNetMsgCallback, 0, 0, worldExtraContext2);
		}
	}

	private void OnNetMsgCallback(int errorCode, object msgData)
	{
		if (errorCode == 0)
		{
			m_OutResult?.Call(m_InputFlow);
		}
	}

	private void OnRewardPresentationControlOver()
	{
		m_OutResult?.Call(m_InputFlow);
	}

	private ExtWorldContext GetWorldExtraContext()
	{
		if (finishExtraContextType == EFinishExtraContextType.KiboPuzzle)
		{
			ExtWorldContext extWorldContext = ProtoFactory.Get<ExtWorldContext>();
			extWorldContext.extType = 1u;
			extWorldContext.extUint321 = (uint)m_PuzzleAttr.value;
			PetEntity petEntity = m_PuzzleKiboEntity.value?.GetEntity<PetEntity>();
			if (petEntity != null)
			{
				extWorldContext.extUint641 = petEntity.data.UUID;
			}
			else if (m_PuzzleKiboEntityUuid != null && m_PuzzleKiboEntityUuid.value != 0L)
			{
				extWorldContext.extUint641 = m_PuzzleKiboEntityUuid.value;
			}
			else
			{
				MJLog.LogError("领取奖励获取奇波解谜攻击者entity失败!", ELogModule.Puzzle);
			}
			return extWorldContext;
		}
		return null;
	}
}

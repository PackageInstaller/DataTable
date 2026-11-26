using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Boss首通宝箱收取", 0)]
[Category("世界/玩法")]
[Description("Boss首通宝箱交互，通过CSProtoWorldBossChestGetReq协议领取奖励")]
public class BossFirstChestRewardUpload : WorldFlowNode
{
	private FlowInput m_rewardResult;

	private FlowOutput m_OutResult;

	private EntityInput<EntityHandle> m_inputEntity;

	private Flow m_InputFlow;

	protected override void RegisterPorts()
	{
		m_rewardResult = AddFlowInput("RewardResult", OnInputRewardResult);
		m_OutResult = AddFlowOutput("RewardOver");
		m_inputEntity = AddEntityInput<EntityHandle>("Drop Entity");
	}

	private void OnInputRewardResult(Flow f)
	{
		m_InputFlow = f;
		int valueOrDefault = (m_inputEntity.value?.entity?.data?.entityId).GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			MJLog.LogError("[BossFirstChestRewardUpload] 无法获取交互Entity的entityId", ELogModule.World);
			return;
		}
		uint chestId = AzurWorld.BossFirstChestMgr.FindChestIdByEntityId(valueOrDefault);
		if (chestId == 0)
		{
			MJLog.LogError("[BossFirstChestRewardUpload] 通过entityId={0}未找到对应的chestId", valueOrDefault, ELogModule.World);
			return;
		}
		if (AzurWorld.BossFirstChestMgr.IsChestReceived(chestId))
		{
			m_OutResult?.Call(m_InputFlow);
			return;
		}
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = chestId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldBossChestGetReq, cSUint, (int errorCode, object msgData) =>
		{
			OnNetMsgCallback(errorCode, msgData, chestId);
		}, isMask: false);
	}

	private void OnNetMsgCallback(int errorCode, object msgData, uint chestId)
	{
		if (errorCode != 0)
		{
			MJLog.LogError("[BossFirstChestRewardUpload] 领取失败 errorCode={0}", errorCode, ELogModule.World);
			return;
		}
		m_OutResult?.Call(m_InputFlow);
		if (msgData is Rewards rewards)
		{
			EntityHandle value = m_inputEntity.value;
			Vector3 bornPosition = ((value?.entity?.data?.transform != null) ? (value.entity.data.transform.position + Vector3.up * 0.5f) : Vector3.zero);
			uint[] dropIds = null;
			TDBossFirstChestDrop data = TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetData((int)chestId);
			if (data.id != 0 && data.drop > 0)
			{
				dropIds = new uint[1] { (uint)data.drop };
			}
			AzurWorld.DropItemMgr.DropReward(bornPosition, rewards, 0, 0, 0f, (int)rewards.src, dropIds);
		}
	}
}

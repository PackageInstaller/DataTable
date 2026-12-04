using CSnap.Client;
using CSnap.Client.Extension.V2;
using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

public class ClientProcessChainLightningJumpInfoReliableSystem : ClientProcessReliableMsgBaseSystem<NotifyChainLightningJumpInfo>
{
	protected override bool ProcessSingleReliableMsg(NotifyChainLightningJumpInfo notify)
	{
		for (int i = 0; i < notify.NotifyChainJumpInfoList.Count; i++)
		{
			FNotifyChainJumpInfo notifyChainJumpInfo = notify.NotifyChainJumpInfoList.get_Item(i);
			CreateChainJumpEffect(notifyChainJumpInfo);
		}
		return true;
	}

	private void CreateChainJumpEffect(FNotifyChainJumpInfo notifyChainJumpInfo)
	{
		if (!GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbChainLightningConfig.DataMap.ContainsKey(notifyChainJumpInfo.ChainLightningId))
		{
			return;
		}
		ChainLightningConfig chainLightningConfig = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbChainLightningConfig.DataMap.get_Item(notifyChainJumpInfo.ChainLightningId);
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.Position = float3.zero;
		oneObject.Rotation = quaternion.identity;
		oneObject.ReceiverEntityId = notifyChainJumpInfo.CurrentStayEntityId;
		oneObject.SpawnerEntityId = notifyChainJumpInfo.LastStayEntityId;
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.VFXIndexId = chainLightningConfig.ChainEffectIndex;
		oneObject.VFXTypeId = 0u;
		long vfxIndex = VFXUtils.SpawnVFX(GetWorld(), oneObject);
		if (VFXUtils.GetVFX(GetWorld(), vfxIndex) is VFXBase vFXBase)
		{
			VFXChainLightningExtension vFXExtension = vFXBase.GetVFXExtension<VFXChainLightningExtension>();
			if (vFXExtension != null)
			{
				vFXExtension.Init(GetWorld(), notifyChainJumpInfo, chainLightningConfig);
			}
		}
	}
}

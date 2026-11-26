using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboDuelHelper
{
	private static KiBoDuelData m_duelData = new KiBoDuelData();

	public static int GetNeuAreaId(int artId, GameObject obj)
	{
		if (null == obj)
		{
			return 0;
		}
		int num = int.Parse(obj.name.Split('_')[0]);
		return artId * 10000 + num;
	}

	public static bool IsLocalSummon(EKiboSummonSrcType summonSrcType)
	{
		return (summonSrcType & EKiboSummonSrcType.LocalSummon) != 0;
	}

	public static void SendKiboCastUltraSkill(AliveData data, bool castUltraSkill)
	{
		if (data != null && data.isMainControl)
		{
			CSKiboCastUltraSkill cSKiboCastUltraSkill = ProtoFactory.Get<CSKiboCastUltraSkill>();
			cSKiboCastUltraSkill.guid = data.UUID;
			cSKiboCastUltraSkill.castUltraSkill = castUltraSkill;
			NetManager.SendMessage(CSProtoIDType.CSProtoKiboCastUltraSkill, cSKiboCastUltraSkill, null, isMask: false);
		}
	}

	public static KiBoDuelData GetDuelData()
	{
		if (AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoGetSummonData, m_duelData);
			return m_duelData;
		}
		if (BattleManager.kiBoFieldEntity == null || !BattleManager.kiBoFieldEntity.IsValid())
		{
			return null;
		}
		Entity entity = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer.entity;
		if (entity == null)
		{
			return null;
		}
		entity.Transmit(ETransmitType.KiBoGetSummonData, m_duelData);
		return m_duelData;
	}
}

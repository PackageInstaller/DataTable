using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Rogue;

public class ChallengeTargetComponent : BaseComponent
{
	private readonly Dictionary<ECondType, RoomChallengeProgressData> m_RoomProgressDataDic = new Dictionary<ECondType, RoomChallengeProgressData>();

	protected override void OnCreate()
	{
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoCampaignChallengeTagsNtf, OnSocket_CSProtoRogueChallengeTagsNtf);
	}

	protected override void OnDispose()
	{
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoCampaignChallengeTagsNtf, OnSocket_CSProtoRogueChallengeTagsNtf);
		foreach (RoomChallengeProgressData value in m_RoomProgressDataDic.Values)
		{
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
		}
		m_RoomProgressDataDic.Clear();
	}

	private void DispatchProgressChangedEvent(int condType, long value, long oldValue)
	{
		VarList varList = VarList.Get() < condType < value < oldValue;
		m_RogueMgr.DispatchEvent(ERogueEvent.ChallengeProgressUpdated, varList);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.RogueChallengeProgressUpdated, varList);
	}

	private void OnSocket_CSProtoRogueChallengeTagsNtf(int protoId, object netInfo)
	{
		if (!(netInfo is CampaignChallengeTagsNtf campaignChallengeTagsNtf))
		{
			return;
		}
		foreach (CampaignChallengeTagsNtf.CTagInfo tagsList in campaignChallengeTagsNtf.tagsLists)
		{
			ECondType tagType = (ECondType)tagsList.tagType;
			if (tagType != ECondType.None)
			{
				if (!m_RoomProgressDataDic.TryGetValue(tagType, out var value))
				{
					value = PoolManager.Instance.FastGet<RoomChallengeProgressData>();
					value.Init(tagType);
					m_RoomProgressDataDic.set_Item(tagType, value);
				}
				if (value.value != tagsList.tagProgress)
				{
					long value2 = value.value;
					value.Populate(tagsList);
					DispatchProgressChangedEvent((int)value.condType, value.value, value2);
				}
			}
		}
	}
}

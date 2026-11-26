using System;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class GameEventData_Follow : GameEventData
{
	private ActFollow m_activityFollow;

	private int m_erroCodeCache;

	private object m_objectCache;

	public override void InitEvent(int id, ActivityType eType)
	{
		base.InitEvent(id, eType);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIPageClosed);
	}

	public override void OnReset()
	{
		base.OnReset();
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPageClosed);
	}

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		if (protoData.data != null && protoData.data.activityFollow != null)
		{
			m_activityFollow = protoData.data.activityFollow;
		}
	}

	public bool IsClaimed(uint followType)
	{
		if (m_activityFollow == null)
		{
			return false;
		}
		return m_activityFollow.claimedTypes.Contains(followType);
	}

	private void OnUIPageClosed(EUIStatus eType, VarList data)
	{
		if (data.GetString(0) == "pageCommonWeb" && m_objectCache != null)
		{
			DataUtil.OnHandleShowRewardWithShowType(m_erroCodeCache, m_objectCache, 3);
			m_erroCodeCache = 0;
			m_objectCache = null;
		}
	}

	public void Req_ActivityFollowClick(uint activityId, uint followId, Action callback = null)
	{
		CSActivityFollowReward cSActivityFollowReward = ProtoFactory.Get<CSActivityFollowReward>();
		cSActivityFollowReward.activityId = activityId;
		cSActivityFollowReward.followId = followId;
		NetManager.SendMessage(CSProtoIDType.CSProtoActivityFollowReward, cSActivityFollowReward, (int i, object o) =>
		{
			if (UIManager.IsPageShowed("pageCommonWeb"))
			{
				m_erroCodeCache = i;
				m_objectCache = o;
			}
			else
			{
				DataUtil.OnHandleShowRewardWithShowType(i, o, 3);
			}
			callback?.Invoke();
		});
	}
}

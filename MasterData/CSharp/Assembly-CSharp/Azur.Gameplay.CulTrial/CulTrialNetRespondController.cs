using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.CulTrial;

public class CulTrialNetRespondController : CulTrialBaseController
{
	public override void OnCreate()
	{
		m_CulTrialMgr.ListenNetMsg(CSProtoIDType.CSProtoCampaignInfoSync, OnSocket_SCProtoCampaignInfoSync);
		m_CulTrialMgr.ListenNetMsg(CSProtoIDType.SCProtoCampaignExtraInfoSync, OnSocket_SCProtoCampaignExtraInfoSync);
		m_CulTrialMgr.ListenNetMsg(CSProtoIDType.CSProtoInstanceInfoSync, OnSocket_SCProtoInstanceInfoSync);
	}

	public override void OnDispose()
	{
		m_CulTrialMgr.CancelNetMsg(CSProtoIDType.CSProtoCampaignInfoSync, OnSocket_SCProtoCampaignInfoSync);
		m_CulTrialMgr.CancelNetMsg(CSProtoIDType.SCProtoCampaignExtraInfoSync, OnSocket_SCProtoCampaignExtraInfoSync);
		m_CulTrialMgr.CancelNetMsg(CSProtoIDType.CSProtoInstanceInfoSync, OnSocket_SCProtoInstanceInfoSync);
	}

	private void OnSocket_SCProtoCampaignInfoSync(int errorCode, object netInfo)
	{
		if (errorCode == 0 && netInfo is CampaignInfo info)
		{
			m_CulTrialMgr.ServerInfoSync(info);
		}
	}

	private void OnSocket_SCProtoCampaignExtraInfoSync(int errorCode, object netInfo)
	{
		if (errorCode == 0 && netInfo is SCProtoCampaignExtraInfo info)
		{
			m_CulTrialMgr.ServerExtraInfoSync(info);
		}
	}

	private void OnSocket_SCProtoInstanceInfoSync(int errorCode, object netInfo)
	{
		if (errorCode == 0 && netInfo is SCInstanceInfoSync sCInstanceInfoSync)
		{
			for (int i = 0; i < sCInstanceInfoSync.infos.Count; i++)
			{
				m_CulTrialMgr.RefreshInstanceInfo(sCInstanceInfoSync.infos.get_Item(i));
			}
		}
	}
}

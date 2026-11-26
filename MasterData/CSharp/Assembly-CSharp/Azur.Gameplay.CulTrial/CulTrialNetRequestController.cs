using Azur.Gameplay.Core.Net;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.CulTrial;

public class CulTrialNetRequestController : CulTrialBaseController
{
	private bool m_IsReqExitCulTrial;

	public bool GetIsReqExitCulTrial => m_IsReqExitCulTrial;

	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
		Reset();
	}

	public void ReqExitCulTrial()
	{
		m_IsReqExitCulTrial = true;
		NetManager.SendMessage(CSProtoIDType.CSProtoCampaignQuit, null, OnReqExitCulTrial);
	}

	private void OnReqExitCulTrial(int errorCode, object msgData)
	{
		m_IsReqExitCulTrial = false;
	}

	public void ReqReEnterCulTrial(uint activityId, uint trialId, uint archiveId = 0u, bool includeArchive = false)
	{
		CSEnterCultTrial cSEnterCultTrial = ProtoFactory.Get<CSEnterCultTrial>();
		cSEnterCultTrial.activityId = activityId;
		cSEnterCultTrial.trialId = trialId;
		if ((archiveId != 0) | includeArchive)
		{
			cSEnterCultTrial.archiveId = archiveId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoReEnterCultTrial, cSEnterCultTrial, (int errorCode, object msgData) =>
		{
		});
	}

	public void Reset()
	{
		m_IsReqExitCulTrial = false;
	}
}

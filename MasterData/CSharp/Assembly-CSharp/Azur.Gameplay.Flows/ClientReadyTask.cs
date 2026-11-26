using Azur.Gameplay.Core.Net;
using Protocal.ProtoID;

namespace Azur.Gameplay.Flows;

public class ClientReadyTask : FlowTask
{
	private static bool s_HasReportedPlayerLoaded;

	public static void ClearReportedPlayerLoaded()
	{
		s_HasReportedPlayerLoaded = false;
	}

	public static bool TryResendPlayerLoaded()
	{
		if (!s_HasReportedPlayerLoaded)
		{
			return false;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoaded);
		return true;
	}

	protected override void OnStart()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoaded);
		s_HasReportedPlayerLoaded = true;
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return 0f;
	}

	public override bool IsTaskComplete()
	{
		return true;
	}

	protected override void ResetTask()
	{
	}
}

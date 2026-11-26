using Azur.Gameplay.Core.Net;
using Protocal.ProtoID;

namespace Azur.Gameplay.Flows;

public class MultiPlayerCityChangeReadyTask : FlowTask
{
	protected override void OnStart()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoaded);
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		return 1f;
	}

	public override bool IsTaskComplete()
	{
		return true;
	}

	protected override void ResetTask()
	{
	}

	protected override void OnEnd()
	{
	}
}

using Azur.Gameplay.Core.Net;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class FreshRandomTaskAction : WorldInteractActionBase
{
	private readonly int m_FunctionId = 30002;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	protected override void OnDestroy()
	{
		FunctionJumpManager.Instance.Close(m_FunctionId);
		base.OnDestroy();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (base.CanTrigger(inRange, data))
		{
			return !FunctionJumpManager.Instance.IsForbid(m_FunctionId);
		}
		return false;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			FunctionJumpManager.Instance.Open(m_FunctionId, (FunctionJumpAction action) =>
			{
				action.OnOpen = ExecuteFreshRandomTask;
			});
		}
	}

	private void ExecuteFreshRandomTask()
	{
		if (uint.TryParse(Data.overrideParam, out var result) && TDTaskRandomgroupTable.HasGroupId((int)result) && !AzurWorld.TaskMgr.IsStochasticTaskAreaTrigged((int)result))
		{
			CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
			cSUint.u32 = result;
			NetManager.SendMessage(CSProtoIDType.CSProtoTaskRandomArea, cSUint, null, isMask: false);
		}
	}
}

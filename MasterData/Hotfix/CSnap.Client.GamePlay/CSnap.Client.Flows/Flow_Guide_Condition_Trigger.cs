using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听触发Trigger", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Condition_Trigger : Flow_Guide_Condition_Base
{
	[Header("触发后取消监听")]
	public bool TriggerCancelListen = true;

	public override string name => "引导监听触发Trigger \nname:" + TargetEventName + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Log("InitMessageListener 检查交互状态 CheckEventName : " + TargetEventName + " ");
		if (MonoSingleton<UIViewManager>.Instance.GetWorld() != null)
		{
			Signals.Get<TriggerClientSignal>().AddListener(ClientTriggerRange);
		}
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Log("ClearMessageListener 检查交互状态 CheckEventName : " + TargetEventName + " ");
		if (MonoSingleton<UIViewManager>.Instance.GetWorld() != null)
		{
			Signals.Get<TriggerClientSignal>().RemoveListener(ClientTriggerRange);
		}
	}

	private void ClientTriggerRange(string uid, bool inTrigger)
	{
		if (TargetEventName.Equals(uid) & inTrigger)
		{
			OnSuccess();
			if (TriggerCancelListen)
			{
				ClearMessageListener();
				MonoSingleton<TriggerClientManager>.Instance.RemoveTrigger(TargetEventName);
			}
		}
	}
}

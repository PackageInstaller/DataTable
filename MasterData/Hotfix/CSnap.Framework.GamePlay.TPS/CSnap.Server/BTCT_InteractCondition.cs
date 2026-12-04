using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("判断是否交互", 0)]
[Category("行为树/状态检测")]
public class BTCT_InteractCondition : BT_ConditionTask
{
	public BBParameter<string> EventName;

	private bool interacted;

	protected override bool OnCheck()
	{
		return interacted;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		Context.AttachedEntityWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint, EInteractHanlingEventNotifyType>(31002u, InteractCallback);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		Context.AttachedEntityWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, uint, EInteractHanlingEventNotifyType>(31002u, InteractCallback);
	}

	private void InteractCallback(uint interactId, uint collectorId, EInteractHanlingEventNotifyType eventType)
	{
		if (eventType != EInteractHanlingEventNotifyType.Succeed)
		{
			return;
		}
		Entity entity = Context.AttachedEntityWorld.GetEntity(interactId);
		if (entity != null)
		{
			InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
			if (component != null && component.EventName == EventName.value)
			{
				interacted = true;
			}
		}
	}
}

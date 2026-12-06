using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

namespace DarkUnitWorld.DzBehaviorTree;

public class DzCameraWaitNpcDialogSelectAction : DzBTActionBase
{
	[Tooltip("对话id")]
	public SharedUInt DialogId = 0u;

	private bool _isWaitForSelectDialog;

	public override void OnAwake()
	{
		base.OnAwake();
		Singleton<MessageSystemEx>.Instance.AddListener(2000032u, SelectNpcDialogEvent);
	}

	public override void OnStart()
	{
		base.OnStart();
		_isWaitForSelectDialog = true;
		LoggerHelper.Info($"等待选择Npc对话{DialogId}");
	}

	public override TaskStatus OnUpdate()
	{
		if (!_isWaitForSelectDialog)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	private void SelectNpcDialogEvent(DNJBEJGCEKM message)
	{
		_isWaitForSelectDialog = false;
		int num = (int)message.PGLIFEADPLM;
		Owner.SetVariableValue("", num);
		LoggerHelper.Info($"已经选择Npc对话{DialogId}：{num}");
	}

	public override void OnEnd()
	{
		base.OnEnd();
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000032u, SelectNpcDialogEvent);
	}
}

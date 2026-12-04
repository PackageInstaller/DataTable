using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导监听怪物死亡", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ListenMonsterDead : Flow_Guide_Condition_Base
{
	[Header("怪物静态配置id")]
	public int monsterId;

	[Header("监听死亡数量")]
	public int count;

	private int currentDeadCount;

	public override string name
	{
		get
		{
			string text = "";
			return string.Format(arg1: (count != 0) ? $"监听死亡数量:{count}" : "监听死亡数量为0 则持续监听，永远不注销", format: "引导监听怪物死亡 \n  怪物id:{0}, {1}", arg0: monsterId) + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideMonsterDeadSignal>().AddListener(CallBack);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideMonsterDeadSignal>().RemoveListener(CallBack);
	}

	private void CallBack(uint monsterEntityId, int monsterConfigId)
	{
		if (monsterId != monsterConfigId)
		{
			return;
		}
		currentDeadCount++;
		if (count <= currentDeadCount)
		{
			if (count > 0)
			{
				Signals.Get<FlowGuideMonsterDeadSignal>().RemoveListener(CallBack);
			}
			OnSuccess();
		}
	}
}

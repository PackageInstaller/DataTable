using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导修改怪物的行动状态", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ChangeAIStauts : Flow_Guide_Action_UIBase
{
	[Header("暂停怪物AI与动作")]
	public bool isShop;

	public override string name
	{
		get
		{
			if (!isShop)
			{
				return "启动怪物AI与状态";
			}
			return "停止怪物AI与状态";
		}
	}

	public override void Invoke()
	{
		Signals.Get<FlowChangeEntityAnimStatusSignal>().Dispatch(isShop);
	}
}

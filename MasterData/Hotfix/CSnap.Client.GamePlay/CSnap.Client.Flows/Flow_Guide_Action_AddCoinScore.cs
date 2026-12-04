using CSnap.Core;
using CustomGamePlay.MessageService;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导添加金币积分", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_AddCoinScore : Flow_Guide_Action_UIBase
{
	[Header("队伍ID， -1为所有队伍都加")]
	public int TeamId = -1;

	[Header("金币积分数量")]
	public int Score = 1;

	[Header("强制指定系数， 大于0时生效")]
	public float ForceParam = -1f;

	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			LogError("[引导]【引导添加金币积分】节点执行失败！！！ world is null！！！");
			return;
		}
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		if (service == null)
		{
			LogError("[引导]【引导添加金币积分】节点执行失败！！！ MessageService is null！！！");
		}
		else
		{
			service.DoBroadCast(3205u, TeamId, Score, ForceParam);
		}
	}
}

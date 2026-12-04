using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("关闭战斗提示BattleTips", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_CloseBattleTip : Flow_Guide_Action_UIBase
{
	[Header("TipConfig表格Id")]
	public int tipId;

	public override string name => $"关闭战斗提示tipId:{tipId}";

	public override void Invoke()
	{
		if (tipId != 0)
		{
			MonoSingleton<UIViewManager>.Instance.CloseBroadCast(tipId);
		}
	}
}

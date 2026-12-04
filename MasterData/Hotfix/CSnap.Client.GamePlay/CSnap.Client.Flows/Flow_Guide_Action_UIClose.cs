using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导关闭UI界面", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_UIClose : Flow_Guide_Action_UIBase
{
	[Header("UI名称")]
	public string UIName;

	[Header("如果界面有多个(比如动态创建的列表)，这个参数用来标记是找到的第几个")]
	public int index = -1;

	public override string name => $"关闭UI界面:{UIName} index:{index}";

	public override void Invoke()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen(UIName);
	}
}

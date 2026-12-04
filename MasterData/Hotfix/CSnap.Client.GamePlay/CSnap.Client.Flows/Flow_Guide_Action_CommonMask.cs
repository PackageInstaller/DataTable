using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导触发锁定UI点击(由引导触发，引导消失时不会跟着消失)", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_CommonMask : Flow_Guide_Action_UIBase
{
	[Header("关闭界面锁定")]
	public bool Unlock;

	public override string name
	{
		get
		{
			if (Unlock)
			{
				return "关闭界面UI点击锁定";
			}
			return "开启界面UI点击锁定";
		}
	}

	public override void Invoke()
	{
		if (Unlock)
		{
			MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.LockUITouch();
		}
	}
}

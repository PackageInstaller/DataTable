using System.Collections.Generic;
using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导检查队列UI所处状态", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UISingleStateCheck : Flow_Guide_Condition_Base
{
	[Header("所有界面必须都满足监听状态，才会通过")]
	public List<string> guideBlockPanelNameList = new List<string>();

	[Header("所有界面必须都满足监听状态，才会通过")]
	public UIFlowState UIFlowState;

	public override string name => $"引导检查队列UI所处状态 当前检查状态：{UIFlowState}";

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		foreach (string guideBlockPanelName in guideBlockPanelNameList)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(guideBlockPanelName))
			{
				if (UIFlowState == UIFlowState.Close)
				{
					Log($"[Flow_Guide_Condition_UISingleStateCheck] 状态:{UIFlowState} 拦截界面:{guideBlockPanelName}");
					ClearMessageListener();
					return;
				}
			}
			else if (UIFlowState == UIFlowState.Open)
			{
				Log($"[Flow_Guide_Condition_UISingleStateCheck] 状态:{UIFlowState} 拦截界面:{guideBlockPanelName}");
				ClearMessageListener();
				return;
			}
		}
		OnSuccess();
	}
}

using System.Collections.Generic;
using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导开启操作介绍", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_OperateInduce : Flow_Guide_Action_UIBase
{
	[Header("标题Id")]
	public int titleId;

	[Header("提示Id")]
	public int tipsId;

	[Header("展示图片列表")]
	public List<int> iconList = new List<int>();

	[Header("(仅观察，改了没意义)监听关闭使用这个界面名称")]
	public string PanelName = "GuideOperationIntroducePanelController";

	public override string name => $"引导开启操作介绍 titleId:{titleId} tipsId:{tipsId} iconListCount:{iconList.Count}\n 监听关闭使用 GuideOperationIntroducePanelController";

	public override void Invoke()
	{
		if (iconList == null || iconList.Count == 0)
		{
			LogError("[Flow_Guide_Action_OperateInduce] 配置有问题，icon列表为空！");
			return;
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideOperationIntroducePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideOperationIntroducePanelController");
		}
		Signals.Get<GuideOperationIntroduceDataSignal>().Dispatch(new GuideOperationIntroduceParameterData
		{
			titleId = (ulong)titleId,
			tipsId = (ulong)tipsId,
			iconList = iconList
		});
	}
}

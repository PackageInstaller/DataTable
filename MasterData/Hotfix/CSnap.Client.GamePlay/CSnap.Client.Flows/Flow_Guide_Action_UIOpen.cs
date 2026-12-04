using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导打开UI界面", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_UIOpen : Flow_Guide_Action_UIBase
{
	[Header("UI名称")]
	public string UIName;

	[Header("父界面名称")]
	public string ParentUIName;

	[Header("如果界面有多个(比如动态创建的列表)，这个参数用来标记是找到的第几个")]
	public int index = -1;

	[Header("界面Int参数")]
	public int paramIndex = -1;

	public override string name
	{
		get
		{
			if (UIName == null)
			{
				return "打开UI界面:<color=#ff7272>界面ID没填</color>";
			}
			return $"打开UI界面:<color=green>{UIName}</color> id:{index}";
		}
	}

	public override void Invoke()
	{
		if (string.IsNullOrEmpty(ParentUIName))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(UIName, ParentUIName);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(UIName);
		}
		if (paramIndex != -1)
		{
			if (UIName.Equals("GuidePanelController"))
			{
				Signals.Get<InfoHintGuideSignal>().Dispatch(paramIndex);
			}
			else
			{
				Signals.Get<GuideNormalParamSignal>().Dispatch(paramIndex);
			}
		}
	}
}

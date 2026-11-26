using System;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("乌咪拍照 入口交互判定", 0)]
[Category("世界/玩法")]
[Description("检测当前能否打开乌咪拍照UI，用于玩法入口交互判定")]
public class PlayableWumiUICheck : WorldFlowNode
{
	private FlowOutput m_PassOut;

	private FlowOutput m_FailOut;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_PassOut = AddFlowOutput("通过");
		m_FailOut = AddFlowOutput("不通过");
	}

	private void OnFlowInput(Flow flow)
	{
		if (CheckUICanOpen("pagePhotographPlayable"))
		{
			m_PassOut?.Call(flow);
		}
		else
		{
			m_FailOut?.Call(flow);
		}
	}

	private static bool CheckUICanOpen(string uiName)
	{
		PagePhotographPlayableOption pagePhotographPlayableOption = ClassManager.Get<PagePhotographPlayableOption>();
		pagePhotographPlayableOption.OnReset();
		UIOpenData uIOpenData = new UIOpenData
		{
			config = UIManager.GetPageConfig(uiName, pagePhotographPlayableOption),
			options = pagePhotographPlayableOption,
			callback = null
		};
		Type csType = uIOpenData.config.csType;
		if (!typeof(ICheckable).IsAssignableFrom(csType))
		{
			return true;
		}
		Page obj = Activator.CreateInstance(csType) as Page;
		ICheckable checkable = obj as ICheckable;
		obj.config = uIOpenData.config;
		return checkable.Check(uIOpenData.options);
	}
}

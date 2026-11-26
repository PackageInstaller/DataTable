using System;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("检测能否打开拍照", 0)]
[Category("世界/玩法")]
[Description("检测当前能否打开拍照UI")]
public class PlayableCheckCanPhoto : WorldFlowNode
{
	private FlowOutput m_CanPhoto;

	private FlowOutput m_CannotPhoto;

	protected override void RegisterPorts()
	{
		m_CanPhoto = AddFlowOutput("能拍照");
		m_CannotPhoto = AddFlowOutput("不能拍照");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow f)
	{
		if (CheckUICanOpen("pagePhotographPoint"))
		{
			m_CanPhoto.Call(f);
		}
		else
		{
			m_CannotPhoto.Call(f);
		}
	}

	private bool CheckUICanOpen(string uiName)
	{
		PagePhotographPointOption pagePhotographPointOption = ClassManager.Get<PagePhotographPointOption>();
		pagePhotographPointOption.OnReset();
		UIOpenData uIOpenData = new UIOpenData
		{
			config = UIManager.GetPageConfig(uiName, pagePhotographPointOption),
			options = pagePhotographPointOption,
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

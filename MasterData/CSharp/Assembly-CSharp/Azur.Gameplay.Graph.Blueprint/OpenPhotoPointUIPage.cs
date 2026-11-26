using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("打开拍照点界面", 0)]
[Category("世界/玩法")]
[Description("传入虚拟相机列表")]
public class OpenPhotoPointUIPage : WorldFlowNode
{
	private ValueInput<List<int>> m_PlayableIndexs;

	private FlowOutput m_FailOut;

	private FlowOutput m_SuccessOut;

	private Flow m_Flow;

	private bool m_IsStop = true;

	protected override void RegisterPorts()
	{
		m_FailOut = AddFlowOutput("FailOut");
		m_SuccessOut = AddFlowOutput("SuccessOut");
		m_PlayableIndexs = AddValueInput<List<int>>("PlayableIds");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow f)
	{
		m_IsStop = false;
		m_Flow = f;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			int id = playableUnit.id;
			List<int> value = m_PlayableIndexs.value;
			PagePhotographPointOption pagePhotographPointOption = ClassManager.Get<PagePhotographPointOption>();
			pagePhotographPointOption.OnReset();
			pagePhotographPointOption.playableId = id;
			pagePhotographPointOption.indexIds.AddRange(value);
			pagePhotographPointOption.photoCallback = OnPhotoCall;
			if (CheckUICanOpen("pagePhotographPoint", pagePhotographPointOption))
			{
				UIManager.Open("pagePhotographPoint", pagePhotographPointOption);
				return;
			}
			OnPhotoCall(bl: false);
			m_IsStop = true;
		}
	}

	private void OnPhotoCall(bool bl)
	{
		if (!m_IsStop)
		{
			if (bl)
			{
				m_SuccessOut.Call(m_Flow);
			}
			else
			{
				m_FailOut.Call(m_Flow);
			}
		}
	}

	protected override void OnStop()
	{
		UIManager.Close("pagePhotoPreview");
		UIManager.Close("pagePhotographPoint");
		m_IsStop = true;
	}

	private bool CheckUICanOpen(string uiName, UIOptions opData)
	{
		UIOpenData uIOpenData = new UIOpenData
		{
			config = UIManager.GetPageConfig(uiName, opData),
			options = opData,
			callback = null
		};
		bool result = true;
		Type csType = uIOpenData.config.csType;
		if (typeof(ICheckable).IsAssignableFrom(csType))
		{
			Page obj = Activator.CreateInstance(csType) as Page;
			ICheckable checkable = obj as ICheckable;
			obj.config = uIOpenData.config;
			result = checkable.Check(uIOpenData.options);
		}
		return result;
	}
}

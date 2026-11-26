using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("销毁随机事件", 0)]
[Category("世界/随机事件")]
[Description("整个玩法结束的时候，做全部的销毁")]
public class DestroyRandomEvt : WorldFlowNode
{
	private ValueInput<bool> m_PreserveCreatedEntity;

	[Name("随机事件id", 0)]
	[BlackboardOnly]
	public BBParameter<int> evtId;

	protected override void RegisterPorts()
	{
		m_PreserveCreatedEntity = AddValueInput<bool>("保留已创建对象").SetDefaultAndSerializedValue(v: false);
		AddFlowInput(" ", OnInput);
	}

	private void OnInput(Flow f)
	{
		int num = ((evtId != null) ? evtId.value : (-1));
		RandomEventLog.Print($"DestroyRandomEvt [{num}]");
		if (num > 0)
		{
			if (m_PreserveCreatedEntity.value)
			{
				AzurWorld.RandomEvtMgr.DestoryEvtPreserveEntity(num);
			}
			else
			{
				AzurWorld.RandomEvtMgr.DestoryEvt(num);
			}
		}
	}
}

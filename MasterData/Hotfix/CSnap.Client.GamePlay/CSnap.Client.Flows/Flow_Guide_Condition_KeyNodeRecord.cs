#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using FlowCanvas;
using Main.Client;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导记录关键点", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_KeyNodeRecord : Flow_Guide_Condition_Base
{
	[Header("是否存储该节点到服务端")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_1, "是否存储该节点到服务端")]
	public bool recordServer = true;

	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_2, "发送引导结束到GuideManager")]
	public bool _sendGuideComplete => sendGuideComplete;

	public override string name => "引导记录关键点" + GetJumpPoint();

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("INPUT", DoAction, "In");
		mOutput = AddFlowOutput("触发", "Out");
	}

	public void DoAction(Flow f)
	{
		if (GuideGroupId > 0)
		{
			if (sendGuideComplete)
			{
				CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = false;
				Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: false);
			}
			if (recordServer)
			{
				int arg = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
				Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(GuideGroupId, arg);
			}
			CSnapLogInstance.Publish($"[引导]【引导记录关键点】 record:{GuideGroupId} recordServer:{recordServer} sendGuideComplete:{sendGuideComplete}");
		}
		else
		{
			CSnapLogInstance.Publish($"[引导]【引导记录关键点】 关键点记录组id为0! record:{GuideGroupId} recordServer:{recordServer} sendGuideComplete:{sendGuideComplete}");
			CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = false;
		}
		OnSuccess();
	}
}

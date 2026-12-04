using CSnap.Core;
using CSnap.Gameplay;
using FlowCanvas;
using Main.Client;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导客户端检查界面是否已经开启", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_CheckUIOpen : Flow_Guide_Condition_Base
{
	public struct FlowCheckCondition
	{
		public int conditionId;

		public int[] conditionParam;
	}

	[Header("检查失败是否直接完成该任务")]
	public bool completeCurrentGuide = true;

	[Header("检查失败是否存储该节点到服务端")]
	public bool recordServer = true;

	[Header("检查已开启的界面")]
	[GuideNodeField(E_GuideNodeFieldType.STRING_PARAM_1, "检查已开启的界面")]
	public string alreadyOpenWindowName;

	protected FlowOutput mFailure;

	private string str = "";

	public override string name
	{
		get
		{
			str = "";
			if (!string.IsNullOrEmpty(alreadyOpenWindowName))
			{
				str = str + "条件界面：" + alreadyOpenWindowName;
			}
			else
			{
				str = "无条件，建议删除本节点";
			}
			if (completeCurrentGuide)
			{
				str += "\n 该条件失败的情况下会直接完成配置引导组\n并且不执行Success";
			}
			return "引导客户端条件检查 \n" + str + GetJumpPoint();
		}
	}

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("输入", PointerIn, "In");
		mUnRegister = AddFlowInput("取消注册", UnRegister, "UnRegister");
		mOutput = AddFlowOutput("成功触发", "Out");
		mFailure = AddFlowOutput("失败触发", "Failure");
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Log("[引导][GuideFlowLog][条件检查Log]【条件检查】");
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(alreadyOpenWindowName))
		{
			OnSuccess();
			return;
		}
		if (completeCurrentGuide)
		{
			CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = false;
			Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: false);
			if (recordServer)
			{
				int arg = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
				Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(GuideGroupId, arg);
			}
		}
		OnFailure();
	}

	protected virtual void OnFailure()
	{
		int mapId = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide(mapId, GuideGroupId, GuideStepId);
		mFailure?.Call(default);
		ClearMessageListener();
	}
}

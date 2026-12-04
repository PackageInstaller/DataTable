using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using FlowCanvas;
using Main.Client;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导客户端条件检查", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_CheckCondition : Flow_Guide_Condition_Base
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

	[Header("检查的条件")]
	public List<FlowCheckCondition> conditionList = new List<FlowCheckCondition>();

	protected FlowOutput mFailure;

	private string str = "";

	[GuideNodeField(E_GuideNodeFieldType.STRING_PARAM_1, "检查的条件，格式为【条件1,参数1-1,参数1-2...|条件2,参数2-1...】")]
	public string conditionSerialized
	{
		get
		{
			List<string> list = new List<string>();
			List<int> list2 = new List<int>();
			foreach (FlowCheckCondition condition in conditionList)
			{
				list2.Clear();
				list2.Add(condition.conditionId);
				if (condition.conditionParam != null)
				{
					list2.AddRange(condition.conditionParam);
				}
				list.Add(string.Join(",", list2));
			}
			return string.Join("|", list);
		}
	}

	public override string name
	{
		get
		{
			str = "";
			if (conditionList.Count > 0)
			{
				foreach (FlowCheckCondition condition in conditionList)
				{
					string text = "";
					if (condition.conditionParam != null)
					{
						int[] conditionParam = condition.conditionParam;
						foreach (int num in conditionParam)
						{
							text = text + num + ";";
						}
					}
					else
					{
						text = "空";
					}
					str += $"条件：{condition.conditionId} 条件参数：{text}";
				}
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
		int count = conditionList.Count;
		int[] array = new int[count];
		int[][] array2 = new int[count][];
		for (int i = 0; i < conditionList.Count; i++)
		{
			array[i] = conditionList.get_Item(i).conditionId;
			array2[i] = conditionList.get_Item(i).conditionParam;
		}
		Signals.Get<CheckConditionSignal>().Dispatch(array, array2, CallBack);
	}

	private void CallBack(bool flag)
	{
		if (flag)
		{
			Log("[引导][GuideFlowLog][条件检查Log]【条件检查失败】 该节点直接完成下一步");
			OnSuccess();
			return;
		}
		Log($"[引导][GuideFlowLog][条件检查Log]【条件检查失败】 完成跳过该节点：{completeCurrentGuide}");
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

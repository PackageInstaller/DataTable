using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using FlowCanvas;
using Main.Client;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("引导纯监听基类", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_Base : EventNode_Custom
{
	[ParadoxNotion.Design.Header("被动激活时对应引导事件名称，一般用于业务触发引导链监听")]
	public string TargetEventName;

	[ParadoxNotion.Design.Header("对引导的一个描述，如果后续要导出统一内容查看的话，方便记录(可不写)")]
	public string Desc;

	[ParadoxNotion.Design.Header("所属引导组Id")]
	[GuideNodeField(E_GuideNodeFieldType.GUIDE_GROUP_ID, "所属引导组Id")]
	public int GuideGroupId;

	[ParadoxNotion.Design.Header("所属引导步骤Id")]
	[GuideNodeField(E_GuideNodeFieldType.GUIDE_STEP_ID, "所属引导步骤Id，仅提示用")]
	public int GuideStepId;

	[ParadoxNotion.Design.Header("跳转引导组Id")]
	public int jumpGuideGroupId;

	[ParadoxNotion.Design.Header("跳转引导步骤Id")]
	public int jumpGuideStepId;

	[ParadoxNotion.Design.Header("发送引导结束到GuideManager")]
	public bool sendGuideComplete;

	[ParadoxNotion.Design.Header("重新检测自主触发的引导")]
	public bool reCheckGuide;

	protected FlowInput mInput;

	protected FlowInput mUnRegister;

	protected FlowOutput mOutput;

	protected Flow mInputFlow;

	protected int mCurInvokeNum;

	protected bool mListening;

	[ParadoxNotion.Design.Header("是否打印输出(只在编辑器模式下)")]
	public bool PrintLog;

	public override string name => "引导纯用于监听跳转" + GetJumpPoint();

	public string GetJumpPoint()
	{
		string text = "";
		if (GuideGroupId > 0 && GuideStepId > 0)
		{
			text += $"\n<color=orange>所属引导组:{GuideGroupId},步骤:{GuideStepId}</color>";
		}
		if (jumpGuideGroupId > 0 && jumpGuideStepId > 0)
		{
			text += $"\n<color=yellow>完成强制跳转引导组:{jumpGuideGroupId},步骤:{jumpGuideStepId}</color>";
		}
		if (GuideGroupId > 0 && GuideStepId > 0 && jumpGuideGroupId > 0 && jumpGuideStepId > 0 && GuideGroupId == jumpGuideGroupId && GuideStepId == jumpGuideStepId)
		{
			text += "<color=red>警告！步骤完成强行跳转自己，会导致死循环</color>";
		}
		return text;
	}

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("输入", PointerIn, "In");
		mUnRegister = AddFlowInput("取消注册", UnRegister, "UnRegister");
		mOutput = AddFlowOutput("触发", "Out");
	}

	protected void PointerIn(Flow f)
	{
		if (!GuideManager.FlowLegal)
		{
			Debug.Log("[Flow_Guide_Condition_Base] Flow is illegal!");
			return;
		}
		mInputFlow = f;
		mCurInvokeNum = 0;
		bInvokeState = false;
		if (!mListening && (GuideGroupId <= 0 || GuideStepId != 1 || !CSnap.Core.MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(GuideGroupId)))
		{
			InitMessageListener();
		}
	}

	protected void UnRegister(Flow f)
	{
		if (mListening)
		{
			ClearMessageListener();
		}
	}

	protected virtual void InitMessageListener()
	{
		if (!GuideManager.FlowLegal)
		{
			Debug.Log("[Flow_Guide_Condition_Base] Flow is illegal!");
			return;
		}
		CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = true;
		if (GuideGroupId > 0)
		{
			CSnap.Core.MonoSingleton<GuideManager>.Instance.SetCurrentGuideStep(GuideGroupId, GuideStepId);
		}
		Signals.Get<FlowGuideJumpCurrentGuideStep>().AddListener(JumpCurrentStep);
		mListening = true;
	}

	protected virtual void ClearMessageListener()
	{
		Signals.Get<FlowGuideJumpCurrentGuideStep>().RemoveListener(JumpCurrentStep);
		mListening = false;
	}

	private void JumpCurrentStep()
	{
		if (CSnap.Core.MonoSingleton<GuideManager>.Instance.GuideGroupId == GuideGroupId)
		{
			JumpRecord();
		}
	}

	private void JumpRecord()
	{
		if (GuideGroupId > 0)
		{
			CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = false;
			Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: false);
			int arg = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
			Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(GuideGroupId, arg);
		}
		else
		{
			OnSuccess();
		}
	}

	protected virtual void OnSuccess()
	{
		if (!GuideManager.FlowLegal)
		{
			Debug.Log("[Flow_Guide_Condition_Base] Flow is illegal!");
		}
		else if (CheckInvokeNum())
		{
			int mapId = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide(mapId, GuideGroupId, GuideStepId);
			mOutput?.Call(default);
			if (sendGuideComplete && GuideGroupId > 0)
			{
				Log($"[GuideBase] GuideBase Allow SendMsgToGuideManager guideId:{GuideGroupId} stepId:{GuideStepId}");
				CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = false;
				Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: true);
			}
			if (reCheckGuide)
			{
				Log($"[GuideBase] GuideBase ReCheck All Guide in lobbyMain guideId:{GuideGroupId} stepId:{GuideStepId}");
				Signals.Get<FlowGuideRecheckSignal>().Dispatch();
			}
			JumpToOther();
		}
	}

	protected virtual void JumpToOther()
	{
		if (jumpGuideGroupId > 0 && jumpGuideStepId > 0)
		{
			Signals.Get<FlowGuideGroupStepJump>().Dispatch(jumpGuideGroupId, jumpGuideStepId);
		}
	}

	private bool CheckInvokeNum()
	{
		if (bInvokeState)
		{
			return false;
		}
		mCurInvokeNum++;
		if (InvokeNum > 0 && mCurInvokeNum >= InvokeNum)
		{
			bInvokeState = true;
		}
		if (bInvokeState)
		{
			ClearMessageListener();
		}
		return true;
	}

	protected void GlobalListener(List<int> completeData)
	{
		Log($"[GuideBase] GlobalListener {GuideGroupId}|{GuideStepId}|{GetType()}");
		if (GuideGroupId > 0 && GuideStepId > 0)
		{
			Signals.Get<FlowGuideGroupStepJump>().AddListener(JumpActive);
			Signals.Get<FlowGuideGroupStepJumpForce>().AddListener(JumpActiveForce);
			if (CSnap.Core.MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(GuideGroupId))
			{
				Log($"[GuideBase] guide global {GuideGroupId} {GuideStepId} is finish. return");
				return;
			}
		}
		if (NodeType == EFlowEventNodeType.Global && GuideGroupId > 0 && GuideStepId == 1 && !CSnap.Core.MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(GuideGroupId))
		{
			InitMessageListener();
		}
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		GlobalListener(null);
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		if (GuideGroupId > 0 && GuideStepId > 0)
		{
			Signals.Get<FlowGuideGroupStepJump>().RemoveListener(JumpActive);
			Signals.Get<FlowGuideGroupStepJumpForce>().RemoveListener(JumpActiveForce);
		}
		ClearMessageListener();
	}

	private void JumpActive(int jumpGroupId, int jumpStepId)
	{
		if (GuideGroupId > 0 && GuideStepId > 0 && GuideGroupId.Equals(jumpGroupId) && GuideStepId.Equals(jumpStepId))
		{
			if (CSnap.Core.MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(GuideGroupId) && jumpStepId == 1)
			{
				LogError($"[GuideBase] GuideGroupId:{GuideGroupId}已经完成了，但是还被启动了！");
			}
			else
			{
				InitMessageListener();
			}
		}
	}

	private void JumpActiveForce(int jumpGroupId, int jumpStepId)
	{
		Log($"[GuideBase] GuideGroupId:{GuideGroupId} force Jump！");
		if (GuideGroupId > 0 && GuideStepId > 0 && GuideGroupId.Equals(jumpGroupId) && GuideStepId.Equals(jumpStepId))
		{
			InitMessageListener();
		}
	}

	protected void Log(string _str)
	{
		_ = PrintLog;
	}

	protected void LogError(string _str)
	{
	}
}

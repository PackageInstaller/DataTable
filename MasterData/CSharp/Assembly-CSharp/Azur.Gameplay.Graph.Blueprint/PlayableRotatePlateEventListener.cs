using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 监听事件", 0)]
[Category("世界/玩法")]
[Description("监听外部指令, 执行相应后续操作")]
public class PlayableRotatePlateEventListener : WorldEventNode
{
	private FlowOutput m_OutRotate;

	private FlowOutput m_OutReset;

	private FlowOutput m_OutFlow;

	private FlowOutput m_OutQuit;

	private int m_CachedPickableLayer;

	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	[Name("旋转方向", 0)]
	public BBParameter<int> rotateDir;

	[Name("旋转对象", 0)]
	public BBParameter<int> rotateTarget;

	[Name("旋转轴", 0)]
	public BBParameter<int> rotateAxis;

	private void AddListener()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateRotate, OnRotateListener);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateReset, OnResetListener);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateFlow, OnFlowListener);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateQuit, OnQuitListener);
		ScreenTouch.On_Click -= OnObjClicked;
		ScreenTouch.On_Click += OnObjClicked;
		m_CachedPickableLayer = ScreenTouch.Get3DPickableLayer();
		ScreenTouch.Set3DPickableLayer(131071);
	}

	private void RemoveListener()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateRotate, OnRotateListener);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateReset, OnResetListener);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateFlow, OnFlowListener);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateQuit, OnQuitListener);
		ScreenTouch.On_Click -= OnObjClicked;
		ScreenTouch.Set3DPickableLayer(m_CachedPickableLayer);
	}

	protected override void OnStop()
	{
		RemoveListener();
	}

	protected override void RegisterPorts()
	{
		m_OutRotate = AddFlowOutput("Rotate");
		m_OutReset = AddFlowOutput("Reset");
		m_OutFlow = AddFlowOutput("Flow");
		m_OutQuit = AddFlowOutput("Quit");
		AddFlowInput("Add", (Flow f) =>
		{
			AddListener();
		});
		AddFlowInput("Remove", (Flow f) =>
		{
			rotatePlateData.value.isFlowing = false;
			RemoveListener();
		});
	}

	private void OnRotateListener(EWorldEvent id, VarList args)
	{
		int curCircle = rotatePlateData.value.curCircle;
		rotateTarget.value = curCircle;
		int num = args.GetInt(0);
		rotateDir.value = num;
		num *= rotateAxis.value;
		rotatePlateData.value.OnRotate(curCircle, num == 1);
		m_OutRotate.Call(default);
	}

	private void OnResetListener(EWorldEvent id, VarList args)
	{
		m_OutReset.Call(default);
	}

	private void OnFlowListener(EWorldEvent id, VarList args)
	{
		m_OutFlow.Call(default);
	}

	private void OnQuitListener(EWorldEvent id, VarList args)
	{
		m_OutQuit.Call(default);
	}

	private void OnObjClicked(Gesture gesture)
	{
		GameObject go = gesture.go;
		if (go != null && go.transform != null && go.transform.parent != null && go.transform.parent.parent != null)
		{
			if (go.transform.parent.parent.name == "in")
			{
				rotatePlateData.value.SelectCircle(ERotatePlateCircle.Innie);
			}
			if (go.transform.parent.parent.name == "mid")
			{
				rotatePlateData.value.SelectCircle(ERotatePlateCircle.Mid);
			}
			if (go.transform.parent.parent.name == "out")
			{
				rotatePlateData.value.SelectCircle(ERotatePlateCircle.Outie);
			}
		}
	}
}

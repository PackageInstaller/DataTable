using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.JadeRestoration;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("修复玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("修复玩法主要模块 用以初始化和提供玩法中事件回调")]
public class PlayableJadeRestoreNode : BasePlayableFlowNode
{
	[Name("玩法镜头配置id", 0)]
	public BBParameter<int> cameraConfigId;

	[Name("切入镜头过渡时间", 0)]
	public BBParameter<float> cutInBlendTime;

	[Name("切出镜头过渡时间", 0)]
	public BBParameter<float> cutOutBlendTime;

	[Name("镜头过渡类型", 0)]
	public WorldCameraConst.EBlendStyle cameraBlendStyle;

	[Name("物件旋转音效", 0)]
	public BBParameter<string> sfxRotating;

	[Name("零件选中音效", 0)]
	public BBParameter<string> sfxPickPiece;

	[Name("修复正确音效", 0)]
	public BBParameter<string> sfxRestoreCorrect;

	[Name("修复错误音效", 0)]
	public BBParameter<string> sfxRestoreMiss;

	[Name("进入正确位置音效", 0)]
	public BBParameter<string> sfxRestoreValid;

	[Name("玩法完成音效", 0)]
	public BBParameter<string> sfxSuccess;

	private ValueInput<bool> m_IsFinishedBeforeStart;

	private FlowOutput m_OnModuleStop;

	private FlowOutput m_OnModuleFinish;

	private FlowOutput m_OnModuleFinishedBeforeStart;

	private JadeRestore m_JadeRestore;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		m_OnModuleStop = AddFlowOutput("停止玩法时");
		m_OnModuleFinish = AddFlowOutput("修复完成时");
		m_OnModuleFinishedBeforeStart = AddFlowOutput("初始就完成时");
		m_IsFinishedBeforeStart = AddValueInput<bool>("是否初始就完成");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("PlayableJadeRestoreNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("PlayableJadeRestoreNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_JadeRestore = component.AddPlayableModule<JadeRestore>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_JadeRestore = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_IsFinishedBeforeStart.value)
		{
			m_OnModuleFinishedBeforeStart.Call(default);
			return;
		}
		JadeRestore jadeRestore = m_JadeRestore;
		if (jadeRestore != null && jadeRestore.curState == EJadeRestoreState.None)
		{
			JadeRestoreCfgData initData = new JadeRestoreCfgData
			{
				cameraConfigId = (cameraConfigId?.value ?? 0),
				cutInBlendTime = (cutInBlendTime?.value ?? 0f),
				cutOutBlendTime = (cutOutBlendTime?.value ?? 0f),
				cameraBlendStyle = cameraBlendStyle,
				sfxRotating = sfxRotating?.value,
				sfxPickPiece = sfxPickPiece?.value,
				sfxRestoreCorrect = sfxRestoreCorrect?.value,
				sfxRestoreMiss = sfxRestoreMiss?.value,
				sfxRestoreValid = sfxRestoreValid?.value,
				sfxSuccess = sfxSuccess?.value,
				onStop = OnModuleStop,
				onFinish = OnModuleFinish
			};
			m_JadeRestore.Init(initData);
		}
	}

	private void OnStartInput(Flow flow)
	{
		JadeRestore jadeRestore = m_JadeRestore;
		if (jadeRestore != null && jadeRestore.curState == EJadeRestoreState.Idle)
		{
			m_JadeRestore.Start();
		}
	}

	private void OnModuleStop()
	{
		m_OnModuleStop.Call(default);
	}

	private void OnModuleFinish()
	{
		m_OnModuleFinish.Call(default);
	}
}

using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.RotatePlate;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("星沙刻痕玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("星沙刻痕(龙人转盘) 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class PlayableRotatePlateNode : BasePlayableFlowNode
{
	[Name("外圈配置字符串", 0)]
	public BBParameter<string> outCircleCfgStr;

	[Name("中圈配置字符串", 0)]
	public BBParameter<string> midCircleCfgStr;

	[Name("内圈配置字符串", 0)]
	public BBParameter<string> inCircleCfgStr;

	[Name("圈砖块数量", 0)]
	public BBParameter<int> circlePosCount;

	[Name("每次转动转几块砖对应角度", 0)]
	public BBParameter<int> posChangePerRotate;

	[Name("开始砖块位置", 0)]
	[Tooltip("顺时针,十二点钟开始数1~圈砖块数量")]
	public BBParameter<int> startPos;

	[Name("结束砖块位置", 0)]
	[Tooltip("顺时针,十二点钟开始数1~圈砖块数量")]
	public BBParameter<int> finishPos;

	[Name("转动角速度(角度制)", 0)]
	public BBParameter<float> rotateSpeed;

	[Name("玩法镜头配置id", 0)]
	public BBParameter<int> cameraConfigId;

	[Name("切入镜头过渡时间", 0)]
	public BBParameter<float> cutInBlendTime;

	[Name("切出镜头过渡时间", 0)]
	public BBParameter<float> cutOutBlendTime;

	[Name("镜头过渡类型", 0)]
	public WorldCameraConst.EBlendStyle cameraBlendStyle;

	[Name("开门距离", 0)]
	public BBParameter<float> openDoorDistance;

	[Name("开门时间", 0)]
	public BBParameter<float> openDoorTime;

	[Name("流动速度", 0)]
	public BBParameter<float> flowSpeed;

	[Name("开始流动音效", 0)]
	public BBParameter<string> sfxFlowStart;

	[Name("停止流动音效", 0)]
	public BBParameter<string> sfxFlowStop;

	[Name("转动音效", 0)]
	public BBParameter<string> sfxRotate;

	[Name("中心特殊音效", 0)]
	public BBParameter<string> sfxCenterSpecial;

	private FlowOutput m_OnModuleStop;

	private FlowOutput m_OnModuleSuccess;

	private FlowOutput m_OnModuleFinish;

	private RotatePlate m_RotatePlate;

	private ValueInput<bool> m_IsFinishedBeforeStart;

	private bool m_IsSuccess;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		m_OnModuleStop = AddFlowOutput("停止玩法时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
		m_OnModuleFinish = AddFlowOutput("开门完成时");
		m_IsFinishedBeforeStart = AddValueInput<bool>("是否初始就完成");
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_IsSuccess = false;
		if (Playable == null)
		{
			MJLog.LogError("PlayableRotatePlateNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("PlayableRotatePlateNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_RotatePlate = component.AddPlayableModule<RotatePlate>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_RotatePlate = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_RotatePlate != null && m_RotatePlate.curState == EState.None)
		{
			RotatePlateInitData initData = new RotatePlateInitData
			{
				inCircleCfgStr = inCircleCfgStr?.value,
				midCircleCfgStr = midCircleCfgStr?.value,
				outCircleCfgStr = outCircleCfgStr?.value,
				circlePosCount = (circlePosCount?.value ?? 0),
				posChangePerRotate = (posChangePerRotate?.value ?? 0),
				startPos = (startPos?.value ?? 0),
				finishPos = (finishPos?.value ?? 0),
				rotateSpeedAngle = (rotateSpeed?.value ?? 0f),
				cameraConfigId = (cameraConfigId?.value ?? 0),
				cutInBlendTime = (cutInBlendTime?.value ?? 0f),
				cutOutBlendTime = (cutOutBlendTime?.value ?? 0f),
				openDoorDistance = (openDoorDistance?.value ?? 0f),
				openDoorTime = (openDoorTime?.value ?? 0f),
				isFinishedBeforeStart = (m_IsFinishedBeforeStart?.value ?? false),
				flowSpeed = (flowSpeed?.value ?? 0f),
				cameraBlendStyle = cameraBlendStyle,
				sfxFlowStart = sfxFlowStart?.value,
				sfxFlowStop = sfxFlowStop?.value,
				sfxRotate = sfxRotate?.value,
				sfxCenterSpecial = sfxCenterSpecial?.value,
				onSuccess = OnModuleSuccess,
				onStop = OnModuleStop,
				onFinish = OnModuleFinish
			};
			m_RotatePlate.Init(initData);
		}
	}

	private void OnStartInput(Flow flow)
	{
		if (m_RotatePlate != null && m_RotatePlate.curState == EState.Idle)
		{
			m_RotatePlate.Start();
		}
	}

	private void OnModuleSuccess()
	{
		m_IsSuccess = true;
		m_OnModuleSuccess.Call(default);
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

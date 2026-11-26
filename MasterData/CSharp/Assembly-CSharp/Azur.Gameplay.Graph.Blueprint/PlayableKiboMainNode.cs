using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.KiboTransform;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("007979")]
[Name("菜鸡变身玩法 主模块V2", 0)]
[Category("世界/玩法")]
[Description("菜鸡变身(Kibo)玩法主模块V2 将变身/镜头/计时/胜负/收尾逻辑收拢到运行时模块")]
public class PlayableKiboMainNode : BasePlayableFlowNode
{
	[Name("变身对象(怪物ID)", 0)]
	public BBParameter<int> monsterId;

	[Name("计时模式", 0)]
	public EPlayTimerMode timerMode = EPlayTimerMode.Timer_CountDown;

	[Name("挑战时间(秒)", 0)]
	public BBParameter<int> challengeTime;

	[Name("警戒时间(秒)", 0)]
	public BBParameter<int> warningTime;

	[Name("最大目标数", 0)]
	public BBParameter<int> maxGoals;

	[Name("挑战目标文字Key", 0)]
	public BBParameter<string> challengeWordsKey;

	[Name("挑战条件字符串", 0)]
	public BBParameter<string> challengeTargetCond;

	[Name("玩法相机类型", 0)]
	public BBParameter<int> cameraType;

	[Name("描边prefab路径", 0)]
	public BBParameter<string> outlinePrefabPath;

	[Name("加速音效Key", 0)]
	public BBParameter<string> sfxSpeedUp;

	[Name("胜利音效Key", 0)]
	public BBParameter<string> sfxWin;

	[Name("显示目标延迟", 0)]
	public BBParameter<float> showTargetUIDelay;

	[Name("是否初始就完成-测试用", 0)]
	public BBParameter<bool> isFinishedBeforeStart;

	[Name("快速重开位置", 0)]
	public BBParameter<Vector3> restartPosition = new BBParameter<Vector3>
	{
		name = string.Empty
	};

	[Name("宝箱阶段值列表", 0)]
	public BBParameter<List<int>> chestCounts;

	[Name("分段奖励模式", 0)]
	public ESegmentRewardsMode segmentRewardsMode;

	private FlowOutput m_OnTransformCompleted;

	private FlowOutput m_OnCameraShow;

	private FlowOutput m_OnModuleStop;

	private FlowOutput m_OnModuleSuccess;

	private FlowOutput m_OnModuleFinish;

	private FlowOutput m_OnSeedHit;

	private FlowOutput m_OnScoreChanged;

	private EntityHandle m_HitSeedEntity;

	private int m_CurrentScore;

	private KiboTransformModule m_Module;

	private ValueInput<string> m_AudioPlayName;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("镜头表演超时", OnCameraShowOverTime);
		AddFlowInput("开始创建种子对象", OnCreateNextCircleGroup);
		AddFlowInput("播放种子对象Timeline", OnSeedShow);
		m_OnTransformCompleted = AddFlowOutput("变身完成");
		m_OnCameraShow = AddFlowOutput("玩法开始镜头");
		m_OnModuleStop = AddFlowOutput("停止玩法时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
		m_OnModuleFinish = AddFlowOutput("结束时");
		m_OnSeedHit = AddFlowOutput("种子被碰撞");
		m_OnScoreChanged = AddFlowOutput("分数变动时");
		AddValueOutput("碰撞种子Entity", () => m_HitSeedEntity);
		AddValueOutput("当前分数", () => m_CurrentScore);
		m_AudioPlayName = AddValueInput<string>("倒计时结束的震动音效");
	}

	protected override void OnStart()
	{
		base.OnStart();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("PlayableKiboMainNode OnStart找不到所属的玩法unit,graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("PlayableKiboMainNode OnStart获取不到PlayableModuleComponent,graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Module = component.AddPlayableModule<KiboTransformModule>();
		}
	}

	protected override void OnStop()
	{
		if (m_Module != null)
		{
			m_Module.UnregisterOnStartEvent(OnModuleTransformCompleted);
		}
		base.OnStop();
		m_Module = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.UnregisterOnStartEvent(OnModuleTransformCompleted);
			m_Module.RegisterOnStartEvent(OnModuleTransformCompleted);
			KiboTransformInitData initData = new KiboTransformInitData
			{
				monsterId = (monsterId?.value ?? 300071),
				timerMode = timerMode,
				challengeTime = (challengeTime?.value ?? 80),
				warningTime = (warningTime?.value ?? 10),
				maxGoals = (maxGoals?.value ?? 6),
				challengeWordsKey = (challengeWordsKey?.value ?? "transform_into_kibo_collection_num"),
				challengeTargetCond = (challengeTargetCond?.value ?? "4002#"),
				cameraType = (cameraType?.value ?? 13),
				outlinePrefabPath = (outlinePrefabPath?.value ?? "Assets/ResourcesAssets/Effect/Common/pre_common_outline_kibo_sp.prefab"),
				sfxSpeedUp = (sfxSpeedUp?.value ?? "Play_Music_GamePlay_TransformKibo_SpeedUp"),
				sfxWin = (sfxWin?.value ?? "Play_Music_GamePlay_TransformKibo_Win"),
				showTargetUIDelay = (showTargetUIDelay?.value ?? 12f),
				isInitCompleted = (isFinishedBeforeStart?.value ?? false),
				getRestartPosition = ((restartPosition != null && !restartPosition.isNone) ? ((Func<Vector3>)(() => restartPosition.value)) : null),
				chestCounts = chestCounts?.value,
				segmentRewardsMode = segmentRewardsMode,
				playAudioName = m_AudioPlayName.value,
				onCameraShow = OnModuleCameraShow,
				onSuccess = OnModuleSuccess,
				onStop = OnModuleStop,
				onFinish = OnModuleFinish,
				onSeedHit = OnModuleSeedHit,
				onScoreChanged = OnModuleScoreChanged
			};
			m_Module.Init(initData, graphTarget);
		}
	}

	private void OnStartInput(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.Start();
		}
	}

	private void OnCameraShowOverTime(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.OnCameraShowOverTime();
		}
	}

	private void OnCreateNextCircleGroup(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.OnCreateNextCircleGroup();
		}
	}

	private void OnSeedShow(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.OnSeedShow();
		}
	}

	private void OnModuleTransformCompleted(IPlayableModule module)
	{
		m_OnTransformCompleted.Call(default);
	}

	private void OnModuleCameraShow()
	{
		m_OnCameraShow.Call(default);
	}

	private void OnModuleSuccess()
	{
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

	private void OnModuleSeedHit(EntityHandle entityHandle)
	{
		m_HitSeedEntity = entityHandle;
		m_OnSeedHit.Call(default);
	}

	private void OnModuleScoreChanged(int score)
	{
		m_CurrentScore = score;
		m_OnScoreChanged.Call(default);
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.CountSheep;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("数浮云 主模块", 0)]
[Category("世界/玩法")]
[Description("数羊玩法")]
public class CountSheepMainNode : BasePlayableFlowNode
{
	[Name("玩法入口Spawner tag", 0)]
	public BBParameter<string> tagEntrance;

	[Name("奇波怪物组tag", 0)]
	public BBParameter<string> waveTagRawStr;

	[Name("目标奇波UnitId列表", 0)]
	public List<BBParameter<int>> targetKiboId = new List<BBParameter<int>>();

	[Name("镜头返回路径点", 0)]
	public BBParameter<int> cameraReturnPoint;

	[Name("波次镜头路径区间({start},{end};...)", 0)]
	public BBParameter<string> wavePathRangesStr;

	[Name("波次自由对话剧情ID(以逗号分隔)", 0)]
	public BBParameter<string> waveStoryIdsStr;

	[Name("返程结算标记间隔(秒)", 0)]
	public BBParameter<float> returnMarkInterval = 0.5f;

	[Name("Kibo点击视觉半径(世界单位)", 0)]
	public BBParameter<float> modelPickWorldRadius = 0.5f;

	[Name("Kibo点击容差(1080p像素)", 0)]
	public BBParameter<float> modelPickToleranceReferencePixels = 32f;

	[Name("错误Kibo重复点击冷却(秒)", 0)]
	public BBParameter<float> wrongKiboClickCooldown = 2f;

	[Name("分数阈值List", 0)]
	public List<BBParameter<int>> rewardThreshold = new List<BBParameter<int>>();

	private CountSheep m_Module;

	private FlowOutput m_InitFlowOut;

	private FlowOutput m_GameStartFlowOut;

	private FlowOutput m_GameStartFailedOut;

	private FlowOutput m_SelectSuccess;

	private FlowOutput m_CurrentWaveFinishFlowOut;

	private FlowOutput m_AllWavesTraversedFlowOut;

	private FlowOutput m_GameWinFlowOut;

	private FlowOutput m_GameFailFlowOut;

	private ValueInput<int> m_CurrentCameraPathPoint;

	private int m_CurrentKiboEntityId;

	private int m_TotalCount => m_Module?.TotalTargetCount ?? 0;

	private int m_CurrentScore => m_Module?.CurrentScore ?? 0;

	private bool m_IsHighestReward => m_Module?.IsHighestReward ?? false;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", OnInitFlowIn);
		AddFlowInput("玩法开始", OnGameStartFlowIn);
		AddFlowInput("镜头通过路径点", OnCameraProceed);
		AddFlowInput("镜头开始运动", OnCameraTravelStart);
		m_InitFlowOut = AddFlowOutput("初始化完成");
		m_GameStartFlowOut = AddFlowOutput("玩法开始时");
		m_GameStartFailedOut = AddFlowOutput("玩法无法开始时");
		m_SelectSuccess = AddFlowOutput("点击奇波正确时");
		m_CurrentWaveFinishFlowOut = AddFlowOutput("当前波次提前完成");
		m_AllWavesTraversedFlowOut = AddFlowOutput("所有波次结束");
		m_GameWinFlowOut = AddFlowOutput("玩法完成");
		m_GameFailFlowOut = AddFlowOutput("玩法失败");
		AddValueOutput("目标总数", () => m_TotalCount);
		AddValueOutput("当前分数", () => m_CurrentScore);
		AddValueOutput("选中的奇波EntityId", () => m_CurrentKiboEntityId);
		AddValueOutput("是否最高奖励", () => m_IsHighestReward);
		m_CurrentCameraPathPoint = AddValueInput<int>("镜头当前通过路径点");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("[CountSheep] 找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("[CountSheep] 获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		m_Module = component.AddPlayableModule<CountSheep>();
		if (m_Module != null)
		{
			CountSheep module = m_Module;
			module.OnKiboSelectSuccess = (Action<int>)Delegate.Combine(module.OnKiboSelectSuccess, new Action<int>(OnSelectSuccess));
			CountSheep module2 = m_Module;
			module2.OnCurrentWaveComplete = (Action)Delegate.Combine(module2.OnCurrentWaveComplete, new Action(OnWaveCompleted));
			CountSheep module3 = m_Module;
			module3.OnGameEndCallback = (Action<bool>)Delegate.Combine(module3.OnGameEndCallback, new Action<bool>(OnGameFinish));
			CountSheep module4 = m_Module;
			module4.OnAllWavesTraversed = (Action)Delegate.Combine(module4.OnAllWavesTraversed, new Action(OnAllWavesTraversed));
			CountSheep module5 = m_Module;
			module5.OnGamePreparedFailed = (Action)Delegate.Combine(module5.OnGamePreparedFailed, new Action(OnGamePrepareFailed));
		}
	}

	protected override void OnStop()
	{
		CountSheep module = m_Module;
		module.OnKiboSelectSuccess = (Action<int>)Delegate.Remove(module.OnKiboSelectSuccess, new Action<int>(OnSelectSuccess));
		CountSheep module2 = m_Module;
		module2.OnCurrentWaveComplete = (Action)Delegate.Remove(module2.OnCurrentWaveComplete, new Action(OnWaveCompleted));
		CountSheep module3 = m_Module;
		module3.OnGameEndCallback = (Action<bool>)Delegate.Remove(module3.OnGameEndCallback, new Action<bool>(OnGameFinish));
		CountSheep module4 = m_Module;
		module4.OnAllWavesTraversed = (Action)Delegate.Remove(module4.OnAllWavesTraversed, new Action(OnAllWavesTraversed));
		CountSheep module5 = m_Module;
		module5.OnGamePreparedFailed = (Action)Delegate.Remove(module5.OnGamePreparedFailed, new Action(OnGamePrepareFailed));
	}

	private void OnInitFlowIn(Flow f)
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		if (!string.IsNullOrEmpty(waveTagRawStr?.value))
		{
			string[] array = waveTagRawStr.value.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
		}
		else
		{
			foreach (PlayableObjectBase newPlayableObject in Playable.NewPlayableObjects)
			{
				if (!string.IsNullOrEmpty(newPlayableObject.tag) && newPlayableObject.tag.Contains("Kibo") && newPlayableObject is PlayableObjectSpawner && !list.Contains(newPlayableObject.tag))
				{
					list.Add(newPlayableObject.tag);
				}
			}
			if (list.Count == 0)
			{
				MJLog.LogError("[CountSheep] 找不到包含Kibo的tag子对象！", ELogModule.Playable);
			}
		}
		WavePathRange[] wavePathRanges = ParseWavePathRanges(wavePathRangesStr?.value, list.Count);
		int[] waveStoryIds = ParseWaveStoryIds(waveStoryIdsStr?.value, list.Count);
		int num = targetKiboId?.Count ?? 0;
		int[] array2 = new int[num];
		for (int j = 0; j < num; j++)
		{
			array2[j] = targetKiboId.get_Item(j)?.value ?? 0;
		}
		int num2 = rewardThreshold?.Count ?? 0;
		int[] array3 = new int[num2];
		for (int k = 0; k < num2; k++)
		{
			array3[k] = rewardThreshold.get_Item(k)?.value ?? 0;
		}
		CountSheepInitData initData = new CountSheepInitData
		{
			tagEntrance = tagEntrance.value,
			waveTags = list.ToArray(),
			targetUnitIds = array2,
			cameraReturnPathPoint = cameraReturnPoint.value,
			wavePathRanges = wavePathRanges,
			waveStoryIds = waveStoryIds,
			returnMarkInterval = returnMarkInterval.value,
			modelPickWorldRadius = modelPickWorldRadius.value,
			modelPickToleranceReferencePixels = modelPickToleranceReferencePixels.value,
			wrongKiboClickCooldown = wrongKiboClickCooldown.value,
			rewardThreshold = array3
		};
		m_Module.Initialize(initData);
		AzurCollectionPool<List<string>, string>.Release(list);
		m_InitFlowOut.Call(f);
	}

	private void OnGameStartFlowIn(Flow f)
	{
		if (!m_Module.GameStart(OnGamePrepared))
		{
			MJLog.LogError("[CountSheep][{0}] game start failed", Playable.id, ELogModule.Playable);
			m_GameStartFailedOut.Call(f);
		}
	}

	private void OnGamePrepared()
	{
		m_CurrentKiboEntityId = 0;
		m_GameStartFlowOut.Call(Flow.New);
	}

	private void OnGamePrepareFailed()
	{
		m_GameStartFailedOut.Call(Flow.New);
	}

	private void OnCameraProceed(Flow f)
	{
		m_Module.CameraProceed(m_CurrentCameraPathPoint.value);
	}

	private void OnCameraTravelStart(Flow f)
	{
		m_Module.StartCameraProgress();
	}

	private void OnSelectSuccess(int kiboEntityId)
	{
		m_CurrentKiboEntityId = kiboEntityId;
		m_SelectSuccess.Call(Flow.New);
	}

	private void OnWaveCompleted()
	{
		m_CurrentWaveFinishFlowOut.Call(Flow.New);
	}

	private void OnAllWavesTraversed()
	{
		m_AllWavesTraversedFlowOut.Call(Flow.New);
	}

	private void OnGameFinish(bool isWin)
	{
		if (isWin)
		{
			m_GameWinFlowOut.Call(Flow.New);
		}
		else
		{
			m_GameFailFlowOut.Call(Flow.New);
		}
	}

	private static WavePathRange[] ParseWavePathRanges(string raw, int waveCount)
	{
		if (!string.IsNullOrEmpty(raw))
		{
			string[] array = raw.Split(';');
			List<WavePathRange> list = new List<WavePathRange>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text = array2[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array3 = text.Split(',');
					if (array3.Length >= 2 && float.TryParse(array3[0].Trim(), out var result) && float.TryParse(array3[1].Trim(), out var result2))
					{
						list.Add(new WavePathRange
						{
							start = result,
							end = result2
						});
					}
				}
			}
			if (list.Count > 0)
			{
				return list.ToArray();
			}
		}
		WavePathRange[] array4 = new WavePathRange[waveCount];
		for (int j = 0; j < waveCount; j++)
		{
			array4[j] = new WavePathRange
			{
				start = j,
				end = j + 1
			};
		}
		return array4;
	}

	private static int[] ParseWaveStoryIds(string raw, int waveCount)
	{
		int[] array = new int[waveCount];
		if (string.IsNullOrEmpty(raw))
		{
			return array;
		}
		string[] array2 = raw.Split(',');
		_ = array2.Length;
		int num = Mathf.Min(array2.Length, waveCount);
		for (int i = 0; i < num; i++)
		{
			if (int.TryParse(array2[i].Trim(), out var result) && result >= 0)
			{
				array[i] = result;
			}
		}
		return array;
	}
}

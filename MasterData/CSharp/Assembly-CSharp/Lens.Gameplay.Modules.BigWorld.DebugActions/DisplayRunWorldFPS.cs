using System.Collections.Generic;
using System.Threading;
using Azur.Core.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;
using UnityEngine.Scripting;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayRunWorldFPS : BattleDebugAction
{
	private ProfilerFPS _pfps;

	private ulong oldIncrementalTimeSliceNanoseconds;

	private bool oldProfilerToolEnable;

	private CancellationTokenSource cts_StartFrameUpdate;

	private float lastBuildTextTime;

	private Utf16ValueStringBuilder sb;

	private EditableTextString editableTextString;

	private string yellowString;

	private Vector3 m_targetPosition;

	private DoMoveHandler m_moveHandler;

	private List<Vector3> m_wayPoints = new List<Vector3>();

	private float m_moveSpeed = 2f;

	private string m_moveAnim = "Walk_2";

	private EWorldMoveSpeedType m_moveSpeedType;

	private float m_dirChangeSlerpTime;

	private float m_angularVelocity;

	private ESteeringTureMode m_TurnMode;

	public DisplayRunWorldFPS()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayRunWorldFPS";
		DisplayName = "跑图FPS";
		ShortCut = KeyCode.R;
		SubShortCut = KeyCode.LeftAlt;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("跑图FPS");
	}

	private void SetActive(bool active)
	{
		if (active)
		{
			if (_pfps == null)
			{
				_pfps = new ProfilerFPS();
			}
			if (GarbageCollector.isIncremental)
			{
				oldIncrementalTimeSliceNanoseconds = GarbageCollector.incrementalTimeSliceNanoseconds;
				GarbageCollector.incrementalTimeSliceNanoseconds = oldIncrementalTimeSliceNanoseconds * 1000;
			}
			NewLogRuntime.SetErrorOnlyMode(enable: true, "跑图FPS");
			oldProfilerToolEnable = ProfilerTool.m_enable;
			ProfilerTool.Open();
			if (cts_StartFrameUpdate == null)
			{
				cts_StartFrameUpdate?.Cancel();
				cts_StartFrameUpdate?.Dispose();
				cts_StartFrameUpdate = new CancellationTokenSource();
				LateUpdate(cts_StartFrameUpdate).Forget();
			}
			PrepareRecord();
		}
		else
		{
			if (_pfps != null)
			{
				_pfps = null;
				sb.Dispose();
			}
			if (GarbageCollector.isIncremental && oldIncrementalTimeSliceNanoseconds != 0)
			{
				GarbageCollector.incrementalTimeSliceNanoseconds = oldIncrementalTimeSliceNanoseconds;
			}
			NewLogRuntime.SetErrorOnlyMode(enable: false, null);
			cts_StartFrameUpdate?.Cancel();
			cts_StartFrameUpdate?.Dispose();
			cts_StartFrameUpdate = null;
			if (!oldProfilerToolEnable)
			{
				ProfilerTool.Close();
			}
			OutputRecord();
		}
	}

	private void PrepareRecord()
	{
	}

	private void OutputRecord()
	{
	}

	private void Update(float dt)
	{
	}

	private async UniTaskVoid LateUpdate(CancellationTokenSource cts)
	{
		CancellationToken token = cts.Token;
		while (!token.IsCancellationRequested)
		{
			if (_pfps != null)
			{
				_pfps.Update();
				BuildText();
			}
			if (Macro.debugCancleEntityList.Count > 0)
			{
				for (int i = 0; i < Macro.debugCancleEntityList.Count; i++)
				{
					Vector3Int vector3Int = Macro.debugCancleEntityList.get_Item(i);
					int id = vector3Int.x;
					int minFrame = vector3Int.y;
					int maxFrame = vector3Int.z;
					if (minFrame == 0 && maxFrame == 0)
					{
						EntityManager.RemoveEntityWithEntityId(id);
						continue;
					}
					UniTask.Void(async () =>
					{
						await UniTask.DelayFrame(Random.Range(minFrame, maxFrame), PlayerLoopTiming.Update, token);
						EntityManager.RemoveEntityWithEntityId(id);
					});
				}
				Macro.debugCancleEntityList.Clear();
			}
			if (Macro.debugCancleMarkList.Count > 0)
			{
				for (int num = 0; num < Macro.debugCancleMarkList.Count; num++)
				{
					Macro.CancleMarkData cancleMarkData = Macro.debugCancleMarkList.get_Item(num);
					Macro.ECacheManager eManager = cancleMarkData.eManager;
					long hash = cancleMarkData.hash;
					int mark = cancleMarkData.mark;
					int minFrame2 = cancleMarkData.minFrame;
					int maxFrame2 = cancleMarkData.maxFrame;
					if (minFrame2 == 0 && maxFrame2 == 0)
					{
						if (eManager == Macro.ECacheManager.ModelManager)
						{
							ModelManager.UnmarkReference(hash, mark);
						}
						continue;
					}
					UniTask.Void(async () =>
					{
						await UniTask.DelayFrame(Random.Range(minFrame2, maxFrame2), PlayerLoopTiming.Update, token);
						if (eManager == Macro.ECacheManager.ModelManager)
						{
							ModelManager.UnmarkReference(hash, mark);
						}
					});
				}
				Macro.debugCancleMarkList.Clear();
			}
			await UniTask.DelayFrame(1, PlayerLoopTiming.LastPostLateUpdate, cts.Token);
		}
	}

	private void BuildText()
	{
		if (_pfps == null)
		{
			return;
		}
		float time = Time.time;
		if (!(time - lastBuildTextTime < 1f))
		{
			sb.Clear();
			if (string.IsNullOrEmpty(yellowString))
			{
				yellowString = ColorUtility.ToHtmlStringRGB(Color.yellow);
			}
			if (!sb.isCreated)
			{
				sb = ZString.CreateStringBuilder();
			}
			sb.AppendFormat("<color=#{0}>", yellowString);
			sb.AppendFormat("当前时间: {0:0}\n", _pfps.deltaTimeAll);
			sb.AppendFormat("帧率: {0}\n", _pfps.lastFPSData.fps);
			sb.AppendFormat("平均帧率: {0}\n", _pfps.fpsAvg);
			sb.AppendFormat("low帧率: {0}\n", _pfps.fpsAvgLow);
			sb.AppendFormat("low帧比: {0:0.0}%\n", (_pfps.fpsAvg != 0f) ? (_pfps.fpsAvgLow / _pfps.fpsAvg * 100f) : 0f);
			sb.AppendFormat("逻辑帧率: {0:0.0}\n", (EntityManager.ControllingEntity != null) ? (1f / EntityManager.ControllingEntity.entity.data.aveUpdateFrameDeltaTime) : 0f);
			sb.AppendFormat("LogicUpdateCtrl频率: {0:0.0}\n", LogicUpdateCtrl.IsCreated ? LogicUpdateCtrl.Instance.LogicUpdateCtrlUpdateFrequency : 0f);
			ManualUpdateHost manualUpdateHost = WorldManager.GetManualUpdateHost();
			sb.AppendFormat("MonoManualUpdate频率: {0:0.0}\n", manualUpdateHost?.UpdateMonoManualUpdateFrequency ?? 0f);
			if (manualUpdateHost != null)
			{
				sb.AppendFormat("ManualUpdate扫描/执行: {0}/{1}\n", manualUpdateHost.LastTargetScanCount, manualUpdateHost.LastManualUpdateExecuteCount);
				sb.AppendFormat("Scheduler Probe/Active/Force/Stale/FullScan: {0}/{1}/{2}/{3}/{4}\n", manualUpdateHost.LastProbeBucketVisitCount, manualUpdateHost.LastActiveVisitCount, manualUpdateHost.LastForceQueueVisitCount, manualUpdateHost.LastSchedulerStaleNodeCount, manualUpdateHost.LastFallbackFullScanCount);
				sb.AppendFormat("CheckDirty探测/Fallback: {0}/{1}\n", manualUpdateHost.LastCheckDirtyProbeCount, manualUpdateHost.LastFallbackCheckDirtyCount);
				sb.AppendFormat("LOD Active/Dormant/HardSleep: {0}/{1}/{2}\n", manualUpdateHost.LastLodActiveTargetCount, manualUpdateHost.LastLodDormantTargetCount, manualUpdateHost.LastLodHardSleepTargetCount);
				sb.AppendFormat("LOD Wake/Sleep/Refresh/Spatial/Anchor: {0}/{1}/{2}/{3}/{4}\n", manualUpdateHost.LastLodWakeCount, manualUpdateHost.LastLodSleepCount, manualUpdateHost.LastLodRefreshCount, manualUpdateHost.LastLodSpatialRefreshCount, manualUpdateHost.LastLodAnchorBucketRefreshCount);
				sb.AppendFormat("LOD刷新耗时: {0:0.000}ms\n", manualUpdateHost.LastLodRefreshCostMs);
				manualUpdateHost.AddLastFallbackDirtyTopTypes(ref sb);
			}
			sb.AppendFormat("PING: {0} MA5: {1}\n", (int)MainHeartPingCache.GetInstance().GetLastPing(), (int)MainHeartPingCache.GetInstance().GetAverageOfLast(5));
			sb.Append("资源加载、实例化耗时数据正在记录中——关闭面板以导出");
			sb.Append("</color>");
			string text = editableTextString.RefreshValue(in sb);
			extraPanelProvider.SetText("");
			extraPanelProvider.SetText(text);
			lastBuildTextTime = time;
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}

	private void OnPathFindSuccess(List<Vector3> path)
	{
		m_wayPoints.Clear();
		m_wayPoints.AddRange(path);
	}

	private void OnPathFindFail()
	{
		m_wayPoints.Clear();
	}

	private void StopMove()
	{
		m_moveHandler?.Kill();
		m_moveHandler = null;
	}

	private void MoveTo(Vector3 position)
	{
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (!Lens.Framework.Core.Singleton<EntityManager>.isInstanced || playerEntity == null || playerEntity.data == null)
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			if (aliveEntity.GetSystem<DoMoveSystem>() == null)
			{
				aliveEntity.AddSystem(ClassManager.Get<DoMoveSystem>());
			}
			m_targetPosition = position;
			NavMeshManager.CalculatePath(aliveEntity.transform.position, m_targetPosition, OnPathFindSuccess, OnPathFindFail, 0f, 1f, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, optimizedPath: false);
			m_moveHandler = aliveEntity.DoMoveToWorldPoint(m_targetPosition);
			m_moveHandler.WithAutoFinish(autoFinish: true);
			m_moveHandler.WithAngularVelocity(m_angularVelocity);
			m_moveHandler.WithDirChangeSlerpTime(m_dirChangeSlerpTime);
			m_moveHandler.SetPipelineParam("steeringTureMode", m_TurnMode);
			if (m_moveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				worldPathMoveBehavior.SetWorldMoveSpeed(m_moveSpeedType, m_moveSpeed);
				worldPathMoveBehavior.NearWaypointThresh = 0.7f;
				worldPathMoveBehavior.FindPathInternalTime = 3000f;
				worldPathMoveBehavior.StuckMaxTime = 5f;
			}
		}
	}
}

#define LOG_PUBLISH
#define LOG_WARNING
using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BattleApplicationState : MonoSingleton<BattleApplicationState>
{
	private uint frameOnPause;

	private float realTimeOnPause = -1f;

	private bool isInBackground;

	public World mAttachWorld;

	public float MaxBackgroundDurationSeconds { get; set; } = 300f;

	public event Action<uint, float> OnReconnectionDataNeeded;

	public event Action<uint, float> OnReconnectionDataTimeOut;

	public void SetWorld(World world)
	{
		mAttachWorld = world;
		frameOnPause = 0u;
		realTimeOnPause = -1f;
		if (mAttachWorld == null)
		{
			Log.Error("[Application][Battle][Network]::Set World is Null");
			return;
		}
		Application.focusChanged += OnApplicationFocusChanged;
		Application.quitting += OnApplicationIsQuitting;
		Log.Publish("[Application][Battle][Network]:Initialized and listening for focus changes.");
	}

	private void OnApplicationFocusChanged(bool hasFocus)
	{
		if (hasFocus)
		{
			Log.Publish("[Application][Battle][Network]:Application gained focus (Foreground).");
			if (isInBackground)
			{
				ProcessApplicationResume();
			}
		}
		else
		{
			Log.Publish("[Application][Battle][Network]:Application lost focus (Background).");
			if (!isInBackground)
			{
				ProcessApplicationPause();
			}
		}
	}

	private void ProcessApplicationPause()
	{
		isInBackground = true;
		if (mAttachWorld == null)
		{
			Log.Error("[Application][Battle][Network]:mAttachWorld is null. Cannot record pause frame accurately.");
			frameOnPause = 0u;
		}
		else
		{
			frameOnPause = mAttachWorld.CommandFrame;
			if (mAttachWorld.IsRunning())
			{
				Entity singletonEntity = mAttachWorld.GetSingletonEntity();
				if (singletonEntity != null && singletonEntity.isEnabled)
				{
					SingletonGameStatisticDataComponent singletonComponent = mAttachWorld.GetSingletonComponent<SingletonGameStatisticDataComponent>();
					if (singletonComponent != null)
					{
						singletonComponent.client_struct_event_disconnect.event_app_state_backgroud = true;
						singletonComponent.client_struct_event_disconnect.event_app_state_changeFrame = mAttachWorld.CommandFrame;
					}
				}
			}
		}
		realTimeOnPause = Time.realtimeSinceStartup;
		Log.Publish($"[Application][Battle][Network]:Application Paused. Frame: {frameOnPause}, RealTime: {realTimeOnPause:F2}s");
	}

	private void ProcessApplicationResume()
	{
		isInBackground = false;
		if (mAttachWorld != null && mAttachWorld.IsReplayRecord)
		{
			Log.Warning("[Application][Battle][Network]:Resuming,return by mAttachWorld.IsReplayRecord");
			return;
		}
		if (mAttachWorld != null && mAttachWorld.WorldState != EWorldState.Running)
		{
			Log.Warning($"[Application][Battle][Network]:Resuming,return by mAttachWorld WorldState != EWorldState.Running,state is {mAttachWorld.WorldState}");
			return;
		}
		if (realTimeOnPause < 0f)
		{
			OnReconnectionDataNeeded?.Invoke(0u, 0f);
			return;
		}
		uint num = ((mAttachWorld != null) ? mAttachWorld.CommandFrame : frameOnPause);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Log.Publish($"[Application][Battle][Network]:Application Resumed. Frame: {num}, RealTime: {realtimeSinceStartup:F2}s");
		float num2 = realtimeSinceStartup - realTimeOnPause;
		uint num3 = 0u;
		if (num >= frameOnPause)
		{
			num3 = num - frameOnPause;
		}
		else
		{
			Log.Warning($"[Application][Battle][Network]:CommandFrame wrapped or reset? Paused at {frameOnPause}, Resumed at {num}. Frame delta might be inaccurate.");
			num3 = uint.MaxValue;
		}
		if (num2 > MaxBackgroundDurationSeconds)
		{
			if (mAttachWorld != null && !mAttachWorld.IsStandalone)
			{
				Log.Warning($"[Application][Battle][Network]:Application was in background for too long ({num2:F2}s > {MaxBackgroundDurationSeconds}s). OnReconnectionDataTimeOut.");
				OnReconnectionDataTimeOut?.Invoke(num3, num2);
			}
			else
			{
				Log.Publish($"[Application][Battle][Network]:Application was in background for too long ({num2:F2}s > {MaxBackgroundDurationSeconds}s).but IsStandalone,return OnReconnectionDataTimeOut.");
			}
		}
		else
		{
			Log.Publish($"[Application][Battle][Network]:Background duration acceptable.({num2:F2}s < {MaxBackgroundDurationSeconds}s) Triggering OnReconnectionDataNeeded.");
			OnReconnectionDataNeeded?.Invoke(num3, num2);
		}
		if (mAttachWorld != null && mAttachWorld.IsRunning())
		{
			Entity singletonEntity = mAttachWorld.GetSingletonEntity();
			if (singletonEntity != null && singletonEntity.isEnabled)
			{
				SingletonGameStatisticDataComponent singletonGameStatisticDataComponent = mAttachWorld?.GetSingletonComponent<SingletonGameStatisticDataComponent>();
				if (singletonGameStatisticDataComponent != null)
				{
					singletonGameStatisticDataComponent.client_struct_event_disconnect.event_app_state_returntimesAll += (uint)num2;
					singletonGameStatisticDataComponent.client_struct_event_disconnect.event_app_state_returntimes = (uint)num2;
					singletonGameStatisticDataComponent.client_struct_event_disconnect.event_app_state_backgroud = false;
					singletonGameStatisticDataComponent.client_struct_event_disconnect.battleID = DSConnectionBlackBoard.BattleId;
					singletonGameStatisticDataComponent.client_struct_event_disconnect.event_app_state_changeFrame = mAttachWorld.CommandFrame;
				}
				if (ReliableMsgManager.Alloc(ReliableEventIndex<C2SReportGameStatisticDataReliableMsg>.Index) is C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg && mAttachWorld != null && singletonGameStatisticDataComponent != null)
				{
					Entity entity = PawnUtil.LocalPlayerEntity(mAttachWorld);
					c2SReportGameStatisticDataReliableMsg.ConnectId = (entity?.GetComponent<EntityReplicationDataComponent, Game>()?.ConnectId).GetValueOrDefault();
					c2SReportGameStatisticDataReliableMsg.PlayerID = entity?.ID ?? 0;
					c2SReportGameStatisticDataReliableMsg.EventDisconnect = singletonGameStatisticDataComponent.client_struct_event_disconnect.DeepCopy();
					ReliableEventUtil.ClientSendReliableEvent(mAttachWorld, c2SReportGameStatisticDataReliableMsg);
				}
			}
		}
		realTimeOnPause = -1f;
	}

	private void OnApplicationIsQuitting()
	{
		Log.Publish("[Application][Battle][Network]:Application is quitting. Cleaning up listeners.");
		Application.focusChanged -= OnApplicationFocusChanged;
		Application.quitting -= OnApplicationIsQuitting;
		OnReconnectionDataNeeded = null;
	}

	public void OnBattleShutDown()
	{
		Clear();
	}

	protected override void Dispose()
	{
		Clear();
	}

	private void Clear()
	{
		mAttachWorld = null;
		Application.focusChanged -= OnApplicationFocusChanged;
		Application.quitting -= OnApplicationIsQuitting;
		Log.Publish("[Application][Battle][Network]:Clear");
	}
}

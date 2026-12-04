#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using cfg.common;

namespace CSnap.Client;

public class TimeLineService : IService
{
	private World mWorld;

	private TimeLineInstance mCurPlayingInstance;

	private GameObject mCurTimelineObj;

	public EServiceType ServiceType => World.GetServiceType("TimeLineService");

	public void Initialize()
	{
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		StopCurPlayingTimeLine();
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
	}

	public void CreateTimeLine(World _world, int _instanceId)
	{
		if (_world != null)
		{
			TimeLineInstance timeLineInstance = PbConfigManager.GetTables().TbTimeLineInstance.Get(_instanceId);
			if (timeLineInstance == null)
			{
				Log.Error($"[TimeLine][TimeLineService] Create Timeline Error!!! Cannot Find Data In TimeLineInstance!!! id:[{_instanceId}]");
			}
			else if (mCurPlayingInstance == null || timeLineInstance.Priority >= mCurPlayingInstance.Priority)
			{
				StopCurPlayingTimeLine();
				CreateNewTimeLine(_world, timeLineInstance);
			}
		}
	}

	public void StopCurPlayingTimeLine()
	{
		if (mWorld != null && !(null == mCurTimelineObj))
		{
			PlayableDirector component = mCurTimelineObj.GetComponent<PlayableDirector>();
			OnTimeLineInterrupt(mWorld, component);
		}
	}

	private void CreateNewTimeLine(World _world, TimeLineInstance _timeLineInstance)
	{
		PoolService poolService = _world.GetService<IService>("NewPoolService") as PoolService;
		GameObject gameObject = poolService.GetDefault().Spawn(_timeLineInstance.ResPath, null).GetGameObject();
		if (null == gameObject)
		{
			Log.Error($"[GameMatchPhase][TimeLine][TimeLineService] Create Timeline Error!!! Cannot Find TimeLine Prefab!!! path: [{_timeLineInstance.ResPath}], id:[{_timeLineInstance.Id}]");
			return;
		}
		PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
		if (null == component)
		{
			Log.Error($"[GameMatchPhase][TimeLine][TimeLineService] Create Timeline Error!!! TimeLine Prefab Not Has PlayableDirector!!! path: [{_timeLineInstance.ResPath}], id:[{_timeLineInstance.Id}]");
			poolService.GetDefault().Release(gameObject);
			return;
		}
		if (component.state != PlayState.Paused)
		{
			component.Stop();
		}
		foreach (TrackAsset outputTrack in ((TimelineAsset)component.playableAsset).GetOutputTracks())
		{
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (clip.asset is PlayableAssetBase playableAssetBase)
				{
					playableAssetBase._World = _world;
				}
			}
		}
		component.RebuildGraph();
		mCurPlayingInstance = _timeLineInstance;
		mCurTimelineObj = gameObject;
		mWorld = _world;
		component.initialTime = 0.0;
		component.time = 0.0;
		component.played += OnTimeLineStart;
		component.stopped += OnTimeLineFinished;
		component.Play();
	}

	private void OnTimeLineStart(PlayableDirector _director)
	{
		if (mWorld != null)
		{
			mWorld.GetSingletonComponent<GameStateComponent>().SetDisableInput(DisableInputType.Timeline, b: true);
			MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.TimelineHideUI, value: true);
		}
	}

	private void OnTimeLineFinished(PlayableDirector _director)
	{
		if (mWorld != null)
		{
			mWorld.GetSingletonComponent<GameStateComponent>().SetDisableInput(DisableInputType.Timeline, b: false);
			MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.TimelineHideUI, value: false);
			ClearCurPlaying(mWorld);
		}
	}

	private void OnTimeLineInterrupt(World _world, PlayableDirector _director)
	{
		if (null != _director)
		{
			_director.Stop();
		}
		ClearCurPlaying(_world);
	}

	private void ClearCurPlaying(World _world)
	{
		if (mCurTimelineObj != null)
		{
			PlayableDirector component = mCurTimelineObj.GetComponent<PlayableDirector>();
			if (null != component)
			{
				component.played -= OnTimeLineStart;
				component.stopped -= OnTimeLineFinished;
			}
			(_world.GetService<IService>("NewPoolService") as PoolService).GetDefault().Release(mCurTimelineObj);
		}
		mCurTimelineObj = null;
		mCurPlayingInstance = null;
		mWorld = null;
	}

	public bool CheckInTimeLine()
	{
		return null != mCurTimelineObj;
	}
}

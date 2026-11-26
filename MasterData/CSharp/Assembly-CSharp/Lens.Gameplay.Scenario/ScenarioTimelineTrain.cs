using System;
using System.Threading.Tasks;
using Azur.Gameplay.Core.Asset;
using CriWare;
using CriWare.CriMana;
using CriWare.CriTimeline.Mana;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Scenario;

public class ScenarioTimelineTrain
{
	public enum TrainState
	{
		None,
		Pre,
		Loop,
		Success,
		Great,
		Failure
	}

	private const string path_timeline_pre = "Timeline/UI/Event/{1}/timeline_event_{0}_{1}_loop_start.playable";

	private const string path_timeline_loop = "Timeline/UI/Event/{1}/timeline_event_{0}_{1}_loop.playable";

	private const string path_timeline_failure = "Timeline/UI/Event/{1}/timeline_event_{0}_{1}_01.playable";

	private const string path_timeline_success = "Timeline/UI/Event/{1}/timeline_event_{0}_{1}_02.playable";

	private const string path_timeline_great = "Timeline/UI/Event/{1}/timeline_event_{0}_{1}_03.playable";

	private const string path_video_pre = "Event/{0}/usm_cul{1}_videoo_{2}.usm";

	private const string path_video_loop = "Event/{0}/usm_cul{1}_videoi_{2}.usm";

	private const string path_video_success = "Event/{0}/usm_cul{1}_videoos_{2}.usm";

	private const string path_video_great = "Event/{0}/usm_cul{1}_videog_{2}.usm";

	private const string path_video_failure = "Event/{0}/usm_cul{1}_videof_{2}.usm";

	private PlayableDirector _director;

	private CriManaMovieControllerForUI _criWare;

	private AssetOperation _currentHandle;

	private TrainState _currentState;

	private bool _isInTransition;

	private int _playVersion;

	private LImage _bg;

	public TrainState CurrentState => _currentState;

	public int CurTrainID { get; set; }

	public event Action onHoldComplete;

	public void Bind(PlayableDirector director, CriManaMovieControllerForUI criWare, LImage bg)
	{
		if (_director != null)
		{
			_director.played -= OnTimelinePlay;
			_director.stopped -= OnTimelineStop;
		}
		_director = director;
		_director.played += OnTimelinePlay;
		_director.stopped += OnTimelineStop;
		_criWare = criWare;
		_bg = bg;
	}

	public void Destroy()
	{
		_playVersion++;
		if (_currentHandle.IsValid)
		{
			_currentHandle.Dispose();
		}
		if (_director != null)
		{
			_director.played -= OnTimelinePlay;
			_director.stopped -= OnTimelineStop;
		}
		_director = null;
		_currentState = TrainState.None;
	}

	private bool IsHoldState(TrainState state)
	{
		if (state != TrainState.Success && state != TrainState.Great)
		{
			return state == TrainState.Failure;
		}
		return true;
	}

	private string GetTimelinePath(TrainState state)
	{
		int roleID = AzurWorld.scenarioManager.RuntimeData.RoleID;
		string arg = string.Empty;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			switch (CurTrainID)
			{
			case 1:
				arg = "meditate";
				break;
			case 2:
				arg = "brave";
				break;
			case 3:
				arg = "link";
				break;
			case 4:
				arg = "perceive";
				break;
			}
		}
		else
		{
			switch (CurTrainID)
			{
			case 1:
				arg = "doge";
				break;
			case 2:
				arg = "batto";
				break;
			case 3:
				arg = "parry";
				break;
			case 4:
				arg = "break";
				break;
			}
		}
		return state switch
		{
			TrainState.Pre => string.Format("Timeline/UI/Event/{1}/timeline_event_{0}_{1}_loop_start.playable", roleID, arg), 
			TrainState.Loop => string.Format("Timeline/UI/Event/{1}/timeline_event_{0}_{1}_loop.playable", roleID, arg), 
			TrainState.Success => string.Format("Timeline/UI/Event/{1}/timeline_event_{0}_{1}_02.playable", roleID, arg), 
			TrainState.Great => string.Format("Timeline/UI/Event/{1}/timeline_event_{0}_{1}_03.playable", roleID, arg), 
			TrainState.Failure => string.Format("Timeline/UI/Event/{1}/timeline_event_{0}_{1}_01.playable", roleID, arg), 
			_ => string.Empty, 
		};
	}

	private string GetVideoPath(TrainState state)
	{
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		int roleID = AzurWorld.scenarioManager.RuntimeData.RoleID;
		return state switch
		{
			TrainState.Pre => $"Event/{activityID}/usm_cul{roleID}_videoo_{CurTrainID}.usm", 
			TrainState.Loop => $"Event/{activityID}/usm_cul{roleID}_videoi_{CurTrainID}.usm", 
			TrainState.Success => $"Event/{activityID}/usm_cul{roleID}_videoos_{CurTrainID}.usm", 
			TrainState.Great => $"Event/{activityID}/usm_cul{roleID}_videog_{CurTrainID}.usm", 
			TrainState.Failure => $"Event/{activityID}/usm_cul{roleID}_videof_{CurTrainID}.usm", 
			_ => null, 
		};
	}

	private void OnTimelinePlay(PlayableDirector director)
	{
	}

	private void OnTimelineStop(PlayableDirector director)
	{
		if (!_isInTransition)
		{
			switch (_currentState)
			{
			case TrainState.Pre:
				PrepareTimeline(TrainState.Loop);
				_director.Play();
				break;
			case TrainState.Loop:
				_director.time = 0.0;
				_director.Play();
				break;
			}
		}
	}

	public void Reset()
	{
		if (_criWare?.player != null)
		{
			_criWare.Stop();
		}
		if (_director.isActiveAndEnabled)
		{
			_director.Stop();
		}
		_currentState = TrainState.None;
	}

	public async Task Play(TrainState trainState)
	{
		_playVersion++;
		await PrepareVideo(trainState);
		PrepareTimeline(trainState);
		_director.Play();
		_criWare.Play();
		_currentState = trainState;
		if (IsHoldState(trainState))
		{
			WaitHoldComplete(_playVersion).Forget();
		}
	}

	private async UniTaskVoid WaitHoldComplete(int version)
	{
		try
		{
			await UniTask.WaitUntil(() => version != _playVersion || _director == null || _criWare == null || _criWare.player == null || _criWare.player.status == Player.Status.PlayEnd).Timeout(TimeSpan.FromSeconds(30.0));
		}
		catch (TimeoutException)
		{
		}
		if (version == _playVersion && !(_director == null) && !(_criWare == null) && _criWare.player != null)
		{
			onHoldComplete?.Invoke();
		}
	}

	private async UniTask PrepareVideo(TrainState trainState)
	{
		int version = _playVersion;
		_bg.enabled = _currentState == TrainState.Pre || _currentState == TrainState.Loop;
		if (_bg.enabled)
		{
			_bg.material = _criWare.material;
		}
		_criWare?.Stop();
		await UniTask.WaitUntil(() => _criWare.player.status == Player.Status.Stop || version != _playVersion);
		if (version == _playVersion)
		{
			if (trainState == TrainState.Pre)
			{
				_criWare.player.SetMaxPictureDataSize(2097152u);
				_criWare.player.SetFile(null, GetVideoPath(TrainState.Pre));
				_criWare.player.SetFile(null, GetVideoPath(TrainState.Loop), Player.SetMode.AppendRepeatedly);
				_criWare.player.Prepare();
			}
			else
			{
				_criWare.player.SetFile(null, GetVideoPath(trainState));
				_criWare.player.Prepare();
			}
		}
	}

	private void PrepareTimeline(TrainState trainState)
	{
		_ = _playVersion;
		string timelinePath = GetTimelinePath(trainState);
		AssetOperation currentHandle = AssetManager.Instance.LoadAssetSync<PlayableAsset>(timelinePath, EAssetOperationModule.UI);
		if (!currentHandle.IsValid)
		{
			return;
		}
		_isInTransition = true;
		if (_director.playableAsset != null)
		{
			_director.Stop();
		}
		TimelineAsset timelineAsset = _director.playableAsset as TimelineAsset;
		if (timelineAsset != null)
		{
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				_director.ClearGenericBinding(outputTrack);
				if (outputTrack is CriManaTrack trackAsset)
				{
					CriManaTrack.RemoveTrackFromBindDict(trackAsset);
				}
			}
		}
		if (IsHoldState(trainState))
		{
			_director.extrapolationMode = DirectorWrapMode.Hold;
		}
		else
		{
			_director.extrapolationMode = DirectorWrapMode.None;
		}
		TimelineAsset timelineAsset2 = currentHandle.GetAsset<PlayableAsset>() as TimelineAsset;
		_director.playableAsset = timelineAsset2;
		if (timelineAsset2 != null)
		{
			foreach (TrackAsset outputTrack2 in timelineAsset2.GetOutputTracks())
			{
				if (outputTrack2 is CriManaTrack)
				{
					_director.SetGenericBinding(outputTrack2, _criWare);
				}
			}
		}
		_director.time = 0.0;
		if (_currentHandle.IsValid)
		{
			_currentHandle.Dispose(5f);
		}
		_currentHandle = currentHandle;
		_isInTransition = false;
	}
}

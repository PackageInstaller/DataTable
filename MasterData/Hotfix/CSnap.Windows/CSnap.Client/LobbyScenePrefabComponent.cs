using System.Collections.Generic;
using AtmosphericHeightFog;
using CSnap.Core;
using CSnap.Performance;
using Model;
using UnityEngine;
using UnityEngine.Video;
using cfg.client;

namespace CSnap.Client;

public class LobbyScenePrefabComponent : MonoBehaviour
{
	private enum E_LobbySceneBG_Type
	{
		Dark,
		Bright
	}

	public HeightFogGlobal _heightFogGlobal;

	public Animation _VFX;

	public UIVideoController videoPlayer;

	public MeshRenderer timeMeshRenderer;

	public MeshRenderer videoMeshRenderer_1;

	public MeshRenderer videoMeshRenderer_2;

	public ScreenEmissionReceiver screenReceiver;

	public GameObject shadowGameObject;

	public GameObject goBrightBg;

	public GameObject goDarkBg;

	public GameObject matchEffect;

	public FakePlaneShadow fakePlaneShadow;

	public Transform shadowLight;

	public LobbySceneTextDecoComponent textDecoComponent;

	private Material _timeMat;

	private uint _timerId;

	private Vector4 _currentTimeNumber;

	private Vector4 _targetTimeNumber;

	private float _lerpProgress;

	public const float LERP_DURATION = 0.3f;

	private uint _lerpTimerId;

	private CGameBattleTeamData _battleTeamData;

	public E_LobbyScene_Type sceneType;

	private string _videoScreenId;

	private int _old_videoId;

	private int _videoId;

	private GameObject _bkObj;

	private void Awake()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().BindScenePrefab(sceneType, this);
		switch (sceneType)
		{
		case E_LobbyScene_Type.Lobby:
			_timeMat = timeMeshRenderer.material;
			break;
		case E_LobbyScene_Type.Match:
			SetForceRenderingOff(isOff: false);
			break;
		case E_LobbyScene_Type.BanPickNormal:
			SetForceRenderingOff(isOff: true);
			break;
		case E_LobbyScene_Type.BanPickReadyEnter:
			SetForceRenderingOff(isOff: true);
			break;
		}
		if (videoPlayer != null)
		{
			videoPlayer.Init(MonoSingleton<QualityManager>.Instance.CurDeviceLevel > DeviceLevel.Garbage);
		}
	}

	private void OnEnable()
	{
		Signals.Get<UpdateFogHeightEndSignal>().AddListener(OnUpdateFogHeightEndSignal);
		if (sceneType == E_LobbyScene_Type.Lobby)
		{
			Signals.Get<UpdateMatchTeamSignal>().AddListener(OnUpdateLobbyMatch);
			Signals.Get<SceneVideoReachedSignal>().AddListener(OnSceneVideoReachedSignal);
			OnUpdateLobbyMatch();
			SetTextFunction(value: false);
		}
		if (sceneType == E_LobbyScene_Type.Match)
		{
			Signals.Get<UpdateMatchTeamSignal>().AddListener(OnUpdateMatchEffect);
			Signals.Get<SetLobbyTimeTxtSignal>().AddListener(OnSetLobbyTimeTxt);
			OnUpdateMatchEffect();
		}
	}

	private void OnDisable()
	{
		Signals.Get<UpdateFogHeightEndSignal>().RemoveListener(OnUpdateFogHeightEndSignal);
		if (sceneType == E_LobbyScene_Type.Lobby)
		{
			Signals.Get<UpdateMatchTeamSignal>().RemoveListener(OnUpdateLobbyMatch);
			Signals.Get<SceneVideoReachedSignal>().RemoveListener(OnSceneVideoReachedSignal);
			SetTextFunction(value: false);
			RemoveTimer();
		}
		if (sceneType == E_LobbyScene_Type.Match)
		{
			Signals.Get<UpdateMatchTeamSignal>().RemoveListener(OnUpdateMatchEffect);
			Signals.Get<SetLobbyTimeTxtSignal>().RemoveListener(OnSetLobbyTimeTxt);
		}
	}

	private void OnVideoPrepareCompleted(VideoPlayer v)
	{
		v.Play();
	}

	[ContextMenu("SetForceRenderingOff")]
	public void SetForceRenderingOff()
	{
		bool flag = true;
		if (screenReceiver != null)
		{
			screenReceiver.enabled = !flag;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].forceRenderingOff = flag;
		}
		OnChangeForceRendering(flag);
	}

	public void SetForceRenderingOff(bool isOff)
	{
		if (screenReceiver != null)
		{
			screenReceiver.enabled = !isOff;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].forceRenderingOff = isOff;
		}
		OnChangeForceRendering(isOff);
	}

	protected virtual void OnChangeForceRendering(bool isOff)
	{
	}

	public void PlayAnimation(string animation)
	{
		Animation component = _VFX.GetComponent<Animation>();
		if (component.IsPlaying(animation))
		{
			component.Stop();
		}
		component.Play(animation);
	}

	public void PlayerVideo()
	{
	}

	public void PrepareVideoById(int id)
	{
		if (videoPlayer != null)
		{
			videoPlayer.PrepareCacheVideo(id);
		}
	}

	public void SwitchVideoByScreenId(string screenId)
	{
		if (!(videoPlayer != null))
		{
			return;
		}
		foreach (ScreenVideoConfig data in PbConfigManager.GetTables().TbScreenVideoConfig.DataList)
		{
			if (data.ScreenId == screenId)
			{
				SwitchVideo(data);
				break;
			}
		}
	}

	public void SwitchVideoByVideoId(int videoId, bool needCross = true)
	{
		if (videoPlayer != null)
		{
			_videoScreenId = string.Empty;
			SwitchVideo_VideoId(videoId, needCross);
		}
	}

	public void SwitchVideoById(int id, bool needCross = true)
	{
		ScreenVideoConfig screenVideoConfig = PbConfigManager.GetTables().TbScreenVideoConfig.Get(id);
		if (screenVideoConfig != null)
		{
			SwitchVideo(screenVideoConfig, needCross);
		}
	}

	private void SwitchVideo(ScreenVideoConfig tbSVC, bool needCross = true)
	{
		_videoScreenId = tbSVC.ScreenId;
		SwitchVideo_VideoId(tbSVC.VideoId, needCross);
	}

	private void SwitchVideo_VideoId(int videoId, bool needCross)
	{
		bool flag = false;
		_old_videoId = _videoId;
		if (_videoId != videoId)
		{
			flag = true;
			_videoId = videoId;
		}
		SceneVideo sceneVideo = PbConfigManager.GetTables().TbSceneVideo.Get(_videoId);
		if (sceneVideo == null)
		{
			return;
		}
		if (_bkObj != null)
		{
			Object.DestroyImmediate(_bkObj);
			_bkObj = null;
		}
		fakePlaneShadow.gameObject.SetActive(value: false);
		UIUtils.SetActive(videoPlayer.gameObject, flag: true);
		if (flag)
		{
			bool flag2 = sceneVideo.SceneType == 1;
			if (goBrightBg != null)
			{
				UIUtils.SetActive(goBrightBg, flag2);
			}
			if (goDarkBg != null)
			{
				UIUtils.SetActive(goDarkBg, !flag2);
			}
		}
		videoPlayer.SwitchToVideo(sceneVideo.Video, sceneVideo.TexturePath, (VideoAspectRatio)sceneVideo.AspectRatio, sceneVideo.AutoRelease, OnSwitchVideoComplete, needCross, _videoId != 1);
	}

	private void OnSwitchVideoComplete()
	{
		SceneVideo sceneVideo = PbConfigManager.GetTables().TbSceneVideo.Get(_videoId);
		if (sceneVideo != null)
		{
			SceneVideo sceneVideo2 = PbConfigManager.GetTables().TbSceneVideo.Get(_old_videoId);
			if (sceneVideo2 != null)
			{
				SetRenderMatParam(videoMeshRenderer_1, sceneVideo2.Uoffset);
			}
			else
			{
				SetRenderMatParam(videoMeshRenderer_1, sceneVideo.Uoffset);
			}
			SetRenderMatParam(videoMeshRenderer_1, sceneVideo.Uoffset, sceneVideo.Brightness);
			SetRenderMatParam(videoMeshRenderer_2, sceneVideo.Uoffset, sceneVideo.Brightness);
		}
	}

	private void SetRenderMatParam(Renderer render, float offset)
	{
		if (render != null)
		{
			render.material.SetFloat("_OldUOffset", offset);
		}
	}

	private void SetRenderMatParam(Renderer render, float offset, List<float> brightness)
	{
		if (!(render != null))
		{
			return;
		}
		render.material.SetFloat("_UOffset", offset);
		if (brightness != null)
		{
			if (brightness.Count > 0)
			{
				render.material.SetFloat("_Brightness", brightness.get_Item(0));
			}
			if (brightness.Count > 1)
			{
				render.material.SetFloat("_Saturation", brightness.get_Item(1));
			}
			if (brightness.Count > 2)
			{
				render.material.SetFloat("_Contrast", brightness.get_Item(2));
			}
			if (brightness.Count > 3)
			{
				render.material.SetFloat("_Gamma", brightness.get_Item(3));
			}
		}
	}

	public bool IsVideoPlaying()
	{
		if (videoPlayer != null)
		{
			return videoPlayer.IsVideoPlaying();
		}
		return false;
	}

	private void OnUpdateFogHeightEndSignal(float f)
	{
		if ((Object)(object)_heightFogGlobal != null)
		{
			_heightFogGlobal.SetFogHeightEnd(f);
		}
	}

	public void SetTextFunction(bool value)
	{
		if (_timeMat != null)
		{
			_timeMat.SetInt("_TextFunction", value ? 1 : 0);
			if (value)
			{
				_timeMat.EnableKeyword("_TEXT_FUNC");
			}
			else
			{
				_timeMat.DisableKeyword("_TEXT_FUNC");
			}
		}
	}

	public void SetMatchEffect(bool value)
	{
		if (matchEffect != null)
		{
			matchEffect.SetActive(value);
			SetForceRenderingOff(!value);
		}
	}

	private void OnUpdateLobbyMatch()
	{
	}

	private void OnUpdateMatchEffect()
	{
		_battleTeamData = ModelFacade4Lobby.GetModel<ModelRoom>().GetSortBattleTeam();
		SetMatchEffect(_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart);
	}

	private void OnSetLobbyTimeTxt(bool isSet)
	{
		SetTextFunction(isSet);
		SetMatchEffect(isSet);
	}

	private void OnSceneVideoReachedSignal()
	{
		if (_videoScreenId == "LobbyMainWindowController")
		{
			SwitchVideoById(1000, needCross: false);
		}
	}

	private void RemoveTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		if (_lerpTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_lerpTimerId);
			_lerpTimerId = 0u;
		}
	}

	private void MatchPrepareTime()
	{
		if (_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart && _battleTeamData.startMatchTime > 0)
		{
			long num = Util.GetServerTimeStampMs() - _battleTeamData.startMatchTime;
			int num2 = Mathf.FloorToInt(num / 1000 / 60);
			int num3 = Mathf.FloorToInt(num / 1000 % 60);
			int minuteTens = num2 / 10;
			int minuteOnes = num2 % 10;
			int secondTens = num3 / 10;
			int secondOnes = num3 % 10;
			SetTimeNumber(minuteTens, minuteOnes, secondTens, secondOnes);
		}
		else
		{
			SetTextFunction(value: false);
			RemoveTimer();
		}
	}

	public void SetTimeNumber(int minuteTens = 0, int minuteOnes = 0, int secondTens = 0, int secondOnes = 0)
	{
		_targetTimeNumber = new Vector4(minuteTens, minuteOnes, secondTens, secondOnes);
		_lerpProgress = 0f;
		if (_lerpTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_lerpTimerId);
		}
		_lerpTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(UpdateTimeNumber, 0f, -1);
		_lerpTimerId = 0u;
	}

	private void UpdateTimeNumber()
	{
		if (_lerpProgress < 0.3f)
		{
			_lerpProgress += Time.deltaTime;
			float t = Mathf.Clamp01(_lerpProgress / 0.3f);
			_currentTimeNumber = Vector4.Lerp(_currentTimeNumber, _targetTimeNumber, t);
			_timeMat.SetVector("_TimeNumber", _currentTimeNumber);
		}
		else
		{
			_timeMat.SetVector("_TimeNumber", _targetTimeNumber);
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_lerpTimerId);
			_lerpTimerId = 0u;
		}
	}
}

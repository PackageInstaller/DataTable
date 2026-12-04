using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Video;
using cfg.client;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class UIVideoController : MonoBehaviour
{
	private class VideoPlayerWrapper
	{
		public VideoPlayer Player;

		private string _logicPath;

		private string _sourcePath;

		private string _texPath = string.Empty;

		public Texture TexRes;

		public bool DefPath;

		public VideoAspectRatio Ratio;

		public bool AutoRelease;

		public bool AutoPlay = true;

		public bool NeedCross = true;

		public bool IsLoop = true;

		public bool FadeTextureActive;

		public string LogicPath
		{
			get
			{
				return _logicPath;
			}
			set
			{
				_logicPath = value;
			}
		}

		public string SourcePath
		{
			get
			{
				return _sourcePath;
			}
			set
			{
				_sourcePath = value;
				DefPath = false;
			}
		}

		public string TexPath
		{
			get
			{
				return _texPath;
			}
			set
			{
				if (!_texPath.Equals(value))
				{
					_texPath = value;
					TexRes = null;
				}
			}
		}

		public VideoPlayerWrapper(VideoPlayer videoPlayer)
		{
			Player = videoPlayer;
			if (Player.clip != null)
			{
				_sourcePath = Player.clip.name;
				DefPath = true;
				UnityEngine.Debug.Log("[VideoControl] VideoPlayerWrapper Init: " + SourcePath);
			}
			else
			{
				DefPath = false;
			}
			AutoRelease = false;
		}

		public void Play(RenderTexture rt)
		{
			if (Player.aspectRatio != Ratio)
			{
				Player.aspectRatio = Ratio;
			}
			if (Player.isLooping != IsLoop)
			{
				Player.isLooping = IsLoop;
			}
			Player.Play();
			Player.targetTexture = rt;
		}

		public void Stop()
		{
			Player.targetTexture = null;
			if (AutoRelease)
			{
				LogicPath = string.Empty;
				SourcePath = string.Empty;
				Player.Stop();
				Player.clip = null;
			}
			else
			{
				Player.Pause();
			}
		}

		public void LoadTexture()
		{
			if (TexRes != null || string.IsNullOrEmpty(TexPath))
			{
				return;
			}
			AssetFacade4Lobby.LoadAssetAsync<Texture2D>(TexPath, (IUserAsset asset, object obj) =>
			{
				if (asset != null && asset.Error == BundleAssetError.None)
				{
					Texture2D assetObject = asset.GetAssetObject<Texture2D>();
					if (assetObject != null && TexPath.Equals(obj))
					{
						UnityEngine.Debug.Log("[VideoControl] " + Player.gameObject.name + "-" + TexPath + " LoadTexture Completed");
						TexRes = assetObject;
					}
				}
			}, TexPath);
		}

		public bool EqualsClipSource(string path)
		{
			if (string.IsNullOrEmpty(SourcePath))
			{
				return false;
			}
			if (DefPath && path.Contains(SourcePath))
			{
				SourcePath = path;
				return true;
			}
			if (path.Equals(SourcePath))
			{
				return true;
			}
			return false;
		}
	}

	private enum eVideoStat
	{
		None,
		Play,
		LoadVideo,
		Prepare,
		LoadTex,
		Transition,
		Transition2
	}

	[SerializeField]
	private Color FadeColor = Color.white;

	[SerializeField]
	private Color NoFadeColor = Color.black;

	public ScreenEmissionReceiver m_Receiver;

	[Header("Default Video Player")]
	public VideoPlayer videoPlayerA;

	[Header("Backup Video Player")]
	public VideoPlayer videoPlayerB;

	[SerializeField]
	private float CrossfadeValue;

	[Header("Display Settings")]
	public MeshRenderer displayMeshRenderer;

	public Texture2D timeOutFallBackTexture;

	private bool _useVideo;

	private string _curTexPath = string.Empty;

	private RenderTexture sharedTexture;

	private VideoPlayerWrapper currentPlayer;

	private VideoPlayerWrapper nextPlayer;

	private IEnumerator _videoCacheAtor;

	private int _cacheVideoId;

	private eVideoStat videoStat;

	private bool cancelTransition;

	private string next_videoClipName = string.Empty;

	private Action SwitchCallback;

	private string _loadingVideoPath;

	public int timeScale = 10;

	private Material m_DisplayMaterial;

	private int m_BaseMapID = Shader.PropertyToID("_BaseMap");

	private readonly string FADESTATE = "_FADESTATE";

	private readonly int m_FadeTex = Shader.PropertyToID("_FadeTex");

	private readonly int m_FadeClolor = Shader.PropertyToID("_FadeColor");

	private readonly int m_FadeValueID = Shader.PropertyToID("_FadeValue");

	private bool CrossfadeEnable;

	public void Init(bool useVideo)
	{
		_useVideo = useVideo;
		currentPlayer = new VideoPlayerWrapper(videoPlayerB);
		nextPlayer = new VideoPlayerWrapper(videoPlayerA);
		if (_useVideo)
		{
			float num = displayMeshRenderer.bounds.size.y / displayMeshRenderer.bounds.size.x;
			int width = Screen.width;
			int height = (int)(num * (float)width);
			CreateRenderTexture(width, height);
			if (m_Receiver != null)
			{
				m_Receiver.SetRenderTexture(sharedTexture);
			}
			ConfigureVideoPlayer(videoPlayerA);
			ConfigureVideoPlayer(videoPlayerB);
			if (nextPlayer.Player.clip != null)
			{
				videoStat = eVideoStat.Prepare;
				nextPlayer.Ratio = nextPlayer.Player.aspectRatio;
				nextPlayer.Player.Prepare();
			}
		}
		else
		{
			SetDefaultTexture();
		}
	}

	private void OnEnable()
	{
		if (!(sharedTexture == null) && currentPlayer != null && !currentPlayer.Player.isPrepared)
		{
			currentPlayer.Play(sharedTexture);
		}
	}

	private void OnDisable()
	{
		currentPlayer.Stop();
		OnCrossEnd();
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (currentPlayer != null && hasFocus && !currentPlayer.Player.isPlaying)
		{
			currentPlayer.Player.Play();
		}
	}

	private void CreateRenderTexture(int width, int height)
	{
		sharedTexture = RenderTexture.GetTemporary(width, height, 0, GraphicsFormat.R8G8B8A8_UNorm);
	}

	private void ConfigureVideoPlayer(VideoPlayer player)
	{
		if (!(player == null))
		{
			player.playOnAwake = false;
			player.renderMode = VideoRenderMode.RenderTexture;
			player.isLooping = true;
			player.prepareCompleted += OnVideoPrepared;
			player.errorReceived += OnVideoError;
			player.loopPointReached += OnVideoReached;
		}
	}

	public void SwitchToVideo(string path, string texPath, VideoAspectRatio aspectRatio, bool autoRelease = true, Action switchCallback = null, bool needCross = true, bool isLoop = true)
	{
		SwitchCallback = switchCallback;
		if (!_useVideo)
		{
			SetTexture(texPath);
			return;
		}
		bool flag = false;
		if (currentPlayer.EqualsClipSource(path))
		{
			flag = true;
		}
		if (flag)
		{
			currentPlayer.Player.aspectRatio = aspectRatio;
			currentPlayer.AutoRelease = autoRelease;
			switch (videoStat)
			{
			case eVideoStat.LoadVideo:
			case eVideoStat.LoadTex:
				videoStat = eVideoStat.Play;
				break;
			case eVideoStat.Prepare:
				videoStat = eVideoStat.Play;
				nextPlayer.Stop();
				break;
			}
			DoCallback();
			return;
		}
		bool flag2 = false;
		if (nextPlayer.EqualsClipSource(path))
		{
			flag2 = true;
		}
		if (flag2)
		{
			_loadingVideoPath = string.Empty;
			nextPlayer.Player.aspectRatio = aspectRatio;
			nextPlayer.AutoRelease = autoRelease;
			nextPlayer.NeedCross = needCross;
			nextPlayer.IsLoop = isLoop;
			nextPlayer.TexPath = texPath;
			switch (videoStat)
			{
			case eVideoStat.LoadVideo:
				if (nextPlayer.Player.isPrepared)
				{
					TransitionVideos();
					m_Receiver.RefreshRequest();
				}
				else
				{
					videoStat = eVideoStat.Prepare;
					nextPlayer.Player.Prepare();
				}
				break;
			case eVideoStat.Play:
				if (nextPlayer.Player.isPrepared)
				{
					TransitionVideos();
					m_Receiver.RefreshRequest();
				}
				else
				{
					videoStat = eVideoStat.Prepare;
					nextPlayer.Player.Prepare();
				}
				break;
			case eVideoStat.Transition:
				cancelTransition = true;
				break;
			case eVideoStat.Prepare:
			case eVideoStat.LoadTex:
				break;
			}
		}
		else
		{
			PrepareNextVideo(path, texPath, aspectRatio, autoRelease, needCross, isLoop);
		}
	}

	public void PrepareNextVideo(string path, string texPath, VideoAspectRatio aspectRatio, bool autoRelease, bool needCross, bool isLoop)
	{
		if (_videoCacheAtor != null)
		{
			StopCoroutine(_videoCacheAtor);
			_videoCacheAtor = null;
			_cacheVideoId = 0;
		}
		videoStat = eVideoStat.LoadVideo;
		nextPlayer.AutoPlay = true;
		nextPlayer.Ratio = aspectRatio;
		nextPlayer.AutoRelease = autoRelease;
		nextPlayer.NeedCross = needCross;
		nextPlayer.IsLoop = isLoop;
		nextPlayer.LogicPath = path;
		nextPlayer.TexPath = texPath;
		if (!nextPlayer.EqualsClipSource(nextPlayer.LogicPath))
		{
			if (AssetCtrl.CanLoadTemp(path))
			{
				_loadingVideoPath = path;
				AssetFacade4Lobby.LoadAssetAsync<VideoClip>(path, OnLoadVideoComplete, path);
			}
			else
			{
				OnVideoError(null, "AssetFacade4Lobby CanLoadTemp error : " + path);
			}
		}
		else
		{
			videoStat = eVideoStat.Prepare;
			if (!nextPlayer.Player.isPrepared)
			{
				nextPlayer.Player.Prepare();
			}
			else
			{
				OnVideoPrepared(null);
			}
		}
	}

	public void PrepareCacheVideo(int id)
	{
		_cacheVideoId = id;
		if (videoStat == eVideoStat.Play)
		{
			CacheVideo(id);
		}
		else
		{
			StartCoroutine(coCacheVideo());
		}
	}

	private void CacheVideo(int id)
	{
		if (id == 0)
		{
			return;
		}
		ScreenVideoConfig screenVideoConfig = PbConfigManager.GetTables().TbScreenVideoConfig.Get(id);
		if (screenVideoConfig == null)
		{
			return;
		}
		SceneVideo sceneVideo = PbConfigManager.GetTables().TbSceneVideo.Get(screenVideoConfig.VideoId);
		if (sceneVideo != null)
		{
			videoStat = eVideoStat.LoadVideo;
			nextPlayer.AutoPlay = false;
			nextPlayer.Ratio = (VideoAspectRatio)sceneVideo.AspectRatio;
			nextPlayer.AutoRelease = false;
			nextPlayer.LogicPath = sceneVideo.Video;
			nextPlayer.TexPath = sceneVideo.TexturePath;
			if (AssetCtrl.CanLoadTemp(sceneVideo.Video))
			{
				_loadingVideoPath = sceneVideo.Video;
				AssetFacade4Lobby.LoadAssetAsync<VideoClip>(sceneVideo.Video, OnLoadVideoComplete, sceneVideo.Video);
			}
		}
	}

	private void OnLoadVideoComplete(IUserAsset userAsset, object obj)
	{
		if ((string)obj != _loadingVideoPath || videoStat != eVideoStat.LoadVideo)
		{
			return;
		}
		if (gameObject.activeInHierarchy && userAsset != null && userAsset.Error == BundleAssetError.None)
		{
			VideoClip assetObject = userAsset.GetAssetObject<VideoClip>();
			if (assetObject != null)
			{
				videoStat = eVideoStat.Prepare;
				_loadingVideoPath = string.Empty;
				if (nextPlayer.EqualsClipSource((string)obj))
				{
					if (!nextPlayer.Player.isPrepared)
					{
						nextPlayer.Player.Prepare();
					}
					else
					{
						OnVideoPrepared(null);
					}
				}
				else
				{
					nextPlayer.Player.clip = assetObject;
					nextPlayer.SourcePath = (string)obj;
					nextPlayer.Player.Prepare();
				}
			}
			else
			{
				OnVideoError(null, "AssetFacade4Lobby.LoadAsset<VideoClip>(" + (string)obj + ") error.");
			}
		}
		else
		{
			OnVideoError(null, "AssetFacade4Lobby.LoadAsset<VideoClip>(" + (string)obj + ") error.");
		}
	}

	private void OnVideoPrepared(VideoPlayer source)
	{
		if (videoStat == eVideoStat.Prepare)
		{
			nextPlayer.LoadTexture();
			if (nextPlayer.AutoPlay)
			{
				TransitionVideos();
			}
			else
			{
				videoStat = eVideoStat.Play;
			}
		}
		else
		{
			nextPlayer.Stop();
		}
	}

	private void OnVideoError(VideoPlayer source, string message)
	{
		nextPlayer.Player.targetTexture = null;
		SetTexture(nextPlayer.TexPath);
	}

	private void OnVideoReached(VideoPlayer v)
	{
		Signals.Get<SceneVideoReachedSignal>().Dispatch();
	}

	private void TransitionVideos()
	{
		videoStat = eVideoStat.Transition;
		cancelTransition = false;
		VideoPlayerWrapper videoPlayerWrapper = nextPlayer;
		VideoPlayerWrapper videoPlayerWrapper2 = currentPlayer;
		currentPlayer = videoPlayerWrapper;
		nextPlayer = videoPlayerWrapper2;
		if (currentPlayer.NeedCross)
		{
			StartCoroutine(coTransitionVideos());
			return;
		}
		videoStat = eVideoStat.Play;
		TimeOutFallBack(timeOut: false);
		_curTexPath = string.Empty;
		currentPlayer.Play(sharedTexture);
		nextPlayer.Stop();
	}

	private IEnumerator coTransitionVideos()
	{
		if (cancelTransition)
		{
			cancelTransition = false;
			VideoPlayerWrapper videoPlayerWrapper = nextPlayer;
			VideoPlayerWrapper videoPlayerWrapper2 = currentPlayer;
			currentPlayer = videoPlayerWrapper;
			nextPlayer = videoPlayerWrapper2;
			yield break;
		}
		videoStat = eVideoStat.Play;
		nextPlayer.Stop();
		TimeOutFallBack(timeOut: false);
		_curTexPath = string.Empty;
		CrossfadeValue = 0.5f;
		DoCallback();
		OnCrossBegin(nextPlayer.TexRes);
		yield return null;
		currentPlayer.Play(sharedTexture);
		while (CrossfadeValue < 1f)
		{
			OnCrossSwitch();
			CrossfadeValue += Time.deltaTime / (float)timeScale;
			yield return null;
		}
		CrossfadeValue = 1f;
		OnCrossSwitch();
		OnCrossEnd();
	}

	private IEnumerator coCacheVideo()
	{
		while (videoStat != eVideoStat.Play)
		{
			yield return null;
		}
		CacheVideo(_cacheVideoId);
	}

	private void DoCallback()
	{
		videoStat = eVideoStat.Play;
		SwitchCallback?.Invoke();
		SwitchCallback = null;
	}

	public bool IsVideoPlaying()
	{
		if (currentPlayer != null)
		{
			return currentPlayer.Player.isPlaying;
		}
		return false;
	}

	private void TimeOutFallBack(bool timeOut)
	{
		if (!timeOut)
		{
			if (null == m_DisplayMaterial)
			{
				m_DisplayMaterial = displayMeshRenderer.sharedMaterial;
			}
			m_DisplayMaterial.SetTexture(m_BaseMapID, sharedTexture);
		}
		else
		{
			if (null == m_DisplayMaterial)
			{
				m_DisplayMaterial = displayMeshRenderer.sharedMaterial;
			}
			SetTexture(nextPlayer.TexPath);
		}
	}

	private void SetTexture(string texPath)
	{
		videoStat = eVideoStat.LoadTex;
		if (_curTexPath.Equals(texPath))
		{
			DoCallback();
		}
		else if (!string.IsNullOrEmpty(texPath))
		{
			AssetFacade4Lobby.LoadAssetAsync<Texture2D>(texPath, (IUserAsset asset, object obj) =>
			{
				if (videoStat == eVideoStat.LoadTex)
				{
					videoStat = eVideoStat.Play;
					if (asset != null && asset.Error == BundleAssetError.None)
					{
						Texture2D assetObject = asset.GetAssetObject<Texture2D>();
						if (assetObject != null)
						{
							if (m_DisplayMaterial == null)
							{
								m_DisplayMaterial = displayMeshRenderer.sharedMaterial;
							}
							_curTexPath = (string)obj;
							nextPlayer.TexRes = assetObject;
							VideoPlayerWrapper videoPlayerWrapper = nextPlayer;
							VideoPlayerWrapper videoPlayerWrapper2 = currentPlayer;
							currentPlayer = videoPlayerWrapper;
							nextPlayer = videoPlayerWrapper2;
							m_DisplayMaterial.SetTexture(m_BaseMapID, assetObject);
							DoCallback();
						}
						else
						{
							SetDefaultTexture();
						}
					}
					else
					{
						SetDefaultTexture();
					}
				}
			}, texPath);
		}
		else
		{
			SetDefaultTexture();
		}
	}

	private void SetDefaultTexture()
	{
		videoStat = eVideoStat.Play;
		VideoPlayerWrapper videoPlayerWrapper = nextPlayer;
		VideoPlayerWrapper videoPlayerWrapper2 = currentPlayer;
		currentPlayer = videoPlayerWrapper;
		nextPlayer = videoPlayerWrapper2;
		if (m_DisplayMaterial == null)
		{
			m_DisplayMaterial = displayMeshRenderer.sharedMaterial;
		}
		nextPlayer.TexRes = timeOutFallBackTexture;
		m_DisplayMaterial.SetTexture(m_BaseMapID, timeOutFallBackTexture);
		DoCallback();
	}

	private void OnDestroy()
	{
		if (currentPlayer != null)
		{
			currentPlayer.Stop();
		}
		if (nextPlayer != null)
		{
			nextPlayer.Stop();
		}
		if (sharedTexture != null)
		{
			RenderTexture.ReleaseTemporary(sharedTexture);
			sharedTexture = null;
		}
	}

	public void OnCrossBegin(Texture texture)
	{
		CrossfadeEnable = true;
		Shader.EnableKeyword(FADESTATE);
		if (texture != null)
		{
			displayMeshRenderer.material.SetTexture(m_FadeTex, texture);
			displayMeshRenderer.material.SetColor(m_FadeClolor, FadeColor);
		}
		else
		{
			displayMeshRenderer.material.SetColor(m_FadeClolor, NoFadeColor);
		}
	}

	public void OnCrossSwitch()
	{
		if (CrossfadeEnable)
		{
			Shader.IsKeywordEnabled(FADESTATE);
			Shader.SetGlobalFloat(m_FadeValueID, CrossfadeValue);
		}
	}

	public void OnCrossEnd()
	{
		if (CrossfadeEnable)
		{
			Shader.IsKeywordEnabled(FADESTATE);
			CrossfadeEnable = false;
			Shader.DisableKeyword(FADESTATE);
		}
	}

	[Conditional("Video_Debug")]
	private void Debug(string func, string content)
	{
	}

	[ContextMenu("LogBoundsSize")]
	private void LogBoundsSize()
	{
	}

	[ContextMenu("GetFrameRate")]
	private void GetFrameRate()
	{
	}
}

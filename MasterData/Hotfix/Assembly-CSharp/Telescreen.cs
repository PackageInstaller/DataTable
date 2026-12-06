using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class Telescreen : MonoBehaviour
{
	protected class VideoRef : MonoBehaviour
	{
		private static Dictionary<string, VideoRef> _videoStrPool = new Dictionary<string, VideoRef>();

		private static Dictionary<int, VideoRef> _videoIntPool = new Dictionary<int, VideoRef>();

		public VideoPlayer video;

		private List<Telescreen> _bindScreen = new List<Telescreen>();

		public static VideoRef Get(string url)
		{
			if (!_videoStrPool.TryGetValue(url, out var value))
			{
				GameObject gameObject = new GameObject
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				value = gameObject.AddComponent<VideoRef>();
				value.video = gameObject.AddComponent<VideoPlayer>();
				value.video.playOnAwake = false;
				value.video.source = VideoSource.Url;
				value.video.url = url;
				value.video.renderMode = VideoRenderMode.APIOnly;
				value.video.isLooping = true;
				value.video.Play();
				_videoStrPool.Add(url, value);
			}
			return value;
		}

		public static VideoRef Get(VideoClip clip)
		{
			if (!_videoIntPool.TryGetValue(clip.GetInstanceID(), out var value))
			{
				GameObject gameObject = new GameObject
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				value = gameObject.AddComponent<VideoRef>();
				value.video = gameObject.AddComponent<VideoPlayer>();
				value.video.playOnAwake = false;
				value.video.source = VideoSource.VideoClip;
				value.video.clip = clip;
				value.video.renderMode = VideoRenderMode.APIOnly;
				value.video.isLooping = true;
				value.video.Play();
				_videoIntPool.Add(clip.GetInstanceID(), value);
			}
			return value;
		}

		public void Bind(Telescreen ts)
		{
			if (!_bindScreen.Contains(ts))
			{
				_bindScreen.Add(ts);
			}
		}

		public void Unbind(Telescreen ts)
		{
			if (!_bindScreen.Remove(ts) || _bindScreen.Count != 0)
			{
				return;
			}
			if (video.source == VideoSource.Url)
			{
				_videoStrPool.Remove(video.url);
			}
			else
			{
				int num = 0;
				foreach (KeyValuePair<int, VideoRef> item in _videoIntPool)
				{
					if (item.Value == this)
					{
						num = item.Key;
					}
				}
				if (num != 0)
				{
					_videoIntPool.Remove(num);
				}
			}
			video.Pause();
			UnityEngine.Object.Destroy(gameObject);
		}

		public void CheckVisible()
		{
			bool flag = false;
			for (int i = 0; i < _bindScreen.Count; i++)
			{
				if (_bindScreen.get_Item(i).Visible)
				{
					flag = true;
					break;
				}
			}
			if (!(video != null))
			{
				return;
			}
			if (flag)
			{
				if (!video.isPlaying)
				{
					video.Play();
				}
			}
			else if (video.isPlaying)
			{
				video.Stop();
			}
		}

		private void Awake()
		{
			video = gameObject.AddComponent<VideoPlayer>();
		}
	}

	public delegate VideoClip VideoClipLoader(string path);

	public static Func<string, VideoClip> VideoClipLoadHandler;

	public static Action<Telescreen> AwakeNotifyHandler;

	public static Action<Telescreen> DestroyNotifyHandler;

	public string url;

	public string path;

	protected VideoRef _ref;

	protected VideoClip _clip;

	protected Texture _tex;

	public bool Visible { get; private set; } = true;

	public void Refresh()
	{
		VideoRef videoRef = null;
		if (!string.IsNullOrEmpty(url))
		{
			videoRef = VideoRef.Get(url);
		}
		else if (!string.IsNullOrEmpty(path))
		{
			_clip = LoadClip(path);
			if (_clip != null)
			{
				videoRef = VideoRef.Get(_clip);
			}
		}
		if (_ref != videoRef)
		{
			if (_ref != null)
			{
				_ref.Unbind(this);
			}
			_ref = videoRef;
			_tex = null;
		}
		if (_ref != null)
		{
			_ref.Bind(this);
		}
	}

	public void PlayUrl(string newUrl)
	{
		if (_ref != null)
		{
			_ref.Unbind(this);
		}
		url = newUrl;
		path = null;
		Refresh();
		if (_ref != null && _ref.video.canSetTime)
		{
			_ref.video.time = 0.0;
			_ref.video.Play();
		}
	}

	public void Play(string resPath)
	{
		if (_ref != null)
		{
			_ref.Unbind(this);
		}
		url = null;
		path = resPath;
		Refresh();
		if (_ref != null && _ref.video.canSetTime)
		{
			_ref.video.time = 0.0;
			_ref.video.Play();
		}
	}

	public void Stop()
	{
		if (_ref != null)
		{
			_ref.video.Stop();
		}
	}

	private void Awake()
	{
		AwakeNotifyHandler?.Invoke(this);
		Refresh();
	}

	private void OnDestroy()
	{
		if (_ref != null)
		{
			_ref.Unbind(this);
		}
		DestroyNotifyHandler?.Invoke(this);
	}

	private void Update()
	{
		if (!(_tex == null) || !(_ref != null))
		{
			return;
		}
		_tex = _ref.video.texture;
		if (_tex != null)
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				component.material.mainTexture = _tex;
			}
		}
	}

	private void OnBecameInvisible()
	{
		Visible = false;
		if (_ref != null)
		{
			_ref.CheckVisible();
		}
	}

	private void OnBecameVisible()
	{
		Visible = true;
		if (_ref != null)
		{
			_ref.CheckVisible();
		}
	}

	private VideoClip LoadClip(string resPath)
	{
		if (VideoClipLoadHandler == null)
		{
			return Resources.Load<VideoClip>(resPath);
		}
		return VideoClipLoadHandler(resPath);
	}
}

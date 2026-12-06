using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class AudioManager
{
	private static float _audioBackgroundVolumns = 1f;

	private static float _audioEffectVolumns = 1f;

	private static float _audioHeroVoiceVolumns = 1f;

	private static List<string> _audioClipList = new List<string> { "DEMO_BGM_game_001.mp3" };

	private static Dictionary<string, AudioClip> _dicAudioClipLib;

	private static AudioSource _audioSource_BackgroundAudio;

	private static AudioSource _audioSource_Effect;

	private static AudioSource _audioSource_HeroVoice;

	private static AudioManager _instance = null;

	public static bool EnableBGM
	{
		get
		{
			string value = Cookie.GetPublic("EnableBGM");
			if (string.IsNullOrEmpty(value))
			{
				return true;
			}
			return bool.Parse(value);
		}
		set
		{
			Cookie.SetPublic("EnableBGM", value.ToString());
		}
	}

	public static bool EnableEffect
	{
		get
		{
			string value = Cookie.GetPublic("EnableEffect");
			if (string.IsNullOrEmpty(value))
			{
				return true;
			}
			return bool.Parse(value);
		}
		set
		{
			Cookie.SetPublic("EnableEffect", value.ToString());
		}
	}

	public static bool EnableHeroVoice
	{
		get
		{
			string value = Cookie.GetPublic("EnableHeroVoice");
			if (string.IsNullOrEmpty(value))
			{
				return true;
			}
			return bool.Parse(value);
		}
		set
		{
			Cookie.SetPublic("EnableHeroVoice", value.ToString());
		}
	}

	public AudioManager()
	{
		_dicAudioClipLib = new Dictionary<string, AudioClip>();
		int i;
		for (i = 0; i < _audioClipList.Count; i++)
		{
			LoadClipAsync(_audioClipList.get_Item(i), (AudioClip clip) =>
			{
				if (clip == null)
				{
					Debug.LogError("音效路径配置错误: " + _audioClipList.get_Item(i));
				}
				else
				{
					_dicAudioClipLib.Add(clip.name, clip);
				}
			});
		}
		_audioSource_BackgroundAudio = new AudioSource();
		_audioSource_Effect = new AudioSource();
		_audioSource_HeroVoice = new AudioSource();
	}

	public static AudioManager GetInstance()
	{
		if (_instance == null)
		{
			_instance = new AudioManager();
		}
		return _instance;
	}

	public static void PlayBackground(AudioClip audioClip)
	{
		if (!(_audioSource_BackgroundAudio.clip == audioClip))
		{
			_audioSource_BackgroundAudio.volume = _audioBackgroundVolumns;
			if ((bool)audioClip)
			{
				_audioSource_BackgroundAudio.loop = true;
				_audioSource_BackgroundAudio.clip = audioClip;
				_audioSource_BackgroundAudio.Play();
			}
			else
			{
				Debug.LogWarning("[AudioManager.cs/PlayBackground()] audioClip==null !");
			}
		}
	}

	public static void PlayBackground(string strAudioName)
	{
		if (!string.IsNullOrEmpty(strAudioName))
		{
			PlayBackground(_dicAudioClipLib.get_Item(strAudioName));
		}
		else
		{
			Debug.LogWarning("[AudioManager.cs/PlayBackground()] strAudioName==null !");
		}
	}

	public static void PlayAudioEffect(AudioClip audioClip)
	{
		_audioSource_Effect.volume = _audioEffectVolumns;
		if ((bool)audioClip)
		{
			_audioSource_Effect.clip = audioClip;
			_audioSource_Effect.Play();
		}
		else
		{
			Debug.LogWarning("[AudioManager.cs/PlayAudioEffectA()] audioClip==null ! Please Check! ");
		}
	}

	public static void PlayAudioEffectA(string strAudioEffctName)
	{
		if (!string.IsNullOrEmpty(strAudioEffctName))
		{
			PlayAudioEffect(_dicAudioClipLib.get_Item(strAudioEffctName));
		}
		else
		{
			Debug.LogWarning("[AudioManager.cs/PlayAudioEffectA()] strAudioEffctName==null ! Please Check! ");
		}
	}

	public static void PlayAudioHeroVoice(AudioClip audioClip)
	{
		_audioSource_HeroVoice.volume = _audioHeroVoiceVolumns;
		if ((bool)audioClip)
		{
			_audioSource_HeroVoice.clip = audioClip;
			_audioSource_HeroVoice.Play();
		}
		else
		{
			Debug.LogWarning("[AudioManager.cs/PlayAudioEffectB()] audioClip==null ! Please Check! ");
		}
	}

	public static void PlayAudioHeroVoice(string strAudioEffctName)
	{
		if (!string.IsNullOrEmpty(strAudioEffctName))
		{
			PlayAudioHeroVoice(_dicAudioClipLib.get_Item(strAudioEffctName));
		}
		else
		{
			Debug.LogWarning("[AudioManager.cs/PlayAudioEffectB()] strAudioEffctName==null ! Please Check! ");
		}
	}

	public static void AddClipAndPlay(string path)
	{
		LoadClipAsync(path, (AudioClip clip) =>
		{
			if (clip == null)
			{
				Debug.LogError("音效路径配置错误: " + path);
			}
			else
			{
				_dicAudioClipLib.Add(clip.name, clip);
				PlayAudioEffect(clip);
			}
		});
	}

	public static void LoadClipAsync(string path, Action<AudioClip> callback)
	{
		if (!Path.HasExtension(path))
		{
			if (string.IsNullOrEmpty(path))
			{
				callback(null);
				return;
			}
			path += ".asset";
		}
		else
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			if (string.IsNullOrEmpty(fileNameWithoutExtension) || fileNameWithoutExtension == "0")
			{
				callback(null);
				return;
			}
		}
		WMResources.LoadAsync(path, typeof(AudioClip), (UnityEngine.Object res) =>
		{
			if (res == null)
			{
				Debug.LogError("BAudioClip资源加载失败：Path: " + path);
			}
			else
			{
				AudioClip audioClip = res as AudioClip;
				if (audioClip != null)
				{
					callback(audioClip);
				}
				else
				{
					Debug.LogError("BAudioClip资源加载失败：资源不存在 or Clip设置为空引用！ Path: " + path);
				}
			}
		});
	}
}

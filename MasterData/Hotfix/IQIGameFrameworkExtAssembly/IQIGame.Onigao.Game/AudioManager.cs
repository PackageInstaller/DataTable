using System;
using System.Collections.Generic;
using CriWare;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class AudioManager : FrameMonoModule
{
	private const string AcfFileName = "soultide2sound.acf";

	private const string AudioVolumeBgm = "AudioVolume_Bgm";

	private const string AudioVolumeSfx = "AudioVolume_Sfx";

	private const string AudioVolumeVoice = "AudioVolume_Voice";

	public static readonly IReadOnlyDictionary<AudioVolumeType, string> AudioCategoryMapping = new Dictionary<AudioVolumeType, string>
	{
		{
			AudioVolumeType.Bgm,
			"Music"
		},
		{
			AudioVolumeType.Sfx,
			"SFX"
		},
		{
			AudioVolumeType.Voice,
			"Voice"
		}
	};

	private static int s_BgmIdGen;

	private CriAtom m_criAtom;

	private Dictionary<AudioSourceType, CriAudioSource> m_sourceDic = new Dictionary<AudioSourceType, CriAudioSource>();

	private Dictionary<int, HashSet<CriAudioSource>> m_entitySouceMap = new Dictionary<int, HashSet<CriAudioSource>>();

	private float m_entityVolumeAmplification = 1f;

	private CriAtomExStandardVoicePool m_bgmVoicePool;

	private Dictionary<AudioPlayback, bool> m_playbackDic = new Dictionary<AudioPlayback, bool>();

	private HashSet<AudioPlayback> m_toBeRemovedPlayback = new HashSet<AudioPlayback>();

	private HashSet<AudioPlayback> m_toBeRemovedPlayback1 = new HashSet<AudioPlayback>();

	private List<AudioPlayback> _waitFadeoutList = new List<AudioPlayback>();

	private List<BGMCidInstanceId> _bgmList = new List<BGMCidInstanceId>();

	private Dictionary<string, int> _playingSheetDict = new Dictionary<string, int>();

	private Dictionary<string, int> _retainedCueSheets = new Dictionary<string, int>();

	private HashSet<string> _pendingRemoveCueSheets = new HashSet<string>();

	private static CriAtomListener _atomListenerInstance;

	public static TableVisitorAudio TableVisitorAudio { get; set; }

	public static CriAtomListener AtomListenerInstance
	{
		get
		{
			if (_atomListenerInstance == null)
			{
				_atomListenerInstance = UnityEngine.Object.FindObjectOfType<CriAtomListener>();
			}
			return _atomListenerInstance;
		}
	}

	public event OnBgmChanged onBgmChanged;

	protected override void OnEnterGame()
	{
	}

	protected override void OnInit()
	{
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
		GameObject gameObject = new GameObject("CRIWARE");
		GameObject gameObject2 = new GameObject("SourceRoot");
		gameObject2.transform.SetParent(gameObject.transform);
		gameObject.SetActive(value: false);
		CriAtom criAtom = gameObject.AddComponent<CriAtom>();
		criAtom.dontDestroyOnLoad = true;
		criAtom.acfFile = FrameworkPath.GetAudioFilePath("soultide2sound.acf", out var _);
		m_criAtom = criAtom;
		GameObject gameObject3 = new GameObject("CriWareErrorHandler");
		gameObject3.transform.SetParent(gameObject.transform);
		gameObject3.AddComponent<CriWareErrorHandler>().dontDestroyOnLoad = false;
		GameObject gameObject4 = new GameObject("CriWareInitializer");
		gameObject4.transform.SetParent(gameObject.transform);
		CriWareInitializer criWareInitializer = gameObject4.AddComponent<CriWareInitializer>();
		criWareInitializer.fileSystemConfig.numberOfLoaders = 64;
		criWareInitializer.fileSystemConfig.numberOfBinders = 16;
		criWareInitializer.atomConfig.maxVirtualVoices = 64;
		criWareInitializer.atomConfig.maxBuses = 16;
		criWareInitializer.atomConfig.maxCategories = 32;
		foreach (AudioSourceType value in Enum.GetValues(typeof(AudioSourceType)))
		{
			if (value != AudioSourceType.None && value != AudioSourceType.Entity)
			{
				GameObject gameObject5 = new GameObject(value.ToString());
				gameObject5.transform.SetParent(gameObject2.transform);
				CriAudioSource criAudioSource = AddAudioSource(gameObject5);
				criAudioSource.SetVolume(1f);
				criAudioSource.Source.use3dPositioning = false;
				m_sourceDic.Add(value, criAudioSource);
				if ((uint)(value - 1) > 3u)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
		}
		gameObject.SetActive(value: true);
		int numVoices = 20;
		int maxChannels = 2;
		int maxSamplingRate = 112000;
		bool streamingFlag = true;
		uint identifier = 100u;
		m_bgmVoicePool = new CriAtomExStandardVoicePool(numVoices, maxChannels, maxSamplingRate, streamingFlag, identifier);
		m_sourceDic.get_Item(AudioSourceType.BgmSource).Source.player.SetVoicePoolIdentifier(m_bgmVoicePool.identifier);
	}

	protected override void OnShutdown()
	{
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
	}

	protected virtual void OnUpdate(float deltaTime, float unscaleDeltaTime)
	{
		foreach (KeyValuePair<AudioPlayback, bool> item in m_playbackDic)
		{
			AudioPlayback key = item.Key;
			if (key.isRemoved)
			{
				m_toBeRemovedPlayback.Add(key);
			}
		}
		for (int i = 0; i < _waitFadeoutList.Count; i++)
		{
			AudioPlayback audioPlayback = _waitFadeoutList.get_Item(i);
			if (audioPlayback.isRemoved)
			{
				m_toBeRemovedPlayback.Add(audioPlayback);
			}
		}
		foreach (AudioPlayback item2 in m_toBeRemovedPlayback)
		{
			if (_waitFadeoutList.Remove(item2) || m_playbackDic.Remove(item2))
			{
				item2.InvokeComplete();
				ReleasePlayback(item2);
			}
		}
		m_toBeRemovedPlayback.Clear();
		UpdatePendingCueSheetRemovals();
	}

	private CriAudioSource AddAudioSource(GameObject go, CriAudioSource.AudioType type = CriAudioSource.AudioType.Default)
	{
		return new CriAudioSource(go.AddComponent<CriAtomSource>(), type);
	}

	public CriAudioSource AddAudioSourceOnEntity(GameObject go, CriAudioSource.AudioType type = CriAudioSource.AudioType.Default)
	{
		if (go == null)
		{
			LogGame.LogError("go is null");
			return null;
		}
		CriAudioSource criAudioSource = AddAudioSource(go, type);
		criAudioSource.SetVolumeAmplification(m_entityVolumeAmplification);
		int instanceID = go.GetInstanceID();
		if (!m_entitySouceMap.TryGetValue(instanceID, out var value))
		{
			value = new HashSet<CriAudioSource>();
			m_entitySouceMap.Add(instanceID, value);
		}
		if (!value.Add(criAudioSource))
		{
			LogGame.LogError("重复添加音效组件，gameObje.name: " + go.name);
		}
		return criAudioSource;
	}

	public IReadOnlyCollection<CriAudioSource> GetAudioSourcesOnEntity(GameObject go)
	{
		if (m_entitySouceMap.TryGetValue(go.GetInstanceID(), out var value))
		{
			return value;
		}
		return null;
	}

	public CriAudioSource GetAudioSourcesOnEntity(GameObject go, CriAudioSource.AudioType type)
	{
		if (m_entitySouceMap.TryGetValue(go.GetInstanceID(), out var value))
		{
			foreach (CriAudioSource item in value)
			{
				if (item.type == type)
				{
					return item;
				}
			}
		}
		return null;
	}

	public void RemoveEntityAudioSource(GameObject go)
	{
		int instanceID = go.GetInstanceID();
		if (m_entitySouceMap.TryGetValue(instanceID, out var value))
		{
			value.Clear();
			m_entitySouceMap.Remove(instanceID);
		}
	}

	public CriAudioSource GetAudioSource(AudioSourceType sourceType)
	{
		if (m_sourceDic.TryGetValue(sourceType, out var value))
		{
			return value;
		}
		return null;
	}

	public CriAtomCueSheet GetOrAddCueSheet(string cueSheetName, AudioSourceType sourceType)
	{
		CriAtomCueSheet criAtomCueSheet = CriAtom.GetCueSheet(cueSheetName);
		if (criAtomCueSheet == null)
		{
			string audioAcbFilePath = FrameworkPath.GetAudioAcbFilePath(cueSheetName, sourceType, out var _);
			string audioAwbFilePath = FrameworkPath.GetAudioAwbFilePath(cueSheetName, sourceType, out var isPersistentPath2);
			audioAwbFilePath = CheckAudioFilePath(audioAcbFilePath, cueSheetName, isPersistentPath2, audioAwbFilePath);
			criAtomCueSheet = CriAtom.AddCueSheet(cueSheetName, audioAcbFilePath, audioAwbFilePath);
		}
		return criAtomCueSheet;
	}

	public AudioPlayback PlayAudio(string cueName, string cueSheetName, AudioSourceType sourceType, bool ignoreSameBgm = true)
	{
		if (m_sourceDic.TryGetValue(sourceType, out var value))
		{
			GetOrAddCueSheet(cueSheetName, sourceType);
			switch (sourceType)
			{
			case AudioSourceType.BgmSource:
				if (value.Source.cueName != cueName || value.Source.cueSheet != cueSheetName || !ignoreSameBgm)
				{
					FadeoutBgm(value);
				}
				else if (value.Source.status == CriAtomSourceBase.Status.Playing)
				{
					AudioPlayback playback = GetPlayback(value.Source);
					if (playback != null && !playback.isRemoved)
					{
						return null;
					}
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case AudioSourceType.SfxSource:
			case AudioSourceType.LoopSource:
			case AudioSourceType.VoiceSource:
				break;
			}
			return value.PlayAudio(cueName, cueSheetName, sourceType);
		}
		LogGame.LogError($"音效管理器默认播放器不支持类型：{sourceType}");
		return null;
	}

	public AudioPlayback PlayAudioWithLabel(string cueName, string cueSheetName, AudioSourceType sourceType, string selector, string label, int startTimeMilliSec, bool ignoreSameBgm = true, int block = 0)
	{
		if (m_sourceDic.TryGetValue(sourceType, out var value))
		{
			GetOrAddCueSheet(cueSheetName, sourceType);
			switch (sourceType)
			{
			case AudioSourceType.BgmSource:
			{
				if (!(value.Source.cueName == cueName) || !(value.Source.cueSheet == cueSheetName) || !ignoreSameBgm)
				{
					FadeoutBgm(value);
					break;
				}
				AudioPlayback playback = GetPlayback(value.Source);
				if (playback == null || playback.isRemoved)
				{
					break;
				}
				playback.SetNextBlockIndex(block);
				if (value.Source.status != CriAtomSourceBase.Status.Playing)
				{
					break;
				}
				if (string.IsNullOrEmpty(selector) || string.IsNullOrEmpty(label))
				{
					return null;
				}
				value.SetSelectorLabel(selector, label);
				return playback;
			}
			default:
				throw new ArgumentOutOfRangeException();
			case AudioSourceType.SfxSource:
			case AudioSourceType.LoopSource:
			case AudioSourceType.VoiceSource:
				break;
			}
			return value.PlayAudioWithLabel(cueName, cueSheetName, sourceType, selector, label, startTimeMilliSec, block);
		}
		LogGame.LogError($"音效管理器默认播放器不支持类型：{sourceType}");
		return null;
	}

	public AudioPlayback PlayAudioById(int audioId, bool ignoreSameBgm = true)
	{
		return PlayAudioById(audioId, 0, ignoreSameBgm);
	}

	public AudioPlayback PlayAudioById(int audioId, int startTimeMilliSec, bool ignoreSameBgm = true)
	{
		if (!TableVisitorAudio(audioId, out var cueName, out var sheetName, out var AudioSourceType, out var selector, out var label, out var block))
		{
			return null;
		}
		return PlayAudioWithLabel(cueName, sheetName, AudioSourceType, selector, label, startTimeMilliSec, ignoreSameBgm, block);
	}

	public AudioPlayback PlayAudioByIdAndCheckType(int audioId, AudioSourceType targetType, bool ignoreSameBgm = true)
	{
		if (!TableVisitorAudio(audioId, out var cueName, out var sheetName, out var AudioSourceType, out var selector, out var label, out var block))
		{
			return null;
		}
		if (targetType != AudioSourceType)
		{
			LogGame.LogError($"AudioSourceType not match, audioId:{audioId}, targetType:{targetType}, audioSourceType:{AudioSourceType}");
			return null;
		}
		return PlayAudioWithLabel(cueName, sheetName, AudioSourceType, selector, label, 0, ignoreSameBgm, block);
	}

	private void FadeoutBgm(CriAudioSource source)
	{
		source.ReleaseSource();
	}

	private void FadeoutCurBgm()
	{
		if (m_sourceDic.TryGetValue(AudioSourceType.BgmSource, out var value))
		{
			value.ReleaseSource();
		}
	}

	public string CheckAudioFilePath(string acbPath, string cueSheetName, bool awbInPersistent, string awbPath)
	{
		return awbPath;
	}

	public void StopAudioByBack(AudioPlayback audioPlayback)
	{
		if (audioPlayback == null)
		{
			LogGame.LogWarning("StopAudioByBack : audioPlayback is null");
		}
		else
		{
			ReleasePlaybackFromPlayCache(audioPlayback);
		}
	}

	public void StopAllAudio()
	{
		foreach (KeyValuePair<AudioPlayback, bool> item in m_playbackDic)
		{
			m_toBeRemovedPlayback1.Add(item.Key);
		}
		foreach (AudioPlayback waitFadeout in _waitFadeoutList)
		{
			m_toBeRemovedPlayback1.Add(waitFadeout);
		}
		foreach (AudioPlayback item2 in m_toBeRemovedPlayback1)
		{
			if (_waitFadeoutList.Remove(item2) || m_playbackDic.Remove(item2))
			{
				ReleasePlayback(item2);
			}
		}
		m_toBeRemovedPlayback1.Clear();
	}

	public void PauseSource(AudioSourceType sourceType, bool pause)
	{
		if (m_sourceDic.TryGetValue(sourceType, out var value))
		{
			value.PauseSource(pause);
		}
	}

	public void PauseAudioBack(AudioPlayback audioPlayback, bool pause)
	{
		audioPlayback.Pause(pause);
	}

	public void SetVolume(AudioVolumeType volumeType, float volume)
	{
		volume = Mathf.Clamp(volume, 0f, 1f);
		CriAtomExCategory.SetVolume(AudioCategoryMapping.get_Item(volumeType), volume);
	}

	public float GetVolume(AudioVolumeType volumeType)
	{
		return CriAtomExCategory.GetVolume(AudioCategoryMapping.get_Item(volumeType));
	}

	public void SetMute(AudioVolumeType volumeType, bool mute)
	{
		CriAtomExCategory.Mute(AudioCategoryMapping.get_Item(volumeType), mute);
	}

	public bool IsMute(AudioVolumeType volumeType)
	{
		return CriAtomExCategory.IsMuted(AudioCategoryMapping.get_Item(volumeType));
	}

	private string GetVolumePrefId(AudioVolumeType volumeType)
	{
		return volumeType switch
		{
			AudioVolumeType.Bgm => "AudioVolume_Bgm", 
			AudioVolumeType.Sfx => "AudioVolume_Sfx", 
			AudioVolumeType.Voice => "AudioVolume_Voice", 
			_ => throw new ArgumentOutOfRangeException("volumeType", volumeType, null), 
		};
	}

	internal void RetainCueSheet(string cueSheet)
	{
		_retainedCueSheets.TryGetValue(cueSheet, out var value);
		_retainedCueSheets.set_Item(cueSheet, value + 1);
	}

	internal void ReleaseCueSheet(string cueSheet, bool removeWhenUnused)
	{
		if (_retainedCueSheets.TryGetValue(cueSheet, out var value))
		{
			if (value > 1)
			{
				_retainedCueSheets.set_Item(cueSheet, value - 1);
			}
			else
			{
				_retainedCueSheets.Remove(cueSheet);
			}
			if (removeWhenUnused)
			{
				RemoveCueSheet(cueSheet);
			}
			else if (_pendingRemoveCueSheets.Contains(cueSheet) && TryRemoveCueSheet(cueSheet))
			{
				_pendingRemoveCueSheets.Remove(cueSheet);
			}
		}
	}

	public void RemoveCueSheet(string cueSheet)
	{
		if (TryRemoveCueSheet(cueSheet))
		{
			_pendingRemoveCueSheets.Remove(cueSheet);
		}
		else
		{
			_pendingRemoveCueSheets.Add(cueSheet);
		}
	}

	private bool TryRemoveCueSheet(string cueSheet)
	{
		if (_playingSheetDict.ContainsKey(cueSheet) || _retainedCueSheets.ContainsKey(cueSheet))
		{
			return false;
		}
		CriAtomCueSheet cueSheet2 = CriAtom.GetCueSheet(cueSheet);
		if (cueSheet2?.acb != null && cueSheet2.acb.isAvailable && !cueSheet2.acb.IsReadyToRelease())
		{
			return false;
		}
		CriAtom.RemoveCueSheet(cueSheet);
		return true;
	}

	private void UpdatePendingCueSheetRemovals()
	{
		if (_pendingRemoveCueSheets.Count == 0)
		{
			return;
		}
		List<string> list = ListPool<string>.Get();
		foreach (string pendingRemoveCueSheet in _pendingRemoveCueSheets)
		{
			if (TryRemoveCueSheet(pendingRemoveCueSheet))
			{
				list.Add(pendingRemoveCueSheet);
			}
		}
		foreach (string item in list)
		{
			_pendingRemoveCueSheets.Remove(item);
		}
		ListPool<string>.Put(list);
	}

	public void RemoveCueSheetsWithPrefix(string prefix)
	{
		List<string> list = ListPool<string>.Get();
		for (int i = 0; i < m_criAtom.cueSheets.Length; i++)
		{
			CriAtomCueSheet criAtomCueSheet = m_criAtom.cueSheets[i];
			if (criAtomCueSheet.name.StartsWith(prefix))
			{
				list.Add(criAtomCueSheet.name);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			RemoveCueSheet(list.get_Item(j));
		}
		ListPool<string>.Put(list);
	}

	public AudioPlayback AddBgm(int audioId)
	{
		int instanceId;
		return AddBgm(audioId, out instanceId);
	}

	public AudioPlayback AddBgm(int audioId, out int instanceId, int startTimeMilliSec = 0, bool ignoreSameBgm = true)
	{
		if (!CheckBgm(audioId))
		{
			instanceId = 0;
			return null;
		}
		int num = 0;
		if (_bgmList.Count > 0)
		{
			List<BGMCidInstanceId> bgmList = _bgmList;
			int index = bgmList.Count - 1;
			num = bgmList.get_Item(index).instanceId;
		}
		long playTimeOfStop = 0L;
		if (onBgmChanged != null && num != 0 && m_sourceDic.TryGetValue(AudioSourceType.BgmSource, out var value))
		{
			playTimeOfStop = value.Source.player?.GetTime() ?? 0;
		}
		instanceId = ++s_BgmIdGen;
		_bgmList.Add(new BGMCidInstanceId(audioId, instanceId));
		AudioPlayback audioPlayback = PlayAudioById(audioId, startTimeMilliSec, ignoreSameBgm);
		onBgmChanged?.Invoke(num, playTimeOfStop, instanceId, audioId, audioPlayback);
		return audioPlayback;
	}

	public bool SwitchBgm(int audioId, int startTimeMilliSec = 0)
	{
		if (!CheckBgm(audioId))
		{
			return false;
		}
		int num = 0;
		if (_bgmList.Count > 0)
		{
			List<BGMCidInstanceId> bgmList = _bgmList;
			int index = bgmList.Count - 1;
			num = bgmList.get_Item(index).instanceId;
			_bgmList.RemoveAt(_bgmList.Count - 1);
		}
		long playTimeOfStop = 0L;
		if (onBgmChanged != null && num != 0 && m_sourceDic.TryGetValue(AudioSourceType.BgmSource, out var value))
		{
			playTimeOfStop = value.Source.player?.GetTime() ?? 0;
		}
		int num2 = ++s_BgmIdGen;
		_bgmList.Add(new BGMCidInstanceId(audioId, num2));
		AudioPlayback nextPlayback = PlayAudioById(audioId, startTimeMilliSec);
		onBgmChanged?.Invoke(num, playTimeOfStop, num2, audioId, nextPlayback);
		return true;
	}

	public void PopBGM()
	{
		if (_bgmList.Count > 0)
		{
			List<BGMCidInstanceId> bgmList = _bgmList;
			int index = bgmList.Count - 1;
			RemoveBgm(bgmList.get_Item(index).cid);
		}
	}

	public void RemoveBgm(int audioId)
	{
		if (_bgmList.Count <= 0)
		{
			return;
		}
		List<BGMCidInstanceId> bgmList = _bgmList;
		int index = bgmList.Count - 1;
		BGMCidInstanceId bGMCidInstanceId = bgmList.get_Item(index);
		if (bGMCidInstanceId.cid == audioId)
		{
			long playTimeOfStop = 0L;
			if (onBgmChanged != null && m_sourceDic.TryGetValue(AudioSourceType.BgmSource, out var value))
			{
				playTimeOfStop = value.Source.player?.GetTime() ?? 0;
			}
			_bgmList.RemoveAt(_bgmList.Count - 1);
			if (_bgmList.Count > 0)
			{
				List<BGMCidInstanceId> bgmList2 = _bgmList;
				index = bgmList2.Count - 1;
				BGMCidInstanceId bGMCidInstanceId2 = bgmList2.get_Item(index);
				AudioPlayback nextPlayback = PlayAudioById(bGMCidInstanceId2.cid);
				onBgmChanged?.Invoke(bGMCidInstanceId.instanceId, playTimeOfStop, bGMCidInstanceId2.instanceId, bGMCidInstanceId2.cid, nextPlayback);
			}
			else
			{
				FadeoutCurBgm();
				onBgmChanged?.Invoke(bGMCidInstanceId.instanceId, playTimeOfStop, 0, 0, null);
			}
			return;
		}
		for (int i = 0; i < _bgmList.Count; i++)
		{
			int index2 = _bgmList.Count - 1 - i;
			if (_bgmList.get_Item(index2).cid == audioId)
			{
				_bgmList.RemoveAt(index2);
				break;
			}
		}
	}

	private bool CheckBgm(int audioId)
	{
		TableVisitorAudio(audioId, out var _, out var _, out var AudioSourceType, out var _, out var _, out var _);
		return AudioSourceType == AudioSourceType.BgmSource;
	}

	public void AddPlayback(AudioPlayback pb)
	{
		if (_playingSheetDict.TryGetValue(pb.cueSheet, out var value))
		{
			_playingSheetDict.set_Item(pb.cueSheet, value + 1);
		}
		else
		{
			_playingSheetDict.Add(pb.cueSheet, 1);
		}
		m_playbackDic.Add(pb, value: true);
	}

	private void ReleasePlaybackFromPlayCache(AudioPlayback playback)
	{
		if (m_playbackDic.Remove(playback))
		{
			ReleasePlayback(playback);
		}
	}

	private void ReleasePlayback(AudioPlayback playback)
	{
		string cueSheet = playback.cueSheet;
		ClassPool.Put(playback);
		if (_playingSheetDict.TryGetValue(cueSheet, out var value))
		{
			int num = value - 1;
			if (num > 0)
			{
				_playingSheetDict.set_Item(cueSheet, num);
				return;
			}
			_playingSheetDict.Remove(cueSheet);
			RemoveCueSheet(cueSheet);
		}
	}

	public void RemovePlayBack(CriAtomSource source)
	{
		int instanceID = source.GetInstanceID();
		foreach (KeyValuePair<AudioPlayback, bool> item in m_playbackDic)
		{
			if (item.Key.criAtomSourceInstanceId == instanceID)
			{
				m_toBeRemovedPlayback1.Add(item.Key);
			}
		}
		foreach (AudioPlayback item2 in m_toBeRemovedPlayback1)
		{
			ReleasePlaybackFromPlayCache(item2);
		}
		m_toBeRemovedPlayback1.Clear();
	}

	public void WaitFadeout(AudioPlayback playback)
	{
		if (m_playbackDic.Remove(playback))
		{
			_waitFadeoutList.Add(playback);
		}
	}

	public AudioPlayback GetPlayback(CriAtomSource source)
	{
		foreach (var (audioPlayback2, _) in m_playbackDic)
		{
			if (audioPlayback2.criAtomSourceInstanceId == source.GetInstanceID() && !audioPlayback2.isRemoved)
			{
				return audioPlayback2;
			}
		}
		return null;
	}

	public void SetSourceSelectorLabel(AudioSourceType sourceType, string selector, string label)
	{
		if (m_sourceDic.TryGetValue(sourceType, out var value))
		{
			value.SetSelectorLabel(selector, label);
		}
	}

	public void SetSourceSelectorLabel(int sourceType, string selector, string label)
	{
		SetSourceSelectorLabel((AudioSourceType)sourceType, selector, label);
	}

	public void SetSourceAisacControl(AudioSourceType sourceType, string controlName, float value)
	{
		if (m_sourceDic.TryGetValue(sourceType, out var value2))
		{
			value2.SetAisacControl(controlName, value);
		}
	}

	public void SetSourceAisacControl(int sourceType, string controlName, float value)
	{
		SetSourceAisacControl((AudioSourceType)sourceType, controlName, value);
	}

	public long GetAudioPlayedTime(AudioPlayback audioPlayback)
	{
		if (audioPlayback.isInit)
		{
			return audioPlayback.GetPlayedTime();
		}
		Debug.LogWarning("can't get audioPlayback's play duration");
		return 0L;
	}

	public long GetAudioLength(string sheetName, string cueName)
	{
		CriAtomExAcb acb = CriAtom.GetAcb(sheetName);
		if (acb != null && acb.GetCueInfo(cueName, out var info))
		{
			return info.length;
		}
		LogGame.LogWarning("can't get cue's length with sheetName:" + sheetName + " cueName:" + cueName);
		return 1L;
	}

	public float GetAudioPeriodSec(string sheetName, string cueName)
	{
		CriAtomExAcb acb = CriAtom.GetAcb(sheetName);
		if (acb == null)
		{
			LogGame.LogError("can't get acb with sheetName:" + sheetName + " cueName:" + cueName);
			return 0f;
		}
		if (acb.GetWaveFormInfo(cueName, out var info))
		{
			return (float)info.numSamples / (float)info.samplingRate;
		}
		LogGame.LogWarning("can't get cue's period time with sheetName:" + sheetName + " cueName:" + cueName);
		return 1f;
	}

	public void SetVolumeAmplification(AudioSourceType type, float amplification)
	{
		switch (type)
		{
		case AudioSourceType.BgmSource:
		case AudioSourceType.SfxSource:
		case AudioSourceType.LoopSource:
		case AudioSourceType.VoiceSource:
		{
			if (m_sourceDic.TryGetValue(type, out var value))
			{
				value.SetVolumeAmplification(amplification);
			}
			break;
		}
		case AudioSourceType.Entity:
			m_entityVolumeAmplification = amplification;
			{
				foreach (KeyValuePair<int, HashSet<CriAudioSource>> item in m_entitySouceMap)
				{
					foreach (CriAudioSource item2 in item.Value)
					{
						item2.SetVolumeAmplification(amplification);
					}
				}
				break;
			}
		}
	}
}

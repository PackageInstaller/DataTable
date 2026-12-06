using System;
using System.Collections.Generic;
using Animancer;
using CommonFrameWork;
using CriWare;
using GF2.Message;
using UnityEngine;

public class GFAnimationEvent : MonoBehaviour
{
	private sealed class DarKovAudioPlaybackScope
	{
		public int Token;

		public int LayerIndex;

		public string StateName;

		public AnimancerState State;

		public readonly HashSet<DarKovAudioEventKey> PlayedEvents = new HashSet<DarKovAudioEventKey>();
	}

	private struct DarKovAudioEventInfo
	{
		public int AudioId;

		public string FunctionName;

		public float EventTime;

		public bool IsFiredByAnimator;

		public float Weight;

		public AnimationClip Clip;

		public int ClipInstanceId;

		public int LoopIndex;
	}

	private struct DarKovAudioEventKey(DarKovAudioEventInfo eventInfo) : IEquatable<DarKovAudioEventKey>
	{
		private readonly int _clipInstanceId = eventInfo.ClipInstanceId;

		private readonly string _functionName = eventInfo.FunctionName ?? string.Empty;

		private readonly int _audioId = eventInfo.AudioId;

		private readonly int _eventTimeKey = Mathf.RoundToInt(eventInfo.EventTime * 10000f);

		private readonly int _loopIndex = eventInfo.LoopIndex;

		public bool Equals(DarKovAudioEventKey other)
		{
			if (_clipInstanceId == other._clipInstanceId && _functionName == other._functionName && _audioId == other._audioId && _eventTimeKey == other._eventTimeKey)
			{
				return _loopIndex == other._loopIndex;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is DarKovAudioEventKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ((((17 * 31 + _clipInstanceId) * 31 + ((_functionName != null) ? _functionName.GetHashCode() : 0)) * 31 + _audioId) * 31 + _eventTimeKey) * 31 + _loopIndex;
		}
	}

	private const float DarKovAudioNearZeroWeight = 0.001f;

	private readonly Dictionary<int, DarKovAudioPlaybackScope> _darKovAudioScopesByLayer = new Dictionary<int, DarKovAudioPlaybackScope>();

	private readonly HashSet<DarKovAudioEventKey> _darKovAudioNoScopeEvents = new HashSet<DarKovAudioEventKey>();

	private int _nextDarKovAudioScopeToken;

	private int _darKovAudioNoScopeFrame = -1;

	public int AudioId;

	public int BGMId;

	public bool EnableVolume;

	[Range(0f, 1f)]
	public float AudioBGMVolume = 1f;

	private GameObject mListener;

	public bool IsBeacon;

	public bool DisableAllEvents;

	private int m_FootAudioId;

	private int m_ClothAudioId;

	public bool stopAudioOnDestroy;

	private HashSet<int> _playedCommonAudios = new HashSet<int>();

	private bool _useOwnedVoice;

	private GameObject _voiceOwner;

	private List<CriAtomExPlayback> _ownedVoicePlaybacks;

	public bool useAnimatorTriggerCondition;

	public GFAnimatorTriggerCondition[] triggerConditions;

	public bool muteWhenLoading;

	public uint audioWeaponTypeId;

	public uint[] audioWeaponPartTypeId;

	public uint audioWeaponSkinId;

	public List<uint> audioWeaponPartSkinId;

	private string[] _additionalSelectors;

	private string[] _additionalLabels;

	private string[] _defaultSelectors;

	private string[] _defaultLabels;

	private Animator _animator;

	public int FootAudioId => m_FootAudioId;

	public int ClothAudioId => m_ClothAudioId;

	public uint CurStageCellAudio => StageCeilCurGridCellAudio();

	public void PlayDarKovAudio(AnimationEvent evt)
	{
		if (evt != null)
		{
			int intParameter = evt.intParameter;
			DarKovAudioEventInfo eventInfo = CreateDarKovAudioEventInfo(evt, intParameter);
			if (!TryAcceptDarKovAudioEvent(ref eventInfo, out var scope, out var skipReason))
			{
				DebugDarKovAudioEvent(eventInfo, accepted: false, skipReason, scope);
				return;
			}
			DebugDarKovAudioEvent(eventInfo, accepted: true, "accepted", scope);
			PlayDarKovAcceptedAudio(intParameter);
		}
	}

	private void PlayDarKovAcceptedAudio(int id)
	{
		if (id == -1)
		{
			CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			DebugInfo(id, "PlayDarKovAudio");
			return;
		}
		_playedCommonAudios.Add(id);
		if (JDBOEGLHBBG.IMEHFOJFKKB.KECJHBFEIAG(id))
		{
			JDBOEGLHBBG.IMEHFOJFKKB.NEBBEEDNPEA(gameObject.transform.position, out var HKKNIJAHNPG, out var AGCOPGAODJF);
			CGBMGEDJEOK.GIHGGCIHBLK(id, gameObject, HKKNIJAHNPG, AGCOPGAODJF);
			if ((bool)DebugCenter.Instance)
			{
				DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
			}
			DebugInfo(id, "PlayDarKovAudio");
		}
		else
		{
			JDBOEGLHBBG.IMEHFOJFKKB.BEOFIFDHEOJ((uint)ClothAudioId, out var NAEIFEEIEJA, out var ENBDLNIMJOO);
			CGBMGEDJEOK.GIHGGCIHBLK(id, gameObject, NAEIFEEIEJA, ENBDLNIMJOO);
			if ((bool)DebugCenter.Instance)
			{
				DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
			}
			DebugInfo(id, "PlayDarKovAudio");
		}
	}

	public void RegisterDarKovAudioPlaybackScope(int layerIndex, string stateName, AnimancerState state)
	{
		if (_nextDarKovAudioScopeToken == int.MaxValue)
		{
			_nextDarKovAudioScopeToken = 0;
		}
		_darKovAudioScopesByLayer.set_Item(layerIndex, new DarKovAudioPlaybackScope
		{
			Token = ++_nextDarKovAudioScopeToken,
			LayerIndex = layerIndex,
			StateName = (stateName ?? string.Empty),
			State = state
		});
		_darKovAudioNoScopeEvents.Clear();
	}

	private DarKovAudioEventInfo CreateDarKovAudioEventInfo(AnimationEvent evt, int id)
	{
		DarKovAudioEventInfo result = new DarKovAudioEventInfo
		{
			AudioId = id,
			FunctionName = (evt.functionName ?? string.Empty),
			EventTime = evt.time,
			IsFiredByAnimator = evt.isFiredByAnimator,
			Weight = 1f
		};
		if (evt.isFiredByAnimator)
		{
			AnimatorClipInfo animatorClipInfo = evt.animatorClipInfo;
			result.Clip = animatorClipInfo.clip;
			result.Weight = animatorClipInfo.weight;
			result.ClipInstanceId = ((result.Clip != null) ? result.Clip.GetInstanceID() : 0);
		}
		return result;
	}

	private bool TryAcceptDarKovAudioEvent(ref DarKovAudioEventInfo eventInfo, out DarKovAudioPlaybackScope scope, out string skipReason)
	{
		scope = null;
		if (eventInfo.AudioId == 0)
		{
			skipReason = "audio id is 0";
			return false;
		}
		if (!Application.isPlaying)
		{
			skipReason = "application is not playing";
			return false;
		}
		if (DisableAllEvents)
		{
			skipReason = "animation events are disabled";
			return false;
		}
		if (IsLoadingOpen())
		{
			skipReason = "loading ui is open";
			return false;
		}
		if (eventInfo.IsFiredByAnimator && eventInfo.Weight <= 0.001f)
		{
			skipReason = $"clip weight {eventInfo.Weight:F4} <= {0.001f:F4}";
			return false;
		}
		scope = FindDarKovAudioScope(eventInfo.Clip, out var matchedClipState);
		if (eventInfo.IsFiredByAnimator && _darKovAudioScopesByLayer.Count > 0 && eventInfo.Clip != null && scope == null)
		{
			skipReason = "clip is not in current DarKov playback scope";
			return false;
		}
		eventInfo.LoopIndex = GetDarKovAudioPlaybackLoopIndex(matchedClipState);
		DarKovAudioEventKey item = new DarKovAudioEventKey(eventInfo);
		if (scope != null)
		{
			if (!scope.PlayedEvents.Add(item))
			{
				skipReason = "duplicate event in current playback loop";
				return false;
			}
		}
		else
		{
			int frameCount = Time.frameCount;
			if (_darKovAudioNoScopeFrame != frameCount)
			{
				_darKovAudioNoScopeFrame = frameCount;
				_darKovAudioNoScopeEvents.Clear();
			}
			if (!_darKovAudioNoScopeEvents.Add(item))
			{
				skipReason = "duplicate event without playback scope in same frame";
				return false;
			}
		}
		skipReason = null;
		return true;
	}

	private DarKovAudioPlaybackScope FindDarKovAudioScope(AnimationClip clip, out AnimancerState matchedClipState)
	{
		matchedClipState = null;
		if (clip == null)
		{
			return null;
		}
		foreach (DarKovAudioPlaybackScope value in _darKovAudioScopesByLayer.Values)
		{
			if (value != null && TryFindStateByClip(value.State, clip, out matchedClipState))
			{
				return value;
			}
		}
		return null;
	}

	private bool TryFindStateByClip(AnimancerState state, AnimationClip clip, out AnimancerState matchedClipState)
	{
		matchedClipState = null;
		if (state == null || clip == null)
		{
			return false;
		}
		if (state.Clip == clip)
		{
			matchedClipState = state;
			return true;
		}
		for (int i = 0; i < state.ChildCount; i++)
		{
			if (TryFindStateByClip(state.GetChild(i), clip, out matchedClipState))
			{
				return true;
			}
		}
		return false;
	}

	private int GetDarKovAudioPlaybackLoopIndex(AnimancerState state)
	{
		if (state == null || !state.IsLooping)
		{
			return 0;
		}
		float normalizedTime = state.NormalizedTime;
		if (float.IsNaN(normalizedTime))
		{
			return 0;
		}
		if (normalizedTime >= 2.1474836E+09f)
		{
			return int.MaxValue;
		}
		if (normalizedTime <= -2.1474836E+09f)
		{
			return int.MinValue;
		}
		return Mathf.FloorToInt(normalizedTime);
	}

	private void DebugDarKovAudioEvent(DarKovAudioEventInfo eventInfo, bool accepted, string reason, DarKovAudioPlaybackScope scope)
	{
		if ((bool)DebugCenter.Instance && DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable))
		{
			if (eventInfo.Clip != null)
			{
				_ = eventInfo.Clip.name;
			}
			if (scope != null)
			{
				_ = $"{scope.StateName}@L{scope.LayerIndex}#{scope.Token}/loop{eventInfo.LoopIndex}";
			}
		}
	}

	public void SetVoiceOwner(GameObject owner, bool useOwnedVoice)
	{
		if (useOwnedVoice && !_useOwnedVoice)
		{
			_playedCommonAudios.RemoveWhere((int id) => CGBMGEDJEOK.BIKDKDKMMAF(id, out var BEBFPFAFNNB) && BEBFPFAFNNB == PIHHLFFNOCK.Voice);
		}
		_voiceOwner = owner;
		_useOwnedVoice = useOwnedVoice;
	}

	private void PlayCharacterVoice(string path)
	{
		if (_useOwnedVoice)
		{
			if (_ownedVoicePlaybacks == null)
			{
				_ownedVoicePlaybacks = new List<CriAtomExPlayback>();
			}
			CGBMGEDJEOK.GBHEBPMFKAC(path, _voiceOwner, null, null, OEHIBBCOGFI: false, _ownedVoicePlaybacks);
		}
		else
		{
			CGBMGEDJEOK.BDMJNEDNEBM(path);
		}
	}

	private bool TryPlayCharacterVoice(int id)
	{
		if (!_useOwnedVoice || !CGBMGEDJEOK.BIKDKDKMMAF(id, out var BEBFPFAFNNB) || BEBFPFAFNNB != PIHHLFFNOCK.Voice)
		{
			return false;
		}
		if (_ownedVoicePlaybacks == null)
		{
			_ownedVoicePlaybacks = new List<CriAtomExPlayback>();
		}
		return CGBMGEDJEOK.HEIPLFPIEDA(id, _voiceOwner, null, null, OEHIBBCOGFI: false, _ownedVoicePlaybacks);
	}

	public void Start()
	{
		PlayBGMSound(BGMId);
		if (EnableVolume)
		{
			CriWareAudioController.DCPFMGHBIND(AudioBGMVolume);
		}
		_animator = GetComponent<Animator>();
	}

	private void OnDestroy()
	{
		if (_ownedVoicePlaybacks != null)
		{
			foreach (CriAtomExPlayback ownedVoicePlayback in _ownedVoicePlaybacks)
			{
				ownedVoicePlayback.Stop();
			}
			_ownedVoicePlaybacks.Clear();
		}
		if (!stopAudioOnDestroy)
		{
			return;
		}
		foreach (int playedCommonAudio in _playedCommonAudios)
		{
			CGBMGEDJEOK.BGDBJAEOCMN(playedCommonAudio);
		}
		_playedCommonAudios = null;
	}

	public void PlayAudio(int id)
	{
		if (id == 0 || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		if (id == -1)
		{
			CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			DebugInfo(id, "PlayeAudio");
		}
		else
		{
			if (!Singleton<KOOODOBOGBA>.Instance.JLFPOIIBFIG())
			{
				return;
			}
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(id);
			if (dataById != null)
			{
				switch (dataById.NLCEOGLCJCH)
				{
				case GOOHDNDEOJK.BattleEffect:
					CGBMGEDJEOK.COPHHBFHPJM(dataById.OALBLBHCHJH, gameObject);
					DebugInfo(dataById, "PlayBattleSound");
					break;
				case GOOHDNDEOJK.CharacterVoice:
					PlayCharacterVoice(dataById.OALBLBHCHJH);
					DebugInfo(dataById, "PlayVoice");
					break;
				}
			}
		}
	}

	public void PlayBattleSound(AnimationEvent evt)
	{
		int intParameter = evt.intParameter;
		if (intParameter == 0 || !Application.isPlaying || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		if (intParameter == -1)
		{
			CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			DebugInfo(intParameter, "PlayBattleSound");
		}
		else
		{
			if (!Singleton<KOOODOBOGBA>.Instance.JLFPOIIBFIG())
			{
				return;
			}
			if (useAnimatorTriggerCondition)
			{
				GFAnimatorTriggerCondition[] array = triggerConditions;
				if (array != null && array.Length != 0 && _animator != null)
				{
					GFAnimatorTriggerCondition[] array2 = triggerConditions;
					for (int i = 0; i < array2.Length; i++)
					{
						GFAnimatorTriggerCondition gFAnimatorTriggerCondition = array2[i];
						if (gFAnimatorTriggerCondition.audioId == intParameter)
						{
							float num = _animator.GetFloat(gFAnimatorTriggerCondition.triggerName);
							if (gFAnimatorTriggerCondition.isAbsoluteValue)
							{
								num = Mathf.Abs(num);
							}
							bool flag = false;
							switch (gFAnimatorTriggerCondition.triggerOperator)
							{
							case JFMEHNMCFHN.Greater:
								flag = num > gFAnimatorTriggerCondition.value;
								break;
							case JFMEHNMCFHN.GreaterEqual:
								flag = num >= gFAnimatorTriggerCondition.value;
								break;
							case JFMEHNMCFHN.Less:
								flag = num < gFAnimatorTriggerCondition.value;
								break;
							case JFMEHNMCFHN.LessEqual:
								flag = num <= gFAnimatorTriggerCondition.value;
								break;
							case JFMEHNMCFHN.Equal:
								flag = Mathf.Approximately(num, gFAnimatorTriggerCondition.value);
								break;
							case JFMEHNMCFHN.NotEqual:
								flag = !Mathf.Approximately(num, gFAnimatorTriggerCondition.value);
								break;
							}
							if (!flag)
							{
								return;
							}
						}
					}
				}
			}
			string NAEIFEEIEJA2;
			string ENBDLNIMJOO2;
			if (JDBOEGLHBBG.IMEHFOJFKKB.KECJHBFEIAG(intParameter))
			{
				if (!((double)(evt.isFiredByAnimator ? evt.animatorClipInfo.weight : 1f) < 0.5))
				{
					string empty = string.Empty;
					string empty2 = string.Empty;
					uint curStageCellAudio = CurStageCellAudio;
					if (curStageCellAudio != 0)
					{
						JDBOEGLHBBG.IMEHFOJFKKB.INGOKHAGKEM(curStageCellAudio, out var PICAFKMOEJH, out var ADJBMBAOFEC);
						empty = PICAFKMOEJH;
						empty2 = ADJBMBAOFEC;
					}
					else
					{
						JDBOEGLHBBG.IMEHFOJFKKB.NEBBEEDNPEA(gameObject.transform.position, out var HKKNIJAHNPG, out var AGCOPGAODJF);
						empty = HKKNIJAHNPG;
						empty2 = AGCOPGAODJF;
					}
					JDBOEGLHBBG.IMEHFOJFKKB.BEOFIFDHEOJ((uint)FootAudioId, out var NAEIFEEIEJA, out var ENBDLNIMJOO);
					CGBMGEDJEOK.GIHGGCIHBLK(intParameter, gameObject, empty, empty2, new string[1] { NAEIFEEIEJA }, new string[1] { ENBDLNIMJOO });
					if ((bool)DebugCenter.Instance)
					{
						DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
					}
					DebugInfo(intParameter, "PlayBattleSound");
				}
			}
			else if (JDBOEGLHBBG.IMEHFOJFKKB.GCOHKHLAKNF(intParameter) && JDBOEGLHBBG.IMEHFOJFKKB.BEOFIFDHEOJ((uint)ClothAudioId, out NAEIFEEIEJA2, out ENBDLNIMJOO2))
			{
				CGBMGEDJEOK.GIHGGCIHBLK(intParameter, gameObject, NAEIFEEIEJA2, ENBDLNIMJOO2);
				if ((bool)DebugCenter.Instance)
				{
					DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
				}
				DebugInfo(intParameter, "PlayBattleSound");
			}
			else if (JDBOEGLHBBG.IMEHFOJFKKB.DDIGMPPCNLG(intParameter))
			{
				CGBMGEDJEOK.GIHGGCIHBLK(intParameter, gameObject, "Ladder_Material", "MetalLadder");
				if ((bool)DebugCenter.Instance)
				{
					DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
				}
				DebugInfo(intParameter, "PlayBattleSound");
			}
			else if (audioWeaponTypeId != 0)
			{
				HMPMFFELAPA.KPCECKEDIJD(audioWeaponTypeId, audioWeaponSkinId, out var NEIECDLMAOC, out var LIGKODKEHFE);
				int num2 = 1;
				MINFKMCIPBJ dataById = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(num2, ignoreEmpty: true);
				string text = ((dataById == null) ? string.Empty : dataById.JKHGACPNEMP);
				string text2 = ((dataById == null) ? string.Empty : dataById.ELNHEKLHDIE);
				uint[] array3 = audioWeaponPartTypeId;
				if (array3 != null && array3.Length != 0)
				{
					int num3 = audioWeaponPartTypeId.Length;
					string[] additionalSelectors = _additionalSelectors;
					if (additionalSelectors == null || additionalSelectors.Length != num3)
					{
						_additionalSelectors = new string[num3];
					}
					string[] additionalLabels = _additionalLabels;
					if (additionalLabels == null || additionalLabels.Length != num3)
					{
						_additionalLabels = new string[num3];
					}
					for (int j = 0; j < num3; j++)
					{
						uint oBPCDBEKMAJ = audioWeaponPartTypeId[j];
						List<uint> list = audioWeaponPartSkinId;
						uint nBILAPPPOIN = ((list != null && list.Count > j) ? audioWeaponPartSkinId.get_Item(j) : 0u);
						HMPMFFELAPA.BKNDLJMLFAO(oBPCDBEKMAJ, nBILAPPPOIN, out var MAIOGAJDLBD, out var GKEEAHPHADA);
						_additionalSelectors[j] = (string.IsNullOrEmpty(MAIOGAJDLBD) ? text : MAIOGAJDLBD);
						_additionalLabels[j] = (string.IsNullOrEmpty(GKEEAHPHADA) ? text2 : GKEEAHPHADA);
					}
				}
				else
				{
					if (_defaultSelectors == null)
					{
						_defaultSelectors = new string[1] { text };
					}
					if (_defaultLabels == null)
					{
						_defaultLabels = new string[1] { text2 };
					}
					_additionalSelectors = _defaultSelectors;
					_additionalLabels = _defaultLabels;
				}
				CGBMGEDJEOK.GIHGGCIHBLK(intParameter, gameObject, NEIECDLMAOC, LIGKODKEHFE, _additionalSelectors, _additionalLabels, 1f, OEHIBBCOGFI: true);
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK(intParameter, gameObject);
				DebugInfo(intParameter, "PlayBattleSound");
			}
		}
	}

	public void PlayUISound(int id)
	{
		if (id == 0 || !Application.isPlaying || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		if (id == -1)
		{
			CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			DebugInfo(id, "PlayUISound");
		}
		else if (Singleton<KOOODOBOGBA>.Instance.JLFPOIIBFIG())
		{
			if (!TryPlayCharacterVoice(id))
			{
				CGBMGEDJEOK.GIHGGCIHBLK(id);
			}
			DebugInfo(id, "PlayUISound");
		}
	}

	public void PlayVoice(int id)
	{
		if (id == 0 || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		if (id == -1)
		{
			if (_useOwnedVoice)
			{
				CriWareAudioController.JDJAIPDKAJB(_voiceOwner);
			}
			else
			{
				CriWareAudioController.NIFKNICFMKK();
			}
			DebugInfo(id, "PlayVoice");
			return;
		}
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(id);
		if (dataById != null)
		{
			PlayCharacterVoice(dataById.OALBLBHCHJH);
			DebugInfo(dataById, "PlayVoice");
		}
	}

	public void PlayVoiceCommanderCenter()
	{
		if (JPNOPJHMLHB.JEIGPHOMPEH == null)
		{
			return;
		}
		KBAHJBOMBKH jEIGPHOMPEH = JPNOPJHMLHB.JEIGPHOMPEH;
		if (jEIGPHOMPEH.EJEAFLAIJLG != 0 && !DisableAllEvents && !IsLoadingOpen())
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(jEIGPHOMPEH.EJEAFLAIJLG);
			if (dataById != null)
			{
				CGBMGEDJEOK.BDMJNEDNEBM(dataById.OALBLBHCHJH);
				DebugInfo(dataById, "PlayVoice");
				JPNOPJHMLHB.JEIGPHOMPEH = null;
			}
		}
	}

	public void StopVoiceCommanderCenter()
	{
		if (!DisableAllEvents && !IsLoadingOpen())
		{
			CriWareAudioController.NIFKNICFMKK();
		}
	}

	public void PlayBGMSound(int id)
	{
		if (id == 0 || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		if (id == -1)
		{
			CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.BGMSource);
			DebugInfo(id, "PlayBGMSound");
			return;
		}
		DPPCEEFOKPG dataById = LKPKEOCIFAI.HOMCOAOACPP.GetDataById(id);
		if (dataById != null && dataById.OALBLBHCHJH.Length > 0)
		{
			PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.OALBLBHCHJH[0]);
			if (dataById2 != null)
			{
				CGBMGEDJEOK.PEFGABHKBJH(dataById2.OALBLBHCHJH, (int)dataById.OFEAMDIDEMG, dataById.JKHGACPNEMP, dataById.ELNHEKLHDIE);
				DebugInfo(dataById2, "PlayBGMSound");
			}
		}
	}

	public void PlaySound(int id)
	{
		if (id == 0 || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(id);
		if (dataById != null)
		{
			if (!TryPlayCharacterVoice((int)dataById.IHCHOJFOAAJ))
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.IHCHOJFOAAJ);
			}
			DebugInfo(dataById, "PlaySound");
		}
	}

	public void PlayRandomSound(string soundOrder)
	{
		if (!DisableAllEvents && !IsLoadingOpen())
		{
			string[] array = soundOrder.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			int num = UnityEngine.Random.Range(0, array.Length);
			if (int.TryParse(array[num], out var result))
			{
				PlayVoice(result);
			}
		}
	}

	private string EachLayerAnimatorInfo()
	{
		string text = string.Empty;
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			for (int i = 0; i < component.layerCount; i++)
			{
				AnimatorClipInfo[] currentAnimatorClipInfo = component.GetCurrentAnimatorClipInfo(i);
				for (int j = 0; j < currentAnimatorClipInfo.Length; j++)
				{
					text += $"[layer] <color=#ff0000>{i}</color> [clip] <color=#ff0000>{j}</color> {currentAnimatorClipInfo[j].clip.name}；";
				}
			}
		}
		return text;
	}

	private uint StageCeilCurGridCellAudio()
	{
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		if (mLGCBFDMNPA == null)
		{
			return 0u;
		}
		if (!(mLGCBFDMNPA.DKOAFMOOAJI?.MMMLBHMKOMN(gameObject) is HCMEGELGGDA hCMEGELGGDA))
		{
			return 0u;
		}
		if (hCMEGELGGDA.AEMIODFJKKJ == null)
		{
			return 0u;
		}
		NCNLJOAEJGK nCNLJOAEJGK = mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(hCMEGELGGDA).HENIFNGPLIL(hCMEGELGGDA.AEMIODFJKKJ.BMPKMJAHGJB);
		if (nCNLJOAEJGK == null)
		{
			return 0u;
		}
		List<DGBHFPIMCAC> list = global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.BPNNBLKPKGL();
		list.Clear();
		mLGCBFDMNPA.HCLHDBKIEJN.HAAKBDOIDJP(nCNLJOAEJGK.GPNEDNDNELJ, list);
		uint result = 0u;
		foreach (DGBHFPIMCAC item in list)
		{
			if (!item.FNPEKDGCHHJ)
			{
				LJDMKEIMDCM lJDMKEIMDCM = item.GNMPEMELNBJ;
				if (lJDMKEIMDCM != null && lJDMKEIMDCM.DCGHHJCMHID != 0)
				{
					result = lJDMKEIMDCM.DCGHHJCMHID;
					break;
				}
			}
		}
		global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.ReleaseGlobal(list);
		return result;
	}

	public void SetDestroy()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object data) =>
		{
			CriWareAudioController.IMEHFOJFKKB?.KDILNBKMFKD(gameObject);
		});
	}

	public void StopBattleSound(int id)
	{
		if (id > 0 && !DisableAllEvents && !IsLoadingOpen())
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(id, ignoreEmpty: true);
			if (dataById != null)
			{
				CGBMGEDJEOK.MIIEONNGKPC(dataById.OALBLBHCHJH, gameObject);
				DebugInfo(dataById, "StopBattleSound");
			}
		}
	}

	public void PlayCommonAudio(int id)
	{
		if (id == 0 || DisableAllEvents || IsLoadingOpen())
		{
			return;
		}
		JDBOEGLHBBG.IMEHFOJFKKB.BEOFIFDHEOJ((uint)ClothAudioId, out var NAEIFEEIEJA, out var ENBDLNIMJOO);
		if (_useOwnedVoice && CGBMGEDJEOK.BIGFBIMBBLH(id, out var HEBLKCKHGKI, out var BEBFPFAFNNB) && BEBFPFAFNNB == PIHHLFFNOCK.Voice)
		{
			if (_ownedVoicePlaybacks == null)
			{
				_ownedVoicePlaybacks = new List<CriAtomExPlayback>();
			}
			CGBMGEDJEOK.GBHEBPMFKAC(HEBLKCKHGKI, _voiceOwner, NAEIFEEIEJA, ENBDLNIMJOO, OEHIBBCOGFI: false, _ownedVoicePlaybacks);
		}
		else
		{
			_playedCommonAudios.Add(id);
			CGBMGEDJEOK.GIHGGCIHBLK(id, null, NAEIFEEIEJA, ENBDLNIMJOO);
		}
		if ((bool)DebugCenter.Instance)
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
		}
		DebugInfo(id, "PlayCommonAudio");
	}

	public void SetFootAudioId(uint configFootAudioID)
	{
		if (configFootAudioID != 0)
		{
			m_FootAudioId = (int)configFootAudioID;
		}
		else
		{
			m_FootAudioId = -1;
		}
	}

	public void SetClothAudioId(uint configClothAudioID)
	{
		if (configClothAudioID != 0)
		{
			m_ClothAudioId = (int)configClothAudioID;
		}
		else
		{
			m_ClothAudioId = -1;
		}
	}

	public void SendMessageByAnimEvent(int messageId)
	{
		if (messageId > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage((uint)messageId, this);
		}
	}

	private unsafe void DebugInfo(PBFHMIAFLMF audioData, string evt)
	{
		_ = *(int*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private unsafe void DebugInfo(int id, string evt)
	{
		_ = *(int*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private bool IsLoadingOpen()
	{
		if (muteWhenLoading)
		{
			return Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB();
		}
		return false;
	}

	public void PlayFakeAttackEffect()
	{
	}

	public void PlayRoleEffect()
	{
	}
}

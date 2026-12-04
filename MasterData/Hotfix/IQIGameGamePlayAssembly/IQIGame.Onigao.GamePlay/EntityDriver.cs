using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class EntityDriver : MonoBehaviour, IMaterialChangeable
{
	[Serializable]
	public class AudioBind
	{
		public string stateName;

		public List<int> audios;
	}

	public static float MoveDustSpeedThreshold = 1.8f;

	public static TimelineAsset commonTimeline;

	public GameObject[] objectBinding;

	public Renderer[] renderers;

	public List<AudioBind> audioBinds;

	public bool isAnimatorVFXExisted;

	public bool applyMoveDustEffect;

	private Action<EntityDriver> _onDestroy;

	private CriAudioSource _audioSourceAcyclic3d;

	private BetterPrioritizeList<SceneGroundTrigger> _groundTriggers;

	private EntityDriverFootPrintGenerator _footPrintGenerator;

	private Dictionary<int, string> _footPrefabPathCache;

	private BetterPrioritizeList<MaterialChangeRegion> _regionList;

	private float _lastFootTime;

	private int _audioId;

	private Animator _animator;

	private RuntimeAnimatorController _bindingHideController;

	private bool[] _hideBindingsOnDisable;

	private IndividualSceneEffectEntityView _moveDustEntity;

	private int _moveDustResId;

	private uint _hideMoveDustDelayTimer;

	private BehaviorFeatureComp _behaviourFeatureComp;

	private TimelineAsset _pendingModelAnimVFXAsset;

	private Dictionary<string, TimelineAsset> _animVFXAssets;

	private List<(AnimatorVFXPlayer owner, TimelineAsset asset, string group)> _playingAnimVFX;

	public MaterialPropertyBlock matProperties { get; private set; }

	public string debugName => name;

	public string defaultAudioSheet { get; set; }

	public int customFixedGround { get; set; }

	public Dictionary<int, List<int>> audioBindMap { get; private set; }

	public void Awake()
	{
		if (renderers != null && renderers.Length != 0)
		{
			matProperties = new MaterialPropertyBlock();
			Renderer renderer = renderers[0];
			if (renderer != null)
			{
				renderer.GetPropertyBlock(matProperties);
			}
			else
			{
				LogGame.LogError("实体（资源：" + gameObject?.name + "）renderers生成有问题。");
			}
		}
		Singleton<EntityDriverEnvironment>.Instance.defaultMatColorValueAction?.Invoke(this);
		if (isAnimatorVFXExisted)
		{
			InitAnimVFX();
		}
		if (audioBinds != null)
		{
			audioBindMap = new Dictionary<int, List<int>>();
			foreach (AudioBind audioBind in audioBinds)
			{
				audioBindMap.Add(Animator.StringToHash(audioBind.stateName), audioBind.audios);
			}
		}
		_animator = GetComponentInChildren<Animator>(includeInactive: true);
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		UpdateAnimatorRelatedDisplay();
	}

	private void UpdateAnimatorRelatedDisplay()
	{
		if (!applyMoveDustEffect || !(_animator != null))
		{
			return;
		}
		bool flag = false;
		CfgSceneGround cfgSceneGround = null;
		if (_animator.GetCurrentAnimatorStateInfo(0).shortNameHash == AnimationConst.Name_StandMove)
		{
			cfgSceneGround = GetGround();
			if (cfgSceneGround != null && cfgSceneGround.MoveDust != 0 && _animator.GetFloat(AnimationConst.Param_Speed) > MoveDustSpeedThreshold)
			{
				flag = true;
			}
		}
		if (flag)
		{
			CancelHideMoveDustDelay();
			if (_moveDustEntity != null && _moveDustResId != cfgSceneGround.MoveDust)
			{
				InnerHideMoveDustNow();
			}
			if (_moveDustEntity == null)
			{
				_moveDustEntity = Singleton<IndividualSceneEffectManager>.Instance.ShowEntityNoAwait(cfgSceneGround.MoveDust, transform);
				_moveDustResId = cfgSceneGround.MoveDust;
			}
			if (_moveDustEntity.transform != null)
			{
				if (_moveDustEntity.transform.parent != ManagerCenter.Entity.transform)
				{
					_moveDustEntity.transform.SetParent(ManagerCenter.Entity.transform, worldPositionStays: false);
				}
				_moveDustEntity.transform.position = transform.position;
				_moveDustEntity.transform.rotation = transform.rotation;
			}
		}
		else if (_moveDustEntity != null && _hideMoveDustDelayTimer == 0)
		{
			TryHideMoveDust(1f).Forget();
		}
	}

	private async UniTaskVoid TryHideMoveDust(float delay)
	{
		CancelHideMoveDustDelay();
		if (delay == 0f)
		{
			InnerHideMoveDustNow();
			return;
		}
		uint timer = 0u;
		try
		{
			timer = (_hideMoveDustDelayTimer = ManagerCenter.Timer.StartOneTimer(delay));
			await timer.AwaitTimer();
		}
		catch (OperationCanceledException)
		{
			if (_hideMoveDustDelayTimer == timer)
			{
				_hideMoveDustDelayTimer = 0u;
			}
			return;
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		if (_hideMoveDustDelayTimer == timer)
		{
			_hideMoveDustDelayTimer = 0u;
			InnerHideMoveDustNow();
		}
	}

	private void CancelHideMoveDustDelay()
	{
		if (_hideMoveDustDelayTimer != 0)
		{
			uint hideMoveDustDelayTimer = _hideMoveDustDelayTimer;
			_hideMoveDustDelayTimer = 0u;
			hideMoveDustDelayTimer.StopTimer();
		}
	}

	private void InnerHideMoveDustNow()
	{
		if (_moveDustEntity != null)
		{
			IndividualSceneEffectEntityView moveDustEntity = _moveDustEntity;
			_moveDustEntity = null;
			_moveDustResId = 0;
			Singleton<IndividualSceneEffectManager>.Instance.HideEntity(moveDustEntity);
		}
	}

	private void OnEnable()
	{
		_footPrintGenerator?.OnEnable();
	}

	private void OnDisable()
	{
		ResetAnimVFX();
		_footPrintGenerator?.OnDisable();
		StopAudio();
		if (_moveDustEntity != null)
		{
			TryHideMoveDust(0f).Forget();
		}
		HideAnimationControlledObjects();
	}

	private void HideAnimationControlledObjects()
	{
		if (objectBinding == null || objectBinding.Length == 0 || _animator == null)
		{
			return;
		}
		RuntimeAnimatorController runtimeAnimatorController = _animator.runtimeAnimatorController;
		if (runtimeAnimatorController == null)
		{
			_bindingHideController = null;
			_hideBindingsOnDisable = null;
			return;
		}
		if (_hideBindingsOnDisable == null || _bindingHideController != runtimeAnimatorController || _hideBindingsOnDisable.Length != objectBinding.Length)
		{
			CacheAnimationControlledObjects(runtimeAnimatorController);
		}
		for (int i = 0; i < objectBinding.Length; i++)
		{
			if (_hideBindingsOnDisable[i] && objectBinding[i] != null)
			{
				objectBinding[i].SetActive(value: false);
			}
		}
	}

	private void CacheAnimationControlledObjects(RuntimeAnimatorController controller)
	{
		bool[] array = new bool[objectBinding.Length];
		AnimationClip[] animationClips = controller.animationClips;
		for (int i = 0; i < animationClips.Length; i++)
		{
			AnimationClip animationClip = animationClips[i];
			if (animationClip == null || Array.IndexOf(animationClips, animationClip, 0, i) >= 0)
			{
				continue;
			}
			AnimationEvent[] events = animationClip.events;
			foreach (AnimationEvent animationEvent in events)
			{
				if (animationEvent.functionName == "DeactiveObject")
				{
					MarkBindingForDisable(array, animationEvent.intParameter, animationClip);
				}
			}
		}
		AnimatorGoActiveReset[] behaviours = _animator.GetBehaviours<AnimatorGoActiveReset>();
		if (behaviours != null)
		{
			AnimatorGoActiveReset[] array2 = behaviours;
			foreach (AnimatorGoActiveReset animatorGoActiveReset in array2)
			{
				if (animatorGoActiveReset.hideObjectIndex != null)
				{
					int[] hideObjectIndex = animatorGoActiveReset.hideObjectIndex;
					foreach (int index in hideObjectIndex)
					{
						MarkBindingForDisable(array, index, animatorGoActiveReset);
					}
				}
			}
		}
		_hideBindingsOnDisable = array;
		_bindingHideController = controller;
	}

	private void MarkBindingForDisable(bool[] hideBindings, int index, UnityEngine.Object source)
	{
		if (index < 0 || index >= hideBindings.Length)
		{
			LogGame.LogError($"[{gameObject.name}]动画禁用清理配置索引越界。来源：{source.name}，index: {index}, objectBinding length: {hideBindings.Length}");
		}
		else
		{
			hideBindings[index] = true;
		}
	}

	private void OnDestroy()
	{
		_footPrintGenerator?.Dispose();
		_onDestroy?.Invoke(this);
		_audioSourceAcyclic3d?.DisposeOnComponentDestroy();
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
	}

	public void MatSetFloat(string name, float value)
	{
		if (renderers != null && renderers.Length != 0)
		{
			matProperties.SetFloat(name, value);
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].SetPropertyBlock(matProperties);
			}
		}
	}

	public void MatSetFloat(int name, float value)
	{
		if (renderers.Length != 0)
		{
			matProperties.SetFloat(name, value);
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].SetPropertyBlock(matProperties);
			}
		}
	}

	public bool AddMatChangeRegion(MaterialChangeRegion region)
	{
		if (renderers == null || renderers.Length == 0)
		{
			return false;
		}
		if (_regionList == null)
		{
			_regionList = new BetterPrioritizeList<MaterialChangeRegion>();
		}
		if (_regionList.AddByPriority(region) == _regionList.Count - 1 && _regionList.Count > 0)
		{
			((List<MaterialChangeRegion>)_regionList).get_Item(_regionList.Count - 1).ChangeMaterialValue(this);
		}
		return true;
	}

	public bool RemoveMatChangeRegion(MaterialChangeRegion region)
	{
		if (_regionList == null)
		{
			return false;
		}
		int num = _regionList.RemoveGetIndex(region);
		if (num >= 0)
		{
			if (num == _regionList.Count && (_regionList.Count <= 0 || !((List<MaterialChangeRegion>)_regionList).get_Item(_regionList.Count - 1).ChangeMaterialValue(this)))
			{
				Singleton<EntityDriverEnvironment>.Instance.defaultMatColorValueAction?.Invoke(this);
			}
			return true;
		}
		return false;
	}

	public void RefreshMatRegion(MaterialChangeRegion region)
	{
		if (_regionList != null && _regionList.Count != 0 && ((List<MaterialChangeRegion>)_regionList).get_Item(_regionList.Count - 1) == region)
		{
			region.ChangeMaterialValue(this);
		}
	}

	public void RegisterDestroyEvent(Action<IMaterialChangeable> action)
	{
		_onDestroy = (Action<EntityDriver>)Delegate.Combine(_onDestroy, action);
	}

	public void UnRegisterDestroyEvent(Action<IMaterialChangeable> action)
	{
		_onDestroy = (Action<EntityDriver>)Delegate.Remove(_onDestroy, action);
	}

	public GameObject GetObjectByIndex(int index)
	{
		if (index < 0 || index >= objectBinding.Length)
		{
			LogGame.LogError($"[{gameObject?.name}]动画事件触发显隐GameObject错误。index out of range. index: {index}, entity obj length: {objectBinding.Length}");
			return null;
		}
		return objectBinding[index];
	}

	public void ActiveObject(int index)
	{
		GetObjectByIndex(index)?.SetActive(value: true);
	}

	public void DeactiveObject(int index)
	{
		GetObjectByIndex(index)?.SetActive(value: false);
	}

	public void PlayAudio(int audioId)
	{
		_audioId = audioId;
		CfgAudio cfgAudio = TableCenter.audio.Get(audioId);
		PlayAudio3D(cfgAudio.Sheet, cfgAudio.Cue);
	}

	public void StopAudio()
	{
		_audioId = 0;
		if (_audioSourceAcyclic3d != null && !(_audioSourceAcyclic3d.Source == null))
		{
			_audioSourceAcyclic3d.StopSource();
		}
	}

	public void StopAudioIfIn(List<int> audios)
	{
		if (audios != null && _audioId != 0 && audios.Contains(_audioId))
		{
			StopAudio();
		}
	}

	public void PlayFootStep(int index)
	{
		if (!string.IsNullOrEmpty(defaultAudioSheet))
		{
			CfgSceneGround ground = GetGround();
			if (ground != null && !(Time.realtimeSinceStartup - _lastFootTime < 0.1f))
			{
				_lastFootTime = Time.realtimeSinceStartup;
				PlayAudio3D(defaultAudioSheet, ground.FootSteps);
				GenFootPrint(ground, index);
			}
		}
	}

	private CfgSceneGround GetGround()
	{
		int num = 0;
		if (customFixedGround != 0)
		{
			num = customFixedGround;
		}
		else
		{
			num = ((_groundTriggers == null || !_groundTriggers.TryGetPrioritizeItem(out var item)) ? Singleton<EntityDriverEnvironment>.Instance.defaultGroundId : item.groundId);
		}
		if (num <= 0)
		{
			return null;
		}
		return TableCenter.sceneGround.Get(num);
	}

	private void PlayAudio3D(string sheetName, string cueName)
	{
		if (string.IsNullOrEmpty(sheetName) || string.IsNullOrEmpty(cueName))
		{
			return;
		}
		if (_audioSourceAcyclic3d == null || _audioSourceAcyclic3d.Source == null)
		{
			CriAudioSource.AudioType type = CriAudioSource.AudioType.NormalAcyclic;
			_audioSourceAcyclic3d = ManagerCenter.Audio?.GetAudioSourcesOnEntity(gameObject, type);
			if (_audioSourceAcyclic3d == null)
			{
				_audioSourceAcyclic3d = ManagerCenter.Audio?.AddAudioSourceOnEntity(gameObject, type);
			}
		}
		_audioSourceAcyclic3d?.PlayAudio(cueName, sheetName, AudioSourceType.Entity);
	}

	private void GenFootPrint(CfgSceneGround cfgSceneGround, int index)
	{
		if (string.IsNullOrEmpty(cfgSceneGround.FootPrint))
		{
			return;
		}
		if (_footPrintGenerator == null)
		{
			_footPrintGenerator = new EntityDriverFootPrintGenerator();
			_footPrintGenerator.Init(gameObject);
		}
		string value = null;
		if (_footPrefabPathCache == null || !_footPrefabPathCache.TryGetValue(cfgSceneGround.Id, out value))
		{
			if (_footPrefabPathCache == null)
			{
				_footPrefabPathCache = new Dictionary<int, string>();
			}
			value = cfgSceneGround.FootPrint_fullPath;
			_footPrefabPathCache.Add(cfgSceneGround.Id, value);
		}
		_footPrintGenerator.GenFootPrint(value, index).Forget();
	}

	public void ClearSceneGroundTriggers()
	{
		if (_groundTriggers != null && _groundTriggers.Count != 0)
		{
			_groundTriggers.Clear();
			OnSceneGroudChanged();
		}
	}

	private void AddSceneGroudTrigger(SceneGroundTrigger groundTrigger)
	{
		if (_groundTriggers == null)
		{
			_groundTriggers = new BetterPrioritizeList<SceneGroundTrigger>();
		}
		else if (_groundTriggers.Contains(groundTrigger))
		{
			return;
		}
		if (_groundTriggers.AddByPriority(groundTrigger) == _groundTriggers.Count - 1)
		{
			OnSceneGroudChanged();
		}
	}

	private bool RemoveSceneGroudTrigger(SceneGroundTrigger groundTrigger)
	{
		if (_groundTriggers == null || _groundTriggers.Count == 0)
		{
			return false;
		}
		int num = _groundTriggers.RemoveGetIndex(groundTrigger);
		if (num >= 0)
		{
			if (num == _groundTriggers.Count)
			{
				OnSceneGroudChanged();
			}
			return true;
		}
		return false;
	}

	private void OnSceneGroudChanged()
	{
	}

	private void InitAnimVFX()
	{
		_behaviourFeatureComp = GetComponent<BehaviorFeatureComp>();
		if (_behaviourFeatureComp == null)
		{
			LogGame.LogError("实体 " + name + " 已启用动画视效，但缺少 BehaviorFeatureComp，请检查预制体。");
			return;
		}
		TimelineAsset defaultTimelineAsset = _behaviourFeatureComp.defaultTimelineAsset;
		if (commonTimeline != null)
		{
			_behaviourFeatureComp.AddTimelineAsset(commonTimeline);
		}
		else
		{
			_pendingModelAnimVFXAsset = defaultTimelineAsset;
		}
		RegisterAnimVFXGroups(defaultTimelineAsset);
		RegisterAnimVFXGroups(commonTimeline);
	}

	private void RegisterAnimVFXGroups(TimelineAsset asset)
	{
		if (asset == null)
		{
			return;
		}
		foreach (TrackAsset rootTrack in asset.GetRootTracks())
		{
			if (rootTrack is GroupTrack && !rootTrack.muted)
			{
				if (_animVFXAssets == null)
				{
					_animVFXAssets = new Dictionary<string, TimelineAsset>();
				}
				_animVFXAssets.TryAdd(rootTrack.name, asset);
			}
		}
	}

	internal void PlayAnimVFX(AnimatorVFXPlayer owner)
	{
		string configGroup = owner.configGroup;
		if (_animVFXAssets == null || !_animVFXAssets.TryGetValue(configGroup, out var value))
		{
			LogGame.LogError("实体 " + name + " 的动画特效组 " + configGroup + " 未注册，请检查专属和公共 Timeline。");
			return;
		}
		if (_pendingModelAnimVFXAsset != null)
		{
			if (_pendingModelAnimVFXAsset != _behaviourFeatureComp.defaultTimelineAsset)
			{
				_behaviourFeatureComp.AddTimelineAsset(_pendingModelAnimVFXAsset);
			}
			_pendingModelAnimVFXAsset = null;
		}
		_behaviourFeatureComp.PlayTimelineAssetGroup(value, configGroup);
		if (_playingAnimVFX == null)
		{
			_playingAnimVFX = new List<(AnimatorVFXPlayer, TimelineAsset, string)>();
		}
		for (int i = 0; i < _playingAnimVFX.Count; i++)
		{
			if (_playingAnimVFX.get_Item(i).Item3 == configGroup)
			{
				_playingAnimVFX.RemoveAt(i);
				break;
			}
		}
		_playingAnimVFX.Add((owner, value, configGroup));
	}

	internal void RestoreAnimVFX(AnimatorVFXPlayer owner)
	{
		if (_playingAnimVFX == null)
		{
			return;
		}
		for (int i = 0; i < _playingAnimVFX.Count; i++)
		{
			(AnimatorVFXPlayer, TimelineAsset, string) tuple = _playingAnimVFX.get_Item(i);
			if (!(tuple.Item1 != owner))
			{
				_playingAnimVFX.RemoveAt(i);
				_behaviourFeatureComp.ResotreTimeline(tuple.Item2, tuple.Item3);
				break;
			}
		}
	}

	public void ResetAnimVFX()
	{
		if (_behaviourFeatureComp == null)
		{
			return;
		}
		bool flag = Application.IsPlaying(gameObject);
		while (_playingAnimVFX != null && _playingAnimVFX.Count > 0)
		{
			int index = _playingAnimVFX.Count - 1;
			(AnimatorVFXPlayer, TimelineAsset, string) tuple = _playingAnimVFX.get_Item(index);
			_playingAnimVFX.RemoveAt(index);
			if (!flag || tuple.Item2 != _behaviourFeatureComp.defaultTimelineAsset)
			{
				_behaviourFeatureComp.ResotreTimeline(tuple.Item2, tuple.Item3);
			}
		}
		if (flag)
		{
			_behaviourFeatureComp.StopAndRestore();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ISceenTriggerMono component = other.GetComponent<ISceenTriggerMono>();
		if (component != null && component is SceneGroundTrigger groundTrigger)
		{
			AddSceneGroudTrigger(groundTrigger);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		ISceenTriggerMono component = other.GetComponent<ISceenTriggerMono>();
		if (component != null && component is SceneGroundTrigger groundTrigger)
		{
			RemoveSceneGroudTrigger(groundTrigger);
		}
	}
}

using System.Collections.Generic;
using Animancer;
using Framework.Helper;
using Framework.Resource;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Timeline;

public class AnimationComponent : AnimancerComponent
{
	private class QueuePlayCommand
	{
		public string animationName;

		public bool loop;

		public float fadeLength;

		public float startTime;

		public int layer;
	}

	private class ForceMovementInAnimation
	{
		public string animationName;

		public Vector3 forceMoveStart = Vector3.one;

		public Vector3 forceMoveDest = Vector3.one;

		public float forceMoveTime = -1f;

		public float forceMoveTimeAccum = -1f;

		public float forceMoveVelocityX;

		public float forceMoveVelocityZ;

		public Vector3? forceMoveDestRot;
	}

	private class AnimationBlendInfo
	{
		public AnimancerState State;

		public float BlendSumTime;

		public float WeightNow;

		public string Name { get; private set; }

		public float Length { get; private set; }

		public AnimationCurve Curve { get; private set; }

		public AnimationBlendInfo(string name, AnimancerState state, float length, AnimationCurve curve)
		{
			Name = name;
			State = state;
			Length = Mathf.Max(0.01f, length);
			Curve = curve;
			BlendSumTime = 0f;
		}
	}

	private static readonly string _POSTFIX_ANIMATION_SYNC_PLAY = "_Concurrent";

	public AnimationClip[] AnimationClips;

	[HideInInspector]
	public AnimationMotionCurve[] AnimationClipCurves;

	private Dictionary<string, AnimationClip> _animationClipCache = new Dictionary<string, AnimationClip>();

	private Dictionary<int, AnimationClipContext> _animationClipContextCache = new Dictionary<int, AnimationClipContext>();

	private Dictionary<string, AnimationMotionCurve> _animationMotionCurveCache = new Dictionary<string, AnimationMotionCurve>();

	private CommonModel _model;

	private Transform _bipBone;

	private Transform _rootBone;

	private Transform _cachedTrans;

	private Dictionary<string, MotiontContext> _dictMotionContex = new Dictionary<string, MotiontContext>();

	private ForceMovementInAnimation _curForceMovement;

	private Vector3 _rootLocalPositionOri;

	private Quaternion _rootLocalRotationOri;

	private Dictionary<int, AnimationEvent[]> _dictNowAnimationEvent = new Dictionary<int, AnimationEvent[]>();

	private Dictionary<int, bool> _dictNowPlayLoop = new Dictionary<int, bool>();

	private Dictionary<int, List<QueuePlayCommand>> _dictNowPlayQueue = new Dictionary<int, List<QueuePlayCommand>>();

	private bool _baseLayerIgnoreTimeScale;

	private bool _paused;

	private bool _initialized;

	private List<AnimationBlendInfo> _listAnimationBlendInfo = new List<AnimationBlendInfo>();

	private PlayableAssetState _pas;

	private List<string> tempRemoveKey = new List<string>();

	private bool _modelRootMotionValid
	{
		get
		{
			if (_model != null && _rootBone != null)
			{
				return _bipBone != null;
			}
			return false;
		}
	}

	public bool Paused
	{
		set
		{
			_paused = value;
		}
	}

	private void Awake()
	{
		if (AnimationClips != null)
		{
			for (int i = 0; i < AnimationClips.Length; i++)
			{
				if (!(AnimationClips[i] == null))
				{
					_animationClipCache.set_Item(AnimationClips[i].name, AnimationClips[i]);
				}
			}
		}
		for (int j = 0; j < 2; j++)
		{
			_dictNowAnimationEvent.Add(j, null);
			_dictNowPlayLoop.Add(j, value: false);
			_dictNowPlayQueue.Add(j, new List<QueuePlayCommand>());
		}
		_baseLayerIgnoreTimeScale = false;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (Animator == null)
		{
			Animator = GetComponent<Animator>();
			_initialized = false;
		}
		if (!_initialized)
		{
			Animator.Rebind();
			_initialized = true;
		}
		Animator.StopPlayback();
		Animator.recorderStartTime = 0f;
		Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
		Animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
		Playable.PauseGraph();
		UpdateMode = AnimatorUpdateMode.UnscaledTime;
	}

	public void Bind(CommonModel model)
	{
		if (model == null)
		{
			return;
		}
		_model = model;
		_cachedTrans = model.CachedTrans;
		_rootBone = model.rootBone;
		_bipBone = model.bipBone;
		_rootLocalPositionOri = _rootBone.localPosition;
		_rootLocalRotationOri = _rootBone.localRotation;
		if (AnimationClipCurves == null)
		{
			return;
		}
		for (int i = 0; i < AnimationClipCurves.Length; i++)
		{
			AnimationMotionCurve animationMotionCurve = AnimationClipCurves[i];
			if (_model.IsAnimationUsingRootMotion(animationMotionCurve.clipName))
			{
				_animationMotionCurveCache.set_Item(animationMotionCurve.clipName, animationMotionCurve);
			}
		}
	}

	public void Tick(float deltaTime, float deltaTimeOri, List<AnimationEvent> out_event)
	{
		if (_paused)
		{
			return;
		}
		float num = (_baseLayerIgnoreTimeScale ? deltaTimeOri : deltaTime);
		for (int i = 0; i < 2; i++)
		{
			if (Layers.get_Item(i) == null)
			{
				continue;
			}
			AnimancerState currentState = Layers.get_Item(i).CurrentState;
			if (currentState == null || _dictNowPlayLoop.get_Item(i) || _dictNowPlayQueue.get_Item(i) == null || _dictNowPlayQueue.get_Item(i).Count <= 0)
			{
				continue;
			}
			QueuePlayCommand queuePlayCommand = _dictNowPlayQueue.get_Item(i).get_Item(0);
			float num2 = 0f;
			if (currentState.Clip != null)
			{
				CommonModel.CharacterActionBlendData actionBlend = _model.GetActionBlend(currentState.Clip.name, queuePlayCommand.animationName);
				if (actionBlend != null)
				{
					num2 = actionBlend.blendCurve.keys[actionBlend.blendCurve.length - 1].time;
				}
			}
			if (currentState.Length > 0f && currentState.Time + num >= currentState.Length - num2)
			{
				_dictNowPlayQueue.get_Item(i).RemoveAt(0);
				_model.PlayAnimation(queuePlayCommand.animationName, queuePlayCommand.loop, queuePlayCommand.fadeLength, queuePlayCommand.startTime, (AnimationLayer)queuePlayCommand.layer, null, clearQuene: false);
			}
		}
		TickAnimationBlend(num);
		TickPose(num, out_event);
		TickMotion(num);
	}

	public void ExecRootMotion(ref Vector3 pos, ref Quaternion rot, float SpeedScale)
	{
		if (_paused || !_modelRootMotionValid)
		{
			return;
		}
		foreach (KeyValuePair<string, MotiontContext> item in _dictMotionContex)
		{
			if (_dictMotionContex.Count == 1)
			{
				Vector3 rootMotionPos = item.Value.RootMotionPos;
				if (!CommonModel.USE_ROOT_MOTION_Y)
				{
					rootMotionPos.y = 0f;
				}
				pos += _cachedTrans.TransformDirection(rootMotionPos) * SpeedScale;
				continue;
			}
			float num = 0f;
			for (int i = 0; i < _listAnimationBlendInfo.Count; i++)
			{
				if (_listAnimationBlendInfo.get_Item(i).Name == item.Key)
				{
					num = _listAnimationBlendInfo.get_Item(i).WeightNow;
					break;
				}
			}
			Vector3 rootMotionPos2 = item.Value.RootMotionPos;
			rootMotionPos2 *= num;
			if (!CommonModel.USE_ROOT_MOTION_Y)
			{
				rootMotionPos2.y = 0f;
			}
			pos += _cachedTrans.TransformDirection(rootMotionPos2) * SpeedScale;
		}
		ResetRootBone();
	}

	public void ExecForceMove(float deltaTime, Vector3 posOri, ref Vector3 pos, float SpeedScale, ref Vector3? destRot)
	{
		if (_curForceMovement == null || !(_curForceMovement.forceMoveTime >= 0f))
		{
			return;
		}
		_curForceMovement.forceMoveTimeAccum += deltaTime;
		Vector3 vector = _curForceMovement.forceMoveDest;
		if (!SpeedScale.AlmostSame(1f))
		{
			vector = _curForceMovement.forceMoveStart + (_curForceMovement.forceMoveDest - _curForceMovement.forceMoveStart).normalized * Vector3.Distance(_curForceMovement.forceMoveDest, _curForceMovement.forceMoveStart) * SpeedScale;
		}
		Vector3 vector2 = vector;
		if (_curForceMovement.forceMoveTimeAccum > _curForceMovement.forceMoveTime)
		{
			_curForceMovement.forceMoveTime = -1f;
			if (_curForceMovement.forceMoveDestRot.HasValue)
			{
				destRot = _curForceMovement.forceMoveDestRot.Value;
			}
		}
		else
		{
			float x = Mathf.SmoothDamp(posOri.x, vector.x, ref _curForceMovement.forceMoveVelocityX, _curForceMovement.forceMoveTime);
			float z = Mathf.SmoothDamp(posOri.z, vector.z, ref _curForceMovement.forceMoveVelocityZ, _curForceMovement.forceMoveTime);
			float y = posOri.y;
			vector2 = new Vector3(x, y, z);
		}
		Vector3 vector3 = new Vector3(0f, 0.4f, 0f);
		if (Physics.Raycast(posOri + vector3, (vector2 - posOri).normalized, out var hitInfo, Vector3.Distance(posOri, vector2), DCombatBulletSkill.SCENE_BLOCK_MASK_SCENE_AND_TERRAIN))
		{
			vector2 = hitInfo.point;
		}
		pos = vector2;
	}

	public void SetRootMotionScale(Vector3 scale, float duration)
	{
		foreach (KeyValuePair<string, MotiontContext> item in _dictMotionContex)
		{
			item.Value.SetMotionScale(scale, duration);
		}
	}

	public float GetCurrentActionTime(int layer)
	{
		if (layer >= 2 || Layers.get_Item(layer) == null || Layers.get_Item(layer).CurrentState == null)
		{
			return 0f;
		}
		return Layers.get_Item(layer).CurrentState.Time;
	}

	public string GetCurrentAnimationName(int layer)
	{
		if (layer >= 2 || Layers.get_Item(layer) == null || Layers.get_Item(layer).CurrentState == null || Layers.get_Item(layer).CurrentState.Clip == null)
		{
			return "";
		}
		return Layers.get_Item(layer).CurrentState.Clip.name;
	}

	public void ClearEmotion()
	{
		for (int num = Layers.get_Item(1).ChildCount - 1; num >= 0; num--)
		{
			Layers.get_Item(1).get_Item(num)?.Destroy();
		}
	}

	public AnimationClip GetAnimationClip(string animName)
	{
		if (_model != null && _model.animUnloadable && _model.DictUnloadableAnim.ContainsKey(animName) && !_animationClipCache.ContainsKey(animName))
		{
			AnimationClip animationClip = Singleton<AssetsManager>.Get().Load<AnimationClip>(_model.DictUnloadableAnim.get_Item(animName));
			if (animationClip == null)
			{
				Debug.LogError("fail to load unloadable animationClip: " + _model.DictUnloadableAnim.get_Item(animName));
				_model.DictUnloadableAnim.Remove(animName);
			}
			else
			{
				_animationClipCache.Add(animName, animationClip);
			}
		}
		if (_animationClipCache.ContainsKey(animName))
		{
			return _animationClipCache.get_Item(animName);
		}
		return null;
	}

	public float GetNowPlayingActionTime()
	{
		if (Layers.get_Item(0) != null && Layers.get_Item(0).CurrentState != null)
		{
			return Layers.get_Item(0).CurrentState.Time;
		}
		return 0f;
	}

	public bool InAction(string animationName, int layer = 0)
	{
		if (layer >= 2 || Layers.get_Item(layer) == null || Layers.get_Item(layer).CurrentState == null || Layers.get_Item(layer).CurrentState.Clip == null || animationName.IsNullOrEmpty())
		{
			return false;
		}
		return Layers.get_Item(layer).CurrentState.Clip.name == animationName;
	}

	public AnimancerState PlayAnimation(string animationName, bool loop, float fadeLength, float startTime, bool clearQuene, int layer = 0)
	{
		AnimationClip animationClip = GetAnimationClip(animationName);
		return PlayAnimation(animationClip, loop, fadeLength, startTime, clearQuene, layer);
	}

	public AnimancerState PlayAnimation(AnimationClip in_animationClip, bool loop, float fadeLength, float startTime, bool clearQuene, int layer = 0)
	{
		if (in_animationClip == null || layer >= 2)
		{
			return null;
		}
		if (clearQuene && _dictNowPlayQueue.get_Item(layer) != null && _dictNowPlayQueue.get_Item(layer).Count > 0)
		{
			_dictNowPlayQueue.get_Item(layer).Clear();
		}
		AnimationBlendInfo animationBlendInfo = null;
		if (Layers.get_Item(layer).CurrentState != null && Layers.get_Item(layer).CurrentState.IsPlaying && Layers.get_Item(layer).CurrentState.Clip != null)
		{
			AnimancerState currentState = Layers.get_Item(layer).CurrentState;
			AnimationClip clip = currentState.Clip;
			float b = currentState.Length - currentState.Time;
			CommonModel.CharacterActionBlendData actionBlend = _model.GetActionBlend(clip.name, in_animationClip.name);
			if (actionBlend != null && !actionBlend.actionFrom.IsNullOrEmpty() && actionBlend.blendCurve != null && actionBlend.blendCurve.keys != null && actionBlend.blendCurve.keys.Length != 0)
			{
				float num = Mathf.Min(actionBlend.blendCurve.keys[actionBlend.blendCurve.length - 1].time, b);
				if (num > 0f)
				{
					fadeLength = num;
					animationBlendInfo = new AnimationBlendInfo(clip.name, currentState, num, actionBlend.blendCurve);
				}
			}
		}
		if (fadeLength == 0f)
		{
			_listAnimationBlendInfo.Clear();
			int childCount = Layers.get_Item(layer).ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				AnimancerState child = Layers.get_Item(layer).GetChild(i);
				if (child != null && child != Layers.get_Item(layer).CurrentState && child.IsPlaying)
				{
					child.Weight = 0f;
					child.Stop();
				}
			}
		}
		_paused = false;
		_dictNowAnimationEvent.set_Item(layer, in_animationClip.events);
		AnimancerState animancerState = Layers.get_Item(layer).Play(in_animationClip, fadeLength);
		_dictNowPlayLoop.set_Item(layer, loop);
		if (layer == 0 && animancerState != null)
		{
			if (_model != null && _model != null)
			{
				for (int j = 0; j < _model.actionAuxData.Length; j++)
				{
					if (_model.actionAuxData[j].actionName == in_animationClip.name)
					{
						_baseLayerIgnoreTimeScale = _model.actionAuxData[j].ignoreTimeScale;
					}
				}
			}
			if (animationBlendInfo != null)
			{
				TryAddAnimationBlendInfo(animationBlendInfo);
				AnimationBlendInfo abi = new AnimationBlendInfo(in_animationClip.name, animancerState, animationBlendInfo.Length, animationBlendInfo.Curve);
				TryAddAnimationBlendInfo(abi);
			}
			else if (_listAnimationBlendInfo.Count > 0)
			{
				AnimationBlendInfo abi2 = new AnimationBlendInfo(in_animationClip.name, animancerState, fadeLength, null);
				TryAddAnimationBlendInfo(abi2);
			}
			animancerState.Time = startTime;
			SetMontionContext(animancerState, loop);
			Evaluate();
			ResetBipBone();
			ResetRootBone();
		}
		string animName = in_animationClip.name + _POSTFIX_ANIMATION_SYNC_PLAY;
		PlayAnimation(GetAnimationClip(animName), loop, fadeLength, startTime, clearQuene: false, 1);
		return animancerState;
	}

	public void ClearQueue(int layer = 0)
	{
		if (_dictNowPlayQueue.get_Item(layer) != null)
		{
			_dictNowPlayQueue.get_Item(layer).Clear();
		}
	}

	public void PlayAnimationInQueue(string animationName, bool loop, float fadeLength, float startTime, int layer = 0)
	{
		if (layer < 2)
		{
			_dictNowPlayQueue.get_Item(layer).Add(new QueuePlayCommand
			{
				animationName = animationName,
				loop = loop,
				fadeLength = fadeLength,
				startTime = startTime,
				layer = layer
			});
		}
	}

	public AnimancerState PlayTimeLine(TimelineAsset in_timeLine, float in_fadeLength)
	{
		if (in_timeLine == null)
		{
			return null;
		}
		if (_pas == null)
		{
			_pas = new PlayableAssetState(in_timeLine);
		}
		else
		{
			_pas.Asset = in_timeLine;
		}
		int num = 0;
		AnimancerState result = Layers.get_Item(num).Play(_pas, in_fadeLength);
		_dictNowAnimationEvent.set_Item(num, (AnimationEvent[])null);
		_dictNowPlayLoop.set_Item(num, false);
		_baseLayerIgnoreTimeScale = false;
		ResetBipBone();
		ResetRootBone();
		return result;
	}

	public void ForceCloseTarget(string actionName, Vector3 startPos, Vector3 destPos, float time, Vector3? destRotation, int layer = 0)
	{
		if (layer < 2 || actionName.IsNullOrEmpty())
		{
			_curForceMovement = new ForceMovementInAnimation
			{
				animationName = actionName,
				forceMoveStart = startPos,
				forceMoveDest = destPos,
				forceMoveTime = time,
				forceMoveTimeAccum = 0f,
				forceMoveDestRot = destRotation
			};
		}
	}

	public void ClearForceCloseTarget()
	{
		_curForceMovement = null;
	}

	public bool TickPoseToLastFrame()
	{
		bool flag = false;
		for (int i = 0; i < 2; i++)
		{
			if (Layers.get_Item(i) != null && Layers.get_Item(i).CurrentState != null && Layers.get_Item(i).CurrentState.Clip != null && Layers.get_Item(i).CurrentState.Length > 0f && Layers.get_Item(i).CurrentState.Time < Layers.get_Item(i).CurrentState.Length)
			{
				_dictNowPlayLoop.set_Item(i, false);
				Layers.get_Item(i).CurrentState.Time = Layers.get_Item(i).CurrentState.Length;
				flag = true;
			}
		}
		if (flag)
		{
			Evaluate(0.0001f);
		}
		return flag;
	}

	private void TickAnimationBlend(float deltaTime)
	{
		if (_listAnimationBlendInfo.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int num = _listAnimationBlendInfo.Count - 1; num >= 1; num--)
		{
			AnimationBlendInfo animationBlendInfo = _listAnimationBlendInfo.get_Item(num);
			if (animationBlendInfo.WeightNow.AlmostZero() && animationBlendInfo.BlendSumTime >= animationBlendInfo.Length)
			{
				_listAnimationBlendInfo.RemoveAt(num);
				animationBlendInfo.State?.Stop();
				flag = true;
			}
		}
		float num2 = 1f;
		float num3 = 0f;
		for (int num4 = _listAnimationBlendInfo.Count - 1; num4 >= 1; num4--)
		{
			AnimationBlendInfo animationBlendInfo2 = _listAnimationBlendInfo.get_Item(num4);
			animationBlendInfo2.BlendSumTime += deltaTime;
			float animationBlendInfoWeight = GetAnimationBlendInfoWeight(animationBlendInfo2);
			animationBlendInfo2.WeightNow = animationBlendInfoWeight * num2;
			animationBlendInfo2.State?.SetWeight(animationBlendInfo2.WeightNow);
			num3 += animationBlendInfo2.WeightNow;
			if (num4 == 1)
			{
				AnimationBlendInfo animationBlendInfo3 = _listAnimationBlendInfo.get_Item(0);
				animationBlendInfo3.BlendSumTime += deltaTime;
				animationBlendInfo3.WeightNow = Mathf.Max(0f, 1f - num3);
				animationBlendInfo3.State?.SetWeight(animationBlendInfo3.WeightNow);
			}
			num2 = (1f - animationBlendInfoWeight) * num2;
		}
		if (_listAnimationBlendInfo.Count == 1)
		{
			_listAnimationBlendInfo.get_Item(0).WeightNow = 1f;
			_listAnimationBlendInfo.Clear();
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		tempRemoveKey.Clear();
		foreach (KeyValuePair<string, MotiontContext> item in _dictMotionContex)
		{
			bool flag2 = false;
			for (int i = 0; i < _listAnimationBlendInfo.Count; i++)
			{
				if (_listAnimationBlendInfo.get_Item(i).Name == item.Key)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				item.Value.End();
				tempRemoveKey.Add(item.Key);
			}
		}
		for (int j = 0; j < tempRemoveKey.Count; j++)
		{
			_dictMotionContex.Remove(tempRemoveKey.get_Item(j));
		}
	}

	private float GetAnimationBlendInfoWeight(AnimationBlendInfo abi)
	{
		if (abi != null)
		{
			if (abi.BlendSumTime < abi.Length)
			{
				if (abi.Curve != null)
				{
					float time = abi.Curve.keys[abi.Curve.length - 1].time;
					float num = abi.Length / time;
					float time2 = abi.BlendSumTime * num;
					return Mathf.Clamp01(abi.Curve.Evaluate(time2));
				}
				return abi.BlendSumTime / abi.Length;
			}
			return 1f;
		}
		return 0f;
	}

	private void TryAddAnimationBlendInfo(AnimationBlendInfo abi)
	{
		if (abi == null)
		{
			return;
		}
		for (int num = _listAnimationBlendInfo.Count - 1; num >= 0; num--)
		{
			if (_listAnimationBlendInfo.get_Item(num).Name == abi.Name)
			{
				_listAnimationBlendInfo.RemoveAt(num);
				break;
			}
		}
		_listAnimationBlendInfo.Add(abi);
	}

	private void TickPose(float deltaTime, List<AnimationEvent> out_event)
	{
		float num = 0f;
		float num2 = 0f;
		if (deltaTime > 0f)
		{
			if (Layers.get_Item(0) != null && Layers.get_Item(0).CurrentState != null && Layers.get_Item(0).CurrentState.Clip != null)
			{
				num = Layers.get_Item(0).CurrentState.Time;
			}
			if (Layers.get_Item(1) != null && Layers.get_Item(1).CurrentState != null && Layers.get_Item(1).CurrentState.Clip != null)
			{
				num2 = Layers.get_Item(1).CurrentState.Time;
			}
		}
		for (int i = 0; i < 2; i++)
		{
			if (Layers.get_Item(i) != null && Layers.get_Item(i).CurrentState != null && Layers.get_Item(i).CurrentState.Clip != null && Layers.get_Item(i).CurrentState.Length > 0f && Layers.get_Item(i).CurrentState.Time + deltaTime > Layers.get_Item(i).CurrentState.Length && _dictNowPlayLoop.get_Item(i))
			{
				float num3 = Layers.get_Item(i).CurrentState.Time + deltaTime - Layers.get_Item(i).CurrentState.Length;
				Layers.get_Item(i).CurrentState.Time = 0f;
				deltaTime = num3;
			}
		}
		Evaluate(deltaTime);
		if (!(deltaTime > 0f))
		{
			return;
		}
		for (int j = 0; j < 2; j++)
		{
			if (_dictNowAnimationEvent.get_Item(j) == null || _dictNowAnimationEvent.get_Item(j).Length == 0)
			{
				continue;
			}
			AnimationEvent[] array = _dictNowAnimationEvent.get_Item(j);
			float num4 = ((j == 0) ? num : num2);
			if (Layers.get_Item(j) == null || Layers.get_Item(j).CurrentState == null || !(Layers.get_Item(j).CurrentState.Clip != null) || !(Layers.get_Item(j).CurrentState.Length > 0f))
			{
				continue;
			}
			float num5 = num4;
			float time = Layers.get_Item(j).CurrentState.Time;
			if (time > num5)
			{
				if (!(_model != null))
				{
					continue;
				}
				for (int k = 0; k < array.Length; k++)
				{
					if (array[k] != null && array[k].time >= num5 && array[k].time < time)
					{
						out_event.Add(array[k]);
					}
				}
				continue;
			}
			time = Layers.get_Item(j).CurrentState.Time;
			if (_model != null)
			{
				for (int l = 0; l < array.Length; l++)
				{
					if (array[l] != null && array[l].time >= num5 && array[l].time < time)
					{
						out_event.Add(array[l]);
					}
				}
			}
			num5 = 0f;
			time = Layers.get_Item(j).CurrentState.Time;
			if (!(_model != null))
			{
				continue;
			}
			for (int m = 0; m < array.Length; m++)
			{
				if (array[m] != null && array[m].time >= num5 && array[m].time < time)
				{
					out_event.Add(array[m]);
				}
			}
		}
	}

	private void TickMotion(float deltaTime)
	{
		foreach (KeyValuePair<string, MotiontContext> item in _dictMotionContex)
		{
			item.Value.Tick(deltaTime);
		}
	}

	private void SetMontionContext(AnimancerState state, bool loop)
	{
		_curForceMovement = null;
		if (!_modelRootMotionValid || state.Clip == null || !_animationMotionCurveCache.ContainsKey(state.Clip.name))
		{
			return;
		}
		tempRemoveKey.Clear();
		foreach (KeyValuePair<string, MotiontContext> item in _dictMotionContex)
		{
			bool flag = false;
			for (int i = 0; i < _listAnimationBlendInfo.Count; i++)
			{
				if (_listAnimationBlendInfo.get_Item(i).Name == item.Key)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				item.Value.End();
				tempRemoveKey.Add(item.Key);
			}
		}
		for (int j = 0; j < tempRemoveKey.Count; j++)
		{
			_dictMotionContex.Remove(tempRemoveKey.get_Item(j));
		}
		int hashCode = state.GetHashCode();
		if (!_animationClipContextCache.TryGetValue(hashCode, out var value))
		{
			AnimationMotionCurve motionCurve = _animationMotionCurveCache.get_Item(state.Clip.name);
			value = new AnimationClipContext(state.Clip, motionCurve, _cachedTrans, loop);
			_animationClipContextCache.set_Item(hashCode, value);
		}
		if (value != null)
		{
			value.SetMotionScale(Vector3.one, float.MinValue);
			value.Start(state.Time, _model.rootBone.transform);
			if (!_dictMotionContex.ContainsKey(state.Clip.name))
			{
				_dictMotionContex.Add(state.Clip.name, value);
			}
			else
			{
				Debug.LogError("奇怪的事情发生了，联系曹文杰");
			}
		}
	}

	private void ResetBipBone()
	{
	}

	private void ResetRootBone()
	{
		if (_rootBone != null)
		{
			if (_rootBone != _bipBone)
			{
				_rootBone.localPosition = _rootLocalPositionOri;
			}
			else
			{
				GLMisc.SetLocalXZ(_rootBone, _rootLocalPositionOri.x, _rootLocalPositionOri.z);
			}
		}
	}
}

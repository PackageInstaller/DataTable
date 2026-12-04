using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class Effect : IReusableClass
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Transform> _003C_003Et__builder;

		public Effect _003C_003E4__this;

		public EffectInitParam initParam;

		private uint _003CnOldID_003E5__2;

		private BattleSceneEntityView _003CrEntity_003E5__3;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Effect effect = _003C_003E4__this;
			Transform result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				_003CnOldID_003E5__2 = effect.GUID;
				if (!string.IsNullOrEmpty(initParam.effectPath))
				{
					effect._effectPath = initParam.effectPath;
					_003CrEntity_003E5__3 = ManagerCenter.Entity.Get(effect._effectPath, 5) as BattleSceneEntityView;
					effect.entity = _003CrEntity_003E5__3;
					awaiter = _003CrEntity_003E5__3.Load().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00cb;
				}
				result = null;
				goto end_IL_000e;
				IL_00cb:
				if (awaiter.GetResult() == EntityLoadState.Error)
				{
					result = null;
				}
				else if (effect.entity == null || effect.entity != _003CrEntity_003E5__3 || effect.GUID != _003CnOldID_003E5__2)
				{
					result = null;
				}
				else
				{
					Transform transform = effect.entity.transform;
					_003CrEntity_003E5__3 = null;
					result = transform;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static uint idGen;

	public uint GUID;

	[ClassPoolCheckIgnore]
	private uint _loadVersion;

	private BattleSceneEntityView _entity;

	private bool isLoop;

	private Action<Effect> onDestroy;

	private float duration;

	private bool playByManager;

	private bool _ending;

	private float _curPlayTime;

	public bool isEnd;

	private string _effectPath;

	private EffectControlBehaviour _controller;

	private Quaternion _rotation = Quaternion.identity;

	private TransformHold _runtimeTransformHold;

	private bool _transformHoldAddedAtRuntime;

	private EffectInitParam _curPlayParam;

	private BattleSceneEntityView entity
	{
		get
		{
			return _entity;
		}
		set
		{
			if (_entity != null)
			{
				BattleSceneEntityView battleSceneEntityView = _entity;
				_entity = null;
				battleSceneEntityView.Put();
			}
			_entity = value;
		}
	}

	public float curPlayTime => _curPlayTime;

	public Vector3 targetPos
	{
		set
		{
			if ((bool)_controller)
			{
				_controller.targetPos = value;
			}
		}
	}

	public Vector3 targetScale
	{
		set
		{
			if ((bool)_controller)
			{
				_controller.targetScale = value;
			}
		}
	}

	private EffectControlBehaviour.EEffectStageType curPlayStage
	{
		get
		{
			return _controller.curPlayStage;
		}
		set
		{
			_controller.curPlayStage = value;
		}
	}

	public uint MaxStore => 10u;

	public void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		if (!_controller)
		{
			return;
		}
		_curPlayTime += deltaTime;
		if (playByManager)
		{
			if (!_ending && !isLoop)
			{
				if (_curPlayTime >= duration)
				{
					Singleton<BattleEffectManager>.Instance.EnterEndStage(this);
				}
			}
			else if (!_ending && isLoop && (bool)_controller && !_controller.loop && _curPlayTime >= (_controller.threePart ? (_controller.startDuration + _controller.loopDuration) : _controller.allDuration))
			{
				_curPlayTime = _controller.RestartLoop();
			}
			_controller.OnUpdate(deltaTime, unScaledDeltaTime);
		}
		isEnd = _controller.isEnd;
	}

	public bool OnEndUpdate(float deltaTime, float unScaledDeltaTime)
	{
		if (!_controller)
		{
			return false;
		}
		_controller.OnUpdate(deltaTime, unScaledDeltaTime);
		return _controller.isEnd;
	}

	public void Simulate(double curTime)
	{
		_curPlayTime = (float)curTime;
		if ((bool)_controller)
		{
			_controller.ParticleSimulate(_curPlayTime);
		}
	}

	public void Rusume()
	{
		if ((bool)_controller)
		{
			_controller.Rusume();
		}
	}

	public void Initialize(uint nGUID = 0u)
	{
		if (nGUID == 0)
		{
			nGUID = GetInstId();
		}
		GUID = nGUID;
	}

	public void Play(EffectInitParam initParam)
	{
		_ending = false;
		isEnd = false;
		_curPlayParam = initParam;
		isLoop = initParam.isLoop;
		onDestroy = initParam.onDestroy;
		playByManager = initParam.playByManager;
		_curPlayTime = 0f;
		if (!_controller)
		{
			return;
		}
		if (!isLoop)
		{
			float num = 3f;
			if (_controller != null && _controller.duration > 0f)
			{
				num = _controller.duration + 0.1f;
			}
			duration = num;
		}
		_controller.Play(EffectControlBehaviour.EEffectStageType.Start, _curPlayParam.bindComp, initParam.targetPos);
	}

	public async UniTaskVoid LoadAndPlay(EffectInitParam initParam)
	{
		uint version = ++_loadVersion;
		uint id = GUID;
		_rotation = initParam.rotation;
		bool started = false;
		try
		{
			Transform transform = await Load(initParam);
			if (_loadVersion == version && GUID == id && !isEnd)
			{
				initParam.rotation = _rotation;
				if ((bool)transform && SetPlayParam(transform, initParam) && _loadVersion == version && GUID == id && !isEnd)
				{
					Play(initParam);
					started = true;
				}
			}
		}
		finally
		{
			if (!started && _loadVersion == version && GUID == id)
			{
				FinishWithoutPlayback();
			}
		}
	}

	private void FinishWithoutPlayback()
	{
		_loadVersion++;
		_ending = true;
		isEnd = true;
		RemoveRuntimeTransformHold();
		_controller = null;
		ReleaseEntity();
	}

	public void EnterEndStage()
	{
		if (_ending)
		{
			return;
		}
		_ending = true;
		if ((bool)_controller)
		{
			if (curPlayStage != EffectControlBehaviour.EEffectStageType.End)
			{
				curPlayStage = EffectControlBehaviour.EEffectStageType.End;
			}
		}
		else
		{
			FinishWithoutPlayback();
		}
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__38))]
	private UniTask<Transform> Load(EffectInitParam initParam)
	{
		_003CLoad_003Ed__38 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<Transform>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.initParam = initParam;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public bool SetPlayParam(Transform effectTrans, EffectInitParam initParam)
	{
		if (!effectTrans)
		{
			return false;
		}
		uint loadVersion = _loadVersion;
		uint gUID = GUID;
		RemoveRuntimeTransformHold();
		if (initParam.parent != null)
		{
			effectTrans.SetParent(initParam.parent);
		}
		if (_loadVersion != loadVersion || GUID != gUID || isEnd)
		{
			return false;
		}
		if ((initParam.vfxSpace & EVFXSpace.LocalPosition) != 0)
		{
			effectTrans.localPosition = initParam.pos;
		}
		else
		{
			effectTrans.position = initParam.pos;
		}
		if ((initParam.vfxSpace & EVFXSpace.LocalRotation) != 0)
		{
			effectTrans.localRotation = initParam.rotation;
		}
		else
		{
			effectTrans.rotation = initParam.rotation;
		}
		if (TryGetWorldDirectionRotation(initParam.direction, out var rotation))
		{
			effectTrans.rotation = rotation;
		}
		_rotation = effectTrans.rotation;
		effectTrans.localScale = Vector3.one * initParam.scale;
		_controller = effectTrans.GetComponent<EffectControlBehaviour>();
		if (!_controller)
		{
			return false;
		}
		if (initParam.vfxSpace == EVFXSpace.LocalPosition)
		{
			PrepareTransformHold(effectTrans);
		}
		duration = _controller.duration;
		return true;
	}

	public bool TryGetRotation(out Quaternion rotation)
	{
		rotation = _rotation;
		if (!_ending)
		{
			return !isEnd;
		}
		return false;
	}

	public void SetRotation(Quaternion rotation)
	{
		if (_ending || isEnd)
		{
			return;
		}
		_rotation = rotation;
		if ((bool)_controller)
		{
			Transform transform = _controller.transform;
			if (!transform.rotation.Equals(rotation))
			{
				transform.rotation = rotation;
				_runtimeTransformHold?.RefreshHold();
			}
		}
	}

	private static bool TryGetWorldDirectionRotation(EWorldDirection direction, out Quaternion rotation)
	{
		switch (direction)
		{
		case EWorldDirection.North:
			rotation = Quaternion.Euler(0f, 0f, 0f);
			return true;
		case EWorldDirection.East:
			rotation = Quaternion.Euler(0f, 90f, 0f);
			return true;
		case EWorldDirection.South:
			rotation = Quaternion.Euler(0f, 180f, 0f);
			return true;
		case EWorldDirection.West:
			rotation = Quaternion.Euler(0f, 270f, 0f);
			return true;
		default:
			rotation = default;
			return false;
		}
	}

	private void PrepareTransformHold(Transform effectTrans)
	{
		_runtimeTransformHold = effectTrans.GetComponent<TransformHold>();
		if (_runtimeTransformHold == null)
		{
			_runtimeTransformHold = effectTrans.gameObject.AddComponent<TransformHold>();
			_runtimeTransformHold.IsRuntimeEffectHold = true;
		}
		_transformHoldAddedAtRuntime = _runtimeTransformHold.IsRuntimeEffectHold;
		if (_transformHoldAddedAtRuntime)
		{
			_runtimeTransformHold.holdPosition = false;
			_runtimeTransformHold.holdRotation = true;
			_runtimeTransformHold.enabled = true;
		}
		_runtimeTransformHold.RefreshHold();
	}

	private void RemoveRuntimeTransformHold()
	{
		if (_runtimeTransformHold != null && _transformHoldAddedAtRuntime)
		{
			_runtimeTransformHold.enabled = false;
		}
		_runtimeTransformHold = null;
		_transformHoldAddedAtRuntime = false;
	}

	public static uint GetInstId()
	{
		return ++idGen;
	}

	private void Clear()
	{
		onDestroy?.Invoke(this);
		RemoveRuntimeTransformHold();
		ReleaseEntity();
		GUID = 0u;
		isLoop = false;
		_ending = false;
		onDestroy = null;
		_controller = null;
		_rotation = Quaternion.identity;
		_effectPath = null;
		isEnd = false;
		duration = 0f;
		_curPlayTime = 0f;
	}

	public void OnReset()
	{
		_loadVersion++;
		Clear();
		_curPlayParam = default;
		playByManager = false;
	}

	public void FreeController()
	{
		RemoveRuntimeTransformHold();
		_controller = null;
	}

	private void ReleaseEntity()
	{
		BattleSceneEntityView battleSceneEntityView = _entity;
		_entity = null;
		battleSceneEntityView?.Put();
	}
}

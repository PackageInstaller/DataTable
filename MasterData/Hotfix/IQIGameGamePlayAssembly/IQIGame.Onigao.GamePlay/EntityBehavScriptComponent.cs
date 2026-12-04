using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityBehavScriptComponent : TReusableEvtComponent, IInterruptibleComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNavigateTo_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EntityBehavScriptComponent _003C_003E4__this;

		public Vector3 targetPos;

		public float speedRatio;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityBehavScriptComponent entityBehavScriptComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = entityBehavScriptComponent._navigationCom.NavigateTo(targetPos, speedRatio).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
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

	private ConfigBehavScript _scriptCfg;

	private ConfigBehavScriptNode _curNodeCfg;

	private Vector3 _initEntityPos;

	private string behavScriptName;

	private EntityAutoNavigationComponent _navigationCom;

	private uint _curTimer;

	private bool _isInterrupted;

	private int _loopStartNodePlayedCount;

	private EntityAnimationComponent _animCom;

	private EntityMoveComponent _moveCom;

	private ResLoader _scriptLoader;

	[ClassPoolCheckIgnore]
	private ulong _playVersion;

	private bool _isResetting;

	private const float ActionTransformDuration = 0.5f;

	private bool _isAdjustingActionTransform;

	private float _actionTransformElapsed;

	private Vector3 _actionStartPosition;

	private Vector3 _actionStartEuler;

	private bool _hasAnimationToRestore;

	private int _playingActionCid;

	private float _animationStartTime;

	public override uint MaxStore => 100u;

	public event Action<string> onSwitchToNextScript;

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		_navigationCom = _entity.GetComponent<EntityAutoNavigationComponent>(ETComponentType.EntityNavigation);
		if (_navigationCom == null)
		{
			_navigationCom = _entity.AddComponentWithPool<EntityAutoNavigationComponent>(ETComponentType.EntityNavigation);
		}
		_animCom = _entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation);
		_moveCom = _entity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
		_isInterrupted = entity is TViewEntity tViewEntity && tViewEntity.isActionPaused;
	}

	public void Play(string behavScriptName)
	{
		if (!_isResetting)
		{
			ulong num = ++_playVersion;
			bool isInterrupted = _isInterrupted;
			Stop();
			_isInterrupted = isInterrupted;
			if (num == _playVersion && !_isResetting)
			{
				InnerPlay(behavScriptName, num).Forget();
			}
		}
	}

	private async UniTaskVoid InnerPlay(string behavScriptName, ulong version)
	{
		if (string.IsNullOrEmpty(behavScriptName) || this.behavScriptName == behavScriptName)
		{
			return;
		}
		ResLoader resLoader = (_scriptLoader = ResLoader.Create());
		try
		{
			TextAsset textAsset = await resLoader.LoadABAssetAwait<TextAsset>(PathConstant.GetBehavScriptPath(behavScriptName));
			if (version != _playVersion || _entity == null || _isResetting)
			{
				return;
			}
			if (textAsset == null)
			{
				LogGame.LogError("读取BehavScript配置[" + behavScriptName + "]失败，配置为空!");
				return;
			}
			ByteBuf buf = new ByteBuf(textAsset.bytes);
			try
			{
				_scriptCfg = buf.DeSerializeObject<ConfigBehavScript>();
			}
			catch (Exception)
			{
				LogGame.LogError("解析BehavScript配置[" + behavScriptName + "]失败!");
				throw;
			}
		}
		finally
		{
			if (version == _playVersion && _scriptLoader == resLoader)
			{
				_scriptLoader = null;
				resLoader.Put2Pool();
			}
		}
		if (version == _playVersion && _entity != null && !_isResetting)
		{
			_curNodeCfg = _scriptCfg.GetStartNode();
			_initEntityPos = _entity.unityPosOfData;
			this.behavScriptName = behavScriptName;
			if (!_isInterrupted)
			{
				DoAction().Forget();
			}
		}
	}

	private async UniTaskVoid DoAction()
	{
		bool isSuccess = false;
		ConfigBehavScriptNode curNodeCfg = _curNodeCfg;
		if (curNodeCfg is ConfigBSNodeTemporaryHide cfgHide)
		{
			ClearAnimationRestore();
			if (cfgHide.duration > 0 || cfgHide.targetPosition != IQIGame.Onigao.Framework.Vector3Int.zero)
			{
				ulong version = _playVersion;
				ConfigBehavScriptNode node = _curNodeCfg;
				_entity.SetTemporarilyHidden(hidden: true);
				if (cfgHide.duration > 0)
				{
					_curTimer = ManagerCenter.Timer.StartOneTimer(cfgHide.duration.MillisecToSec());
					try
					{
						await _curTimer.AwaitTimer();
					}
					catch (OperationCanceledException)
					{
						return;
					}
				}
				if (version != _playVersion || _isResetting || _isInterrupted || _curNodeCfg != node)
				{
					return;
				}
				_curTimer = 0u;
				if (cfgHide.targetPosition != IQIGame.Onigao.Framework.Vector3Int.zero)
				{
					bool flag = TryTeleport(cfgHide.targetPosition);
					if (version != _playVersion || _isResetting || _isInterrupted || _curNodeCfg != node)
					{
						return;
					}
					if (!flag)
					{
						LogGame.LogError($"行为脚本[{behavScriptName}]隐藏节点[{node.id}]结束传送失败，脚本停止。");
						Stop();
						return;
					}
				}
				_entity.SetTemporarilyHidden(hidden: false);
			}
			isSuccess = true;
		}
		else if (_curNodeCfg is ConfigBSNodeAnimation { actionCid: var actionCid, duration: var time } configBSNodeAnimation)
		{
			if (configBSNodeAnimation.extraActionCids.Count > 0)
			{
				int maxExclusive = configBSNodeAnimation.extraActionCids.Count + 1;
				int num = UnityEngine.Random.Range(0, maxExclusive);
				if (num > 0)
				{
					actionCid = configBSNodeAnimation.extraActionCids.get_Item(num - 1);
					time = configBSNodeAnimation.extraDurations.get_Item(num - 1);
				}
			}
			isSuccess = PlayAnimation(actionCid);
			if (isSuccess)
			{
				StartActionTransform(configBSNodeAnimation);
			}
			float interval = Mathf.Max(time.MillisecToSec(), 0.5f);
			_curTimer = ManagerCenter.Timer.StartOneTimer(interval);
			try
			{
				await _curTimer.AwaitTimer();
			}
			catch (OperationCanceledException)
			{
				return;
			}
			_curTimer = 0u;
			UpdateActionTransform(0.5f);
		}
		else if (_curNodeCfg is ConfigBSNodeTeleport configBSNodeTeleport)
		{
			ulong playVersion = _playVersion;
			ConfigBehavScriptNode curNodeCfg2 = _curNodeCfg;
			isSuccess = TryTeleport(configBSNodeTeleport.targetPosition);
			if (playVersion != _playVersion || _isResetting || _isInterrupted || _curNodeCfg != curNodeCfg2)
			{
				return;
			}
			if (!isSuccess)
			{
				LogGame.LogError($"行为脚本[{behavScriptName}]瞬移节点[{curNodeCfg2.id}]失败，脚本停止。");
				Stop();
				return;
			}
		}
		else
		{
			curNodeCfg = _curNodeCfg;
			if (curNodeCfg is ConfigBSNodeNavigation cfgNavi)
			{
				ClearAnimationRestore();
				_moveCom?.ClearActionPosition();
				_animCom?.ResetAnim();
				Vector3 refPos = (cfgNavi.isRelativePos ? _initEntityPos : Vector3.zero);
				for (int i = 0; i < cfgNavi.targetPosList.Count; i++)
				{
					Vector3 targetPos = refPos + GameMathUtil.LogicPos2UnityPos(cfgNavi.targetPosList.get_Item(i));
					isSuccess = await NavigateTo(targetPos, cfgNavi.speedRatios.get_Item(i));
					if (!isSuccess)
					{
						LogGame.LogWarning($"导航到 {targetPos} 失败，该行为节点中断。");
						break;
					}
				}
			}
		}
		if (!isSuccess || _isInterrupted)
		{
			return;
		}
		int loopStartId = _scriptCfg.GetLoopStartId();
		if (_curNodeCfg.id == loopStartId)
		{
			_loopStartNodePlayedCount++;
		}
		if (_curNodeCfg.nextId <= 0 || (_scriptCfg.loopCount > 0 && _curNodeCfg.nextId == loopStartId && _loopStartNodePlayedCount >= _scriptCfg.loopCount))
		{
			StopAndCheckNextScript();
			return;
		}
		_curTimer = ManagerCenter.Timer.StartOneTimer(_curNodeCfg.switchDelay.MillisecToSec());
		try
		{
			await _curTimer.AwaitTimer();
		}
		catch (OperationCanceledException)
		{
			return;
		}
		_curTimer = 0u;
		if (!_isInterrupted)
		{
			if (!_scriptCfg.nodes.TryGetValue(_curNodeCfg.nextId, out var value))
			{
				LogGame.LogError($"找不到下一个节点id：{_curNodeCfg.nextId}");
				Stop();
			}
			else
			{
				_curNodeCfg = value;
				DoAction().Forget();
			}
		}
	}

	public void Break()
	{
		bool hasAnimationToRestore = _hasAnimationToRestore;
		ClearAnimationRestore();
		if (_isInterrupted)
		{
			return;
		}
		_isInterrupted = true;
		EndTemporaryHide();
		if (_scriptCfg == null)
		{
			if (hasAnimationToRestore)
			{
				_animCom?.RestoreDefaultAnimation();
			}
		}
		else
		{
			ClearActionTransform();
			StopTimer();
			_navigationCom?.Stop(force: true, breakNavPath: true);
			_moveCom?.StopMove(stopAnimationNow: true);
			_animCom?.RestoreDefaultAnimation();
		}
	}

	public void Continue()
	{
		if (_isInterrupted)
		{
			_isInterrupted = false;
			if (_curNodeCfg != null)
			{
				DoAction().Forget();
			}
		}
	}

	void IInterruptibleComponent.Pause()
	{
		Break();
	}

	void IInterruptibleComponent.Resume()
	{
		Continue();
	}

	private void StopTimer()
	{
		if (_curTimer != 0)
		{
			uint curTimer = _curTimer;
			_curTimer = 0u;
			curTimer.StopTimer();
		}
	}

	private void StartActionTransform(ConfigBSNodeAnimation cfg)
	{
		ClearActionTransform();
		if (cfg.targetPosition.Equals(Vector3.zero) && cfg.targetRotationY == 0f)
		{
			return;
		}
		if (_moveCom == null)
		{
			LogGame.LogError("动作定位失败，实体缺少移动组件。");
			return;
		}
		_entity.transform.DOKill();
		_actionStartPosition = _entity.transform.position;
		if (!cfg.targetPosition.Equals(Vector3.zero))
		{
			_moveCom.SetActionPosition(_actionStartPosition);
		}
		_actionStartEuler = (_entity.transform.isValueNull ? _entity.unityRotationOfData.eulerAngles : _entity.transform.rotation.eulerAngles);
		_isAdjustingActionTransform = true;
	}

	public override void OnUpdate(float deltaTime)
	{
		UpdateActionTransform(deltaTime);
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		if (eventType == TComponentEvent.OnEntityObjectLoaded && _hasAnimationToRestore && !_isInterrupted)
		{
			_animCom?.RestoreAnimAction(_playingActionCid, Time.time - _animationStartTime);
		}
	}

	private void UpdateActionTransform(float deltaTime)
	{
		if (_isAdjustingActionTransform && _curNodeCfg is ConfigBSNodeAnimation configBSNodeAnimation)
		{
			_actionTransformElapsed += deltaTime;
			float num = Mathf.Clamp01(_actionTransformElapsed / 0.5f);
			float t = Mathf.SmoothStep(0f, 1f, num);
			if (!configBSNodeAnimation.targetPosition.Equals(Vector3.zero) && _moveCom.TryGetActionPosition(out var _))
			{
				_moveCom.SetActionPosition(Vector3.Lerp(_actionStartPosition, configBSNodeAnimation.targetPosition, t));
			}
			if (configBSNodeAnimation.targetRotationY != 0f)
			{
				Vector3 actionStartEuler = _actionStartEuler;
				actionStartEuler.y = Mathf.LerpAngle(_actionStartEuler.y, configBSNodeAnimation.targetRotationY, t);
				_moveCom.SetActionRotation(actionStartEuler);
			}
			if (num >= 1f)
			{
				ClearActionTransform();
			}
		}
	}

	private void ClearActionTransform()
	{
		_isAdjustingActionTransform = false;
		_actionTransformElapsed = 0f;
		_actionStartPosition = default;
		_actionStartEuler = default;
	}

	private bool PlayAnimation(int actionCid)
	{
		if (_animCom == null)
		{
			LogGame.LogError("脚本播放失败，尝试播放动画发现实体缺少动画组件。");
			return false;
		}
		_hasAnimationToRestore = true;
		_playingActionCid = actionCid;
		_animationStartTime = Time.time;
		_animCom.StartAnimAction(actionCid);
		return true;
	}

	private void ClearAnimationRestore()
	{
		_hasAnimationToRestore = false;
		_playingActionCid = 0;
		_animationStartTime = 0f;
	}

	[AsyncStateMachine(typeof(_003CNavigateTo_003Ed__42))]
	private UniTask<bool> NavigateTo(Vector3 targetPos, float speedRatio)
	{
		_003CNavigateTo_003Ed__42 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.targetPos = targetPos;
		stateMachine.speedRatio = speedRatio;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private bool TryTeleport(IQIGame.Onigao.Framework.Vector3Int targetPosition)
	{
		ulong playVersion = _playVersion;
		ConfigBehavScriptNode curNodeCfg = _curNodeCfg;
		ClearAnimationRestore();
		ClearActionTransform();
		_navigationCom?.Stop(force: true, breakNavPath: true);
		if (playVersion != _playVersion || _isResetting || _isInterrupted || _curNodeCfg != curNodeCfg)
		{
			return false;
		}
		_animCom?.ResetAnim();
		return _entity.TryTeleport(GameMathUtil.LogicPos2UnityPos(targetPosition));
	}

	private void StopAndCheckNextScript()
	{
		string nextScript = _scriptCfg.nextScript;
		Stop(preserveActionPosition: true);
		if (!string.IsNullOrEmpty(nextScript) && onSwitchToNextScript != null)
		{
			onSwitchToNextScript(nextScript);
		}
	}

	private void Stop(bool preserveActionPosition = false)
	{
		EndTemporaryHide();
		ClearActionTransform();
		if (!preserveActionPosition)
		{
			ClearAnimationRestore();
			_moveCom?.ClearActionPosition();
		}
		CancelScriptLoad();
		StopTimer();
		_navigationCom?.Stop(force: true);
		ClearScriptData();
	}

	private void CancelScriptLoad()
	{
		ResLoader scriptLoader = _scriptLoader;
		_scriptLoader = null;
		scriptLoader?.Put2Pool();
	}

	private void ClearScriptData()
	{
		_scriptCfg = null;
		_curNodeCfg = null;
		_initEntityPos = default;
		behavScriptName = null;
		_curTimer = 0u;
		_isInterrupted = false;
	}

	private void EndTemporaryHide()
	{
		if (_curNodeCfg is ConfigBSNodeTemporaryHide)
		{
			_entity?.SetTemporarilyHidden(hidden: false);
		}
	}

	public override void OnPoolReset()
	{
		_isResetting = true;
		_playVersion++;
		try
		{
			EndTemporaryHide();
			ClearAnimationRestore();
			ClearActionTransform();
			_moveCom?.ClearActionPosition();
			CancelScriptLoad();
			StopTimer();
			_navigationCom?.ForceEndTask();
			ClearScriptData();
			_navigationCom = null;
			_loopStartNodePlayedCount = 0;
			onSwitchToNextScript = null;
			_animCom = null;
			_moveCom = null;
		}
		finally
		{
			_isResetting = false;
		}
	}
}

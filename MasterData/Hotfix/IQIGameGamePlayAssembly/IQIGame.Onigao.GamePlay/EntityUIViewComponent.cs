using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityUIViewComponent : TReusableEvtComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowHeadDialogByBubble_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int bubble;

		public EntityUIViewComponent _003C_003E4__this;

		private CfgEntityBubble _003CcfgBubble_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityUIViewComponent entityUIViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0134;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01be;
				}
				_003CcfgBubble_003E5__2 = TableCenter.entityBubble.Get(bubble);
				if (_003CcfgBubble_003E5__2 != null)
				{
					Vector2 uiOffset = Vector2.zero;
					if (_003CcfgBubble_003E5__2.PositionOffset.Count == 2)
					{
						uiOffset = new Vector2(_003CcfgBubble_003E5__2.PositionOffset.get_Item(0), _003CcfgBubble_003E5__2.PositionOffset.get_Item(1));
					}
					if (_003CcfgBubble_003E5__2.ActionID != 0 && !entityUIViewComponent.entity.isPlayerAvatarEntity)
					{
						entityUIViewComponent.entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation).PlayBubbleAnimation(_003CcfgBubble_003E5__2.ActionID);
					}
					awaiter = entityUIViewComponent.ShowHeadLightDialog(_003CcfgBubble_003E5__2, uiOffset).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0134;
				}
				LogGame.LogError("EntityBubble config is null,id:" + bubble);
				result = false;
				goto end_IL_000e;
				IL_01be:
				bool flag = awaiter.GetResult();
				goto IL_01c7;
				IL_0134:
				if (awaiter.GetResult())
				{
					flag = _003CcfgBubble_003E5__2.JumpId <= 0;
					if (!flag)
					{
						awaiter = entityUIViewComponent.ShowHeadDialogByBubble(_003CcfgBubble_003E5__2.JumpId).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01be;
					}
					goto IL_01c7;
				}
				result = false;
				goto end_IL_000e;
				IL_01c7:
				result = flag;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcfgBubble_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcfgBubble_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowHeadLightDialog_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EntityUIViewComponent _003C_003E4__this;

		public CfgEntityBubble cfgBubble;

		public Vector2 uiOffset;

		private UILightDialog _003CdialogWindow_003E5__2;

		private int _003CrequestVersion_003E5__3;

		private UINLightDialogItem _003Citem_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityUIViewComponent entityUIViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00f6;
				}
				entityUIViewComponent.HideSpeechBubble();
				_003CdialogWindow_003E5__2 = ManagerCenter.UI.GetEntityUI<UILightDialog>();
				if (_003CdialogWindow_003E5__2 != null)
				{
					EntityAudioComponent component = entityUIViewComponent.entity.GetComponent<EntityAudioComponent>(ETComponentType.EntityAudio);
					if (component != null)
					{
						component.PlaySoundEffect(990002);
					}
					else
					{
						LogGame.LogError($"气泡音效播放错误，实体上没有找到音效组件。EntityBubble.Id：{cfgBubble.Id}，实体mcid：{entityUIViewComponent.entity.mcid}");
					}
					_003CrequestVersion_003E5__3 = ++entityUIViewComponent._dialogRequestVersion;
					_003Citem_003E5__4 = _003CdialogWindow_003E5__2.CreateDialogItem();
					entityUIViewComponent._lighDialogItem = _003Citem_003E5__4;
					goto IL_00f6;
				}
				LogGame.LogWarning(string.Format("{0}未开启。cfgBubble.Id: {1}", "UILightDialog", cfgBubble?.Id));
				result = false;
				goto end_IL_000e;
				IL_00f6:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						_003Citem_003E5__4.SetFllowTarget(entityUIViewComponent._entity.transform, Vector3.up, uiOffset);
						awaiter = _003Citem_003E5__4.StartDialog(cfgBubble, entityUIViewComponent._entity.name).GetAwaiter();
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
					awaiter.GetResult();
					result = entityUIViewComponent._dialogRequestVersion == _003CrequestVersion_003E5__3 && _003Citem_003E5__4.isActive && !_003Citem_003E5__4.isDisposed;
				}
				finally
				{
					if (num < 0 && entityUIViewComponent._dialogRequestVersion == _003CrequestVersion_003E5__3)
					{
						entityUIViewComponent._dialogRequestVersion++;
						entityUIViewComponent._lighDialogItem = null;
						if (!_003Citem_003E5__4.isDisposed)
						{
							_003CdialogWindow_003E5__2.PutPoolDialogItem(_003Citem_003E5__4);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdialogWindow_003E5__2 = null;
				_003Citem_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdialogWindow_003E5__2 = null;
			_003Citem_003E5__4 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowHeadAlertView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EntityUIViewComponent _003C_003E4__this;

		public int stepAlertValue;

		public Vector2 uiOffset;

		public LevelCharacterEntity targetEntity;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityUIViewComponent entityUIViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				entityUIViewComponent._alertValue = stepAlertValue;
				if (entityUIViewComponent._uiAlertItem != null)
				{
					goto IL_004a;
				}
				UILightDialog entityUI = ManagerCenter.UI.GetEntityUI<UILightDialog>();
				if (entityUI != null)
				{
					entityUIViewComponent._uiAlertItem = entityUI.CreateAlertItem();
					goto IL_004a;
				}
				result = false;
				goto end_IL_000e;
				IL_00ec:
				result = awaiter.GetResult();
				goto end_IL_000e;
				IL_004a:
				entityUIViewComponent._uiAlertItem.SetFllowTarget(entityUIViewComponent._entity, Vector3.up, uiOffset);
				if (stepAlertValue > 0 && stepAlertValue < 100)
				{
					entityUIViewComponent._alertTargetEntity = targetEntity;
				}
				else
				{
					entityUIViewComponent._alertTargetEntity = null;
				}
				awaiter = entityUIViewComponent.SetAlertValue(stepAlertValue).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00ec;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetAlertValue_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EntityUIViewComponent _003C_003E4__this;

		public int stepAlertValue;

		private UIAlertItem _003Citem_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityUIViewComponent entityUIViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				if (entityUIViewComponent._uiAlertItem == null)
				{
					result = false;
				}
				else
				{
					entityUIViewComponent._uiAlertItem.SetAlert(stepAlertValue);
					if (stepAlertValue == 0 || stepAlertValue == 100)
					{
						_003Citem_003E5__2 = entityUIViewComponent._uiAlertItem;
						awaiter = _003Citem_003E5__2.TweenHide().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d1;
					}
					if (entityUIViewComponent._uiAlertItem.isHiding)
					{
						entityUIViewComponent._uiAlertItem.CancelHide();
					}
					result = true;
				}
				goto end_IL_000e;
				IL_00d1:
				bool result2 = awaiter.GetResult();
				if (entityUIViewComponent._uiAlertItem != _003Citem_003E5__2 || (!result2 && _003Citem_003E5__2.isActive && !_003Citem_003E5__2.isDisposed))
				{
					result = entityUIViewComponent._uiAlertItem != null;
				}
				else
				{
					entityUIViewComponent._uiAlertItem = null;
					entityUIViewComponent._alertTargetEntity = null;
					entityUIViewComponent._alertValue = 0f;
					if (!_003Citem_003E5__2.isDisposed)
					{
						ManagerCenter.UI.GetEntityUI<UILightDialog>()?.PutPoolAlertItem(_003Citem_003E5__2);
					}
					result = false;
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

	protected UINLightDialogItem _lighDialogItem;

	[ClassPoolCheckIgnore]
	private int _dialogRequestVersion;

	private UIAlertItem _uiAlertItem;

	private TViewEntity _alertTargetEntity;

	private float _alertValue;

	public (int bubbleGroupCid, List<int> validBubbleCids) waitShowBubble { get; set; }

	public TViewEntity entity => _entity;

	public float alertValue => _alertValue;

	public bool hasAlertView => _uiAlertItem != null;

	public override uint MaxStore => 100u;

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		if (eventType == TComponentEvent.OnEntityObjectStartHide && _alertValue > 0f)
		{
			SetAlertValue(0).Forget();
		}
	}

	[AsyncStateMachine(typeof(_003CShowHeadDialogByBubble_003Ed__16))]
	public UniTask<bool> ShowHeadDialogByBubble(int bubble)
	{
		_003CShowHeadDialogByBubble_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.bubble = bubble;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowHeadLightDialog_003Ed__17))]
	public UniTask<bool> ShowHeadLightDialog(CfgEntityBubble cfgBubble, Vector2 uiOffset)
	{
		_003CShowHeadLightDialog_003Ed__17 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cfgBubble = cfgBubble;
		stateMachine.uiOffset = uiOffset;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowHeadAlertView_003Ed__18))]
	public UniTask<bool> ShowHeadAlertView(LevelCharacterEntity targetEntity, int stepAlertValue, Vector2 uiOffset)
	{
		_003CShowHeadAlertView_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.targetEntity = targetEntity;
		stateMachine.stepAlertValue = stepAlertValue;
		stateMachine.uiOffset = uiOffset;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetAlertValue_003Ed__19))]
	private UniTask<bool> SetAlertValue(int stepAlertValue)
	{
		_003CSetAlertValue_003Ed__19 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.stepAlertValue = stepAlertValue;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_alertTargetEntity != null && _uiAlertItem != null && _uiAlertItem.gameObject.activeSelf)
		{
			int viewRange = _entity.viewRange;
			float sqrMagnitude = (GameMathUtil.UnityPos2LogicPos(_alertTargetEntity.unityPosOfData) - GameMathUtil.UnityPos2LogicPos(_entity.unityPosOfData)).sqrMagnitude;
			if (sqrMagnitude >= (float)(viewRange * viewRange))
			{
				_alertValue -= 100f * deltaTime;
				_alertValue = ((_alertValue < 0f) ? 0f : _alertValue);
			}
			else
			{
				int num = 200;
				float num2 = (float)Math.Sqrt(sqrMagnitude);
				float minResult = 30f * deltaTime;
				float maxResult = (float)num * deltaTime;
				int bodyBlockRadius = entity.bodyBlockRadius;
				_alertValue += ShareLevelMathUtil.PlummetCurve(Math.Max(num2 - (float)bodyBlockRadius, 0f), Math.Max(viewRange - bodyBlockRadius, 50), minResult, maxResult);
				_alertValue = ((_alertValue > 99f) ? 99f : _alertValue);
			}
			_uiAlertItem.SetAlert((int)_alertValue);
			_uiAlertItem.RefreshPosition();
		}
	}

	public void HideAllAwaitView()
	{
		HideSpeechBubble();
		HideAlertItem();
	}

	private void HideSpeechBubble()
	{
		_dialogRequestVersion++;
		if (_lighDialogItem != null)
		{
			UINLightDialogItem lighDialogItem = _lighDialogItem;
			_lighDialogItem = null;
			ManagerCenter.UI.GetEntityUI<UILightDialog>()?.PutPoolDialogItem(lighDialogItem);
		}
	}

	private void HideAlertItem()
	{
		UIAlertItem uiAlertItem = _uiAlertItem;
		_uiAlertItem = null;
		_alertTargetEntity = null;
		_alertValue = 0f;
		if (uiAlertItem != null)
		{
			ManagerCenter.UI.GetEntityUI<UILightDialog>()?.PutPoolAlertItem(uiAlertItem);
		}
	}

	public override void OnPoolReset()
	{
		waitShowBubble = default;
		HideAllAwaitView();
	}
}

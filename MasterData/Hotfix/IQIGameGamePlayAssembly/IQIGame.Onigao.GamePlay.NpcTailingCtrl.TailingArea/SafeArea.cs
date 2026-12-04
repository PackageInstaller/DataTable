using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public class SafeArea : BaseTailingArea
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySafeAreaEffect_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public SafeArea _003C_003E4__this;

		public TailingAreaMono tailingAreaMono;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SafeArea safeArea = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					safeArea._safeAreaEffectEntity = Singleton<UIEffectManager>.Instance.CreateEntity(APIUITailingNpc.GetSafeEffectPath());
					awaiter = Singleton<UIEffectManager>.Instance.LoadEntity(safeArea._safeAreaEffectEntity, tailingAreaMono.transform).GetAwaiter();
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

	private bool _isInSafeArea;

	private UIEffectEntityView _safeAreaEffectEntity;

	public override void Init(TailingAreaMono tailingAreaMono)
	{
		base.Init(tailingAreaMono);
		PlaySafeAreaEffect(tailingAreaMono).Forget();
	}

	[AsyncStateMachine(typeof(_003CPlaySafeAreaEffect_003Ed__3))]
	private UniTask<EntityLoadState> PlaySafeAreaEffect(TailingAreaMono tailingAreaMono)
	{
		_003CPlaySafeAreaEffect_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.tailingAreaMono = tailingAreaMono;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected override void OnEnterArea(TEntity entity)
	{
		if (entity is MiniGamePlayerAvatarEntity && !_isInSafeArea)
		{
			_isInSafeArea = true;
			MsgDispatcher.Broadcast(MsgEventType.TailingSafeArea, arg1: true);
		}
	}

	protected override void OnExitArea(TEntity entity)
	{
		if (entity is MiniGamePlayerAvatarEntity && _isInSafeArea)
		{
			MsgDispatcher.Broadcast(MsgEventType.TailingSafeArea, arg1: false);
			_isInSafeArea = false;
		}
	}

	protected override void OnDispose()
	{
		_isInSafeArea = false;
		Singleton<UIEffectManager>.Instance.HideEntity(_safeAreaEffectEntity);
		_safeAreaEffectEntity = null;
	}
}

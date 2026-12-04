using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityDropItemPlay : DropItemPlay
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDrop_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public MainCityDropItemPlay _003C_003E4__this;

		public Entity entity;

		public Vector3 position;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityDropItemPlay mainCityDropItemPlay = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = mainCityDropItemPlay.regionCtrl.effectCtrl.LoadEntity(entity, mainCityDropItemPlay.dropHolder, position).GetAwaiter();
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

	protected MainCityRegionCtrl regionCtrl => Singleton<MainCityModule>.Instance.mainController.regionCtrl;

	public override Transform dropHolder => regionCtrl.effectCtrl.effectRoot;

	public override TViewEntity playerAvatarEntity => regionCtrl.entityCtrl.playerAvatarEntity;

	public override void HideDrop(Entity entity)
	{
		regionCtrl.effectCtrl.HideEffect(entity);
	}

	public override Entity CreateDrop(int itemCid, bool isLightBeam)
	{
		return regionCtrl.effectCtrl.CreateEntity(GameScenePlayUtil.GetDropEffectPathByItem(itemCid, isLightBeam));
	}

	[AsyncStateMachine(typeof(_003CLoadDrop_003Ed__8))]
	public override UniTask<EntityLoadState> LoadDrop(Entity entity, Vector3 position)
	{
		_003CLoadDrop_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.entity = entity;
		stateMachine.position = position;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}

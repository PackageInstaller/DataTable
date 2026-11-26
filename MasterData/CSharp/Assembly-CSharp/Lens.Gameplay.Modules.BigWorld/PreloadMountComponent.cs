using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class PreloadMountComponent : PreloadComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadCommonMountAssets_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int unitId;

		public EntityManager.CreateMountData data;

		public PreloadMountComponent _003C_003E4__this;

		public string mountControlConfig;

		public string[] mountDefaultSaddle;

		public List<int> mountMoveTypes;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PreloadMountComponent preloadMountComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				TDUnit value = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
				if (!(value == null))
				{
					string key = ((data.playerNetworkState == EPlayerNetworkState.LocalControlled) ? "Battle_Mount_Model" : "Battle_OtherMount_Model");
					preloadMountComponent.Priority = AssetLoadPriority.GetPriority(key);
					preloadMountComponent.PreloadMountControlConfig(mountControlConfig);
					if (mountDefaultSaddle != null && mountDefaultSaddle.Length != 0)
					{
						preloadMountComponent.PreloadModel(mountDefaultSaddle[0]);
					}
					if (value.animBakeConfig.Length != 0)
					{
						preloadMountComponent.PreloadBakeAnimationConfig(value.animBakeConfig[0]);
					}
					preloadMountComponent.PreloadFsm(value.fsmconfig[1]);
					preloadMountComponent.PreloadCharacterControlConfig(value.characterControl[0]);
					preloadMountComponent.PreloadModel(value.GetModelPath(data.specialColorParam, data.wearSkinId));
					StateModeTypeMask modeTypeMask = preloadMountComponent.GetModeTypeMask(data.petType, mountMoveTypes);
					preloadMountComponent.PreloadMediaPackEffect("pre_rideoff_g_diss");
					bool flag = true;
					string controllerPath = value.GetControllerPath(7, data.wearSkinId);
					if (!AzurAssets.CheckLocationValid(controllerPath))
					{
						flag = false;
						controllerPath = value.GetControllerPath(1, data.wearSkinId);
					}
					string controllerPath2 = value.GetControllerPath(10, data.wearSkinId);
					if (!AzurAssets.CheckLocationValid(controllerPath2))
					{
						controllerPath2 = value.GetControllerPath(4, data.wearSkinId);
					}
					if (!AzurAssets.CheckLocationValid(controllerPath2))
					{
						int animatorControllerTypeId = (flag ? 10 : 4);
						controllerPath2 = value.GetControllerPath(animatorControllerTypeId);
					}
					preloadMountComponent.PreloadAnimatorController(controllerPath, new PriorityData(modeTypeMask));
					awaiter = preloadMountComponent.PreloadAnimatorTimeline(controllerPath2, token, modeTypeMask).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0232;
				}
				MJLog.LogError("Pet{0}- unidId:[{1}] 预加载失败，找不到对应UnitConfig", data.configID, unitId);
				result = false;
				goto end_IL_000e;
				IL_0232:
				awaiter.GetResult();
				preloadMountComponent.PreloadMediaPackEffect(BattleConfigManager.Data.petSwitchEnterEffectNameInBattle);
				result = true;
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

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public abstract UniTask Preload(int entityID, EntityManager.CreateMountData data, Action onStoreOver, CancellationToken? _token);

	[AsyncStateMachine(typeof(_003CPreloadCommonMountAssets_003Ed__9))]
	protected UniTask<bool> PreloadCommonMountAssets(EntityManager.CreateMountData data, int unitId, string mountControlConfig, string[] mountDefaultSaddle, List<int> mountMoveTypes, CancellationToken token)
	{
		_003CPreloadCommonMountAssets_003Ed__9 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.data = data;
		stateMachine.unitId = unitId;
		stateMachine.mountControlConfig = mountControlConfig;
		stateMachine.mountDefaultSaddle = mountDefaultSaddle;
		stateMachine.mountMoveTypes = mountMoveTypes;
		stateMachine.token = token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected StateModeTypeMask GetModeTypeMask(int petType, List<int> moveTypes)
	{
		switch (petType)
		{
		case 4:
			return StateModeTypeMask.FlightChase;
		case 5:
			return StateModeTypeMask.CoolRunning;
		default:
		{
			StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
			for (int i = 0; i < moveTypes.Count; i++)
			{
				switch ((ControlProperty.EMoveType)moveTypes.get_Item(i))
				{
				case ControlProperty.EMoveType.Ground:
					stateModeTypeMask |= StateModeTypeMask.Mount3CGround;
					break;
				case ControlProperty.EMoveType.Air:
					stateModeTypeMask |= StateModeTypeMask.Mount3CAir;
					break;
				case ControlProperty.EMoveType.WaterSurface:
					stateModeTypeMask |= StateModeTypeMask.Mount3CWaterSurface;
					break;
				case ControlProperty.EMoveType.Glide:
					stateModeTypeMask |= StateModeTypeMask.Mount3CGlide;
					break;
				case ControlProperty.EMoveType.HookAir:
					stateModeTypeMask |= StateModeTypeMask.Mount3CHookAir;
					break;
				}
			}
			return stateModeTypeMask;
		}
		}
	}
}

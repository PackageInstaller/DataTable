using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Animations;

namespace Azur.Gameplay.Timeline;

public sealed class ActorLoadPipeline : ILoadPipeline
{
	private class PartLoadWaiter
	{
		public BiologyAvatar biologyData;

		public Action listener;

		public UniTaskCompletionSource<bool> taskSource;
	}

	private class MagicaLoadWaiter
	{
		public BiologyAvatar biologyData;

		public Action listener;

		public UniTaskCompletionSource<bool> taskSource;
	}

	private class SlotState
	{
		public uint heroId;

		public GameObject actorObject;

		public AvatarController avatarCtrl;

		public GameObject pendingDisposeActorObject;

		public AvatarController pendingDisposeAvatarCtrl;

		public string bindName;

		public int loadSeq;

		public PartLoadWaiter partLoadWaiter;

		public MagicaLoadWaiter magicaLoadWaiter;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public int seq;

		public SlotState s;

		public MagicaLoadWaiter waiter;

		public BiologyAvatar biologyData;

		internal void _003CWaitForMagicaClothReadyAsync_003Eb__0()
		{
			if (seq == s.loadSeq && s.magicaLoadWaiter == waiter)
			{
				MJLog.LogImportant("[MagicaDiag] magica assembled, clothMapCount={0}", biologyData.magicaCloth2.clothMap.Count, ELogModule.TimeLine);
				waiter.taskSource.TrySetResult(result: true);
				RemoveAllMagicaAssembledListener(s, waiter);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public int seq;

		public SlotState s;

		public ActorLoadPipeline _003C_003E4__this;

		public AssetLoadDataOption option;

		public bool isSelfRole;

		public Stopwatch sw;

		public Exception callbackException;

		public bool hasCallback;

		internal void _003CLoadAndInstantiateAsync_003Eb__0(uint _, GameObject b)
		{
			try
			{
				if (seq != s.loadSeq)
				{
					if (b != null)
					{
						PrefabManager.Instance.RecycleByLoader(b);
					}
					return;
				}
				s.actorObject = b;
				if (b != null)
				{
					_003C_003E4__this.ActorPrefabLoadedProcess(b, option.sex, isSelfRole, option.heroConfigId, option.bDefaultCostume, option.customAvatarData, s, option.openMagicaCloth);
				}
				sw.Stop();
				MJLog.LogImportant("[角色性能] 角色加载/实例化 加载耗时: {0} ms", sw.ElapsedMilliseconds, ELogModule.TimeLine);
			}
			catch (Exception ex)
			{
				callbackException = ex;
			}
			finally
			{
				hasCallback = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public int seq;

		public SlotState s;

		public PartLoadWaiter waiter;

		internal void _003CWaitForAllPartUpdatedAsync_003Eb__0()
		{
			if (seq == s.loadSeq && s.partLoadWaiter == waiter)
			{
				waiter.taskSource.TrySetResult(result: true);
				RemoveAllPartUpdatedListener(s, waiter);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiateAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public ActorLoadPipeline _003C_003E4__this;

		public AssetLoadDataOption option;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private UniTask<GameObject>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ActorLoadPipeline actorLoadPipeline = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0421;
				}
				UniTask<GameObject>.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05f4;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.option = option;
				if (_003C_003E8__1.option != null)
				{
					int actorSlot = _003C_003E8__1.option.ActorSlot;
					_003C_003E8__1.s = actorLoadPipeline.GetOrCreateSlot(actorSlot);
					CancelPartLoadWaiter(_003C_003E8__1.s);
					CancelMagicaLoadWaiter(_003C_003E8__1.s);
					_003C_003E8__1.seq = ++_003C_003E8__1.s.loadSeq;
					MJLog.LogImportant("[SwitchTrace] Actor request: Slot={0}, Seq={1}, Hero={2}, HasCurrent={3}", actorSlot, _003C_003E8__1.seq, _003C_003E8__1.option.heroConfigId, _003C_003E8__1.s.actorObject != null, ELogModule.TimeLine);
					if (_003C_003E8__1.s.actorObject != null || _003C_003E8__1.s.avatarCtrl != null)
					{
						_003C_003E8__1.s.pendingDisposeActorObject = _003C_003E8__1.s.actorObject;
						_003C_003E8__1.s.pendingDisposeAvatarCtrl = _003C_003E8__1.s.avatarCtrl;
						_003C_003E8__1.s.actorObject = null;
						_003C_003E8__1.s.avatarCtrl = null;
					}
					int unitId = _003C_003E8__1.option.unitId;
					if (unitId == 0)
					{
						unitId = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((_003C_003E8__1.option.clothingId > 0) ? _003C_003E8__1.option.clothingId : AzurWorld.heroMgr.GetUsingClothingId(_003C_003E8__1.option.heroGuid, _003C_003E8__1.option.heroConfigId)).unitId;
					}
					_003C_003E8__1.isSelfRole = GameUtil.IsMainHero(_003C_003E8__1.option.heroConfigId);
					AvatarData avatarData = ((_003C_003E8__1.s.pendingDisposeAvatarCtrl != null) ? _003C_003E8__1.s.pendingDisposeAvatarCtrl.AvatarData : actorLoadPipeline.GetAvatarData(_003C_003E8__1.option.sex));
					avatarData = _003C_003E8__1.option.customAvatarData ?? avatarData;
					string text;
					if (_003C_003E8__1.option.bDefaultCostume)
					{
						text = TDGameTable.QueryString((_003C_003E8__1.option.sex == 1) ? ConstType.AVATAR_PREFAB_PATH_MALE : ConstType.AVATAR_PREFAB_PATH_FEMALE);
					}
					else
					{
						text = (_003C_003E8__1.isSelfRole ? GameUtil.GetMainHeroPath(_003C_003E8__1.option.heroConfigId, avatarData) : TDUnitTable.GetModelPath(unitId, 1));
					}
					TimelineLoadMgr.ProfilerResName(text);
					Transform parent = ((_003C_003E8__1.option.Root != null) ? _003C_003E8__1.option.Root.transform : null);
					_003C_003E8__1.hasCallback = false;
					_003C_003E8__1.callbackException = null;
					_003C_003E8__1.sw = Stopwatch.StartNew();
					if (_003C_003E8__1.option.isAsync)
					{
						TimelineLoadMgr.TimelineLoader.SpawnAsync(text, (uint _, GameObject b) =>
						{
							try
							{
								if (_003C_003E8__1.seq != _003C_003E8__1.s.loadSeq)
								{
									if (b != null)
									{
										PrefabManager.Instance.RecycleByLoader(b);
									}
								}
								else
								{
									_003C_003E8__1.s.actorObject = b;
									if (b != null)
									{
										_003C_003E8__1._003C_003E4__this.ActorPrefabLoadedProcess(b, _003C_003E8__1.option.sex, _003C_003E8__1.isSelfRole, _003C_003E8__1.option.heroConfigId, _003C_003E8__1.option.bDefaultCostume, _003C_003E8__1.option.customAvatarData, _003C_003E8__1.s, _003C_003E8__1.option.openMagicaCloth);
									}
									_003C_003E8__1.sw.Stop();
									MJLog.LogImportant("[角色性能] 角色加载/实例化 加载耗时: {0} ms", _003C_003E8__1.sw.ElapsedMilliseconds, ELogModule.TimeLine);
								}
							}
							catch (Exception callbackException)
							{
								_003C_003E8__1.callbackException = callbackException;
							}
							finally
							{
								_003C_003E8__1.hasCallback = true;
							}
						}, parent, defaultActive: false, EAssetOperationModule.Lua, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
						goto IL_0428;
					}
					try
					{
						GameObject gameObject = TimelineLoadMgr.TimelineLoader.Spawn(text, parent, defaultActive: false, EAssetOperationModule.Lua);
						if (gameObject != null)
						{
							_003C_003E8__1.s.actorObject = gameObject;
							actorLoadPipeline.ActorPrefabLoadedProcess(gameObject, _003C_003E8__1.option.sex, _003C_003E8__1.isSelfRole, _003C_003E8__1.option.heroConfigId, _003C_003E8__1.option.bDefaultCostume, _003C_003E8__1.option.customAvatarData, _003C_003E8__1.s, _003C_003E8__1.option.openMagicaCloth);
						}
					}
					finally
					{
						_ = 0;
					}
					goto IL_052f;
				}
				result = LoadPipelineResult.Fail();
				goto end_IL_000e;
				IL_052f:
				if (!(_003C_003E8__1.s.actorObject == null))
				{
					awaiter2 = actorLoadPipeline.WaitForActorReadyAsync(_003C_003E8__1.s, _003C_003E8__1.seq, _003C_003E8__1.option.heroConfigId, _003C_003E8__1.option.openMagicaCloth).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_05f4;
				}
				actorLoadPipeline.RestoreStashedActorIfSpawnFailed(_003C_003E8__1.s);
				result = LoadPipelineResult.Fail();
				goto end_IL_000e;
				IL_0428:
				if (!_003C_003E8__1.hasCallback)
				{
					if (_003C_003E8__1.seq == _003C_003E8__1.s.loadSeq)
					{
						awaiter = UniTask.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0421;
					}
					result = LoadPipelineResult.Fail();
				}
				else
				{
					if (_003C_003E8__1.seq == _003C_003E8__1.s.loadSeq)
					{
						if (_003C_003E8__1.callbackException != null)
						{
							throw new InvalidOperationException("Timeline Actor 初始化回调失败", _003C_003E8__1.callbackException);
						}
						goto IL_052f;
					}
					result = LoadPipelineResult.Fail();
				}
				goto end_IL_000e;
				IL_0421:
				awaiter.GetResult();
				goto IL_0428;
				IL_05f4:
				GameObject result2 = awaiter2.GetResult();
				result = ((result2 != null) ? LoadPipelineResult.Loaded(result2) : LoadPipelineResult.Fail());
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CWaitForActorReadyAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public SlotState s;

		public ActorLoadPipeline _003C_003E4__this;

		public int seq;

		public bool openMagicaCloth;

		public int heroConfigId;

		private GameObject _003CactorObject_003E5__2;

		private BiologyAvatar _003CbiologyData_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ActorLoadPipeline actorLoadPipeline = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0149;
					}
					_003CactorObject_003E5__2 = s.actorObject;
					_003CbiologyData_003E5__3 = GameUtil.GetModComponent(typeof(BiologyAvatar), _003CactorObject_003E5__2) as BiologyAvatar;
					if (!(_003CbiologyData_003E5__3 != null))
					{
						goto IL_0156;
					}
					awaiter = actorLoadPipeline.WaitForAllPartUpdatedAsync(_003CbiologyData_003E5__3, s, seq).GetAwaiter();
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
				if (awaiter.GetResult())
				{
					if (openMagicaCloth)
					{
						awaiter = actorLoadPipeline.WaitForMagicaClothReadyAsync(_003CbiologyData_003E5__3, s, seq).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0149;
					}
					goto IL_0156;
				}
				result = null;
				goto end_IL_000e;
				IL_0156:
				if (seq != s.loadSeq)
				{
					result = null;
				}
				else
				{
					_003CactorObject_003E5__2.SetActive(value: true);
					MJLog.LogImportant("[SwitchTrace] Actor ready: Seq={0}, Hero={1}, Name={2}", seq, heroConfigId, _003CactorObject_003E5__2.name, ELogModule.TimeLine);
					result = _003CactorObject_003E5__2;
				}
				goto end_IL_000e;
				IL_0149:
				if (awaiter.GetResult())
				{
					goto IL_0156;
				}
				result = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactorObject_003E5__2 = null;
				_003CbiologyData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactorObject_003E5__2 = null;
			_003CbiologyData_003E5__3 = null;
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
	private struct _003CWaitForAllPartUpdatedAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int seq;

		public SlotState s;

		public BiologyAvatar biologyData;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass7_0();
					_003C_003E8__1.seq = seq;
					_003C_003E8__1.s = s;
					_003C_003E8__1.waiter = new PartLoadWaiter
					{
						biologyData = biologyData,
						taskSource = new UniTaskCompletionSource<bool>()
					};
					_003C_003E8__1.waiter.listener = () =>
					{
						if (_003C_003E8__1.seq == _003C_003E8__1.s.loadSeq && _003C_003E8__1.s.partLoadWaiter == _003C_003E8__1.waiter)
						{
							_003C_003E8__1.waiter.taskSource.TrySetResult(result: true);
							RemoveAllPartUpdatedListener(_003C_003E8__1.s, _003C_003E8__1.waiter);
						}
					};
					_003C_003E8__1.s.partLoadWaiter = _003C_003E8__1.waiter;
					MJLog.LogImportant("[SwitchTrace] Actor parts wait begin: Seq={0}", _003C_003E8__1.seq, ELogModule.TimeLine);
					biologyData.AddAllPartUpdateListener(_003C_003E8__1.waiter.listener);
					awaiter = _003C_003E8__1.waiter.taskSource.Task.GetAwaiter();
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
				bool result = awaiter.GetResult();
				MJLog.LogImportant("[SwitchTrace] Actor parts wait completed: Seq={0}, CurrentSeq={1}, Success={2}", _003C_003E8__1.seq, _003C_003E8__1.s.loadSeq, result, ELogModule.TimeLine);
				RemoveAllPartUpdatedListener(_003C_003E8__1.s, _003C_003E8__1.waiter);
				result2 = result && _003C_003E8__1.seq == _003C_003E8__1.s.loadSeq;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CWaitForMagicaClothReadyAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int seq;

		public SlotState s;

		public BiologyAvatar biologyData;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
					_003C_003E8__1.seq = seq;
					_003C_003E8__1.s = s;
					_003C_003E8__1.biologyData = biologyData;
					_003C_003E8__1.waiter = new MagicaLoadWaiter
					{
						biologyData = _003C_003E8__1.biologyData,
						taskSource = new UniTaskCompletionSource<bool>()
					};
					_003C_003E8__1.waiter.listener = () =>
					{
						if (_003C_003E8__1.seq == _003C_003E8__1.s.loadSeq && _003C_003E8__1.s.magicaLoadWaiter == _003C_003E8__1.waiter)
						{
							MJLog.LogImportant("[MagicaDiag] magica assembled, clothMapCount={0}", _003C_003E8__1.biologyData.magicaCloth2.clothMap.Count, ELogModule.TimeLine);
							_003C_003E8__1.waiter.taskSource.TrySetResult(result: true);
							RemoveAllMagicaAssembledListener(_003C_003E8__1.s, _003C_003E8__1.waiter);
						}
					};
					_003C_003E8__1.s.magicaLoadWaiter = _003C_003E8__1.waiter;
					_003C_003E8__1.biologyData.AddAllMagicaAssembledListener(_003C_003E8__1.waiter.listener);
					MJLog.LogImportant("[MagicaDiag] wait magica start, isAssembling={0}, clothMapCount={1}", _003C_003E8__1.biologyData.magicaCloth2.IsAssembling, _003C_003E8__1.biologyData.magicaCloth2.clothMap.Count, ELogModule.TimeLine);
					awaiter = _003C_003E8__1.waiter.taskSource.Task.GetAwaiter();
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
				bool result = awaiter.GetResult();
				RemoveAllMagicaAssembledListener(_003C_003E8__1.s, _003C_003E8__1.waiter);
				result2 = result && _003C_003E8__1.seq == _003C_003E8__1.s.loadSeq;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private readonly Dictionary<int, SlotState> m_slots = new Dictionary<int, SlotState>();

	private SlotState GetOrCreateSlot(int slot)
	{
		if (!m_slots.TryGetValue(slot, out var value))
		{
			value = new SlotState();
			m_slots.set_Item(slot, value);
		}
		return value;
	}

	[AsyncStateMachine(typeof(_003CLoadAndInstantiateAsync_003Ed__5))]
	public UniTask<LoadPipelineResult> LoadAndInstantiateAsync(AssetLoadDataOption option)
	{
		_003CLoadAndInstantiateAsync_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.option = option;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForActorReadyAsync_003Ed__6))]
	private UniTask<GameObject> WaitForActorReadyAsync(SlotState s, int seq, int heroConfigId, bool openMagicaCloth)
	{
		_003CWaitForActorReadyAsync_003Ed__6 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.s = s;
		stateMachine.seq = seq;
		stateMachine.heroConfigId = heroConfigId;
		stateMachine.openMagicaCloth = openMagicaCloth;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForAllPartUpdatedAsync_003Ed__7))]
	private UniTask<bool> WaitForAllPartUpdatedAsync(BiologyAvatar biologyData, SlotState s, int seq)
	{
		_003CWaitForAllPartUpdatedAsync_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.biologyData = biologyData;
		stateMachine.s = s;
		stateMachine.seq = seq;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void CancelPartLoadWaiter(SlotState s)
	{
		PartLoadWaiter partLoadWaiter = s.partLoadWaiter;
		if (partLoadWaiter != null)
		{
			RemoveAllPartUpdatedListener(s, partLoadWaiter);
			partLoadWaiter.taskSource.TrySetResult(result: false);
		}
	}

	private static void RemoveAllPartUpdatedListener(SlotState s, PartLoadWaiter waiter)
	{
		if (s.partLoadWaiter == waiter)
		{
			if (waiter.biologyData != null && waiter.listener != null)
			{
				waiter.biologyData.RemoveAllPartUpdateListener(waiter.listener);
			}
			s.partLoadWaiter = null;
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForMagicaClothReadyAsync_003Ed__10))]
	private UniTask<bool> WaitForMagicaClothReadyAsync(BiologyAvatar biologyData, SlotState s, int seq)
	{
		_003CWaitForMagicaClothReadyAsync_003Ed__10 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.biologyData = biologyData;
		stateMachine.s = s;
		stateMachine.seq = seq;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void CancelMagicaLoadWaiter(SlotState s)
	{
		MagicaLoadWaiter magicaLoadWaiter = s.magicaLoadWaiter;
		if (magicaLoadWaiter != null)
		{
			RemoveAllMagicaAssembledListener(s, magicaLoadWaiter);
			magicaLoadWaiter.taskSource.TrySetResult(result: false);
		}
	}

	private static void RemoveAllMagicaAssembledListener(SlotState s, MagicaLoadWaiter waiter)
	{
		if (s.magicaLoadWaiter == waiter)
		{
			if (waiter.biologyData != null && waiter.listener != null)
			{
				waiter.biologyData.RemoveAllMagicaAssembledListener(waiter.listener);
			}
			s.magicaLoadWaiter = null;
		}
	}

	private void RestoreStashedActorIfSpawnFailed(SlotState s)
	{
		if (!(s.pendingDisposeActorObject == null) || s.pendingDisposeAvatarCtrl != null)
		{
			s.actorObject = s.pendingDisposeActorObject;
			s.avatarCtrl = s.pendingDisposeAvatarCtrl;
			s.pendingDisposeActorObject = null;
			s.pendingDisposeAvatarCtrl = null;
		}
	}

	public AvatarController GetAvatarCtrl(int slot)
	{
		if (!m_slots.TryGetValue(slot, out var value))
		{
			return null;
		}
		return value.avatarCtrl;
	}

	public List<ActorBindInfo> GetAllHeroes()
	{
		List<int> list = new List<int>(m_slots.Keys);
		list.Sort();
		List<ActorBindInfo> list2 = new List<ActorBindInfo>(list.Count);
		foreach (int item in list)
		{
			ActorBindInfo hero = GetHero(item);
			if (hero != null)
			{
				list2.Add(hero);
			}
		}
		return list2;
	}

	public ActorBindInfo GetHero(int slot)
	{
		if (!m_slots.TryGetValue(slot, out var value) || value.actorObject == null)
		{
			return null;
		}
		return new ActorBindInfo
		{
			m_actor = value.actorObject,
			m_heroId = (int)value.heroId,
			m_bindName = value.bindName
		};
	}

	public void FlushDeferredPreviousActor()
	{
		foreach (KeyValuePair<int, SlotState> slot in m_slots)
		{
			SlotState value = slot.Value;
			if (value.pendingDisposeActorObject != null)
			{
				PrefabManager.Instance.RecycleByLoader(value.pendingDisposeActorObject);
				value.pendingDisposeActorObject = null;
			}
			if (value.pendingDisposeAvatarCtrl != null)
			{
				AzurWorld.avatarMgr.ReleaseAvatarController(value.pendingDisposeAvatarCtrl);
				value.pendingDisposeAvatarCtrl = null;
			}
		}
	}

	public void Dispose()
	{
		FlushDeferredPreviousActor();
		foreach (KeyValuePair<int, SlotState> slot in m_slots)
		{
			SlotState value = slot.Value;
			CancelPartLoadWaiter(value);
			CancelMagicaLoadWaiter(value);
			value.loadSeq++;
			if (value.actorObject != null)
			{
				PrefabManager.Instance.RecycleByLoader(value.actorObject);
			}
			if (value.avatarCtrl != null)
			{
				AzurWorld.avatarMgr.ReleaseAvatarController(value.avatarCtrl);
			}
		}
		m_slots.Clear();
	}

	private void ActorPrefabLoadedProcess(GameObject obj, int realSex, bool isSelfRole, int heroConfigId, bool bDefaultCostume = false, AvatarData customAvatarData = null, SlotState s = null, bool openMagicaCloth = false)
	{
		if (obj == null)
		{
			return;
		}
		RotationConstraint[] componentsInChildren = obj.GetComponentsInChildren<RotationConstraint>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		GrounderIK grounderIK = GameUtil.GetModComponent(typeof(GrounderIK), obj) as GrounderIK;
		if (grounderIK != null)
		{
			grounderIK.enabled = false;
			IK[] legs = grounderIK.legs;
			for (int i = 0; i < legs.Length; i++)
			{
				legs[i].enabled = false;
			}
		}
		obj.SetActive(value: false);
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), obj) as BiologyAvatar;
		if (biologyAvatar != null)
		{
			biologyAvatar.magicaClothActive = openMagicaCloth;
			biologyAvatar.isSync = false;
			biologyAvatar.SetTheoryShadowLodLv(0);
			biologyAvatar.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(EUIEntityEntranceType.Hero), isOffset: false);
			biologyAvatar.data.isForceUnload = true;
		}
		if (isSelfRole && s != null)
		{
			AvatarData avatarData = GetAvatarData(realSex);
			if (bDefaultCostume)
			{
				avatarData.ClearClothes();
			}
			if (customAvatarData != null)
			{
				avatarData = customAvatarData;
			}
			ModelControl component = obj.GetComponent<ModelControl>();
			if (component != null)
			{
				AvatarController avatarCtrl = AzurWorld.avatarMgr.SetAvatarWithoutPlayableAnimator(component, avatarData, heroConfigId, AnimatorControllerType.Hero);
				s.avatarCtrl = avatarCtrl;
			}
		}
		if (biologyAvatar != null)
		{
			biologyAvatar.Init();
		}
		DisablePlayableAnimators(obj);
		obj.transform.localPosition = new Vector3(10000f, 10000f, 10000f);
	}

	private static void DisablePlayableAnimators(GameObject actorObject)
	{
		PlayableAnimator[] componentsInChildren = actorObject.GetComponentsInChildren<PlayableAnimator>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
	}

	private AvatarData GetAvatarData(int sex)
	{
		AvatarData avatarData = null;
		PlayerWardrobeData playerWardrobeDataBySex = AzurWorld.playerMgr.myPlayerData.GetPlayerWardrobeDataBySex(sex);
		if (playerWardrobeDataBySex != null && playerWardrobeDataBySex.complexion > 0)
		{
			playerWardrobeDataBySex.GetAvatarData(ref avatarData);
		}
		return avatarData ?? AzurWorld.avatarMgr.GetDefaultData(sex);
	}
}

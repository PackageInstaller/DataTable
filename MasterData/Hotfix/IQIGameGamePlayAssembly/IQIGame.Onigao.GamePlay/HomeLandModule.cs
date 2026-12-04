using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandModule : Singleton<HomeLandModule>, IGameplayArea, CNetHome, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSaveAndExitEditMode_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HomeLandModule _003C_003E4__this;

		private bool _003CnavigationMapChanged_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandModule homeLandModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				bool flag;
				if (!homeLandModule.HomeData.IsEditing)
				{
					result = true;
				}
				else if (homeLandModule.homeLandController?.editCtrl != null && !homeLandModule.homeLandController.editCtrl.TryFinishCurrentEdit())
				{
					result = false;
				}
				else
				{
					homeLandModule.homeLandController?.npcCtrl?.SyncAllRuntimeDataToHomeData(recordChanges: false);
					_003CnavigationMapChanged_003E5__2 = homeLandModule.HomeData.HasEntityChanges;
					HomeLandEditChangeSet changes = homeLandModule.HomeData.BuildChangeSet();
					if (homeLandModule.HomeData.BeginSubmit())
					{
						if (homeLandModule.persistenceMode == HomeLandPersistenceMode.Local)
						{
							flag = homeLandModule.HomeData.SaveLocalSnapshot();
							goto IL_011f;
						}
						awaiter = homeLandModule.SubmitChangeSetAsync(changes).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0116;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0116:
				flag = awaiter.GetResult();
				goto IL_011f;
				IL_011f:
				if (!flag)
				{
					homeLandModule.HomeData.SubmitFailed();
					result = false;
				}
				else
				{
					homeLandModule.HomeData.AcceptEdit();
					homeLandModule.SwitchViewMode(HomeLandViewMode.FreeView);
					if (_003CnavigationMapChanged_003E5__2)
					{
						homeLandModule.homeLandController?.mapCtrl?.RefreshJPSMap();
					}
					homeLandModule.homeLandController?.npcCtrl?.ResumeAfterEdit(_003CnavigationMapChanged_003E5__2);
					homeLandModule.homeLandController?.editCtrl?.FinishGlobalEdit();
					result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCancelEditMode_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HomeLandModule _003C_003E4__this;

		private HomeLandEditChangeSet _003Cchanges_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandModule homeLandModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				}
				if (!homeLandModule.HomeData.IsEditing)
				{
					result = true;
				}
				else
				{
					_003Cchanges_003E5__2 = homeLandModule.HomeData.BuildChangeSet();
					homeLandModule.homeLandController?.editCtrl?.CancelCurrentEditForGlobalExit();
					if (homeLandModule.HomeData.RestoreEditBaseline())
					{
						if (homeLandModule.homeLandController != null)
						{
							if (_003Cchanges_003E5__2.HasEntityChanges)
							{
								awaiter = homeLandModule.homeLandController.entityCtrl.RestoreChangedEntities(_003Cchanges_003E5__2).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00e9;
							}
							goto IL_00f0;
						}
						goto IL_0168;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00e9:
				awaiter.GetResult();
				goto IL_00f0;
				IL_0168:
				homeLandModule.SwitchViewMode(HomeLandViewMode.FreeView);
				result = true;
				goto end_IL_000e;
				IL_00f0:
				if (_003Cchanges_003E5__2.HasNpcChanges)
				{
					homeLandModule.homeLandController.npcCtrl.RestoreChangedNpcs(_003Cchanges_003E5__2);
				}
				if (_003Cchanges_003E5__2.HasFloorTileChanges)
				{
					homeLandModule.homeLandController.entityCtrl.RefreshFloorTiles(homeLandModule.homeLandController.currentFloor);
				}
				homeLandModule.homeLandController.npcCtrl?.ResumeAfterEdit(navigationMapChanged: false);
				homeLandModule.homeLandController.editCtrl?.FinishGlobalEdit();
				goto IL_0168;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cchanges_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cchanges_003E5__2 = null;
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
	private struct _003CSubmitChangeSetAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HomeLandEditChangeSet changes;

		private UniTask<CNetHome.SaveEntitysResultData>.Awaiter _003C_003Eu__1;

		private UniTask<CNetHome.SaveNpcsResultData>.Awaiter _003C_003Eu__2;

		private UniTask<CNetHome.SaveFloorTilesResultData>.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<CNetHome.SaveEntitysResultData>.Awaiter awaiter3;
				UniTask<CNetHome.SaveNpcsResultData>.Awaiter awaiter2;
				UniTask<CNetHome.SaveFloorTilesResultData>.Awaiter awaiter;
				switch (num)
				{
				default:
					if (changes != null && !changes.IsEmpty)
					{
						if (changes.HasEntityChanges)
						{
							awaiter3 = NetCore.CS_saveEntitys(changes.addEntities, changes.updateEntities, changes.deleteEntityIds).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_00c2;
						}
						goto IL_00da;
					}
					result = true;
					goto end_IL_0007;
				case 0:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0154;
				case 2:
					{
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e1;
					}
					IL_00da:
					if (changes.HasNpcChanges)
					{
						awaiter2 = NetCore.CS_saveNpcs(changes.updateNpcs).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0154;
					}
					goto IL_016d;
					IL_016d:
					if (!changes.HasFloorTileChanges)
					{
						break;
					}
					awaiter = NetCore.CS_saveFloorTiles(changes.floorTiles).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01e1;
					IL_01e1:
					if (awaiter.GetResult().IsSuccess)
					{
						break;
					}
					result = false;
					goto end_IL_0007;
					IL_0154:
					if (awaiter2.GetResult().IsSuccess)
					{
						goto IL_016d;
					}
					result = false;
					goto end_IL_0007;
					IL_00c2:
					if (awaiter3.GetResult().IsSuccess)
					{
						goto IL_00da;
					}
					result = false;
					goto end_IL_0007;
				}
				result = true;
				end_IL_0007:;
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

	private HomeLandData _homeLandData;

	public GameplayAreaType areaType => GameplayAreaType.Home;

	public HomeLandMainCtrl homeLandController { get; private set; }

	public FakerPlayerEntity fakerPlayerEntity => homeLandController.FakerPlayer;

	public int curRegionCid => 0;

	public HomeLandViewMode curViewMode { get; private set; }

	public HomeLandMapCtrl mapCtrl => homeLandController.mapCtrl;

	public HomeLandData HomeData
	{
		get
		{
			if (_homeLandData == null)
			{
				_homeLandData = new HomeLandData();
			}
			return _homeLandData;
		}
	}

	public HomeLandPersistenceMode persistenceMode { get; set; } = HomeLandPersistenceMode.Server;

	public static CNetHome NetCore => Singleton<HomeLandModule>.Instance;

	private HomeLandModule()
	{
	}

	public async UniTask OnEnter(object userData)
	{
		if (_homeLandData == null)
		{
			_homeLandData = new HomeLandData();
			_homeLandData.InitFromLocal();
		}
		homeLandController = homeLandController ?? new HomeLandMainCtrl();
		await homeLandController.EnterHomeLand();
	}

	public void OnLeave()
	{
		homeLandController?.ExitHomeLand();
		ManagerCenter.UI.CloseAllWindow();
		HomeLandDispose();
	}

	private void HomeLandDispose()
	{
		if (homeLandController != null)
		{
			homeLandController.Dispose();
			homeLandController = null;
		}
	}

	public void SwitchViewMode(HomeLandViewMode viewMode)
	{
		curViewMode = viewMode;
	}

	public void RemoveEntity(int cid)
	{
		homeLandController.entityCtrl.RemoveEntity(cid);
	}

	public void SetWallStateDirty()
	{
		homeLandController.cameraCtrl.isDirty = true;
	}

	public void SetWallShowMode(WallShowMode mode)
	{
		homeLandController.SetWallShowMode(mode);
	}

	public void SetFloorTileBrushCid(int tileCid)
	{
		homeLandController?.editCtrl?.SetFloorTileBrushCid(tileCid);
	}

	public int GetFloorTileCid(int floor, int x, int y)
	{
		return HomeData.GetFloorTileCid(floor, x, y);
	}

	public bool EnterEditMode()
	{
		if (HomeData.IsEditing)
		{
			return true;
		}
		homeLandController?.npcCtrl?.SyncAllRuntimeDataToHomeData(recordChanges: false);
		if (!HomeData.BeginEdit())
		{
			return false;
		}
		SwitchViewMode(HomeLandViewMode.EditView);
		homeLandController?.editCtrl?.BeginGlobalEdit();
		return true;
	}

	[AsyncStateMachine(typeof(_003CSaveAndExitEditMode_003Ed__34))]
	public UniTask<bool> SaveAndExitEditMode()
	{
		_003CSaveAndExitEditMode_003Ed__34 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCancelEditMode_003Ed__35))]
	public UniTask<bool> CancelEditMode()
	{
		_003CCancelEditMode_003Ed__35 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public WallShowMode WallShowMode()
	{
		return homeLandController.wallShowMode;
	}

	public async UniTask SwitchToUpperFloor()
	{
		Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Home, null);
		try
		{
			await homeLandController.SwitchToUpperFloor();
		}
		finally
		{
			Singleton<LoadingModule>.Instance.EndLoading();
		}
	}

	public async UniTask SwitchToLowerFloor()
	{
		Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Home, null);
		try
		{
			await homeLandController.SwitchToLowerFloor();
		}
		finally
		{
			Singleton<LoadingModule>.Instance.EndLoading();
		}
	}

	ISession CNetHome.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	public async UniTask EnterHomeLand()
	{
		if (persistenceMode == HomeLandPersistenceMode.Local)
		{
			_homeLandData = new HomeLandData();
			_homeLandData.InitFromLocal();
			await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.Home, null);
			return;
		}
		CNetHome.EnterHomeResultData enterHomeResultData = await NetCore.CS_enterHome();
		if (enterHomeResultData.IsSuccess)
		{
			_homeLandData = new HomeLandData();
			_homeLandData.InitHomeData(enterHomeResultData.homePOD);
			await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.Home, null);
		}
	}

	public async UniTask LeaveHomeLand()
	{
		if (persistenceMode == HomeLandPersistenceMode.Local)
		{
			bool flag = HomeData.IsEditing;
			if (flag)
			{
				flag = !(await SaveAndExitEditMode());
			}
			if (!flag)
			{
				await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.MainCity, null);
			}
		}
		else if ((await NetCore.CS_exitHome()).IsSuccess)
		{
			await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.MainCity, null);
		}
	}

	[AsyncStateMachine(typeof(_003CSubmitChangeSetAsync_003Ed__44))]
	private UniTask<bool> SubmitChangeSetAsync(HomeLandEditChangeSet changes)
	{
		_003CSubmitChangeSetAsync_003Ed__44 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.changes = changes;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}

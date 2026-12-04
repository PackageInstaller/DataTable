using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandNpcCtrl : HomeLandSubBaseCtrl
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddNewNpcFromData_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HomeLandNpcEntity> _003C_003Et__builder;

		public HomeLandNpcData npcData;

		public HomeLandNpcCtrl _003C_003E4__this;

		private HomeLandNpcEntity _003Cnpc_003E5__2;

		private object _003Crequest_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandNpcCtrl homeLandNpcCtrl = _003C_003E4__this;
			HomeLandNpcEntity result;
			try
			{
				if (num != 0)
				{
					_003Cnpc_003E5__2 = HomeLandNpcFactory.CreateNpc(npcData);
					_003Crequest_003E5__3 = new object();
					homeLandNpcCtrl._pendingNpcs.Add(_003Cnpc_003E5__2, _003Crequest_003E5__3);
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = _003Cnpc_003E5__2.LoadAndInstantiate(homeLandNpcCtrl._npcRoot).GetAwaiter();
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
					if (!homeLandNpcCtrl._pendingNpcs.TryGetValue(_003Cnpc_003E5__2, out var value) || value != _003Crequest_003E5__3 || homeLandNpcCtrl._isDisposed || homeLandNpcCtrl._isLeaving || !Singleton<HomeLandModule>.Instance.HomeData.IsEditing || !_003Cnpc_003E5__2.isSuccessfullyLoaded)
					{
						result = null;
					}
					else
					{
						homeLandNpcCtrl._pendingNpcs.Remove(_003Cnpc_003E5__2);
						result = _003Cnpc_003E5__2;
					}
				}
				finally
				{
					if (num < 0 && homeLandNpcCtrl._pendingNpcs.TryGetValue(_003Cnpc_003E5__2, out var value2) && value2 == _003Crequest_003E5__3)
					{
						homeLandNpcCtrl._pendingNpcs.Remove(_003Cnpc_003E5__2);
						_003Cnpc_003E5__2.Free();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cnpc_003E5__2 = null;
				_003Crequest_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cnpc_003E5__2 = null;
			_003Crequest_003E5__3 = null;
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

	private Transform _npcRoot;

	private Dictionary<int, HomeLandNpcEntity> _npcEntities = new Dictionary<int, HomeLandNpcEntity>(20);

	private Dictionary<GameObject, HomeLandNpcEntity> _npcMap = new Dictionary<GameObject, HomeLandNpcEntity>(20);

	private bool _isEditPaused;

	private bool _isDisposed;

	private bool _isLeaving;

	private object _npcLifetime = new object();

	private readonly Dictionary<HomeLandNpcEntity, object> _pendingNpcs = new Dictionary<HomeLandNpcEntity, object>();

	private static readonly Vector2Int[] NavigationRecoveryDirections = new Vector2Int[4]
	{
		Vector2Int.up,
		Vector2Int.right,
		Vector2Int.down,
		Vector2Int.left
	};

	public Transform npcRoot => _npcRoot;

	public async UniTask Init()
	{
		InitNpcs();
		await UpdateNpcVisibilityByFloor(homeLandMainCtrl.currentFloor);
	}

	protected override void OnModuleGameplayInit()
	{
		ManagerCenter.Entity.EnableGroup(22);
	}

	protected override void OnSceneLoaded()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		foreach (HomeLandNpcEntity value in _npcEntities.Values)
		{
			value.OnUpdate(deltaTime);
		}
		Singleton<NpcBehaviorTreeManager>.Instance.Update(deltaTime);
	}

	protected override void OnDispose()
	{
		_isDisposed = true;
		ClearNpcs();
		_npcRoot = null;
		ManagerCenter.Entity.DisableGroup(22);
	}

	private bool RegisterNpc(HomeLandNpcEntity npc)
	{
		if (_isDisposed || _isLeaving || npc == null || npc.id <= 0)
		{
			return false;
		}
		if (!_npcEntities.TryAdd(npc.id, npc))
		{
			LogGame.LogError($"家园 NPC ID 重复，注册失败: {npc.id}");
			return false;
		}
		AddPresentationNpc(npc);
		return true;
	}

	private void UnregisterNpc(HomeLandNpcEntity npc)
	{
		if (npc != null && _npcEntities.TryGetValue(npc.id, out var value) && value == npc)
		{
			_npcEntities.Remove(npc.id);
			RemovePresentationNpc(npc);
		}
	}

	private void InitNpcs()
	{
		List<HomeLandNpcData> list = Singleton<HomeLandModule>.Instance.HomeData.CreateNpcRuntimeCopies();
		int num = HomeLandNpcFactory.genId;
		foreach (HomeLandNpcData item in list)
		{
			num = Math.Max(num, item.id);
			CreateNpcWithoutGameObject(item);
		}
		HomeLandNpcFactory.genId = num + 1;
		Singleton<NpcBehaviorTreeManager>.Instance.Initialize();
	}

	private void CreateNpcWithoutGameObject(HomeLandNpcData npcData)
	{
		HomeLandNpcEntity homeLandNpcEntity = HomeLandNpcFactory.CreateNpc(npcData);
		if (!RegisterNpc(homeLandNpcEntity))
		{
			homeLandNpcEntity?.Free();
		}
	}

	[AsyncStateMachine(typeof(_003CAddNewNpcFromData_003Ed__20))]
	private UniTask<HomeLandNpcEntity> AddNewNpcFromData(HomeLandNpcData npcData)
	{
		_003CAddNewNpcFromData_003Ed__20 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<HomeLandNpcEntity>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.npcData = npcData;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void CancelPendingNpcs()
	{
		List<HomeLandNpcEntity> list = ListPool<HomeLandNpcEntity>.Get();
		list.AddRange(_pendingNpcs.Keys);
		_pendingNpcs.Clear();
		try
		{
			foreach (HomeLandNpcEntity item in list)
			{
				item.Free();
			}
		}
		finally
		{
			ListPool<HomeLandNpcEntity>.Put(list);
		}
	}

	private bool IsCurrentNpc(HomeLandNpcEntity npc, int id, object lifetime)
	{
		if (!_isDisposed && !_isLeaving && _npcLifetime == lifetime && _npcEntities.TryGetValue(id, out var value))
		{
			return value == npc;
		}
		return false;
	}

	public async UniTask AddNpc()
	{
		if (_isDisposed || _isLeaving || !Singleton<HomeLandModule>.Instance.HomeData.IsEditing || !TryGetNpcRoot())
		{
			return;
		}
		HomeLandNpcData homeLandNpcData = ClassPool<HomeLandNpcData>.Get();
		homeLandNpcData.id = HomeLandNpcFactory.GenerateNewId();
		homeLandNpcData.cid = 0;
		homeLandNpcData.floor = homeLandMainCtrl.currentFloor;
		homeLandNpcData.position = HomelandConstant.MapCenterPos;
		homeLandNpcData.power = 100;
		homeLandNpcData.satiety = 100;
		homeLandNpcData.happiness = 100;
		homeLandNpcData.state = HomeLandNpcState.Normal;
		homeLandNpcData.workType = HomeLandInteractType.None;
		HomeLandNpcEntity npc = await AddNewNpcFromData(homeLandNpcData);
		if (!RegisterNpc(npc))
		{
			npc?.Free();
			return;
		}
		int npcId = npc.id;
		object lifetime = _npcLifetime;
		await npc.StartAI();
		if (IsCurrentNpc(npc, npcId, lifetime) && _isEditPaused)
		{
			npc.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent)?.PauseMove(isPause: true);
			Singleton<NpcBehaviorTreeManager>.Instance.GetInterruptibleEngine(npc.id)?.Pause();
			RemovePresentationNpc(npc);
			npc.HideEntity();
		}
	}

	public void RemoveNpc(int npcId)
	{
		if (_npcEntities.TryGetValue(npcId, out var value))
		{
			value.HideEntity();
			UnregisterNpc(value);
			value.Free();
		}
	}

	public bool CommitNpcEdit(HomeLandNpcEntity npc, Vector3 finalWorldPosition)
	{
		if (npc == null)
		{
			return false;
		}
		npc.currentPhysicalPos = finalWorldPosition;
		npc.currentMeshPos = HomeLandUtils.WorldToGrid(finalWorldPosition);
		bool isEditing = Singleton<HomeLandModule>.Instance.HomeData.IsEditing;
		return Singleton<HomeLandModule>.Instance.HomeData.UpdateNpc(npc.npcData, isEditing);
	}

	public void SyncAllRuntimeDataToHomeData(bool recordChanges)
	{
		foreach (HomeLandNpcEntity value in _npcEntities.Values)
		{
			if (value.currentPhysicalPos != Vector3.zero)
			{
				value.currentMeshPos = HomeLandUtils.WorldToGrid(value.currentPhysicalPos);
			}
			Singleton<HomeLandModule>.Instance.HomeData.UpdateNpc(value.npcData, recordChanges);
		}
	}

	public HomeLandNpcEntity GetNpcByGO(GameObject gameObject)
	{
		return _npcMap.GetValueOrDefault(gameObject);
	}

	public HomeLandNpcEntity GetNpcEntityById(int npcId)
	{
		return _npcEntities.GetValueOrDefault(npcId);
	}

	public Dictionary<int, HomeLandNpcEntity>.ValueCollection GetAllNpcs()
	{
		return _npcEntities.Values;
	}

	public async UniTask EnterHomeLand()
	{
		if (_isDisposed)
		{
			return;
		}
		_isLeaving = false;
		if (_npcEntities.Count == 0)
		{
			InitNpcs();
		}
		else
		{
			if (!TryGetNpcRoot())
			{
				return;
			}
			List<HomeLandNpcEntity> npcsCopy = ListPool<HomeLandNpcEntity>.Get();
			npcsCopy.AddRange(_npcEntities.Values);
			foreach (HomeLandNpcEntity npc in npcsCopy)
			{
				if (npc != null && npc.Floor == homeLandMainCtrl.currentFloor && !npc.isSuccessfullyLoaded)
				{
					await npc.LoadAndInstantiate(_npcRoot);
					if (npc.gameObject != null)
					{
						_npcMap.Add(npc.gameObject, npc);
					}
				}
			}
			ListPool<HomeLandNpcEntity>.Put(npcsCopy);
		}
		await UpdateNpcVisibilityByFloor(homeLandMainCtrl.currentFloor);
	}

	public void ExitHomeLand()
	{
		_isLeaving = true;
		_npcLifetime = new object();
		CancelPendingNpcs();
		List<HomeLandNpcEntity> list = ListPool<HomeLandNpcEntity>.Get();
		list.AddRange(_npcEntities.Values);
		foreach (HomeLandNpcEntity item in list)
		{
			item.HideEntity();
		}
		ListPool<HomeLandNpcEntity>.Put(list);
		_npcMap.Clear();
	}

	public void ClearNpcs()
	{
		List<HomeLandNpcEntity> list = ListPool<HomeLandNpcEntity>.Get();
		list.AddRange(_npcEntities.Values);
		_npcLifetime = new object();
		_npcEntities.Clear();
		_npcMap.Clear();
		try
		{
			CancelPendingNpcs();
			foreach (HomeLandNpcEntity item in list)
			{
				item.Free();
			}
			Singleton<NpcBehaviorTreeManager>.Instance.Clear();
		}
		finally
		{
			ListPool<HomeLandNpcEntity>.Put(list);
		}
	}

	public async UniTask ReloadFromHomeData()
	{
		ClearNpcs();
		InitNpcs();
		await UpdateNpcVisibilityByFloor(homeLandMainCtrl.currentFloor);
		await StartAI();
		SetEditPaused(_isEditPaused);
	}

	public void RestoreChangedNpcs(HomeLandEditChangeSet changes)
	{
		if (changes == null || !changes.HasNpcChanges)
		{
			return;
		}
		foreach (HomeNPCPOD updateNpc in changes.updateNpcs)
		{
			if (_npcEntities.TryGetValue(updateNpc.id, out var value) && Singleton<HomeLandModule>.Instance.HomeData.TryCreateNpcRuntimeCopy(updateNpc.id, out var runtimeData))
			{
				value.npcData.CopyFrom(runtimeData);
				value.currentPhysicalPos = HomeLandUtils.GridToWorld(value.currentMeshPos);
				if (value.transform != null)
				{
					value.transform.position = value.currentPhysicalPos;
				}
				ClassPool.PutAutoType(runtimeData);
			}
		}
	}

	public async UniTask UpdateNpcVisibilityByFloor(int currentFloor)
	{
		List<UniTask> tasks = ListPool<UniTask>.Get();
		List<HomeLandNpcEntity> npcsCopy = ListPool<HomeLandNpcEntity>.Get();
		try
		{
			npcsCopy.AddRange(_npcEntities.Values);
			foreach (HomeLandNpcEntity item in npcsCopy)
			{
				if (item.Floor == currentFloor)
				{
					tasks.Add(LoadAndShowNpc(item));
					continue;
				}
				RemovePresentationNpc(item);
				item.HideEntity();
			}
			await UniTask.WhenAll(tasks);
		}
		finally
		{
			ListPool<HomeLandNpcEntity>.Put(npcsCopy);
			ListPool<UniTask>.Put(tasks);
		}
	}

	private bool TryGetNpcRoot()
	{
		if (_npcRoot != null)
		{
			return true;
		}
		GameObject gameObject = GameObject.Find("Env/NpcRoot");
		if (gameObject == null)
		{
			LogGame.LogError("家园场景缺少 Env/NpcRoot 节点");
			return false;
		}
		_npcRoot = gameObject.transform;
		return true;
	}

	private async UniTask LoadAndShowNpc(HomeLandNpcEntity npc)
	{
		if (npc == null || _isEditPaused)
		{
			return;
		}
		int npcId = npc.id;
		object lifetime = _npcLifetime;
		if (!IsCurrentNpc(npc, npcId, lifetime))
		{
			return;
		}
		if (npc.isSuccessfullyLoaded)
		{
			await npc.ShowEntity();
		}
		else
		{
			if (!TryGetNpcRoot())
			{
				return;
			}
			await npc.LoadAndInstantiate(_npcRoot);
			if (IsCurrentNpc(npc, npcId, lifetime) && npc.isSuccessfullyLoaded)
			{
				if (_isEditPaused || npc.Floor != homeLandMainCtrl.currentFloor)
				{
					npc.HideEntity();
				}
				else
				{
					AddPresentationNpc(npc);
				}
			}
		}
	}

	private void AddPresentationNpc(HomeLandNpcEntity npc)
	{
		if (npc != null && npc.isSuccessfullyLoaded)
		{
			_npcMap.TryAdd(npc.gameObject, npc);
		}
	}

	public void RemovePresentationNpc(HomeLandNpcEntity npc)
	{
		if (npc != null && npc.gameObject != null && _npcMap.TryGetValue(npc.gameObject, out var value) && value == npc)
		{
			_npcMap.Remove(npc.gameObject);
		}
	}

	public HomeLandNpcEntity GetInteractNpcEntityByPos(int floor, Vector2Int pos)
	{
		foreach (HomeLandNpcEntity value in _npcEntities.Values)
		{
			if (value.Floor == floor)
			{
				HomeLandInteractComponent component = value.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
				if (component != null && component.CanInteractPos(pos))
				{
					return value;
				}
			}
		}
		return null;
	}

	public async UniTask StartAI()
	{
		List<UniTask> tasks = ListPool<UniTask>.Get();
		try
		{
			foreach (HomeLandNpcEntity value in _npcEntities.Values)
			{
				tasks.Add(value.StartAI());
			}
			await UniTask.WhenAll(tasks);
		}
		finally
		{
			ListPool<UniTask>.Put(tasks);
		}
	}

	private bool TryFindNearestWalkablePosition(int floor, Vector2Int origin, out Vector2Int result)
	{
		Queue<Vector2Int> val = new Queue<Vector2Int>();
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		val.Enqueue(origin);
		hashSet.Add(origin);
		while (val.Count > 0)
		{
			Vector2Int vector2Int = val.Dequeue();
			if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(floor, vector2Int.x, vector2Int.y))
			{
				result = vector2Int;
				return true;
			}
			Vector2Int[] navigationRecoveryDirections = NavigationRecoveryDirections;
			foreach (Vector2Int vector2Int2 in navigationRecoveryDirections)
			{
				Vector2Int vector2Int3 = vector2Int + vector2Int2;
				if (vector2Int3.x >= 0 && vector2Int3.x < HomelandConstant.RowCount && vector2Int3.y >= 0 && vector2Int3.y < HomelandConstant.ColumnCount && hashSet.Add(vector2Int3))
				{
					val.Enqueue(vector2Int3);
				}
			}
		}
		result = HomelandConstant.CantTriggerPos;
		return false;
	}

	private bool TryRecoverNpcPosition(HomeLandNpcEntity npc)
	{
		if (npc == null)
		{
			return false;
		}
		Vector2Int vector2Int = ((npc.currentPhysicalPos != Vector3.zero) ? HomeLandUtils.WorldToGrid(npc.currentPhysicalPos) : npc.currentMeshPos);
		if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(npc.Floor, vector2Int.x, vector2Int.y))
		{
			npc.currentMeshPos = vector2Int;
			return true;
		}
		if (!TryFindNearestWalkablePosition(npc.Floor, vector2Int, out var result))
		{
			return false;
		}
		HomeLandNpcMoveComponent component = npc.GetComponent<HomeLandNpcMoveComponent>(ETComponentType.HomeLandNpcMoveComponent);
		if (component == null)
		{
			return false;
		}
		component.Move(HomeLandUtils.GridToWorld(result));
		return true;
	}

	public void ResumeAfterEdit(bool navigationMapChanged)
	{
		_isEditPaused = false;
		foreach (HomeLandNpcEntity value in _npcEntities.Values)
		{
			HomeLandAutoNavigationComponent component = value.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent);
			bool flag = true;
			if (navigationMapChanged)
			{
				component?.InvalidateForMapChanged();
				flag = TryRecoverNpcPosition(value);
			}
			component?.PauseMove(!flag);
			InterruptibleBehaviorTreeEngine interruptibleEngine = Singleton<NpcBehaviorTreeManager>.Instance.GetInterruptibleEngine(value.id);
			if (flag)
			{
				interruptibleEngine?.Resume();
				if (value.Floor == homeLandMainCtrl.currentFloor)
				{
					LoadAndShowNpc(value).Forget();
				}
			}
			else
			{
				interruptibleEngine?.Pause();
				LogGame.LogError($"家园编辑结束后无法恢复 NPC 位置，NPC ID: {value.id}");
			}
		}
	}

	public void SetEditPaused(bool paused)
	{
		_isEditPaused = paused;
		foreach (HomeLandNpcEntity value in _npcEntities.Values)
		{
			value.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent)?.PauseMove(paused);
			InterruptibleBehaviorTreeEngine interruptibleEngine = Singleton<NpcBehaviorTreeManager>.Instance.GetInterruptibleEngine(value.id);
			if (paused)
			{
				interruptibleEngine?.Pause();
				RemovePresentationNpc(value);
				value.HideEntity();
				continue;
			}
			interruptibleEngine?.Resume();
			if (value.Floor == homeLandMainCtrl.currentFloor)
			{
				LoadAndShowNpc(value).Forget();
			}
		}
	}
}

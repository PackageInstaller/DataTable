using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using Lens.Gameplay.Tools.MagicaCloth;
using MagicaCloth2;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class ModelManager : Singleton<ModelManager>
{
	public class Pool
	{
		public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCreateObj_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IModel> _003C_003Et__builder;

			public Pool _003C_003E4__this;

			public CancellationToken? _token;

			public bool isHighPriority;

			private UniTask<UnityEngine.Object>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				Pool pool = _003C_003E4__this;
				IModel result;
				try
				{
					UniTask<UnityEngine.Object>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = ExternalManager.InstantiateAsync(pool.obj, _token, isHighPriority, parent).GetAwaiter();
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
					GameObject gameObject = awaiter.GetResult() as GameObject;
					IModel model = null;
					MonoBehaviour[] components = gameObject.GetComponents<MonoBehaviour>();
					for (int i = 0; i < components.Length; i++)
					{
						if (components[i] is IModel)
						{
							model = components[i] as IModel;
							break;
						}
					}
					if (model == null)
					{
						model = gameObject.AddComponent<ModelControl>();
						if (Macro.log)
						{
							Log("model must addComponent of ModelControl or ModelManual or ModelData=>" + pool.obj.name);
						}
					}
					model.OnCreate();
					gameObject.transform.SetParent(parent);
					model.index = pool.index;
					result = model;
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
		private struct _003CGet_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IModel> _003C_003Et__builder;

			public Pool _003C_003E4__this;

			public CancellationToken? _token;

			public bool isHighPriority;

			private UniTask<IModel>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				Pool pool = _003C_003E4__this;
				IModel result;
				try
				{
					UniTask<IModel>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d6;
					}
					pool.time = Time.time;
					if (pool.freeList.Count <= 0)
					{
						awaiter = pool.CreateObj(_token, isHighPriority).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d6;
					}
					IModel model = pool.freeList.get_Item(0);
					pool.freeList.RemoveAt(0);
					pool.freeHashList.Remove(model.GetHashCode());
					model.OnUse();
					pool.usingList.Add(model);
					result = model;
					goto end_IL_000e;
					IL_00d6:
					IModel result2 = awaiter.GetResult();
					result2.OnUse();
					pool.usingList.Add(result2);
					result = result2;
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

		public long index;

		public int storeCount;

		public string path;

		public bool isStored;

		public float time;

		public GameObject obj;

		public bool isUnDispose;

		public List<int> markList = new List<int>();

		public List<IModel> usingList = new List<IModel>();

		public List<IModel> freeList = new List<IModel>();

		public HashSet<long> freeHashList = new HashSet<long>();

		public DGLoadAssetAsync loadHandler;

		public float freeTime;

		public AssetOperation m_handle;

		public string debugString;

		public event Action storeOver;

		public Pool()
		{
			isUnDispose = false;
		}

		public void MarkReference(int markIndex)
		{
			if (!markList.Contains(markIndex))
			{
				markList.Add(markIndex);
			}
		}

		public void UnmarkReference(int markIndex)
		{
			if (markList.Contains(markIndex))
			{
				markList.Remove(markIndex);
			}
		}

		public void Initialize(Action onStoreHandler, CancellationToken? _token = null, LoadPriority priority = LoadPriority.Low)
		{
			freeList = new List<IModel>(storeCount);
			freeHashList = new HashSet<long>(storeCount);
			usingList = new List<IModel>(storeCount);
			m_handle = loadHandler(path, null, Macro.isForceSyncLoadAsset ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
			m_handle.Completed += (AssetHandle handle) =>
			{
				UniTask.Void(async () =>
				{
					UnityEngine.Object obj = ((!m_handle.ReloadOperation) ? handle.AssetObject : m_handle.GetAsset<UnityEngine.Object>());
					if (obj == null)
					{
						Log(path + " not found !");
						this.obj = new GameObject(index.ToString());
					}
					else
					{
						this.obj = obj as GameObject;
					}
					storeCount = 0;
					onStoreHandler?.Invoke();
					onStoreHandler = null;
					storeOver?.Invoke();
					storeOver = null;
				});
			};
		}

		public void Initialize(GameObject avatarGameObject)
		{
			freeList = new List<IModel>(storeCount);
			freeHashList = new HashSet<long>(storeCount);
			usingList = new List<IModel>(storeCount);
			obj = avatarGameObject;
			IModel model = null;
			MonoBehaviour[] components = obj.GetComponents<MonoBehaviour>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] is IModel)
				{
					model = components[i] as IModel;
					break;
				}
			}
			if (model == null)
			{
				model = obj.AddComponent<ModelControl>();
				if (Macro.log)
				{
					Log("model must addComponent of ModelControl or ModelManual or ModelData=>" + obj.name);
				}
			}
			model.OnCreate();
			obj.transform.SetParent(parent);
			model.index = index;
			storeCount = 0;
		}

		public async UniTask Add(int count)
		{
			for (int i = 0; i < count; i++)
			{
				IModel model = await CreateObj();
				freeList.Add(model);
				freeHashList.Add(model.GetHashCode());
			}
		}

		[AsyncStateMachine(typeof(_003CGet_003Ed__25))]
		public UniTask<IModel> Get(CancellationToken? _token = null, bool isHighPriority = false)
		{
			_003CGet_003Ed__25 stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IModel>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._token = _token;
			stateMachine.isHighPriority = isHighPriority;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		public void Update(float deltaTime)
		{
			using (new ProfilerScopeName("ModelManagerUsingListUpdate"))
			{
				foreach (IModel @using in usingList)
				{
					if (@using.NeedUpdate)
					{
						@using.OnUpdate();
					}
				}
				if (usingList.Count > 0)
				{
					freeTime = 0f;
				}
				else if (markList.Count == 0 && !(obj == null))
				{
					freeTime += deltaTime;
				}
			}
		}

		public void Free(IModel obj, bool recycle = true)
		{
			if (!freeHashList.Contains(obj.GetHashCode()))
			{
				time = Time.time;
				obj.OnFree();
				if (recycle)
				{
					obj.destroyTime = time + Singleton<ModelManager>.p_instance.INSTANCE_RELEASE_TIME * (1f + UnityEngine.Random.Range(0f, 0.5f));
					freeList.Add(obj);
					freeHashList.Add(obj.GetHashCode());
				}
				usingList.Remove(obj);
			}
		}

		public void Clear()
		{
			for (int i = 0; i < freeList.Count; i++)
			{
				ExternalManager.Destroy(freeList.get_Item(i).gameObject);
			}
			for (int j = 0; j < usingList.Count; j++)
			{
				ExternalManager.Destroy(usingList.get_Item(j).gameObject);
			}
			obj = null;
			if (m_handle.IsValid)
			{
				m_handle.Dispose();
				m_handle = default;
			}
			usingList.Clear();
			freeList.Clear();
			freeHashList.Clear();
			loadHandler = null;
			markList.Clear();
			storeOver = null;
			index = 0L;
			storeCount = 0;
			isUnDispose = false;
			freeTime = 0f;
		}

		public void OnReset()
		{
			index = 0L;
			storeCount = 0;
			freeList.Clear();
			freeHashList.Clear();
			usingList.Clear();
			loadHandler = null;
			isUnDispose = false;
			obj = null;
		}

		[AsyncStateMachine(typeof(_003CCreateObj_003Ed__30))]
		public UniTask<IModel> CreateObj(CancellationToken? _token = null, bool isHighPriority = false)
		{
			_003CCreateObj_003Ed__30 stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IModel>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._token = _token;
			stateMachine.isHighPriority = isHighPriority;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}
	}

	private class WaitFree
	{
		public IModel waitFree;

		public int freeTime;

		public Action freeHandler;

		public void Clear()
		{
			waitFree = null;
			freeTime = 0;
			freeHandler = null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGet_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IModel> _003C_003Et__builder;

		public long hash;

		public CancellationToken? _token;

		public bool isHighPriority;

		public Transform parent;

		public Vector3 position;

		public Quaternion rotation;

		public bool autoActive;

		private UniTask<IModel>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IModel result2;
			try
			{
				UniTask<IModel>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = _Get(hash, _token, isHighPriority).GetAwaiter();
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
				IModel result = awaiter.GetResult();
				if (result != null)
				{
					if (result.gameObject.activeSelf)
					{
						result.gameObject.SetActive(value: false);
					}
					result.transform.SetParent(parent);
					result.transform.localPosition = position;
					result.transform.localRotation = rotation;
					if (autoActive)
					{
						result.gameObject.SetActive(value: true);
					}
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003C_Get_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IModel> _003C_003Et__builder;

		public long hash;

		public CancellationToken? _token;

		public bool isHighPriority;

		private UniTask<IModel>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IModel result;
			try
			{
				UniTask<IModel>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (Singleton<ModelManager>.p_instance.m_dic.TryGetValue(hash, out var value))
				{
					awaiter = value.Get(_token, isHighPriority).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_008b;
				}
				result = null;
				goto end_IL_0007;
				IL_008b:
				IModel result2 = awaiter.GetResult();
				getHandler?.Invoke(hash);
				result = result2;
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

	public const string tag = "ModelManager";

	public static Action<long> getHandler;

	public static Action<long> freeHandler;

	public static Action<long> storeHandler;

	public static Action<long> clearHandler;

	public Pool.DGLoadAssetAsync loadHandler;

	public Func<long, string> keyToPathHandler;

	public Action<long> destroyHandler;

	public static Transform parent;

	private static AzurIKSettings ikAgent;

	private static bool openMagicCloth;

	private static bool isMagicClothInit;

	public static bool OpenMagicCloth = true;

	private Dictionary<long, Pool> m_dic;

	private List<long> unDisposeId = new List<long>();

	private List<WaitFree> m_freeWaitList = new List<WaitFree>();

	private CacheQueue<WaitFree> m_usingWaitList;

	private List<long> m_waitDeleteList = new List<long>();

	private Action<string, string> m_logHandler;

	private AssetOperation m_EmptyModelHandler;

	private readonly LiteTimer timer = new LiteTimer();

	private PoolDictFrameTask<long, Pool> poolDictFrameTask;

	public static bool EnableMagicCloth
	{
		get
		{
			if (ikAgent != null && (bool)ikAgent.MagicClothActive)
			{
				return OpenMagicCloth;
			}
			return false;
		}
	}

	public static bool EnableIk
	{
		get
		{
			if (ikAgent != null)
			{
				return ikAgent.IKActive;
			}
			return false;
		}
	}

	private float RESOURCE_RELEASE_TIME => ResStrategyMgr.model.resCacheTIme;

	private float INSTANCE_RELEASE_TIME => ResStrategyMgr.model.modelCacheTIme;

	public override void Initialize(Options options = null)
	{
		m_dic = new Dictionary<long, Pool>();
		GameObject gameObject = new GameObject("[ModelManager]");
		parent = gameObject.transform;
		parent.transform.position = new Vector3(-10f, -10f, -10f);
		gameObject.SetActive(value: false);
		m_EmptyModelHandler = AssetManager.Instance.LoadAssetSync<GameObject>(BattleConfigManager.Data.defaultEmptyModelPath, EAssetOperationModule.Battle);
		if (m_EmptyModelHandler.Success)
		{
			Store(UnityEngine.Object.Instantiate(m_EmptyModelHandler.GetAsset<GameObject>()), BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode());
			MarkReference(BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode(), -999999);
		}
		poolDictFrameTask = new PoolDictFrameTask<long, Pool>(m_dic, UpdateFreeListPool, IsEntityCreateBusy);
		ikAgent = AzurQuality.RegisterAgent<AzurIKSettings>("IK和MagicCloth设置").Data;
		isMagicClothInit = false;
		OpenMagicCloth = true;
		string collectionName = "[ModelManager]WaitFreeList";
		m_usingWaitList = new CacheQueue<WaitFree>(collectionName, (WaitFree item) =>
		{
			item.Clear();
		}, 1000, 20);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		poolDictFrameTask?.Stop();
		poolDictFrameTask = null;
		ClearAll();
		getHandler = null;
		freeHandler = null;
		clearHandler = null;
		storeHandler = null;
	}

	public override void Reset()
	{
		poolDictFrameTask?.Stop();
		poolDictFrameTask = null;
		ClearAll();
		getHandler = null;
		freeHandler = null;
		clearHandler = null;
		storeHandler = null;
	}

	public override void Dispose()
	{
		poolDictFrameTask?.Stop();
		poolDictFrameTask = null;
		if (parent != null)
		{
			ExternalManager.Destroy(parent.gameObject);
		}
		parent = null;
		getHandler = null;
		freeHandler = null;
		clearHandler = null;
		storeHandler = null;
		Singleton<ModelManager>.p_instance = null;
		ikAgent = null;
	}

	public override void Update()
	{
		timer.Update(TimeManager.globalTimeAsDouble);
		for (int i = 0; i < m_freeWaitList.Count; i++)
		{
			WaitFree waitFree = m_freeWaitList.get_Item(i);
			waitFree.freeTime -= (int)(timer.deltaTime * 1000f);
			if (waitFree.freeTime <= 0)
			{
				if (waitFree.freeHandler != null)
				{
					waitFree.freeHandler();
					waitFree.freeHandler = null;
				}
				m_freeWaitList.Remove(waitFree);
				Free(waitFree.waitFree);
				waitFree.Clear();
				m_usingWaitList.Enqueue(waitFree);
				i--;
			}
		}
		m_waitDeleteList.Clear();
		foreach (KeyValuePair<long, Pool> item in m_dic)
		{
			item.Value.Update(timer.deltaTime);
			if (item.Key != EntityManager.AVATAR_OBJ_MODEL_INDEX)
			{
				if (item.Value.obj == null && !item.Value.m_handle.IsValid)
				{
					m_waitDeleteList.Add(item.Key);
					item.Value.Clear();
				}
				else if (item.Value.markList.Count <= 0 && (Macro.isLoadingSceneClearPool || item.Value.freeTime > RESOURCE_RELEASE_TIME))
				{
					m_waitDeleteList.Add(item.Key);
					item.Value.Clear();
				}
			}
		}
		for (int j = 0; j < m_waitDeleteList.Count; j++)
		{
			m_dic.Remove(m_waitDeleteList.get_Item(j));
		}
		poolDictFrameTask?.TryStartFrameUpdateFreeListTask();
		if (openMagicCloth == EnableMagicCloth && isMagicClothInit)
		{
			return;
		}
		if (MagicaPhysicsManager.IsEnable)
		{
			if (!EnableMagicCloth)
			{
				MagicaPhysicsManager.ClearCustomGameLoop();
				MagicaManager.ClearCustomGameLoop();
				CreateSingleton<MagicaPhysicsManager>.Instance.updatePlayerLoop = true;
			}
			else if (isMagicClothInit)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.updatePlayerLoop = false;
			}
		}
		CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = EnableMagicCloth;
		openMagicCloth = EnableMagicCloth;
		isMagicClothInit = true;
	}

	public static void ManualUpdate()
	{
		Singleton<ModelManager>.p_instance?.Update();
		Singleton<ModelManager>.p_instance?.LateUpdate();
	}

	public void ManualGC()
	{
		if (Singleton<ModelManager>.p_instance.m_dic == null)
		{
			return;
		}
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		foreach (KeyValuePair<long, Pool> item in Singleton<ModelManager>.p_instance.m_dic)
		{
			UpdateFreeListPool(item.Value);
		}
		Singleton<ModelManager>.p_instance?.Update();
		Singleton<ModelManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	private static bool IsEntityCreateBusy()
	{
		return EntityPreloadManager.GetOrCreateFrameActionTaskGroupData(EntityPreloadManager.EFrameActionTaskGroup.createEntity).taskCount > EntityPreloadManager._GetTargetFrameRate();
	}

	private static void UpdateFreeListPool(Pool pool)
	{
		for (int num = pool.freeList.Count - 1; num >= 0; num--)
		{
			IModel model = pool.freeList.get_Item(num);
			if (Macro.isLoadingSceneClearPool || (model.destroyTime > 0f && Time.time > model.destroyTime))
			{
				ExternalManager.Destroy(model.gameObject);
				pool.freeList.RemoveAt(num);
				pool.freeHashList.Remove(model.GetHashCode());
			}
		}
	}

	public static void Store(Dictionary<long, ModelStoreData> list, Action onStoreOver, int markEntityid = 0, CancellationToken? _token = null, LoadPriority priority = LoadPriority.Low)
	{
		int count = list.Count;
		if (count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		Action onStoreHandler = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		foreach (KeyValuePair<long, ModelStoreData> item in list)
		{
			ModelStoreData value = item.Value;
			_StoreOne(value.index, value.count, value.path, onStoreHandler, markEntityid, _token, priority);
		}
	}

	public static void StoreOne(EntityHandle entityHandle, long hash, int count, string path, Action onStoreHandler, CancellationToken? _token = null)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("ModelManager.StoreOne[{0}] EntityHandle is null", path, ELogModule.Asset);
			return;
		}
		int entityId = entityHandle.entity.data.entityId;
		_StoreOne(hash, count, path, onStoreHandler, entityId, _token);
	}

	private static void _StoreOne(long hash, int count, string path, Action onStoreHandler, int markEntityid = 0, CancellationToken? _token = null, LoadPriority priority = LoadPriority.Low)
	{
		Dictionary<long, Pool> dic = Singleton<ModelManager>.p_instance.m_dic;
		if (dic.ContainsKey(hash))
		{
			if (markEntityid != 0)
			{
				MarkReference(hash, markEntityid);
			}
			if (dic.get_Item(hash).obj != null)
			{
				onStoreHandler?.Invoke();
			}
			else
			{
				dic.get_Item(hash).storeOver += onStoreHandler;
			}
			return;
		}
		Pool pool = new Pool();
		pool.index = hash;
		pool.storeCount = Mathf.Min(count, 3);
		pool.path = path;
		pool.isStored = true;
		dic.Add(hash, pool);
		pool.loadHandler = Singleton<ModelManager>.p_instance.loadHandler;
		pool.debugString = $"ModelManager 创建EntityId : {markEntityid} || hash : {hash} || path : {path}";
		if (markEntityid != 0)
		{
			MarkReference(hash, markEntityid);
		}
		pool.Initialize(onStoreHandler, _token, priority);
	}

	public static void StoreAnimatorTimelineModel(List<int> indexList, AnimatorStateTimeLineConfigPreloadData config, int markIndex)
	{
		EntityHandle entity = EntityManager.GetEntity(markIndex);
		for (int i = 0; i < indexList.Count; i++)
		{
			int index = indexList.get_Item(i);
			string text = config.resourceMap.models.get_Item(index);
			int hashCode = text.GetHashCode();
			UnpreloadComponent.AddModelMark(hashCode, markIndex);
			StoreOne(entity, hashCode, 1, text, null);
		}
	}

	public static void Store(GameObject avatarObj, long id)
	{
		Dictionary<long, Pool> dic = Singleton<ModelManager>.p_instance.m_dic;
		if (!dic.ContainsKey(id))
		{
			Singleton<ModelManager>.p_instance.unDisposeId.Add(id);
			Pool pool = new Pool();
			pool.index = id;
			pool.storeCount = 1;
			pool.isStored = true;
			pool.isUnDispose = true;
			dic.Add(id, pool);
			pool.loadHandler = Singleton<ModelManager>.p_instance.loadHandler;
			pool.Initialize(avatarObj);
		}
	}

	public static bool IsStored(long id)
	{
		if (Singleton<ModelManager>.p_instance.m_dic.TryGetValue(id, out var value))
		{
			return value.isStored;
		}
		return false;
	}

	public static bool IsLoaded(long index)
	{
		if (Singleton<ModelManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			return value.obj != null;
		}
		return false;
	}

	public static bool IsLoaded(string path)
	{
		return IsLoaded(Singleton<ModelManager>.p_instance.GetPoolByPath(path));
	}

	public static bool IsStored(string path)
	{
		return IsStored(Singleton<ModelManager>.p_instance.GetPoolByPath(path));
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<ModelManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			value.MarkReference(markIndex);
		}
	}

	public static void UnmarkReference(long index, int markIndex, bool destroyImmediate = false)
	{
		if (Singleton<ModelManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			value.UnmarkReference(markIndex);
		}
	}

	[AsyncStateMachine(typeof(_003CGet_003Ed__52))]
	public static UniTask<IModel> Get(long hash, Transform parent, Vector3 position, Quaternion rotation, bool autoActive = true, CancellationToken? _token = null, bool isHighPriority = false)
	{
		_003CGet_003Ed__52 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IModel>.Create();
		stateMachine.hash = hash;
		stateMachine.parent = parent;
		stateMachine.position = position;
		stateMachine.rotation = rotation;
		stateMachine.autoActive = autoActive;
		stateMachine._token = _token;
		stateMachine.isHighPriority = isHighPriority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_Get_003Ed__53))]
	public static UniTask<IModel> _Get(long hash, CancellationToken? _token = null, bool isHighPriority = false)
	{
		_003C_Get_003Ed__53 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IModel>.Create();
		stateMachine.hash = hash;
		stateMachine._token = _token;
		stateMachine.isHighPriority = isHighPriority;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static IModel TryGetFreeModel(long hash)
	{
		if (!Singleton<ModelManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			return null;
		}
		if (value.freeList.Count > 0)
		{
			return value.freeList.get_Item(0);
		}
		return null;
	}

	public static void Free(IModel obj, int freeTime = -1, Action onFreeHandler = null, bool recycleGO = true)
	{
		if (obj == null)
		{
			onFreeHandler?.Invoke();
			return;
		}
		if (freeTime > 0)
		{
			WaitFree waitFree = null;
			waitFree = ((Singleton<ModelManager>.p_instance.m_usingWaitList.Count > 0) ? Singleton<ModelManager>.p_instance.m_usingWaitList.Dequeue() : new WaitFree());
			waitFree.waitFree = obj;
			waitFree.freeHandler = onFreeHandler;
			waitFree.freeTime = freeTime;
			Singleton<ModelManager>.p_instance.m_freeWaitList.Add(waitFree);
			return;
		}
		onFreeHandler?.Invoke();
		long index = obj.index;
		Singleton<ModelManager>.p_instance.m_dic.get_Item(index).Free(obj, recycleGO);
		if (recycleGO)
		{
			if (obj.gameObject != null)
			{
				Vector3 localScale = obj.transform.localScale;
				obj.transform.SetParent(parent);
				obj.transform.localScale = localScale;
			}
		}
		else if (obj.gameObject != null)
		{
			obj.gameObject.SetActive(value: false);
			ExternalManager.Destroy(obj.gameObject);
		}
		if (freeHandler != null)
		{
			freeHandler(index);
		}
	}

	public static void Clear(int index)
	{
		Singleton<ModelManager>.p_instance.m_dic.get_Item((long)index).Clear();
		Singleton<ModelManager>.p_instance.destroyHandler?.Invoke(index);
	}

	public static void Clear()
	{
		foreach (KeyValuePair<long, Pool> item in Singleton<ModelManager>.p_instance.m_dic)
		{
			if (clearHandler != null)
			{
				clearHandler(item.Key);
			}
			item.Value.Clear();
			Singleton<ModelManager>.p_instance.destroyHandler?.Invoke(item.Key);
		}
	}

	public static void ClearCache(bool allCache)
	{
	}

	public static void ClearAll()
	{
		foreach (KeyValuePair<long, Pool> item in Singleton<ModelManager>.p_instance.m_dic.ToDictionary((KeyValuePair<long, Pool> entry) => entry.Key, (KeyValuePair<long, Pool> entry) => entry.Value))
		{
			if (!item.Value.isUnDispose)
			{
				if (clearHandler != null)
				{
					clearHandler(item.Key);
				}
				item.Value.Clear();
				Singleton<ModelManager>.p_instance.destroyHandler?.Invoke(item.Key);
				Singleton<ModelManager>.p_instance.m_dic.Remove(item.Key);
			}
		}
		Singleton<ModelManager>.p_instance.m_freeWaitList.Clear();
		Singleton<ModelManager>.p_instance.m_usingWaitList.Clear();
		Singleton<ModelManager>.p_instance.m_waitDeleteList.Clear();
	}

	private static void Log(string str)
	{
		if (Singleton<ModelManager>.p_instance.m_logHandler != null)
		{
			Singleton<ModelManager>.p_instance.m_logHandler("ModelManager", str);
		}
	}

	private long GetPoolByPath(string path)
	{
		Dictionary<long, Pool>.Enumerator enumerator = m_dic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (path.Equals(enumerator.Current.Value.path))
			{
				return enumerator.Current.Key;
			}
		}
		return -1L;
	}

	public static int GetUsingCount()
	{
		if (Singleton<ModelManager>.p_instance.m_dic == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<long, Pool> item in Singleton<ModelManager>.p_instance.m_dic)
		{
			num += item.Value.usingList.Count;
		}
		return num;
	}

	public static int GetFreeCount()
	{
		if (Singleton<ModelManager>.p_instance.m_dic == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<long, Pool> item in Singleton<ModelManager>.p_instance.m_dic)
		{
			num += item.Value.freeList.Count;
		}
		return num;
	}

	public static int GetModelInstanceIdByIndex(long index)
	{
		if (!Singleton<ModelManager>.p_instance.m_dic.ContainsKey(index))
		{
			return -1;
		}
		return Singleton<ModelManager>.p_instance.m_dic.get_Item(index).obj.GetInstanceID();
	}
}

namespace StoryFlowSequencer
{
	public abstract class StoryFlowSingletonManagerBase<TManager> : MonoBehaviour where TManager : StoryFlowSingletonManagerBase<TManager>
	{
		private static TManager _instance;

		private static StoryFlowSingletonManagerStatus _status;

		private readonly List<MonoBehaviour> _managedBehaviours = new List<MonoBehaviour>();

		public static bool hasInstance => (UnityEngine.Object)(_instance) != (UnityEngine.Object)(null);

		public static TManager current => _instance;

		public static StoryFlowSingletonManagerStatus status => _status;

		public int managedBehaviourCount => _managedBehaviours.Count;

		public bool isActiveSingleton => (object)_instance == this;

		protected static TManager EnsureManagerInstance(string managerObjectName)
		{
			if (TryRecoverExisting(out var manager))
			{
				return manager;
			}
			GameObject gameObject = new GameObject(string.IsNullOrEmpty(managerObjectName) ? typeof(TManager).Name : managerObjectName);
			Transform transform = StoryFlowSequencerParentManager.GetManagerParent();
			if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
			_instance = gameObject.AddComponent<TManager>();
			return _instance;
		}

		protected static bool TryGetExisting(out TManager manager)
		{
			manager = _instance;
			return (UnityEngine.Object)(manager) != (UnityEngine.Object)(null);
		}

		protected static bool TryRecoverExisting(out TManager manager)
		{
			if ((UnityEngine.Object)(_instance) != (UnityEngine.Object)(null))
			{
				manager = _instance;
				return (byte)(1) != 0;
			}
			manager = UnityEngine.Object.FindObjectOfType<TManager>();
			if ((UnityEngine.Object)(manager) != (UnityEngine.Object)(null))
			{
				_instance = manager;
			}
			return (UnityEngine.Object)(manager) != (UnityEngine.Object)(null);
		}

		protected virtual void OnEnable()
		{
			if ((UnityEngine.Object)(_instance) != (UnityEngine.Object)(null) && (UnityEngine.Object)(_instance) != (UnityEngine.Object)(this))
			{
				OnDuplicateSingletonFound(_instance);
				return;
			}
			_instance = (TManager)this;
			_status = (StoryFlowSingletonManagerStatus)(1);
			OnSingletonActivated();
		}

		protected virtual void OnDisable()
		{
			if (!(UnityEngine.Object)(_instance) != (UnityEngine.Object)(this))
			{
				OnSingletonDeactivated();
				_instance = null;
				_status = (StoryFlowSingletonManagerStatus)2;
			}
		}

		protected virtual void OnDestroy()
		{
			if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
			{
				_instance = null;
				_status = (StoryFlowSingletonManagerStatus)3;
			}
			_managedBehaviours.Clear();
			OnSingletonDestroyed();
		}

		protected bool RegisterManagedBehaviour(MonoBehaviour behaviour)
		{
			if ((UnityEngine.Object)(behaviour) == (UnityEngine.Object)(null) || _managedBehaviours.Contains(behaviour))
			{
				return (byte)(0) != 0;
			}
			_managedBehaviours.Add(behaviour);
			OnManagedBehaviourRegistered(behaviour);
			return (byte)(1) != 0;
		}

		protected bool UnregisterManagedBehaviour(MonoBehaviour behaviour)
		{
			if ((UnityEngine.Object)(behaviour) == (UnityEngine.Object)(null))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			bool flag = _managedBehaviours.Remove(behaviour);
			if (flag)
			{
				OnManagedBehaviourUnregistered(behaviour);
			}
			return flag;
		}

		protected void RemoveManagedBehaviour(MonoBehaviour behaviour)
		{
			if ((UnityEngine.Object)(behaviour) == (UnityEngine.Object)(null))
			{
				_managedBehaviours.RemoveAll((MonoBehaviour item) => (UnityEngine.Object)(item) == (UnityEngine.Object)(null));
			}
			else
			{
				UnregisterManagedBehaviour(behaviour);
			}
		}

		protected void CopyManagedBehaviours(List<MonoBehaviour> results)
		{
			if (results != null)
			{
				results.Clear();
				results.AddRange(_managedBehaviours);
			}
		}

		protected virtual void OnSingletonActivated()
		{
		}

		protected virtual void OnSingletonDeactivated()
		{
		}

		protected virtual void OnSingletonDestroyed()
		{
		}

		protected virtual void OnDuplicateSingletonFound(TManager activeInstance)
		{
			StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(typeof(TManager).Name), (string)(" found duplicate singleton manager. The duplicate component will be disabled."))), (UnityEngine.Object)(this));
			((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		protected virtual void OnManagedBehaviourRegistered(MonoBehaviour behaviour)
		{
		}

		protected virtual void OnManagedBehaviourUnregistered(MonoBehaviour behaviour)
		{
		}
	}
}

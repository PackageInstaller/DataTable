namespace GCloud
{
	public abstract class ApolloObject
	{
		private static ulong s_objectId = 1uL;

		public ulong ObjectId { get; private set; }

		public bool AcceptMonoBehaviour { get; private set; }

		public bool Reflectible { get; private set; }

		protected float UpdateTimeLeft { get; set; }

		internal bool Removable { get; set; }

		private void init()
		{
			if (Reflectible)
			{
				ObjectId = s_objectId++;
				if (s_objectId == 0L)
				{
					s_objectId = 1uL;
				}
				ApolloObjectManager.Instance.AddObject(this);
			}
			if (AcceptMonoBehaviour)
			{
				ApolloObjectManager.Instance.AddAcceptUpdatedObject(this);
			}
		}

		protected ApolloObject()
		{
			Reflectible = true;
			AcceptMonoBehaviour = false;
			Removable = false;
			UpdateTimeLeft = -1f;
			init();
		}

		protected ApolloObject(bool reflectible, bool acceptMonoBehaviour)
		{
			UpdateTimeLeft = -1f;
			Reflectible = reflectible;
			AcceptMonoBehaviour = acceptMonoBehaviour;
			init();
		}

		~ApolloObject()
		{
			Destroy();
		}

		protected void Initialize(bool reflectible, bool acceptMonoBehaviour)
		{
			UpdateTimeLeft = -1f;
			Reflectible = reflectible;
			AcceptMonoBehaviour = acceptMonoBehaviour;
			init();
		}

		public virtual void Destroy()
		{
			Removable = true;
		}

		public void Update()
		{
			float deltaTime = Time.deltaTime;
			OnUpdate(deltaTime);
			if (UpdateTimeLeft > 0f)
			{
				UpdateTimeLeft -= deltaTime;
				if (UpdateTimeLeft <= 0f)
				{
					OnTimeOut();
				}
			}
		}

		protected virtual void OnUpdate(float deltaTime)
		{
		}

		protected virtual void OnTimeOut()
		{
		}

		public virtual void PerformVoidMethodWithId(int methodId)
		{
		}

		public virtual void PerformVoidMethodWithParam(int methodId, string param)
		{
		}

		public virtual void PerformVoidMethodWithBuffer(int methodId, IntPtr buff, int buffLen)
		{
		}

		public virtual void OnApplicationQuit()
		{
		}

		public virtual void OnApplicationPause(bool pauseStatus)
		{
		}

		public virtual void OnDisable()
		{
		}
	}
}

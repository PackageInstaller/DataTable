namespace Animancer
{
	public struct NodeParameter<T>
	{
		private StringReference _Key;

		public AnimancerNode Node { get; private set; }

		public readonly bool IsInitialized => Node != null;

		public StringReference Key
		{
			readonly get
			{
				return _Key;
			}
			set
			{
				if (!_Key.EqualsWhereEmptyIsNull(value))
				{
					UnBind();
					_Key = value;
					Bind();
				}
			}
		}

		public event Action<T> OnParameterChanged;

		public bool SetKeyCheckNeedsInitialize(StringReference key)
		{
			if (_Key.EqualsWhereEmptyIsNull(key))
			{
				return false;
			}
			if (IsInitialized)
			{
				UnBind();
				_Key = key;
				Bind();
				return false;
			}
			_Key = key;
			return true;
		}

		public void Initialize(AnimancerNode node, Action<T> onParameterChanged)
		{
			Node = node;
			System.Runtime.CompilerServices.Unsafe.As<NodeParameter<T>, NodeParameter<>>(ref this).OnParameterChanged = onParameterChanged;
			Bind();
		}

		public readonly void Bind()
		{
			if (Node.Graph != null && !_Key.IsNullOrEmpty())
			{
				Node.Graph.Parameters.AddOnValueChanged(_Key, System.Runtime.CompilerServices.Unsafe.As<NodeParameter<T>, NodeParameter<>>(ref this).OnParameterChanged, invokeImmediately: true);
			}
		}

		public readonly void BindIfInitialized()
		{
			if (IsInitialized)
			{
				Bind();
			}
		}

		public readonly void UnBind()
		{
			if (Node.Graph != null && !_Key.IsNullOrEmpty())
			{
				Node.Graph.Parameters.RemoveOnValueChanged(_Key, System.Runtime.CompilerServices.Unsafe.As<NodeParameter<T>, NodeParameter<>>(ref this).OnParameterChanged);
			}
		}

		public readonly void UnBindIfInitialized()
		{
			if (IsInitialized)
			{
				UnBind();
			}
		}
	}
}

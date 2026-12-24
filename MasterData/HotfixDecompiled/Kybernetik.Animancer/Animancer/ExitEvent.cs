namespace Animancer
{
	public class ExitEvent : Updatable
	{
		private Action _Callback;

		private AnimancerNode _Node;

		public Action Callback
		{
			get
			{
				return _Callback;
			}
			set
			{
				_Callback = value;
				if (_Callback != null)
				{
					EnableIfActive();
				}
				else
				{
					Disable();
				}
			}
		}

		public AnimancerNode Node
		{
			get
			{
				return _Node;
			}
			set
			{
				_Node = value;
				if (_Node != null)
				{
					EnableIfActive();
				}
				else
				{
					Disable();
				}
			}
		}

		public bool InvokeOnStartExiting { get; set; }

		public ExitEvent(AnimancerNode node, Action callback, bool invokeOnStartExiting = false)
		{
			_Node = node;
			_Callback = Callback;
			InvokeOnStartExiting = invokeOnStartExiting;
		}

		public void Enable()
		{
			if (_Callback != null)
			{
				_Node?.Graph?.RequirePostUpdate(this);
			}
		}

		public void EnableIfActive()
		{
			if (_Callback != null && _Node != null && _Node.Graph != null && _Node.TargetWeight > 0f)
			{
				_Node.Graph.RequirePostUpdate(this);
			}
		}

		public void Disable()
		{
			_Node?.Graph?.CancelPostUpdate(this);
		}

		public override void Update()
		{
			if (!_Node.IsValid())
			{
				return;
			}
			if (InvokeOnStartExiting)
			{
				if (_Node.TargetWeight != 0f)
				{
					return;
				}
			}
			else if (_Node.EffectiveWeight > 0f)
			{
				return;
			}
			_Callback();
			Disable();
		}
	}
}

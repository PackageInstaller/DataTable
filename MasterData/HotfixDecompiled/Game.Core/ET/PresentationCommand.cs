namespace ET
{
	public struct PresentationCommand
	{
		public Action Action;

		public IPresentationCommandInvoker Invoker;

		public object Target;

		public object Argument;

		public long Extra;

		public bool CanExecute
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(505))
				{
					return WrappersManagerImpl.GetPatch(505).__Gen_Wrap_192(ref this);
				}
				if (Action == null)
				{
					return Invoker != null;
				}
				return true;
			}
		}

		public static PresentationCommand FromAction(Action replay)
		{
			if (WrappersManagerImpl.IsPatched(506))
			{
				return WrappersManagerImpl.GetPatch(506).__Gen_Wrap_193(replay);
			}
			return new PresentationCommand
			{
				Action = replay
			};
		}

		public static PresentationCommand FromInvoker(IPresentationCommandInvoker invoker, object target, object argument, long extra = 0L)
		{
			if (WrappersManagerImpl.IsPatched(507))
			{
				return WrappersManagerImpl.GetPatch(507).__Gen_Wrap_194(invoker, target, argument, extra);
			}
			return new PresentationCommand
			{
				Invoker = invoker,
				Target = target,
				Argument = argument,
				Extra = extra
			};
		}

		public void Execute()
		{
			if (WrappersManagerImpl.IsPatched(508))
			{
				WrappersManagerImpl.GetPatch(508).__Gen_Wrap_195(ref this);
			}
			else if (Action != null)
			{
				Action();
			}
			else
			{
				Invoker?.Execute(Target, Argument, Extra);
			}
		}
	}
}

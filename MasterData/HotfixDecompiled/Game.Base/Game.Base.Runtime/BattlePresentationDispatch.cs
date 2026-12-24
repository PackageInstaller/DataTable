namespace Game.Base.Runtime
{
	public static class BattlePresentationDispatch
	{
		private const int DroppedReportInterval = 128;

		private static int droppedWithoutHost;

		public static void Dispatch(Action action, bool reliable = true)
		{
			if (action == null)
			{
				return;
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (ThreadBoundary.ShouldDeferPresentation())
					{
						num = 4;
						break;
					}
					goto IL_0086;
				case 4:
					if (ThreadBoundary.TryEnqueuePresentationEvent((Action)(action), ((reliable ? ((byte)1) : ((byte)0))) != 0))
					{
						return;
					}
					goto IL_0086;
				default:
					num = ((!ThreadBoundary.IsWorkerThread()) ? 0 : 1);
					break;
				case 3:
					BattlePresentationDispatch.ReportDropped(((reliable ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					if (!ThreadBoundary.TryEnqueuePresentationEvent((Action)(action), ((reliable ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					{
						BattlePresentationDispatch.RunAsPresentation((Action)(action));
						return;
					}
					IL_0086:
					num = 5;
					break;
				}
			}
		}

		public unsafe static void DispatchCommand(in PresentationCommand command, bool reliable = false)
		{
			int num = 4;
			IPresentationCommandDiscard presentationCommandDiscard = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					BattlePresentationDispatch.ReportDropped(((reliable ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 7:
					num = 9;
					break;
				case 5:
					if (ThreadBoundary.ShouldDeferPresentation())
					{
						num = 6;
						break;
					}
					goto IL_0062;
				case 8:
				{
					IPresentationCommandDiscard obj = command.Invoker as IPresentationCommandDiscard;
					if (obj == null)
					{
						presentationCommandDiscard = obj;
						num = 7;
					}
					else
					{
						presentationCommandDiscard = obj;
						num = 0;
					}
					break;
				}
				case 1:
				{
					PresentationCommand presentationCommand = command;
					if (((PresentationCommand*)((nint)(&presentationCommand)))->CanExecute)
					{
						num = 5;
						break;
					}
					return;
				}
				case 0:
					((IPresentationCommandDiscard)(presentationCommandDiscard)).Discard((command.Argument));
					goto case 7;
				default:
					num = (ThreadBoundary.IsWorkerThread() ? 3 : 1);
					break;
				case 3:
					if (!ThreadBoundary.TryEnqueuePresentationCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)), ((reliable ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 8;
						break;
					}
					return;
				case 6:
					if (ThreadBoundary.TryEnqueuePresentationCommand(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)), ((reliable ? ((byte)1) : ((byte)0))) != 0))
					{
						return;
					}
					goto IL_0062;
				case 2:
					{
						BattlePresentationDispatch.RunAsPresentation(in *(PresentationCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
						return;
					}
					IL_0062:
					num = 2;
					break;
				}
			}
		}

		public static void DispatchOnMain(Action action, bool reliable = false)
		{
			if (action == null)
			{
				return;
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (ThreadBoundary.IsMainThread ? 1 : 0);
					break;
				case 1:
					action();
					return;
				case 0:
					ThreadBoundary.TryEnqueuePresentationEvent((Action)(action), ((reliable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public static void RunUnlessLogicWorker(Action action)
		{
			if (action == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (ThreadBoundary.IsWorkerThread())
					{
						return;
					}
					break;
				case 1:
					BattlePresentationDispatch.RunAsPresentation((Action)(action));
					return;
				}
				num = 1;
			}
		}

		private static void RunAsPresentation(Action action)
		{
			int num = 2;
			ILogicThreadWait logicThreadWait = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action();
					return;
				default:
					logicThreadWait = LogicThreadWait.Current;
					num = ((logicThreadWait == null) ? 1 : 0);
					break;
				case 0:
					LogicThreadWait.Current = (ILogicThreadWait)(null);
					try
					{
						switch (0)
						{
						}
						action();
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							LogicThreadWait.Current = (ILogicThreadWait)(logicThreadWait);
							break;
						}
					}
				}
			}
		}

		private unsafe static void RunAsPresentation(in PresentationCommand command)
		{
			int num = 0;
			ILogicThreadWait logicThreadWait = default;
			while (true)
			{
				PresentationCommand presentationCommand;
				switch (num)
				{
				case 1:
					presentationCommand = command;
					((PresentationCommand*)((nint)(&presentationCommand)))->Execute();
					return;
				default:
					logicThreadWait = LogicThreadWait.Current;
					num = ((logicThreadWait != null) ? 2 : 1);
					break;
				case 2:
					LogicThreadWait.Current = (ILogicThreadWait)(null);
					try
					{
						switch (0)
						{
						}
						presentationCommand = command;
						((PresentationCommand*)((nint)(&presentationCommand)))->Execute();
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							LogicThreadWait.Current = (ILogicThreadWait)(logicThreadWait);
							break;
						}
					}
				}
			}
		}

		internal static void ReportDropped(bool reliable)
		{
			if (!reliable)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)("Battle presentation dropped on logic worker without host. droppedTotal=" + num2));
					return;
				}
				num2 = Interlocked.Increment(ref droppedWithoutHost);
				if (num2 % (128) == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}

namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public abstract class ASimpleTaskHandler : AHandler
	{
		private sealed class SimpleExecuteInvoker : IPresentationCommandInvoker, IPresentationCommandPayload, IPresentationCommandDiscard
		{
			public Type PayloadType(object argument)
			{
				int num = 2;
				PresentationTaskInput presentationTaskInput = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return argument.GetType();
					case 0:
						return presentationTaskInput.Task.GetType();
					}
					presentationTaskInput = argument as PresentationTaskInput;
					if (presentationTaskInput != null)
					{
						num = 0;
						continue;
					}
					if (argument == null)
					{
						return null;
					}
					num = 1;
				}
			}

			public void Discard(object argument)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0023;
				IL_0023:
				num = 1;
				goto IL_0008;
				IL_0008:
				PresentationTaskInput presentationTaskInput = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						PresentationTaskInput obj = argument as PresentationTaskInput;
						if (obj == null)
						{
							presentationTaskInput = obj;
							num = 0;
						}
						else
						{
							presentationTaskInput = obj;
							num = 3;
						}
						continue;
					}
					case 3:
						((PresentationTaskInput)(presentationTaskInput)).Release();
						return;
					}
					break;
				}
				TraceRt.E0((22640836));
				goto IL_0023;
			}

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				int num = 2;
				object obj3 = default;
				object obj = default;
				PresentationTaskInput presentationTaskInput = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 3:
						obj2 = obj3;
						if (obj2 == null)
						{
							obj = obj2;
							num = 0;
							break;
						}
						goto IL_0068;
					default:
						presentationTaskInput = argument as PresentationTaskInput;
						obj3 = presentationTaskInput?.Task;
						num = 3;
						break;
					case 0:
						obj2 = (SimpleTask)argument;
						goto IL_0068;
					case 1:
						{
							SimpleTask simpleTask = (SimpleTask)obj;
							ASimpleTaskHandler aSimpleTaskHandler = (ASimpleTaskHandler)target;
							ViewAgentReplay.Scope scope = ViewAgentReplay.Begin((((Task)(simpleTask)).agent), ((int)extra));
							try
							{
								switch (0)
								{
								}
								PresentationTaskInput currentInput = ASimpleTaskHandler.currentInput;
								ASimpleTaskHandler.currentInput = presentationTaskInput;
								try
								{
									switch (0)
									{
									}
									((ASimpleTaskHandler)(aSimpleTaskHandler)).ReplayExecute((SimpleTask)(simpleTask));
									return;
								}
								finally
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											((PresentationTaskInput)(presentationTaskInput)).Release();
											break;
										default:
											ASimpleTaskHandler.currentInput = currentInput;
											if (presentationTaskInput != null)
											{
												num = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)scope/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_0068:
						obj = obj2;
						num = 1;
						break;
					}
				}
			}
		}

		[ThreadStatic]
		private static PresentationTaskInput currentInput;

		internal static readonly IPresentationCommandInvoker ExecuteInvoker = new SimpleExecuteInvoker();

		public virtual bool AllowOnWorker => (byte)(1) != 0;

		public static bool IsExecuteCommand(in PresentationCommand command)
		{
			return command.Invoker == ExecuteInvoker;
		}

		[LogTrackIgnore]
		internal unsafe static void QueuePresentation(SimpleTask task, int ownerViewId, ASimpleTaskHandler handler = null)
		{
			int num = 1;
			object obj = default;
			ASimpleTaskHandler aSimpleTaskHandler = default;
			IPresentationCommandInvoker presentationCommandInvoker = default;
			while (true)
			{
				PresentationTaskInput presentationTaskInput;
				switch (num)
				{
				default:
					if (task is PresentationTaskReference)
					{
						return;
					}
					break;
				case 0:
					{
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
						try
						{
							if (handler == null)
							{
								num = 1;
								goto IL_0058;
							}
							goto IL_0088;
							IL_0088:
							num = 0;
							goto IL_0058;
							IL_0058:
							switch (num)
							{
							default:
								if (!HandlerHelper.TryGetHandler<ASimpleTaskHandler>((Type)(task.GetType()), out *(ASimpleTaskHandler*)((UIntPtr)(&handler))))
								{
									return;
								}
								break;
							case 0:
								presentationTaskInput = ((ASimpleTaskHandler)(handler)).CaptureInput((SimpleTask)(task));
								goto end_IL_0050;
							}
							goto IL_0088;
							end_IL_0050:;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						if (presentationTaskInput != null)
						{
							num = 2;
							goto IL_00d7;
						}
						goto IL_010a;
					}
					IL_00d7:
					while (true)
					{
						IPresentationCommandInvoker presentationCommandInvoker2;
						ASimpleTaskHandler aSimpleTaskHandler2;
						object obj2;
						switch (num)
						{
						case 0:
							presentationCommandInvoker2 = ExecuteInvoker;
							aSimpleTaskHandler2 = handler;
							obj2 = presentationTaskInput;
							if (obj2 == null)
							{
								obj = obj2;
								aSimpleTaskHandler = aSimpleTaskHandler2;
								presentationCommandInvoker = presentationCommandInvoker2;
								num = 1;
								continue;
							}
							goto IL_0169;
						case 1:
							presentationCommandInvoker2 = presentationCommandInvoker;
							aSimpleTaskHandler2 = aSimpleTaskHandler;
							obj2 = task;
							goto IL_0169;
						case 3:
							{
								PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(presentationCommandInvoker), (aSimpleTaskHandler), (obj), (ownerViewId));
								BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								return;
							}
							IL_0169:
							obj = obj2;
							aSimpleTaskHandler = aSimpleTaskHandler2;
							presentationCommandInvoker = presentationCommandInvoker2;
							num = 3;
							continue;
						}
						break;
					}
					presentationTaskInput.Task = task;
					goto IL_010a;
					IL_010a:
					num = 0;
					goto IL_00d7;
				}
				num = 0;
			}
		}

		public static SimpleTask ExecuteTaskOf(in PresentationCommand command)
		{
			int num = 2;
			PresentationTaskInput presentationTaskInput = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return command.Argument as SimpleTask;
				case 1:
					return presentationTaskInput.Task;
				}
				presentationTaskInput = command.Argument as PresentationTaskInput;
				num = ((presentationTaskInput != null) ? 1 : 0);
			}
		}

		public static T ExecuteInputOf<T>(in PresentationCommand command) where T : struct
		{
			return ((PresentationTaskInput.Stored<T>)command.Argument).Value;
		}

		protected static bool TryGetPresentationInput<T>(out Scene scene, out T value) where T : struct
		{
			if (currentInput is PresentationTaskInput.Stored<T> stored)
			{
				scene = (Scene)(stored.Scene);
				value = stored.Value;
				return scene != null;
			}
			scene = null;
			value = default;
			return (byte)(0) != 0;
		}

		public abstract void OnExecute(SimpleTask task);

		public virtual void OnExecuteInEditor(SimpleTask task)
		{
		}

		internal abstract void ReplayExecute(SimpleTask task);

		internal abstract PresentationTaskInput CaptureInput(SimpleTask task);
	}
}

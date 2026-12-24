namespace VGame.Battle.Function
{
	internal sealed class BattleWorkerBridge : IBattleWorkerBridge
	{
		public static readonly BattleWorkerBridge Instance = new BattleWorkerBridge();

		public void AttachWorld(BattleExecutionContext context, Scene battleScene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					BattleWorldChannel.ClearPreviewChannel((Scene)(battleScene));
					((BattleExecutionContext)(context)).AttachWorld((IBattleWorldOutput)(new BattleWorldChannel(context, battleScene)));
					bool deferMainPresentation = BattleEntryRequest.Current.DeferMainPresentation;
					((BattleExecutionContext)(context)).SetDeferMainPresentation(((deferMainPresentation ? ((byte)1) : ((byte)0))) != 0);
					ThreadBoundary.DeferMainPresentationEnabled = ((deferMainPresentation ? ((byte)1) : ((byte)0))) != 0;
					if (deferMainPresentation)
					{
						break;
					}
					return;
				}
				case 1:
					BattleWorkerBoundary.Of((BattleExecutionContext)(context));
					return;
				}
				num = 1;
			}
		}

		public bool DrainPresentation(BattleExecutionContext context, int maxCommands)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BattleWorldChannel)(battleWorldChannel)).Deliver((maxCommands), (((byte)(0))) != 0, (((byte)(0))) != 0);
				case 2:
					return (byte)(0) != 0;
				}
				battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
				num = ((battleWorldChannel == null) ? 2 : 0);
			}
		}

		public void ReleaseContext(BattleExecutionContext context)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					return;
				case 0:
				{
					BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
					if (battleWorldChannel2 == null)
					{
						battleWorldChannel = battleWorldChannel2;
						num = 4;
					}
					else
					{
						battleWorldChannel = battleWorldChannel2;
						num = 2;
					}
					break;
				}
				case 2:
					((BattleWorldChannel)(battleWorldChannel)).Flush();
					return;
				}
			}
		}

		public bool InCatchUpWindow(BattleExecutionContext context)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((BattleWorldChannel)(battleWorldChannel)).InCatchUpWindow;
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 0;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 2;
				}
			}
		}

		public bool TicksOnWorkerThread(BattleExecutionContext context)
		{
			int num;
			if (context != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_006d;
			IL_006d:
			num = 2;
			goto IL_000b;
			IL_000b:
			BattleWorkerBoundary battleWorkerBoundary = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (((BattleWorkerBoundary)(battleWorkerBoundary)).InlineHosted ? 1 : 0) == 0;
				case 4:
					battleWorkerBoundary = BattleWorkerBoundary.Find((BattleExecutionContext)(context));
					num = ((battleWorkerBoundary != null) ? 3 : 1);
					continue;
				case 1:
					return (byte)(1) != 0;
				}
				if (((BattleExecutionContext)(context)).WorkerThreadActive)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_006d;
		}

		public unsafe bool PostInput(BattleExecutionContext context, in BattleDirectInput input)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (BattleWorkerBridge.ShouldQueue((BattleExecutionContext)(context)) ? 2 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((BattleWorkerBoundary)(BattleWorkerBoundary.Of((BattleExecutionContext)(context)))).EnqueueDirectInput(in *(BattleDirectInput*)((UIntPtr)Unsafe.AsPointer(ref input)));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public unsafe bool PostExternalLogic(BattleExecutionContext context, in BattleExternalLogic request)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!BattleWorkerBridge.ShouldQueue((BattleExecutionContext)(context))) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					((BattleWorkerBoundary)(BattleWorkerBoundary.Of((BattleExecutionContext)(context)))).EnqueueExternalLogic(in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		internal unsafe bool RunDirectLogic(BattleExecutionContext context, string operation, System.Action action, bool commitOnExit = false)
		{
			int num;
			if (action != null)
			{
				if (context == null)
				{
					goto IL_0062;
				}
				num = 5;
			}
			else
			{
				num = 2;
			}
			goto IL_000b;
			IL_0136:
			switch (num)
			{
			default:
				return (byte)(1) != 0;
			case 1:
				action();
				return (byte)(1) != 0;
			}
			IL_014e:
			num = 1;
			goto IL_0136;
			IL_0062:
			if (context != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_014e;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					break;
				case 5:
					goto IL_0072;
				case 4:
					return (byte)(0) != 0;
				case 0:
					goto IL_0092;
				default:
					return (byte)(0) != 0;
				case 3:
					goto end_IL_000b;
				}
				if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
				{
					num = 3;
					continue;
				}
				goto IL_014e;
				IL_0092:
				if (((BattleExecutionContext)(context)).State == (BattleExecutionContextState)2)
				{
					num = 1;
					continue;
				}
				goto IL_014e;
				IL_0072:
				if (BattleWorkerBridge.ShouldQueue((BattleExecutionContext)(context)))
				{
					num = 4;
					continue;
				}
				goto IL_0062;
				continue;
				end_IL_000b:
				break;
			}
			BattleExecutionContext.ExecutionScope executionScope = default;
			if (((BattleExecutionContext)(context)).TryEnterLogicScope((string)(operation), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0))
			{
				BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
				try
				{
					switch (0)
					{
					default:
						action();
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 0;
				goto IL_0136;
			}
			goto IL_014e;
		}

		public unsafe bool PostDebugAction(BattleExecutionContext context, System.Action action, bool commitOnExit = false)
		{
			int num = ((action != null) ? 2 : 4);
			BattleExecutionContext.ExecutionScope executionScope = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (!BattleWorkerBridge.ShouldQueue((BattleExecutionContext)(context)))
					{
						if (context != null)
						{
							num = 3;
							continue;
						}
						goto IL_0156;
					}
					num = 1;
					break;
				case 1:
					if (((BattleExecutionContext)(context)).TryEnterLogicScope((string)("BattleDebug.Post"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0))
					{
						BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
						try
						{
							switch (0)
							{
							default:
								action();
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0146;
					}
					goto IL_0156;
				case 3:
					if (((BattleExecutionContext)(context)).State == (BattleExecutionContextState)2)
					{
						num = 0;
						continue;
					}
					goto IL_0156;
				case 0:
					{
						if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
						{
							num = 1;
							continue;
						}
						goto IL_0156;
					}
					IL_0146:
					num = 0;
					break;
					IL_0156:
					action();
					goto IL_0146;
				}
				break;
			}
			switch (num)
			{
			default:
				return (byte)(1) != 0;
			case 1:
				((BattleWorkerBoundary)(BattleWorkerBoundary.Of((BattleExecutionContext)(context)))).EnqueueDebugAction((System.Action)(action), ((commitOnExit ? ((byte)1) : ((byte)0))) != 0);
				return (byte)(1) != 0;
			}
		}

		private static bool ShouldQueue(BattleExecutionContext context)
		{
			int num;
			if (context != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00c9;
			IL_00c9:
			num = 5;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((!BattleThreadHost.IsLogicBorrowedByCurrentThread) ? 3 : 1);
					continue;
				case 0:
					if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						num = 4;
						continue;
					}
					break;
				default:
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					return (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 5:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_00c9;
		}

		public unsafe bool RunExclusiveLogic(BattleExecutionContext context, string operation, System.Action action, bool readOnly = false)
		{
			int num = 3;
			BattleExecutionContext.ExecutionScope executionScope = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope)
					{
						num = 1;
						continue;
					}
					goto IL_0270;
				case 1:
					if (((BattleExecutionContext)(context)).TryEnterLogicScope((string)(operation), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope)), ((flag ? ((byte)1) : ((byte)0))) != 0))
					{
						BattleExecutionContext.ExecutionScope executionScope2 = executionScope;
						try
						{
							switch (0)
							{
							default:
								action();
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 9;
						break;
					}
					goto IL_0270;
				default:
					flag = (readOnly ? 1 : 0) == 0;
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsLogicThread)
					{
						num = 2;
						continue;
					}
					num = 4;
					break;
				case 2:
					{
						if (((BattleExecutionContext)(context)).State == (BattleExecutionContextState)2)
						{
							num = 0;
							continue;
						}
						goto IL_0270;
					}
					IL_0270:
					num = 5;
					break;
				}
				break;
			}
			BattleWorkerBoundary battleWorkerBoundary = default;
			BattleExecutionContext.ExecutionScope executionScope3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleWorkerBoundary)(battleWorkerBoundary)).InlineHosted)
					{
						num = 8;
						continue;
					}
					goto IL_015e;
				case 2:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread && battleWorkerBoundary != null)
					{
						num = 1;
						continue;
					}
					goto IL_015e;
				case 0:
					((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).BindLogicThread();
					if (((BattleExecutionContext)(context)).TryEnterLogicScope((string)(operation), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope3)), ((flag ? ((byte)1) : ((byte)0))) != 0))
					{
						BattleExecutionContext.ExecutionScope executionScope2 = executionScope3;
						try
						{
							switch (0)
							{
							default:
								action();
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					else
					{
						action();
					}
					num = 0;
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					((BattleWorkerBoundary)(battleWorkerBoundary)).RunInlineTurn((string)(operation), (System.Action)(action), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return (byte)(1) != 0;
				case 3:
					num = ((!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread) ? 7 : 0);
					continue;
				case 4:
					battleWorkerBoundary = BattleWorkerBoundary.Find((BattleExecutionContext)(context));
					if (((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 2;
						continue;
					}
					goto IL_015e;
				case 6:
					if (!((BattleExecutionContext)(context)).WorkerThreadActive)
					{
						num = 3;
						continue;
					}
					num = 1;
					break;
				case 5:
					action();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					{
						return (byte)(1) != 0;
					}
					IL_015e:
					num = 6;
					continue;
				}
				break;
			}
			IBattleLogService battleLogService2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					break;
				case 4:
					((IBattleLogService)(battleLogService2)).Error((string)(ZString.Concat((string)("RunExclusiveLogic is editor-only, rejected: "), (string)(operation))));
					goto case 3;
				case 1:
				{
					IBattleLogService battleLogService = ((BattleExecutionContext)(context)).Log;
					if (battleLogService == null)
					{
						battleLogService2 = battleLogService;
						num = 3;
					}
					else
					{
						battleLogService2 = battleLogService;
						num = 4;
					}
					break;
				}
				default:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		unsafe bool IBattleWorkerBridge.PostInput(BattleExecutionContext context, in BattleDirectInput input)
		{
			return ((BattleWorkerBridge)(this)).PostInput((BattleExecutionContext)(context), in *(BattleDirectInput*)((UIntPtr)Unsafe.AsPointer(ref input)));
		}

		unsafe bool IBattleWorkerBridge.PostExternalLogic(BattleExecutionContext context, in BattleExternalLogic request)
		{
			return ((BattleWorkerBridge)(this)).PostExternalLogic((BattleExecutionContext)(context), in *(BattleExternalLogic*)((UIntPtr)Unsafe.AsPointer(ref request)));
		}
	}
}

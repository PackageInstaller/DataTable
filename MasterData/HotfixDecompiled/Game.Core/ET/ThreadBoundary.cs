namespace ET
{
	public static class ThreadBoundary
	{
		[ThreadStatic]
		private static IThreadBoundary current;

		[ThreadStatic]
		private static bool hostWorkerThreadCached;

		private static int mainThreadId;

		private static volatile bool deferMainPresentationEnabled;

		public static IThreadBoundary Current
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(509))
				{
					return WrappersManagerImpl.GetPatch(509).__Gen_Wrap_196();
				}
				return current;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(510))
				{
					WrappersManagerImpl.GetPatch(510).__Gen_Wrap_4(value);
				}
				else
				{
					current = value;
				}
			}
		}

		public static int CapturedMainThreadId
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(511))
				{
					return WrappersManagerImpl.GetPatch(511).__Gen_Wrap_143();
				}
				return Volatile.Read(ref mainThreadId);
			}
		}

		public static bool IsWorkerActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(512))
				{
					return WrappersManagerImpl.GetPatch(512).__Gen_Wrap_32();
				}
				return current?.IsWorkerThreadActive ?? false;
			}
		}

		public static bool IsMainThread
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(513))
				{
					return WrappersManagerImpl.GetPatch(513).__Gen_Wrap_32();
				}
				int num = Volatile.Read(ref mainThreadId);
				int managedThreadId = Thread.CurrentThread.ManagedThreadId;
				if (num != 0)
				{
					return managedThreadId == num;
				}
				return managedThreadId == 1;
			}
		}

		public static bool DeferMainPresentationEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(519))
				{
					return WrappersManagerImpl.GetPatch(519).__Gen_Wrap_32();
				}
				return deferMainPresentationEnabled;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(520))
				{
					WrappersManagerImpl.GetPatch(520).__Gen_Wrap_35(value);
				}
				else
				{
					deferMainPresentationEnabled = value;
				}
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void CaptureMainThread()
		{
			if (WrappersManagerImpl.IsPatched(514))
			{
				WrappersManagerImpl.GetPatch(514).__Gen_Wrap_28();
			}
			else
			{
				Volatile.Write(ref mainThreadId, Thread.CurrentThread.ManagedThreadId);
			}
		}

		public static void RegisterHostWorkerThread()
		{
			if (WrappersManagerImpl.IsPatched(515))
			{
				WrappersManagerImpl.GetPatch(515).__Gen_Wrap_28();
				return;
			}
			if (IsMainThread)
			{
				throw new InvalidOperationException("Main thread cannot be registered as a battle worker thread.");
			}
			hostWorkerThreadCached = true;
		}

		public static void UnregisterHostWorkerThread()
		{
			if (WrappersManagerImpl.IsPatched(516))
			{
				WrappersManagerImpl.GetPatch(516).__Gen_Wrap_28();
			}
			else
			{
				hostWorkerThreadCached = false;
			}
		}

		public static bool IsHostWorkerThread()
		{
			if (WrappersManagerImpl.IsPatched(517))
			{
				return WrappersManagerImpl.GetPatch(517).__Gen_Wrap_32();
			}
			return hostWorkerThreadCached;
		}

		public static bool IsWorkerThread()
		{
			if (WrappersManagerImpl.IsPatched(518))
			{
				return WrappersManagerImpl.GetPatch(518).__Gen_Wrap_32();
			}
			IThreadBoundary threadBoundary = current;
			if (threadBoundary != null && threadBoundary.IsWorkerThreadActive)
			{
				return true;
			}
			return IsHostWorkerThread();
		}

		public static bool ShouldDeferPresentation()
		{
			if (WrappersManagerImpl.IsPatched(521))
			{
				return WrappersManagerImpl.GetPatch(521).__Gen_Wrap_32();
			}
			if (!IsWorkerThread())
			{
				return current?.DefersPresentation ?? false;
			}
			return true;
		}

		public static bool TryEnqueuePresentationEvent(Action replay, bool reliable = false)
		{
			if (WrappersManagerImpl.IsPatched(522))
			{
				return WrappersManagerImpl.GetPatch(522).__Gen_Wrap_197(replay, reliable);
			}
			return current?.TryEnqueuePresentationEvent(replay, reliable) ?? false;
		}

		public static bool TryEnqueuePresentationCommand(in PresentationCommand command, bool reliable = false)
		{
			if (WrappersManagerImpl.IsPatched(523))
			{
				return WrappersManagerImpl.GetPatch(523).__Gen_Wrap_198(ref command, reliable);
			}
			return current?.TryEnqueuePresentationCommand(in command, reliable) ?? false;
		}

		public static bool TryPublishGlobal<T>(T battleEvent)
		{
			return current?.TryPublishGlobal(battleEvent) ?? false;
		}

		public static bool TryPublishGlobal(Type eventType, object battleEvent)
		{
			if (WrappersManagerImpl.IsPatched(524))
			{
				return WrappersManagerImpl.GetPatch(524).__Gen_Wrap_14(eventType, battleEvent);
			}
			return current?.TryPublishGlobal(eventType, battleEvent) ?? false;
		}
	}
}

public static class MECExtensionMethods2
{
	[CompilerGenerated]
	private sealed class <Append>d__13 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutine;

		public IEnumerator<float> nextCoroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Append>d__13(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				goto IL_0045;
			case 1:
				<>1__state = -1;
				goto IL_0045;
			case 2:
				{
					<>1__state = -1;
					break;
				}
				IL_0045:
				if (coroutine.MoveNext())
				{
					<>2__current = coroutine.Current;
					<>1__state = 1;
					return true;
				}
				if (nextCoroutine == null)
				{
					return false;
				}
				break;
			}
			if (nextCoroutine.MoveNext())
			{
				<>2__current = nextCoroutine.Current;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Append>d__14 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutine;

		public Action onDone;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Append>d__14(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			if (onDone != null)
			{
				onDone();
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <CancelWith>d__4 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutine;

		public GameObject gameObject;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <CancelWith>d__4(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (Timing.MainThread != Thread.CurrentThread || ((bool)gameObject && gameObject.activeInHierarchy && coroutine.MoveNext()))
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <CancelWith>d__5 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutine;

		public GameObject gameObject1;

		public GameObject gameObject2;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <CancelWith>d__5(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (Timing.MainThread != Thread.CurrentThread || ((bool)gameObject1 && gameObject1.activeInHierarchy && (bool)gameObject2 && gameObject2.activeInHierarchy && coroutine.MoveNext()))
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <CancelWith>d__7 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public Func<bool> condition;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <CancelWith>d__7(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				if (condition == null)
				{
					return false;
				}
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (Timing.MainThread != Thread.CurrentThread || (condition() && coroutine.MoveNext()))
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Delay>d__0 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public float timeToDelay;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Delay>d__0(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				<>2__current = Timing.WaitForSeconds(timeToDelay);
				<>1__state = 1;
				return true;
			case 1:
				<>1__state = -1;
				break;
			case 2:
				<>1__state = -1;
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Delay>d__1 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public Func<bool> condition;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Delay>d__1(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				goto IL_003f;
			case 1:
				<>1__state = -1;
				goto IL_003f;
			case 2:
				{
					<>1__state = -1;
					break;
				}
				IL_003f:
				if (!condition())
				{
					<>2__current = 0f;
					<>1__state = 1;
					return true;
				}
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <DelayFrames>d__3 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public int framesToDelay;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <DelayFrames>d__3(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				goto IL_003f;
			case 1:
				<>1__state = -1;
				goto IL_003f;
			case 2:
				{
					<>1__state = -1;
					break;
				}
				IL_003f:
				if (framesToDelay-- > 0)
				{
					<>2__current = 0f;
					<>1__state = 1;
					return true;
				}
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Hijack>d__19 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public Func<float, float> newReturn;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Hijack>d__19(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				if (newReturn == null)
				{
					return false;
				}
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = newReturn(coroutine.Current);
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <KillWith>d__12 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutine;

		public CoroutineHandle otherCoroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <KillWith>d__12(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (otherCoroutine.IsRunning && coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <PauseWith>d__11 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public Func<bool> condition;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <PauseWith>d__11(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				if (condition == null)
				{
					return false;
				}
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (Timing.MainThread != Thread.CurrentThread || (condition() && coroutine.MoveNext()))
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <PauseWith>d__8 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public GameObject gameObject;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <PauseWith>d__8(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			case 2:
				<>1__state = -1;
				break;
			}
			if (Timing.MainThread == Thread.CurrentThread && (bool)gameObject)
			{
				if (gameObject.activeInHierarchy)
				{
					if (coroutine.MoveNext())
					{
						<>2__current = coroutine.Current;
						<>1__state = 1;
						return true;
					}
					return false;
				}
				<>2__current = float.NegativeInfinity;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <PauseWith>d__9 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public GameObject gameObject1;

		public GameObject gameObject2;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <PauseWith>d__9(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			case 2:
				<>1__state = -1;
				break;
			}
			if (Timing.MainThread == Thread.CurrentThread && (bool)gameObject1 && (bool)gameObject2)
			{
				if (gameObject1.activeInHierarchy && gameObject2.activeInHierarchy)
				{
					if (coroutine.MoveNext())
					{
						<>2__current = coroutine.Current;
						<>1__state = 1;
						return true;
					}
					return false;
				}
				<>2__current = float.NegativeInfinity;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Prepend>d__15 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> lastCoroutine;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Prepend>d__15(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				if (lastCoroutine == null)
				{
					break;
				}
				goto IL_004d;
			case 1:
				<>1__state = -1;
				goto IL_004d;
			case 2:
				{
					<>1__state = -1;
					break;
				}
				IL_004d:
				if (lastCoroutine.MoveNext())
				{
					<>2__current = lastCoroutine.Current;
					<>1__state = 1;
					return true;
				}
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Prepend>d__16 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public Action onStart;

		public IEnumerator<float> coroutine;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Prepend>d__16(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				if (onStart != null)
				{
					onStart();
				}
				break;
			case 1:
				<>1__state = -1;
				break;
			}
			if (coroutine.MoveNext())
			{
				<>2__current = coroutine.Current;
				<>1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <RerouteExceptions>d__20 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutine;

		public Action<Exception> exceptionHandler;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <RerouteExceptions>d__20(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = <>1__state;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				<>1__state = -1;
			}
			else
			{
				<>1__state = -1;
			}
			try
			{
				if (!coroutine.MoveNext())
				{
					return false;
				}
			}
			catch (Exception obj)
			{
				if (exceptionHandler != null)
				{
					exceptionHandler(obj);
				}
				return false;
			}
			<>2__current = coroutine.Current;
			<>1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class <Superimpose>d__18 : IEnumerator<float>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private float <>2__current;

		public IEnumerator<float> coroutineA;

		public Timing instance;

		public IEnumerator<float> coroutineB;

		float IEnumerator<float>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Superimpose>d__18(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				break;
			case 1:
				<>1__state = -1;
				break;
			case 2:
				<>1__state = -1;
				break;
			case 3:
				<>1__state = -1;
				break;
			case 4:
				<>1__state = -1;
				break;
			}
			while (coroutineA != null || coroutineB != null)
			{
				if (coroutineA != null && !(instance.localTime < coroutineA.Current) && !coroutineA.MoveNext())
				{
					coroutineA = null;
				}
				if (coroutineB != null && !(instance.localTime < coroutineB.Current) && !coroutineB.MoveNext())
				{
					coroutineB = null;
				}
				if ((coroutineA != null && float.IsNaN(coroutineA.Current)) || (coroutineB != null && float.IsNaN(coroutineB.Current)))
				{
					<>2__current = float.NaN;
					<>1__state = 1;
					return true;
				}
				if (coroutineA != null && coroutineB != null)
				{
					<>2__current = ((coroutineA.Current < coroutineB.Current) ? coroutineA.Current : coroutineB.Current);
					<>1__state = 2;
					return true;
				}
				if (coroutineA == null && coroutineB != null)
				{
					<>2__current = coroutineB.Current;
					<>1__state = 3;
					return true;
				}
				if (coroutineA != null)
				{
					<>2__current = coroutineA.Current;
					<>1__state = 4;
					return true;
				}
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[IteratorStateMachine(typeof(<Delay>d__0))]
	[IDTag(0)]
	public static IEnumerator<float> Delay(this IEnumerator<float> coroutine, float timeToDelay)
	{
		if (WrappersManagerImpl.IsPatched(70))
		{
			return WrappersManagerImpl.GetPatch(70).__Gen_Wrap_28(coroutine, timeToDelay);
		}
		return new <Delay>d__0(0)
		{
			coroutine = coroutine,
			timeToDelay = timeToDelay
		};
	}

	[IteratorStateMachine(typeof(<Delay>d__1))]
	[IDTag(1)]
	public static IEnumerator<float> Delay(this IEnumerator<float> coroutine, Func<bool> condition)
	{
		if (WrappersManagerImpl.IsPatched(81))
		{
			return WrappersManagerImpl.GetPatch(81).__Gen_Wrap_29(coroutine, condition);
		}
		return new <Delay>d__1(0)
		{
			coroutine = coroutine,
			condition = condition
		};
	}

	public static IEnumerator<float> Delay<T>(this IEnumerator<float> coroutine, T data, Func<T, bool> condition)
	{
		while (!condition(data))
		{
			yield return 0f;
		}
		while (coroutine.MoveNext())
		{
			yield return coroutine.Current;
		}
	}

	[IteratorStateMachine(typeof(<DelayFrames>d__3))]
	public static IEnumerator<float> DelayFrames(this IEnumerator<float> coroutine, int framesToDelay)
	{
		if (WrappersManagerImpl.IsPatched(88))
		{
			return WrappersManagerImpl.GetPatch(88).__Gen_Wrap_30(coroutine, framesToDelay);
		}
		return new <DelayFrames>d__3(0)
		{
			coroutine = coroutine,
			framesToDelay = framesToDelay
		};
	}

	[IteratorStateMachine(typeof(<CancelWith>d__4))]
	[IDTag(0)]
	public static IEnumerator<float> CancelWith(this IEnumerator<float> coroutine, GameObject gameObject)
	{
		if (WrappersManagerImpl.IsPatched(95))
		{
			return WrappersManagerImpl.GetPatch(95).__Gen_Wrap_29(coroutine, gameObject);
		}
		return new <CancelWith>d__4(0)
		{
			coroutine = coroutine,
			gameObject = gameObject
		};
	}

	[IteratorStateMachine(typeof(<CancelWith>d__5))]
	[IDTag(1)]
	public static IEnumerator<float> CancelWith(this IEnumerator<float> coroutine, GameObject gameObject1, GameObject gameObject2)
	{
		if (WrappersManagerImpl.IsPatched(103))
		{
			return WrappersManagerImpl.GetPatch(103).__Gen_Wrap_31(coroutine, gameObject1, gameObject2);
		}
		return new <CancelWith>d__5(0)
		{
			coroutine = coroutine,
			gameObject1 = gameObject1,
			gameObject2 = gameObject2
		};
	}

	public static IEnumerator<float> CancelWith<T>(this IEnumerator<float> coroutine, T script) where T : MonoBehaviour
	{
		GameObject myGO = script.gameObject;
		while (Timing.MainThread != Thread.CurrentThread || ((bool)myGO && myGO.activeInHierarchy && script != null && coroutine.MoveNext()))
		{
			yield return coroutine.Current;
		}
	}

	[IteratorStateMachine(typeof(<CancelWith>d__7))]
	[IDTag(2)]
	public static IEnumerator<float> CancelWith(this IEnumerator<float> coroutine, Func<bool> condition)
	{
		if (WrappersManagerImpl.IsPatched(110))
		{
			return WrappersManagerImpl.GetPatch(110).__Gen_Wrap_29(coroutine, condition);
		}
		return new <CancelWith>d__7(0)
		{
			coroutine = coroutine,
			condition = condition
		};
	}

	[IDTag(0)]
	[IteratorStateMachine(typeof(<PauseWith>d__8))]
	public static IEnumerator<float> PauseWith(this IEnumerator<float> coroutine, GameObject gameObject)
	{
		if (WrappersManagerImpl.IsPatched(117))
		{
			return WrappersManagerImpl.GetPatch(117).__Gen_Wrap_29(coroutine, gameObject);
		}
		return new <PauseWith>d__8(0)
		{
			coroutine = coroutine,
			gameObject = gameObject
		};
	}

	[IDTag(1)]
	[IteratorStateMachine(typeof(<PauseWith>d__9))]
	public static IEnumerator<float> PauseWith(this IEnumerator<float> coroutine, GameObject gameObject1, GameObject gameObject2)
	{
		if (WrappersManagerImpl.IsPatched(124))
		{
			return WrappersManagerImpl.GetPatch(124).__Gen_Wrap_31(coroutine, gameObject1, gameObject2);
		}
		return new <PauseWith>d__9(0)
		{
			coroutine = coroutine,
			gameObject1 = gameObject1,
			gameObject2 = gameObject2
		};
	}

	public static IEnumerator<float> PauseWith<T>(this IEnumerator<float> coroutine, T script) where T : MonoBehaviour
	{
		GameObject myGO = script.gameObject;
		while (Timing.MainThread == Thread.CurrentThread && (bool)myGO && myGO.GetComponent<T>() != null)
		{
			if (myGO.activeInHierarchy && script.enabled)
			{
				if (!coroutine.MoveNext())
				{
					break;
				}
				yield return coroutine.Current;
			}
			else
			{
				yield return float.NegativeInfinity;
			}
		}
	}

	[IDTag(2)]
	[IteratorStateMachine(typeof(<PauseWith>d__11))]
	public static IEnumerator<float> PauseWith(this IEnumerator<float> coroutine, Func<bool> condition)
	{
		if (WrappersManagerImpl.IsPatched(131))
		{
			return WrappersManagerImpl.GetPatch(131).__Gen_Wrap_29(coroutine, condition);
		}
		return new <PauseWith>d__11(0)
		{
			coroutine = coroutine,
			condition = condition
		};
	}

	[IteratorStateMachine(typeof(<KillWith>d__12))]
	public static IEnumerator<float> KillWith(this IEnumerator<float> coroutine, CoroutineHandle otherCoroutine)
	{
		if (WrappersManagerImpl.IsPatched(138))
		{
			return WrappersManagerImpl.GetPatch(138).__Gen_Wrap_37(coroutine, otherCoroutine);
		}
		return new <KillWith>d__12(0)
		{
			coroutine = coroutine,
			otherCoroutine = otherCoroutine
		};
	}

	[IDTag(0)]
	[IteratorStateMachine(typeof(<Append>d__13))]
	public static IEnumerator<float> Append(this IEnumerator<float> coroutine, IEnumerator<float> nextCoroutine)
	{
		if (WrappersManagerImpl.IsPatched(150))
		{
			return WrappersManagerImpl.GetPatch(150).__Gen_Wrap_29(coroutine, nextCoroutine);
		}
		return new <Append>d__13(0)
		{
			coroutine = coroutine,
			nextCoroutine = nextCoroutine
		};
	}

	[IteratorStateMachine(typeof(<Append>d__14))]
	[IDTag(1)]
	public static IEnumerator<float> Append(this IEnumerator<float> coroutine, Action onDone)
	{
		if (WrappersManagerImpl.IsPatched(157))
		{
			return WrappersManagerImpl.GetPatch(157).__Gen_Wrap_29(coroutine, onDone);
		}
		return new <Append>d__14(0)
		{
			coroutine = coroutine,
			onDone = onDone
		};
	}

	[IteratorStateMachine(typeof(<Prepend>d__15))]
	[IDTag(0)]
	public static IEnumerator<float> Prepend(this IEnumerator<float> coroutine, IEnumerator<float> lastCoroutine)
	{
		if (WrappersManagerImpl.IsPatched(164))
		{
			return WrappersManagerImpl.GetPatch(164).__Gen_Wrap_29(coroutine, lastCoroutine);
		}
		return new <Prepend>d__15(0)
		{
			coroutine = coroutine,
			lastCoroutine = lastCoroutine
		};
	}

	[IteratorStateMachine(typeof(<Prepend>d__16))]
	[IDTag(1)]
	public static IEnumerator<float> Prepend(this IEnumerator<float> coroutine, Action onStart)
	{
		if (WrappersManagerImpl.IsPatched(171))
		{
			return WrappersManagerImpl.GetPatch(171).__Gen_Wrap_29(coroutine, onStart);
		}
		return new <Prepend>d__16(0)
		{
			coroutine = coroutine,
			onStart = onStart
		};
	}

	[IDTag(1)]
	public static IEnumerator<float> Superimpose(this IEnumerator<float> coroutineA, IEnumerator<float> coroutineB)
	{
		if (WrappersManagerImpl.IsPatched(178))
		{
			return WrappersManagerImpl.GetPatch(178).__Gen_Wrap_29(coroutineA, coroutineB);
		}
		return coroutineA.Superimpose(coroutineB, Timing.Instance);
	}

	[IteratorStateMachine(typeof(<Superimpose>d__18))]
	[IDTag(0)]
	public static IEnumerator<float> Superimpose(this IEnumerator<float> coroutineA, IEnumerator<float> coroutineB, Timing instance)
	{
		if (WrappersManagerImpl.IsPatched(179))
		{
			return WrappersManagerImpl.GetPatch(179).__Gen_Wrap_31(coroutineA, coroutineB, instance);
		}
		return new <Superimpose>d__18(0)
		{
			coroutineA = coroutineA,
			coroutineB = coroutineB,
			instance = instance
		};
	}

	[IteratorStateMachine(typeof(<Hijack>d__19))]
	public static IEnumerator<float> Hijack(this IEnumerator<float> coroutine, Func<float, float> newReturn)
	{
		if (WrappersManagerImpl.IsPatched(186))
		{
			return WrappersManagerImpl.GetPatch(186).__Gen_Wrap_29(coroutine, newReturn);
		}
		return new <Hijack>d__19(0)
		{
			coroutine = coroutine,
			newReturn = newReturn
		};
	}

	[IteratorStateMachine(typeof(<RerouteExceptions>d__20))]
	public static IEnumerator<float> RerouteExceptions(this IEnumerator<float> coroutine, Action<Exception> exceptionHandler)
	{
		if (WrappersManagerImpl.IsPatched(193))
		{
			return WrappersManagerImpl.GetPatch(193).__Gen_Wrap_29(coroutine, exceptionHandler);
		}
		return new <RerouteExceptions>d__20(0)
		{
			coroutine = coroutine,
			exceptionHandler = exceptionHandler
		};
	}
}

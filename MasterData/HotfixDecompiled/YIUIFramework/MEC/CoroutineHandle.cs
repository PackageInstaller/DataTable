namespace MEC
{
	public struct CoroutineHandle : IEquatable<CoroutineHandle>
	{
		[CompilerGenerated]
		private sealed class <_OnDestroy>d__32 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CoroutineHandle watched;

			public Action action;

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
			public <_OnDestroy>d__32(int <>1__state)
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
				if (watched.IsRunning)
				{
					<>2__current = float.NegativeInfinity;
					<>1__state = 1;
					return true;
				}
				action();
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
		private sealed class <_OnDestroy>d__33 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public CoroutineHandle watched;

			public IEnumerator<float> action;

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
			public <_OnDestroy>d__33(int <>1__state)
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
					if (watched.IsRunning)
					{
						<>2__current = float.NegativeInfinity;
						<>1__state = 1;
						return true;
					}
					break;
				}
				if (action.MoveNext())
				{
					<>2__current = action.Current;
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

		private const byte ReservedSpace = 15;

		private static readonly int[] NextIndex = new int[16]
		{
			16, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0
		};

		private readonly int _id;

		public byte Key
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(144))
				{
					return WrappersManagerImpl.GetPatch(144).__Gen_Wrap_32(ref this);
				}
				return (byte)(_id & 0xF);
			}
		}

		public string Tag
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(509))
				{
					return WrappersManagerImpl.GetPatch(509).__Gen_Wrap_168(ref this);
				}
				return Timing.GetTag(this);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(510))
				{
					WrappersManagerImpl.GetPatch(510).__Gen_Wrap_169(ref this, value);
				}
				else
				{
					Timing.SetTag(this, value);
				}
			}
		}

		public int? Layer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(511))
				{
					return WrappersManagerImpl.GetPatch(511).__Gen_Wrap_170(ref this);
				}
				return Timing.GetLayer(this);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(512))
				{
					WrappersManagerImpl.GetPatch(512).__Gen_Wrap_171(ref this, value);
				}
				else if (!value.HasValue)
				{
					Timing.RemoveLayer(this);
				}
				else
				{
					Timing.SetLayer(this, value.Value);
				}
			}
		}

		public Segment Segment
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(378))
				{
					return WrappersManagerImpl.GetPatch(378).__Gen_Wrap_113(ref this);
				}
				return Timing.GetSegment(this);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(513))
				{
					WrappersManagerImpl.GetPatch(513).__Gen_Wrap_172(ref this, value);
				}
				else
				{
					Timing.SetSegment(this, value);
				}
			}
		}

		public bool IsRunning
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(142))
				{
					return WrappersManagerImpl.GetPatch(142).__Gen_Wrap_36(ref this);
				}
				return Timing.IsRunning(this);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(514))
				{
					WrappersManagerImpl.GetPatch(514).__Gen_Wrap_173(ref this, value);
				}
				else if (!value)
				{
					Timing.KillCoroutines(this);
				}
			}
		}

		public bool IsAliveAndPaused
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(515))
				{
					return WrappersManagerImpl.GetPatch(515).__Gen_Wrap_36(ref this);
				}
				return Timing.IsAliveAndPaused(this);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(516))
				{
					WrappersManagerImpl.GetPatch(516).__Gen_Wrap_173(ref this, value);
				}
				else if (value)
				{
					Timing.PauseCoroutines(this);
				}
				else
				{
					Timing.ResumeCoroutines(this);
				}
			}
		}

		public bool IsValid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(207))
				{
					return WrappersManagerImpl.GetPatch(207).__Gen_Wrap_36(ref this);
				}
				return Key != 0;
			}
		}

		public CoroutineHandle(byte ind)
		{
			if (ind > 15)
			{
				ind -= 15;
			}
			_id = NextIndex[ind] + ind;
			NextIndex[ind] += 16;
		}

		public CoroutineHandle(CoroutineHandle other)
		{
			_id = other._id;
		}

		[IDTag(0)]
		public bool Equals(CoroutineHandle other)
		{
			if (WrappersManagerImpl.IsPatched(504))
			{
				return WrappersManagerImpl.GetPatch(504).__Gen_Wrap_165(ref this, other);
			}
			return _id == other._id;
		}

		[IDTag(1)]
		public override bool Equals(object other)
		{
			if (WrappersManagerImpl.IsPatched(505))
			{
				return WrappersManagerImpl.GetPatch(505).__Gen_Wrap_166(ref this, other);
			}
			if (other is CoroutineHandle)
			{
				return Equals((CoroutineHandle)other);
			}
			return false;
		}

		public static bool operator ==(CoroutineHandle a, CoroutineHandle b)
		{
			if (WrappersManagerImpl.IsPatched(258))
			{
				return WrappersManagerImpl.GetPatch(258).__Gen_Wrap_56(a, b);
			}
			return a._id == b._id;
		}

		public static bool operator !=(CoroutineHandle a, CoroutineHandle b)
		{
			if (WrappersManagerImpl.IsPatched(506))
			{
				return WrappersManagerImpl.GetPatch(506).__Gen_Wrap_56(a, b);
			}
			return a._id != b._id;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(507))
			{
				return WrappersManagerImpl.GetPatch(507).__Gen_Wrap_167(ref this);
			}
			return _id;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(508))
			{
				return WrappersManagerImpl.GetPatch(508).__Gen_Wrap_168(ref this);
			}
			if (Timing.GetTag(this) == null)
			{
				if (!Timing.GetLayer(this).HasValue)
				{
					return Timing.GetDebugName(this);
				}
				return Timing.GetDebugName(this) + " Layer: " + Timing.GetLayer(this);
			}
			if (!Timing.GetLayer(this).HasValue)
			{
				return Timing.GetDebugName(this) + " Tag: " + Timing.GetTag(this);
			}
			return Timing.GetDebugName(this) + " Tag: " + Timing.GetTag(this) + " Layer: " + Timing.GetLayer(this);
		}

		[IDTag(0)]
		public CoroutineHandle OnDestroy(Action action, Segment segment = Segment.Update)
		{
			if (WrappersManagerImpl.IsPatched(517))
			{
				return WrappersManagerImpl.GetPatch(517).__Gen_Wrap_175(ref this, action, segment);
			}
			Timing instance = Timing.GetInstance(Key);
			if (action == null || instance == null)
			{
				return default;
			}
			return instance.RunCoroutineOnInstance(_OnDestroy(this, action), segment);
		}

		[IDTag(1)]
		public CoroutineHandle OnDestroy(IEnumerator<float> action, Segment segment = Segment.Update)
		{
			if (WrappersManagerImpl.IsPatched(525))
			{
				return WrappersManagerImpl.GetPatch(525).__Gen_Wrap_175(ref this, action, segment);
			}
			Timing instance = Timing.GetInstance(Key);
			if (action == null || instance == null)
			{
				return default;
			}
			return instance.RunCoroutineOnInstance(_OnDestroy(this, action), segment);
		}

		[IteratorStateMachine(typeof(<_OnDestroy>d__32))]
		[IDTag(0)]
		private static IEnumerator<float> _OnDestroy(CoroutineHandle watched, Action action)
		{
			if (WrappersManagerImpl.IsPatched(518))
			{
				return WrappersManagerImpl.GetPatch(518).__Gen_Wrap_174(watched, action);
			}
			return new <_OnDestroy>d__32(0)
			{
				watched = watched,
				action = action
			};
		}

		[IteratorStateMachine(typeof(<_OnDestroy>d__33))]
		[IDTag(1)]
		private static IEnumerator<float> _OnDestroy(CoroutineHandle watched, IEnumerator<float> action)
		{
			if (WrappersManagerImpl.IsPatched(526))
			{
				return WrappersManagerImpl.GetPatch(526).__Gen_Wrap_174(watched, action);
			}
			return new <_OnDestroy>d__33(0)
			{
				watched = watched,
				action = action
			};
		}

		public bool <>iFixBaseProxy_Equals(object P0)
		{
			return base.Equals(P0);
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}

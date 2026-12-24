namespace Game.Base.UniScript.TL
{
	[MemoryPackable(GenerateType.Object)]
	public class Timeline : IDirector, IfsSerializationCallbackReceiver, IMemoryPackable<Timeline>, IMemoryPackFormatterRegister
	{
		public enum WrapMode
		{
			Once,
			Loop,
			PingPong
		}

		public enum StopMode
		{
			End,
			Break
		}

		public enum PlayingDirection
		{
			Forwards,
			Backwards
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct CompareById : IComparer<IDirectableTimePointer>
		{
			public unsafe int Compare(IDirectableTimePointer a, IDirectableTimePointer b)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_006a;
				IL_006a:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						FP fP = ((IDirectableTimePointer)(a)).time;
						int num2 = ((FP*)((nint)(&fP)))->CompareTo((((IDirectableTimePointer)(b)).time));
						if (num2 == 0)
						{
							goto IL_0051;
						}
						return num2;
					}
					case 1:
						return ((IDirectableTimePointer)(a)).priority.CompareTo(((IDirectableTimePointer)(b)).priority);
					}
					break;
					IL_0051:
					num = 1;
				}
				TraceRt.E0((54329445));
				goto IL_006a;
			}
		}

		private enum Lifecycle
		{
			Enable,
			Disable,
			Destroy,
			Play,
			Pause,
			EditorPause,
			Resume,
			EditorResume
		}

		private sealed class ViewLifecycleInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewLifecycleInvoker Instance = new ViewLifecycleInvoker();

			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
				{
					Timeline timeline = (Timeline)target;
					List<IDirectable> list = (List<IDirectable>)argument;
					((Timeline)(timeline)).ValidateViewBindings((List<IDirectable>)(list));
					Timeline.RunLifecycle((List<IDirectable>)(list), (Timeline.Lifecycle)((int)extra));
					return;
				}
				}
				TraceRt.E1((164808743), ((int)(extra ^ ExprUtility.ShiftRight((extra), (32)))));
				goto IL_0020;
			}
		}

		private sealed class ViewSampleInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewSampleInvoker Instance = new ViewSampleInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				int num = 1;
				Timeline timeline = default;
				FP fP3 = default;
				FP fP = default;
				FP fP2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						timeline = (Timeline)target;
						fP3 = FP.FromRaw((extra));
						fP = TSMath.Clamp((fP3), ((FP)(0)), (((Timeline)(timeline)).length));
						fP2 = (fP) - (timeline._viewLogicTime);
						if ((fP2) <= (FP.Zero))
						{
							fP2 = EngineTime.fixedDeltaTime_Orignal;
						}
						break;
					case 0:
						timeline.viewLeadLimit = (fP) + (fP2);
						timeline._currentViewTime = fP3;
						timeline._viewLogicTime = fP;
						return;
					}
					num = 0;
				}
			}
		}

		private sealed class ViewPlayInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewPlayInvoker Instance = new ViewPlayInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				Timeline timeline = (Timeline)target;
				timeline._viewActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				timeline._viewPaused = (byte)(0) != 0;
				timeline.viewLeadLimit = FP.Zero;
			}
		}

		private sealed class ViewStopInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewStopInvoker Instance = new ViewStopInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				Timeline timeline = default;
								goto __obf_state_13_default;
				__obf_state_13_0:
					((Timeline)(timeline)).FlushDeferredViewClips();
					goto IL_0035;
				__obf_state_13_3:
					if (timeline.viewSampled)
					{
						goto __obf_state_13_0;
					}
					goto IL_0035;
				__obf_state_13_default:
					timeline = (Timeline)target;
					if (timeline._viewDeferred)
					{
						goto __obf_state_13_3;
					}
					goto IL_0035;
				__obf_state_13_2:
					{
						timeline._viewActive = (byte)(0) != 0;
						timeline._viewPaused = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					}
				IL_0035:
					goto __obf_state_13_2;


			}
		}

		private sealed class ViewPausedInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewPausedInvoker Instance = new ViewPausedInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				((Timeline)target)._viewPaused = (ulong)extra > (ulong)(0);
			}
		}

		private sealed class ViewResetInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewResetInvoker Instance = new ViewResetInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				int num = 11;
				Timeline timeline15 = default;
				List<IDirectableTimePointer> list4 = default;
				Timeline timeline10 = default;
				Timeline timeline4 = default;
				Timeline timeline11 = default;
				List<IDirectableTimePointer> list = default;
				List<IDirectableTimePointer> list3 = default;
				Timeline timeline13 = default;
				Timeline timeline6 = default;
				List<IDirectableTimePointer> list2 = default;
				Timeline timeline8 = default;
				Timeline timeline2 = default;
				while (true)
				{
					Timeline timeline14;
					Timeline timeline9;
					Timeline timeline3;
					Timeline timeline5;
					switch (num)
					{
					case 9:
						timeline14 = timeline15;
						list4.Clear();
						goto IL_0106;
					default:
					{
						Timeline timeline16 = (Timeline)target;
						List<IDirectableTimePointer> viewTimePointers = timeline16.viewTimePointers;
						if (viewTimePointers == null)
						{
							list4 = viewTimePointers;
							timeline15 = timeline16;
							num = 6;
						}
						else
						{
							list4 = viewTimePointers;
							timeline15 = timeline16;
							num = 9;
						}
						break;
					}
					case 6:
						timeline14 = timeline15;
						goto IL_0106;
					case 4:
						timeline9 = timeline10;
						goto IL_0130;
					case 0:
						timeline3 = timeline4;
						goto IL_015b;
					case 1:
					{
						Timeline timeline17 = timeline11;
						List<IDirectableTimePointer> viewPreSampleTimePointers = timeline17.viewPreSampleTimePointers;
						if (viewPreSampleTimePointers == null)
						{
							list = viewPreSampleTimePointers;
							timeline4 = timeline17;
							num = 0;
						}
						else
						{
							list = viewPreSampleTimePointers;
							timeline4 = timeline17;
							num = 5;
						}
						break;
					}
					case 7:
						timeline9 = timeline10;
						list3.Clear();
						goto IL_0130;
					case 2:
					{
						Timeline timeline12 = timeline13;
						List<IDirectableTimePointer> viewUnsortedStartTimePointers = timeline12.viewUnsortedStartTimePointers;
						if (viewUnsortedStartTimePointers == null)
						{
							list3 = viewUnsortedStartTimePointers;
							timeline10 = timeline12;
							num = 4;
						}
						else
						{
							list3 = viewUnsortedStartTimePointers;
							timeline10 = timeline12;
							num = 7;
						}
						break;
					}
					case 8:
						timeline5 = timeline6;
						list2.Clear();
						goto IL_0186;
					case 3:
					{
						Timeline timeline7 = timeline8;
						List<IDirectableTimePointer> viewPreSampleUnsortedStartTimePointers = timeline7.viewPreSampleUnsortedStartTimePointers;
						if (viewPreSampleUnsortedStartTimePointers == null)
						{
							list2 = viewPreSampleUnsortedStartTimePointers;
							timeline6 = timeline7;
							num = 10;
						}
						else
						{
							list2 = viewPreSampleUnsortedStartTimePointers;
							timeline6 = timeline7;
							num = 8;
						}
						break;
					}
					case 10:
						timeline5 = timeline6;
						goto IL_0186;
					case 5:
						timeline3 = timeline4;
						list.Clear();
						goto IL_015b;
					case 12:
						{
							Timeline timeline = timeline2;
							timeline.viewPointersReady = (byte)(0) != 0;
							timeline.viewSampled = (byte)(0) != 0;
							timeline._viewDeferred = (ulong)extra > (ulong)(0);
							((Timeline)(timeline)).ClearViewSeekSkipped();
							return;
						}
						IL_0130:
						timeline11 = timeline9;
						num = 1;
						break;
						IL_0186:
						timeline2 = timeline5;
						num = 12;
						break;
						IL_0106:
						timeline13 = timeline14;
						num = 2;
						break;
						IL_015b:
						timeline8 = timeline3;
						num = 3;
						break;
					}
				}
			}
		}

		private sealed class ViewResetTriggersInvoker : IPresentationCommandInvoker
		{
			public static readonly ViewResetTriggersInvoker Instance = new ViewResetTriggersInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				Timeline timeline = (Timeline)target;
				Timeline.ResetPointerTriggers((List<IDirectableTimePointer>)(timeline.viewPreSampleTimePointers));
				Timeline.ResetPointerTriggers((List<IDirectableTimePointer>)(timeline.viewTimePointers));
				timeline.viewSampled = (byte)(0) != 0;
			}
		}

		[Preserve]
		private sealed class TimelineFormatter : MemoryPackFormatter<Timeline>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Timeline value)
			{
				Timeline.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Timeline value)
			{
				Timeline.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Timeline?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<TimelineGroup> <>9__138_0;

			public static Func<ActorGroup, IActor> <>9__141_0;

			internal bool <get_directorGroup>b__138_0(TimelineGroup g)
			{
				return g is DirectorGroup;
			}

			internal IActor <GetAffectedActors>b__141_0(ActorGroup g)
			{
				return ((TimelineGroup)(g)).actor;
			}
		}

		[CompilerGenerated]
		private sealed class <GetClips>d__209<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : IActionClip
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public Timeline <>4__this;

			private List<TimelineGroup>.Enumerator <>7__wrap1;

			private List<TimelineTrack>.Enumerator <>7__wrap2;

			private List<IActionClip>.Enumerator <>7__wrap3;

			T IEnumerator<T>.Current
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
			public <GetClips>d__209(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if ((uint)ExprUtility.Subtract((num), (0xF4B0474 ^ -256574577)) > (uint)2 && num != (1))
				{
					return;
				}
				try
				{
					if ((uint)ExprUtility.Subtract((num), (0xF4B0474 ^ -256574577)) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)) && num != (1))
					{
						return;
					}
					try
					{
						if (num != (0xF4B0474 ^ -256574577) && num != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return;
						}
						try
						{
						}
						finally
						{
							<>m__Finally3();
						}
					}
					finally
					{
						<>m__Finally2();
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timeline timeline = <>4__this;
					if (num != 0)
					{
						if (num != (1))
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						<>1__state = ExprUtility.Xor((256574580), (-256574577));
						goto IL_0143;
					}
					<>1__state = -1;
					<>7__wrap1 = timeline.groups.GetEnumerator();
					<>1__state = -3;
					goto IL_0184;
					IL_0162:
					if (<>7__wrap2.MoveNext())
					{
						TimelineTrack current = <>7__wrap2.Current;
						<>7__wrap3 = ((TimelineTrack)(current)).clips.GetEnumerator();
						<>1__state = 0xF4B0474 ^ -256574577;
						goto IL_0143;
					}
					<>m__Finally2();
					<>7__wrap2 = default;
					goto IL_0184;
					IL_0143:
					while (<>7__wrap3.MoveNext())
					{
						if (<>7__wrap3.Current is T val)
						{
							<>2__current = val;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						}
					}
					<>m__Finally3();
					<>7__wrap3 = default;
					goto IL_0162;
					IL_0184:
					if (<>7__wrap1.MoveNext())
					{
						TimelineGroup current2 = <>7__wrap1.Current;
						<>7__wrap2 = ((TimelineGroup)(current2)).tracks.GetEnumerator();
						<>1__state = -4;
						goto IL_0162;
					}
					<>m__Finally1();
					<>7__wrap1 = default;
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -4;
				((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetClips>d__209<T> result;
				if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)) && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <GetClips>d__209<T>(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetClipsInChildren>d__210<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : IActionClip
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public Timeline <>4__this;

			private List<TimelineGroup>.Enumerator <>7__wrap1;

			private List<TimelineTrack>.Enumerator <>7__wrap2;

			private List<IActionClip>.Enumerator <>7__wrap3;

			private IActionClip <clip>5__5;

			private IEnumerator<T> <>7__wrap5;

			T IEnumerator<T>.Current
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
			public <GetClipsInChildren>d__210(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if ((uint)ExprUtility.Subtract((num), (-6)) > (uint)3 && (uint)(num - (1)) > (uint)(1))
				{
					return;
				}
				try
				{
					if ((uint)ExprUtility.Subtract((num), (-6)) > (uint)2 && (uint)ExprUtility.Subtract((num), (ExprUtility.Xor((-2097817526), (-2097817525)))) > (uint)(1))
					{
						return;
					}
					try
					{
						if ((uint)(num - -6) > (uint)(1) && (uint)ExprUtility.Subtract((num), (1)) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return;
						}
						try
						{
							if (num != -6 && num != 2)
							{
								return;
							}
							try
							{
							}
							finally
							{
								<>m__Finally4();
							}
						}
						finally
						{
							<>m__Finally3();
						}
					}
					finally
					{
						<>m__Finally2();
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timeline timeline = <>4__this;
					switch (num)
					{
					default:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						<>7__wrap1 = timeline.groups.GetEnumerator();
						<>1__state = -3;
						goto IL_023a;
					case 1:
						<>1__state = 0xF4B0474 ^ -256574577;
						goto IL_0147;
					case 2:
						{
							<>1__state = -6;
							goto IL_01d5;
						}
						IL_023a:
						if (<>7__wrap1.MoveNext())
						{
							TimelineGroup current = <>7__wrap1.Current;
							<>7__wrap2 = ((TimelineGroup)(current)).tracks.GetEnumerator();
							<>1__state = ExprUtility.Multiply((907275039), (-252658556));
							goto IL_0218;
						}
						<>m__Finally1();
						<>7__wrap1 = default;
						return (byte)(0) != 0;
						IL_01ef:
						<clip>5__5 = null;
						goto IL_01f6;
						IL_0218:
						if (<>7__wrap2.MoveNext())
						{
							TimelineTrack current2 = <>7__wrap2.Current;
							<>7__wrap3 = ((TimelineTrack)(current2)).clips.GetEnumerator();
							<>1__state = ExprUtility.Xor((256574580), (-256574577));
							goto IL_01f6;
						}
						<>m__Finally2();
						<>7__wrap2 = default;
						goto IL_023a;
						IL_01d5:
						if (<>7__wrap5.MoveNext())
						{
							T current3 = <>7__wrap5.Current;
							<>2__current = current3;
							<>1__state = 2;
							return (byte)(1) != 0;
						}
						<>m__Finally4();
						<>7__wrap5 = null;
						goto IL_01ef;
						IL_0147:
						if (<clip>5__5 is CLIP_TimelineReference cLIP_TimelineReference && ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline != null)
						{
							IEnumerable<T> clipsInChildren = ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline.GetClipsInChildren<T>();
							<>7__wrap5 = clipsInChildren.GetEnumerator();
							<>1__state = -6;
							goto IL_01d5;
						}
						goto IL_01ef;
						IL_01f6:
						if (<>7__wrap3.MoveNext())
						{
							<clip>5__5 = <>7__wrap3.Current;
							if (<clip>5__5 is T)
							{
								T val = (T)<clip>5__5;
								<>2__current = val;
								<>1__state = 1;
								return (byte)(1) != 0;
							}
							goto IL_0147;
						}
						<>m__Finally3();
						<>7__wrap3 = default;
						goto IL_0218;
					}
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -4;
				((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally4()
			{
				<>1__state = 0xF4B0474 ^ -256574577;
				if (<>7__wrap5 != null)
				{
					<>7__wrap5.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetClipsInChildren>d__210<T> result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <GetClipsInChildren>d__210<T>(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetClipsInParent>d__211<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : IActionClip
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public Timeline <>4__this;

			private List<TimelineGroup>.Enumerator <>7__wrap1;

			private List<TimelineTrack>.Enumerator <>7__wrap2;

			private List<IActionClip>.Enumerator <>7__wrap3;

			private IEnumerator<T> <>7__wrap4;

			T IEnumerator<T>.Current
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
			public <GetClipsInParent>d__211(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				switch (num - -6)
				{
				case 1:
				case 2:
				case 3:
				case 7:
					try
					{
						if ((uint)(num - (0xF4B0474 ^ -256574577)) > (uint)(1) && num != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							break;
						}
						try
						{
							if (num != (0xF4B0474 ^ -256574577) && num != (1))
							{
								break;
							}
							try
							{
								break;
							}
							finally
							{
								<>m__Finally3();
							}
						}
						finally
						{
							<>m__Finally2();
						}
					}
					finally
					{
						<>m__Finally1();
					}
				case 0:
				case 8:
					try
					{
						break;
					}
					finally
					{
						<>m__Finally4();
					}
				case 4:
				case 5:
				case 6:
					break;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timeline timeline = <>4__this;
					IEnumerable<T> clipsInParent;
					switch (num)
					{
					default:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 0:
						<>1__state = -1;
						<>7__wrap1 = timeline.groups.GetEnumerator();
						<>1__state = -3;
						goto IL_017b;
					case 1:
						<>1__state = 0xF4B0474 ^ -256574577;
						goto IL_013a;
					case 2:
						{
							<>1__state = -6;
							goto IL_022f;
						}
						IL_017b:
						if (<>7__wrap1.MoveNext())
						{
							TimelineGroup current = <>7__wrap1.Current;
							<>7__wrap2 = ((TimelineGroup)(current)).tracks.GetEnumerator();
							<>1__state = -4;
							goto IL_0159;
						}
						<>m__Finally1();
						<>7__wrap1 = default;
						if (!(((Timeline)(timeline)).Parent is CLIP_TimelineReference cLIP_TimelineReference) || !(((ActionClip)(cLIP_TimelineReference)).root is Timeline timeline2))
						{
							break;
						}
						clipsInParent = timeline2.GetClipsInParent<T>();
						<>7__wrap4 = clipsInParent.GetEnumerator();
						<>1__state = -6;
						goto IL_022f;
						IL_013a:
						while (<>7__wrap3.MoveNext())
						{
							if (<>7__wrap3.Current is T val)
							{
								<>2__current = val;
								<>1__state = 1;
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
						}
						<>m__Finally3();
						<>7__wrap3 = default;
						goto IL_0159;
						IL_0159:
						if (<>7__wrap2.MoveNext())
						{
							TimelineTrack current2 = <>7__wrap2.Current;
							<>7__wrap3 = ((TimelineTrack)(current2)).clips.GetEnumerator();
							<>1__state = 0xF4B0474 ^ -256574577;
							goto IL_013a;
						}
						<>m__Finally2();
						<>7__wrap2 = default;
						goto IL_017b;
						IL_022f:
						if (<>7__wrap4.MoveNext())
						{
							T current3 = <>7__wrap4.Current;
							<>2__current = current3;
							<>1__state = 2;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						<>m__Finally4();
						<>7__wrap4 = null;
						break;
					}
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = ExprUtility.Multiply((907275039), (-252658556));
				((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally4()
			{
				<>1__state = -1;
				if (<>7__wrap4 != null)
				{
					<>7__wrap4.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetClipsInParent>d__211<T> result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					result = this;
				}
				else
				{
					result = new <GetClipsInParent>d__211<T>(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetTracks>d__203<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : TimelineTrack
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public Timeline <>4__this;

			private List<TimelineGroup>.Enumerator <>7__wrap1;

			private List<TimelineTrack>.Enumerator <>7__wrap2;

			T IEnumerator<T>.Current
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
			public <GetTracks>d__203(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if ((uint)(num - -4) > (uint)(1) && num != ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				try
				{
					if (num != -4 && num != (1))
					{
						return;
					}
					try
					{
					}
					finally
					{
						<>m__Finally2();
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timeline timeline = <>4__this;
					if (num != 0)
					{
						if (num != (1))
						{
							return (byte)(0) != 0;
						}
						<>1__state = -4;
						goto IL_00f5;
					}
					<>1__state = -1;
					<>7__wrap1 = timeline.groups.GetEnumerator();
					<>1__state = -3;
					goto IL_0114;
					IL_00f5:
					while (<>7__wrap2.MoveNext())
					{
						if (<>7__wrap2.Current is T val)
						{
							<>2__current = val;
							<>1__state = 1;
							return (byte)(1) != 0;
						}
					}
					<>m__Finally2();
					<>7__wrap2 = default;
					goto IL_0114;
					IL_0114:
					if (<>7__wrap1.MoveNext())
					{
						TimelineGroup current = <>7__wrap1.Current;
						<>7__wrap2 = ((TimelineGroup)(current)).tracks.GetEnumerator();
						<>1__state = ExprUtility.Multiply((907275039), (-252658556));
						goto IL_00f5;
					}
					<>m__Finally1();
					<>7__wrap1 = default;
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetTracks>d__203<T> result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <GetTracks>d__203<T>(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetTracksInChildren>d__204<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : TimelineTrack
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public Timeline <>4__this;

			private List<TimelineGroup>.Enumerator <>7__wrap1;

			private List<TimelineTrack>.Enumerator <>7__wrap2;

			private TimelineTrack <track>5__4;

			private List<IActionClip>.Enumerator <>7__wrap4;

			private IEnumerator<T> <>7__wrap5;

			T IEnumerator<T>.Current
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
			public <GetTracksInChildren>d__204(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if ((uint)ExprUtility.Subtract((num), (-6)) > (uint)3 && (uint)(num - (1)) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				try
				{
					if ((uint)(num - -6) > (uint)2 && (uint)(num - ExprUtility.Xor((-2097817526), (-2097817525))) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					try
					{
						if ((uint)(num - -6) > (uint)(1) && num != 2)
						{
							return;
						}
						try
						{
							if (num != -6 && num != 2)
							{
								return;
							}
							try
							{
							}
							finally
							{
								<>m__Finally4();
							}
						}
						finally
						{
							<>m__Finally3();
						}
					}
					finally
					{
						<>m__Finally2();
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timeline timeline = <>4__this;
					CLIP_TimelineReference cLIP_TimelineReference;
					IEnumerable<T> tracksInChildren;
					switch (num)
					{
					default:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						<>7__wrap1 = timeline.groups.GetEnumerator();
						<>1__state = -3;
						goto IL_0247;
					case 1:
						<>1__state = -4;
						goto IL_0105;
					case 2:
						{
							<>1__state = -6;
							goto IL_01e2;
						}
						IL_0247:
						if (<>7__wrap1.MoveNext())
						{
							TimelineGroup current = <>7__wrap1.Current;
							<>7__wrap2 = ((TimelineGroup)(current)).tracks.GetEnumerator();
							<>1__state = -4;
							goto IL_0225;
						}
						<>m__Finally1();
						<>7__wrap1 = default;
						return (byte)(0) != 0;
						IL_021e:
						<track>5__4 = null;
						goto IL_0225;
						IL_01fc:
						while (<>7__wrap4.MoveNext())
						{
							cLIP_TimelineReference = <>7__wrap4.Current as CLIP_TimelineReference;
							if (cLIP_TimelineReference == null || ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline == null)
							{
								continue;
							}
							goto IL_0179;
						}
						<>m__Finally3();
						<>7__wrap4 = default;
						goto IL_021e;
						IL_0225:
						if (<>7__wrap2.MoveNext())
						{
							<track>5__4 = <>7__wrap2.Current;
							if (<track>5__4 is T val)
							{
								<>2__current = val;
								<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
								return (byte)(1) != 0;
							}
							goto IL_0105;
						}
						<>m__Finally2();
						<>7__wrap2 = default;
						goto IL_0247;
						IL_0179:
						tracksInChildren = ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline.GetTracksInChildren<T>();
						<>7__wrap5 = tracksInChildren.GetEnumerator();
						<>1__state = -6;
						goto IL_01e2;
						IL_01e2:
						if (<>7__wrap5.MoveNext())
						{
							T current2 = <>7__wrap5.Current;
							<>2__current = current2;
							<>1__state = 2;
							return (byte)(1) != 0;
						}
						<>m__Finally4();
						<>7__wrap5 = null;
						goto IL_01fc;
						IL_0105:
						if (<track>5__4 is NestedTimelineTrack)
						{
							<>7__wrap4 = ((TimelineTrack)(<track>5__4)).clips.GetEnumerator();
							<>1__state = ExprUtility.Xor((256574580), (-256574577));
							goto IL_01fc;
						}
						goto IL_021e;
					}
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -4;
				((IDisposable)<>7__wrap4/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally4()
			{
				<>1__state = 0xF4B0474 ^ -256574577;
				if (<>7__wrap5 != null)
				{
					<>7__wrap5.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetTracksInChildren>d__204<T> result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					result = this;
				}
				else
				{
					result = new <GetTracksInChildren>d__204<T>(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetTracksInParent>d__205<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : TimelineTrack
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			public Timeline <>4__this;

			private List<TimelineGroup>.Enumerator <>7__wrap1;

			private List<TimelineTrack>.Enumerator <>7__wrap2;

			private IEnumerator<T> <>7__wrap3;

			T IEnumerator<T>.Current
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
			public <GetTracksInParent>d__205(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				switch (num - (0xF4B0474 ^ -256574577))
				{
				case 1:
				case 2:
				case 6:
					try
					{
						if (num != -4 && num != (1))
						{
							break;
						}
						try
						{
							break;
						}
						finally
						{
							<>m__Finally2();
						}
					}
					finally
					{
						<>m__Finally1();
					}
				case 0:
				case 7:
					try
					{
						break;
					}
					finally
					{
						<>m__Finally3();
					}
				case 3:
				case 4:
				case 5:
					break;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Timeline timeline = <>4__this;
					IEnumerable<T> tracksInParent;
					switch (num)
					{
					default:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						<>7__wrap1 = timeline.groups.GetEnumerator();
						<>1__state = -3;
						goto IL_010e;
					case 1:
						<>1__state = -4;
						goto IL_00ef;
					case 2:
						{
							<>1__state = 0xF4B0474 ^ -256574577;
							goto IL_01d1;
						}
						IL_010e:
						if (<>7__wrap1.MoveNext())
						{
							TimelineGroup current = <>7__wrap1.Current;
							<>7__wrap2 = ((TimelineGroup)(current)).tracks.GetEnumerator();
							<>1__state = -4;
							goto IL_00ef;
						}
						<>m__Finally1();
						<>7__wrap1 = default;
						if (!(((Timeline)(timeline)).Parent is CLIP_TimelineReference cLIP_TimelineReference) || !(((ActionClip)(cLIP_TimelineReference)).root is Timeline timeline2))
						{
							break;
						}
						tracksInParent = timeline2.GetTracksInParent<T>();
						<>7__wrap3 = tracksInParent.GetEnumerator();
						<>1__state = 0xF4B0474 ^ -256574577;
						goto IL_01d1;
						IL_01d1:
						if (<>7__wrap3.MoveNext())
						{
							T current2 = <>7__wrap3.Current;
							<>2__current = current2;
							<>1__state = 2;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						<>m__Finally3();
						<>7__wrap3 = null;
						break;
						IL_00ef:
						while (<>7__wrap2.MoveNext())
						{
							if (<>7__wrap2.Current is T val)
							{
								<>2__current = val;
								<>1__state = 1;
								return (byte)(1) != 0;
							}
						}
						<>m__Finally2();
						<>7__wrap2 = default;
						goto IL_010e;
					}
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -1;
				if (<>7__wrap3 != null)
				{
					<>7__wrap3.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetTracksInParent>d__205<T> result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <GetTracksInParent>d__205<T>(ExprUtility.Multiply((-1691519837), (0)))
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAsync>d__142 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Timeline <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Timeline timeline = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 5);
					Timeline timeline2 = default;
					ETTask eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						Timeline timeline3;
						ETTask eTTask3;
						switch (num2)
						{
						case 2:
							timeline3 = timeline2;
							eTTask3 = eTTask2;
							TraceRt.WO((eTTask3), (256556939));
							goto IL_0180;
						default:
							((Timeline)(timeline)).isWillActive = (((byte)(1))) != 0;
							timeline3 = timeline;
							eTTask3 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (TraceRt.On)
							{
								eTTask2 = eTTask3;
								timeline2 = timeline3;
								num2 = 2;
								continue;
							}
							goto IL_0180;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(Timeline.<PlayAsync>d__142*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0164;
						case 0:
							timeline2.tcs = eTTask2;
							eTTask = ((ETTask)(timeline.tcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0164;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0164:
							num2 = 3;
							continue;
							IL_0180:
							eTTask2 = eTTask3;
							timeline2 = timeline3;
							num2 = 0;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IActor _context;

		private Graph _graph;

		public static readonly FP VERSION_NUMBER;

		public Action<Timeline> AfterValidate;

		[fsSerializeAs("Id")]
		[MemoryPackOrder(0)]
		public int Id;

		private object _parent;

		[fsSerializeAs("_defaultWrapMode")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		internal WrapMode _defaultWrapMode;

		[fsSerializeAs("_defaultStopMode")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		internal StopMode _defaultStopMode;

		[fsSerializeAs("_playbackSpeed")]
		[MemoryPackOrder(3)]
		[MemoryPackInclude]
		internal FP _playbackSpeed = (FP)(1908845755);

		[fsHideInInspector]
		[fsSerializeAs("groups")]
		[MemoryPackOrder(4)]
		public List<TimelineGroup> groups = new List<TimelineGroup>();

		[fsHideInInspector]
		[fsSerializeAs("_length")]
		[MemoryPackOrder(5)]
		[MemoryPackInclude]
		internal FP _length = (FP)(-21897952);

		[fsHideInInspector]
		[fsSerializeAs("_viewTimeMin")]
		[DevOnly]
		[MemoryPackOrder(6)]
		[MemoryPackInclude]
		internal FP _viewTimeMin = (FP)(1913848805);

		[fsHideInInspector]
		[fsSerializeAs("_viewTimeMax")]
		[DevOnly]
		[MemoryPackOrder(7)]
		[MemoryPackInclude]
		internal FP _viewTimeMax = (FP)(1079679242);

		[NonSerialized]
		public bool bInInit;

		[NonSerialized]
		private FP _currentTime;

		[NonSerialized]
		private FP _currentViewTime;

		[NonSerialized]
		private FP _playTimeMin;

		[NonSerialized]
		private FP _playTimeMax;

		[NonSerialized]
		public List<IDirectableTimePointer> timePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> preSampleTimePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> unsortedStartTimePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> preSampleUnsortedStartTimePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> viewTimePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> viewUnsortedStartTimePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> viewPreSampleTimePointers;

		[NonSerialized]
		public List<IDirectableTimePointer> viewPreSampleUnsortedStartTimePointers;

		[NonSerialized]
		private bool viewClipsDeferred;

		[NonSerialized]
		private bool viewPointersReady;

		[NonSerialized]
		private bool viewSampled;

		[NonSerialized]
		private FP previousViewSampleTime;

		[NonSerialized]
		private FP _viewLogicTime;

		[NonSerialized]
		private FP viewLeadLimit;

		[NonSerialized]
		private bool _viewActive;

		[NonSerialized]
		private bool _viewPaused;

		[NonSerialized]
		private bool _viewDeferred;

		[NonSerialized]
		private List<ActionClip> viewSeekSkippedClips;

		[NonSerialized]
		private Action sampleDeferredViewClipsNow;

		[NonSerialized]
		private bool preInitialized;

		[NonSerialized]
		private bool isStart;

		[NonSerialized]
		private bool _isReSampleFrame;

		[NonSerialized]
		private bool _lockFrameUpdate;

		public ETTask tcs;

		private WrapMode _playingWrapMode;

		[NonSerialized]
		private List<IDirectable> logicDirectables;

		[NonSerialized]
		private List<IDirectable> viewDirectables;

		[NonSerialized]
		private List<IDirectable> validatedViewDirectables;

		[NonSerialized]
		public bool Fail;

		public Graph graph
		{
			get
			{
				return _graph;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_006e;
				IL_006e:
				num = 0;
				goto IL_0008;
				IL_0008:
				Graph graph = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					Graph graph2;
					switch (num)
					{
					case 0:
						timeline2 = this;
						graph2 = value;
						if (TraceRt.On)
						{
							graph = graph2;
							timeline = timeline2;
							num = 1;
							continue;
						}
						goto IL_0080;
					case 1:
						timeline2 = timeline;
						graph2 = graph;
						TraceRt.WO((graph2), (165618845 ^ 0xEF8BD7));
						goto IL_0080;
					case 2:
						{
							timeline._graph = graph;
							return;
						}
						IL_0080:
						graph = graph2;
						timeline = timeline2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((333437598));
				goto IL_006e;
			}
		}

		public string name => $"时间轴({((Timeline)(this)).length}){Id}";

		public object Parent
		{
			get
			{
				return _parent;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_006e;
				IL_006e:
				num = 0;
				goto IL_0008;
				IL_0008:
				object obj = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					object obj2;
					switch (num)
					{
					case 0:
						timeline2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							timeline = timeline2;
							num = 2;
							continue;
						}
						goto IL_0080;
					case 2:
						timeline2 = timeline;
						obj2 = obj;
						TraceRt.WO((obj2), (105121664));
						goto IL_0080;
					case 1:
						{
							timeline._parent = obj;
							return;
						}
						IL_0080:
						obj = obj2;
						timeline = timeline2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((436214985));
				goto IL_006e;
			}
		}

		public Node RootNode
		{
			get
			{
				int num = 3;
				Timeline timeline = default;
				CLIP_TimelineReference cLIP_TimelineReference = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Timeline)(timeline)).RootNode;
					case 1:
						cLIP_TimelineReference = ((Timeline)(this)).Parent as CLIP_TimelineReference;
						if (cLIP_TimelineReference != null)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						timeline = ((ActionClip)(cLIP_TimelineReference)).root as Timeline;
						if (timeline != null)
						{
							num = 2;
							continue;
						}
						break;
					default:
						if (((Timeline)(this)).Parent is Node result)
						{
							return result;
						}
						num = 1;
						continue;
					}
					break;
				}
				return null;
			}
		}

		public WrapMode defaultWrapMode
		{
			get
			{
				return _defaultWrapMode;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				Timeline timeline = default;
				int num2 = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					case 0:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (507683252));
						goto IL_0082;
					case 1:
						timeline2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 0;
							continue;
						}
						goto IL_0082;
					case 3:
						{
							timeline._defaultWrapMode = (WrapMode)num2;
							return;
						}
						IL_0082:
						num2 = num3;
						timeline = timeline2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((-1099828319), (1154251309))));
				goto IL_0029;
			}
		}

		public StopMode defaultStopMode
		{
			get
			{
				int num = 1;
				Timeline timeline = default;
				int num2 = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					case 0:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (496893653));
						goto IL_0054;
					default:
						timeline2 = this;
						num3 = 0;
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 0;
							break;
						}
						goto IL_0054;
					case 2:
						{
							timeline._defaultStopMode = (StopMode)num2;
							return _defaultStopMode;
						}
						IL_0054:
						num2 = num3;
						timeline = timeline2;
						num = 2;
						break;
					}
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_006d;
				IL_006d:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					case 0:
						timeline2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 1;
							continue;
						}
						goto IL_007f;
					case 1:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (333033071));
						goto IL_007f;
					case 2:
						{
							timeline._defaultStopMode = (StopMode)num2;
							return;
						}
						IL_007f:
						num2 = num3;
						timeline = timeline2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((286895570));
				goto IL_006d;
			}
		}

		public FP currentTime
		{
			get
			{
				return _currentTime;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_000b;
				}
				goto IL_00af;
				IL_00af:
				num = 0;
				goto IL_000b;
				IL_000b:
				FP fP = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 0:
						timeline2 = this;
						fP2 = TSMath.Clamp((value), ((FP)(0)), (((Timeline)(this)).length));
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 2;
							continue;
						}
						goto IL_00c7;
					case 2:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (225873226));
						goto IL_00c7;
					case 1:
						{
							timeline._currentTime = fP;
							return;
						}
						IL_00c7:
						fP = fP2;
						timeline = timeline2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 181109908;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_00af;
			}
		}

		public FP currentViewTime
		{
			get
			{
				return _currentViewTime;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 1;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 1:
						timeline2 = this;
						fP2 = TSMath.Clamp((value), ((FP)(0)), (((Timeline)(this)).length));
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 0;
							continue;
						}
						goto IL_00b8;
					case 0:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (161118341));
						goto IL_00b8;
					case 3:
						{
							timeline._currentViewTime = fP;
							return;
						}
						IL_00b8:
						fP = fP2;
						timeline = timeline2;
						num = 3;
						continue;
					}
					break;
				}
				int num2 = 250522079;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		[LogTrackIgnore]
		public FP viewLogicTime => _viewLogicTime;

		[LogTrackIgnore]
		public bool isViewActive => _viewActive;

		[LogTrackIgnore]
		public bool isViewPaused => _viewPaused;

		public unsafe int currentFrame
		{
			get
			{
				FP fP = (((Timeline)(this)).currentTime) / (EngineTime.fixedDeltaTime_Orignal);
				return ((FP*)((nint)(&fP)))->AsInt();
			}
		}

		public FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_0008;
				}
				goto IL_00ed;
				IL_00ed:
				num = 1;
				goto IL_0008;
				IL_0008:
				Timeline timeline4 = default;
				FP fP4 = default;
				FP fP = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline3;
					FP fP3;
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 4:
						timeline3 = timeline4;
						fP3 = __TraceHelpers.W_FP((fP4), (97881551));
						goto IL_0105;
					case 0:
						timeline4._length = fP4;
						timeline2 = this;
						fP2 = TSMath.Clamp((_playTimeMax), (((Timeline)(this)).playTimeMin), (((Timeline)(this)).length));
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 3;
							continue;
						}
						goto IL_0120;
					case 1:
						timeline3 = this;
						fP3 = TSMath.Max((value), (FP.Epsilon));
						if (TraceRt.On)
						{
							fP4 = fP3;
							timeline4 = timeline3;
							num = 4;
							continue;
						}
						goto IL_0105;
					case 3:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (402366741));
						goto IL_0120;
					case 2:
						{
							timeline._playTimeMax = fP;
							return;
						}
						IL_0105:
						fP4 = fP3;
						timeline4 = timeline3;
						num = 0;
						continue;
						IL_0120:
						fP = fP2;
						timeline = timeline2;
						num = 2;
						continue;
					}
					break;
				}
				int num2 = 36717964;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_00ed;
			}
		}

		public FP viewTimeMin
		{
			get
			{
				return _viewTimeMin;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0056;
				IL_0056:
				num = 1;
				goto IL_0008;
				IL_0008:
				FP fP2 = default;
				Timeline timeline2 = default;
				while (true)
				{
					Timeline timeline;
					FP fP;
					switch (num)
					{
					case 1:
						if ((((Timeline)(this)).viewTimeMax) > ((FP)(0)))
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						timeline = this;
						fP = TSMath.Min((value), ((((Timeline)(this)).viewTimeMax) - (FP.Half)));
						if (TraceRt.On)
						{
							fP2 = fP;
							timeline2 = timeline;
							num = 0;
							continue;
						}
						goto IL_0116;
					case 4:
						timeline2._viewTimeMin = fP2;
						return;
					case 0:
						{
							timeline = timeline2;
							fP = __TraceHelpers.W_FP((fP2), (ExprUtility.Multiply((105210449), (880683390))));
							goto IL_0116;
						}
						IL_0116:
						fP2 = fP;
						timeline2 = timeline;
						num = 4;
						continue;
					}
					break;
				}
				int num2 = 159407796;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
				goto IL_0056;
			}
		}

		public FP viewTimeMax
		{
			get
			{
				return _viewTimeMax;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0062;
				IL_0062:
				num = 0;
				goto IL_0008;
				IL_0008:
				Timeline timeline = default;
				FP fP = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 2:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (40481747));
						goto IL_00b7;
					case 0:
						timeline2 = this;
						fP2 = TSMath.Max((value), ((((Timeline)(this)).viewTimeMin) + (FP.Half)), (FP.Zero));
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 2;
							continue;
						}
						goto IL_00b7;
					case 1:
						{
							timeline._viewTimeMax = fP;
							return;
						}
						IL_00b7:
						fP = fP2;
						timeline = timeline2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 380496514;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0062;
			}
		}

		public FP playTimeMin
		{
			get
			{
				return _playTimeMin;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				Timeline timeline = default;
				FP fP = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 2:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Xor((-1847750004), (-1857485569))));
						goto IL_00bd;
					case 1:
						timeline2 = this;
						fP2 = TSMath.Clamp((value), (FP.Zero), (((Timeline)(this)).playTimeMax));
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 2;
							continue;
						}
						goto IL_00bd;
					case 3:
						{
							timeline._playTimeMin = fP;
							return;
						}
						IL_00bd:
						fP = fP2;
						timeline = timeline2;
						num = 3;
						continue;
					}
					break;
				}
				int num2 = 0x6BB826E4 ^ 1817041391;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
				goto IL_0029;
			}
		}

		public FP playTimeMax
		{
			get
			{
				return _playTimeMax;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				Timeline timeline = default;
				FP fP = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 1:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (279317672));
						goto IL_00b1;
					case 3:
						timeline2 = this;
						fP2 = TSMath.Clamp((value), (((Timeline)(this)).playTimeMin), (((Timeline)(this)).length));
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 1;
							continue;
						}
						goto IL_00b1;
					case 2:
						{
							timeline._playTimeMax = fP;
							return;
						}
						IL_00b1:
						fP = fP2;
						timeline = timeline2;
						num = 2;
						continue;
					}
					break;
				}
				int num2 = 136328093;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		public FP playbackSpeed
		{
			get
			{
				return _playbackSpeed;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_007f;
				IL_007f:
				num = 0;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 0:
						timeline2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 1;
							continue;
						}
						goto IL_0094;
					case 1:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (70180920));
						goto IL_0094;
					case 2:
						{
							timeline._playbackSpeed = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						timeline = timeline2;
						num = 2;
						continue;
					}
					break;
				}
				int num2 = 261482604;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
				goto IL_007f;
			}
		}

		public bool lockFrame
		{
			get
			{
				return _lockFrameUpdate;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0035;
				IL_0035:
				num = 1;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					case 1:
						timeline2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 0;
							continue;
						}
						goto IL_0074;
					case 0:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (37292505));
						goto IL_0074;
					case 3:
						{
							timeline._lockFrameUpdate = (byte)num2 != 0;
							return;
						}
						IL_0074:
						num2 = num3;
						timeline = timeline2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((242083222), (value ? 1 : 0));
				goto IL_0035;
			}
		}

		public PlayingDirection playingDirection
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					default:
						timeline2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (515005157));
						goto IL_004a;
					case 2:
						{
							timeline.<playingDirection>k__BackingField = (PlayingDirection)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						timeline = timeline2;
						num = 2;
						break;
					}
				}
			}
		}

		public WrapMode playingWrapMode
		{
			get
			{
				int num = 1;
				List<IDirectable> list = default;
				IWrapMode wrapMode = default;
				while (true)
				{
					List<IDirectable> list2;
					switch (num)
					{
					case 0:
						list2 = ((Timeline)(this)).directables;
						goto IL_0049;
					default:
						if (!viewClipsDeferred)
						{
							num = 0;
							break;
						}
						list2 = logicDirectables;
						goto IL_0049;
					case 2:
						{
							List<IDirectable>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_008d:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_0063;
										default:
											wrapMode = enumerator.Current as IWrapMode;
											if (wrapMode != null)
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											if (((IWrapMode)(wrapMode)).OverrideMode != _playingWrapMode)
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											return ((IWrapMode)(wrapMode)).OverrideMode;
										}
										goto IL_008d;
										continue;
										end_IL_0063:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							return 0 switch
							{
								_ => _playingWrapMode, 
							};
						}
						IL_0049:
						list = list2;
						num = 2;
						break;
					}
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					case 0:
						timeline2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 3;
							continue;
						}
						goto IL_0094;
					case 3:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1703344859), (722845359))));
						goto IL_0094;
					case 2:
						{
							timeline._playingWrapMode = (WrapMode)num2;
							return;
						}
						IL_0094:
						num2 = num3;
						timeline = timeline2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-682287965), (62798483))));
				goto IL_0020;
			}
		}

		public List<IDirectable> directables
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				List<IDirectable> list = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					List<IDirectable> list2;
					switch (num)
					{
					default:
						timeline2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							timeline = timeline2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						timeline2 = timeline;
						list2 = list;
						TraceRt.WO((list2), (268218023));
						goto IL_004b;
					case 1:
						{
							timeline.<directables>k__BackingField = list;
							return;
						}
						IL_004b:
						list = list2;
						timeline = timeline2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool isWillActive
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					default:
						timeline2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (201702326));
						goto IL_004a;
					case 0:
						{
							timeline.<isWillActive>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						timeline = timeline2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool isActive
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					default:
						timeline2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (430570067));
						goto IL_0050;
					case 0:
						{
							timeline.<isActive>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						timeline = timeline2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool isPaused
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				int num2 = default;
				Timeline timeline = default;
				while (true)
				{
					Timeline timeline2;
					int num3;
					switch (num)
					{
					default:
						timeline2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timeline = timeline2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						timeline2 = timeline;
						num3 = TraceRt.WI((num2), (310632720));
						goto IL_0050;
					case 2:
						{
							timeline.<isPaused>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						timeline = timeline2;
						num = 2;
						break;
					}
				}
			}
		}

		public FP previousTime
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Timeline timeline = default;
				FP fP = default;
				while (true)
				{
					Timeline timeline2;
					FP fP2;
					switch (num)
					{
					case 1:
						timeline2 = timeline;
						fP2 = __TraceHelpers.W_FP((fP), (148188284));
						goto IL_004a;
					default:
						timeline2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							timeline = timeline2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 0:
						{
							timeline.<previousTime>k__BackingField = fP;
							return;
						}
						IL_004a:
						fP = fP2;
						timeline = timeline2;
						num = 0;
						break;
					}
				}
			}
		}

		bool IDirector.isReSampleFrame => _isReSampleFrame;

		public IActor context
		{
			get
			{
				if (this == null)
				{
					return null;
				}
				return 0 switch
				{
					_ => _context, 
				};
			}
		}

		IEnumerable<IDirectable> IDirector.children => groups;

		public DirectorGroup directorGroup
		{
			get
			{
				int num = 4;
				Predicate<TimelineGroup> match = default;
				List<TimelineGroup> list = default;
				while (true)
				{
					List<TimelineGroup> list2;
					Predicate<TimelineGroup> predicate;
					switch (num)
					{
					case 1:
						list2 = groups;
						predicate = <>c.<>9__138_0;
						if (predicate == null)
						{
							match = predicate;
							list = list2;
							num = 3;
							break;
						}
						goto IL_00e8;
					default:
						if (groups.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 0;
							break;
						}
						goto IL_003c;
					case 2:
						return (DirectorGroup)groups[0];
					case 3:
						list2 = list;
						predicate = (<>c.<>9__138_0 = (TimelineGroup g) => g is DirectorGroup);
						goto IL_00e8;
					case 0:
						if (groups[0] is DirectorGroup)
						{
							num = 2;
							break;
						}
						goto IL_003c;
					case 5:
						{
							return list.Find(match) as DirectorGroup;
						}
						IL_00e8:
						match = predicate;
						list = list2;
						num = 5;
						break;
						IL_003c:
						num = 1;
						break;
					}
				}
			}
		}

		public static IPresentationCommandInvoker PlayCommandInvoker => ViewPlayInvoker.Instance;

		public static IPresentationCommandInvoker StopCommandInvoker => ViewStopInvoker.Instance;

		public void SetContextOnlyOwner(IActor e)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_009d;
			IL_009d:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			IActor actor = default;
			Timeline timeline = default;
			bool flag = default;
			TimelineGroup timelineGroup = default;
			while (true)
			{
				Timeline timeline2;
				IActor actor2;
				switch (num)
				{
				case 5:
					if (groups != null)
					{
						num = 3;
						continue;
					}
					return;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0112;
				case 0:
					if (num2 < groups.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					timeline2 = this;
					actor2 = e;
					if (TraceRt.On)
					{
						actor = actor2;
						timeline = timeline2;
						num = 7;
						continue;
					}
					goto IL_01ca;
				case 6:
					timeline._context = actor;
					if (_context != null)
					{
						num = 5;
						continue;
					}
					return;
				case 7:
					timeline2 = timeline;
					actor2 = actor;
					TraceRt.WO((actor2), (ExprUtility.Xor((-885387392), (-881358393))));
					goto IL_01ca;
				case 3:
					flag = (byte)(1) != 0;
					num2 = 0;
					goto IL_0112;
				case 1:
					timelineGroup = groups[num2];
					if (((TimelineGroup)(timelineGroup)).referenceMode == TimelineGroup.ActorReferenceMode.UseOriginal)
					{
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 9:
					flag = (byte)(0) != 0;
					((TimelineGroup)(timelineGroup)).actor = (IActor)(_context);
					goto IL_00b3;
				case 2:
					{
						if (timelineGroup is ActorGroup && flag)
						{
							num = 9;
							continue;
						}
						goto IL_00b3;
					}
					IL_01ca:
					actor = actor2;
					timeline = timeline2;
					num = 6;
					continue;
					IL_00b3:
					num = 8;
					continue;
					IL_0112:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((65456564));
			goto IL_009d;
		}

		public void SetContext(IActor e, bool bSetHost = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_01dd;
			IL_01dd:
			num = 3;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num2 = default;
			TimelineGroup timelineGroup = default;
			IActor actor3 = default;
			ActorGroup actorGroup = default;
			Timeline timeline2 = default;
			IActor actor2 = default;
			while (true)
			{
				Timeline timeline;
				IActor actor;
				switch (num)
				{
				case 12:
					flag = (byte)(1) != 0;
					num2 = 0;
					goto IL_0087;
				case 2:
					num2 += 1;
					goto IL_0087;
				case 4:
					timelineGroup = groups[num2];
					if (((TimelineGroup)(timelineGroup)).referenceMode == TimelineGroup.ActorReferenceMode.UseOriginal)
					{
						num = 1;
						continue;
					}
					goto IL_01a2;
				case 11:
					actor3 = ((IActor)(e)).GetOtherContext((((IActor)(((TimelineGroup)(timelineGroup)).actor)).ConfigId), ((((ActorGroup)(actorGroup)).bEnemy ? ((byte)1) : ((byte)0))) != 0, ((((ActorGroup)(actorGroup)).bGeneral ? ((byte)1) : ((byte)0))) != 0, (((ActorGroup)(actorGroup)).teamIdx));
					if (actor3 != null)
					{
						num = 10;
						continue;
					}
					goto IL_01a2;
				case 13:
					flag = (byte)(0) != 0;
					((TimelineGroup)(timelineGroup)).actor = (IActor)(_context);
					goto IL_01a2;
				case 1:
					if (timelineGroup is ActorGroup)
					{
						num = 0;
						continue;
					}
					goto IL_01a2;
				case 6:
					if (num2 < groups.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					timeline2._context = actor2;
					if (_context != null)
					{
						num = 14;
						continue;
					}
					return;
				case 10:
					((TimelineGroup)(actorGroup)).actor = (IActor)(actor3);
					if (bSetHost)
					{
						num = 8;
						continue;
					}
					goto IL_01a2;
				case 3:
					timeline = this;
					actor = e;
					if (TraceRt.On)
					{
						actor2 = actor;
						timeline2 = timeline;
						num = 9;
						continue;
					}
					goto IL_0280;
				case 8:
					((IActor)(actor3)).SetHost((((byte)(1))) != 0);
					goto IL_01a2;
				case 14:
					if (groups != null)
					{
						num = 12;
						continue;
					}
					return;
				case 9:
					timeline = timeline2;
					actor = actor2;
					TraceRt.WO((actor), (452539462));
					goto IL_0280;
				case 0:
					{
						actorGroup = timelineGroup as ActorGroup;
						num = ((!flag) ? 11 : 13);
						continue;
					}
					IL_0280:
					actor2 = actor;
					timeline2 = timeline;
					num = 5;
					continue;
					IL_0087:
					num = 6;
					continue;
					IL_01a2:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((200855138), (bSetHost ? 1 : 0));
			goto IL_01dd;
		}

		public void SetGraph(Graph g)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			Graph graph = default;
			Timeline timeline = default;
			while (true)
			{
				Timeline timeline2;
				Graph graph2;
				switch (num)
				{
				case 3:
					timeline2 = this;
					graph2 = g;
					if (TraceRt.On)
					{
						graph = graph2;
						timeline = timeline2;
						num = 0;
						continue;
					}
					goto IL_008c;
				case 0:
					timeline2 = timeline;
					graph2 = graph;
					TraceRt.WO((graph2), (ExprUtility.Add((697369400), (-478596633))));
					goto IL_008c;
				case 1:
					{
						timeline._graph = graph;
						return;
					}
					IL_008c:
					graph = graph2;
					timeline = timeline2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((186447065));
			goto IL_0020;
		}

		[LogTrackIgnore]
		private void AdvanceViewClock(FP deltaTime)
		{
			int num = 7;
			FP fP2 = default;
			Timeline timeline2 = default;
			Timeline timeline = default;
			FP fP = default;
			while (true)
			{
				Timeline timeline3;
				FP fP3;
				switch (num)
				{
				case 5:
					_currentViewTime = (_currentViewTime) + (deltaTime);
					return;
				case 2:
					if ((_currentViewTime) >= (viewLeadLimit))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					fP2 = (_currentViewTime) + (deltaTime);
					if (!(fP2) < (viewLeadLimit))
					{
						timeline2 = this;
						num = 0;
					}
					else
					{
						timeline2 = this;
						num = 6;
					}
					break;
				case 6:
					timeline3 = timeline2;
					fP3 = fP2;
					goto IL_0116;
				case 3:
					num = ((viewLeadLimit) <= (FP.Zero) ? 5 : 2);
					break;
				case 0:
					timeline3 = timeline2;
					fP3 = viewLeadLimit;
					goto IL_0116;
				default:
					if ((deltaTime) <= (FP.Zero))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					{
						timeline._currentViewTime = fP;
						return;
					}
					IL_0116:
					fP = fP3;
					timeline = timeline3;
					num = 4;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public unsafe void ViewUpdate(FP deltaTime)
		{
			List<IActionClip> list2 = default;
			TimelineTrack timelineTrack = default;
			List<TimelineTrack> list = default;
			int num4 = default;
			TimelineGroup timelineGroup = default;
			int num3 = default;
			ActionClip actionClip = default;
			int num2 = default;
			FP fP = default;
			AActionClipHandler aActionClipHandler = default;
						goto __obf_state_14_default;
			__obf_state_14_8:
				list2 = ((TimelineTrack)(timelineTrack)).clips;
				if (list2 != null)
				{
					goto __obf_state_14_0;
				}
				goto IL_0087;
			__obf_state_14_18:
				timelineTrack = list[num4];
				if (timelineTrack != null)
				{
					goto __obf_state_14_8;
				}
				goto IL_0087;
			__obf_state_14_13:
				num4 = ExprUtility.Add((num4), (1));
				goto IL_009f;
			__obf_state_14_6:
				timelineGroup = groups[num3];
				if (timelineGroup != null)
				{
					goto __obf_state_14_15;
				}
				goto IL_00e2;
			__obf_state_14_7:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_023a;
			__obf_state_14_15:
				list = ((TimelineGroup)(timelineGroup)).tracks;
				if (list != null)
				{
					goto __obf_state_14_20;
				}
				goto IL_00e2;
			__obf_state_14_4:
				if ((_viewLogicTime) < (((ActionClip)(actionClip)).endTime))
				{
					goto __obf_state_14_12;
				}
				goto IL_0246;
			__obf_state_14_20:
				num4 = 0;
				goto IL_009f;
			__obf_state_14_11:
				if ((_viewLogicTime) >= (((ActionClip)(actionClip)).startTime))
				{
					goto __obf_state_14_4;
				}
				goto IL_0246;
			__obf_state_14_1:
				actionClip = list2[num2] as ActionClip;
				if (actionClip != null)
				{
					goto __obf_state_14_11;
				}
				goto IL_0246;
			__obf_state_14_12:
				if (((ActionClip)(actionClip)).isValid)
				{
					goto __obf_state_14_17;
				}
				goto IL_0246;
			__obf_state_14_3:
				fP = (_currentViewTime) - (((ActionClip)(actionClip)).startTime);
				((ActionClip)(actionClip)).OnViewUpdate((fP));
				if (((ActionClip)(actionClip)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
				{
					goto __obf_state_14_10;
				}
				goto IL_0246;
			__obf_state_14_16:
				if (num3 >= groups.Count)
				{
					return;
				}
				goto __obf_state_14_6;
			__obf_state_14_10:
				((AActionClipHandler)(aActionClipHandler)).OnViewUpdate((ActionClip)(actionClip), (fP));
				goto IL_0246;
			__obf_state_14_9:
				if (num2 < list2.Count)
				{
					goto __obf_state_14_1;
				}
				goto IL_0087;
			__obf_state_14_0:
				num2 = 0;
				goto IL_02de;
			__obf_state_14_default:
				((Timeline)(this)).SampleDeferredViewClips();
				((Timeline)(this)).AdvanceViewClock((deltaTime));
				if (groups != null)
				{
					goto __obf_state_14_7;
				}
				return;
			__obf_state_14_5:
				if (num4 < list.Count)
				{
					goto __obf_state_14_18;
				}
				goto IL_00e2;
			__obf_state_14_14:
				num3 += 1;
				goto IL_023a;
			__obf_state_14_17:
				if (!actionClip.viewSeekSkipped)
				{
					goto __obf_state_14_3;
				}
				goto IL_0246;
			__obf_state_14_19:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02de;
				}
			IL_0087:
				goto __obf_state_14_13;
			IL_02de:
				goto __obf_state_14_9;
			IL_023a:
				goto __obf_state_14_16;
			IL_00e2:
				goto __obf_state_14_14;
			IL_009f:
				goto __obf_state_14_5;
			IL_0246:
				goto __obf_state_14_19;


		}

		public IEnumerable<IActor> GetAffectedActors()
		{
			int num = 0;
			IEnumerable<ActorGroup> enumerable = default;
			Func<ActorGroup, IActor> func = default;
			while (true)
			{
				IEnumerable<ActorGroup> enumerable2;
				Func<ActorGroup, IActor> func2;
				switch (num)
				{
				case 1:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__141_0 = (ActorGroup g) => ((TimelineGroup)(g)).actor);
					goto IL_0061;
				default:
					enumerable2 = ((IEnumerable)(groups)).OfType<ActorGroup>();
					func2 = <>c.<>9__141_0;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 1;
						break;
					}
					goto IL_0061;
				case 2:
					{
						return ((IEnumerable<ActorGroup>)(enumerable)).Select((Func<ActorGroup, IActor>)(func));
					}
					IL_0061:
					func = func2;
					enumerable = enumerable2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAsync>d__142))]
		public unsafe ETTask PlayAsync()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<PlayAsync>d__142 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Timeline.<PlayAsync>d__142*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Add((-1872653417), (1930345245))));
			goto IL_0041;
		}

		public void Play()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).Play(((FP)(0)));
				return;
			}
			TraceRt.E0((263645028));
			goto IL_003a;
		}

		public void Play(FP startTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Timeline)(this)).Play((startTime), (((Timeline)(this)).length), (Timeline.WrapMode)((int)((Timeline)(this)).defaultWrapMode), (Timeline.PlayingDirection)(ExprUtility.Multiply((-1691519837), (0))));
				return;
			}
			int num2 = 432181001;
			long serializedValue = startTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0029;
		}

		public unsafe void Play(FP startTime, FP endTime, WrapMode wrapMode = WrapMode.Once, PlayingDirection playDirection = PlayingDirection.Forwards)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_0161;
			IL_0161:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)("End Time must be greater than Start Time."));
					return;
				case 5:
					((Timeline)(this)).currentTime = (((Timeline)(this)).playTimeMax);
					goto IL_005f;
				case 6:
					Log.Warning((string)("Cutscene is already Running."));
					return;
				case 11:
					((Timeline)(this)).currentTime = (((Timeline)(this)).playTimeMin);
					goto IL_006f;
				case 13:
					if ((((Timeline)(this)).currentTime) >= (((Timeline)(this)).playTimeMax))
					{
						num = 11;
						continue;
					}
					goto IL_006f;
				case 14:
					num = (((Timeline)(this)).isPaused ? 2 : 8);
					continue;
				case 3:
					if ((startTime) > (endTime))
					{
						num = 7;
						continue;
					}
					goto IL_0236;
				case 4:
					((Timeline)(this)).previousTime = ((FP)(ExprUtility.Multiply((-1691519837), (0))));
					((Timeline)(this)).playTimeMin = ((FP)(0));
					((Timeline)(this)).playTimeMax = (endTime);
					((Timeline)(this)).playTimeMin = (startTime);
					((Timeline)(this)).currentTime = (startTime);
					((Timeline)(this)).playingWrapMode = (Timeline.WrapMode)((int)wrapMode);
					((Timeline)(this)).playingDirection = (Timeline.PlayingDirection)((int)playDirection);
					if (playDirection == PlayingDirection.Forwards)
					{
						num = 13;
						continue;
					}
					goto IL_006f;
				case 8:
					num = ((!((Timeline)(this)).isActive) ? 4 : 6);
					continue;
				case 9:
					if (playDirection == (PlayingDirection)(1))
					{
						num = 0;
						continue;
					}
					goto IL_005f;
				case 0:
					if ((((Timeline)(this)).currentTime) <= (((Timeline)(this)).playTimeMin))
					{
						num = 5;
						continue;
					}
					goto IL_005f;
				case 2:
					Log.Warning((string)("Play called on a Paused cutscene. Cutscene will now resume instead."));
					((Timeline)(this)).playingDirection = (Timeline.PlayingDirection)((int)playDirection);
					((Timeline)(this)).Resume((((byte)(0))) != 0);
					return;
				case 7:
					if (playDirection != (PlayingDirection)(1))
					{
						num = 1;
						continue;
					}
					goto IL_0236;
				case 12:
					{
						((Timeline)(this)).isWillActive = (((byte)(0))) != 0;
						((Timeline)(this)).isActive = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((Timeline)(this)).isPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewPlayInvoker.Instance), (this), (null), (0));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
						((Timeline)(this)).NotifyLifecycle((Timeline.Lifecycle)(3));
						((Timeline)(this)).Sample();
						return;
					}
					IL_005f:
					num = 12;
					continue;
					IL_006f:
					num = 9;
					continue;
					IL_0236:
					num = 14;
					continue;
				}
				break;
			}
			int num2 = 338163928;
			long serializedValue = startTime._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = endTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0161;
		}

		public void Stop()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).Stop((Timeline.StopMode)((int)((Timeline)(this)).defaultStopMode));
				return;
			}
			TraceRt.E0((320323182));
			goto IL_0021;
		}

		public unsafe void Stop(StopMode stopMode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_0008;
			}
			goto IL_025f;
			IL_025f:
			num = 7;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			bool flag = default;
			Timeline timeline6 = default;
			int num6 = default;
			int num4 = default;
			Timeline timeline4 = default;
			Timeline timeline = default;
			object obj = default;
			while (true)
			{
				Timeline timeline5;
				int num5;
				Timeline timeline3;
				int num3;
				Timeline timeline2;
				object obj2;
				switch (num)
				{
				case 10:
					if (groups[num2] is ActorGroup)
					{
						num = ((!flag) ? 1 : 0);
						continue;
					}
					goto IL_0306;
				case 14:
					timeline6.isStart = (byte)num6 != 0;
					if (!((Timeline)(this)).isActive)
					{
						return;
					}
					num = 2;
					continue;
				case 12:
					timeline5 = timeline6;
					num5 = TraceRt.WI((num6), (404716800));
					goto IL_03ad;
				case 2:
				{
					((Timeline)(this)).isActive = (((byte)(0))) != 0;
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewStopInvoker.Instance), (this), (null), (0));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
					flag = (byte)(1) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006a;
				}
				case 11:
					timeline3 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						timeline4 = timeline3;
						num = 8;
						continue;
					}
					goto IL_038f;
				case 7:
					if (!Threader.applicationIsPlaying)
					{
						num = 11;
						continue;
					}
					goto IL_0254;
				case 5:
					((Timeline)(this)).isWillActive = (((byte)(0))) != 0;
					((Timeline)(this)).isPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					timeline5 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						timeline6 = timeline5;
						num = 12;
						continue;
					}
					goto IL_03ad;
				case 9:
					timeline2 = timeline;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Xor((2001344108), (1956990527))));
					goto IL_03cb;
				case 4:
					num = ((num2 >= groups.Count) ? 3 : 13);
					continue;
				case 17:
					timeline4.isStart = (byte)num4 != 0;
					goto IL_0254;
				case 8:
					timeline3 = timeline4;
					num3 = TraceRt.WI((num4), (128366837));
					goto IL_038f;
				case 0:
					flag = (byte)(0) != 0;
					goto IL_0306;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006a;
				case 3:
					((Timeline)(this)).NotifyLifecycle((Timeline.Lifecycle)(2));
					((ETTask)(tcs)).SetResult();
					timeline2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						timeline = timeline2;
						num = 9;
						continue;
					}
					goto IL_03cb;
				case 13:
					if (((TimelineGroup)(groups[num2])).referenceMode == TimelineGroup.ActorReferenceMode.UseOriginal)
					{
						num = 10;
						continue;
					}
					goto IL_0306;
				case 1:
					((IActor)(((TimelineGroup)(groups[num2])).actor)).SetHost((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0306;
				case 6:
					{
						timeline.tcs = (ETTask)obj;
						return;
					}
					IL_006a:
					num = 4;
					continue;
					IL_03ad:
					num6 = num5;
					timeline6 = timeline5;
					num = 14;
					continue;
					IL_03cb:
					obj = obj2;
					timeline = timeline2;
					num = 6;
					continue;
					IL_0306:
					num = 15;
					continue;
					IL_0254:
					num = 5;
					continue;
					IL_038f:
					num4 = num3;
					timeline4 = timeline3;
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1053956246), (-650754229))));
			goto IL_025f;
		}

		public void PlayReverse()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).PlayReverse(((FP)(0)), (((Timeline)(this)).length));
				return;
			}
			TraceRt.E0((263161344));
			goto IL_0032;
		}

		public void PlayReverse(FP startTime, FP endTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).Play((startTime), (endTime), (Timeline.WrapMode)(ExprUtility.Multiply((-1691519837), (0))), (Timeline.PlayingDirection)(ExprUtility.Xor((-2097817526), (-2097817525))));
				return;
			}
			int num2 = 484359878;
			long serializedValue = startTime._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = endTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0067;
		}

		public unsafe void Pause(bool inEditor = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Timeline timeline3 = default;
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 4:
					timeline2 = timeline3;
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0087;
				case 0:
					if (!inEditor)
					{
						timeline3 = this;
						num = 4;
					}
					else
					{
						timeline3 = this;
						num = 1;
					}
					continue;
				case 1:
					timeline2 = timeline3;
					num3 = 5;
					goto IL_0087;
				case 2:
					{
						((Timeline)(timeline)).NotifyLifecycle((Timeline.Lifecycle)(num2));
						((Timeline)(this)).isPaused = (((byte)(1))) != 0;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewPausedInvoker.Instance), (this), (null), (ExprUtility.Xor((-2097817526), (-2097817525))));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0087:
					num2 = num3;
					timeline = timeline2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((195948419), (inEditor ? 1 : 0));
			goto IL_006d;
		}

		public unsafe void Resume(bool inEditor = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0032;
			IL_0032:
			num = 3;
			goto IL_000b;
			IL_000b:
			Timeline timeline3 = default;
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 1:
					timeline2 = timeline3;
					num3 = 6;
					goto IL_00db;
				case 3:
				{
					((Timeline)(this)).isPaused = (((byte)(0))) != 0;
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewPausedInvoker.Instance), (this), (null), (0));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
					if (!inEditor)
					{
						timeline3 = this;
						num = 1;
					}
					else
					{
						timeline3 = this;
						num = 2;
					}
					continue;
				}
				case 2:
					timeline2 = timeline3;
					num3 = 7;
					goto IL_00db;
				case 4:
					{
						((Timeline)(timeline)).NotifyLifecycle((Timeline.Lifecycle)(num2));
						return;
					}
					IL_00db:
					num2 = num3;
					timeline = timeline2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((43369532), (inEditor ? 1 : 0));
			goto IL_0032;
		}

		public void SampleAll()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Timeline)(this)).PreSample();
				((Timeline)(this)).Sample();
				return;
			}
			TraceRt.E0((373138537));
			goto IL_0029;
		}

		public void SampleAll(FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).PreSample((time));
				((Timeline)(this)).Sample((time));
				return;
			}
			int num2 = 68455266;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0021;
		}

		public void PreSample()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Timeline)(this)).PreSample((((Timeline)(this)).currentTime));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((2125582317), (768351679))));
			goto IL_0038;
		}

		public void PreSample(FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_012d;
			IL_012d:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((((Timeline)(this)).previousTime) == ((FP)(0)))
					{
						num = 8;
						continue;
					}
					goto IL_016a;
				case 4:
					if (preSampleTimePointers != null)
					{
						num = 0;
						continue;
					}
					goto IL_0419;
				case 0:
					if ((time) >= (((Timeline)(this)).previousTime))
					{
						num = 1;
						continue;
					}
					goto IL_02c9;
				case 1:
					num2 = 0;
					goto IL_02d4;
				case 5:
					if (!preInitialized)
					{
						num = 6;
						continue;
					}
					goto IL_016a;
				case 8:
					if (!isStart)
					{
						num = 3;
						continue;
					}
					goto IL_016a;
				case 6:
					if ((time) >= ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 7;
						continue;
					}
					goto IL_016a;
				case 3:
					((Timeline)(this)).InitializeTimePointers();
					goto IL_016a;
				case 2:
					{
						if (((IDirectable)(((IDirectableTimePointer)(preSampleTimePointers[num2])).target)).isActive)
						{
							try
							{
								switch (0)
								{
								default:
									((IDirectableTimePointer)(preSampleTimePointers[num2])).TriggerForward((time), (((Timeline)(this)).previousTime));
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
									Log.Error((Exception)(ex));
									break;
								}
							}
						}
						num = 1;
						goto IL_0249;
					}
					IL_02c9:
					num = 2;
					goto IL_0249;
					IL_02ff:
					if (num2 < preSampleTimePointers.Count)
					{
						num = 2;
						continue;
					}
					goto IL_02c9;
					IL_0456:
					num = 2;
					goto IL_0394;
					IL_02ac:
					num3 = preSampleTimePointers.Count - (1);
					goto IL_0456;
					IL_027d:
					if (((IDirectable)(((IDirectableTimePointer)(preSampleTimePointers[num3])).target)).isActive)
					{
						try
						{
							switch (0)
							{
							default:
								((IDirectableTimePointer)(preSampleTimePointers[num3])).TriggerBackward((time), (((Timeline)(this)).previousTime));
								break;
							}
						}
						catch (Exception ex2)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex2));
								break;
							}
						}
					}
					num = 1;
					goto IL_0394;
					IL_016a:
					num = 4;
					continue;
					IL_0419:
					num = 4;
					goto IL_0394;
					IL_0394:
					while (true)
					{
						switch (num)
						{
						case 3:
							if (((IDirectable)(((IDirectableTimePointer)(preSampleUnsortedStartTimePointers[num4])).target)).isActive)
							{
								try
								{
									switch (0)
									{
									default:
										((IDirectableTimePointer)(preSampleUnsortedStartTimePointers[num4])).Update((time), (((Timeline)(this)).previousTime));
										break;
									}
								}
								catch (Exception ex3)
								{
									switch (0)
									{
									default:
										Log.Error((Exception)(ex3));
										break;
									}
								}
							}
							num = 0;
							goto IL_04d2;
						case 2:
							goto IL_03f2;
						case 4:
							if (preSampleUnsortedStartTimePointers != null)
							{
								num = 0;
								continue;
							}
							return;
						case 0:
							{
								num4 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_04e2;
							}
							IL_04d2:
							switch (num)
							{
							case 1:
								break;
							default:
								goto IL_04fd;
							}
							if (num4 < preSampleUnsortedStartTimePointers.Count)
							{
								num = 3;
								continue;
							}
							return;
							IL_04e2:
							num = 1;
							goto IL_04d2;
							IL_04fd:
							num4 += 1;
							goto IL_04e2;
						}
						break;
					}
					num3 -= 1;
					goto IL_0456;
					IL_03f2:
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						goto IL_0249;
					}
					goto IL_0419;
					IL_02d4:
					num = 3;
					goto IL_0249;
					IL_0249:
					while (true)
					{
						switch (num)
						{
						case 0:
							goto IL_027d;
						case 4:
							goto IL_02ac;
						case 2:
							goto IL_02df;
						case 3:
							goto IL_02ff;
						}
						break;
						IL_02df:
						if ((time) < (((Timeline)(this)).previousTime))
						{
							num = 4;
							continue;
						}
						goto IL_0419;
					}
					num2 += 1;
					goto IL_02d4;
				}
				break;
			}
			int num5 = 99959192;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num5), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_012d;
		}

		public void Sample()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).Sample((((Timeline)(this)).currentTime));
				return;
			}
			TraceRt.E0((236380200));
			goto IL_0040;
		}

		public unsafe void Sample(FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_02ed;
			IL_02ed:
			num = 7;
			goto IL_000b;
			IL_000b:
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 4:
					if ((((Timeline)(this)).currentTime) >= ((FP)(0)))
					{
						num = 8;
						continue;
					}
					goto IL_03da;
				case 12:
					if ((((Timeline)(this)).previousTime) == (((Timeline)(this)).length))
					{
						goto IL_00cd;
					}
					goto IL_03da;
				case 7:
				{
					((Timeline)(this)).currentTime = (time);
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewSampleInvoker.Instance), (this), (null), (((FP*)((nint)(&time)))->RawValue));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((((Timeline)(this)).currentTime) == (((Timeline)(this)).length))
					{
						num = 15;
						continue;
					}
					goto IL_02e2;
				}
				case 14:
					if (!(((Timeline)(this)).currentTime) == ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 13;
						continue;
					}
					goto IL_0319;
				case 11:
					timeline2 = timeline;
					num3 = TraceRt.WI((num2), (427639966));
					goto IL_03fd;
				case 5:
					if (timePointers != null)
					{
						num = 9;
						continue;
					}
					goto IL_02f8;
				case 0:
					if (!(((Timeline)(this)).previousTime) == ((FP)(0)))
					{
						num = 12;
						continue;
					}
					goto IL_00cd;
				case 15:
					if ((((Timeline)(this)).previousTime) == (((Timeline)(this)).currentTime))
					{
						return;
					}
					goto IL_02e2;
				case 18:
					timeline2 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline2;
						num = 11;
						continue;
					}
					goto IL_03fd;
				case 6:
					((Timeline)(this)).OnSampleEnded();
					goto IL_03c4;
				case 13:
					if ((((Timeline)(this)).currentTime) == (((Timeline)(this)).length))
					{
						goto IL_0319;
					}
					goto IL_03c4;
				case 1:
					timeline.isStart = (byte)num2 != 0;
					((Timeline)(this)).OnSampleStarted();
					goto IL_03da;
				case 9:
					((Timeline)(this)).Internal_SamplePointers((((Timeline)(this)).currentTime), (((Timeline)(this)).previousTime));
					goto IL_02f8;
				case 17:
					if ((((Timeline)(this)).previousTime) < (((Timeline)(this)).length))
					{
						num = 6;
						continue;
					}
					goto IL_03c4;
				case 2:
					if (!isStart)
					{
						num = 18;
						continue;
					}
					goto IL_03da;
				case 16:
					if ((((Timeline)(this)).previousTime) > ((FP)(0)))
					{
						num = 17;
						continue;
					}
					goto IL_03c4;
				case 8:
					if ((((Timeline)(this)).currentTime) < (((Timeline)(this)).length))
					{
						num = 0;
						continue;
					}
					goto IL_03da;
				case 3:
					{
						((Timeline)(this)).previousTime = (((Timeline)(this)).currentTime);
						return;
					}
					IL_0319:
					num = 16;
					continue;
					IL_03da:
					num = 5;
					continue;
					IL_03c4:
					num = 3;
					continue;
					IL_02e2:
					num = 4;
					continue;
					IL_00cd:
					num = 2;
					continue;
					IL_02f8:
					num = 14;
					continue;
					IL_03fd:
					num2 = num3;
					timeline = timeline2;
					num = 1;
					continue;
				}
				break;
			}
			int num4 = 82986405;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num4), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_02ed;
		}

		public unsafe void ResetPointers()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Timeline.ResetPointerTriggers((List<IDirectableTimePointer>)(preSampleTimePointers));
				Timeline.ResetPointerTriggers((List<IDirectableTimePointer>)(timePointers));
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewResetTriggersInvoker.Instance), (this), (null), (ExprUtility.Multiply((-1691519837), (0))));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
				return;
			}
			}
			TraceRt.E0((468871133));
			goto IL_002f;
		}

		private static void ResetPointerTriggers(List<IDirectableTimePointer> pointers)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= pointers.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					num2 = 0;
					goto IL_0085;
				case 1:
					if (pointers == null)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					{
						((IDirectableTimePointer)(pointers[num2])).triggered = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						num2 += 1;
						goto IL_0085;
					}
					IL_0085:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-568159533), (1561524371))));
			goto IL_0055;
		}

		private bool SkipSampleOutsideEditMode(IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (byte)(0) != 0;
			}
			TraceRt.E0((1618786366 ^ 0x73B5A98B));
			goto IL_0037;
		}

		private void SampleEditorPausedViewClips()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0107;
			IL_0107:
			num = 2;
			goto IL_000b;
			IL_000b:
			Timeline timeline3 = default;
			FP fP5 = default;
			FP fP2 = default;
			FP fP = default;
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				Timeline timeline2;
				FP fP4;
				Timeline timeline4;
				int num3;
				switch (num)
				{
				case 3:
					timeline2 = timeline3;
					fP4 = __TraceHelpers.W_FP((fP5), (177778780));
					goto IL_0175;
				case 5:
				{
					FP fP3 = fP2;
					((Timeline)(this)).SampleDeferredPointerRange((List<IDirectableTimePointer>)(viewPreSampleTimePointers), (List<IDirectableTimePointer>)(viewPreSampleUnsortedStartTimePointers), (fP), (fP3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Timeline)(this)).SampleDeferredPointerRange((List<IDirectableTimePointer>)(viewTimePointers), (List<IDirectableTimePointer>)(viewUnsortedStartTimePointers), (fP), (fP3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					timeline2 = this;
					fP4 = fP;
					if (TraceRt.On)
					{
						fP5 = fP4;
						timeline3 = timeline2;
						num = 3;
						continue;
					}
					goto IL_0175;
				}
				case 4:
					timeline4 = timeline;
					num3 = TraceRt.WI((num2), (115353817));
					goto IL_0193;
				case 1:
					timeline3.previousViewSampleTime = fP5;
					timeline4 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline4;
						num = 4;
						continue;
					}
					goto IL_0193;
				case 2:
					((Timeline)(this)).EnsureDeferredViewPointers();
					fP = _viewLogicTime;
					fP2 = ((!viewSampled) ? fP : previousViewSampleTime);
					num = 5;
					continue;
				case 6:
					{
						timeline.viewSampled = (byte)num2 != 0;
						return;
					}
					IL_0175:
					fP5 = fP4;
					timeline3 = timeline2;
					num = 1;
					continue;
					IL_0193:
					num2 = num3;
					timeline = timeline4;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((503209467));
			goto IL_0107;
		}

		private void Internal_SamplePointers(FP currentTime, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0087;
			IL_0087:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((currentTime) >= (previousTime))
					{
						goto IL_007f;
					}
					goto IL_01eb;
				case 1:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0219;
					}
					IL_01eb:
					num = 2;
					goto IL_0181;
					IL_0181:
					while (true)
					{
						switch (num)
						{
						case 1:
							num3 = ExprUtility.Subtract((timePointers.Count), (1));
							goto IL_032a;
						case 3:
							goto IL_01d8;
						case 2:
							{
								if ((currentTime) < (previousTime))
								{
									num = 1;
									continue;
								}
								goto IL_0332;
							}
							IL_0332:
							num = 3;
							goto IL_02f6;
							IL_032a:
							num = 0;
							goto IL_02f6;
							IL_02f6:
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								case 3:
									if (unsortedStartTimePointers != null)
									{
										num = 1;
										continue;
									}
									return;
								default:
									goto end_IL_02f6;
								case 1:
								{
									int num4 = 0;
									while (true)
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (num4 >= unsortedStartTimePointers.Count)
												{
													return;
												}
												try
												{
													num = 2;
													while (true)
													{
														switch (num)
														{
														default:
															if (((IDirectable)(((IDirectableTimePointer)(unsortedStartTimePointers[num4])).target)).isActive)
															{
																num = 0;
																continue;
															}
															break;
														case 0:
															if (((Timeline)(this)).SkipSampleOutsideEditMode((IDirectable)(((IDirectableTimePointer)(unsortedStartTimePointers[num4])).target)))
															{
																break;
															}
															num = 1;
															continue;
														case 1:
															((IDirectableTimePointer)(unsortedStartTimePointers[num4])).Update((currentTime), (previousTime));
															break;
														}
														break;
													}
												}
												catch (Exception ex)
												{
													switch (0)
													{
													default:
														Log.Error((Exception)(ex));
														break;
													}
												}
												num = 1;
												continue;
											}
											break;
										}
										num4 = ExprUtility.Add((num4), (1));
									}
								}
								}
								if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
								{
									try
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											default:
												if (((IDirectable)(((IDirectableTimePointer)(timePointers[num3])).target)).isActive)
												{
													num = 0;
													continue;
												}
												break;
											case 0:
												if (((Timeline)(this)).SkipSampleOutsideEditMode((IDirectable)(((IDirectableTimePointer)(timePointers[num3])).target)))
												{
													break;
												}
												num = 2;
												continue;
											case 2:
												((IDirectableTimePointer)(timePointers[num3])).TriggerBackward((currentTime), (previousTime));
												break;
											}
											break;
										}
									}
									catch (Exception ex2)
									{
										switch (0)
										{
										default:
											Log.Error((Exception)(ex2));
											break;
										}
									}
									num = 2;
									continue;
								}
								goto IL_0332;
								continue;
								end_IL_02f6:
								break;
							}
							num3 -= 1;
							goto IL_032a;
						}
						break;
						IL_01d8:
						if (num2 < timePointers.Count)
						{
							try
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										if (!((IDirectable)(((IDirectableTimePointer)(timePointers[num2])).target)).isActive)
										{
											break;
										}
										num = 0;
										continue;
									case 0:
										if (!((Timeline)(this)).SkipSampleOutsideEditMode((IDirectable)(((IDirectableTimePointer)(timePointers[num2])).target)))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										((IDirectableTimePointer)(timePointers[num2])).TriggerForward((currentTime), (previousTime));
										break;
									}
									break;
								}
							}
							catch (Exception ex3)
							{
								switch (0)
								{
								default:
									Log.Error((Exception)(ex3));
									break;
								}
							}
							num = 0;
							continue;
						}
						goto IL_01eb;
					}
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0219;
					IL_0219:
					num = 3;
					goto IL_0181;
				}
				break;
				IL_007f:
				num = 1;
			}
			int num5 = 0xAB91BB3 ^ 303481027;
			long serializedValue = currentTime._serializedValue;
			int num6 = (int)ExprUtility.Xor((serializedValue), (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num5), (num6), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0087;
		}

		public void ReSample()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0088;
			IL_0088:
			num = 2;
			goto IL_0008;
			IL_0008:
			Timeline timeline2 = default;
			int num3 = default;
			Timeline timeline4 = default;
			int num5 = default;
			while (true)
			{
				Timeline timeline;
				int num2;
				Timeline timeline3;
				int num4;
				switch (num)
				{
				case 4:
					timeline = timeline2;
					num2 = TraceRt.WI((num3), (280450068));
					goto IL_0237;
				case 3:
					if (timePointers != null)
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					timeline4._isReSampleFrame = (byte)num5 != 0;
					return;
				case 2:
					if (!Threader.applicationIsPlaying)
					{
						num = 9;
						continue;
					}
					return;
				case 8:
					timeline3 = timeline4;
					num4 = TraceRt.WI((num5), (340998299));
					goto IL_0252;
				case 5:
					timeline = this;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						timeline2 = timeline;
						num = 4;
						continue;
					}
					goto IL_0237;
				case 0:
					if ((((Timeline)(this)).currentTime) < (((Timeline)(this)).length))
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					timeline2._isReSampleFrame = (byte)num3 != 0;
					((Timeline)(this)).Internal_SamplePointers(((FP)(0)), (((Timeline)(this)).currentTime));
					((Timeline)(this)).previousTime = ((FP)(0));
					((Timeline)(this)).Internal_SamplePointers((((Timeline)(this)).currentTime), ((FP)(0)));
					((Timeline)(this)).previousTime = (((Timeline)(this)).currentTime);
					timeline3 = this;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						timeline4 = timeline3;
						num = 8;
						continue;
					}
					goto IL_0252;
				case 9:
					{
						if ((((Timeline)(this)).currentTime) > ((FP)(0)))
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0237:
					num3 = num2;
					timeline2 = timeline;
					num = 7;
					continue;
					IL_0252:
					num5 = num4;
					timeline4 = timeline3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((536325977));
			goto IL_0088;
		}

		public void Validate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_006f;
			IL_006f:
			num = 1;
			goto IL_000c;
			IL_000c:
			Timeline timeline = default;
			List<IDirectable> list7 = default;
			Action<Timeline> action2 = default;
			Action<Timeline> action3 = default;
			List<IDirectable> list8 = default;
			Timeline timeline2 = default;
			IDirectable current = default;
			IDirectable directable = default;
			List<IDirectable> list = default;
			IEnumerable<IDirectable> enumerable = default;
			IDirectable current2 = default;
			IDirectable directable2 = default;
			List<IDirectable> list2 = default;
			IEnumerable<IDirectable> enumerable2 = default;
			IDirectable current3 = default;
			IDirectable directable3 = default;
			List<IDirectable> list3 = default;
			Action<Timeline> action = default;
			while (true)
			{
				Timeline timeline3;
				List<IDirectable> list9;
				Timeline timeline4;
				List<IDirectable> list10;
				switch (num)
				{
				case 12:
					timeline.viewDirectables = list7;
					num = ((groups == null) ? 3 : 7);
					continue;
				case 13:
					action2(this);
					return;
				case 7:
					num = (viewClipsDeferred ? 9 : 0);
					continue;
				case 10:
					action3(this);
					return;
				case 11:
					timeline3 = timeline;
					list9 = list7;
					TraceRt.WO((list9), (529025401));
					goto IL_01d6;
				case 9:
				{
					((Timeline)(this)).BindBattleLayout();
					((Timeline)(this)).ValidateBoundDirectables((List<IDirectable>)(logicDirectables));
					Action<Timeline> afterValidate3 = AfterValidate;
					if (afterValidate3 == null)
					{
						action3 = afterValidate3;
						num = 8;
					}
					else
					{
						action3 = afterValidate3;
						num = 10;
					}
					continue;
				}
				case 1:
					((Timeline)(this)).directables = (List<IDirectable>)(new List<IDirectable>());
					timeline4 = this;
					list10 = new List<IDirectable>();
					if (TraceRt.On)
					{
						list8 = list10;
						timeline2 = timeline4;
						num = 4;
						continue;
					}
					goto IL_01b6;
				case 4:
					timeline4 = timeline2;
					list10 = list8;
					TraceRt.WO((list10), (247844319));
					goto IL_01b6;
				case 3:
				{
					Action<Timeline> afterValidate2 = AfterValidate;
					if (afterValidate2 == null)
					{
						action2 = afterValidate2;
						num = 6;
					}
					else
					{
						action2 = afterValidate2;
						num = 13;
					}
					continue;
				}
				case 8:
					return;
				case 2:
					timeline2.logicDirectables = list8;
					timeline3 = this;
					list9 = new List<IDirectable>();
					if (TraceRt.On)
					{
						list7 = list9;
						timeline = timeline3;
						num = 11;
						continue;
					}
					goto IL_01d6;
				case 6:
					return;
				case 0:
					{
						List<TimelineGroup>.Enumerator enumerator = groups.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										List<IDirectable> list6;
										IDirectable directable6;
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											list6 = ((Timeline)(this)).directables;
											directable6 = current;
											if (TraceRt.On)
											{
												directable = directable6;
												list = list6;
												num = 2;
												continue;
											}
											goto IL_02b0;
										case 2:
											list6 = list;
											directable6 = directable;
											TraceRt.WS((312843931));
											goto IL_02b0;
										case 3:
											{
												list.Add(directable);
												try
												{
													switch (0)
													{
													default:
														((IDirectable)(current)).Validate((IDirector)(this), (IDirectable)(null));
														break;
													}
												}
												catch (Exception ex)
												{
													switch (0)
													{
													default:
														Log.Error((Exception)(ex));
														break;
													}
												}
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														enumerable = ((IDirectable)(current)).children;
														if (enumerable != null)
														{
															goto IL_033c;
														}
														break;
													case 0:
													{
														using (IEnumerator<IDirectable> enumerator2 = enumerable.GetEnumerator())
														{
															while (true)
															{
																switch (0)
																{
																default:
																	if (!enumerator2.MoveNext())
																	{
																		break;
																	}
																	num = 1;
																	while (true)
																	{
																		List<IDirectable> list5;
																		IDirectable directable5;
																		switch (num)
																		{
																		case 0:
																			list5 = ((Timeline)(this)).directables;
																			directable5 = current2;
																			if (TraceRt.On)
																			{
																				directable2 = directable5;
																				list2 = list5;
																				num = 2;
																				continue;
																			}
																			goto IL_03fd;
																		default:
																			current2 = enumerator2.Current;
																			if (current2 != null)
																			{
																				num = 0;
																				continue;
																			}
																			break;
																		case 2:
																			list5 = list2;
																			directable5 = directable2;
																			TraceRt.WS((ExprUtility.Xor((1133874665), (1298886463))));
																			goto IL_03fd;
																		case 3:
																			{
																				list2.Add(directable2);
																				try
																				{
																					switch (0)
																					{
																					default:
																						((IDirectable)(current2)).Validate((IDirector)(this), (IDirectable)(current));
																						break;
																					}
																				}
																				catch (Exception ex2)
																				{
																					switch (0)
																					{
																					default:
																						Log.Error((Exception)(ex2));
																						break;
																					}
																				}
																				num = 0;
																				while (true)
																				{
																					switch (num)
																					{
																					default:
																						enumerable2 = ((IDirectable)(current2)).children;
																						if (enumerable2 != null)
																						{
																							goto IL_048a;
																						}
																						break;
																					case 1:
																					{
																						using (IEnumerator<IDirectable> enumerator3 = enumerable2.GetEnumerator())
																						{
																							while (true)
																							{
																								switch (0)
																								{
																								default:
																									if (!enumerator3.MoveNext())
																									{
																										break;
																									}
																									num = 0;
																									while (true)
																									{
																										List<IDirectable> list4;
																										IDirectable directable4;
																										switch (num)
																										{
																										case 1:
																											list4 = ((Timeline)(this)).directables;
																											directable4 = current3;
																											if (TraceRt.On)
																											{
																												directable3 = directable4;
																												list3 = list4;
																												num = 3;
																												continue;
																											}
																											goto IL_0545;
																										case 3:
																											list4 = list3;
																											directable4 = directable3;
																											TraceRt.WS((168689478));
																											goto IL_0545;
																										default:
																											current3 = enumerator3.Current;
																											if (current3 != null)
																											{
																												num = 1;
																												continue;
																											}
																											break;
																										case 2:
																											{
																												list3.Add(directable3);
																												try
																												{
																													switch (0)
																													{
																													default:
																														((IDirectable)(current3)).Validate((IDirector)(this), (IDirectable)(current2));
																														break;
																													}
																												}
																												catch (Exception ex3)
																												{
																													switch (0)
																													{
																													default:
																														Log.Error((Exception)(ex3));
																														break;
																													}
																												}
																												break;
																											}
																											IL_0545:
																											directable3 = directable4;
																											list3 = list4;
																											num = 2;
																											continue;
																										}
																										break;
																									}
																									continue;
																								}
																								break;
																							}
																						}
																						break;
																					}
																					}
																					break;
																					IL_048a:
																					num = 1;
																				}
																				break;
																			}
																			IL_03fd:
																			directable2 = directable5;
																			list2 = list5;
																			num = 3;
																			continue;
																		}
																		break;
																	}
																	continue;
																}
																break;
															}
														}
														break;
													}
													}
													break;
													IL_033c:
													num = 0;
												}
												break;
											}
											IL_02b0:
											directable = directable6;
											list = list6;
											num = 3;
											continue;
										}
										break;
									}
									continue;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return;
							case 1:
								action(this);
								return;
							}
							Action<Timeline> afterValidate = AfterValidate;
							if (afterValidate == null)
							{
								action = afterValidate;
								num = 0;
							}
							else
							{
								action = afterValidate;
								num = 1;
							}
						}
					}
					IL_01d6:
					list7 = list9;
					timeline = timeline3;
					num = 12;
					continue;
					IL_01b6:
					list8 = list10;
					timeline2 = timeline4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((286686460));
			goto IL_006f;
		}

		[LogTrackIgnore]
		private void BindBattleLayout()
		{
			switch (0)
			{
			default:
			{
				List<TimelineGroup>.Enumerator enumerator = groups.GetEnumerator();
				try
				{
					TimelineGroup current = default;
					TimelineTrack current2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									goto IL_004c;
								}
								break;
							case 0:
							{
								((Timeline)(this)).AddBattleDirectable((IDirectable)(current));
								List<TimelineTrack>.Enumerator enumerator2 = ((TimelineGroup)(current)).tracks.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
											if (!enumerator2.MoveNext())
											{
												break;
											}
											num = 0;
											while (true)
											{
												switch (num)
												{
												default:
													current2 = enumerator2.Current;
													if (current2 != null)
													{
														goto IL_00b1;
													}
													break;
												case 1:
												{
													((TimelineTrack)(current2)).BindBattleClips((IDirectable)(current));
													((Timeline)(this)).AddBattleDirectable((IDirectable)(current2));
													List<IActionClip>.Enumerator enumerator3 = ((TimelineTrack)(current2)).clips.GetEnumerator();
													try
													{
														while (true)
														{
															IL_014a:
															num = 1;
															while (true)
															{
																switch (num)
																{
																case 1:
																	if (enumerator3.MoveNext())
																	{
																		num = 0;
																		continue;
																	}
																	goto end_IL_00fb;
																}
																ActionClip actionClip = (ActionClip)enumerator3.Current;
																((Timeline)(this)).AddBattleDirectable((IDirectable)(actionClip));
																((ActionClip)(actionClip)).BindTrack((IDirectable)(current2));
																goto IL_014a;
																continue;
																end_IL_00fb:
																break;
															}
															break;
														}
													}
													finally
													{
														switch (0)
														{
														default:
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													break;
												}
												}
												break;
												IL_00b1:
												num = 1;
											}
											continue;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
							break;
							IL_004c:
							num = 0;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		[LogTrackIgnore]
		private void AddBattleDirectable(IDirectable item)
		{
			int num = 2;
			List<IDirectable> list = default;
			while (true)
			{
				List<IDirectable> list2;
				switch (num)
				{
				case 0:
					list2 = logicDirectables;
					goto IL_005a;
				default:
					((Timeline)(this)).directables.Add(item);
					if (!Timeline.IsViewScript((IDirectable)(item)))
					{
						num = 0;
						break;
					}
					list2 = viewDirectables;
					goto IL_005a;
				case 1:
					{
						list.Add(item);
						return;
					}
					IL_005a:
					list = list2;
					num = 1;
					break;
				}
			}
		}

		private void ValidateBoundDirectables(List<IDirectable> items)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<IDirectable>.Enumerator enumerator = items.GetEnumerator();
				try
				{
					TimelineTrack timelineTrack = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						IDirectable current = enumerator.Current;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									timelineTrack = current as TimelineTrack;
									num = ((timelineTrack == null) ? 2 : 1);
									continue;
								case 1:
									((TimelineTrack)(timelineTrack)).ValidateBattleTrack();
									break;
								case 2:
									((IDirectable)(current)).Validate((IDirector)(this), (IDirectable)(((IDirectable)(current)).parent));
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Log.Error((Exception)(ex));
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((444276704));
			goto IL_0029;
		}

		public unsafe void InitializeTimePointers()
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0139;
			IL_0139:
			num = 23;
			goto IL_000c;
			IL_000c:
			ViewResetInvoker viewResetInvoker2 = default;
			Timeline timeline2 = default;
			object obj2 = default;
			List<IDirectableTimePointer> list2 = default;
			List<IDirectableTimePointer> list3 = default;
			ViewResetInvoker viewResetInvoker3 = default;
			Timeline timeline3 = default;
			object obj3 = default;
			int num5 = default;
			List<IDirectableTimePointer> list13 = default;
			List<IDirectableTimePointer> list11 = default;
			List<IDirectableTimePointer> list7 = default;
			List<IDirectableTimePointer> list8 = default;
			List<IDirectableTimePointer> list10 = default;
			List<IDirectableTimePointer> list5 = default;
			StartTimePointer startTimePointer = default;
			IDirectable current = default;
			IEnumerable<IDirectable> enumerable = default;
			StartTimePointer startTimePointer3 = default;
			IDirectable current3 = default;
			bool flag = default;
			int num3 = default;
			IEnumerable<IDirectable> enumerable2 = default;
			IEnumerable<IDirectable> enumerable4 = default;
			StartTimePointer startTimePointer2 = default;
			IDirectable current2 = default;
			IActionClip actionClip = default;
			while (true)
			{
				ViewResetInvoker viewResetInvoker;
				Timeline timeline;
				object obj;
				int num4;
				List<IDirectableTimePointer> list;
				List<IDirectableTimePointer> list14;
				List<IDirectableTimePointer> list6;
				List<IDirectableTimePointer> list9;
				switch (num)
				{
				case 3:
					viewResetInvoker = viewResetInvoker2;
					timeline = timeline2;
					obj = obj2;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03c3;
				case 9:
					list = list2;
					if (TraceRt.On)
					{
						list3 = list;
						num = 14;
						continue;
					}
					goto IL_0359;
				case 21:
				{
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(viewResetInvoker3), (timeline3), (obj3), (num5));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
					if (groups == null)
					{
						return;
					}
					num = 13;
					continue;
				}
				case 15:
					list3.Clear();
					goto case 19;
				case 2:
					list14 = list13;
					if (TraceRt.On)
					{
						list11 = list14;
						num = 6;
						continue;
					}
					goto IL_0391;
				case 16:
					list6 = list7;
					if (TraceRt.On)
					{
						list8 = list6;
						num = 5;
						continue;
					}
					goto IL_02e9;
				case 11:
				{
					List<IDirectableTimePointer> list16 = preSampleTimePointers;
					if (list16 == null)
					{
						list2 = list16;
						num = 19;
					}
					else
					{
						list2 = list16;
						num = 9;
					}
					continue;
				}
				case 17:
					num = 25;
					continue;
				case 23:
				{
					List<IDirectableTimePointer> list15 = timePointers;
					if (list15 == null)
					{
						list7 = list15;
						num = 8;
					}
					else
					{
						list7 = list15;
						num = 16;
					}
					continue;
				}
				case 25:
				{
					ViewResetInvoker instance = ViewResetInvoker.Instance;
					if (!viewClipsDeferred)
					{
						obj2 = null;
						timeline2 = this;
						viewResetInvoker2 = instance;
						num = 4;
					}
					else
					{
						obj2 = null;
						timeline2 = this;
						viewResetInvoker2 = instance;
						num = 3;
					}
					continue;
				}
				case 14:
					list = list3;
					TraceRt.WS((ExprUtility.Xor((-1298281558), (-1299602741))));
					goto IL_0359;
				case 8:
					num = 24;
					continue;
				case 4:
					viewResetInvoker = viewResetInvoker2;
					timeline = timeline2;
					obj = obj2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03c3;
				case 6:
					list14 = list11;
					TraceRt.WS((159087122));
					goto IL_0391;
				case 12:
				{
					List<IDirectableTimePointer> list12 = preSampleUnsortedStartTimePointers;
					if (list12 == null)
					{
						list13 = list12;
						num = 17;
					}
					else
					{
						list13 = list12;
						num = 2;
					}
					continue;
				}
				case 5:
					list6 = list8;
					TraceRt.WS((ExprUtility.Add((-674719896), (924420487))));
					goto IL_02e9;
				case 1:
					list9 = list10;
					TraceRt.WS((525278920));
					goto IL_0321;
				case 19:
					num = 12;
					continue;
				case 20:
					list8.Clear();
					goto case 8;
				case 0:
					list10.Clear();
					goto case 10;
				case 7:
					list11.Clear();
					goto case 17;
				case 22:
					list9 = list5;
					if (TraceRt.On)
					{
						list10 = list9;
						num = 1;
						continue;
					}
					goto IL_0321;
				case 10:
					num = 11;
					continue;
				case 24:
				{
					List<IDirectableTimePointer> list4 = unsortedStartTimePointers;
					if (list4 == null)
					{
						list5 = list4;
						num = 10;
					}
					else
					{
						list5 = list4;
						num = 22;
					}
					continue;
				}
				case 13:
					{
						List<TimelineGroup>.Enumerator enumerator = groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_08ce:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0873;
										}
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 0:
												startTimePointer = new StartTimePointer(current);
												Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref timePointers)), (IDirectableTimePointer)(startTimePointer));
												enumerable = ((IDirectable)(current)).children;
												if (enumerable != null)
												{
													num = 2;
													continue;
												}
												goto end_IL_03ec;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num = 1;
													continue;
												}
												break;
											case 1:
												if (((IDirectable)(current)).Initialize())
												{
													num = 0;
													continue;
												}
												break;
											case 2:
											{
												using (IEnumerator<IDirectable> enumerator2 = enumerable.GetEnumerator())
												{
													while (true)
													{
														IL_0834:
														num = 0;
														while (true)
														{
															switch (num)
															{
															default:
																Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref unsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer3));
																Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref timePointers)), (IDirectableTimePointer)(new EndTimePointer(current3)));
																break;
															case 0:
																{
																	if (!enumerator2.MoveNext())
																	{
																		goto end_IL_07ee;
																	}
																	num = 11;
																	while (true)
																	{
																		int num2;
																		IEnumerable<IDirectable> enumerable3;
																		switch (num)
																		{
																		case 9:
																			startTimePointer3 = default;
																			if (!flag)
																			{
																				num = 7;
																				continue;
																			}
																			goto IL_05e9;
																		case 0:
																			flag = (byte)num3 != 0;
																			if (!flag)
																			{
																				num = 12;
																				continue;
																			}
																			goto IL_0553;
																		case 6:
																			num2 = (Timeline.IsViewScript((IDirectable)(current3)) ? 1 : 0);
																			goto IL_0637;
																		case 8:
																		{
																			IEnumerable<IDirectable> enumerable5 = ((TimelineTrack)((TimelineTrack)current3)).BattleLogicClips;
																			enumerable3 = enumerable5;
																			goto IL_0645;
																		}
																		case 5:
																			num = ((!viewClipsDeferred) ? 10 : 8);
																			continue;
																		case 12:
																			if (!((IDirectable)(current3)).Initialize())
																			{
																				break;
																			}
																			goto IL_0553;
																		case 2:
																			num = (viewClipsDeferred ? 6 : 3);
																			continue;
																		case 3:
																			num2 = ExprUtility.Multiply((-1691519837), (0));
																			goto IL_0637;
																		case 1:
																			enumerable2 = enumerable4;
																			if (enumerable2 != null)
																			{
																				num = 4;
																				continue;
																			}
																			goto IL_084b;
																		default:
																			current3 = enumerator2.Current;
																			if (current3 != null)
																			{
																				num = 2;
																				continue;
																			}
																			break;
																		case 7:
																			startTimePointer3 = new StartTimePointer(current3);
																			Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref timePointers)), (IDirectableTimePointer)(startTimePointer3));
																			goto IL_05e9;
																		case 10:
																			enumerable3 = ((IDirectable)(current3)).children;
																			goto IL_0645;
																		case 4:
																			{
																				using (IEnumerator<IDirectable> enumerator3 = enumerable2.GetEnumerator())
																				{
																					while (true)
																					{
																						IL_076d:
																						num = 1;
																						while (true)
																						{
																							switch (num)
																							{
																							case 2:
																								Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref preSampleTimePointers)), (IDirectableTimePointer)(startTimePointer2));
																								Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref preSampleTimePointers)), (IDirectableTimePointer)(new EndTimePointer(current2)));
																								Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref preSampleUnsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer2));
																								break;
																							case 6:
																								startTimePointer2 = new StartTimePointer(current2);
																								actionClip = current2 as IActionClip;
																								if (actionClip != null)
																								{
																									num = 5;
																									continue;
																								}
																								goto IL_070e;
																							case 1:
																								if (!enumerator3.MoveNext())
																								{
																									goto end_IL_0668;
																								}
																								num = 3;
																								continue;
																							default:
																								current2 = enumerator3.Current;
																								if (current2 != null)
																								{
																									num = 0;
																									continue;
																								}
																								break;
																							case 5:
																								if (((IActionClip)(actionClip)).preSample)
																								{
																									num = 2;
																									continue;
																								}
																								goto IL_070e;
																							case 0:
																								if (((IDirectable)(current2)).Initialize())
																								{
																									num = 6;
																									continue;
																								}
																								break;
																							case 4:
																								{
																									Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref timePointers)), (IDirectableTimePointer)(startTimePointer2));
																									Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref timePointers)), (IDirectableTimePointer)(new EndTimePointer(current2)));
																									Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref unsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer2));
																									break;
																								}
																								IL_070e:
																								num = 4;
																								continue;
																							}
																							goto IL_076d;
																							continue;
																							end_IL_0668:
																							break;
																						}
																						break;
																					}
																				}
																				goto IL_084b;
																			}
																			IL_0637:
																			num3 = num2;
																			num = 0;
																			continue;
																			IL_084b:
																			if (flag)
																			{
																				break;
																			}
																			goto end_IL_049c;
																			IL_05e9:
																			num = 5;
																			continue;
																			IL_0553:
																			num = 9;
																			continue;
																			IL_0645:
																			enumerable4 = enumerable3;
																			num = 1;
																			continue;
																		}
																		goto end_IL_07f0;
																		continue;
																		end_IL_049c:
																		break;
																	}
																	goto IL_0851;
																}
																end_IL_07f0:
																break;
															}
															goto IL_0834;
															IL_0851:
															num = 1;
															continue;
															end_IL_07ee:
															break;
														}
														break;
													}
												}
												goto end_IL_03ec;
											}
											}
											goto end_IL_0875;
											continue;
											end_IL_03ec:
											break;
										}
										goto IL_08c5;
									default:
										{
											Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref unsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer));
											Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref timePointers)), (IDirectableTimePointer)(new EndTimePointer(current)));
											break;
										}
										end_IL_0875:
										break;
									}
									goto IL_08ce;
									IL_08c5:
									num = 1;
									continue;
									end_IL_0873:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								InsertionSort.Sort<IDirectableTimePointer, Timeline.CompareById>((IList<IDirectableTimePointer>)(timePointers));
								return;
							case 0:
								if (timePointers.Count > (1))
								{
									num = 1;
									break;
								}
								return;
							default:
								if (timePointers != null)
								{
									num = 0;
									break;
								}
								return;
							}
						}
					}
					IL_03c3:
					num5 = num4;
					obj3 = obj;
					timeline3 = timeline;
					viewResetInvoker3 = viewResetInvoker;
					num = 21;
					continue;
					IL_02e9:
					list8 = list6;
					num = 20;
					continue;
					IL_0321:
					list10 = list9;
					num = 0;
					continue;
					IL_0359:
					list3 = list;
					num = 15;
					continue;
					IL_0391:
					list11 = list14;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((375194959));
			goto IL_0139;
		}

		public void SampleDeferredViewClips()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 2;
			goto IL_0008;
			IL_0008:
			Timeline timeline2 = default;
			Action action3 = default;
			Action action5 = default;
			Action action = default;
			while (true)
			{
				Action action4;
				Timeline timeline;
				Action action2;
				switch (num)
				{
				case 1:
					timeline2.sampleDeferredViewClipsNow = action3;
					action4 = action5;
					goto IL_00ec;
				case 3:
					timeline = this;
					action2 = (action5 = SampleDeferredViewClipsNow);
					if (TraceRt.On)
					{
						action3 = action2;
						timeline2 = timeline;
						num = 6;
						continue;
					}
					goto IL_00de;
				case 4:
					action4 = sampleDeferredViewClipsNow;
					if (action4 == null)
					{
						action = action4;
						num = 3;
						continue;
					}
					goto IL_00ec;
				case 2:
					if (!_viewDeferred)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					timeline = timeline2;
					action2 = action3;
					TraceRt.WO((action2), (261291439));
					goto IL_00de;
				case 5:
					{
						BattlePresentationDispatch.RunUnlessLogicWorker((Action)(action));
						return;
					}
					IL_00de:
					action3 = action2;
					timeline2 = timeline;
					num = 1;
					continue;
					IL_00ec:
					action = action4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((83385717), (-1117406033))));
			goto IL_0035;
		}

		private void SampleDeferredViewClipsNow()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_01ac;
			IL_01ac:
			num = 0;
			goto IL_000b;
			IL_000b:
			FP fP4 = default;
			FP fP3 = default;
			FP fP2 = default;
			Timeline timeline3 = default;
			int num2 = default;
			Timeline timeline = default;
			while (true)
			{
				Timeline timeline2;
				FP fP;
				Timeline timeline4;
				int num3;
				switch (num)
				{
				case 4:
				{
					FP fP5 = fP4;
					((Timeline)(this)).SampleDeferredPointerRange((List<IDirectableTimePointer>)(viewPreSampleTimePointers), (List<IDirectableTimePointer>)(viewPreSampleUnsortedStartTimePointers), (fP3), (fP5), (((byte)(0))) != 0);
					((Timeline)(this)).SampleDeferredPointerRange((List<IDirectableTimePointer>)(viewTimePointers), (List<IDirectableTimePointer>)(viewUnsortedStartTimePointers), (fP3), (fP5), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					timeline2 = this;
					fP = fP3;
					if (TraceRt.On)
					{
						fP2 = fP;
						timeline3 = timeline2;
						num = 5;
						continue;
					}
					goto IL_01d2;
				}
				case 2:
					((Timeline)(this)).EnsureDeferredViewPointers();
					if (viewSampled)
					{
						num = 1;
						continue;
					}
					goto IL_00f3;
				case 7:
					timeline3.previousViewSampleTime = fP2;
					timeline4 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline4;
						num = 9;
						continue;
					}
					goto IL_01f0;
				case 3:
					fP3 = _viewLogicTime;
					fP4 = (viewSampled ? previousViewSampleTime : fP3);
					num = 4;
					continue;
				case 1:
					if ((previousViewSampleTime) == (_viewLogicTime))
					{
						return;
					}
					goto IL_00f3;
				case 9:
					timeline4 = timeline;
					num3 = TraceRt.WI((num2), (375695852));
					goto IL_01f0;
				case 0:
					if (_viewActive)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					timeline2 = timeline3;
					fP = __TraceHelpers.W_FP((fP2), (367984383));
					goto IL_01d2;
				case 6:
					{
						timeline.viewSampled = (byte)num2 != 0;
						return;
					}
					IL_01f0:
					num2 = num3;
					timeline = timeline4;
					num = 6;
					continue;
					IL_01d2:
					fP2 = fP;
					timeline3 = timeline2;
					num = 7;
					continue;
					IL_00f3:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((138844355));
			goto IL_01ac;
		}

		private void FlushDeferredViewClips()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 3;
			goto IL_0008;
			IL_0008:
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 3:
					if (!_viewDeferred)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					timeline2 = timeline;
					num3 = TraceRt.WI((num2), (373239841));
					goto IL_00e9;
				case 1:
					Timeline.ExitActiveDeferredClips((List<IDirectableTimePointer>)(viewPreSampleTimePointers));
					Timeline.ExitActiveDeferredClips((List<IDirectableTimePointer>)(viewTimePointers));
					Timeline.ResetPointerTriggers((List<IDirectableTimePointer>)(viewPreSampleTimePointers));
					Timeline.ResetPointerTriggers((List<IDirectableTimePointer>)(viewTimePointers));
					timeline2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline2;
						num = 4;
						continue;
					}
					goto IL_00e9;
				case 0:
					{
						timeline.viewSampled = (byte)num2 != 0;
						return;
					}
					IL_00e9:
					num2 = num3;
					timeline = timeline2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((11087353));
			goto IL_006e;
		}

		private unsafe void EnsureDeferredViewPointers()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			Timeline timeline = default;
			IDirectable current = default;
			object obj2 = default;
			IEnumerable<IDirectable> enumerable = default;
			IDirectable current2 = default;
			bool flag = default;
			IDirectable current3 = default;
			StartTimePointer startTimePointer = default;
			IActionClip actionClip = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 6:
					if (_viewDeferred)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (groups == null)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					if (!viewPointersReady)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					timeline2 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline2;
						num = 3;
						continue;
					}
					goto IL_00e1;
				case 3:
					timeline2 = timeline;
					num3 = TraceRt.WI((num2), (170275984));
					goto IL_00e1;
				case 5:
					{
						timeline.viewPointersReady = (byte)num2 != 0;
						((Timeline)(this)).ValidateViewBindings((List<IDirectable>)(viewDirectables));
						List<TimelineGroup>.Enumerator enumerator = groups.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 1;
									while (true)
									{
										object obj;
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num = 3;
												continue;
											}
											obj = null;
											goto IL_017f;
										case 0:
											if (obj2 != null)
											{
												num = 2;
												continue;
											}
											break;
										case 3:
											obj = ((IDirectable)(current)).children;
											goto IL_017f;
										case 2:
											{
												using (IEnumerator<IDirectable> enumerator2 = ((IDirectable)(current)).children.GetEnumerator())
												{
													while (true)
													{
														IL_0488:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_045b;
																}
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 5:
																		enumerable = ((IDirectable)(current2)).children;
																		if (enumerable != null)
																		{
																			num = 2;
																			continue;
																		}
																		goto IL_0482;
																	case 3:
																		if (!((IDirectable)(current2)).Initialize())
																		{
																			break;
																		}
																		goto IL_0297;
																	default:
																		current2 = enumerator2.Current;
																		if (current2 != null)
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	case 4:
																	{
																		StartTimePointer startTimePointer2 = new StartTimePointer(current2);
																		Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewTimePointers)), (IDirectableTimePointer)(startTimePointer2));
																		Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewUnsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer2));
																		goto IL_0202;
																	}
																	case 1:
																		flag = Timeline.IsViewScript((IDirectable)(current2));
																		if (flag)
																		{
																			num = 3;
																			continue;
																		}
																		goto IL_0297;
																	case 2:
																		{
																			using (IEnumerator<IDirectable> enumerator3 = enumerable.GetEnumerator())
																			{
																				while (true)
																				{
																					IL_0385:
																					num = 7;
																					while (true)
																					{
																						switch (num)
																						{
																						default:
																							current3 = enumerator3.Current;
																							if (current3 != null)
																							{
																								num = 3;
																								continue;
																							}
																							break;
																						case 3:
																							if (Timeline.IsViewScript((IDirectable)(current3)))
																							{
																								num = 4;
																								continue;
																							}
																							break;
																						case 1:
																							Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewTimePointers)), (IDirectableTimePointer)(startTimePointer));
																							Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewTimePointers)), (IDirectableTimePointer)(new EndTimePointer(current3)));
																							Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewUnsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer));
																							break;
																						case 6:
																							Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewPreSampleTimePointers)), (IDirectableTimePointer)(startTimePointer));
																							Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewPreSampleTimePointers)), (IDirectableTimePointer)(new EndTimePointer(current3)));
																							Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewPreSampleUnsortedStartTimePointers)), (IDirectableTimePointer)(startTimePointer));
																							break;
																						case 2:
																							if (((IActionClip)(actionClip)).preSample)
																							{
																								num = 6;
																								continue;
																							}
																							goto IL_0324;
																						case 4:
																							if (((IDirectable)(current3)).Initialize())
																							{
																								num = 0;
																								continue;
																							}
																							break;
																						case 7:
																							if (!enumerator3.MoveNext())
																							{
																								goto end_IL_02b5;
																							}
																							num = 5;
																							continue;
																						case 0:
																							{
																								startTimePointer = new StartTimePointer(current3);
																								actionClip = current3 as IActionClip;
																								if (actionClip != null)
																								{
																									num = 2;
																									continue;
																								}
																								goto IL_0324;
																							}
																							IL_0324:
																							num = 1;
																							continue;
																						}
																						goto IL_0385;
																						continue;
																						end_IL_02b5:
																						break;
																					}
																					break;
																				}
																			}
																			goto IL_0482;
																		}
																		IL_0202:
																		num = 5;
																		continue;
																		IL_0297:
																		if (flag)
																		{
																			num = 4;
																			continue;
																		}
																		goto IL_0202;
																		IL_0482:
																		if (!flag)
																		{
																			break;
																		}
																		goto end_IL_01a7;
																	}
																	goto end_IL_045d;
																	continue;
																	end_IL_01a7:
																	break;
																}
																goto IL_046c;
															default:
																{
																	Timeline.AddPointer(ref *(List<IDirectableTimePointer>*)((UIntPtr)Unsafe.AsPointer(ref viewTimePointers)), (IDirectableTimePointer)(new EndTimePointer(current2)));
																	break;
																}
																end_IL_045d:
																break;
															}
															goto IL_0488;
															IL_046c:
															num = 1;
															continue;
															end_IL_045b:
															break;
														}
														break;
													}
												}
												break;
											}
											IL_017f:
											obj2 = obj;
											num = 0;
											continue;
										}
										break;
									}
									continue;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 1:
								InsertionSort.Sort<IDirectableTimePointer, Timeline.CompareById>((IList<IDirectableTimePointer>)(viewTimePointers));
								goto IL_057c;
							case 2:
								if (viewPreSampleTimePointers.Count > ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 0;
									break;
								}
								return;
							case 0:
								InsertionSort.Sort<IDirectableTimePointer, Timeline.CompareById>((IList<IDirectableTimePointer>)(viewPreSampleTimePointers));
								return;
							case 3:
								if (viewPreSampleTimePointers != null)
								{
									num = 2;
									break;
								}
								return;
							case 5:
								if (viewTimePointers.Count > (1))
								{
									num = 1;
									break;
								}
								goto IL_057c;
							default:
								{
									if (viewTimePointers != null)
									{
										num = 5;
										break;
									}
									goto IL_057c;
								}
								IL_057c:
								num = 3;
								break;
							}
						}
					}
					IL_00e1:
					num2 = num3;
					timeline = timeline2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((164281832));
			goto IL_0031;
		}

		private void SampleDeferredPointerRange(List<IDirectableTimePointer> pointers, List<IDirectableTimePointer> unsorted, FP sampleTime, FP previous, bool respectEditorPause = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0076;
			IL_0076:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((Timeline)(this)).SkipSampleOutsideEditMode((IDirectable)(((IDirectableTimePointer)(pointers[num2])).target)))
					{
						goto IL_0161;
					}
					goto IL_02be;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0233;
				case 0:
					if ((sampleTime) >= (previous))
					{
						num = 2;
						continue;
					}
					goto IL_01ec;
				case 5:
					if (pointers != null)
					{
						num = 0;
						continue;
					}
					goto IL_0404;
				case 1:
					{
						if (((IDirectable)(((IDirectableTimePointer)(pointers[num2])).target)).isActive)
						{
							if (respectEditorPause)
							{
								num = 3;
								continue;
							}
							goto IL_0161;
						}
						goto IL_02be;
					}
					IL_032f:
					while (true)
					{
						switch (num)
						{
						case 3:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_048d;
						case 0:
							if (!((Timeline)(this)).SkipSampleOutsideEditMode((IDirectable)(((IDirectableTimePointer)(unsorted[num3])).target)))
							{
								goto IL_040b;
							}
							goto IL_0495;
						case 4:
							if (((IDirectable)(((IDirectableTimePointer)(unsorted[num3])).target)).isActive)
							{
								if (respectEditorPause)
								{
									num = 0;
									continue;
								}
								goto IL_040b;
							}
							goto IL_0495;
						case 1:
							goto IL_03db;
							IL_046d:
							switch (num)
							{
							case 1:
								goto IL_049d;
							}
							num3 += 1;
							goto IL_048d;
							IL_049d:
							if (num3 < unsorted.Count)
							{
								num = 4;
								continue;
							}
							return;
							IL_040b:
							try
							{
								switch (0)
								{
								default:
									((IDirectableTimePointer)(unsorted[num3])).Update((sampleTime), (previous));
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
									Log.Error((Exception)(ex));
									break;
								}
							}
							goto IL_0495;
							IL_0495:
							num = 0;
							goto IL_046d;
							IL_048d:
							num = 1;
							goto IL_046d;
						}
						break;
					}
					num4 -= 1;
					goto IL_0365;
					IL_03db:
					if (num4 >= 0)
					{
						num = 2;
						goto IL_01c9;
					}
					goto IL_0404;
					IL_0404:
					if (unsorted != null)
					{
						num = 3;
						goto IL_032f;
					}
					return;
					IL_01ec:
					num = 1;
					goto IL_01c9;
					IL_0161:
					try
					{
						switch (0)
						{
						default:
							((IDirectableTimePointer)(pointers[num2])).TriggerForward((sampleTime), (previous));
							break;
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex2));
							break;
						}
					}
					goto IL_02be;
					IL_02be:
					num = 3;
					goto IL_01c9;
					IL_01c9:
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						case 5:
							goto IL_0212;
						case 4:
							goto IL_0244;
						case 2:
							goto IL_0272;
						case 1:
							goto IL_0294;
						default:
							goto IL_02ab;
						}
						break;
						IL_0294:
						if ((sampleTime) < (previous))
						{
							num = 5;
							continue;
						}
						goto IL_0404;
						IL_0244:
						if (!((Timeline)(this)).SkipSampleOutsideEditMode((IDirectable)(((IDirectableTimePointer)(pointers[num4])).target)))
						{
							goto IL_02ca;
						}
						goto IL_0396;
						IL_0272:
						if (((IDirectable)(((IDirectableTimePointer)(pointers[num4])).target)).isActive)
						{
							if (respectEditorPause)
							{
								num = 4;
								continue;
							}
							goto IL_02ca;
						}
						goto IL_0396;
						IL_02ca:
						try
						{
							switch (0)
							{
							default:
								((IDirectableTimePointer)(pointers[num4])).TriggerBackward((sampleTime), (previous));
								break;
							}
						}
						catch (Exception ex3)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex3));
								break;
							}
						}
						goto IL_0396;
						IL_0396:
						num = 2;
						goto IL_032f;
					}
					if (num2 < pointers.Count)
					{
						num = 1;
						continue;
					}
					goto IL_01ec;
					IL_02ab:
					num2 += 1;
					goto IL_0233;
					IL_0233:
					num = 0;
					goto IL_01c9;
					IL_0212:
					num4 = pointers.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0365;
					IL_0365:
					num = 1;
					goto IL_032f;
				}
				break;
			}
			int num5 = ExprUtility.Add((438863263), (-253427747));
			long serializedValue = sampleTime._serializedValue;
			int num6 = (int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))));
			long serializedValue2 = previous._serializedValue;
			TraceRt.E3((num5), (num6), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))), (respectEditorPause ? 1 : 0));
			goto IL_0076;
		}

		private static void ExitActiveDeferredClips(List<IDirectableTimePointer> pointers)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a3;
				case 2:
					if (!Timeline.DeferredEndTriggered((List<IDirectableTimePointer>)(pointers), (IDirectable)(((IDirectableTimePointer)(pointers[num2])).target)))
					{
						num = 5;
						continue;
					}
					goto IL_01bb;
				case 1:
					if (((IDirectableTimePointer)(pointers[num2])).triggered)
					{
						num = 2;
						continue;
					}
					goto IL_01bb;
				case 0:
					if (pointers[num2] is StartTimePointer)
					{
						num = 1;
						continue;
					}
					goto IL_01bb;
				case 3:
					if (pointers == null)
					{
						return;
					}
					num = 4;
					continue;
				case 5:
					{
						((IDirectableTimePointer)(pointers[num2])).triggered = (((byte)(0))) != 0;
						try
						{
							switch (0)
							{
							default:
								((IDirectable)(((IDirectableTimePointer)(pointers[num2])).target)).Exit();
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex));
								break;
							}
						}
						goto IL_01bb;
					}
					IL_01a3:
					num = 1;
					goto IL_0185;
					IL_0185:
					switch (num)
					{
					case 1:
						break;
					default:
						goto IL_01ab;
					}
					if (num2 < pointers.Count)
					{
						num = 0;
						continue;
					}
					return;
					IL_01ab:
					num2 += 1;
					goto IL_01a3;
					IL_01bb:
					num = 0;
					goto IL_0185;
				}
				break;
			}
			TraceRt.E0((23863145 ^ 0xA20CE3F));
			goto IL_0056;
		}

		private static bool DeferredEndTriggered(List<IDirectableTimePointer> pointers, IDirectable target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00e3;
			IL_00e3:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((IDirectableTimePointer)(pointers[num2])).target == target)
					{
						num = 1;
						continue;
					}
					goto IL_00f9;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0037;
				case 5:
					num2 = 0;
					goto IL_0037;
				case 6:
					num = ((num2 >= pointers.Count) ? 0 : 3);
					continue;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					if (((IDirectableTimePointer)(pointers[num2])).triggered)
					{
						num = 8;
						continue;
					}
					goto IL_00f9;
				case 1:
					if (pointers[num2] is EndTimePointer)
					{
						num = 7;
						continue;
					}
					goto IL_00f9;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0037:
					num = 6;
					continue;
					IL_00f9:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((282581551));
			goto IL_00e3;
		}

		[LogTrackIgnore]
		public unsafe void ViewSeek(FP time, bool paused)
		{
			int num = 11;
			List<IDirectableTimePointer> list7 = default;
			List<IDirectableTimePointer> list5 = default;
			List<IDirectableTimePointer> list4 = default;
			FP fP = default;
			List<IDirectableTimePointer> list = default;
			HashSet<IDirectable> hashSet = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_viewDeferred)
					{
						num = 10;
						continue;
					}
					goto IL_00ec;
				case 4:
					list7.Clear();
					goto case 15;
				case 0:
					list5.Clear();
					goto case 1;
				case 16:
					((Timeline)(this)).FlushDeferredViewClips();
					goto IL_00ec;
				case 10:
					if (viewSampled)
					{
						num = 16;
						continue;
					}
					goto IL_00ec;
				case 3:
				{
					List<IDirectableTimePointer> list8 = viewPreSampleUnsortedStartTimePointers;
					if (list8 == null)
					{
						list7 = list8;
						num = 15;
					}
					else
					{
						list7 = list8;
						num = 4;
					}
					continue;
				}
				case 12:
				{
					List<IDirectableTimePointer> list6 = viewTimePointers;
					if (list6 == null)
					{
						list5 = list6;
						num = 1;
					}
					else
					{
						list5 = list6;
						num = 0;
					}
					continue;
				}
				case 1:
					num = 13;
					continue;
				case 14:
					list4.Clear();
					goto case 2;
				case 2:
					num = 6;
					continue;
				case 13:
				{
					List<IDirectableTimePointer> list3 = viewUnsortedStartTimePointers;
					if (list3 == null)
					{
						list4 = list3;
						num = 2;
					}
					else
					{
						list4 = list3;
						num = 14;
					}
					continue;
				}
				case 9:
					num = 3;
					continue;
				case 15:
					num = 8;
					continue;
				case 8:
					viewPointersReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					viewSampled = (byte)(0) != 0;
					((Timeline)(this)).ClearViewSeekSkipped();
					fP = TSMath.Clamp((time), ((FP)(0)), (((Timeline)(this)).length));
					_viewDeferred = viewClipsDeferred;
					_viewActive = (byte)(1) != 0;
					_viewPaused = paused;
					_viewLogicTime = fP;
					_currentViewTime = fP;
					viewLeadLimit = FP.Zero;
					if (_viewDeferred)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
				{
					List<IDirectableTimePointer> list2 = viewPreSampleTimePointers;
					if (list2 == null)
					{
						list = list2;
						num = 9;
					}
					else
					{
						list = list2;
						num = 7;
					}
					continue;
				}
				case 7:
					list.Clear();
					goto case 9;
				case 5:
					{
						((Timeline)(this)).EnsureDeferredViewPointers();
						PooledObject<HashSet<IDirectable>> pooledObject = HashSetPool<IDirectable>.Get(out *(HashSet<IDirectable>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							default:
								((Timeline)(this)).SeekDeferredPointers((List<IDirectableTimePointer>)(viewPreSampleTimePointers), (fP), (HashSet<IDirectable>)(hashSet));
								((Timeline)(this)).SeekDeferredPointers((List<IDirectableTimePointer>)(viewTimePointers), (fP), (HashSet<IDirectable>)(hashSet));
								Timeline.RemoveDroppedPointers((List<IDirectableTimePointer>)(viewPreSampleTimePointers), (HashSet<IDirectable>)(hashSet));
								Timeline.RemoveDroppedPointers((List<IDirectableTimePointer>)(viewPreSampleUnsortedStartTimePointers), (HashSet<IDirectable>)(hashSet));
								Timeline.RemoveDroppedPointers((List<IDirectableTimePointer>)(viewTimePointers), (HashSet<IDirectable>)(hashSet));
								Timeline.RemoveDroppedPointers((List<IDirectableTimePointer>)(viewUnsortedStartTimePointers), (HashSet<IDirectable>)(hashSet));
								previousViewSampleTime = fP;
								viewSampled = (byte)(1) != 0;
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_00ec:
					num = 12;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			((Timeline)(this)).SeekLogicClips((fP));
		}

		private unsafe void SeekDeferredPointers(List<IDirectableTimePointer> pointers, FP time, HashSet<IDirectable> dropped)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_01cd;
			IL_01cd:
			num = 15;
			goto IL_000c;
			IL_000c:
			IDirectable directable = default;
			AActionClipHandler aActionClipHandler = default;
			HashSet<IDirectable> hashSet2 = default;
			IDirectable directable3 = default;
			ActionClip actionClip = default;
			IDirectableTimePointer directableTimePointer = default;
			int num2 = default;
			IDirectable directable5 = default;
			HashSet<IDirectable> hashSet4 = default;
			while (true)
			{
				HashSet<IDirectable> hashSet;
				IDirectable directable2;
				HashSet<IDirectable> hashSet3;
				IDirectable directable4;
				switch (num)
				{
				case 13:
					num = ((((IDirectable)(directable)).endTime) <= (time) ? 12 : 14);
					continue;
				case 10:
					if (!((AActionClipHandler)(aActionClipHandler)).CanViewSeek)
					{
						goto IL_007e;
					}
					goto IL_00f9;
				case 3:
					((HashSet<IDirectable>)(hashSet2)).Add((IDirectable)(directable3));
					((Timeline)(this)).MarkViewSeekSkipped((ActionClip)(actionClip));
					goto IL_0366;
				case 9:
					if (((ActionClip)(actionClip)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 10;
						continue;
					}
					goto IL_007e;
				case 15:
					if (pointers == null)
					{
						return;
					}
					num = 7;
					continue;
				case 2:
					directable = ((IDirectableTimePointer)(directableTimePointer)).target;
					if (!(((IDirectable)(directable)).startTime) > (time))
					{
						num = 13;
						continue;
					}
					goto IL_0366;
				case 8:
					directableTimePointer = pointers[num2];
					if (directableTimePointer is StartTimePointer)
					{
						num = 2;
						continue;
					}
					goto IL_0366;
				case 0:
					hashSet = hashSet2;
					directable2 = directable3;
					TraceRt.WS((47163841));
					goto IL_027b;
				case 12:
					hashSet3 = dropped;
					directable4 = directable;
					if (TraceRt.On)
					{
						directable5 = directable4;
						hashSet4 = hashSet3;
						num = 1;
						continue;
					}
					goto IL_025b;
				case 14:
					aActionClipHandler = null;
					actionClip = directable as ActionClip;
					if (actionClip != null)
					{
						num = 9;
						continue;
					}
					goto IL_00f9;
				case 4:
					((HashSet<IDirectable>)(hashSet4)).Add((IDirectable)(directable5));
					goto IL_0366;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_035d;
				case 1:
					hashSet3 = hashSet4;
					directable4 = directable5;
					TraceRt.WS((469240956));
					goto IL_025b;
				case 11:
					hashSet = dropped;
					directable2 = directable;
					if (TraceRt.On)
					{
						directable3 = directable2;
						hashSet2 = hashSet;
						num = 0;
						continue;
					}
					goto IL_027b;
				case 6:
					{
						((IDirectableTimePointer)(directableTimePointer)).triggered = (((byte)(1))) != 0;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									((IDirectable)(directable)).Enter();
									if (aActionClipHandler != null)
									{
										goto IL_02c9;
									}
									break;
								case 1:
									((AActionClipHandler)(aActionClipHandler)).OnViewSeek((ActionClip)((ActionClip)directable), ((time) - (((IDirectable)(directable)).startTime)));
									break;
								}
								break;
								IL_02c9:
								num = 1;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex));
								break;
							}
						}
						goto IL_0366;
					}
					IL_033c:
					switch (num)
					{
					case 1:
						goto IL_036f;
					}
					num2 += 1;
					goto IL_035d;
					IL_036f:
					if (num2 < pointers.Count)
					{
						num = 8;
						continue;
					}
					return;
					IL_025b:
					directable5 = directable4;
					hashSet4 = hashSet3;
					num = 4;
					continue;
					IL_027b:
					directable3 = directable2;
					hashSet2 = hashSet;
					num = 3;
					continue;
					IL_00f9:
					num = 6;
					continue;
					IL_035d:
					num = 1;
					goto IL_033c;
					IL_007e:
					num = 11;
					continue;
					IL_0366:
					num = 0;
					goto IL_033c;
				}
				break;
			}
			int num3 = 233618142;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num3), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_01cd;
		}

		private static void RemoveDroppedPointers(List<IDirectableTimePointer> pointers, HashSet<IDirectable> dropped)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00c5;
			IL_00c5:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num4 = default;
			List<IDirectableTimePointer> list2 = default;
			while (true)
			{
				List<IDirectableTimePointer> list;
				int num3;
				switch (num)
				{
				case 1:
					if (((HashSet<IDirectable>)(dropped)).Contains((IDirectable)(((IDirectableTimePointer)(pointers[num2])).target)))
					{
						num = 7;
						continue;
					}
					goto IL_015e;
				case 0:
					if (num2 < 0)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					num2 -= 1;
					goto IL_0092;
				case 7:
					list = pointers;
					num3 = num2;
					if (TraceRt.On)
					{
						num4 = num3;
						list2 = list;
						num = 5;
						continue;
					}
					goto IL_0176;
				case 2:
					if (pointers == null)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					list2.RemoveAt(num4);
					goto IL_015e;
				case 9:
					num2 = ExprUtility.Subtract((pointers.Count), (1));
					goto IL_0092;
				case 5:
					list = list2;
					num3 = num4;
					TraceRt.WS((ExprUtility.Multiply((1280012517), (-1754096849))));
					goto IL_0176;
				case 4:
					{
						if (((HashSet<IDirectable>)(dropped)).Count != 0)
						{
							num = 9;
							continue;
						}
						return;
					}
					IL_015e:
					num = 6;
					continue;
					IL_0176:
					num4 = num3;
					list2 = list;
					num = 3;
					continue;
					IL_0092:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((253123262));
			goto IL_00c5;
		}

		private unsafe void SeekLogicClips(FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_029c;
			IL_029c:
			num = 0;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			List<TimelineTrack> list = default;
			int num4 = default;
			TimelineTrack timelineTrack = default;
			int num2 = default;
			List<IActionClip> list2 = default;
			object obj4 = default;
			TimelineGroup timelineGroup2 = default;
			ActionClip actionClip = default;
			object obj = default;
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 10:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0427;
				case 17:
					obj2 = null;
					goto IL_02ff;
				case 4:
				{
					TimelineTrack timelineTrack2 = list[num4];
					if (timelineTrack2 == null)
					{
						timelineTrack = timelineTrack2;
						num = 14;
					}
					else
					{
						timelineTrack = timelineTrack2;
						num = 9;
					}
					continue;
				}
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0471;
				case 16:
					list2 = (List<IActionClip>)obj4;
					if (list2 != null)
					{
						num = 10;
						continue;
					}
					goto IL_0430;
				case 6:
					obj2 = ((TimelineGroup)(timelineGroup2)).tracks;
					goto IL_02ff;
				case 5:
					if (!(time) >= (((ActionClip)(actionClip)).endTime))
					{
						num = 2;
						continue;
					}
					goto IL_0465;
				case 9:
					obj3 = ((TimelineTrack)(timelineTrack)).clips;
					goto IL_0329;
				case 14:
					obj3 = null;
					goto IL_0329;
				case 15:
					if (!Timeline.IsViewScript((IDirectable)(actionClip)))
					{
						goto IL_00f7;
					}
					goto IL_0465;
				case 2:
					if (_viewDeferred)
					{
						num = 15;
						continue;
					}
					goto IL_00f7;
				case 12:
					num4 = 0;
					goto IL_03d9;
				case 1:
					if (!(time) < (((ActionClip)(actionClip)).startTime))
					{
						num = 5;
						continue;
					}
					goto IL_0465;
				case 19:
					actionClip = list2[num3] as ActionClip;
					if (actionClip != null)
					{
						num = 1;
						continue;
					}
					goto IL_0465;
				case 11:
					list = (List<TimelineTrack>)obj;
					if (list != null)
					{
						num = 12;
						continue;
					}
					goto IL_047d;
				case 18:
					if (!((AActionClipHandler)(aActionClipHandler)).CanViewSeek)
					{
						goto IL_0090;
					}
					try
					{
						switch (0)
						{
						default:
							((AActionClipHandler)(aActionClipHandler)).OnViewSeek((ActionClip)(actionClip), ((time) - (((ActionClip)(actionClip)).startTime)));
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					goto IL_0465;
				case 0:
					if (groups != null)
					{
						num = 3;
						continue;
					}
					return;
				case 13:
					((Timeline)(this)).MarkViewSeekSkipped((ActionClip)(actionClip));
					goto IL_0465;
				case 20:
					if (((ActionClip)(actionClip)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 18;
						continue;
					}
					goto IL_0090;
				case 8:
					{
						TimelineGroup timelineGroup = groups[num2];
						if (timelineGroup == null)
						{
							timelineGroup2 = timelineGroup;
							num = 17;
						}
						else
						{
							timelineGroup2 = timelineGroup;
							num = 6;
						}
						continue;
					}
					IL_02ff:
					obj = obj2;
					num = 11;
					continue;
					IL_0427:
					num = 0;
					goto IL_03b8;
					IL_03b8:
					switch (num)
					{
					case 2:
						break;
					default:
						goto IL_03f8;
					case 0:
						goto IL_040a;
					case 3:
						goto IL_0419;
					case 1:
						goto IL_043c;
					case 5:
						goto IL_0455;
					}
					if (num2 < groups.Count)
					{
						num = 8;
						continue;
					}
					return;
					IL_0090:
					num = 13;
					continue;
					IL_0455:
					num2 += 1;
					goto IL_0471;
					IL_0471:
					num = 2;
					goto IL_03b8;
					IL_043c:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03d9;
					IL_03d9:
					num = 3;
					goto IL_03b8;
					IL_0419:
					if (num4 < list.Count)
					{
						num = 4;
						continue;
					}
					goto IL_047d;
					IL_00f7:
					num = 20;
					continue;
					IL_0329:
					obj4 = obj3;
					num = 16;
					continue;
					IL_047d:
					num = 5;
					goto IL_03b8;
					IL_0465:
					num = 4;
					goto IL_03b8;
					IL_03f8:
					num3 += 1;
					goto IL_0427;
					IL_040a:
					if (num3 < list2.Count)
					{
						num = 19;
						continue;
					}
					goto IL_0430;
					IL_0430:
					num = 1;
					goto IL_03b8;
				}
				break;
			}
			int num5 = ExprUtility.Add((2059817591), (-1542685923));
			long serializedValue = time._serializedValue;
			TraceRt.E1((num5), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_029c;
		}

		private void MarkViewSeekSkipped(ActionClip clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00ea;
			IL_00ea:
			num = 9;
			goto IL_000b;
			IL_000b:
			ActionClip actionClip2 = default;
			int num2 = default;
			Timeline timeline = default;
			List<ActionClip> list2 = default;
			List<ActionClip> list = default;
			ActionClip actionClip = default;
			while (true)
			{
				ActionClip actionClip3;
				int num3;
				Timeline timeline2;
				List<ActionClip> list3;
				List<ActionClip> list4;
				ActionClip actionClip4;
				switch (num)
				{
				case 8:
					actionClip3 = actionClip2;
					num3 = TraceRt.WI((num2), (508773626));
					goto IL_0148;
				case 3:
					actionClip2.viewSeekSkipped = (byte)num2 != 0;
					if (viewSeekSkippedClips == null)
					{
						num = 2;
						continue;
					}
					goto IL_0054;
				case 0:
					timeline2 = timeline;
					list3 = list2;
					TraceRt.WO((list3), (ExprUtility.Add((1598360508), (-1106201785))));
					goto IL_0163;
				case 6:
					list4 = list;
					actionClip4 = actionClip;
					TraceRt.WS((0x35DF3D0C ^ 564147967));
					goto IL_0180;
				case 7:
					list4 = viewSeekSkippedClips;
					actionClip4 = clip;
					if (TraceRt.On)
					{
						actionClip = actionClip4;
						list = list4;
						num = 6;
						continue;
					}
					goto IL_0180;
				case 9:
					actionClip3 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						actionClip2 = actionClip3;
						num = 8;
						continue;
					}
					goto IL_0148;
				case 2:
					timeline2 = this;
					list3 = new List<ActionClip>();
					if (TraceRt.On)
					{
						list2 = list3;
						timeline = timeline2;
						num = 0;
						continue;
					}
					goto IL_0163;
				case 5:
					timeline.viewSeekSkippedClips = list2;
					goto IL_0054;
				case 1:
					{
						list.Add(actionClip);
						return;
					}
					IL_0148:
					num2 = num3;
					actionClip2 = actionClip3;
					num = 3;
					continue;
					IL_0054:
					num = 7;
					continue;
					IL_0180:
					actionClip = actionClip4;
					list = list4;
					num = 1;
					continue;
					IL_0163:
					list2 = list3;
					timeline = timeline2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((450539580));
			goto IL_00ea;
		}

		private void ClearViewSeekSkipped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0162;
			IL_0162:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<ActionClip> list = default;
			int num3 = default;
			int num2 = default;
			ActionClip actionClip = default;
			while (true)
			{
				List<ActionClip> list2;
				ActionClip actionClip2;
				int num4;
				switch (num)
				{
				case 1:
					list2 = list;
					TraceRt.WS((173100296));
					goto IL_019f;
				case 7:
					actionClip2 = viewSeekSkippedClips[num3];
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num4;
						actionClip = actionClip2;
						num = 8;
						continue;
					}
					goto IL_0185;
				case 8:
					actionClip2 = actionClip;
					num4 = TraceRt.WI((num2), (ExprUtility.Xor((1413759851), (1081548771))));
					goto IL_0185;
				case 3:
					if (viewSeekSkippedClips == null)
					{
						return;
					}
					num = 9;
					continue;
				case 4:
					num = ((num3 >= viewSeekSkippedClips.Count) ? 6 : 7);
					continue;
				case 9:
					num3 = 0;
					goto IL_00b2;
				case 6:
					list2 = viewSeekSkippedClips;
					if (TraceRt.On)
					{
						list = list2;
						num = 1;
						continue;
					}
					goto IL_019f;
				case 2:
					actionClip.viewSeekSkipped = (byte)num2 != 0;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b2;
				case 0:
					{
						list.Clear();
						return;
					}
					IL_00b2:
					num = 4;
					continue;
					IL_019f:
					list = list2;
					num = 0;
					continue;
					IL_0185:
					num2 = num4;
					actionClip = actionClip2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-335830215), (971299766))));
			goto IL_0162;
		}

		internal static bool IsViewScript(IDirectable directable)
		{
			return directable.GetType().IsDefined(typeof(ViewScriptAttribute), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
		}

		private static void AddPointer(ref List<IDirectableTimePointer> list, IDirectableTimePointer pointer)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 1;
			goto IL_0008;
			IL_0008:
			IDirectableTimePointer directableTimePointer = default;
			List<IDirectableTimePointer> list2 = default;
			while (true)
			{
				object obj;
				IDirectableTimePointer directableTimePointer2;
				switch (num)
				{
				case 4:
					obj = list;
					directableTimePointer2 = pointer;
					if (TraceRt.On)
					{
						directableTimePointer = directableTimePointer2;
						list2 = (List<IDirectableTimePointer>)obj;
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 2:
					obj = list2;
					directableTimePointer2 = directableTimePointer;
					TraceRt.WS((ExprUtility.Multiply((1059703971), (1498708627))));
					goto IL_00b3;
				case 1:
					if (list == null)
					{
						num = 0;
						continue;
					}
					goto IL_0045;
				case 0:
					list = new List<IDirectableTimePointer>();
					goto IL_0045;
				case 5:
					{
						list2.Add(directableTimePointer);
						return;
					}
					IL_00b3:
					directableTimePointer = directableTimePointer2;
					list2 = (List<IDirectableTimePointer>)obj;
					num = 5;
					continue;
					IL_0045:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((160925354));
			goto IL_0028;
		}

		private void OnSampleStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Timeline)(this)).NotifyLifecycle((Timeline.Lifecycle)(ExprUtility.Multiply((-1691519837), (0))));
				return;
			}
			TraceRt.E0((51130100));
			goto IL_0032;
		}

		private void OnSampleEnded()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Timeline)(this)).NotifyLifecycle((Timeline.Lifecycle)(1));
				return;
			}
			TraceRt.E0((145140829));
			goto IL_002f;
		}

		private unsafe void NotifyLifecycle(Lifecycle phase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 5;
			goto IL_0008;
			IL_0008:
			List<IDirectable> list = default;
			while (true)
			{
				List<IDirectable> list2;
				switch (num)
				{
				case 4:
					list2 = ((Timeline)(this)).directables;
					goto IL_00cc;
				case 3:
				{
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewLifecycleInvoker.Instance), (this), (viewDirectables), ((long)phase));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
					goto IL_00c1;
				}
				case 1:
					if (!viewClipsDeferred)
					{
						num = 4;
						continue;
					}
					list2 = logicDirectables;
					goto IL_00cc;
				case 5:
					if (viewClipsDeferred)
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 0:
					{
						Timeline.RunLifecycle((List<IDirectable>)(list), (Timeline.Lifecycle)((int)phase));
						return;
					}
					IL_00c1:
					num = 1;
					continue;
					IL_00cc:
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((308952025));
			goto IL_0067;
		}

		private unsafe static void RunLifecycle(List<IDirectable> items, Lifecycle phase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0034;
			IL_0034:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<IDirectable>.Enumerator enumerator = items.GetEnumerator();
				try
				{
					IActionClip actionClip3 = default;
					bool flag = default;
					AActionClipHandler aActionClipHandler = default;
					IActionClip actionClip2 = default;
					IActionClip actionClip = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						IDirectable current = enumerator.Current;
						try
						{
							switch (phase)
							{
							case Lifecycle.Disable:
								num = 5;
								break;
							default:
								continue;
							case Lifecycle.Destroy:
								num = 9;
								break;
							case Lifecycle.Enable:
								num = 6;
								break;
							case Lifecycle.Pause:
							case Lifecycle.EditorPause:
								num = 7;
								break;
							case Lifecycle.Resume:
							case Lifecycle.EditorResume:
								num = 0;
								break;
							case Lifecycle.Play:
								num = 8;
								break;
							}
							while (true)
							{
								switch (num)
								{
								default:
									((IDirectable)(current)).RootEnabled();
									break;
								case 0:
									actionClip3 = current as IActionClip;
									if (actionClip3 != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									flag = phase == (Lifecycle)7;
									((IActionClip)(actionClip3)).OnResume(((flag ? ((byte)1) : ((byte)0))) != 0);
									if (((IHasHandler)(actionClip3)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
									{
										num = 4;
										continue;
									}
									break;
								case 5:
									((IDirectable)(current)).RootDisabled();
									break;
								case 9:
									((IDirectable)(current)).RootDestroyed();
									break;
								case 4:
									((AActionClipHandler)(aActionClipHandler)).OnResume((ActionClip)(actionClip3 as ActionClip), ((flag ? ((byte)1) : ((byte)0))) != 0);
									break;
								case 3:
									((IActionClip)(actionClip2)).OnRootPlay();
									break;
								case 7:
									actionClip = current as IActionClip;
									if (actionClip != null)
									{
										num = 2;
										continue;
									}
									break;
								case 8:
									actionClip2 = current as IActionClip;
									if (actionClip2 != null)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									((IActionClip)(actionClip)).OnPause((((phase == (Lifecycle)5) ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Log.Error((Exception)(ex));
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((7270887));
			goto IL_0034;
		}

		private void ValidateViewBindings(List<IDirectable> items)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007b;
			IL_007b:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<IDirectable> list = default;
			Timeline timeline = default;
			while (true)
			{
				Timeline timeline2;
				List<IDirectable> list2;
				switch (num)
				{
				case 0:
					timeline2 = this;
					list2 = items;
					if (TraceRt.On)
					{
						list = list2;
						timeline = timeline2;
						num = 4;
						continue;
					}
					goto IL_00a7;
				case 4:
					timeline2 = timeline;
					list2 = list;
					TraceRt.WO((list2), (ExprUtility.Multiply((1718136485), (-635691062))));
					goto IL_00a7;
				case 2:
					if (validatedViewDirectables == items)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					{
						timeline.validatedViewDirectables = list;
						((Timeline)(this)).ValidateBoundDirectables((List<IDirectable>)(items));
						return;
					}
					IL_00a7:
					list = list2;
					timeline = timeline2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((448364347));
			goto IL_007b;
		}

		public void PreUpdateCutscene(FP delta)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_000b;
			IL_000b:
			FP fP2 = default;
			while (true)
			{
				FP fP3;
				switch (num)
				{
				case 4:
					fP3 = (((Timeline)(this)).currentTime) + (delta);
					goto IL_00d7;
				case 0:
					delta = (delta) * (((Timeline)(this)).playbackSpeed);
					num = ((((Timeline)(this)).playingDirection != PlayingDirection.Forwards) ? 2 : 4);
					continue;
				case 2:
					fP3 = (((Timeline)(this)).currentTime) - (delta);
					goto IL_00d7;
				case 3:
					{
						FP fP = fP2;
						((Timeline)(this)).PreSample((fP));
						return;
					}
					IL_00d7:
					fP2 = fP3;
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 123291129;
			long serializedValue = delta._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_002f;
		}

		public void UpdateCutscene(FP delta, bool nextFrame = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00e9;
			IL_00e9:
			num = 6;
			goto IL_000b;
			IL_000b:
			Timeline timeline9 = default;
			int num5 = default;
			Timeline timeline3 = default;
			int num3 = default;
			Timeline timeline4 = default;
			FP fP2 = default;
			Timeline timeline2 = default;
			Timeline timeline8 = default;
			Timeline timeline6 = default;
			FP fP5 = default;
			FP fP6 = default;
			while (true)
			{
				Timeline timeline5;
				FP fP3;
				FP fP4;
				Timeline timeline;
				int num2;
				Timeline timeline7;
				int num4;
				switch (num)
				{
				case 7:
					((Timeline)(timeline9)).playingDirection = (Timeline.PlayingDirection)(num5);
					return;
				case 4:
					num = ((!(((Timeline)(this)).currentTime) >= (((Timeline)(this)).playTimeMax)) ? 17 : 15);
					continue;
				case 9:
					if ((((Timeline)(this)).currentTime) <= (((Timeline)(this)).playTimeMin))
					{
						num = 16;
						continue;
					}
					return;
				case 15:
					((Timeline)(this)).ResetPointers();
					((Timeline)(this)).previousTime = (((Timeline)(this)).playTimeMin);
					((Timeline)(this)).currentTime = (((Timeline)(this)).playTimeMin);
					((Timeline)(this)).Sample();
					return;
				case 20:
					((Timeline)(timeline3)).playingDirection = (Timeline.PlayingDirection)(num3);
					goto IL_01e3;
				case 0:
					timeline5 = timeline4;
					fP3 = fP2;
					fP4 = delta;
					goto IL_04ca;
				case 18:
					if ((((Timeline)(this)).currentTime) >= (((Timeline)(this)).playTimeMax))
					{
						num = 19;
						continue;
					}
					goto IL_01ee;
				case 21:
					timeline = timeline2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04f5;
				case 14:
					if ((((Timeline)(this)).currentTime) >= (((Timeline)(this)).playTimeMax))
					{
						num = 13;
						continue;
					}
					goto IL_01e3;
				case 23:
					timeline7 = timeline8;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_051e;
				case 3:
					((Timeline)(this)).Stop();
					return;
				case 24:
					timeline5 = timeline4;
					fP3 = fP2;
					fP4 = -(delta);
					goto IL_04ca;
				case 5:
					if (!(((Timeline)(this)).playbackSpeed) >= ((FP)(0)))
					{
						timeline8 = this;
						num = 23;
					}
					else
					{
						timeline8 = this;
						num = 22;
					}
					continue;
				case 13:
					if (!(((Timeline)(this)).playbackSpeed) >= ((FP)(0)))
					{
						timeline2 = this;
						num = 21;
					}
					else
					{
						timeline2 = this;
						num = 8;
					}
					continue;
				case 1:
					if ((((Timeline)(this)).currentTime) <= (((Timeline)(this)).playTimeMin))
					{
						num = 5;
						continue;
					}
					return;
				case 12:
					((Timeline)(this)).Stop();
					return;
				case 22:
					timeline7 = timeline8;
					num4 = 0;
					goto IL_051e;
				case 11:
					((Timeline)(timeline6)).currentTime = ((fP5) + (fP6));
					((Timeline)(this)).Sample();
					switch (((Timeline)(this)).playingWrapMode)
					{
					case WrapMode.Loop:
						num = 4;
						break;
					case WrapMode.PingPong:
						num = 14;
						break;
					case WrapMode.Once:
						num = 18;
						break;
					default:
						return;
					}
					continue;
				case 19:
					if (((Timeline)(this)).playingDirection == PlayingDirection.Forwards)
					{
						num = 3;
						continue;
					}
					goto IL_01ee;
				case 17:
					if ((((Timeline)(this)).currentTime) <= (((Timeline)(this)).playTimeMin))
					{
						num = 10;
						continue;
					}
					return;
				case 6:
				{
					((Timeline)(this)).lockFrame = ((((nextFrame ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					delta = (delta) * (((Timeline)(this)).playbackSpeed);
					FP fP = ((Timeline)(this)).currentTime;
					if (((Timeline)(this)).playingDirection != PlayingDirection.Forwards)
					{
						fP2 = fP;
						timeline4 = this;
						num = 24;
					}
					else
					{
						fP2 = fP;
						timeline4 = this;
						num = 0;
					}
					continue;
				}
				case 16:
					if (((Timeline)(this)).playingDirection == (PlayingDirection)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						continue;
					}
					return;
				case 8:
					timeline = timeline2;
					num2 = 1;
					goto IL_04f5;
				case 10:
					{
						((Timeline)(this)).ResetPointers();
						((Timeline)(this)).currentTime = (((Timeline)(this)).playTimeMax);
						((Timeline)(this)).Sample();
						return;
					}
					IL_04f5:
					num3 = num2;
					timeline3 = timeline;
					num = 20;
					continue;
					IL_01ee:
					num = 9;
					continue;
					IL_04ca:
					fP6 = fP4;
					fP5 = fP3;
					timeline6 = timeline5;
					num = 11;
					continue;
					IL_01e3:
					num = 1;
					continue;
					IL_051e:
					num5 = num4;
					timeline9 = timeline7;
					num = 7;
					continue;
				}
				break;
			}
			int num6 = 91620535;
			long serializedValue = delta._serializedValue;
			TraceRt.E2((num6), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))), (nextFrame ? 1 : 0));
			goto IL_00e9;
		}

		public override string ToString()
		{
			return ZString.Format((string)("'{0}' Timeline"), (string)(((Timeline)(this)).name));
		}

		public void SetDeferViewClips(bool defer)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Timeline timeline = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 2:
					timeline2 = this;
					num3 = (defer ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline2;
						num = 3;
						continue;
					}
					goto IL_007a;
				case 3:
					timeline2 = timeline;
					num3 = TraceRt.WI((num2), (381987049));
					goto IL_007a;
				case 0:
					{
						timeline.viewClipsDeferred = (byte)num2 != 0;
						return;
					}
					IL_007a:
					num2 = num3;
					timeline = timeline2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((110395121), (defer ? 1 : 0));
			goto IL_0035;
		}

		public bool GetDeferViewClips()
		{
			return viewClipsDeferred;
		}

		public void PreInitialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00d7;
			IL_00d7:
			num = 1;
			goto IL_000b;
			IL_000b:
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				Timeline timeline2;
				int num3;
				switch (num)
				{
				case 2:
					timeline2 = timeline;
					num3 = TraceRt.WI((num2), (23738300));
					goto IL_00fb;
				case 1:
					((Timeline)(this)).InitializeTimePointers();
					((Timeline)(this)).currentTime = ((FP)(ExprUtility.Multiply((-1691519837), (0))));
					((Timeline)(this)).previousTime = ((FP)(ExprUtility.Multiply((-1691519837), (0))));
					timeline2 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						timeline = timeline2;
						num = 2;
						continue;
					}
					goto IL_00fb;
				case 3:
					{
						timeline.preInitialized = (byte)num2 != 0;
						return;
					}
					IL_00fb:
					num2 = num3;
					timeline = timeline2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((516516675));
			goto IL_00d7;
		}

		public void PreInitializeForPlayback(bool deferViewClips)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_005e;
			IL_005e:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					((Timeline)(this)).SetDeferViewClips(((deferViewClips ? ((byte)1) : ((byte)0))) != 0);
					((Timeline)(this)).Validate();
					goto IL_0024;
				case 1:
					if (((Timeline)(this)).directables != null)
					{
						num = 0;
						continue;
					}
					goto IL_002c;
				case 0:
					if (viewClipsDeferred == deferViewClips)
					{
						goto IL_0024;
					}
					goto IL_002c;
				case 2:
					{
						((Timeline)(this)).PreInitialize();
						return;
					}
					IL_0024:
					num = 2;
					continue;
					IL_002c:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((511559792), (deferViewClips ? 1 : 0));
			goto IL_005e;
		}

		public bool HasInvalidClip()
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_009b;
			IL_009b:
			num = 7;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			ActionClip actionClip = default;
			int num2 = default;
			int num4 = default;
			List<TimelineTrack> list2 = default;
			TimelineGroup timelineGroup = default;
			List<IActionClip> list = default;
			TimelineTrack timelineTrack = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0183;
				case 9:
					if (!((ActionClip)(actionClip)).isValid)
					{
						num = 4;
						continue;
					}
					goto IL_0135;
				case 6:
					num2 = 0;
					goto IL_02cf;
				case 17:
					if (num4 >= list2.Count)
					{
						goto IL_01e9;
					}
					num = 5;
					continue;
				case 16:
					num4 = 0;
					goto IL_0076;
				case 7:
					num = (Threader.isMainThread ? 2 : 0);
					continue;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					Log.LogWarning((string)("HasInvalidClip: not in main thread"));
					return (byte)(0) != 0;
				case 18:
					num2 += 1;
					goto IL_02cf;
				case 1:
					list2 = ((TimelineGroup)(timelineGroup)).tracks;
					if (list2 != null)
					{
						num = 16;
						continue;
					}
					goto IL_01e9;
				case 12:
					return (byte)(0) != 0;
				case 3:
					timelineGroup = groups[num3];
					if (timelineGroup != null)
					{
						num = 1;
						continue;
					}
					goto IL_01e9;
				case 21:
					num4 += 1;
					goto IL_0076;
				case 2:
					num = ((groups == null) ? 12 : 13);
					continue;
				case 19:
					list = ((TimelineTrack)(timelineTrack)).clips;
					if (list != null)
					{
						num = 6;
						continue;
					}
					goto IL_02a4;
				case 8:
					if (num2 >= list.Count)
					{
						goto IL_02a4;
					}
					num = 10;
					continue;
				case 5:
					timelineTrack = list2[num4];
					if (timelineTrack != null)
					{
						num = 19;
						continue;
					}
					goto IL_02a4;
				case 20:
					num = ((num3 >= groups.Count) ? 11 : 3);
					continue;
				case 13:
					num3 = 0;
					goto IL_0183;
				case 10:
					actionClip = list[num2] as ActionClip;
					if (actionClip != null)
					{
						num = 9;
						continue;
					}
					goto IL_0135;
				case 11:
					{
						return (byte)(0) != 0;
					}
					IL_0183:
					num = 20;
					continue;
					IL_0135:
					num = 18;
					continue;
					IL_0076:
					num = 17;
					continue;
					IL_01e9:
					num = 14;
					continue;
					IL_02a4:
					num = 21;
					continue;
					IL_02cf:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((0x65665A42 ^ 1941647227));
			goto IL_009b;
		}

		public T GetTrack<T>() where T : TimelineTrack
		{
			if (TraceRt.On)
			{
				TraceRt.E0((317786974));
			}
			foreach (TimelineGroup group in groups)
			{
				foreach (TimelineTrack item in ((TimelineGroup)(group)).tracks)
				{
					if (item is T result)
					{
						return result;
					}
				}
			}
			return null;
		}

		public T GetTrackInChildren<T>() where T : TimelineTrack
		{
			if (TraceRt.On)
			{
				TraceRt.E0((412543770));
			}
			foreach (TimelineGroup group in groups)
			{
				foreach (TimelineTrack item in ((TimelineGroup)(group)).tracks)
				{
					if (item is T result)
					{
						return result;
					}
					if (!(item is NestedTimelineTrack))
					{
						continue;
					}
					foreach (IActionClip item2 in ((TimelineTrack)(item)).clips)
					{
						if (item2 is CLIP_TimelineReference cLIP_TimelineReference && ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline != null)
						{
							T trackInChildren = ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline.GetTrackInChildren<T>();
							if (trackInChildren != null)
							{
								return trackInChildren;
							}
						}
					}
				}
			}
			return null;
		}

		public T GetTrackInParent<T>() where T : TimelineTrack
		{
			if (TraceRt.On)
			{
				TraceRt.E0((195466325));
			}
			foreach (TimelineGroup group in groups)
			{
				foreach (TimelineTrack item in ((TimelineGroup)(group)).tracks)
				{
					if (item is T result)
					{
						return result;
					}
				}
			}
			if (((Timeline)(this)).Parent is CLIP_TimelineReference cLIP_TimelineReference && ((ActionClip)(cLIP_TimelineReference)).root is Timeline timeline)
			{
				T trackInParent = timeline.GetTrackInParent<T>();
				if (trackInParent != null)
				{
					return trackInParent;
				}
			}
			return null;
		}

		[IteratorStateMachine(typeof(<GetTracks>d__203<>))]
		public IEnumerable<T> GetTracks<T>() where T : TimelineTrack
		{
			return new <GetTracks>d__203<T>(-2)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<GetTracksInChildren>d__204<>))]
		public IEnumerable<T> GetTracksInChildren<T>() where T : TimelineTrack
		{
			return new <GetTracksInChildren>d__204<T>(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<GetTracksInParent>d__205<>))]
		public IEnumerable<T> GetTracksInParent<T>() where T : TimelineTrack
		{
			return new <GetTracksInParent>d__205<T>(-2)
			{
				<>4__this = this
			};
		}

		public T GetClip<T>() where T : IActionClip
		{
			if (TraceRt.On)
			{
				TraceRt.E0((241865167));
			}
			foreach (TimelineGroup group in groups)
			{
				foreach (TimelineTrack item in ((TimelineGroup)(group)).tracks)
				{
					foreach (IActionClip item2 in ((TimelineTrack)(item)).clips)
					{
						if (item2 is T)
						{
							return (T)item2;
						}
					}
				}
			}
			return default;
		}

		public T GetClipInChildren<T>() where T : IActionClip
		{
			if (TraceRt.On)
			{
				TraceRt.E0((71447695));
			}
			foreach (TimelineGroup group in groups)
			{
				foreach (TimelineTrack item in ((TimelineGroup)(group)).tracks)
				{
					foreach (IActionClip item2 in ((TimelineTrack)(item)).clips)
					{
						if (item2 is T result)
						{
							return result;
						}
						if (item2 is CLIP_TimelineReference cLIP_TimelineReference && ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline != null)
						{
							T clipInChildren = ((CLIP_TimelineReference)(cLIP_TimelineReference)).RefTimeline.GetClipInChildren<T>();
							if (clipInChildren != null)
							{
								return clipInChildren;
							}
						}
					}
				}
			}
			return default;
		}

		public T GetClipInParent<T>() where T : IActionClip
		{
			if (TraceRt.On)
			{
				TraceRt.E0((239744320));
			}
			foreach (TimelineGroup group in groups)
			{
				foreach (TimelineTrack item in ((TimelineGroup)(group)).tracks)
				{
					foreach (IActionClip item2 in ((TimelineTrack)(item)).clips)
					{
						if (item2 is T)
						{
							return (T)item2;
						}
					}
				}
			}
			if (((Timeline)(this)).Parent is CLIP_TimelineReference cLIP_TimelineReference && ((ActionClip)(cLIP_TimelineReference)).root is Timeline timeline)
			{
				T clipInParent = timeline.GetClipInParent<T>();
				if (clipInParent != null)
				{
					return clipInParent;
				}
			}
			return default;
		}

		[IteratorStateMachine(typeof(<GetClips>d__209<>))]
		public IEnumerable<T> GetClips<T>() where T : IActionClip
		{
			return new <GetClips>d__209<T>(-2)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<GetClipsInChildren>d__210<>))]
		public IEnumerable<T> GetClipsInChildren<T>() where T : IActionClip
		{
			return new <GetClipsInChildren>d__210<T>(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<GetClipsInParent>d__211<>))]
		public IEnumerable<T> GetClipsInParent<T>() where T : IActionClip
		{
			return new <GetClipsInParent>d__211<T>(-2)
			{
				<>4__this = this
			};
		}

		public void OnBeforeSerialize()
		{
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
		}

		static Timeline()
		{
			VERSION_NUMBER = (FP)(-1232770557);
			Timeline.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_15_default;
			__obf_state_15_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Timeline.WrapMode>)(new UnmanagedFormatter<WrapMode>()));
				goto IL_0062;
			__obf_state_15_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TimelineGroup>>)(new ListFormatter<TimelineGroup>()));
				return;
			__obf_state_15_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Timeline.StopMode>)(new UnmanagedFormatter<StopMode>()));
				goto IL_013d;
			__obf_state_15_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Timeline[]>)(new ArrayFormatter<Timeline>()));
				goto IL_0121;
			__obf_state_15_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TimelineGroup>>())
				{
					goto __obf_state_15_4;
				}
				return;
			__obf_state_15_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Timeline>)(new TimelineFormatter()));
				goto IL_00db;
			__obf_state_15_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Timeline.StopMode>())
				{
					goto __obf_state_15_2;
				}
				goto IL_013d;
			__obf_state_15_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Timeline[]>())
				{
					goto __obf_state_15_0;
				}
				goto IL_0121;
			__obf_state_15_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Timeline.WrapMode>())
				{
					goto __obf_state_15_8;
				}
				goto IL_0062;
			__obf_state_15_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Timeline>())
					{
						goto __obf_state_15_9;
					}
					goto IL_00db;
				}
			IL_013d:
				goto __obf_state_15_7;
			IL_00db:
				goto __obf_state_15_5;
			IL_0062:
				goto __obf_state_15_1;
			IL_0121:
				goto __obf_state_15_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Timeline? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Id, in value._defaultWrapMode, in value._defaultStopMode, in value._playbackSpeed);
			writer.WriteValue(in value.groups);
			writer.WriteUnmanaged(in value._length);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value._viewTimeMin);
			}
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value._viewTimeMax);
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Timeline? value)
		{
			int num = 45;
			int id = default;
			WrapMode wrapMode = default;
			StopMode stopMode = default;
			FP fP4 = default;
			List<TimelineGroup> list = default;
			FP fP = default;
			FP fP2 = default;
			FP fP3 = default;
			byte b = default;
			byte b2 = default;
			Timeline timeline = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Timeline.WrapMode>(out *(Timeline.WrapMode*)((UIntPtr)(&wrapMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Timeline.StopMode>(out *(Timeline.StopMode*)((UIntPtr)(&stopMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineGroup>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (!MemoryPackSerializer.release)
					{
						num = 44;
						break;
					}
					goto IL_059a;
				case 65:
					id = ExprUtility.Multiply((-1691519837), (0));
					wrapMode = (WrapMode)(0);
					stopMode = (StopMode)ExprUtility.Multiply((-1691519837), (0));
					fP4 = default;
					list = null;
					fP = default;
					fP2 = default;
					fP3 = default;
					goto IL_098f;
				case 72:
					value.Id = id;
					goto IL_08d3;
				case 27:
					value._viewTimeMax = fP3;
					goto IL_0b93;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_086a;
				case 18:
					value._playbackSpeed = fP4;
					goto IL_0429;
				case 69:
					value.Id = id;
					value._defaultWrapMode = wrapMode;
					value._defaultStopMode = stopMode;
					value._playbackSpeed = fP4;
					value.groups = list;
					value._length = fP;
					if (MemoryPackSerializer.release)
					{
						num = 23;
						break;
					}
					goto IL_0669;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Timeline.StopMode>(out *(Timeline.StopMode*)((UIntPtr)(&stopMode)));
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0947;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					_ = 6;
					goto IL_0947;
				case 59:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineGroup>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0947;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Timeline.WrapMode>(out *(Timeline.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0947;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					goto IL_01a4;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_0947;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_059a;
				case 49:
					return;
				case 67:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 61;
						break;
					}
					goto IL_0947;
				case 50:
					value._defaultWrapMode = wrapMode;
					goto IL_06f0;
				case 58:
					id = value.Id;
					wrapMode = value._defaultWrapMode;
					stopMode = value._defaultStopMode;
					fP4 = value._playbackSpeed;
					list = value.groups;
					fP = value._length;
					if (!MemoryPackSerializer.release)
					{
						fP2 = default;
						goto IL_0908;
					}
					num = 19;
					break;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Timeline)), ((b2)), ((b)));
					goto IL_0b93;
				case 6:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_06f0;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Timeline.WrapMode, Timeline.StopMode, FP>(out *(int*)((UIntPtr)(&id)), out *(Timeline.WrapMode*)((UIntPtr)(&wrapMode)), out *(Timeline.StopMode*)((UIntPtr)(&stopMode)), out *(FP*)((UIntPtr)(&fP4)));
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<TimelineGroup>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					num = (MemoryPackSerializer.release ? 7 : 31);
					break;
				case 16:
					num = ((value == null) ? 22 : 26);
					break;
				case 26:
					id = value.Id;
					wrapMode = value._defaultWrapMode;
					stopMode = value._defaultStopMode;
					fP4 = value._playbackSpeed;
					list = value.groups;
					fP = value._length;
					if (!MemoryPackSerializer.release)
					{
						fP2 = default;
						goto IL_05a6;
					}
					num = 0;
					break;
				case 1:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0b93;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 4)
					{
						num = 59;
						break;
					}
					goto IL_0947;
				case 46:
				{
					Timeline? obj = value;
					if (obj == null)
					{
						timeline = obj;
						num = 49;
					}
					else
					{
						timeline = obj;
						num = 68;
					}
					break;
				}
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineGroup>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 73;
						break;
					}
					goto IL_0947;
				case 14:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 16);
					break;
				case 36:
					value._playbackSpeed = fP4;
					goto IL_073c;
				case 39:
					value._length = fP;
					goto IL_0b93;
				case 56:
					if (value == null)
					{
						goto IL_01a4;
					}
					goto IL_05e9;
				case 24:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_073c;
				case 5:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0a6d;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					goto IL_032c;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					goto IL_05e9;
				case 52:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0429;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0198;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0947;
				case 20:
					value = null;
					goto IL_0b93;
				case 41:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03ae;
				case 57:
					if (b != 7)
					{
						if (!MemoryPackSerializer.release)
						{
							num = 21;
							break;
						}
						goto IL_032c;
					}
					goto IL_0947;
				case 62:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_05c5;
				case 47:
					value._viewTimeMax = fP3;
					goto IL_0b93;
				case 73:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
						if (!MemoryPackSerializer.release)
						{
							num = 11;
							break;
						}
						goto IL_0684;
					}
					goto IL_0947;
				case 17:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_02fa;
				case 64:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0b93;
				case 70:
					value.groups = list;
					goto IL_038a;
				case 43:
					fP3 = default;
					goto IL_01a4;
				case 71:
					if (5 <= b)
					{
						num = 70;
						break;
					}
					goto IL_038a;
				case 53:
					value._length = fP;
					goto IL_02fa;
				case 30:
					if (b != 8)
					{
					}
					goto IL_0947;
				case 23:
					value._viewTimeMin = fP2;
					goto IL_0669;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Timeline.WrapMode>(out *(Timeline.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0947;
				case 32:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_05f5;
				case 2:
					fP3 = value._viewTimeMax;
					goto IL_0730;
				case 4:
					value._defaultStopMode = stopMode;
					goto IL_05f5;
				case 12:
					num = ((b > b2) ? 37 : 60);
					break;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Timeline.StopMode>(out *(Timeline.StopMode*)((UIntPtr)(&stopMode)));
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0947;
				case 25:
					value.Id = id;
					goto IL_0198;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 20;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 6);
					num = 14;
					break;
				case 0:
					fP2 = value._viewTimeMin;
					goto IL_05a6;
				case 60:
					num = ((value == null) ? 65 : 58);
					break;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_0684;
				case 38:
					value._defaultWrapMode = wrapMode;
					goto IL_03ae;
				case 7:
					fP2 = default;
					goto IL_086a;
				case 35:
					value = new Timeline();
					num = (MemoryPackSerializer.release ? 54 : 66);
					break;
				case 29:
					value._defaultStopMode = stopMode;
					goto IL_05c5;
				case 48:
					value.groups = list;
					goto IL_0a6d;
				case 3:
					if (7 <= b)
					{
						num = 63;
						break;
					}
					goto IL_021b;
				case 10:
					fP3 = value._viewTimeMax;
					goto IL_098f;
				case 63:
					value._viewTimeMin = fP2;
					goto IL_021b;
				case 19:
					fP2 = value._viewTimeMin;
					goto IL_0908;
				case 66:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 72;
						break;
					}
					goto IL_08d3;
				case 68:
					{
						((Timeline)(timeline)).OnAfterDeserialize();
						return;
					}
					IL_021b:
					num = 1;
					break;
					IL_098f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 67 : 9);
						break;
					}
					goto IL_0947;
					IL_05a6:
					if (MemoryPackSerializer.release)
					{
						num = 2;
						break;
					}
					fP3 = default;
					goto IL_0730;
					IL_0730:
					num = 8;
					break;
					IL_0669:
					if (MemoryPackSerializer.release)
					{
						num = 47;
						break;
					}
					goto IL_0b93;
					IL_05e9:
					num = 69;
					break;
					IL_0429:
					num = 71;
					break;
					IL_05f5:
					num = 52;
					break;
					IL_038a:
					num = 17;
					break;
					IL_086a:
					num = (MemoryPackSerializer.release ? 43 : 55);
					break;
					IL_02fa:
					num = 3;
					break;
					IL_059a:
					if (!MemoryPackSerializer.release)
					{
						num = 13;
						break;
					}
					goto IL_05e9;
					IL_0908:
					if (MemoryPackSerializer.release)
					{
						num = 10;
						break;
					}
					fP3 = default;
					goto IL_098f;
					IL_0684:
					num = 57;
					break;
					IL_0947:
					num = 56;
					break;
					IL_05c5:
					num = 24;
					break;
					IL_06f0:
					num = 32;
					break;
					IL_03ae:
					num = 62;
					break;
					IL_0b93:
					num = 46;
					break;
					IL_0198:
					num = 41;
					break;
					IL_032c:
					num = 30;
					break;
					IL_0a6d:
					num = 64;
					break;
					IL_073c:
					num = 5;
					break;
					IL_01a4:
					num = 35;
					break;
					IL_08d3:
					num = 6;
					break;
				}
			}
		}
	}
}

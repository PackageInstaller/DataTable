namespace Game.Base.UniScript.TL
{
	public abstract class AActionClipHandler<T> : AActionClipHandler where T : class
	{
		private static readonly bool DefaultAllowOnWorker = (typeof(T).IsDefined(typeof(ViewScriptAttribute), (byte)(1) != 0) ? 1 : 0) == 0;

		private static readonly Type[] ClipTimeSignature;

		private readonly bool updateOverridden;

		private readonly bool timeUpdateOverridden;

		private readonly bool viewUpdateOverridden;

		public override bool AllowOnWorker => DefaultAllowOnWorker;

		protected AActionClipHandler()
		{
			Type type = GetType();
			updateOverridden = IsTimeMethodOverridden(type, "OnUpdate");
			timeUpdateOverridden = IsTimeMethodOverridden(type, "OnTimeUpdate");
			viewUpdateOverridden = IsTimeMethodOverridden(type, "OnViewUpdate");
		}

		private static bool IsTimeMethodOverridden(Type type, string name)
		{
			MethodInfo method = type.GetMethod(name, (BindingFlags)(20), null, ClipTimeSignature, null);
			if (method != null)
			{
				return method.DeclaringType != typeof(AActionClipHandler<T>);
			}
			return (byte)(0) != 0;
		}

		[LogTrackIgnore]
		private unsafe void Defer(ActionClip clip, long extra)
		{
			PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionClipHandler.CallInvoker), (this), (clip), (extra));
			BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public virtual bool OnInitialize(T clip)
		{
			return (byte)(1) != 0;
		}

		internal override void ReplayClipUpdate(ActionClip clip, FP time)
		{
			OnUpdate(clip as T, time);
		}

		internal override void ReplayClipTimeUpdate(ActionClip clip, FP time)
		{
			OnTimeUpdate(clip as T, time);
		}

		internal override void ReplayClipViewUpdate(ActionClip clip, FP time)
		{
			OnViewUpdate(clip as T, time);
		}

		[LogTrackIgnore]
		internal override void ReplayInitialize(ActionClip clip)
		{
			OnInitialize(clip as T);
		}

		[LogTrackIgnore]
		internal override void ReplayEnter(ActionClip clip)
		{
			Enter(clip as T);
		}

		[LogTrackIgnore]
		internal override void ReplayReverseEnter(ActionClip clip)
		{
			ReverseEnter(clip as T);
		}

		[LogTrackIgnore]
		internal override void ReplayExit(ActionClip clip)
		{
			Exit(clip as T);
		}

		[LogTrackIgnore]
		internal override void ReplayResume(ActionClip clip, bool inEditor)
		{
			OnResume(clip as T, inEditor);
		}

		[LogTrackIgnore]
		internal override void ReplayRootDisabled(ActionClip clip)
		{
			OnRootDisabled(clip as T);
		}

		[LogTrackIgnore]
		internal override void ReplayRootDestroyed(ActionClip clip)
		{
			RootDestroyed(clip as T);
		}

		public override bool OnInitialize(ActionClip clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((474109230));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				return OnInitialize(clip as T);
			}
			Defer(clip, ExprUtility.Xor((-2097817526), (-2097817525)));
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public virtual void Enter(T clip)
		{
			OnEnter(clip);
		}

		public override void Enter(ActionClip clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((462605535));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				Enter(clip as T);
			}
			else
			{
				Defer(clip, 2);
			}
		}

		public virtual void OnEnter(T clip)
		{
		}

		public virtual void ReverseEnter(T clip)
		{
			OnReverseEnter(clip);
		}

		public override void ReverseEnter(ActionClip clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((531358921));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				ReverseEnter(clip as T);
			}
			else
			{
				Defer(clip, 3);
			}
		}

		public virtual void OnReverseEnter(T clip)
		{
		}

		public virtual void Exit(T clip)
		{
			OnExit(clip);
		}

		public override void Exit(ActionClip clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((323017001));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				Exit(clip as T);
			}
			else
			{
				Defer(clip, ExprUtility.Add((2018297415), (-2018297411)));
			}
		}

		public virtual void OnExit(T clip)
		{
		}

		public virtual void OnUpdate(T clip, FP time)
		{
		}

		public unsafe override void OnUpdate(ActionClip clip, FP time)
		{
			if (TraceRt.On)
			{
				int num = 288297282;
				long serializedValue = time._serializedValue;
				TraceRt.E1((num), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			}
			if (updateOverridden)
			{
				if (((AActionClipHandler)(this)).AllowOnWorker)
				{
					OnUpdate(clip as T, time);
					return;
				}
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionClipHandler.UpdateCommandInvoker), (this), (clip), (((FP*)((nint)(&time)))->RawValue));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		public virtual void OnTimeUpdate(T clip, FP time)
		{
		}

		public unsafe override void OnTimeUpdate(ActionClip clip, FP time)
		{
			if (TraceRt.On)
			{
				int num = 485361345;
				long serializedValue = time._serializedValue;
				TraceRt.E1((num), ((int)(serializedValue ^ (serializedValue >> 32))));
			}
			if (timeUpdateOverridden)
			{
				if (((AActionClipHandler)(this)).AllowOnWorker)
				{
					OnTimeUpdate(clip as T, time);
					return;
				}
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionClipHandler.TimeUpdateCommandInvoker), (this), (clip), (((FP*)((nint)(&time)))->RawValue));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(0))) != 0);
			}
		}

		public virtual void OnViewUpdate(T clip, FP time)
		{
		}

		public unsafe override void OnViewUpdate(ActionClip clip, FP time)
		{
			if (TraceRt.On)
			{
				int num = 138088061;
				long serializedValue = time._serializedValue;
				TraceRt.E1((num), ((int)(serializedValue ^ (serializedValue >> 32))));
			}
			if (viewUpdateOverridden)
			{
				if (((AActionClipHandler)(this)).AllowOnWorker)
				{
					OnViewUpdate(clip as T, time);
					return;
				}
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AActionClipHandler.ViewUpdateCommandInvoker), (this), (clip), (((FP*)((nint)(&time)))->RawValue));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(0))) != 0);
			}
		}

		public virtual void OnResume(T clip, bool inEditor = false)
		{
		}

		public override void OnResume(ActionClip clip, bool inEditor = false)
		{
			if (TraceRt.On)
			{
				TraceRt.E1((342497402), (inEditor ? 1 : 0));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				OnResume(clip as T, inEditor);
			}
			else
			{
				Defer(clip, inEditor ? (-1712545391 + -8668521389313794444L) : 5);
			}
		}

		public virtual void OnRootDisabled(T clip)
		{
		}

		public override void OnRootDisabled(ActionClip clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((189891646));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				OnRootDisabled(clip as T);
			}
			else
			{
				Defer(clip, 6);
			}
		}

		public virtual void RootDestroyed(T clip)
		{
			OnRootDestroyed(clip);
		}

		public override void RootDestroyed(ActionClip clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((261505728));
			}
			if (((AActionClipHandler)(this)).AllowOnWorker)
			{
				RootDestroyed(clip as T);
			}
			else
			{
				Defer(clip, 7);
			}
		}

		public virtual void OnRootDestroyed(T clip)
		{
		}

		public virtual void OnViewSeek(T clip, FP elapsed)
		{
		}

		public override void OnViewSeek(ActionClip clip, FP elapsed)
		{
			OnViewSeek(clip as T, elapsed);
		}

		static AActionClipHandler()
		{
			Type[] array = new Type[2];
			array[0] = typeof(T);
			array[1] = typeof(FP);
			ClipTimeSignature = array;
		}
	}
}

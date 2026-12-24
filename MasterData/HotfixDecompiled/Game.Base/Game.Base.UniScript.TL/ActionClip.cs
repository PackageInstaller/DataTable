namespace Game.Base.UniScript.TL
{
	[Attachable(new Type[] { typeof(ActionTrack) })]
	public abstract class ActionClip : IActionClip, IDirectable, IHasHandler
	{
		private sealed class ViewCallbackInvoker : IPresentationCommandInvoker, IPresentationCommandDiscard
		{
			public static readonly ViewCallbackInvoker Instance = new ViewCallbackInvoker();

			[LogTrackIgnore]
			public void Execute(object target, object argument, long extra)
			{
				int num = 2;
				ViewTickArgs viewTickArgs = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						FP time = viewTickArgs.Time;
						FP previous = viewTickArgs.Previous;
						((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Release((ViewTickArgs)(viewTickArgs));
						((ActionClip)((ActionClip)target)).RunViewTick((extra), (time), (previous));
						return;
					}
					default:
						viewTickArgs = argument as ViewTickArgs;
						num = ((viewTickArgs == null) ? 1 : 0);
						break;
					case 1:
						((ActionClip)((ActionClip)target)).RunView((extra));
						return;
					}
				}
			}

			public void Discard(object argument)
			{
				int num = 0;
				ViewTickArgs viewTickArgs = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Release((ViewTickArgs)(viewTickArgs));
						return;
					}
					viewTickArgs = argument as ViewTickArgs;
					if (viewTickArgs != null)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		[fsSerializeAs("_uid")]
		[MemoryPackOrder(-15)]
		[fsHideInInspector]
		public int _uid;

		[fsSerializeAs("_id")]
		[MemoryPackOrder(-50)]
		public int _id;

		[fsSerializeAs("_startTime")]
		[MemoryPackOrder(-49)]
		[fsHideInInspector]
		public FP _startTime;

		protected AHandler _handlerCache;

		protected bool bFindHandler;

		private int _viewScriptState;

		[NonSerialized]
		internal bool viewSeekSkipped;

		private const long ViewInit = 1L;

		private const long ViewEnter = 2L;

		private const long ViewExit = 3L;

		private const long ViewReverseEnter = 4L;

		private const long ViewReverse = 5L;

		private const long ViewRootEnabled = 6L;

		private const long ViewRootDisabled = 7L;

		private const long ViewRootDestroyed = 8L;

		private const long ViewUpdate = 9L;

		private const long ViewTimeUpdate = 10L;

		private const long ViewRootUpdated = 11L;

		private IDirectable _parent;

		[fsSerializeAs("enable")]
		[MemoryPackOrder(-48)]
		public bool _enable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[NonSerialized]
		private bool _breakPoint;

		public int UID
		{
			get
			{
				int num = 1;
				int result = default;
				int num2 = default;
				ActionClip actionClip = default;
				while (true)
				{
					ActionClip actionClip2;
					int num3;
					switch (num)
					{
					case 2:
						return _uid;
					case 4:
						actionClip2 = this;
						num3 = (result = TimelineHelper.NewIntGuid());
						if (TraceRt.On)
						{
							num2 = num3;
							actionClip = actionClip2;
							num = 0;
							break;
						}
						goto IL_007e;
					case 0:
						actionClip2 = actionClip;
						num3 = TraceRt.WI((num2), (322500919));
						goto IL_007e;
					default:
						num = ((_uid == 0) ? 4 : 2);
						break;
					case 3:
						{
							actionClip._uid = num2;
							return result;
						}
						IL_007e:
						num2 = num3;
						actionClip = actionClip2;
						num = 3;
						break;
					}
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0039;
				IL_0039:
				num = 1;
				goto IL_0008;
				IL_0008:
				ActionClip actionClip = default;
				int num2 = default;
				while (true)
				{
					ActionClip actionClip2;
					int num3;
					switch (num)
					{
					case 0:
						actionClip2 = actionClip;
						num3 = TraceRt.WI((num2), (96425291));
						goto IL_0080;
					case 1:
						actionClip2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							actionClip = actionClip2;
							num = 0;
							continue;
						}
						goto IL_0080;
					case 3:
						{
							actionClip._uid = num2;
							return;
						}
						IL_0080:
						num2 = num3;
						actionClip = actionClip2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((485869549), (value));
				goto IL_0039;
			}
		}

		public int ID
		{
			get
			{
				return _id;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0055;
				IL_0055:
				num = 2;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				ActionClip actionClip = default;
				while (true)
				{
					ActionClip actionClip2;
					int num3;
					switch (num)
					{
					case 2:
						actionClip2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							actionClip = actionClip2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 0:
						actionClip2 = actionClip;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((1819337311), (1933419875))));
						goto IL_008c;
					case 1:
						{
							actionClip._id = num2;
							return;
						}
						IL_008c:
						num2 = num3;
						actionClip = actionClip2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((481752748), (value));
				goto IL_0055;
			}
		}

		private bool IsViewScriptClip
		{
			get
			{
				int num = 2;
				ActionClip actionClip4 = default;
				int num4 = default;
				ActionClip actionClip3 = default;
				int num3 = default;
				ActionClip actionClip = default;
				while (true)
				{
					ActionClip actionClip2;
					int num2;
					ActionClip actionClip5;
					int num5;
					switch (num)
					{
					case 1:
						actionClip2 = actionClip4;
						num2 = TraceRt.WI((num4), (0x316F81D2 ^ 690355707));
						goto IL_0100;
					case 4:
						actionClip2 = actionClip3;
						num2 = num3;
						if (TraceRt.On)
						{
							num4 = num2;
							actionClip4 = actionClip2;
							num = 1;
							break;
						}
						goto IL_0100;
					case 6:
						actionClip5 = actionClip;
						num5 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00e4;
					case 3:
						actionClip5 = actionClip;
						num5 = -1;
						goto IL_00e4;
					case 7:
						actionClip4._viewScriptState = num4;
						goto IL_0097;
					default:
						if (_viewScriptState == 0)
						{
							num = 0;
							break;
						}
						goto IL_0097;
					case 0:
						if (!((Type)(GetType())).RTIsDefined<ViewScriptAttribute>((((byte)(1))) != 0))
						{
							actionClip = this;
							num = 3;
						}
						else
						{
							actionClip = this;
							num = 6;
						}
						break;
					case 5:
						{
							return _viewScriptState > 0;
						}
						IL_0100:
						num4 = num2;
						actionClip4 = actionClip2;
						num = 7;
						break;
						IL_0097:
						num = 5;
						break;
						IL_00e4:
						num3 = num5;
						actionClip3 = actionClip5;
						num = 4;
						break;
					}
				}
			}
		}

		public IDirector root
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((ActionClip)(this)).parent == null)
						{
							return null;
						}
						break;
					case 1:
						return ((IDirectable)(((ActionClip)(this)).parent)).root;
					}
					num = 1;
				}
			}
		}

		public IDirectable parent
		{
			get
			{
				return _parent;
			}
			private set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				IDirectable directable = default;
				ActionClip actionClip = default;
				while (true)
				{
					ActionClip actionClip2;
					IDirectable directable2;
					switch (num)
					{
					case 0:
						actionClip2 = this;
						directable2 = value;
						if (TraceRt.On)
						{
							directable = directable2;
							actionClip = actionClip2;
							num = 3;
							continue;
						}
						goto IL_0074;
					case 3:
						actionClip2 = actionClip;
						directable2 = directable;
						TraceRt.WO((directable2), (509360991));
						goto IL_0074;
					case 1:
						{
							actionClip._parent = directable;
							return;
						}
						IL_0074:
						directable = directable2;
						actionClip = actionClip2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((92813708));
				goto IL_0020;
			}
		}

		public IActor actor
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((ActionClip)(this)).parent == null)
						{
							return null;
						}
						break;
					case 1:
						return ((IDirectable)(((ActionClip)(this)).parent)).actor;
					}
					num = 1;
				}
			}
		}

		public object rootNode
		{
			get
			{
				int num = 1;
				Timeline timeline = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					case 0:
						return ((Timeline)(timeline)).RootNode;
					}
					Timeline obj = ((ActionClip)(this)).root as Timeline;
					if (obj == null)
					{
						timeline = obj;
						num = 2;
					}
					else
					{
						timeline = obj;
						num = 0;
					}
				}
			}
		}

		public TimelineGroup Group
		{
			get
			{
				int num = 0;
				TimelineTrack timelineTrack = default;
				while (true)
				{
					switch (num)
					{
					default:
						timelineTrack = ((ActionClip)(this)).parent as TimelineTrack;
						if (timelineTrack == null)
						{
							return null;
						}
						break;
					case 1:
						return ((TimelineTrack)(timelineTrack)).parent as TimelineGroup;
					}
					num = 1;
				}
			}
		}

		public IEnumerable<IDirectable> children => null;

		public virtual string name => GetType().Name;

		public virtual FP startTime
		{
			get
			{
				return _startTime;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0102;
				IL_0102:
				num = 1;
				goto IL_0008;
				IL_0008:
				ActionClip actionClip2 = default;
				FP fP2 = default;
				while (true)
				{
					ActionClip actionClip;
					FP fP;
					switch (num)
					{
					case 1:
						if ((_startTime) != (value))
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						actionClip2._startTime = fP2;
						((ActionClip)(this)).blendIn = (TSMath.Clamp((((ActionClip)(this)).blendIn), (FP.Zero), ((((ActionClip)(this)).length) - (((ActionClip)(this)).blendOut))));
						((ActionClip)(this)).blendOut = (TSMath.Clamp((((ActionClip)(this)).blendOut), (FP.Zero), ((((ActionClip)(this)).length) - (((ActionClip)(this)).blendIn))));
						return;
					case 2:
						actionClip = this;
						fP = TSMath.Max((value), (FP.Zero));
						if (TraceRt.On)
						{
							fP2 = fP;
							actionClip2 = actionClip;
							num = 4;
							continue;
						}
						goto IL_0172;
					case 4:
						{
							actionClip = actionClip2;
							fP = __TraceHelpers.W_FP((fP2), (527426566));
							goto IL_0172;
						}
						IL_0172:
						fP2 = fP;
						actionClip2 = actionClip;
						num = 0;
						continue;
					}
					break;
				}
				int num2 = 54153444;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_0102;
			}
		}

		public int startFrameIndex
		{
			get
			{
				return TSMath.RoundToInt(((_startTime) / (EngineTime.fixedDeltaTime_Orignal)));
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0061;
				IL_0061:
				num = 0;
				goto IL_0008;
				IL_0008:
				ActionClip actionClip = default;
				FP fP = default;
				while (true)
				{
					ActionClip actionClip2;
					FP fP2;
					switch (num)
					{
					case 2:
						actionClip2 = actionClip;
						fP2 = __TraceHelpers.W_FP((fP), (432922572));
						goto IL_0099;
					case 0:
						actionClip2 = this;
						fP2 = ((FP)(value)) * (EngineTime.fixedDeltaTime_Orignal);
						if (TraceRt.On)
						{
							fP = fP2;
							actionClip = actionClip2;
							num = 2;
							continue;
						}
						goto IL_0099;
					case 1:
						{
							actionClip._startTime = fP;
							return;
						}
						IL_0099:
						fP = fP2;
						actionClip = actionClip2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((496710020), (value));
				goto IL_0061;
			}
		}

		public FP endTime
		{
			get
			{
				return TSMath.Min(((((ActionClip)(this)).startTime) + (((ActionClip)(this)).length)), (((IDirector)(((ActionClip)(this)).root)).length));
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_0153;
				IL_0153:
				num = 1;
				goto IL_000b;
				IL_000b:
				while (true)
				{
					switch (num)
					{
					case 2:
						((ActionClip)(this)).length = (TSMath.Max(((value) - (((ActionClip)(this)).startTime)), (FP.Zero)));
						((ActionClip)(this)).blendOut = (TSMath.Clamp((((ActionClip)(this)).blendOut), (FP.Zero), ((((ActionClip)(this)).length) - (((ActionClip)(this)).blendIn))));
						((ActionClip)(this)).blendIn = (TSMath.Clamp((((ActionClip)(this)).blendIn), (FP.Zero), ((((ActionClip)(this)).length) - (((ActionClip)(this)).blendOut))));
						return;
					case 1:
						if (((((ActionClip)(this)).startTime) + (((ActionClip)(this)).length)) != (value))
						{
							goto IL_0022;
						}
						return;
					}
					break;
					IL_0022:
					num = 2;
				}
				int num2 = 297043811;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0153;
			}
		}

		public int endFrameIndexWithoutClamp => TSMath.RoundToInt((((((ActionClip)(this)).startTime) + (((ActionClip)(this)).length)) / (EngineTime.fixedDeltaTime_Orignal)));

		public int endFrameIndex
		{
			get
			{
				return TSMath.RoundToInt(((((ActionClip)(this)).endTime) / (EngineTime.fixedDeltaTime_Orignal)));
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
				switch (num)
				{
				case 0:
					((ActionClip)(this)).endTime = (((FP)(value)) * (EngineTime.fixedDeltaTime_Orignal));
					return;
				}
				TraceRt.E1((349654482 ^ 0xCC3DDFB), (value));
				goto IL_0020;
			}
		}

		public int frameIndex => TSMath.Max((0), (ExprUtility.Subtract((((IDirector)(((ActionClip)(this)).root)).currentFrame), (((ActionClip)(this)).startFrameIndex))));

		public int frames => TSMath.RoundToInt(((((ActionClip)(this)).length) / (EngineTime.fixedDeltaTime_Orignal)));

		public bool isActive
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((ActionClip)(this)).isValid)
						{
							num = 2;
							break;
						}
						goto IL_0064;
					default:
						num = ((((ActionClip)(this)).parent != null) ? 5 : 0);
						break;
					case 2:
						return _enable;
					case 0:
						return (byte)(0) != 0;
					case 5:
						if (((IDirectable)(((ActionClip)(this)).parent)).isActive)
						{
							num = 1;
							break;
						}
						goto IL_0064;
					case 4:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0064:
						num = 4;
						break;
					}
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0044;
				IL_0044:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				ActionClip actionClip = default;
				while (true)
				{
					ActionClip actionClip2;
					int num3;
					switch (num)
					{
					case 0:
						actionClip2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actionClip = actionClip2;
							num = 3;
							continue;
						}
						goto IL_007a;
					case 3:
						actionClip2 = actionClip;
						num3 = TraceRt.WI((num2), (51600576));
						goto IL_007a;
					case 1:
						{
							actionClip._enable = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						actionClip = actionClip2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((27258511), (value ? 1 : 0));
				goto IL_0044;
			}
		}

		public bool isCollapsed
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						return ((IDirectable)(((ActionClip)(this)).parent)).isCollapsed;
					}
					num = ((((ActionClip)(this)).parent != null) ? 2 : 1);
				}
			}
		}

		public bool isLocked
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					case 1:
						return ((IDirectable)(((ActionClip)(this)).parent)).isLocked;
					}
					num = ((((ActionClip)(this)).parent != null) ? 1 : 0);
				}
			}
		}

		public virtual FP length
		{
			get
			{
				return (FP)(0);
			}
			set
			{
			}
		}

		public virtual FP blendIn
		{
			get
			{
				return (FP)(0);
			}
			set
			{
			}
		}

		public virtual FP blendOut
		{
			get
			{
				return (FP)(0);
			}
			set
			{
			}
		}

		public virtual bool canCrossBlend => (byte)(0) != 0;

		public virtual string info
		{
			get
			{
				int num = 2;
				NameAttribute nameAttribute = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return nameAttribute.name;
					case 0:
						return ((string)(GetType().Name)).SplitCamelCase();
					}
					nameAttribute = ((Type)(GetType())).RTGetAttribute<NameAttribute>((((byte)(1))) != 0);
					num = ((nameAttribute != null) ? 1 : 0);
				}
			}
		}

		public virtual bool isValid => ((ActionClip)(this)).actor != null;

		public virtual TransformSpace defaultTransformSpace => (TransformSpace)ExprUtility.Multiply((-1691519837), (0));

		public virtual bool preSample => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public bool isBreakPoint
		{
			get
			{
				return _breakPoint;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_005f;
				IL_005f:
				num = 1;
				goto IL_0008;
				IL_0008:
				ActionClip actionClip = default;
				int num2 = default;
				while (true)
				{
					ActionClip actionClip2;
					int num3;
					switch (num)
					{
					case 2:
						actionClip2 = actionClip;
						num3 = TraceRt.WI((num2), (125101955));
						goto IL_007a;
					case 1:
						actionClip2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actionClip = actionClip2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							actionClip._breakPoint = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						actionClip = actionClip2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((28754906), (value ? 1 : 0));
				goto IL_005f;
			}
		}

		public T GetHandler<T>() where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((211529774));
			}
			if (!bFindHandler)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (14393517));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler);
				T val = handler;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (133216009));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				return null;
			}
			return _handlerCache as T;
		}

		public bool TryGetHandler<T>(out T handler) where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((373160632));
			}
			if (!bFindHandler)
			{
				int num = ExprUtility.Xor((-2097817526), (-2097817525));
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (1424605531 ^ 0x453BFC83));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler2);
				T val = handler2;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (32430662));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				handler = null;
				return (byte)(0) != 0;
			}
			handler = _handlerCache as T;
			return handler != null;
		}

		[LogTrackIgnore]
		private unsafe void DispatchView(long kind)
		{
			PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (null), (kind));
			BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
		}

		private bool DispatchViewInitialize()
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
				((ActionClip)(this)).DispatchView((1));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			TraceRt.E0((248015818));
			goto IL_0021;
		}

		[LogTrackIgnore]
		private void RunView(long extra)
		{
			int num = 6;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 3:
					((ActionClip)(this)).OnRootDisabled();
					return;
				case 9:
					((ActionClip)(this)).OnExit();
					return;
				case 0:
					((ActionClip)(this)).OnRootEnabled();
					return;
				case 10:
					switch ((int)num3)
					{
					default:
						return;
					case 6:
						num = 3;
						break;
					case 5:
						num = 0;
						break;
					case 2:
						num = 9;
						break;
					case 7:
						num = 7;
						break;
					case 4:
						num = 2;
						break;
					case 3:
						num = 4;
						break;
					case 0:
						num = 8;
						break;
					case 1:
						num = 5;
						break;
					}
					break;
				case 4:
					((ActionClip)(this)).OnReverseEnter();
					return;
				default:
				{
					long num2 = extra - ExprUtility.Xor((-2097817526), (-2097817525));
					if ((ulong)num2 > (ulong)7)
					{
						num3 = num2;
						num = 1;
					}
					else
					{
						num3 = num2;
						num = 10;
					}
					break;
				}
				case 8:
					((ActionClip)(this)).OnInitialize();
					return;
				case 5:
					((ActionClip)(this)).OnEnter();
					return;
				case 2:
					((ActionClip)(this)).OnReverse();
					return;
				case 7:
					((ActionClip)(this)).OnRootDestroyed();
					return;
				}
			}
		}

		private unsafe void DispatchViewUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0042;
			IL_0042:
			num = 5;
			goto IL_000b;
			IL_000b:
			ViewTickArgs viewTickArgs4 = default;
			FP fP3 = default;
			ViewTickArgs viewTickArgs2 = default;
			FP fP = default;
			ViewTickArgs viewTickArgs = default;
			while (true)
			{
				ViewTickArgs viewTickArgs3;
				FP fP2;
				ViewTickArgs viewTickArgs5;
				FP fP4;
				switch (num)
				{
				case 4:
					viewTickArgs3 = viewTickArgs4;
					fP2 = __TraceHelpers.W_FP((fP3), (274545366));
					goto IL_00fa;
				case 3:
					viewTickArgs4.Time = fP3;
					viewTickArgs5 = viewTickArgs2;
					fP4 = previousTime;
					if (TraceRt.On)
					{
						fP = fP4;
						viewTickArgs = viewTickArgs5;
						num = 1;
						continue;
					}
					goto IL_0117;
				case 1:
					viewTickArgs5 = viewTickArgs;
					fP4 = __TraceHelpers.W_FP((fP), (221223285));
					goto IL_0117;
				case 5:
					viewTickArgs2 = ((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Get();
					viewTickArgs3 = viewTickArgs2;
					fP2 = time;
					if (TraceRt.On)
					{
						fP3 = fP2;
						viewTickArgs4 = viewTickArgs3;
						num = 4;
						continue;
					}
					goto IL_00fa;
				case 0:
					{
						viewTickArgs.Previous = fP;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (viewTickArgs2), (9));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(0))) != 0);
						return;
					}
					IL_00fa:
					fP3 = fP2;
					viewTickArgs4 = viewTickArgs3;
					num = 3;
					continue;
					IL_0117:
					fP = fP4;
					viewTickArgs = viewTickArgs5;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 283125431;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (ExprUtility.ShiftRight((serializedValue2), (32))))));
			goto IL_0042;
		}

		private unsafe void DispatchViewTimeUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00d6;
			IL_00d6:
			num = 1;
			goto IL_000b;
			IL_000b:
			ViewTickArgs viewTickArgs4 = default;
			FP fP3 = default;
			ViewTickArgs viewTickArgs2 = default;
			FP fP = default;
			ViewTickArgs viewTickArgs = default;
			while (true)
			{
				ViewTickArgs viewTickArgs5;
				FP fP4;
				ViewTickArgs viewTickArgs3;
				FP fP2;
				switch (num)
				{
				case 5:
					viewTickArgs5 = viewTickArgs4;
					fP4 = __TraceHelpers.W_FP((fP3), (ExprUtility.Multiply((330075435), (-528729821))));
					goto IL_0103;
				case 1:
					viewTickArgs2 = ((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Get();
					viewTickArgs5 = viewTickArgs2;
					fP4 = time;
					if (TraceRt.On)
					{
						fP3 = fP4;
						viewTickArgs4 = viewTickArgs5;
						num = 5;
						continue;
					}
					goto IL_0103;
				case 4:
					viewTickArgs4.Time = fP3;
					viewTickArgs3 = viewTickArgs2;
					fP2 = previousTime;
					if (TraceRt.On)
					{
						fP = fP2;
						viewTickArgs = viewTickArgs3;
						num = 0;
						continue;
					}
					goto IL_0120;
				case 0:
					viewTickArgs3 = viewTickArgs;
					fP2 = __TraceHelpers.W_FP((fP), (483256812));
					goto IL_0120;
				case 2:
					{
						viewTickArgs.Previous = fP;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (viewTickArgs2), (ExprUtility.Add((-201418147), (201418157))));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(0))) != 0);
						return;
					}
					IL_0120:
					fP = fP2;
					viewTickArgs = viewTickArgs3;
					num = 2;
					continue;
					IL_0103:
					fP3 = fP4;
					viewTickArgs4 = viewTickArgs5;
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 299912588;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_00d6;
		}

		private unsafe void DispatchViewRootUpdated(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_006f;
			IL_006f:
			num = 0;
			goto IL_0008;
			IL_0008:
			ViewTickArgs viewTickArgs4 = default;
			FP fP3 = default;
			ViewTickArgs viewTickArgs2 = default;
			FP fP = default;
			ViewTickArgs viewTickArgs = default;
			while (true)
			{
				ViewTickArgs viewTickArgs3;
				FP fP2;
				ViewTickArgs viewTickArgs5;
				FP fP4;
				switch (num)
				{
				case 1:
					viewTickArgs3 = viewTickArgs4;
					fP2 = __TraceHelpers.W_FP((fP3), (360009842));
					goto IL_010c;
				case 3:
					viewTickArgs4.Time = fP3;
					viewTickArgs5 = viewTickArgs2;
					fP4 = previousTime;
					if (TraceRt.On)
					{
						fP = fP4;
						viewTickArgs = viewTickArgs5;
						num = 2;
						continue;
					}
					goto IL_0129;
				case 2:
					viewTickArgs5 = viewTickArgs;
					fP4 = __TraceHelpers.W_FP((fP), (477518153));
					goto IL_0129;
				case 0:
					viewTickArgs2 = ((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Get();
					viewTickArgs3 = viewTickArgs2;
					fP2 = time;
					if (TraceRt.On)
					{
						fP3 = fP2;
						viewTickArgs4 = viewTickArgs3;
						num = 1;
						continue;
					}
					goto IL_010c;
				case 5:
					{
						viewTickArgs.Previous = fP;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (viewTickArgs2), (11));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(0))) != 0);
						return;
					}
					IL_010c:
					fP3 = fP2;
					viewTickArgs4 = viewTickArgs3;
					num = 3;
					continue;
					IL_0129:
					fP = fP4;
					viewTickArgs = viewTickArgs5;
					num = 5;
					continue;
				}
				break;
			}
			int num2 = ExprUtility.Multiply((-1090409347), (-226899393));
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))));
			goto IL_006f;
		}

		[LogTrackIgnore]
		private void RunViewTick(long extra, FP time, FP previous)
		{
			int num = 4;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					long num3 = extra - 9;
					if ((ulong)num3 > (ulong)2)
					{
						num2 = num3;
						num = 1;
					}
					else
					{
						num2 = num3;
						num = 3;
					}
					break;
				}
				case 0:
					((ActionClip)(this)).OnTimeUpdate((time), (previous));
					return;
				case 3:
					switch ((int)num2)
					{
					case 1:
						num = 0;
						break;
					case 2:
						num = 5;
						break;
					default:
						return;
					case 0:
						num = 2;
						break;
					}
					break;
				case 1:
					return;
				case 2:
					((ActionClip)(this)).OnUpdate((time), (previous));
					return;
				case 5:
					((ActionClip)(this)).OnRootUpdated((time), (previous));
					return;
				}
			}
		}

		unsafe bool IDirectable.Initialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007b;
			IL_007b:
			num = 5;
			goto IL_0008;
			IL_0008:
			bool flag2 = default;
			int num2 = default;
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 5:
					num = (((ActionClip)(this)).IsViewScriptClip ? 2 : 0);
					continue;
				case 4:
					flag2 = (byte)num2 != 0;
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto IL_00df;
				case 6:
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 3;
						continue;
					}
					goto IL_00df;
				case 2:
					flag = ((ActionClip)(this)).DispatchViewInitialize();
					goto IL_00d3;
				case 3:
					flag2 = ((AActionClipHandler)(aActionClipHandler)).OnInitialize((ActionClip)(this));
					goto IL_00df;
				case 0:
					{
						flag = ((ActionClip)(this)).OnInitialize();
						goto IL_00d3;
					}
					IL_00d3:
					num2 = (flag ? 1 : 0);
					num = 4;
					continue;
					IL_00df:
					return flag2;
				}
				break;
			}
			TraceRt.E0((337451647));
			goto IL_007b;
		}

		unsafe void IDirectable.Enter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_0109;
			IL_0109:
			num = 4;
			goto IL_0008;
			IL_0008:
			ActionClip actionClip2 = default;
			int num3 = default;
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				ActionClip actionClip;
				int num2;
				switch (num)
				{
				case 2:
					actionClip = actionClip2;
					num2 = TraceRt.WI((num3), (332384879));
					goto IL_0164;
				case 7:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 0 : 1);
					continue;
				case 5:
					actionClip2._breakPoint = (byte)num3 != 0;
					Graph.HitBreakpoint((this));
					goto IL_0072;
				case 4:
					if (_breakPoint)
					{
						num = 3;
						continue;
					}
					goto IL_0072;
				case 9:
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					((AActionClipHandler)(aActionClipHandler)).Enter((ActionClip)(this));
					return;
				case 1:
					((ActionClip)(this)).DispatchView((2));
					goto IL_00f3;
				case 3:
					actionClip = this;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						actionClip2 = actionClip;
						num = 2;
						continue;
					}
					goto IL_0164;
				case 0:
					{
						((ActionClip)(this)).OnEnter();
						goto IL_00f3;
					}
					IL_00f3:
					num = 9;
					continue;
					IL_0164:
					num3 = num2;
					actionClip2 = actionClip;
					num = 5;
					continue;
					IL_0072:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-253015218), (-338064341))));
			goto IL_0109;
		}

		public virtual bool BeforeEnter()
		{
			return (byte)(0) != 0;
		}

		public virtual bool BeforeExit(out FP sampleTime)
		{
			sampleTime = (FP)(0);
			return (byte)(0) != 0;
		}

		public virtual void OnRootPlay()
		{
		}

		void IDirectable.Update(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007f;
			IL_007f:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((ActionClip)(this)).DispatchViewUpdate((time), (previousTime));
					return;
				case 2:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 1 : 0);
					continue;
				case 1:
					((ActionClip)(this)).OnUpdate((time), (previousTime));
					return;
				}
				break;
			}
			int num2 = 360308276;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))));
			goto IL_007f;
		}

		void IDirectable.TimeUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a0;
			IL_00a0:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 1 : 2);
					continue;
				case 2:
					((ActionClip)(this)).DispatchViewTimeUpdate((time), (previousTime));
					return;
				case 1:
					((ActionClip)(this)).OnTimeUpdate((time), (previousTime));
					return;
				}
				break;
			}
			int num2 = 536412287;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_00a0;
		}

		unsafe void IDirectable.Exit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0043;
			IL_0043:
			num = 5;
			goto IL_0008;
			IL_0008:
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (((ActionClip)(this)).IsViewScriptClip ? 0 : 4);
					continue;
				case 1:
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((AActionClipHandler)(aActionClipHandler)).Exit((ActionClip)(this));
					return;
				case 4:
					((ActionClip)(this)).OnExit();
					goto IL_002b;
				case 0:
					{
						((ActionClip)(this)).DispatchView((3));
						goto IL_002b;
					}
					IL_002b:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((133369527));
			goto IL_0043;
		}

		unsafe void IDirectable.ReverseEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0047;
			IL_0047:
			num = 3;
			goto IL_000b;
			IL_000b:
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					((ActionClip)(this)).OnReverseEnter();
					goto IL_002b;
				case 2:
					((AActionClipHandler)(aActionClipHandler)).ReverseEnter((ActionClip)(this));
					return;
				case 4:
					((ActionClip)(this)).DispatchView((4));
					goto IL_002b;
				case 3:
					{
						num = ((!((ActionClip)(this)).IsViewScriptClip) ? 5 : 4);
						continue;
					}
					IL_002b:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((382292487));
			goto IL_0047;
		}

		void IDirectable.Reverse()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((ActionClip)(this)).DispatchView((5));
					return;
				case 3:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 1 : 0);
					continue;
				case 1:
					((ActionClip)(this)).OnReverse();
					return;
				}
				break;
			}
			TraceRt.E0((492655125));
			goto IL_006b;
		}

		void IDirectable.RootEnabled()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((ActionClip)(this)).DispatchView((6));
					return;
				case 0:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 2 : 1);
					continue;
				case 2:
					((ActionClip)(this)).OnRootEnabled();
					return;
				}
				break;
			}
			TraceRt.E0((1239770));
			goto IL_0031;
		}

		void IDirectable.RootDisabled()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 3 : 1);
					continue;
				case 1:
					((ActionClip)(this)).DispatchView((7));
					return;
				case 3:
					((ActionClip)(this)).OnRootDisabled();
					return;
				}
				break;
			}
			TraceRt.E0((457897983));
			goto IL_0068;
		}

		void IDirectable.RootUpdated(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((ActionClip)(this)).IsViewScriptClip ? 3 : 0);
					continue;
				case 3:
					((ActionClip)(this)).DispatchViewRootUpdated((time), (previousTime));
					return;
				case 0:
					((ActionClip)(this)).OnRootUpdated((time), (previousTime));
					return;
				}
				break;
			}
			int num2 = 477932830;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_008f;
		}

		unsafe void IDirectable.RootDestroyed()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 0;
			goto IL_0008;
			IL_0008:
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((AActionClipHandler)(aActionClipHandler)).RootDestroyed((ActionClip)(this));
					return;
				case 5:
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					((ActionClip)(this)).DispatchView((8));
					goto IL_0095;
				case 0:
					num = ((!((ActionClip)(this)).IsViewScriptClip) ? 1 : 4);
					continue;
				case 1:
					{
						((ActionClip)(this)).OnRootDestroyed();
						goto IL_0095;
					}
					IL_0095:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((70688556));
			goto IL_0041;
		}

		public void PostCreate(IDirectable parent)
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
				((ActionClip)(this)).parent = (IDirectable)(parent);
				((ActionClip)(this)).OnCreate();
				return;
			}
			TraceRt.E0((88286539));
			goto IL_0029;
		}

		public void Validate()
		{
			((ActionClip)(this)).OnAfterValidate();
		}

		public void Validate(IDirector root, IDirectable parent)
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
				((ActionClip)(this)).UID;
				((ActionClip)(this)).parent = (IDirectable)(parent);
				((ActionClip)(this)).OnAfterValidate();
				return;
			}
			TraceRt.E0((159881530));
			goto IL_002f;
		}

		[LogTrackIgnore]
		internal void BindTrack(IDirectable track)
		{
			_parent = track;
		}

		public virtual bool OnInitialize()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public virtual void OnEnter()
		{
		}

		public unsafe virtual void OnUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 1;
			goto IL_0008;
			IL_0008:
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((AActionClipHandler)(aActionClipHandler)).OnUpdate((ActionClip)(this), (time));
					return;
				case 1:
					((ActionClip)(this)).OnUpdate((time));
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						goto IL_0074;
					}
					return;
				}
				break;
				IL_0074:
				num = 2;
			}
			int num2 = 432329065;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_0063;
		}

		public unsafe virtual void OnTimeUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((AActionClipHandler)(aActionClipHandler)).OnTimeUpdate((ActionClip)(this), (time));
					return;
				case 2:
					((ActionClip)(this)).OnTimeUpdate((time));
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						goto IL_006e;
					}
					return;
				}
				break;
				IL_006e:
				num = 0;
			}
			int num2 = 240031646;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))));
			goto IL_001c;
		}

		protected virtual void OnUpdate(FP time)
		{
		}

		protected virtual void OnTimeUpdate(FP time)
		{
		}

		public virtual void OnViewUpdate(FP time)
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnReverse()
		{
		}

		protected virtual void OnReverseEnter()
		{
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}

		protected virtual void OnSceneGUI()
		{
		}

		protected virtual void OnCreate()
		{
		}

		protected virtual void OnAfterValidate()
		{
		}

		protected virtual void OnRootEnabled()
		{
		}

		protected unsafe void OnRootDisabled()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 0;
			goto IL_0008;
			IL_0008:
			AActionClipHandler aActionClipHandler = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler))))
					{
						goto IL_0056;
					}
					return;
				case 2:
					((AActionClipHandler)(aActionClipHandler)).OnRootDisabled((ActionClip)(this));
					return;
				}
				break;
				IL_0056:
				num = 2;
			}
			TraceRt.E0((447449540));
			goto IL_006c;
		}

		protected virtual void OnRootUpdated(FP time, FP previousTime)
		{
		}

		protected virtual void OnRootDestroyed()
		{
		}

		public IActionClip GetPreviousClip()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((IDirectable)(this)).GetPreviousSibling<ActionClip>();
			}
			TraceRt.E0((ExprUtility.Add((1354274461), (-1278076243))));
			goto IL_0038;
		}

		public IActionClip GetNextClip()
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
				return ((IDirectable)(this)).GetNextSibling<ActionClip>();
			}
			TraceRt.E0((315811434));
			goto IL_0040;
		}

		public virtual FP GetClipWeight()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((ActionClip)(this)).GetClipWeight(((((IDirector)(((ActionClip)(this)).root)).currentTime) - (((ActionClip)(this)).startTime)));
			}
			TraceRt.E0((521985621));
			goto IL_0018;
		}

		public virtual FP GetClipWeight(FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((ActionClip)(this)).GetClipWeight((time), (((ActionClip)(this)).blendIn), (((ActionClip)(this)).blendOut));
			}
			int num2 = 351945894;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0047;
		}

		public virtual FP GetClipWeight(FP time, FP blendInOut)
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
				return ((ActionClip)(this)).GetClipWeight((time), (blendInOut), (blendInOut));
			}
			int num2 = 352777321;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = blendInOut._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (ExprUtility.ShiftRight((serializedValue2), (32))))));
			goto IL_0020;
		}

		public virtual FP GetClipWeight(FP time, FP blendIn, FP blendOut)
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
				return ((IDirectable)(this)).GetWeight((time), (blendIn), (blendOut));
			}
			int num2 = ExprUtility.Xor((-973922499), (-714305321));
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = blendIn._serializedValue;
			int num4 = (int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)));
			long serializedValue3 = blendOut._serializedValue;
			TraceRt.E3((num2), (num3), (num4), ((int)ExprUtility.Xor((serializedValue3), (serializedValue3 >> 32))));
			goto IL_0021;
		}

		public virtual void OnPause(bool inEditor = false)
		{
		}

		public virtual void OnResume(bool inEditor = false)
		{
		}

		public virtual void OnEditorStop()
		{
		}

		public static bool IsViewEnterCommand(in PresentationCommand command)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return command.Extra == 2;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((command.Invoker != ViewCallbackInvoker.Instance) ? 0 : 1);
			}
		}

		public static bool IsViewExitCommand(in PresentationCommand command)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((command.Extra != 3) ? 0 : 3);
					break;
				default:
					num = ((command.Invoker == ViewCallbackInvoker.Instance) ? 2 : 4);
					break;
				case 0:
					return command.Extra == 8;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}

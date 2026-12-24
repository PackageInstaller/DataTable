namespace Game.Base.UniScript.TL
{
	public abstract class TimelineTrack : IDirectable
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct CompareByStartTime : IComparer<IActionClip>
		{
			public unsafe int Compare(IActionClip a, IActionClip b)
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
				{
					FP fP = ((IActionClip)(a)).startTime;
					return ((FP*)((nint)(&fP)))->CompareTo((((IActionClip)(b)).startTime));
				}
				}
				TraceRt.E0((94536264));
				goto IL_0029;
			}
		}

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
						((TimelineTrack)((TimelineTrack)target)).RunViewTick((extra), (time), (previous));
						return;
					}
					default:
						viewTickArgs = argument as ViewTickArgs;
						num = ((viewTickArgs == null) ? 1 : 0);
						break;
					case 1:
						((TimelineTrack)((TimelineTrack)target)).RunView((extra));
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
		[MemoryPackOrder(-21)]
		[fsHideInInspector]
		public int _uid;

		[fsHideInInspector]
		[fsSerializeAs("_id")]
		[MemoryPackOrder(-20)]
		public int _id;

		[fsSerializeAs("_name")]
		[MemoryPackOrder(-19)]
		public string _name;

		[fsHideInInspector]
		[fsSerializeAs("_active")]
		[MemoryPackOrder(-17)]
		public bool _active = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsHideInInspector]
		[fsSerializeAs("_isLocked")]
		[MemoryPackOrder(-16)]
		public bool _isLocked;

		[fsHideInInspector]
		[fsSerializeAs("_serializeActionClips")]
		[MemoryPackOrder(-15)]
		public List<ActionClip> _serializeActionClips = new List<ActionClip>();

		private List<IActionClip> _actionClips;

		internal bool _originActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private int _viewScriptState;

		private const long ViewEnter = 1L;

		private const long ViewExit = 2L;

		private const long ViewReverseEnter = 3L;

		private const long ViewReverse = 4L;

		private const long ViewRootEnabled = 5L;

		private const long ViewRootDisabled = 6L;

		private const long ViewRootDestroyed = 7L;

		private const long ViewUpdate = 8L;

		private const long ViewTimeUpdate = 9L;

		private const long ViewRootUpdated = 10L;

		private IDirectable _parent;

		public static FP PARAMS_TOP_MARGIN = (FP)(-2146324607);

		public static FP PARAMS_LINE_HEIGHT = (FP)(599129652);

		public static FP PARAMS_LINE_MARGIN = (FP)(-1492999995);

		public static FP BOX_WIDTH = (FP)(479382049);

		[NonSerialized]
		public bool isResizingHeight;

		[NonSerialized]
		public FP proposedHeight = (FP)(1913848805);

		[NonSerialized]
		public int inspectedParameterIndex = -1;

		[NonSerialized]
		public object _icon;

		[NonSerialized]
		public bool _showAnimationCurves;

		[NonSerialized]
		public IActionClip _showCurvesClip;

		public int UID
		{
			get
			{
				int num = 3;
				TimelineTrack timelineTrack = default;
				int num2 = default;
				int result = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					int num3;
					switch (num)
					{
					case 1:
						timelineTrack2 = timelineTrack;
						num3 = TraceRt.WI((num2), (340159327));
						goto IL_0084;
					case 4:
						timelineTrack2 = this;
						num3 = (result = TimelineHelper.NewIntGuid());
						if (TraceRt.On)
						{
							num2 = num3;
							timelineTrack = timelineTrack2;
							num = 1;
							break;
						}
						goto IL_0084;
					default:
						num = ((_uid != 0) ? 2 : 4);
						break;
					case 2:
						return _uid;
					case 0:
						{
							timelineTrack._uid = num2;
							return result;
						}
						IL_0084:
						num2 = num3;
						timelineTrack = timelineTrack2;
						num = 0;
						break;
					}
				}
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
				int num2 = default;
				TimelineTrack timelineTrack = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					int num3;
					switch (num)
					{
					case 3:
						timelineTrack2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							timelineTrack = timelineTrack2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						timelineTrack2 = timelineTrack;
						num3 = TraceRt.WI((num2), (398984007));
						goto IL_007a;
					case 1:
						{
							timelineTrack._uid = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						timelineTrack = timelineTrack2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((113018675), (value));
				goto IL_0020;
			}
		}

		[fsHideInInspector]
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
					num = 2;
					goto IL_0008;
				}
				goto IL_0066;
				IL_0066:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				TimelineTrack timelineTrack = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					int num3;
					switch (num)
					{
					case 0:
						timelineTrack2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							timelineTrack = timelineTrack2;
							num = 3;
							continue;
						}
						goto IL_0080;
					case 3:
						timelineTrack2 = timelineTrack;
						num3 = TraceRt.WI((num2), (0x4D5BF591 ^ 1262657167));
						goto IL_0080;
					case 1:
						{
							timelineTrack._id = num2;
							return;
						}
						IL_0080:
						num2 = num3;
						timelineTrack = timelineTrack2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((109768966), (value));
				goto IL_0066;
			}
		}

		internal List<IActionClip> BattleLogicClips
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				List<IActionClip> list = default;
				TimelineTrack timelineTrack = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					List<IActionClip> list2;
					switch (num)
					{
					default:
						timelineTrack2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							timelineTrack = timelineTrack2;
							num = 0;
							break;
						}
						goto IL_0051;
					case 0:
						timelineTrack2 = timelineTrack;
						list2 = list;
						TraceRt.WO((list2), (335293785));
						goto IL_0051;
					case 2:
						{
							timelineTrack.<BattleLogicClips>k__BackingField = list;
							return;
						}
						IL_0051:
						list = list2;
						timelineTrack = timelineTrack2;
						num = 2;
						break;
					}
				}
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
						if (((TimelineTrack)(this)).parent == null)
						{
							return null;
						}
						break;
					case 1:
						return ((IDirectable)(((TimelineTrack)(this)).parent)).actor;
					}
					num = 1;
				}
			}
		}

		public string name
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _name;
					case 0:
						return ((string)(GetType().Name)).SplitCamelCase();
					}
					num = (string.IsNullOrEmpty(_name) ? 0 : 2);
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_0008;
				}
				goto IL_0051;
				IL_0051:
				num = 3;
				goto IL_0008;
				IL_0008:
				TimelineTrack timelineTrack2 = default;
				object obj2 = default;
				while (true)
				{
					TimelineTrack timelineTrack;
					object obj;
					switch (num)
					{
					case 2:
						timelineTrack = timelineTrack2;
						obj = obj2;
						TraceRt.WO((obj), (380538077));
						goto IL_009c;
					case 1:
						timelineTrack2._name = (string)obj2;
						return;
					case 0:
						timelineTrack = this;
						obj = value;
						if (TraceRt.On)
						{
							obj2 = obj;
							timelineTrack2 = timelineTrack;
							num = 2;
							continue;
						}
						goto IL_009c;
					case 3:
						{
							if (_name != value)
							{
								num = 0;
								continue;
							}
							return;
						}
						IL_009c:
						obj2 = obj;
						timelineTrack2 = timelineTrack;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((419847445));
				goto IL_0051;
			}
		}

		public List<IActionClip> clips
		{
			get
			{
				return _actionClips;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 2;
				goto IL_0008;
				IL_0008:
				List<IActionClip> list = default;
				TimelineTrack timelineTrack = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					List<IActionClip> list2;
					switch (num)
					{
					case 2:
						timelineTrack2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							timelineTrack = timelineTrack2;
							num = 1;
							continue;
						}
						goto IL_008c;
					case 1:
						timelineTrack2 = timelineTrack;
						list2 = list;
						TraceRt.WO((list2), (ExprUtility.Add((-228868337), (678102653))));
						goto IL_008c;
					case 3:
						{
							timelineTrack._actionClips = list;
							return;
						}
						IL_008c:
						list = list2;
						timelineTrack = timelineTrack2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((181347145 ^ 0x1E83997F));
				goto IL_0034;
			}
		}

		public virtual string info => string.Empty;

		IEnumerable<IDirectable> IDirectable.children => ((IEnumerable)(((TimelineTrack)(this)).clips)).Cast<IDirectable>();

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
						if (((TimelineTrack)(this)).parent == null)
						{
							return null;
						}
						break;
					case 1:
						return ((IDirectable)(((TimelineTrack)(this)).parent)).root;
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
			protected set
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
				IDirectable directable = default;
				TimelineTrack timelineTrack = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					IDirectable directable2;
					switch (num)
					{
					case 0:
						timelineTrack2 = this;
						directable2 = value;
						if (TraceRt.On)
						{
							directable = directable2;
							timelineTrack = timelineTrack2;
							num = 2;
							continue;
						}
						goto IL_0080;
					case 2:
						timelineTrack2 = timelineTrack;
						directable2 = directable;
						TraceRt.WO((directable2), (12260691));
						goto IL_0080;
					case 1:
						{
							timelineTrack._parent = directable;
							return;
						}
						IL_0080:
						directable = directable2;
						timelineTrack = timelineTrack2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((152365990));
				goto IL_006e;
			}
		}

		public virtual bool isCollapsed
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 1:
						return ((IDirectable)(((TimelineTrack)(this)).parent)).isCollapsed;
					}
					num = ((((TimelineTrack)(this)).parent == null) ? 2 : 1);
				}
			}
		}

		public virtual bool isActive
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _active;
					default:
						num = ((((TimelineTrack)(this)).parent != null) ? 2 : 1);
						break;
					case 1:
						return (byte)(0) != 0;
					case 2:
						num = ((!((IDirectable)(((TimelineTrack)(this)).parent)).isActive) ? 3 : 0);
						break;
					case 3:
						return (byte)(0) != 0;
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
				goto IL_0030;
				IL_0030:
				num = 4;
				goto IL_0008;
				IL_0008:
				TimelineTrack timelineTrack = default;
				int num2 = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					int num3;
					switch (num)
					{
					case 4:
						if (_active != value)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						timelineTrack2 = timelineTrack;
						num3 = TraceRt.WI((num2), (389663211));
						goto IL_00a0;
					case 3:
						timelineTrack2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timelineTrack = timelineTrack2;
							num = 0;
							continue;
						}
						goto IL_00a0;
					case 1:
						{
							timelineTrack._active = (byte)num2 != 0;
							return;
						}
						IL_00a0:
						num2 = num3;
						timelineTrack = timelineTrack2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((244615345), (value ? 1 : 0));
				goto IL_0030;
			}
		}

		public virtual bool isLocked
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return _isLocked;
					case 3:
						num = (((IDirectable)(((TimelineTrack)(this)).parent)).isLocked ? 4 : 1);
						break;
					default:
						num = ((((TimelineTrack)(this)).parent == null) ? 2 : 3);
						break;
					case 2:
						return (byte)(0) != 0;
					case 4:
						return (byte)(1) != 0;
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
				goto IL_0041;
				IL_0041:
				num = 2;
				goto IL_0008;
				IL_0008:
				TimelineTrack timelineTrack = default;
				int num2 = default;
				while (true)
				{
					TimelineTrack timelineTrack2;
					int num3;
					switch (num)
					{
					case 3:
						timelineTrack2 = timelineTrack;
						num3 = TraceRt.WI((num2), (385921992));
						goto IL_007a;
					case 2:
						timelineTrack2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timelineTrack = timelineTrack2;
							num = 3;
							continue;
						}
						goto IL_007a;
					case 0:
						{
							timelineTrack._isLocked = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						timelineTrack = timelineTrack2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E1((531591589), (value ? 1 : 0));
				goto IL_0041;
			}
		}

		public virtual FP startTime
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (FP)(0);
					case 0:
						return ((IDirectable)(((TimelineTrack)(this)).parent)).startTime;
					}
					num = ((((TimelineTrack)(this)).parent != null) ? 0 : 1);
				}
			}
			set
			{
			}
		}

		public virtual FP endTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (FP)(ExprUtility.Multiply((-1691519837), (0)));
					case 2:
						return ((IDirectable)(((TimelineTrack)(this)).parent)).endTime;
					}
					num = ((((TimelineTrack)(this)).parent != null) ? 2 : 0);
				}
			}
			set
			{
			}
		}

		public virtual FP blendIn
		{
			get
			{
				return (FP)(1913848805);
			}
			set
			{
			}
		}

		public virtual FP blendOut
		{
			get
			{
				return (FP)(1913848805);
			}
			set
			{
			}
		}

		public bool canCrossBlend => (byte)(0) != 0;

		private bool IsViewScriptTrack
		{
			get
			{
				int num = 5;
				TimelineTrack timelineTrack4 = default;
				int num4 = default;
				int num2 = default;
				TimelineTrack timelineTrack = default;
				TimelineTrack timelineTrack2 = default;
				while (true)
				{
					TimelineTrack timelineTrack3;
					int num3;
					TimelineTrack timelineTrack5;
					int num5;
					switch (num)
					{
					case 1:
						timelineTrack3 = timelineTrack4;
						num3 = num4;
						if (TraceRt.On)
						{
							num2 = num3;
							timelineTrack = timelineTrack3;
							num = 7;
							break;
						}
						goto IL_00f7;
					case 7:
						timelineTrack3 = timelineTrack;
						num3 = TraceRt.WI((num2), (438566886));
						goto IL_00f7;
					case 2:
						timelineTrack5 = timelineTrack2;
						num5 = 1;
						goto IL_00db;
					case 4:
						timelineTrack5 = timelineTrack2;
						num5 = -1;
						goto IL_00db;
					default:
						if (_viewScriptState == 0)
						{
							num = 3;
							break;
						}
						goto IL_007b;
					case 3:
						if (!((Type)(GetType())).RTIsDefined<ViewScriptAttribute>((((byte)(1))) != 0))
						{
							timelineTrack2 = this;
							num = 4;
						}
						else
						{
							timelineTrack2 = this;
							num = 2;
						}
						break;
					case 0:
						timelineTrack._viewScriptState = num2;
						goto IL_007b;
					case 6:
						{
							return _viewScriptState > ExprUtility.Multiply((-1691519837), (0));
						}
						IL_00f7:
						num2 = num3;
						timelineTrack = timelineTrack3;
						num = 0;
						break;
						IL_007b:
						num = 6;
						break;
						IL_00db:
						num4 = num5;
						timelineTrack4 = timelineTrack5;
						num = 1;
						break;
					}
				}
			}
		}

		bool IDirectable.Initialize()
		{
			return ((TimelineTrack)(this)).OnInitialize();
		}

		void IDirectable.Enter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((TimelineTrack)(this)).DispatchView((1));
					return;
				case 1:
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 3 : 2);
					continue;
				case 3:
					((TimelineTrack)(this)).OnEnter();
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-91066532), (-264923649))));
			goto IL_0049;
		}

		public virtual bool BeforeEnter()
		{
			return (byte)(0) != 0;
		}

		public virtual bool BeforeExit(out FP time)
		{
			time = (FP)(0);
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		void IDirectable.Update(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 0 : 3);
					continue;
				case 3:
					((TimelineTrack)(this)).DispatchViewUpdate((time), (previousTime));
					return;
				case 0:
					((TimelineTrack)(this)).OnUpdate((time), (previousTime));
					return;
				}
				break;
			}
			int num2 = 399526458;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_0038;
		}

		void IDirectable.TimeUpdate(FP time, FP previousTime)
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
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((TimelineTrack)(this)).IsViewScriptTrack ? 2 : 3);
					continue;
				case 2:
					((TimelineTrack)(this)).DispatchViewTimeUpdate((time), (previousTime));
					return;
				case 3:
					((TimelineTrack)(this)).OnTimeUpdate((time), (previousTime));
					return;
				}
				break;
			}
			int num2 = 48459630 ^ 0x93319EB;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_0041;
		}

		void IDirectable.Exit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((TimelineTrack)(this)).DispatchView((2));
					return;
				case 3:
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 2 : 1);
					continue;
				case 2:
					((TimelineTrack)(this)).OnExit();
					return;
				}
				break;
			}
			TraceRt.E0((60603665));
			goto IL_003a;
		}

		void IDirectable.ReverseEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((TimelineTrack)(this)).DispatchView((3));
					return;
				case 3:
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 1 : 0);
					continue;
				case 1:
					((TimelineTrack)(this)).OnReverseEnter();
					return;
				}
				break;
			}
			TraceRt.E0((112587905));
			goto IL_0028;
		}

		void IDirectable.Reverse()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 3 : 1);
					continue;
				case 1:
					((TimelineTrack)(this)).DispatchView((4));
					return;
				case 3:
					((TimelineTrack)(this)).OnReverse();
					return;
				}
				break;
			}
			TraceRt.E0((269171595));
			goto IL_0038;
		}

		void IDirectable.RootEnabled()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 4;
			goto IL_0008;
			IL_0008:
			TimelineTrack timelineTrack2 = default;
			int num3 = default;
			while (true)
			{
				TimelineTrack timelineTrack;
				int num2;
				switch (num)
				{
				case 3:
					timelineTrack2._originActive = (byte)num3 != 0;
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 2 : 5);
					continue;
				case 0:
					timelineTrack = timelineTrack2;
					num2 = TraceRt.WI((num3), (224007321));
					goto IL_00cd;
				case 5:
					((TimelineTrack)(this)).DispatchView((5));
					return;
				case 4:
					timelineTrack = this;
					num2 = (_active ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						timelineTrack2 = timelineTrack;
						num = 0;
						continue;
					}
					goto IL_00cd;
				case 2:
					{
						((TimelineTrack)(this)).OnRootEnabled();
						return;
					}
					IL_00cd:
					num3 = num2;
					timelineTrack2 = timelineTrack;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((577823879 ^ 0x212ADFC3));
			goto IL_0028;
		}

		void IDirectable.RootDisabled()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((TimelineTrack)(this)).DispatchView((6));
					return;
				case 3:
					num = (((TimelineTrack)(this)).IsViewScriptTrack ? 2 : 1);
					continue;
				case 1:
					((TimelineTrack)(this)).OnRootDisabled();
					return;
				}
				break;
			}
			TraceRt.E0((184629037));
			goto IL_004a;
		}

		void IDirectable.RootUpdated(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((TimelineTrack)(this)).IsViewScriptTrack) ? 1 : 0);
					continue;
				case 0:
					((TimelineTrack)(this)).DispatchViewRootUpdated((time), (previousTime));
					return;
				case 1:
					((TimelineTrack)(this)).OnRootUpdated((time), (previousTime));
					return;
				}
				break;
			}
			int num2 = 319881356;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))));
			goto IL_0020;
		}

		void IDirectable.RootDestroyed()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TimelineTrack timelineTrack = default;
			while (true)
			{
				TimelineTrack timelineTrack2;
				int num3;
				switch (num)
				{
				case 3:
					timelineTrack2 = this;
					num3 = (_originActive ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						timelineTrack = timelineTrack2;
						num = 2;
						continue;
					}
					goto IL_00c7;
				case 2:
					timelineTrack2 = timelineTrack;
					num3 = TraceRt.WI((num2), (385072335));
					goto IL_00c7;
				case 0:
					timelineTrack._active = (byte)num2 != 0;
					num = (((TimelineTrack)(this)).IsViewScriptTrack ? 1 : 4);
					continue;
				case 1:
					((TimelineTrack)(this)).DispatchView((7));
					return;
				case 4:
					{
						((TimelineTrack)(this)).OnRootDestroyed();
						return;
					}
					IL_00c7:
					num2 = num3;
					timelineTrack = timelineTrack2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((227875442));
			goto IL_0031;
		}

		[LogTrackIgnore]
		private unsafe void DispatchView(long kind)
		{
			PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (null), (kind));
			BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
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
				case 5:
					return;
				case 3:
					switch ((int)num3)
					{
					case 6:
						num = 0;
						break;
					case 5:
						num = 9;
						break;
					default:
						return;
					case 4:
						num = 7;
						break;
					case 3:
						num = 1;
						break;
					case 0:
						num = 2;
						break;
					case 2:
						num = 8;
						break;
					case 1:
						num = 4;
						break;
					}
					break;
				case 9:
					((TimelineTrack)(this)).OnRootDisabled();
					return;
				case 4:
					((TimelineTrack)(this)).OnExit();
					return;
				case 7:
					((TimelineTrack)(this)).OnRootEnabled();
					return;
				default:
				{
					long num2 = ExprUtility.Subtract((extra), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if ((ulong)num2 > (ulong)6)
					{
						num3 = num2;
						num = 5;
					}
					else
					{
						num3 = num2;
						num = 3;
					}
					break;
				}
				case 2:
					((TimelineTrack)(this)).OnEnter();
					return;
				case 1:
					((TimelineTrack)(this)).OnReverse();
					return;
				case 8:
					((TimelineTrack)(this)).OnReverseEnter();
					return;
				case 0:
					((TimelineTrack)(this)).OnRootDestroyed();
					return;
				}
			}
		}

		private unsafe void DispatchViewUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 3;
			goto IL_0008;
			IL_0008:
			ViewTickArgs viewTickArgs4 = default;
			FP fP3 = default;
			ViewTickArgs viewTickArgs = default;
			FP fP = default;
			ViewTickArgs viewTickArgs2 = default;
			while (true)
			{
				ViewTickArgs viewTickArgs3;
				FP fP2;
				ViewTickArgs viewTickArgs5;
				FP fP4;
				switch (num)
				{
				case 0:
					viewTickArgs3 = viewTickArgs4;
					fP2 = __TraceHelpers.W_FP((fP3), (115105271));
					goto IL_00fd;
				case 2:
					viewTickArgs5 = viewTickArgs;
					fP4 = __TraceHelpers.W_FP((fP), (106649549));
					goto IL_011a;
				case 4:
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
					goto IL_011a;
				case 3:
					viewTickArgs2 = ((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Get();
					viewTickArgs3 = viewTickArgs2;
					fP2 = time;
					if (TraceRt.On)
					{
						fP3 = fP2;
						viewTickArgs4 = viewTickArgs3;
						num = 0;
						continue;
					}
					goto IL_00fd;
				case 5:
					{
						viewTickArgs.Previous = fP;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (viewTickArgs2), (8));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
						return;
					}
					IL_00fd:
					fP3 = fP2;
					viewTickArgs4 = viewTickArgs3;
					num = 4;
					continue;
					IL_011a:
					fP = fP4;
					viewTickArgs = viewTickArgs5;
					num = 5;
					continue;
				}
				break;
			}
			int num2 = 174589125;
			long serializedValue = time._serializedValue;
			int num3 = (int)ExprUtility.Xor((serializedValue), (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_0063;
		}

		private unsafe void DispatchViewTimeUpdate(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00db;
			IL_00db:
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
				case 2:
					viewTickArgs4.Time = fP3;
					viewTickArgs5 = viewTickArgs2;
					fP4 = previousTime;
					if (TraceRt.On)
					{
						fP = fP4;
						viewTickArgs = viewTickArgs5;
						num = 4;
						continue;
					}
					goto IL_0111;
				case 1:
					viewTickArgs2 = ((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Get();
					viewTickArgs3 = viewTickArgs2;
					fP2 = time;
					if (TraceRt.On)
					{
						fP3 = fP2;
						viewTickArgs4 = viewTickArgs3;
						num = 3;
						continue;
					}
					goto IL_00f4;
				case 4:
					viewTickArgs5 = viewTickArgs;
					fP4 = __TraceHelpers.W_FP((fP), (27915405));
					goto IL_0111;
				case 3:
					viewTickArgs3 = viewTickArgs4;
					fP2 = __TraceHelpers.W_FP((fP3), (284275982));
					goto IL_00f4;
				case 0:
					{
						viewTickArgs.Previous = fP;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (viewTickArgs2), (9));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0111:
					fP = fP4;
					viewTickArgs = viewTickArgs5;
					num = 0;
					continue;
					IL_00f4:
					fP3 = fP2;
					viewTickArgs4 = viewTickArgs3;
					num = 2;
					continue;
				}
				break;
			}
			int num2 = 65496834;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_00db;
		}

		private unsafe void DispatchViewRootUpdated(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 4;
			goto IL_0008;
			IL_0008:
			ViewTickArgs viewTickArgs3 = default;
			FP fP2 = default;
			ViewTickArgs viewTickArgs = default;
			FP fP = default;
			ViewTickArgs viewTickArgs2 = default;
			while (true)
			{
				ViewTickArgs viewTickArgs5;
				FP fP4;
				ViewTickArgs viewTickArgs4;
				FP fP3;
				switch (num)
				{
				case 1:
					viewTickArgs5 = viewTickArgs3;
					fP4 = __TraceHelpers.W_FP((fP2), (ExprUtility.Multiply((240195477), (1432560623))));
					goto IL_00f4;
				case 3:
					viewTickArgs4 = viewTickArgs;
					fP3 = __TraceHelpers.W_FP((fP), (432644594));
					goto IL_0111;
				case 4:
					viewTickArgs2 = ((ObjectPool<ViewTickArgs>)(ViewTickArgs.Pool)).Get();
					viewTickArgs5 = viewTickArgs2;
					fP4 = time;
					if (TraceRt.On)
					{
						fP2 = fP4;
						viewTickArgs3 = viewTickArgs5;
						num = 1;
						continue;
					}
					goto IL_00f4;
				case 0:
					viewTickArgs3.Time = fP2;
					viewTickArgs4 = viewTickArgs2;
					fP3 = previousTime;
					if (TraceRt.On)
					{
						fP = fP3;
						viewTickArgs = viewTickArgs4;
						num = 3;
						continue;
					}
					goto IL_0111;
				case 5:
					{
						viewTickArgs.Previous = fP;
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ViewCallbackInvoker.Instance), (this), (viewTickArgs2), (10));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
						return;
					}
					IL_00f4:
					fP2 = fP4;
					viewTickArgs3 = viewTickArgs5;
					num = 0;
					continue;
					IL_0111:
					fP = fP3;
					viewTickArgs = viewTickArgs4;
					num = 5;
					continue;
				}
				break;
			}
			int num2 = 497747497;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_006e;
		}

		[LogTrackIgnore]
		private void RunViewTick(long extra, FP time, FP previous)
		{
			int num = 4;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					switch ((int)num3)
					{
					default:
						return;
					case 1:
						num = 3;
						break;
					case 2:
						num = 1;
						break;
					case 0:
						num = 0;
						break;
					}
					break;
				case 3:
					((TimelineTrack)(this)).OnTimeUpdate((time), (previous));
					return;
				case 0:
					((TimelineTrack)(this)).OnUpdate((time), (previous));
					return;
				default:
				{
					long num2 = extra - 8;
					if ((ulong)num2 > (ulong)2)
					{
						num3 = num2;
						num = 5;
					}
					else
					{
						num3 = num2;
						num = 2;
					}
					break;
				}
				case 5:
					return;
				case 1:
					((TimelineTrack)(this)).OnRootUpdated((time), (previous));
					return;
				}
			}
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
				((TimelineTrack)(this)).parent = (IDirectable)(parent);
				((TimelineTrack)(this)).OnCreate();
				return;
			}
			TraceRt.E0((335842141));
			goto IL_0029;
		}

		public virtual void Validate(IDirector root, IDirectable parent)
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
			List<IActionClip> list = default;
			List<ActionClip> list2 = default;
			while (true)
			{
				List<IActionClip> list3;
				List<ActionClip> list4;
				switch (num)
				{
				case 0:
					list3 = list;
					list4 = list2;
					TraceRt.WS((ExprUtility.Add((-398010415), (427658125))));
					goto IL_00b6;
				case 1:
					((TimelineTrack)(this)).parent = (IDirectable)(parent);
					((TimelineTrack)(this)).clips = (List<IActionClip>)(new List<IActionClip>());
					list3 = ((TimelineTrack)(this)).clips;
					list4 = _serializeActionClips;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 0;
						continue;
					}
					goto IL_00b6;
				case 3:
					{
						list.AddRange(list2);
						InsertionSort.Sort<IActionClip, TimelineTrack.CompareByStartTime>((IList<IActionClip>)(((TimelineTrack)(this)).clips));
						((TimelineTrack)(this)).OnAfterValidate();
						return;
					}
					IL_00b6:
					list2 = list4;
					list = list3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((473672368));
			goto IL_0029;
		}

		[LogTrackIgnore]
		internal void BindBattleClips(IDirectable group)
		{
			switch (0)
			{
			default:
			{
				_parent = group;
				((TimelineTrack)(this)).clips = (List<IActionClip>)(new List<IActionClip>(_serializeActionClips.Count));
				List<ActionClip>.Enumerator enumerator = _serializeActionClips.GetEnumerator();
				try
				{
					ActionClip current = default;
					while (true)
					{
						IL_0090:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((TimelineTrack)(this)).clips.Add(current);
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0054;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_0090;
							continue;
							end_IL_0054:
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
				switch (0)
				{
				default:
				{
					MergeSort.Sort<IActionClip, TimelineTrack.CompareByStartTime>((IList<IActionClip>)(((TimelineTrack)(this)).clips));
					((TimelineTrack)(this)).BattleLogicClips = (List<IActionClip>)(new List<IActionClip>(((TimelineTrack)(this)).clips.Count));
					List<IActionClip>.Enumerator enumerator2 = ((TimelineTrack)(this)).clips.GetEnumerator();
					try
					{
						IActionClip current2 = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current2 = enumerator2.Current;
									if (!Timeline.IsViewScript((IDirectable)(current2)))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									((TimelineTrack)(this)).BattleLogicClips.Add(current2);
									break;
								case 0:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		internal void ValidateBattleTrack()
		{
			((TimelineTrack)(this)).OnAfterValidate();
		}

		protected virtual void OnCreate()
		{
		}

		protected virtual void OnAfterValidate()
		{
		}

		protected virtual bool OnInitialize()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected virtual void OnEnter()
		{
		}

		protected virtual void OnUpdate(FP time, FP previousTime)
		{
		}

		protected virtual void OnTimeUpdate(FP time, FP previousTime)
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnReverseEnter()
		{
		}

		protected virtual void OnReverse()
		{
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}

		protected virtual void OnSceneGUI()
		{
		}

		protected virtual void OnRootEnabled()
		{
		}

		protected virtual void OnRootDisabled()
		{
		}

		protected virtual void OnRootUpdated(FP time, FP previousTime)
		{
		}

		protected virtual void OnRootDestroyed()
		{
		}

		public FP GetTrackWeight()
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
				return ((IDirectable)(this)).GetWeight(((((IDirector)(((TimelineTrack)(this)).root)).currentTime) - (((TimelineTrack)(this)).startTime)), (((TimelineTrack)(this)).blendIn), (((TimelineTrack)(this)).blendOut));
			}
			TraceRt.E0((159883410));
			goto IL_0021;
		}

		public FP GetTrackWeight(FP time)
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
				return ((IDirectable)(this)).GetWeight((time), (((TimelineTrack)(this)).blendIn), (((TimelineTrack)(this)).blendOut));
			}
			int num2 = 454586115;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0038;
		}

		public FP GetTrackWeight(FP time, FP blendInOut)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((IDirectable)(this)).GetWeight((time), (blendInOut), (blendInOut));
			}
			int num2 = 257462716;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = blendInOut._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0058;
		}

		public FP GetTrackWeight(FP time, FP blendIn, FP blendOut)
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
				return ((IDirectable)(this)).GetWeight((time), (blendIn), (blendOut));
			}
			int num2 = ExprUtility.Multiply((134641553), (-1018461241));
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = blendIn._serializedValue;
			int num4 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = blendOut._serializedValue;
			TraceRt.E3((num2), (num3), (num4), ((int)ExprUtility.Xor((serializedValue3), (serializedValue3 >> 32))));
			goto IL_0020;
		}
	}
}

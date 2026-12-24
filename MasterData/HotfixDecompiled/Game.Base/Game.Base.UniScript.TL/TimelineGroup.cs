namespace Game.Base.UniScript.TL
{
	public abstract class TimelineGroup : IDirectable
	{
		[Serializable]
		public enum ActorReferenceMode
		{
			UseOriginal,
			UseInstanceHideOriginal
		}

		public enum ActorInitialTransformation
		{
			UseOriginal,
			UseLocal
		}

		[fsSerializeAs("_uid")]
		[MemoryPackOrder(-15)]
		[fsHideInInspector]
		public int _uid;

		[fsHideInInspector]
		[fsSerializeAs("_tracks")]
		[MemoryPackOrder(-20)]
		public List<TimelineTrack> _tracks = new List<TimelineTrack>();

		[fsHideInInspector]
		[fsSerializeAs("_isCollapsed")]
		[MemoryPackOrder(-19)]
		public bool _isCollapsed;

		[fsHideInInspector]
		[fsSerializeAs("_active")]
		[MemoryPackOrder(-18)]
		public bool _active = (byte)(1) != 0;

		[fsHideInInspector]
		[fsSerializeAs("_isLocked")]
		[MemoryPackOrder(-17)]
		public bool _isLocked;

		public int UID
		{
			get
			{
				int num = 4;
				TimelineGroup timelineGroup = default;
				int num2 = default;
				int result = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					int num3;
					switch (num)
					{
					case 1:
						timelineGroup2 = timelineGroup;
						num3 = TraceRt.WI((num2), (151582984));
						goto IL_007e;
					default:
						num = ((_uid != 0) ? 2 : 0);
						break;
					case 2:
						return _uid;
					case 0:
						timelineGroup2 = this;
						num3 = (result = TimelineHelper.NewIntGuid());
						if (TraceRt.On)
						{
							num2 = num3;
							timelineGroup = timelineGroup2;
							num = 1;
							break;
						}
						goto IL_007e;
					case 3:
						{
							timelineGroup._uid = num2;
							return result;
						}
						IL_007e:
						num2 = num3;
						timelineGroup = timelineGroup2;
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
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				TimelineGroup timelineGroup = default;
				int num2 = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					int num3;
					switch (num)
					{
					case 0:
						timelineGroup2 = timelineGroup;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((-1033974461), (-613383197))));
						goto IL_0083;
					case 3:
						timelineGroup2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							timelineGroup = timelineGroup2;
							num = 0;
							continue;
						}
						goto IL_0083;
					case 1:
						{
							timelineGroup._uid = num2;
							return;
						}
						IL_0083:
						num2 = num3;
						timelineGroup = timelineGroup2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((357041651), (value));
				goto IL_0020;
			}
		}

		public virtual bool AutoDeleteActor => (byte)(0) != 0;

		public abstract string name { get; set; }

		public abstract IActor actor { get; set; }

		public abstract ActorReferenceMode referenceMode { get; set; }

		public abstract ActorInitialTransformation initialTransformation { get; set; }

		public virtual TSVector initialLocalPosition
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				TSVector tSVector = default;
				TimelineGroup timelineGroup = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					TSVector tSVector2;
					switch (num)
					{
					default:
						timelineGroup2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							timelineGroup = timelineGroup2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						timelineGroup2 = timelineGroup;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (481716409));
						goto IL_0050;
					case 1:
						{
							timelineGroup.<initialLocalPosition>k__BackingField = tSVector;
							return;
						}
						IL_0050:
						tSVector = tSVector2;
						timelineGroup = timelineGroup2;
						num = 1;
						break;
					}
				}
			}
		}

		public virtual TSVector initialLocalRotation
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TSVector tSVector = default;
				TimelineGroup timelineGroup = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					TSVector tSVector2;
					switch (num)
					{
					default:
						timelineGroup2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							timelineGroup = timelineGroup2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						timelineGroup2 = timelineGroup;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (ExprUtility.Add((837364342), (-633810249))));
						goto IL_0059;
					case 1:
						{
							timelineGroup.<initialLocalRotation>k__BackingField = tSVector;
							return;
						}
						IL_0059:
						tSVector = tSVector2;
						timelineGroup = timelineGroup2;
						num = 1;
						break;
					}
				}
			}
		}

		public abstract bool displayVirtualMeshGizmo { get; set; }

		public List<TimelineTrack> tracks
		{
			get
			{
				return _tracks;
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
				num = 2;
				goto IL_0008;
				IL_0008:
				TimelineGroup timelineGroup = default;
				List<TimelineTrack> list = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					List<TimelineTrack> list2;
					switch (num)
					{
					case 1:
						timelineGroup2 = timelineGroup;
						list2 = list;
						TraceRt.WO((list2), (298726789));
						goto IL_007a;
					case 2:
						timelineGroup2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							timelineGroup = timelineGroup2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							timelineGroup._tracks = list;
							return;
						}
						IL_007a:
						list = list2;
						timelineGroup = timelineGroup2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((432088916));
				goto IL_0020;
			}
		}

		IEnumerable<IDirectable> IDirectable.children => ((IEnumerable)(((TimelineGroup)(this)).tracks)).Cast<IDirectable>();

		FP IDirectable.startTime => (FP)(0);

		FP IDirectable.endTime => ((IDirector)(((TimelineGroup)(this)).root)).length;

		FP IDirectable.blendIn => (FP)(1913848805);

		FP IDirectable.blendOut => (FP)(1913848805);

		IDirectable IDirectable.parent => null;

		public FP defaultHeight { get; }

		public int ID
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TimelineGroup timelineGroup = default;
				int num2 = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					int num3;
					switch (num)
					{
					case 1:
						timelineGroup2 = timelineGroup;
						num3 = TraceRt.WI((num2), (434885309));
						goto IL_004a;
					default:
						timelineGroup2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							timelineGroup = timelineGroup2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 2:
						{
							timelineGroup.<ID>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						timelineGroup = timelineGroup2;
						num = 2;
						break;
					}
				}
			}
		}

		public IDirector root
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				TimelineGroup timelineGroup = default;
				IDirector director = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					IDirector director2;
					switch (num)
					{
					case 2:
						timelineGroup2 = timelineGroup;
						director2 = director;
						TraceRt.WO((director2), (244009972));
						goto IL_0051;
					default:
						timelineGroup2 = this;
						director2 = value;
						if (TraceRt.On)
						{
							director = director2;
							timelineGroup = timelineGroup2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 0:
						{
							timelineGroup.<root>k__BackingField = director;
							return;
						}
						IL_0051:
						director = director2;
						timelineGroup = timelineGroup2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool isActive
		{
			get
			{
				return _active;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0071;
				IL_0071:
				num = 1;
				goto IL_0008;
				IL_0008:
				TimelineGroup timelineGroup2 = default;
				int num3 = default;
				while (true)
				{
					TimelineGroup timelineGroup;
					int num2;
					switch (num)
					{
					case 0:
						timelineGroup = timelineGroup2;
						num2 = TraceRt.WI((num3), (229084924));
						goto IL_00a6;
					case 3:
						timelineGroup2._active = (byte)num3 != 0;
						return;
					case 4:
						timelineGroup = this;
						num2 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num3 = num2;
							timelineGroup2 = timelineGroup;
							num = 0;
							continue;
						}
						goto IL_00a6;
					case 1:
						{
							if (_active != value)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00a6:
						num3 = num2;
						timelineGroup2 = timelineGroup;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((272192625), (value ? 1 : 0));
				goto IL_0071;
			}
		}

		public bool isCollapsed
		{
			get
			{
				return _isCollapsed;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				TimelineGroup timelineGroup = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					int num3;
					switch (num)
					{
					case 3:
						timelineGroup2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timelineGroup = timelineGroup2;
							num = 0;
							continue;
						}
						goto IL_0080;
					case 0:
						timelineGroup2 = timelineGroup;
						num3 = TraceRt.WI((num2), (180230471));
						goto IL_0080;
					case 1:
						{
							timelineGroup._isCollapsed = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						timelineGroup = timelineGroup2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((289810800), (value ? 1 : 0));
				goto IL_0040;
			}
		}

		public bool isLocked
		{
			get
			{
				return _isLocked;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_004f;
				IL_004f:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				TimelineGroup timelineGroup = default;
				while (true)
				{
					TimelineGroup timelineGroup2;
					int num3;
					switch (num)
					{
					case 0:
						timelineGroup2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timelineGroup = timelineGroup2;
							num = 3;
							continue;
						}
						goto IL_0074;
					case 3:
						timelineGroup2 = timelineGroup;
						num3 = TraceRt.WI((num2), (68068191));
						goto IL_0074;
					case 1:
						{
							timelineGroup._isLocked = (byte)num2 != 0;
							return;
						}
						IL_0074:
						num2 = num3;
						timelineGroup = timelineGroup2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((282312805), (value ? 1 : 0));
				goto IL_004f;
			}
		}

		public override string ToString()
		{
			return ((TimelineGroup)(this)).name;
		}

		public void Validate(IDirector root, IDirectable parent)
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
				((TimelineGroup)(this)).root = (IDirector)(root);
				return;
			}
			TraceRt.E0((338829680));
			goto IL_0029;
		}

		bool IDirectable.Initialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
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
				case 3:
					if (((TimelineGroup)(this)).actor != null)
					{
						num = 2;
						continue;
					}
					goto IL_0020;
				case 2:
					((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame;
					goto IL_0020;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0020:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((341674197));
			goto IL_0028;
		}

		void IDirectable.Enter()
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
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame)
					{
						goto IL_0048;
					}
					return;
				case 2:
					((TimelineGroup)(this)).OnEnter();
					return;
				}
				break;
				IL_0048:
				num = 2;
			}
			TraceRt.E0((363639651));
			goto IL_0067;
		}

		public virtual void OnEnter()
		{
		}

		public virtual bool BeforeEnter()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public virtual bool BeforeExit(out FP time)
		{
			time = (FP)(ExprUtility.Multiply((-1691519837), (0)));
			return (byte)(0) != 0;
		}

		void IDirectable.Update(FP time, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame;
				return;
			}
			int num2 = 3577466;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_0050;
		}

		void IDirectable.TimeUpdate(FP time, FP previousTime)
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
				((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame;
				return;
			}
			int num2 = 12998085;
			long serializedValue = time._serializedValue;
			int num3 = (int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0020;
		}

		void IDirectable.Reverse()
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
				((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame;
				return;
			}
			TraceRt.E0((454539595));
			goto IL_0020;
		}

		void IDirectable.Exit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame)
					{
						goto IL_0035;
					}
					return;
				case 0:
					((TimelineGroup)(this)).OnRootDestroyed();
					return;
				}
				break;
				IL_0035:
				num = 0;
			}
			TraceRt.E0((319282897));
			goto IL_001c;
		}

		void IDirectable.ReverseEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_009e;
			IL_009e:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 4:
					if (Threader.applicationIsPlaying)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (((IDirector)(((TimelineGroup)(this)).root)).isReSampleFrame)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					_ = 1;
					return;
				case 3:
					if (((TimelineGroup)(this)).initialTransformation != ActorInitialTransformation.UseOriginal)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((193823297));
			goto IL_009e;
		}

		void IDirectable.RootEnabled()
		{
		}

		void IDirectable.RootDisabled()
		{
		}

		void IDirectable.RootUpdated(FP time, FP previousTime)
		{
		}

		void IDirectable.RootDestroyed()
		{
			((TimelineGroup)(this)).OnRootDestroyed();
		}

		protected virtual void OnRootDestroyed()
		{
		}

		public virtual void OnEditorStop()
		{
		}
	}
}

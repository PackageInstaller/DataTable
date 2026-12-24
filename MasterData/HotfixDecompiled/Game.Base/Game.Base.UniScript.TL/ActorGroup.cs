namespace Game.Base.UniScript.TL
{
	[Game.Base.UniScript.CanvasCore.Design.Description("All tracks of an Actor Group affect a specific actor GameObject or one of it's Components. Specifying a name manually comes in handy if you want to set the target actor of this group via scripting. The ReferenceMode along with InitialCoordinates are essential when you are working with prefab actors.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class ActorGroup : TimelineGroup, IMemoryPackable<ActorGroup>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ActorGroupFormatter : MemoryPackFormatter<ActorGroup>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActorGroup value)
			{
				ActorGroup.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ActorGroup value)
			{
				ActorGroup.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ActorGroup?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_name")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal string _name;

		[fsSerializeAs("Id")]
		[MemoryPackOrder(1)]
		public int Id;

		[fsSerializeAs("_actor")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		internal IActor _actor;

		[fsSerializeAs("_referenceMode")]
		[MemoryPackOrder(3)]
		[MemoryPackInclude]
		internal ActorReferenceMode _referenceMode;

		[fsSerializeAs("_initialCoordinates")]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		internal ActorInitialTransformation _initialCoordinates;

		[fsSerializeAs("_initialLocalPosition")]
		[MemoryPackOrder(5)]
		[MemoryPackInclude]
		[fsHideInInspector]
		internal TSVector _initialLocalPosition;

		[fsSerializeAs("_initialLocalRotation")]
		[MemoryPackOrder(6)]
		[MemoryPackInclude]
		[fsHideInInspector]
		internal TSVector _initialLocalRotation;

		[fsSerializeAs("_displayVirtualMeshGizmo")]
		[MemoryPackOrder(7)]
		[MemoryPackInclude]
		[fsHideInInspector]
		internal bool _displayVirtualMeshGizmo = (byte)(1) != 0;

		[fsSerializeAs("_bEnemy")]
		[MemoryPackOrder(8)]
		[MemoryPackInclude]
		[fsHideInInspector]
		internal bool _bEnemy;

		[fsSerializeAs("_bGeneral")]
		[MemoryPackOrder(9)]
		[MemoryPackInclude]
		[fsHideInInspector]
		internal bool _bGeneral;

		[fsSerializeAs("_TeamIdx")]
		[MemoryPackOrder(10)]
		[MemoryPackInclude]
		[fsHideInInspector]
		internal int _teamIdx;

		public override string name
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
						return Id.ToString();
					}
					num = (string.IsNullOrEmpty(_name) ? 0 : 2);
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
				goto IL_0034;
				IL_0034:
				num = 3;
				goto IL_0008;
				IL_0008:
				object obj = default;
				ActorGroup actorGroup = default;
				while (true)
				{
					ActorGroup actorGroup2;
					object obj2;
					switch (num)
					{
					case 3:
						actorGroup2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							actorGroup = actorGroup2;
							num = 2;
							continue;
						}
						goto IL_0083;
					case 2:
						actorGroup2 = actorGroup;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((513269932), (517023551))));
						goto IL_0083;
					case 1:
						{
							actorGroup._name = (string)obj;
							return;
						}
						IL_0083:
						obj = obj2;
						actorGroup = actorGroup2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((424692899));
				goto IL_0034;
			}
		}

		public override IActor actor
		{
			get
			{
				return _actor;
			}
			set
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
				IActor actor = default;
				ActorGroup actorGroup = default;
				while (true)
				{
					ActorGroup actorGroup2;
					IActor actor2;
					switch (num)
					{
					case 2:
						actorGroup2 = this;
						actor2 = value;
						if (TraceRt.On)
						{
							actor = actor2;
							actorGroup = actorGroup2;
							num = 3;
							continue;
						}
						goto IL_008c;
					case 3:
						actorGroup2 = actorGroup;
						actor2 = actor;
						TraceRt.WO((actor2), (456586418));
						goto IL_008c;
					case 0:
						{
							actorGroup._actor = actor;
							return;
						}
						IL_008c:
						actor = actor2;
						actorGroup = actorGroup2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((-1924057426), (-2063015317))));
				goto IL_0035;
			}
		}

		public override ActorReferenceMode referenceMode
		{
			get
			{
				return _referenceMode;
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
				ActorGroup actorGroup = default;
				int num2 = default;
				while (true)
				{
					ActorGroup actorGroup2;
					int num3;
					switch (num)
					{
					case 0:
						actorGroup2 = actorGroup;
						num3 = TraceRt.WI((num2), (ExprUtility.Xor((593573223), (965823811))));
						goto IL_0082;
					case 3:
						actorGroup2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							actorGroup = actorGroup2;
							num = 0;
							continue;
						}
						goto IL_0082;
					case 1:
						{
							actorGroup._referenceMode = (ActorReferenceMode)num2;
							return;
						}
						IL_0082:
						num2 = num3;
						actorGroup = actorGroup2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((258569882));
				goto IL_0020;
			}
		}

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return _initialCoordinates;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_002c;
				IL_002c:
				num = 1;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				ActorGroup actorGroup = default;
				while (true)
				{
					ActorGroup actorGroup2;
					int num3;
					switch (num)
					{
					case 1:
						actorGroup2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							actorGroup = actorGroup2;
							num = 0;
							continue;
						}
						goto IL_0082;
					case 0:
						actorGroup2 = actorGroup;
						num3 = TraceRt.WI((num2), (53642089));
						goto IL_0082;
					case 3:
						{
							actorGroup._initialCoordinates = (ActorInitialTransformation)num2;
							return;
						}
						IL_0082:
						num2 = num3;
						actorGroup = actorGroup2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((2101016089), (1947715967))));
				goto IL_002c;
			}
		}

		public override bool displayVirtualMeshGizmo
		{
			get
			{
				return _displayVirtualMeshGizmo;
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
				int num2 = default;
				ActorGroup actorGroup = default;
				while (true)
				{
					ActorGroup actorGroup2;
					int num3;
					switch (num)
					{
					case 2:
						actorGroup2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actorGroup = actorGroup2;
							num = 3;
							continue;
						}
						goto IL_0080;
					case 3:
						actorGroup2 = actorGroup;
						num3 = TraceRt.WI((num2), (403891288));
						goto IL_0080;
					case 0:
						{
							actorGroup._displayVirtualMeshGizmo = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						actorGroup = actorGroup2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E1((379930437), (value ? 1 : 0));
				goto IL_0041;
			}
		}

		public bool bGeneral
		{
			get
			{
				return _bGeneral;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0054;
				IL_0054:
				num = 2;
				goto IL_0008;
				IL_0008:
				ActorGroup actorGroup = default;
				int num2 = default;
				while (true)
				{
					ActorGroup actorGroup2;
					int num3;
					switch (num)
					{
					case 0:
						actorGroup2 = actorGroup;
						num3 = TraceRt.WI((num2), (47623645));
						goto IL_007a;
					case 2:
						actorGroup2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actorGroup = actorGroup2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							actorGroup._bGeneral = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						actorGroup = actorGroup2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((94168107), (value ? 1 : 0));
				goto IL_0054;
			}
		}

		public bool bEnemy
		{
			get
			{
				return _bEnemy;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0048;
				IL_0048:
				num = 0;
				goto IL_0008;
				IL_0008:
				ActorGroup actorGroup = default;
				int num2 = default;
				while (true)
				{
					ActorGroup actorGroup2;
					int num3;
					switch (num)
					{
					case 1:
						actorGroup2 = actorGroup;
						num3 = TraceRt.WI((num2), (470174763));
						goto IL_007a;
					case 0:
						actorGroup2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actorGroup = actorGroup2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 2:
						{
							actorGroup._bEnemy = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						actorGroup = actorGroup2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((54331403), (value ? 1 : 0));
				goto IL_0048;
			}
		}

		public int teamIdx
		{
			get
			{
				return _teamIdx;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003b;
				IL_003b:
				num = 2;
				goto IL_0008;
				IL_0008:
				ActorGroup actorGroup = default;
				int num2 = default;
				while (true)
				{
					ActorGroup actorGroup2;
					int num3;
					switch (num)
					{
					case 1:
						actorGroup2 = actorGroup;
						num3 = TraceRt.WI((num2), (534904900));
						goto IL_007a;
					case 2:
						actorGroup2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							actorGroup = actorGroup2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							actorGroup._teamIdx = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						actorGroup = actorGroup2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((174478935), (value));
				goto IL_003b;
			}
		}

		public override void OnEditorStop()
		{
			((TimelineGroup)(this)).OnEditorStop();
		}

		static ActorGroup()
		{
			ActorGroup.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_6_default;
			__obf_state_6_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActorGroup>)(new ActorGroupFormatter()));
				goto IL_00a4;
			__obf_state_6_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ActorGroup>())
				{
					goto __obf_state_6_4;
				}
				goto IL_00a4;
			__obf_state_6_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TimelineGroup.ActorReferenceMode>())
				{
					goto __obf_state_6_6;
				}
				goto IL_00af;
			__obf_state_6_8:
				if (!MemoryPackFormatterProvider.IsRegistered<TimelineGroup.ActorInitialTransformation>())
				{
					goto __obf_state_6_0;
				}
				return;
			__obf_state_6_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineGroup.ActorInitialTransformation>)(new UnmanagedFormatter<ActorInitialTransformation>()));
				return;
			__obf_state_6_9:
				if (!MemoryPackFormatterProvider.IsRegistered<ActorGroup[]>())
				{
					goto __obf_state_6_5;
				}
				goto IL_0116;
			__obf_state_6_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TimelineTrack>>())
				{
					goto __obf_state_6_2;
				}
				goto IL_0047;
			__obf_state_6_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TimelineTrack>>)(new ListFormatter<TimelineTrack>()));
				goto IL_0047;
			__obf_state_6_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TimelineGroup.ActorReferenceMode>)(new UnmanagedFormatter<ActorReferenceMode>()));
				goto IL_00af;
			__obf_state_6_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActorGroup[]>)(new ArrayFormatter<ActorGroup>()));
					goto IL_0116;
				}
			IL_00af:
				goto __obf_state_6_8;
			IL_0047:
				goto __obf_state_6_1;
			IL_0116:
				goto __obf_state_6_3;
			IL_00a4:
				goto __obf_state_6_9;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActorGroup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value._tracks);
			writer.WriteUnmanaged(in value._isCollapsed, in value._active, in value._isLocked, in value._uid);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value.Id);
			writer.WriteValue(in value._actor);
			writer.WriteUnmanaged(in value._referenceMode, in value._initialCoordinates, in value._initialLocalPosition, in value._initialLocalRotation, in value._displayVirtualMeshGizmo, in value._bEnemy, in value._bGeneral, in value._teamIdx);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ActorGroup? value)
		{
			int num = 43;
			TSVector tSVector = default;
			byte b = default;
			bool flag3 = default;
			ActorInitialTransformation initialCoordinates = default;
			bool flag = default;
			ActorReferenceMode actorReferenceMode = default;
			bool flag5 = default;
			bool active = default;
			IActor actor = default;
			TSVector tSVector2 = default;
			List<TimelineTrack> list = default;
			bool flag4 = default;
			int uid = default;
			int id = default;
			bool flag2 = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 81:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 68;
						break;
					}
					goto IL_1254;
				case 29:
					if (10 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0e4b;
				case 11:
					value._bGeneral = flag3;
					goto IL_0c23;
				case 92:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_1254;
				case 89:
					value = new ActorGroup();
					num = (MemoryPackSerializer.release ? 35 : 56);
					break;
				case 96:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_044a;
				case 33:
					if (13 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0603;
				case 8:
					if ((12) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0afa;
				case 74:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorInitialTransformation>(out *(TimelineGroup.ActorInitialTransformation*)((UIntPtr)(&initialCoordinates)));
					if (b != 10)
					{
						num = 20;
						break;
					}
					goto IL_1254;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 95;
						break;
					}
					goto IL_1254;
				case 14:
					value._referenceMode = actorReferenceMode;
					goto IL_0203;
				case 93:
					value._isLocked = flag5;
					goto IL_0b82;
				case 69:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorInitialTransformation>(out *(TimelineGroup.ActorInitialTransformation*)((UIntPtr)(&initialCoordinates)));
					if (b != 10)
					{
						num = 26;
						break;
					}
					goto IL_1254;
				case 28:
					if (4 <= b)
					{
						num = 93;
						break;
					}
					goto IL_0b82;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_1254;
				case 7:
					value._actor = actor;
					goto IL_1071;
				case 32:
					if (6 <= b)
					{
						num = 66;
						break;
					}
					goto IL_03a5;
				case 5:
					if (2 <= b)
					{
						num = 109;
						break;
					}
					goto IL_0dc1;
				case 104:
					value._referenceMode = actorReferenceMode;
					goto IL_0d2b;
				case 38:
					value._active = active;
					goto IL_044a;
				case 103:
					value._initialLocalPosition = tSVector2;
					goto IL_0c17;
				case 56:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_117e;
				case 25:
					list = null;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					active = (byte)(0) != 0;
					flag5 = (byte)(0) != 0;
					uid = 0;
					text = null;
					id = 0;
					actor = null;
					actorReferenceMode = (ActorReferenceMode)(0);
					initialCoordinates = (ActorInitialTransformation)(0);
					tSVector2 = default;
					tSVector = default;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0aa3;
				case 41:
					value._initialLocalRotation = tSVector;
					goto IL_0303;
				case 22:
					if (value != null)
					{
						goto IL_0399;
					}
					goto IL_0aae;
				case 58:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_05af;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					if (b != 11)
					{
						num = 81;
						break;
					}
					goto IL_1254;
				case 24:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 19;
						break;
					}
					goto IL_123c;
				case 31:
					value._isCollapsed = flag4;
					goto IL_0a4f;
				case 80:
					num = ((value != null) ? 54 : 25);
					break;
				case 75:
					value._teamIdx = num2;
					return;
				case 71:
					value._displayVirtualMeshGizmo = flag2;
					goto IL_1353;
				case 47:
					num = ((value == null) ? 86 : 60);
					break;
				case 66:
					value._name = text;
					goto IL_03a5;
				case 34:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_082d;
				case 63:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_1254;
				case 54:
					list = value._tracks;
					flag4 = value._isCollapsed;
					active = value._active;
					flag5 = value._isLocked;
					uid = value._uid;
					text = value._name;
					id = value.Id;
					actor = value._actor;
					actorReferenceMode = value._referenceMode;
					initialCoordinates = value._initialCoordinates;
					tSVector2 = value._initialLocalPosition;
					tSVector = value._initialLocalRotation;
					flag2 = value._displayVirtualMeshGizmo;
					flag = value._bEnemy;
					flag3 = value._bGeneral;
					num2 = value._teamIdx;
					goto IL_0aa3;
				case 70:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_12a6;
				case 105:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != (12))
					{
						num = 15;
						break;
					}
					goto IL_1254;
				case 49:
					if (16 <= b)
					{
						num = 75;
						break;
					}
					return;
				case 83:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0c23;
				case 99:
					if (13 <= b)
					{
						num = 71;
						break;
					}
					goto IL_1353;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_1254;
				case 40:
					value._uid = uid;
					goto IL_10de;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(IActor?*)((UIntPtr)(&actor)));
					if (b != 8)
					{
						num = 73;
						break;
					}
					goto IL_1254;
				case 48:
					value._isLocked = flag5;
					goto IL_08ac;
				case 39:
					value._bEnemy = flag;
					goto IL_0aba;
				case 0:
					value._initialLocalPosition = tSVector2;
					goto IL_107d;
				case 42:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 102;
						break;
					}
					goto IL_1254;
				case 79:
					if (11 <= b)
					{
						num = 0;
						break;
					}
					goto IL_107d;
				case 101:
					value._actor = actor;
					goto IL_0b9a;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 2)
					{
						num = 63;
						break;
					}
					goto IL_1254;
				case 55:
					if (9 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0203;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_1254;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 72;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 16 : 16);
					num = 16;
					break;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 4)
					{
						num = 82;
						break;
					}
					goto IL_1254;
				case 59:
					value._tracks = list;
					value._isCollapsed = flag4;
					value._active = active;
					value._isLocked = flag5;
					value._uid = uid;
					value._name = text;
					value.Id = id;
					value._actor = actor;
					value._referenceMode = actorReferenceMode;
					value._initialCoordinates = initialCoordinates;
					value._initialLocalPosition = tSVector2;
					value._initialLocalRotation = tSVector;
					value._displayVirtualMeshGizmo = flag2;
					value._bEnemy = flag;
					value._bGeneral = flag3;
					value._teamIdx = num2;
					return;
				case 88:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ActorGroup)), ((b2)), ((b)));
					return;
				case 36:
					value._name = text;
					goto IL_082d;
				case 82:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_1254;
				case 107:
					value._tracks = list;
					goto IL_06da;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(IActor?*)((UIntPtr)(&actor)));
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_1254;
				case 65:
					if (14 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0aba;
				case 72:
					value = null;
					return;
				case 51:
					value._initialCoordinates = initialCoordinates;
					goto IL_0b13;
				case 95:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 62;
						break;
					}
					goto IL_1254;
				case 19:
					value._bGeneral = flag3;
					goto IL_123c;
				case 17:
					if ((12) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0303;
				case 50:
					value._teamIdx = num2;
					return;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 97;
						break;
					}
					goto IL_1254;
				case 98:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_07dc;
				case 37:
					if (9 <= b)
					{
						num = 104;
						break;
					}
					goto IL_0d2b;
				case 97:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 91;
						break;
					}
					goto IL_1254;
				case 100:
					if (11 <= b)
					{
						num = 103;
						break;
					}
					goto IL_0c17;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 105;
						break;
					}
					goto IL_1254;
				case 84:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_10de;
				case 85:
					value.Id = id;
					goto IL_05af;
				case 61:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03bf;
				case 68:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 9;
						break;
					}
					goto IL_1254;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineTrack>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_1254;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 5)
					{
						num = 92;
						break;
					}
					goto IL_1254;
				case 46:
					value._tracks = list;
					goto IL_117e;
				case 60:
					list = value._tracks;
					flag4 = value._isCollapsed;
					active = value._active;
					flag5 = value._isLocked;
					uid = value._uid;
					text = value._name;
					id = value.Id;
					actor = value._actor;
					actorReferenceMode = value._referenceMode;
					initialCoordinates = value._initialCoordinates;
					tSVector2 = value._initialLocalPosition;
					tSVector = value._initialLocalRotation;
					flag2 = value._displayVirtualMeshGizmo;
					flag = value._bEnemy;
					flag3 = value._bGeneral;
					num2 = value._teamIdx;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineTrack>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(IActor?*)((UIntPtr)(&actor)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorReferenceMode>(out *(TimelineGroup.ActorReferenceMode*)((UIntPtr)(&actorReferenceMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorInitialTransformation>(out *(TimelineGroup.ActorInitialTransformation*)((UIntPtr)(&initialCoordinates)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0399;
				case 18:
					if (8 <= b)
					{
						num = 101;
						break;
					}
					goto IL_0b9a;
				case 94:
					value._initialCoordinates = initialCoordinates;
					goto IL_0e4b;
				case 21:
					value._uid = uid;
					goto IL_12a6;
				case 57:
					value._bEnemy = flag;
					goto IL_07dc;
				case 62:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 16)
					{
					}
					goto IL_1254;
				case 78:
					value._displayVirtualMeshGizmo = flag2;
					goto IL_0603;
				case 52:
					value._initialLocalRotation = tSVector;
					goto IL_0afa;
				case 16:
					b2 = (byte)num3;
					num = ((b == b2) ? 47 : 77);
					break;
				case 67:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorReferenceMode>(out *(TimelineGroup.ActorReferenceMode*)((UIntPtr)(&actorReferenceMode)));
					if (b != 9)
					{
						num = 74;
						break;
					}
					goto IL_1254;
				case 109:
					value._isCollapsed = flag4;
					goto IL_0dc1;
				case 102:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_1254;
				case 3:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0a4f;
				case 106:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_1254;
				case 108:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					goto IL_1071;
				case 73:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorReferenceMode>(out *(TimelineGroup.ActorReferenceMode*)((UIntPtr)(&actorReferenceMode)));
					if (b != 9)
					{
						num = 69;
						break;
					}
					goto IL_1254;
				case 87:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_1035;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 16;
					goto IL_1254;
				case 30:
					value._active = active;
					goto IL_03bf;
				case 86:
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<TimelineTrack>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int>(out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag5)), out *(int*)((UIntPtr)(&uid)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					actor = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<IActor>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TimelineGroup.ActorReferenceMode, TimelineGroup.ActorInitialTransformation, TSVector, TSVector, bool, bool, bool, int>(out *(TimelineGroup.ActorReferenceMode*)((UIntPtr)(&actorReferenceMode)), out *(TimelineGroup.ActorInitialTransformation*)((UIntPtr)(&initialCoordinates)), out *(TSVector*)((UIntPtr)(&tSVector2)), out *(TSVector*)((UIntPtr)(&tSVector)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0aae;
				case 77:
					num = ((b <= b2) ? 80 : 88);
					break;
				case 13:
					value.Id = id;
					goto IL_1035;
				case 91:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 10;
						break;
					}
					goto IL_1254;
				case 35:
					if ((1) <= b)
					{
						num = 107;
						break;
					}
					goto IL_06da;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<TimelineTrack>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
						num = 106;
						break;
					}
					goto IL_1254;
				case 76:
					if (16 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 64:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_08ac;
				case 90:
					{
						if (10 <= b)
						{
							num = 51;
							break;
						}
						goto IL_0b13;
					}
					IL_1353:
					num = 65;
					break;
					IL_1035:
					num = 18;
					break;
					IL_0a4f:
					num = 96;
					break;
					IL_123c:
					num = 49;
					break;
					IL_0afa:
					num = 33;
					break;
					IL_05af:
					num = 108;
					break;
					IL_0399:
					num = 59;
					break;
					IL_0aae:
					num = 89;
					break;
					IL_03bf:
					num = 28;
					break;
					IL_0303:
					num = 99;
					break;
					IL_0aa3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 2);
						break;
					}
					goto IL_1254;
					IL_0c23:
					num = 76;
					break;
					IL_0603:
					num = 98;
					break;
					IL_07dc:
					num = 24;
					break;
					IL_117e:
					num = 3;
					break;
					IL_0b13:
					num = 79;
					break;
					IL_0c17:
					num = 8;
					break;
					IL_06da:
					num = 5;
					break;
					IL_0d2b:
					num = 90;
					break;
					IL_0dc1:
					num = 61;
					break;
					IL_044a:
					num = 64;
					break;
					IL_03a5:
					num = 58;
					break;
					IL_0b9a:
					num = 37;
					break;
					IL_1071:
					num = 55;
					break;
					IL_107d:
					num = 17;
					break;
					IL_0aba:
					num = 83;
					break;
					IL_08ac:
					num = 70;
					break;
					IL_10de:
					num = 34;
					break;
					IL_1254:
					num = 22;
					break;
					IL_0e4b:
					num = 100;
					break;
					IL_0b82:
					num = 84;
					break;
					IL_12a6:
					num = 32;
					break;
					IL_0203:
					num = 29;
					break;
					IL_082d:
					num = 87;
					break;
				}
			}
		}
	}
}

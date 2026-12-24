namespace VGame.UniScript.Impl
{
	[Name("未命中派生", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Description("若对方受击状态符合判定，则输入打断按键", "https://iwiki.woa.com/p/4017298874#%E6%9C%AA%E5%91%BD%E4%B8%AD%E6%B4%BE%E7%94%9F")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_UnhitDerive : EventClip, IMemoryPackable<CLIP_UnhitDerive>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_UnhitDeriveFormatter : MemoryPackFormatter<CLIP_UnhitDerive>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UnhitDerive value)
			{
				CLIP_UnhitDerive.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_UnhitDerive value)
			{
				CLIP_UnhitDerive.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cg")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public List<CancelInputGroup> cancelInputGroups = new List<CancelInputGroup>
		{
			new CancelInputGroup
			{
				time = (FP)(0),
				keyList = new List<CancelInput>
				{
					new CancelInput
					{
						key = (EInputKey)(200),
						randWeight = (FP)(1)
					}
				}
			}
		};

		[MemoryPackOrder(1)]
		[fsSerializeAs("bd")]
		public bool bDodge = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[MemoryPackOrder(2)]
		[fsSerializeAs("bb")]
		public bool bBlock = (byte)(1) != 0;

		[MemoryPackOrder(3)]
		[fsSerializeAs("bp")]
		public bool bParry = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[NonSerialized]
		public bool bNeedCancel_t;

		[NonSerialized]
		public FP targetTime = (FP)(ExprUtility.Multiply((-1691519837), (0)));

		[NonSerialized]
		public EInputKey targetKey;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_00d6;
				IL_00d6:
				num = 6;
				goto IL_0008;
				IL_0008:
				object obj22 = default;
				object obj21 = default;
				object obj20 = default;
				object obj26 = default;
				object obj28 = default;
				object obj30 = default;
				object obj32 = default;
				object obj13 = default;
				object obj11 = default;
				object obj9 = default;
				object obj7 = default;
				object obj34 = default;
				object obj33 = default;
				object obj15 = default;
				object obj17 = default;
				object obj19 = default;
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				object obj4 = default;
				object obj5 = default;
				while (true)
				{
					object obj35;
					object obj36;
					object obj37;
					string text4;
					object obj24;
					object obj23;
					string text2;
					object obj6;
					object obj8;
					object obj10;
					object obj12;
					string text;
					switch (num)
					{
					case 7:
						obj35 = obj22;
						obj36 = obj21;
						obj37 = obj20;
						text4 = "拼刀 ";
						goto IL_015c;
					case 0:
					{
						object obj25 = obj26;
						object obj27 = obj28;
						object obj29 = obj30;
						object obj31 = obj32;
						if (!bParry)
						{
							obj13 = obj31;
							obj11 = obj29;
							obj9 = obj27;
							obj7 = obj25;
							num = 9;
						}
						else
						{
							obj13 = obj31;
							obj11 = obj29;
							obj9 = obj27;
							obj7 = obj25;
							num = 1;
						}
						continue;
					}
					case 4:
						obj24 = obj34;
						obj23 = obj33;
						text2 = "";
						goto IL_012a;
					case 5:
						obj24 = obj34;
						obj23 = obj33;
						text2 = "闪避 ";
						goto IL_012a;
					case 10:
						obj35 = obj22;
						obj36 = obj21;
						obj37 = obj20;
						text4 = "";
						goto IL_015c;
					case 6:
					{
						string text3 = ((EventClip)(this)).info;
						if (!bDodge)
						{
							obj33 = ":";
							obj34 = text3;
							num = 4;
						}
						else
						{
							obj33 = ":";
							obj34 = text3;
							num = 5;
						}
						continue;
					}
					case 3:
					{
						object obj14 = obj15;
						object obj16 = obj17;
						object obj18 = obj19;
						if (!bBlock)
						{
							obj20 = obj18;
							obj21 = obj16;
							obj22 = obj14;
							num = 10;
						}
						else
						{
							obj20 = obj18;
							obj21 = obj16;
							obj22 = obj14;
							num = 7;
						}
						continue;
					}
					case 1:
						obj6 = obj7;
						obj8 = obj9;
						obj10 = obj11;
						obj12 = obj13;
						text = "格挡 ";
						goto IL_0195;
					case 9:
						obj6 = obj7;
						obj8 = obj9;
						obj10 = obj11;
						obj12 = obj13;
						text = "";
						goto IL_0195;
					case 8:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(obj5));
						}
						IL_0195:
						obj5 = text;
						obj4 = obj12;
						obj3 = obj10;
						obj2 = obj8;
						obj = obj6;
						num = 8;
						continue;
						IL_012a:
						obj19 = text2;
						obj17 = obj23;
						obj15 = obj24;
						num = 3;
						continue;
						IL_015c:
						obj32 = text4;
						obj30 = obj37;
						obj28 = obj36;
						obj26 = obj35;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((358905598));
				goto IL_00d6;
			}
		}

		static CLIP_UnhitDerive()
		{
			CLIP_UnhitDerive.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<List<CancelInputGroup>>())
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CancelInputGroup>>)(new ListFormatter<CancelInputGroup>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UnhitDerive[]>)(new ArrayFormatter<CLIP_UnhitDerive>()));
					goto IL_0098;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UnhitDerive[]>())
					{
						num = 3;
						continue;
					}
					goto IL_0098;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UnhitDerive>)(new CLIP_UnhitDeriveFormatter()));
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UnhitDerive>())
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0098:
					num = 4;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UnhitDerive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (12) : (12));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid);
			ListFormatter.SerializePackable(ref writer, value.cancelInputGroups);
			writer.WriteUnmanaged(in value.bDodge, in value.bBlock, in value.bParry);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_UnhitDerive? value)
		{
			int num = 16;
			byte b2 = default;
			byte b = default;
			bool once = default;
			FP fP = default;
			int uid = default;
			int id = default;
			bool enable = default;
			FP fP2 = default;
			List<CancelInputGroup> list = default;
			bool flag3 = default;
			bool flag = default;
			bool flag2 = default;
			string text = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 66:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_UnhitDerive)), ((b2)), ((b)));
					return;
				case 27:
					value.Once = once;
					goto IL_0dbe;
				case 82:
					if (10 <= b)
					{
						num = 32;
						break;
					}
					goto IL_071b;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_08ca;
				case 18:
					if (9 <= b)
					{
						num = 21;
						break;
					}
					goto IL_02b8;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_08ca;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 53;
						break;
					}
					goto IL_08ca;
				case 7:
					if (8 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0aaf;
				case 42:
					num3 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f68;
				case 39:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					value.cancelInputGroups = list;
					value.bDodge = flag3;
					value.bBlock = flag;
					value.bParry = flag2;
					return;
				case 54:
					num3 = 12;
					goto IL_0f68;
				case 32:
					value.bDodge = flag3;
					goto IL_071b;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					list = ListFormatter.DeserializePackable<CancelInputGroup>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out flag3, out flag, out flag2);
					goto IL_0cd0;
				case 61:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0577;
				case 52:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 10;
						break;
					}
					goto IL_08ca;
				case 15:
					if (11 <= b)
					{
						num = 22;
						break;
					}
					goto IL_068c;
				case 12:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					list = value.cancelInputGroups;
					flag3 = value.bDodge;
					flag = value.bBlock;
					flag2 = value.bParry;
					goto IL_0173;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 64;
						break;
					}
					goto IL_08ca;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_08ca;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_08ca;
				case 33:
					value._id = id;
					goto IL_0577;
				case 22:
					value.bBlock = flag;
					goto IL_068c;
				case 9:
					if (6 <= b)
					{
						num = 83;
						break;
					}
					goto IL_01c6;
				case 3:
					num = ((value == null) ? 41 : 40);
					break;
				case 71:
					value.fireEventName = text;
					goto IL_082a;
				case 25:
					if (6 <= b)
					{
						num = 76;
						break;
					}
					goto IL_0460;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					_ = 12;
					goto IL_08ca;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_08ca;
				case 51:
					value.bBlock = flag;
					goto IL_0dca;
				case 34:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 9)
					{
						num = 1;
						break;
					}
					goto IL_08ca;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 65;
						break;
					}
					goto IL_08ca;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 87;
						break;
					}
					goto IL_08ca;
				case 83:
					value._length = fP2;
					goto IL_01c6;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 74;
						break;
					}
					goto IL_08ca;
				case 67:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_026d;
				case 77:
					value.fireEventName = text;
					goto IL_0603;
				case 68:
					value.Once = once;
					goto IL_081e;
				case 50:
					value = new CLIP_UnhitDerive();
					num = (MemoryPackSerializer.release ? 17 : 61);
					break;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_08ca;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != (12))
					{
					}
					goto IL_08ca;
				case 23:
					if (5 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0603;
				case 24:
					value._enable = enable;
					goto IL_026d;
				case 11:
					value = null;
					return;
				case 75:
					num = ((b <= b2) ? 57 : 66);
					break;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_08ca;
				case 57:
					num = ((value != null) ? 12 : 19);
					break;
				case 63:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07b6;
				case 29:
					if (5 <= b)
					{
						num = 71;
						break;
					}
					goto IL_082a;
				case 26:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0dbe;
				case 40:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					list = value.cancelInputGroups;
					flag3 = value.bDodge;
					flag = value.bBlock;
					flag2 = value.bParry;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					ListFormatter.DeserializePackable(ref reader, ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_03f1;
				case 84:
					if (value != null)
					{
						goto IL_03f1;
					}
					goto IL_0cd0;
				case 70:
					value._id = id;
					goto IL_08a1;
				case 20:
					value._uid = uid;
					goto IL_06cb;
				case 56:
					value.bParry = flag2;
					return;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_08ca;
				case 48:
					value.Name = text2;
					goto IL_0916;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 79;
						break;
					}
					goto IL_08ca;
				case 19:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					list = null;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0173;
				case 47:
					if ((12) <= b)
					{
						num = 56;
						break;
					}
					return;
				case 44:
					value.Name = text2;
					goto IL_0f1d;
				case 60:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0916;
				case 14:
					value.bDodge = flag3;
					goto IL_0ef8;
				case 78:
					if (2 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0abb;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 54 : 42);
					}
					else
					{
						num = 11;
					}
					break;
				case 45:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0f1d;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_08ca;
				case 6:
					if (3 <= b)
					{
						num = 62;
						break;
					}
					goto IL_07dc;
				case 80:
					if (11 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0dca;
				case 36:
					if (2 <= b)
					{
						num = 72;
						break;
					}
					goto IL_01ea;
				case 74:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_08ca;
				case 38:
					value.cancelInputGroups = list;
					goto IL_07b6;
				case 86:
					b2 = (byte)num2;
					num = ((b != b2) ? 75 : 3);
					break;
				case 53:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 9)
					{
						num = 55;
						break;
					}
					goto IL_08ca;
				case 73:
					if ((12) <= b)
					{
						num = 37;
						break;
					}
					return;
				case 8:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					goto IL_06cb;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 59;
						break;
					}
					goto IL_08ca;
				case 72:
					value._startTime = fP;
					goto IL_01ea;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 11)
					{
						num = 58;
						break;
					}
					goto IL_08ca;
				case 5:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_081e;
				case 21:
					value.cancelInputGroups = list;
					goto IL_02b8;
				case 76:
					value._length = fP2;
					goto IL_0460;
				case 62:
					value._enable = enable;
					goto IL_07dc;
				case 43:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0ef8;
				case 85:
					value._uid = uid;
					goto IL_0aaf;
				case 37:
					value.bParry = flag2;
					return;
				case 81:
					value._startTime = fP;
					goto IL_0abb;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_08ca;
				case 17:
					{
						if ((1) <= b)
						{
							num = 70;
							break;
						}
						goto IL_08a1;
					}
					IL_0dca:
					num = 47;
					break;
					IL_0f68:
					num2 = num3;
					num = 86;
					break;
					IL_0460:
					num = 45;
					break;
					IL_082a:
					num = 9;
					break;
					IL_0aaf:
					num = 63;
					break;
					IL_01ea:
					num = 67;
					break;
					IL_07dc:
					num = 26;
					break;
					IL_01c6:
					num = 60;
					break;
					IL_0abb:
					num = 6;
					break;
					IL_0ef8:
					num = 80;
					break;
					IL_0f1d:
					num = 8;
					break;
					IL_071b:
					num = 15;
					break;
					IL_0916:
					num = 7;
					break;
					IL_0173:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 69);
						break;
					}
					goto IL_08ca;
					IL_06cb:
					num = 18;
					break;
					IL_08a1:
					num = 36;
					break;
					IL_03f1:
					num = 39;
					break;
					IL_02b8:
					num = 82;
					break;
					IL_07b6:
					num = 43;
					break;
					IL_068c:
					num = 73;
					break;
					IL_0dbe:
					num = 23;
					break;
					IL_08ca:
					num = 84;
					break;
					IL_0577:
					num = 78;
					break;
					IL_081e:
					num = 29;
					break;
					IL_0603:
					num = 25;
					break;
					IL_0cd0:
					num = 50;
					break;
					IL_026d:
					num = 5;
					break;
				}
			}
		}
	}
}

namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Invert", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Inverts Success to Failure and Failure to Success.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Remap", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Inverter : BTDecorator, IMemoryPackable<Inverter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InverterFormatter : MemoryPackFormatter<Inverter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Inverter value)
			{
				Inverter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Inverter value)
			{
				Inverter.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Inverter?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00a1;
			IL_00a1:
			num = 2;
			goto IL_000b;
			IL_000b:
			Status status = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (Status)(1);
				case 4:
					((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					status = ((Node)(this)).status;
					num = ((status == Status.Failure) ? 0 : 5);
					continue;
				case 2:
					if (((BTDecorator)(this)).decoratedConnection == null)
					{
						return (Status)5;
					}
					num = 4;
					continue;
				case 6:
					return (Status)(0);
				case 5:
					num = ((status == (Status)(1)) ? 6 : 1);
					continue;
				case 1:
					return ((Node)(this)).status;
				}
				break;
			}
			TraceRt.E0((204440669));
			goto IL_00a1;
		}

		static Inverter()
		{
			Inverter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_56_default;
			__obf_state_56_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Inverter[]>)(new ArrayFormatter<Inverter>()));
				return;
			__obf_state_56_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Inverter>)(new InverterFormatter()));
				goto IL_006c;
			__obf_state_56_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Inverter[]>())
				{
					goto __obf_state_56_2;
				}
				return;
			__obf_state_56_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Inverter>())
					{
						goto __obf_state_56_3;
					}
					goto IL_006c;
				}
			IL_006c:
				goto __obf_state_56_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Inverter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Inverter? value)
		{
			int num = 13;
			byte b2 = default;
			byte b = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Inverter)), ((b2)), ((b)));
					return;
				case 24:
					value._name = text2;
					goto IL_0168;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					_ = 5;
					goto IL_0199;
				case 18:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0199;
				case 15:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					return;
				case 7:
					value._grouptag = grouptag;
					goto IL_0174;
				case 19:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_0199;
				case 35:
					value._grouptag = grouptag;
					goto IL_04f4;
				case 2:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04f4;
				case 36:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_027b;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0199;
				case 39:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06f9;
				case 17:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_01b1;
				case 5:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0199;
				case 33:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					goto IL_06f9;
				case 27:
					value._ID = iD;
					return;
				case 30:
					num = ((b > b2) ? 6 : 16);
					break;
				case 43:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0350;
				case 11:
					value._name = text2;
					goto IL_029a;
				case 21:
					if (value != null)
					{
						goto IL_05ef;
					}
					goto IL_0620;
				case 0:
					value = null;
					return;
				case 31:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_0199;
				case 38:
					value._tag = text;
					goto IL_01b1;
				case 12:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_05ef;
				case 3:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0199;
				case 14:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_0620;
				case 25:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_01a5;
				case 41:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 22:
					value._ID = iD;
					return;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
					}
					goto IL_0199;
				case 16:
					num = ((value != null) ? 33 : 39);
					break;
				case 32:
					value._UID = uID;
					goto IL_01a5;
				case 23:
					value._tag = text;
					goto IL_0350;
				case 9:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_029a;
				case 10:
					value = new Inverter();
					num = (MemoryPackSerializer.release ? 36 : 25);
					break;
				case 1:
					value._UID = uID;
					goto IL_027b;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 30 : 20);
					break;
				case 29:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 28:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0199;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 4;
					}
					else
					{
						num = 0;
					}
					break;
				case 26:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0174;
				case 20:
					num = ((value == null) ? 14 : 12);
					break;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0199;
				case 37:
					{
						if (2 <= b)
						{
							num = 24;
							break;
						}
						goto IL_0168;
					}
					IL_0168:
					num = 2;
					break;
					IL_0174:
					num = 17;
					break;
					IL_01b1:
					num = 29;
					break;
					IL_06f9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 28);
						break;
					}
					goto IL_0199;
					IL_0199:
					num = 21;
					break;
					IL_027b:
					num = 9;
					break;
					IL_01a5:
					num = 37;
					break;
					IL_05ef:
					num = 15;
					break;
					IL_0620:
					num = 10;
					break;
					IL_029a:
					num = 26;
					break;
					IL_04f4:
					num = 43;
					break;
					IL_0350:
					num = 41;
					break;
				}
			}
		}
	}
}

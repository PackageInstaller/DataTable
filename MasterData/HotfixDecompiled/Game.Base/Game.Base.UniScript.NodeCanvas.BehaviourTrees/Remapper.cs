namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Remap", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Remaps the child status to another status. Used to either invert the child's return status or to always return a specific status.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Remap", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Remapper : BTDecorator, IMemoryPackable<Remapper>, IMemoryPackFormatterRegister
	{
		public enum RemapStatus
		{
			Failure,
			Success
		}

		[Preserve]
		private sealed class RemapperFormatter : MemoryPackFormatter<Remapper>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Remapper value)
			{
				Remapper.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Remapper value)
			{
				Remapper.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Remapper?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("successRemap")]
		[MemoryPackOrder(0)]
		public RemapStatus successRemap = (RemapStatus)(1);

		[fsSerializeAs("failureRemap")]
		[MemoryPackOrder(1)]
		public RemapStatus failureRemap;

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_009d;
			IL_009d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Status status = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (Status)successRemap;
				case 3:
					num = ((status == (Status)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 5);
					continue;
				case 2:
					return (Status)failureRemap;
				case 0:
					if (((BTDecorator)(this)).decoratedConnection == null)
					{
						return (Status)5;
					}
					num = 1;
					continue;
				case 1:
					((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					status = ((Node)(this)).status;
					num = ((status == Status.Failure) ? 2 : 3);
					continue;
				case 5:
					return ((Node)(this)).status;
				}
				break;
			}
			TraceRt.E0((135952894));
			goto IL_009d;
		}

		static Remapper()
		{
			Remapper.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_61_default;
			__obf_state_61_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Remapper>())
				{
					goto __obf_state_61_5;
				}
				goto IL_0045;
			__obf_state_61_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Remapper[]>)(new ArrayFormatter<Remapper>()));
				goto IL_005b;
			__obf_state_61_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Remapper.RemapStatus>())
				{
					goto __obf_state_61_0;
				}
				return;
			__obf_state_61_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Remapper.RemapStatus>)(new UnmanagedFormatter<RemapStatus>()));
				return;
			__obf_state_61_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Remapper>)(new RemapperFormatter()));
				goto IL_0045;
			__obf_state_61_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Remapper[]>())
					{
						goto __obf_state_61_4;
					}
					goto IL_005b;
				}
			IL_0045:
				goto __obf_state_61_2;
			IL_005b:
				goto __obf_state_61_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Remapper? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.successRemap, in value.failureRemap);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Remapper? value)
		{
			int num = 36;
			byte b = default;
			RemapStatus remapStatus2 = default;
			int iD = default;
			RemapStatus remapStatus = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0163;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Remapper.RemapStatus>(out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus2)));
					_ = 7;
					goto IL_0519;
				case 5:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_013f;
				case 41:
					if (value == null)
					{
						goto IL_00f3;
					}
					goto IL_03fe;
				case 31:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0519;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Remapper.RemapStatus>(out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus2)));
					if (b != 7)
					{
					}
					goto IL_0519;
				case 37:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0217;
				case 3:
					value._grouptag = grouptag;
					goto IL_0455;
				case 9:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0230;
				case 13:
					value._grouptag = grouptag;
					goto IL_02b1;
				case 10:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0519;
				case 40:
					value.failureRemap = remapStatus2;
					return;
				case 0:
					value._ID = iD;
					goto IL_079c;
				case 35:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_02a5;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Remapper.RemapStatus>(out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0519;
				case 46:
					value._name = text;
					goto IL_03f2;
				case 24:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 23:
					value = new Remapper();
					num = (MemoryPackSerializer.release ? 19 : 51);
					break;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Remapper.RemapStatus>(out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_0519;
				case 14:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_02b1;
				case 6:
					b2 = (byte)num2;
					num = ((b == b2) ? 53 : 39);
					break;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0519;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_0519;
				case 7:
					value._UID = uID;
					goto IL_0309;
				case 27:
					num = ((value == null) ? 25 : 30);
					break;
				case 34:
					value._UID = uID;
					goto IL_0163;
				case 15:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_05a7;
				case 48:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0519;
				case 11:
					value.successRemap = remapStatus;
					goto IL_02a5;
				case 44:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0519;
				case 47:
					value._tag = text2;
					goto IL_013f;
				case 50:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0455;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_0519;
				case 39:
					num = ((b <= b2) ? 27 : 4);
					break;
				case 54:
					value._tag = text2;
					goto IL_0217;
				case 20:
					value.successRemap = remapStatus;
					goto IL_05a7;
				case 17:
					value._ID = iD;
					goto IL_0230;
				case 55:
					value = null;
					return;
				case 25:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					remapStatus = (RemapStatus)ExprUtility.Multiply((-1691519837), (0));
					remapStatus2 = (RemapStatus)(0);
					goto IL_0774;
				case 32:
					value.failureRemap = remapStatus2;
					return;
				case 29:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_037d;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0519;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Remapper)), ((b2)), ((b)));
					return;
				case 53:
					num = ((value != null) ? 2 : 12);
					break;
				case 42:
					value._name = text;
					goto IL_037d;
				case 52:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_079c;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0309;
				case 8:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					remapStatus = value.successRemap;
					remapStatus2 = value.failureRemap;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Remapper.RemapStatus>(out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Remapper.RemapStatus>(out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus2)));
					goto IL_03fe;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0519;
				case 16:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_03f2;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					remapStatus = value.successRemap;
					remapStatus2 = value.failureRemap;
					goto IL_0774;
				case 12:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Remapper.RemapStatus, Remapper.RemapStatus>(out *(int*)((UIntPtr)(&iD)), out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus)), out *(Remapper.RemapStatus*)((UIntPtr)(&remapStatus2)));
					goto IL_00f3;
				case 28:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0519;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 55;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 6;
					break;
				case 43:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value.successRemap = remapStatus;
						value.failureRemap = remapStatus2;
						return;
					}
					IL_03fe:
					num = 43;
					break;
					IL_00f3:
					num = 23;
					break;
					IL_03f2:
					num = 14;
					break;
					IL_0163:
					num = 16;
					break;
					IL_02a5:
					num = 8;
					break;
					IL_037d:
					num = 50;
					break;
					IL_0774:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 10);
						break;
					}
					goto IL_0519;
					IL_079c:
					num = 15;
					break;
					IL_013f:
					num = 9;
					break;
					IL_02b1:
					num = 5;
					break;
					IL_0230:
					num = 35;
					break;
					IL_05a7:
					num = 24;
					break;
					IL_0455:
					num = 37;
					break;
					IL_0309:
					num = 29;
					break;
					IL_0519:
					num = 41;
					break;
					IL_0217:
					num = 52;
					break;
				}
			}
		}
	}
}

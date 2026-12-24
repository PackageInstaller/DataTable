namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Override Agent", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set another Agent for the rest of the Tree dynamicaly from this point and on. All nodes under this will be executed with the new agent. You can also use this decorator to revert back to the original graph agent.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Agent", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Setter : BTDecorator, IMemoryPackable<Setter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetterFormatter : MemoryPackFormatter<Setter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Setter value)
			{
				Setter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Setter value)
			{
				Setter.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Setter?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BTDecorator)(this)).decoratedConnection != null)
					{
						goto IL_0059;
					}
					return (Status)5;
				case 0:
					return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				}
				break;
				IL_0059:
				num = 0;
			}
			TraceRt.E0((459379613));
			goto IL_003b;
		}

		static Setter()
		{
			Setter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_63_default;
			__obf_state_63_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Setter>)(new SetterFormatter()));
				goto IL_001e;
			__obf_state_63_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Setter>())
				{
					goto __obf_state_63_3;
				}
				goto IL_001e;
			__obf_state_63_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Setter[]>())
				{
					goto __obf_state_63_1;
				}
				return;
			__obf_state_63_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Setter[]>)(new ArrayFormatter<Setter>()));
					return;
				}
			IL_001e:
				goto __obf_state_63_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Setter? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Setter? value)
		{
			int num = 8;
			byte b = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 21;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 31;
					break;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_03ae;
				case 32:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0367;
				case 35:
					value._UID = uID;
					goto IL_00e3;
				case 23:
					value._ID = iD;
					return;
				case 36:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0367;
				case 28:
					value._tag = text;
					goto IL_03ae;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					_ = 5;
					goto IL_0367;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0367;
				case 40:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 22:
					num = ((b > b2) ? 17 : 3);
					break;
				case 12:
					value = new Setter();
					num = (MemoryPackSerializer.release ? 2 : 29);
					break;
				case 1:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_00c0;
				case 30:
					value._UID = uID;
					goto IL_0260;
				case 42:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04c5;
				case 9:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0367;
				case 18:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0367;
				case 27:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_02c4;
				case 7:
					value._tag = text;
					goto IL_035b;
				case 29:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_00e3;
				case 14:
					value._name = text2;
					goto IL_0673;
				case 34:
					num = ((value == null) ? 25 : 39);
					break;
				case 11:
					value._name = text2;
					goto IL_00c0;
				case 16:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					goto IL_04c5;
				case 24:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					return;
				case 31:
					b2 = (byte)num2;
					num = ((b == b2) ? 34 : 22);
					break;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0367;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0367;
				case 38:
					if (value != null)
					{
						goto IL_02d0;
					}
					goto IL_04b9;
				case 0:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_068b;
				case 2:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0260;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
					}
					goto IL_0367;
				case 5:
					value._ID = iD;
					return;
				case 26:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 41:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_035b;
				case 33:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0673;
				case 4:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0367;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Setter)), ((b2)), ((b)));
					return;
				case 39:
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
					goto IL_02d0;
				case 20:
					value._grouptag = grouptag;
					goto IL_02c4;
				case 21:
					value = null;
					return;
				case 6:
					value._grouptag = grouptag;
					goto IL_068b;
				case 25:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_04b9;
				case 3:
					{
						num = ((value == null) ? 42 : 16);
						break;
					}
					IL_0260:
					num = 1;
					break;
					IL_00c0:
					num = 0;
					break;
					IL_068b:
					num = 41;
					break;
					IL_02d0:
					num = 24;
					break;
					IL_04b9:
					num = 12;
					break;
					IL_00e3:
					num = 33;
					break;
					IL_03ae:
					num = 40;
					break;
					IL_0673:
					num = 27;
					break;
					IL_0367:
					num = 38;
					break;
					IL_035b:
					num = 26;
					break;
					IL_02c4:
					num = 13;
					break;
					IL_04c5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 37);
						break;
					}
					goto IL_0367;
				}
			}
		}
	}
}

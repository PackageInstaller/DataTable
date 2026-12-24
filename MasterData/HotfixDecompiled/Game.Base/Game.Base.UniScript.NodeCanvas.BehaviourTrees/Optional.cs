namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Optional", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes the decorated child as normal and returns an Optional status, thus making it optional to the parent node in regards to what status is returned.\nThis has the same effect as disabling the node, but instead it executes normaly.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("UpwardsArrow", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Optional : BTDecorator, IMemoryPackable<Optional>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OptionalFormatter : MemoryPackFormatter<Optional>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Optional value)
			{
				Optional.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Optional value)
			{
				Optional.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Optional?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0096;
			IL_0096:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)(1))) != 0);
					goto IL_007e;
				case 2:
					if (((BTDecorator)(this)).decoratedConnection != null)
					{
						num = 3;
						continue;
					}
					return (Status)5;
				case 3:
					if (((Node)(this)).status == (Status)3)
					{
						num = 4;
						continue;
					}
					goto IL_007e;
				case 0:
					{
						((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
						if (((Node)(this)).status != (Status)2)
						{
							return (Status)5;
						}
						return (Status)2;
					}
					IL_007e:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((496576290));
			goto IL_0096;
		}

		static Optional()
		{
			Optional.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_60_default;
			__obf_state_60_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Optional>)(new OptionalFormatter()));
				goto IL_0047;
			__obf_state_60_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Optional[]>)(new ArrayFormatter<Optional>()));
				return;
			__obf_state_60_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Optional>())
				{
					goto __obf_state_60_2;
				}
				goto IL_0047;
			__obf_state_60_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Optional[]>())
					{
						goto __obf_state_60_0;
					}
					return;
				}
			IL_0047:
				goto __obf_state_60_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Optional? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Optional? value)
		{
			int num = 30;
			byte b = default;
			int iD = default;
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
				case 17:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03d2;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					goto IL_02fe;
				case 38:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_05c0;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Optional)), ((b2)), ((b)));
					return;
				case 13:
					value._ID = iD;
					return;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_05c0;
				case 42:
					num = ((b > b2) ? 2 : 36);
					break;
				case 14:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_05c0;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					goto IL_02fe;
				case 27:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0309;
				case 20:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_05c0;
				case 23:
					num = ((value == null) ? 10 : 37);
					break;
				case 11:
					value._name = text;
					goto IL_0547;
				case 1:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0547;
				case 39:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_015e;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_05c0;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_026d;
				case 43:
					value._tag = text2;
					goto IL_026d;
				case 5:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_02ba;
				case 8:
					if (value == null)
					{
						goto IL_03ba;
					}
					goto IL_0612;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 6;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 21;
					break;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0261;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					return;
				case 12:
					value = new Optional();
					num = (MemoryPackSerializer.release ? 5 : 3);
					break;
				case 9:
					value._UID = uID;
					goto IL_0261;
				case 10:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_03ba;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					_ = 5;
					goto IL_05c0;
				case 36:
					num = ((value == null) ? 7 : 26);
					break;
				case 41:
					value._UID = uID;
					goto IL_02ba;
				case 21:
					b2 = (byte)num2;
					num = ((b != b2) ? 42 : 23);
					break;
				case 0:
					value._tag = text2;
					goto IL_03d2;
				case 4:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 22:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_05c0;
				case 40:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 6:
					value = null;
					return;
				case 29:
					value._grouptag = grouptag;
					goto IL_0309;
				case 28:
					value._ID = iD;
					return;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_05c0;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_05c0;
				case 32:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0716;
				case 35:
					value._grouptag = grouptag;
					goto IL_0716;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
					}
					goto IL_05c0;
				case 25:
					value._name = text;
					goto IL_015e;
				case 37:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						goto IL_0612;
					}
					IL_0716:
					num = 17;
					break;
					IL_015e:
					num = 32;
					break;
					IL_0547:
					num = 27;
					break;
					IL_0261:
					num = 1;
					break;
					IL_03d2:
					num = 40;
					break;
					IL_0309:
					num = 16;
					break;
					IL_0612:
					num = 34;
					break;
					IL_03ba:
					num = 12;
					break;
					IL_02ba:
					num = 39;
					break;
					IL_02fe:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 31);
						break;
					}
					goto IL_05c0;
					IL_026d:
					num = 4;
					break;
					IL_05c0:
					num = 8;
					break;
				}
			}
		}
	}
}

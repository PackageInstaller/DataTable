namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Interupts decorated child node and returns Failure if the child node is still Running after the timeout period.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Timeout", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Timeout : BTDecorator, IMemoryPackable<Timeout>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TimeoutFormatter : MemoryPackFormatter<Timeout>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Timeout value)
			{
				Timeout.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Timeout value)
			{
				Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("timeout")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> timeout = (BBParameter<FP>)((FP)(1));

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00bc;
			IL_00bc:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					if (((Node)(this)).status == (Status)2)
					{
						num = 4;
						continue;
					}
					goto IL_00ee;
				case 3:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (Status)ExprUtility.Multiply((-1691519837), (0));
				case 4:
					if ((((Node)(this)).elapsedTime) >= (((BBParameter<FP>)(timeout)).value))
					{
						num = 3;
						continue;
					}
					goto IL_00ee;
				case 1:
					if (((BTDecorator)(this)).decoratedConnection == null)
					{
						return (Status)5;
					}
					num = 2;
					continue;
				case 5:
					{
						return ((Node)(this)).status;
					}
					IL_00ee:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((276286581));
			goto IL_00bc;
		}

		static Timeout()
		{
			Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_64_default;
			__obf_state_64_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout>())
				{
					goto __obf_state_64_1;
				}
				goto IL_0034;
			__obf_state_64_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout>)(new TimeoutFormatter()));
				goto IL_0034;
			__obf_state_64_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout[]>)(new ArrayFormatter<Timeout>()));
				return;
			__obf_state_64_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Timeout[]>())
					{
						goto __obf_state_64_3;
					}
					return;
				}
			IL_0034:
				goto __obf_state_64_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Timeout? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WritePackable(in value.timeout);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Timeout? value)
		{
			int num = 41;
			byte b = default;
			int iD = default;
			string text2 = default;
			BBParameter<FP> bBParameter = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03d5;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_068d;
				case 32:
					value._tag = text2;
					goto IL_052c;
				case 2:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					bBParameter = value.timeout;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					goto IL_061a;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_068d;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_06e4;
				case 28:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_05c1;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					_ = 6;
					goto IL_068d;
				case 36:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_02d9;
				case 29:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_052c;
				case 46:
					value._grouptag = grouptag;
					goto IL_02d9;
				case 43:
					value.timeout = bBParameter;
					return;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_068d;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_068d;
				case 45:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_068d;
				case 47:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0722;
				case 5:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_068d;
				case 33:
					value._tag = text2;
					goto IL_073a;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_068d;
				case 11:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_0108;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 4;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 0;
					break;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Timeout)), ((b2)), ((b)));
					return;
				case 17:
					value._name = text;
					goto IL_03d5;
				case 9:
					value.timeout = bBParameter;
					return;
				case 3:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_068d;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_05d9;
				case 48:
					if (value == null)
					{
						goto IL_0108;
					}
					goto IL_061a;
				case 0:
					b2 = (byte)num2;
					num = ((b == b2) ? 44 : 15);
					break;
				case 15:
					num = ((b <= b2) ? 25 : 13);
					break;
				case 14:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_068d;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.timeout = bBParameter;
					return;
				case 30:
					value._ID = iD;
					goto IL_0746;
				case 25:
					num = ((value != null) ? 19 : 24);
					break;
				case 20:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 6:
					value._grouptag = grouptag;
					goto IL_0722;
				case 1:
					value._ID = iD;
					goto IL_0514;
				case 12:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0746;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 6)
					{
					}
					goto IL_068d;
				case 7:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0514;
				case 8:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_073a;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_068d;
				case 35:
					value._UID = uID;
					goto IL_05d9;
				case 44:
					num = ((value == null) ? 11 : 16);
					break;
				case 27:
					value._name = text;
					goto IL_05c1;
				case 4:
					value = null;
					return;
				case 24:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					bBParameter = null;
					goto IL_022a;
				case 19:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					bBParameter = value.timeout;
					goto IL_022a;
				case 42:
					value._UID = uID;
					goto IL_06e4;
				case 21:
					{
						value = new Timeout();
						num = ((!MemoryPackSerializer.release) ? 26 : 31);
						break;
					}
					IL_073a:
					num = 12;
					break;
					IL_022a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 22);
						break;
					}
					goto IL_068d;
					IL_068d:
					num = 48;
					break;
					IL_0722:
					num = 29;
					break;
					IL_061a:
					num = 38;
					break;
					IL_0514:
					num = 2;
					break;
					IL_0746:
					num = 20;
					break;
					IL_052c:
					num = 7;
					break;
					IL_02d9:
					num = 8;
					break;
					IL_05d9:
					num = 28;
					break;
					IL_05c1:
					num = 47;
					break;
					IL_03d5:
					num = 36;
					break;
					IL_06e4:
					num = 49;
					break;
					IL_0108:
					num = 21;
					break;
				}
			}
		}
	}
}

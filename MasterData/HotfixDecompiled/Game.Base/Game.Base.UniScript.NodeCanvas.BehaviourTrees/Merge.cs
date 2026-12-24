namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Merge", -1)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Merge can accept multiple input connections and thus possible to re-use leaf nodes from multiple parents. Please note that this is experimental and can result in unexpected behaviour.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[MemoryPackable(GenerateType.Object)]
	public class Merge : BTDecorator, IMemoryPackable<Merge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MergeFormatter : MemoryPackFormatter<Merge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Merge value)
			{
				Merge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Merge value)
			{
				Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int maxInConnections => -1;

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)(1))) != 0);
					goto IL_0098;
				case 0:
					if (((Node)(this)).status != (Status)2)
					{
						num = 1;
						continue;
					}
					goto IL_0098;
				case 2:
					{
						return ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					}
					IL_0098:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-830802443), (-1876047846))));
			goto IL_0020;
		}

		static Merge()
		{
			Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_58_default;
			__obf_state_58_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge>)(new MergeFormatter()));
				goto IL_003f;
			__obf_state_58_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge[]>())
				{
					goto __obf_state_58_0;
				}
				return;
			__obf_state_58_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge[]>)(new ArrayFormatter<Merge>()));
				return;
			__obf_state_58_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Merge>())
					{
						goto __obf_state_58_2;
					}
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_58_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Merge? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Merge? value)
		{
			int num = 23;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 7);
					break;
				case 22:
					num = ((value != null) ? 42 : 27);
					break;
				case 25:
					value._name = text;
					goto IL_0202;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0428;
				case 38:
					value = null;
					return;
				case 18:
					value._ID = iD;
					return;
				case 28:
					value._tag = text2;
					goto IL_04d7;
				case 41:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_047c;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Merge)), ((b2)), ((b)));
					return;
				case 5:
					value._grouptag = grouptag;
					goto IL_047c;
				case 29:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					return;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_04d7;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 10;
					}
					else
					{
						num = 38;
					}
					break;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_02b8;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0619;
				case 32:
					value._tag = text2;
					goto IL_0428;
				case 30:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 2:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0619;
				case 40:
					value._UID = uID;
					goto IL_02b8;
				case 36:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0315;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
					}
					goto IL_0619;
				case 11:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0619;
				case 17:
					value._UID = uID;
					goto IL_0114;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					goto IL_02c4;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					_ = 5;
					goto IL_0619;
				case 4:
					value._name = text;
					goto IL_01a7;
				case 9:
					value._grouptag = grouptag;
					goto IL_0315;
				case 31:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0114;
				case 33:
					num = ((value == null) ? 19 : 24);
					break;
				case 0:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0202;
				case 1:
					value._ID = iD;
					return;
				case 39:
					value = new Merge();
					num = ((!MemoryPackSerializer.release) ? 31 : 26);
					break;
				case 15:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0619;
				case 8:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 34:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01a7;
				case 7:
					num = ((b > b2) ? 35 : 33);
					break;
				case 6:
					if (value != null)
					{
						goto IL_01e9;
					}
					goto IL_03c7;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					goto IL_02c4;
				case 27:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_03c7;
				case 42:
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
					goto IL_01e9;
				case 14:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0619;
				case 12:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_0619;
				case 13:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0619;
				case 20:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 11;
							break;
						}
						goto IL_0619;
					}
					IL_04d7:
					num = 8;
					break;
					IL_0619:
					num = 6;
					break;
					IL_01e9:
					num = 29;
					break;
					IL_03c7:
					num = 39;
					break;
					IL_02b8:
					num = 0;
					break;
					IL_0428:
					num = 30;
					break;
					IL_0202:
					num = 36;
					break;
					IL_01a7:
					num = 41;
					break;
					IL_02c4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 2);
						break;
					}
					goto IL_0619;
					IL_0114:
					num = 34;
					break;
					IL_0315:
					num = 43;
					break;
					IL_047c:
					num = 16;
					break;
				}
			}
		}
	}
}

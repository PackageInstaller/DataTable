namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("舞台演员", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame/Stage")]
	[Color("2b5d34", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StageActorNode : TriggerNode, IResCollector, IMemoryPackable<StageActorNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StageActorNodeFormatter : MemoryPackFormatter<StageActorNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageActorNode value)
			{
				StageActorNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StageActorNode value)
			{
				StageActorNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("演员Key", 0)]
		[fsSerializeAs("actorKey")]
		[MemoryPackOrder(0)]
		public string actorKey = string.Empty;

		[NonSerialized]
		public FlowInput reloadInput;

		[NonSerialized]
		public FlowOutput reloadedOutput;

		public override bool blockOnPrepare => (byte)(1) != 0;

		public void GatherResources(List<string> lstRes)
		{
		}

		static StageActorNode()
		{
			StageActorNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1004_default;
			__obf_state_1004_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StageActorNode>())
				{
					goto __obf_state_1004_4;
				}
				goto IL_003c;
			__obf_state_1004_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1004_0;
				}
				return;
			__obf_state_1004_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1004_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageActorNode>)(new StageActorNodeFormatter()));
				goto IL_003c;
			__obf_state_1004_2:
				if (!MemoryPackFormatterProvider.IsRegistered<StageActorNode[]>())
				{
					goto __obf_state_1004_1;
				}
				goto IL_005a;
			__obf_state_1004_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageActorNode[]>)(new ArrayFormatter<StageActorNode>()));
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_1004_3;
			IL_003c:
				goto __obf_state_1004_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageActorNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.actorKey);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StageActorNode? value)
		{
			int num = 47;
			int num2 = default;
			byte b2 = default;
			byte b = default;
			string text2 = default;
			string text3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string text = default;
			string uID = default;
			string grouptag = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					value.nodeIndex = num2;
					return;
				case 29:
					value.actorKey = text;
					goto IL_01ef;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StageActorNode)), ((b2)), ((b)));
					return;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0732;
				case 23:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_05be;
				case 42:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0732;
				case 17:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01ef;
				case 4:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.actorKey;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0a34;
				case 53:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0661;
				case 60:
					if (value == null)
					{
						goto IL_0696;
					}
					goto IL_0a34;
				case 57:
					num = ((value != null) ? 19 : 43);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0732;
				case 10:
					value._grouptag = grouptag;
					goto IL_042e;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_0732;
				case 0:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_055d;
				case 25:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07b2;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_0732;
				case 43:
					uID = null;
					text2 = null;
					grouptag = null;
					text3 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text = null;
					num2 = 0;
					goto IL_07ca;
				case 18:
					value._tag = text3;
					goto IL_089f;
				case 9:
					value._UID = uID;
					goto IL_0318;
				case 59:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 14;
						break;
					}
					goto IL_0732;
				case 50:
					value._grouptag = grouptag;
					goto IL_0987;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0732;
				case 36:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0318;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_0732;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_07b2;
				case 27:
					value._name = text2;
					goto IL_055d;
				case 61:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_089f;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0732;
				case 11:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.actorKey = text;
					value.nodeIndex = num2;
					return;
				case 38:
					value.nodeIndex = num2;
					return;
				case 46:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_09af;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_09a3;
				case 26:
					value._name = text2;
					goto IL_09af;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_0732;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 33;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 45;
					break;
				case 20:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 6:
					value.actorKey = text;
					goto IL_05b2;
				case 7:
					value = new StageActorNode();
					num = ((!MemoryPackSerializer.release) ? 3 : 36);
					break;
				case 48:
					num = ((value == null) ? 21 : 4);
					break;
				case 24:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0195;
				case 32:
					value._UID = uID;
					goto IL_0810;
				case 15:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05b2;
				case 44:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_0732;
				case 45:
					b2 = (byte)num3;
					num = ((b == b2) ? 48 : 55);
					break;
				case 55:
					num = ((b > b2) ? 52 : 57);
					break;
				case 33:
					value = null;
					return;
				case 41:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0987;
				case 51:
					value._ID = iD;
					goto IL_05be;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0732;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0732;
				case 37:
					value._tag = text3;
					goto IL_0661;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0696;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0732;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_0732;
				case 30:
					value._ID = iD;
					goto IL_0195;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_0732;
				case 12:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 34:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_09a3;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.actorKey;
					num2 = value.nodeIndex;
					goto IL_07ca;
				case 3:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0810;
				case 54:
					{
						if (3 <= b)
						{
							num = 10;
							break;
						}
						goto IL_042e;
					}
					IL_0a34:
					num = 11;
					break;
					IL_0318:
					num = 46;
					break;
					IL_089f:
					num = 23;
					break;
					IL_07ca:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 40);
						break;
					}
					goto IL_0732;
					IL_07b2:
					num = 17;
					break;
					IL_0810:
					num = 0;
					break;
					IL_0195:
					num = 34;
					break;
					IL_01ef:
					num = 12;
					break;
					IL_055d:
					num = 41;
					break;
					IL_05b2:
					num = 20;
					break;
					IL_042e:
					num = 61;
					break;
					IL_05be:
					num = 25;
					break;
					IL_09a3:
					num = 15;
					break;
					IL_0696:
					num = 7;
					break;
					IL_09af:
					num = 54;
					break;
					IL_0732:
					num = 60;
					break;
					IL_0661:
					num = 24;
					break;
					IL_0987:
					num = 53;
					break;
				}
			}
		}
	}
}

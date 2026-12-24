namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Time")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Wait Until condition value becomes true", "")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitUntil : AsyncNode, IMemoryPackable<WaitUntil>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitUntilFormatter : MemoryPackFormatter<WaitUntil>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitUntil value)
			{
				WaitUntil.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitUntil value)
			{
				Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public ValueInput<bool> condition;

		static WaitUntil()
		{
			Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_174_default;
			__obf_state_174_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil>)(new WaitUntilFormatter()));
				goto IL_0047;
			__obf_state_174_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil>())
				{
					goto __obf_state_174_4;
				}
				goto IL_0047;
			__obf_state_174_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_174_5;
				}
				return;
			__obf_state_174_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil[]>)(new ArrayFormatter<WaitUntil>()));
				goto IL_0057;
			__obf_state_174_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil[]>())
				{
					goto __obf_state_174_2;
				}
				goto IL_0057;
			__obf_state_174_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0047:
				goto __obf_state_174_3;
			IL_0057:
				goto __obf_state_174_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitUntil? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitUntil? value)
		{
			int num = 46;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					value._UID = uID;
					goto IL_092b;
				case 54:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_01a7;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_050b;
				case 43:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_092b;
				case 8:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_050b;
				case 50:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_066f;
				case 33:
					value._ID = iD;
					goto IL_066f;
				case 40:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_02ee;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_050b;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0785;
				case 18:
					value._UID = uID;
					goto IL_01a7;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_050b;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_050b;
				case 16:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_050b;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0579;
				case 53:
					value._name = text;
					goto IL_0913;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_050b;
				case 20:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 21:
					value._tag = text2;
					goto IL_02ee;
				case 31:
					value._name = text;
					goto IL_03dd;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 36;
					}
					else
					{
						num = 0;
					}
					break;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_050b;
				case 1:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 32:
					value._grouptag = grouptag;
					goto IL_049b;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_050b;
				case 3:
					value._ID = iD;
					goto IL_033c;
				case 49:
					num = ((value != null) ? 37 : 22);
					break;
				case 36:
					b2 = (byte)num3;
					num = ((b == b2) ? 52 : 34);
					break;
				case 19:
					value._grouptag = grouptag;
					goto IL_03ae;
				case 29:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_049b;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0477;
				case 25:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0785;
				case 2:
					value._tag = text2;
					goto IL_02a8;
				case 4:
					value.nodeIndex = num2;
					return;
				case 17:
					value = new WaitUntil();
					num = (MemoryPackSerializer.release ? 43 : 54);
					break;
				case 22:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0477;
				case 24:
					if (value == null)
					{
						goto IL_0525;
					}
					goto IL_05c2;
				case 6:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_050b;
				case 34:
					num = ((b > b2) ? 7 : 49);
					break;
				case 48:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_03ae;
				case 47:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0525;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(WaitUntil)), ((b2)), ((b)));
					return;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_050b;
				case 11:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 35;
						break;
					}
					goto IL_050b;
				case 35:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_050b;
				case 12:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03dd;
				case 13:
					value.nodeIndex = num2;
					return;
				case 45:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_033c;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05c2;
				case 14:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02a8;
				case 52:
					num = ((value == null) ? 5 : 15);
					break;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_050b;
				case 51:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0913;
				case 30:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0579;
				case 0:
					{
						value = null;
						return;
					}
					IL_092b:
					num = 51;
					break;
					IL_066f:
					num = 30;
					break;
					IL_03dd:
					num = 29;
					break;
					IL_0913:
					num = 48;
					break;
					IL_0579:
					num = 1;
					break;
					IL_05c2:
					num = 20;
					break;
					IL_0525:
					num = 17;
					break;
					IL_01a7:
					num = 12;
					break;
					IL_02a8:
					num = 50;
					break;
					IL_0477:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 39 : 11);
						break;
					}
					goto IL_050b;
					IL_03ae:
					num = 40;
					break;
					IL_0785:
					num = 47;
					break;
					IL_033c:
					num = 25;
					break;
					IL_050b:
					num = 24;
					break;
					IL_049b:
					num = 14;
					break;
					IL_02ee:
					num = 45;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Name("Switch Bonus Scene ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Bonus Scene ID", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchBonusSceneId : FlowControlNode, IMemoryPackable<SwitchBonusSceneId>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchBonusSceneIdFormatter : MemoryPackFormatter<SwitchBonusSceneId>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchBonusSceneId value)
			{
				SwitchBonusSceneId.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchBonusSceneId value)
			{
				SwitchBonusSceneId.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<int> comparisonOutputs = new List<int>();

		static SwitchBonusSceneId()
		{
			SwitchBonusSceneId.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2191_default;
			__obf_state_2191_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2191_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchBonusSceneId>())
				{
					goto __obf_state_2191_3;
				}
				goto IL_00b4;
			__obf_state_2191_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2191_7;
				}
				goto IL_007f;
			__obf_state_2191_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_007f;
			__obf_state_2191_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2191_4;
				}
				return;
			__obf_state_2191_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchBonusSceneId[]>)(new ArrayFormatter<SwitchBonusSceneId>()));
				goto IL_00d0;
			__obf_state_2191_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchBonusSceneId>)(new SwitchBonusSceneIdFormatter()));
				goto IL_00b4;
			__obf_state_2191_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchBonusSceneId[]>())
					{
						goto __obf_state_2191_1;
					}
					goto IL_00d0;
				}
			IL_00d0:
				goto __obf_state_2191_0;
			IL_00b4:
				goto __obf_state_2191_2;
			IL_007f:
				goto __obf_state_2191_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchBonusSceneId? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.comparisonOutputs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchBonusSceneId? value)
		{
			int num = 2;
			byte b = default;
			List<int> list = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string text = default;
			string grouptag = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_013f;
				case 21:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0172;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 28;
						break;
					}
					goto IL_023a;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_023a;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_023a;
				case 18:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_017e;
				case 13:
					num = ((b > b2) ? 60 : 32);
					break;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_023a;
				case 61:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08b1;
				case 16:
					if (8 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_010b;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 46;
						break;
					}
					goto IL_023a;
				case 31:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 41:
					value._tag = text2;
					goto IL_017e;
				case 56:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_04d0;
				case 52:
					value = new SwitchBonusSceneId();
					num = (MemoryPackSerializer.release ? 36 : 49);
					break;
				case 45:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_0510;
				case 20:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0820;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_023a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 17;
						break;
					}
					goto IL_023a;
				case 38:
					b2 = (byte)num3;
					num = ((b == b2) ? 19 : 13);
					break;
				case 0:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 38;
					}
					else
					{
						num = 44;
					}
					break;
				case 54:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_010b;
				case 8:
					value._UID = uID;
					goto IL_071e;
				case 32:
					num = ((value != null) ? 37 : 45);
					break;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_023a;
				case 58:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_023a;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				case 6:
					value._grouptag = grouptag;
					goto IL_0172;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_023a;
				case 55:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_086c;
				case 42:
					value._UID = uID;
					goto IL_06c0;
				case 44:
					value = null;
					return;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_023a;
				case 22:
					value._ID = iD;
					goto IL_088f;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_023a;
				case 40:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_088f;
				case 12:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_015c;
				case 14:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0a23;
				case 11:
					value._ID = iD;
					goto IL_0820;
				case 51:
					if (value == null)
					{
						goto IL_062c;
					}
					goto IL_08b1;
				case 25:
					value.comparisonOutputs = list;
					goto IL_086c;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_023a;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_062c;
				case 60:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchBonusSceneId)), ((b2)), ((b)));
					return;
				case 26:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0a3e;
				case 1:
					value.nodeIndex = num2;
					return;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0a23;
				case 3:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					goto IL_022e;
				case 48:
					value._name = text;
					goto IL_04d0;
				case 19:
					num = ((value != null) ? 61 : 34);
					break;
				case 57:
					value._tag = text2;
					goto IL_013f;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_0510;
				case 29:
					value.comparisonOutputs = list;
					goto IL_022e;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_023a;
				case 49:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_071e;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_023a;
				case 23:
					value._grouptag = grouptag;
					goto IL_0a3e;
				case 36:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_06c0;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_023a;
				case 53:
					{
						value._name = text;
						goto IL_015c;
					}
					IL_0820:
					num = 54;
					break;
					IL_0510:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 58);
						break;
					}
					goto IL_023a;
					IL_022e:
					num = 31;
					break;
					IL_0a3e:
					num = 24;
					break;
					IL_023a:
					num = 51;
					break;
					IL_062c:
					num = 52;
					break;
					IL_0a23:
					num = 55;
					break;
					IL_015c:
					num = 26;
					break;
					IL_017e:
					num = 40;
					break;
					IL_088f:
					num = 14;
					break;
					IL_06c0:
					num = 56;
					break;
					IL_086c:
					num = 16;
					break;
					IL_04d0:
					num = 21;
					break;
					IL_013f:
					num = 20;
					break;
					IL_071e:
					num = 12;
					break;
					IL_0172:
					num = 18;
					break;
					IL_010b:
					num = 3;
					break;
					IL_08b1:
					num = 5;
					break;
				}
			}
		}
	}
}

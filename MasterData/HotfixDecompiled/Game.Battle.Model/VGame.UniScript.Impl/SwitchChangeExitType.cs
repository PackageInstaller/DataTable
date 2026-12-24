namespace VGame.UniScript.Impl
{
	[Name("Switch Change Exit Type", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Change Exit Type", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchChangeExitType : FlowControlNode, IMemoryPackable<SwitchChangeExitType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchChangeExitTypeFormatter : MemoryPackFormatter<SwitchChangeExitType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchChangeExitType value)
			{
				SwitchChangeExitType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchChangeExitType value)
			{
				SwitchChangeExitType.Deserialize(ref reader, ref value);
			}
		}

		public List<FlowOutput> outputs = new List<FlowOutput>();

		static SwitchChangeExitType()
		{
			SwitchChangeExitType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2193_default;
			__obf_state_2193_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchChangeExitType>)(new SwitchChangeExitTypeFormatter()));
				goto IL_0048;
			__obf_state_2193_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2193_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchChangeExitType>())
				{
					goto __obf_state_2193_4;
				}
				goto IL_0048;
			__obf_state_2193_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2193_0;
				}
				return;
			__obf_state_2193_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchChangeExitType[]>)(new ArrayFormatter<SwitchChangeExitType>()));
				goto IL_0098;
			__obf_state_2193_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchChangeExitType[]>())
					{
						goto __obf_state_2193_2;
					}
					goto IL_0098;
				}
			IL_0098:
				goto __obf_state_2193_3;
			IL_0048:
				goto __obf_state_2193_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchChangeExitType? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchChangeExitType? value)
		{
			int num = 22;
			int iD = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					value._grouptag = grouptag;
					goto IL_0746;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0365;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_0365;
				case 2:
					b2 = (byte)num3;
					num = ((b != b2) ? 41 : 27);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0365;
				case 43:
					value._UID = uID;
					goto IL_03f1;
				case 26:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_076e;
				case 20:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0266;
				case 47:
					value._tag = text;
					goto IL_092a;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						break;
					}
					goto IL_0365;
				case 52:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_017e;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchChangeExitType)), ((b2)), ((b)));
					return;
				case 0:
					num = ((value == null) ? 18 : 20);
					break;
				case 11:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_040b;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0365;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_0365;
				case 17:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_03f1;
				case 1:
					value.nodeIndex = num2;
					return;
				case 46:
					value.nodeIndex = num2;
					return;
				case 29:
					value = null;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0365;
				case 41:
					num = ((b > b2) ? 8 : 0);
					break;
				case 25:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0746;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0365;
				case 51:
					value._UID = uID;
					goto IL_05f9;
				case 6:
					value._name = text2;
					goto IL_017e;
				case 7:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 10:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_05f9;
				case 38:
					value._grouptag = grouptag;
					goto IL_0901;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0365;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0518;
				case 18:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0266;
				case 35:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_076e;
				case 12:
					value._ID = iD;
					goto IL_0688;
				case 19:
					if (value != null)
					{
						goto IL_0438;
					}
					goto IL_0518;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0365;
				case 32:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0936;
				case 54:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0901;
				case 55:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0688;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 29;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 2;
					break;
				case 50:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0304;
				case 23:
					value._tag = text;
					goto IL_0304;
				case 34:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 13:
					value._name = text2;
					goto IL_0936;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0365;
				case 27:
					num = ((value != null) ? 16 : 40);
					break;
				case 14:
					value._ID = iD;
					goto IL_04c1;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0365;
				case 16:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0438;
				case 42:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_092a;
				case 33:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_04c1;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_0365;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_040b;
				case 5:
					value = new SwitchChangeExitType();
					num = (MemoryPackSerializer.release ? 10 : 17);
					break;
				case 30:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 28;
							break;
						}
						goto IL_0365;
					}
					IL_076e:
					num = 34;
					break;
					IL_04c1:
					num = 35;
					break;
					IL_03f1:
					num = 52;
					break;
					IL_040b:
					num = 7;
					break;
					IL_0304:
					num = 55;
					break;
					IL_0746:
					num = 42;
					break;
					IL_017e:
					num = 25;
					break;
					IL_0936:
					num = 54;
					break;
					IL_0365:
					num = 19;
					break;
					IL_0438:
					num = 26;
					break;
					IL_0688:
					num = 11;
					break;
					IL_0518:
					num = 5;
					break;
					IL_092a:
					num = 33;
					break;
					IL_0901:
					num = 50;
					break;
					IL_0266:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 49);
						break;
					}
					goto IL_0365;
					IL_05f9:
					num = 32;
					break;
				}
			}
		}
	}
}

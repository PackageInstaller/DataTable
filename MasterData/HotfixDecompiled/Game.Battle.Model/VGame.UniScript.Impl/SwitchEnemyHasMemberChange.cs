namespace VGame.UniScript.Impl
{
	[Name("Enemy Has Member Change", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Enemy Has Member Change", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchEnemyHasMemberChange : FlowControlNode, IMemoryPackable<SwitchEnemyHasMemberChange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchEnemyHasMemberChangeFormatter : MemoryPackFormatter<SwitchEnemyHasMemberChange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchEnemyHasMemberChange value)
			{
				SwitchEnemyHasMemberChange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchEnemyHasMemberChange value)
			{
				SwitchEnemyHasMemberChange.Deserialize(ref reader, ref value);
			}
		}

		static SwitchEnemyHasMemberChange()
		{
			SwitchEnemyHasMemberChange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2196_default;
			__obf_state_2196_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchEnemyHasMemberChange[]>)(new ArrayFormatter<SwitchEnemyHasMemberChange>()));
				goto IL_009b;
			__obf_state_2196_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchEnemyHasMemberChange>())
				{
					goto __obf_state_2196_1;
				}
				goto IL_003f;
			__obf_state_2196_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchEnemyHasMemberChange>)(new SwitchEnemyHasMemberChangeFormatter()));
				goto IL_003f;
			__obf_state_2196_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2196_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2196_0;
				}
				return;
			__obf_state_2196_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchEnemyHasMemberChange[]>())
					{
						goto __obf_state_2196_4;
					}
					goto IL_009b;
				}
			IL_003f:
				goto __obf_state_2196_2;
			IL_009b:
				goto __obf_state_2196_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchEnemyHasMemberChange? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchEnemyHasMemberChange? value)
		{
			int num = 48;
			byte b = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 29;
					}
					else
					{
						num = 34;
					}
					break;
				case 23:
					value._ID = iD;
					goto IL_08dc;
				case 47:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0379;
				case 9:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 24:
					value._tag = text;
					goto IL_0710;
				case 29:
					b2 = (byte)num2;
					num = ((b != b2) ? 43 : 41);
					break;
				case 31:
					value.nodeIndex = num3;
					return;
				case 43:
					num = ((b <= b2) ? 35 : 52);
					break;
				case 8:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06cf;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0710;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_02f3;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_06cf;
				case 40:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0592;
				case 7:
					value._name = text2;
					goto IL_0553;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_02f3;
				case 25:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_036d;
				case 35:
					num = ((value == null) ? 40 : 33);
					break;
				case 5:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_017b;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_02f3;
				case 53:
					value._name = text2;
					goto IL_041c;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_02f3;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_036d;
				case 20:
					value._tag = text;
					goto IL_0379;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_087c;
				case 41:
					num = ((value != null) ? 10 : 49);
					break;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_07fb;
				case 22:
					value = new SwitchEnemyHasMemberChange();
					num = (MemoryPackSerializer.release ? 30 : 4);
					break;
				case 21:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08dc;
				case 33:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0592;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_02f3;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_02f3;
				case 37:
					value._ID = iD;
					goto IL_01fa;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_02f3;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_02f3;
				case 0:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_01fa;
				case 10:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_02da;
				case 17:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_02f3;
				case 14:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0553;
				case 13:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01d1;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_02f3;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchEnemyHasMemberChange)), ((b2)), ((b)));
					return;
				case 12:
					if (value != null)
					{
						goto IL_02da;
					}
					goto IL_07fb;
				case 27:
					value._grouptag = grouptag;
					goto IL_017b;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_02f3;
				case 36:
					value._grouptag = grouptag;
					goto IL_01d1;
				case 6:
					value._UID = uID;
					goto IL_07ef;
				case 45:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_041c;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_07ef;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_02f3;
				case 55:
					value.nodeIndex = num3;
					return;
				case 34:
					value = null;
					return;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_02f3;
				case 38:
					value._UID = uID;
					goto IL_087c;
				case 26:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 44;
							break;
						}
						goto IL_02f3;
					}
					IL_036d:
					num = 9;
					break;
					IL_07ef:
					num = 14;
					break;
					IL_0553:
					num = 13;
					break;
					IL_01d1:
					num = 54;
					break;
					IL_0592:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 3);
						break;
					}
					goto IL_02f3;
					IL_08dc:
					num = 8;
					break;
					IL_02da:
					num = 17;
					break;
					IL_0710:
					num = 21;
					break;
					IL_01fa:
					num = 25;
					break;
					IL_02f3:
					num = 12;
					break;
					IL_07fb:
					num = 22;
					break;
					IL_087c:
					num = 45;
					break;
					IL_06cf:
					num = 15;
					break;
					IL_041c:
					num = 5;
					break;
					IL_017b:
					num = 47;
					break;
					IL_0379:
					num = 0;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Name("清空连携值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把clearTarget的连携值(Mana)清零；不传则默认清空Owner。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ClearMana : AGlobalScriptBase, IMemoryPackable<GS_ClearMana>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ClearManaFormatter : MemoryPackFormatter<GS_ClearMana>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ClearMana value)
			{
				GS_ClearMana.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ClearMana value)
			{
				GS_ClearMana.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> clearTarget;

		[NonSerialized]
		public FlowOutput output;

		static GS_ClearMana()
		{
			GS_ClearMana.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2085_default;
			__obf_state_2085_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2085_0;
				}
				return;
			__obf_state_2085_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ClearMana>)(new GS_ClearManaFormatter()));
				goto IL_002e;
			__obf_state_2085_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2085_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ClearMana[]>())
				{
					goto __obf_state_2085_1;
				}
				goto IL_0026;
			__obf_state_2085_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ClearMana[]>)(new ArrayFormatter<GS_ClearMana>()));
				goto IL_0026;
			__obf_state_2085_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_ClearMana>())
					{
						goto __obf_state_2085_5;
					}
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_2085_2;
			IL_0026:
				goto __obf_state_2085_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ClearMana? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ClearMana? value)
		{
			int num = 14;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01fe;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_0546;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0546;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0546;
				case 2:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_07cf;
				case 44:
					value._UID = uID;
					goto IL_06d2;
				case 50:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ClearMana)), ((b2)), ((b)));
					return;
				case 4:
					num = ((value != null) ? 43 : 41);
					break;
				case 38:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0918;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0546;
				case 21:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0670;
				case 36:
					value._grouptag = grouptag;
					goto IL_01fe;
				case 37:
					value._UID = uID;
					goto IL_0515;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0546;
				case 26:
					value._grouptag = grouptag;
					goto IL_0566;
				case 6:
					num = ((b <= b2) ? 1 : 27);
					break;
				case 9:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 4);
					break;
				case 45:
					value = new GS_ClearMana();
					num = (MemoryPackSerializer.release ? 32 : 53);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_0546;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_0546;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05f3;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0125;
				case 31:
					value.nodeIndex = num2;
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0546;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0546;
				case 32:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_06d2;
				case 22:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0159;
				case 29:
					if (value == null)
					{
						goto IL_0125;
					}
					goto IL_05f3;
				case 10:
					value._ID = iD;
					goto IL_0216;
				case 53:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0515;
				case 42:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0216;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_055e;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0918;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0546;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0546;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 9;
					}
					else
					{
						num = 39;
					}
					break;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_04d9;
				case 24:
					value._name = text;
					goto IL_0670;
				case 11:
					value._ID = iD;
					goto IL_071c;
				case 54:
					value._tag = text2;
					goto IL_07cf;
				case 39:
					value = null;
					return;
				case 12:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_04d9;
				case 0:
					value.nodeIndex = num2;
					return;
				case 40:
					value._name = text;
					goto IL_0773;
				case 52:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 18:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0773;
				case 23:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_071c;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0546;
				case 1:
					num = ((value == null) ? 8 : 16);
					break;
				case 17:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 5:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0566;
				case 20:
					value._tag = text2;
					goto IL_0159;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0546;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0546;
				case 8:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						inputPortValues = null;
						num2 = 0;
						goto IL_055e;
					}
					IL_06d2:
					num = 18;
					break;
					IL_0773:
					num = 55;
					break;
					IL_071c:
					num = 38;
					break;
					IL_04d9:
					num = 52;
					break;
					IL_0566:
					num = 2;
					break;
					IL_0515:
					num = 21;
					break;
					IL_01fe:
					num = 22;
					break;
					IL_055e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 13);
						break;
					}
					goto IL_0546;
					IL_07cf:
					num = 42;
					break;
					IL_0670:
					num = 5;
					break;
					IL_0216:
					num = 12;
					break;
					IL_0159:
					num = 23;
					break;
					IL_0546:
					num = 29;
					break;
					IL_0918:
					num = 50;
					break;
					IL_0125:
					num = 45;
					break;
					IL_05f3:
					num = 17;
					break;
				}
			}
		}
	}
}

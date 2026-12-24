namespace VGame.UniScript.Impl
{
	[Name("获取所属队伍", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner所属的队伍。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetOwnerTeam : ATargetScriptBase, IMemoryPackable<TS_GetOwnerTeam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetOwnerTeamFormatter : MemoryPackFormatter<TS_GetOwnerTeam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetOwnerTeam value)
			{
				TS_GetOwnerTeam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetOwnerTeam value)
			{
				TS_GetOwnerTeam.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetOwnerTeam()
		{
			TS_GetOwnerTeam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2233_default;
			__obf_state_2233_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetOwnerTeam>())
				{
					goto __obf_state_2233_3;
				}
				goto IL_007a;
			__obf_state_2233_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetOwnerTeam>)(new TS_GetOwnerTeamFormatter()));
				goto IL_007a;
			__obf_state_2233_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2233_1;
				}
				return;
			__obf_state_2233_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2233_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetOwnerTeam[]>())
				{
					goto __obf_state_2233_4;
				}
				goto IL_0026;
			__obf_state_2233_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetOwnerTeam[]>)(new ArrayFormatter<TS_GetOwnerTeam>()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_2233_5;
			IL_007a:
				goto __obf_state_2233_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetOwnerTeam? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetOwnerTeam? value)
		{
			int num = 36;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					value._grouptag = grouptag;
					goto IL_05bd;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_088b;
				case 41:
					num = ((value != null) ? 1 : 47);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 33;
					}
					else
					{
						num = 18;
					}
					break;
				case 43:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 34:
					num = ((b <= b2) ? 51 : 31);
					break;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_088b;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0781;
				case 3:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02aa;
				case 22:
					value._name = text2;
					goto IL_02aa;
				case 51:
					num = ((value == null) ? 0 : 17);
					break;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_088b;
				case 46:
					value._tag = text;
					goto IL_07d3;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_088b;
				case 19:
					value._UID = uID;
					goto IL_0308;
				case 23:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0687;
				case 17:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0675;
				case 30:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0308;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_088b;
				case 33:
					b2 = (byte)num3;
					num = ((b == b2) ? 41 : 34);
					break;
				case 25:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_05a1;
				case 37:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0781;
				case 45:
					value._ID = iD;
					goto IL_04b1;
				case 12:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_07d3;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_02c2;
				case 40:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_04b1;
				case 18:
					value = null;
					return;
				case 4:
					value.nodeIndex = num2;
					return;
				case 2:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0128;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_088b;
				case 49:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_05bd;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_088b;
				case 52:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02c2;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_088b;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_088b;
				case 48:
					value._grouptag = grouptag;
					goto IL_05a1;
				case 44:
					value._ID = iD;
					goto IL_04a5;
				case 24:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_04a5;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_088b;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08a4;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_088b;
				case 55:
					value._name = text2;
					goto IL_0687;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetOwnerTeam)), ((b2)), ((b)));
					return;
				case 1:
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
					goto IL_03d2;
				case 15:
					if (value != null)
					{
						goto IL_03d2;
					}
					goto IL_08a4;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_088b;
				case 35:
					value.nodeIndex = num2;
					return;
				case 8:
					if (7 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_088b;
				case 10:
					value = new TS_GetOwnerTeam();
					num = (MemoryPackSerializer.release ? 30 : 2);
					break;
				case 27:
					value._UID = uID;
					goto IL_0128;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_088b;
				case 0:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0675;
				case 16:
					value._tag = text;
					goto IL_078d;
				case 6:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 16;
							break;
						}
						goto IL_078d;
					}
					IL_078d:
					num = 40;
					break;
					IL_05bd:
					num = 6;
					break;
					IL_0687:
					num = 49;
					break;
					IL_0308:
					num = 23;
					break;
					IL_03d2:
					num = 43;
					break;
					IL_08a4:
					num = 10;
					break;
					IL_04a5:
					num = 37;
					break;
					IL_07d3:
					num = 24;
					break;
					IL_0128:
					num = 3;
					break;
					IL_02c2:
					num = 8;
					break;
					IL_04b1:
					num = 52;
					break;
					IL_05a1:
					num = 12;
					break;
					IL_02aa:
					num = 25;
					break;
					IL_0781:
					num = 39;
					break;
					IL_0675:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 53);
						break;
					}
					goto IL_088b;
					IL_088b:
					num = 15;
					break;
				}
			}
		}
	}
}

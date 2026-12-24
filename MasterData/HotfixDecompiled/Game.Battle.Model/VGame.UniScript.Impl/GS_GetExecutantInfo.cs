namespace VGame.UniScript.Impl
{
	[Name("获取出手权信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取当前回合的攻防信息，输出攻击队伍、攻击角色、防御队伍、防御角色。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetExecutantInfo : AGlobalScriptBase, IMemoryPackable<GS_GetExecutantInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetExecutantInfoFormatter : MemoryPackFormatter<GS_GetExecutantInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetExecutantInfo value)
			{
				GS_GetExecutantInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetExecutantInfo value)
			{
				GS_GetExecutantInfo.Deserialize(ref reader, ref value);
			}
		}

		static GS_GetExecutantInfo()
		{
			GS_GetExecutantInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetExecutantInfo[]>())
					{
						num = 3;
						continue;
					}
					goto IL_006f;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetExecutantInfo[]>)(new ArrayFormatter<GS_GetExecutantInfo>()));
					goto IL_006f;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetExecutantInfo>())
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetExecutantInfo>)(new GS_GetExecutantInfoFormatter()));
						break;
					}
					IL_006f:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetExecutantInfo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetExecutantInfo? value)
		{
			int num = 15;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_040b;
				case 22:
					num = ((value == null) ? 23 : 31);
					break;
				case 4:
					value._UID = uID;
					goto IL_0372;
				case 33:
					value._name = text;
					goto IL_035c;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_040b;
				case 18:
					b2 = (byte)num2;
					num = ((b == b2) ? 29 : 9);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_040b;
				case 9:
					num = ((b > b2) ? 46 : 22);
					break;
				case 27:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0372;
				case 52:
					value._name = text;
					goto IL_0174;
				case 26:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_037e;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_040b;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_040b;
				case 34:
					value._UID = uID;
					goto IL_014f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 18;
					}
					else
					{
						num = 38;
					}
					break;
				case 38:
					value = null;
					return;
				case 28:
					value._tag = text2;
					goto IL_083d;
				case 16:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0338;
				case 31:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0103;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0103;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0924;
				case 43:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05ec;
				case 2:
					value.nodeIndex = num3;
					return;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_040b;
				case 48:
					if (value != null)
					{
						goto IL_0221;
					}
					goto IL_0924;
				case 51:
					value._grouptag = grouptag;
					goto IL_0208;
				case 1:
					value.nodeIndex = num3;
					return;
				case 29:
					num = ((value != null) ? 54 : 25);
					break;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_07c2;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_040b;
				case 35:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_07da;
				case 21:
					value._ID = iD;
					goto IL_07da;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_040b;
				case 14:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07c2;
				case 30:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0174;
				case 13:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_014f;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetExecutantInfo)), ((b2)), ((b)));
					return;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_040b;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0221;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_040b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_040b;
				case 49:
					value._ID = iD;
					goto IL_037e;
				case 45:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0208;
				case 47:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_083d;
				case 6:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0344;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_040b;
				case 20:
					value._tag = text2;
					goto IL_0338;
				case 12:
					value._grouptag = grouptag;
					goto IL_05ec;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_040b;
				case 37:
					value = new GS_GetExecutantInfo();
					num = ((!MemoryPackSerializer.release) ? 27 : 13);
					break;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0344;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_040b;
				case 24:
					{
						if (2 <= b)
						{
							num = 33;
							break;
						}
						goto IL_035c;
					}
					IL_0338:
					num = 35;
					break;
					IL_083d:
					num = 26;
					break;
					IL_0344:
					num = 39;
					break;
					IL_040b:
					num = 48;
					break;
					IL_014f:
					num = 24;
					break;
					IL_07da:
					num = 6;
					break;
					IL_035c:
					num = 43;
					break;
					IL_07c2:
					num = 45;
					break;
					IL_037e:
					num = 14;
					break;
					IL_0208:
					num = 16;
					break;
					IL_0221:
					num = 53;
					break;
					IL_0174:
					num = 0;
					break;
					IL_05ec:
					num = 47;
					break;
					IL_0924:
					num = 37;
					break;
					IL_0103:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 7);
						break;
					}
					goto IL_040b;
					IL_0372:
					num = 30;
					break;
				}
			}
		}
	}
}

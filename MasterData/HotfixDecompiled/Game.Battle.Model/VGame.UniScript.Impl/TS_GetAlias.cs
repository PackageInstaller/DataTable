namespace VGame.UniScript.Impl
{
	[Name("取别名", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner的别名(Identifier)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetAlias : ATargetScriptBase, IMemoryPackable<TS_GetAlias>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetAliasFormatter : MemoryPackFormatter<TS_GetAlias>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetAlias value)
			{
				TS_GetAlias.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetAlias value)
			{
				TS_GetAlias.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetAlias()
		{
			TS_GetAlias.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetAlias[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetAlias[]>)(new ArrayFormatter<TS_GetAlias>()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetAlias>)(new TS_GetAliasFormatter()));
					goto IL_0098;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetAlias>())
					{
						num = 1;
						continue;
					}
					goto IL_0098;
				case 0:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
						return;
					}
					IL_0098:
					num = 4;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetAlias? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetAlias? value)
		{
			int num = 14;
			byte b = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 4;
						break;
					}
					goto IL_0301;
				case 5:
					value = new TS_GetAlias();
					num = (MemoryPackSerializer.release ? 42 : 48);
					break;
				case 7:
					value.nodeIndex = num2;
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0301;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0301;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 9;
					}
					else
					{
						num = 49;
					}
					break;
				case 1:
					value._grouptag = grouptag;
					goto IL_0850;
				case 53:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04d7;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0301;
				case 45:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0850;
				case 54:
					value._grouptag = grouptag;
					goto IL_0659;
				case 9:
					b2 = (byte)num3;
					num = ((b != b2) ? 32 : 35);
					break;
				case 40:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 41:
					num = ((value == null) ? 29 : 38);
					break;
				case 50:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_051a;
				case 16:
					value._UID = uID;
					goto IL_0343;
				case 19:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_04e3;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_045f;
				case 12:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0137;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0301;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0301;
				case 3:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0301;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetAlias)), ((b2)), ((b)));
					return;
				case 25:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_045f;
				case 49:
					value = null;
					return;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0913;
				case 34:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0659;
				case 22:
					value.nodeIndex = num2;
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0301;
				case 32:
					num = ((b <= b2) ? 41 : 52);
					break;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_0301;
				case 48:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0907;
				case 23:
					value._ID = iD;
					goto IL_0628;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0343;
				case 26:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_01cd;
				case 39:
					value._ID = iD;
					goto IL_04d7;
				case 46:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0913;
				case 38:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_043c;
				case 55:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0628;
				case 33:
					if (value != null)
					{
						goto IL_016e;
					}
					goto IL_01fd;
				case 51:
					value._tag = text;
					goto IL_01cd;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0301;
				case 15:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 2:
					value._name = text2;
					goto IL_04e3;
				case 43:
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
					goto IL_016e;
				case 35:
					num = ((value != null) ? 43 : 30);
					break;
				case 21:
					value._UID = uID;
					goto IL_0907;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_0301;
				case 29:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_043c;
				case 44:
					value._name = text2;
					goto IL_0137;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_0301;
				case 36:
					value._tag = text;
					goto IL_051a;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01fd;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0301;
				case 28:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 20;
							break;
						}
						goto IL_0301;
					}
					IL_04d7:
					num = 25;
					break;
					IL_04e3:
					num = 45;
					break;
					IL_0343:
					num = 19;
					break;
					IL_051a:
					num = 55;
					break;
					IL_016e:
					num = 3;
					break;
					IL_01fd:
					num = 5;
					break;
					IL_043c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 18);
						break;
					}
					goto IL_0301;
					IL_0850:
					num = 50;
					break;
					IL_01cd:
					num = 53;
					break;
					IL_0628:
					num = 46;
					break;
					IL_0907:
					num = 12;
					break;
					IL_0659:
					num = 26;
					break;
					IL_0913:
					num = 15;
					break;
					IL_0301:
					num = 33;
					break;
					IL_0137:
					num = 34;
					break;
					IL_045f:
					num = 40;
					break;
				}
			}
		}
	}
}

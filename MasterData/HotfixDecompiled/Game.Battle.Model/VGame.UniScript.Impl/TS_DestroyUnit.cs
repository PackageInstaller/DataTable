namespace VGame.UniScript.Impl
{
	[Name("删除Unit", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("销毁传入的Unit（战斗物件走回收，其余直接释放）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_DestroyUnit : ATargetScriptBase, IMemoryPackable<TS_DestroyUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_DestroyUnitFormatter : MemoryPackFormatter<TS_DestroyUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_DestroyUnit value)
			{
				TS_DestroyUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_DestroyUnit value)
			{
				TS_DestroyUnit.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Unit> unit;

		[NonSerialized]
		public FlowOutput output;

		static TS_DestroyUnit()
		{
			TS_DestroyUnit.RegisterFormatter();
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
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_DestroyUnit>())
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_DestroyUnit>)(new TS_DestroyUnitFormatter()));
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_DestroyUnit[]>)(new ArrayFormatter<TS_DestroyUnit>()));
					goto IL_0050;
				case 1:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<TS_DestroyUnit[]>())
						{
							num = 3;
							continue;
						}
						goto IL_0050;
					}
					IL_0050:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_DestroyUnit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_DestroyUnit? value)
		{
			int num = 18;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					value._grouptag = grouptag;
					goto IL_08c6;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_0902;
				case 53:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_063a;
				case 34:
					if ((1) <= b2)
					{
						num = 45;
						break;
					}
					goto IL_0957;
				case 55:
					if (6 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_0616;
				case 29:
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
					goto IL_0355;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 8;
						break;
					}
					goto IL_07b6;
				case 24:
					if (5 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_01a1;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 50;
						break;
					}
					goto IL_07b6;
				case 48:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 2;
					}
					else
					{
						num = 48;
					}
					break;
				case 25:
					if (7 <= b2)
					{
						num = 51;
						break;
					}
					return;
				case 22:
					value._tag = text2;
					goto IL_01c9;
				case 10:
					num = ((value == null) ? 37 : 53);
					break;
				case 5:
					if (7 <= b2)
					{
						num = 21;
						break;
					}
					return;
				case 3:
					if (4 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_085e;
				case 30:
					value._tag = text2;
					goto IL_085e;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 35;
						break;
					}
					goto IL_07b6;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_07b6;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_DestroyUnit)), ((b)), ((b2)));
					return;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0616;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 27;
						break;
					}
					goto IL_07b6;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_026e;
				case 39:
					num = ((value == null) ? 15 : 29);
					break;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 26;
						break;
					}
					goto IL_07b6;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_063a;
				case 1:
					value._grouptag = grouptag;
					goto IL_060a;
				case 40:
					if (2 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_0738;
				case 32:
					value._name = text;
					goto IL_04b7;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 4;
						break;
					}
					goto IL_07b6;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_07b6;
				case 11:
					value._ID = iD;
					goto IL_055c;
				case 45:
					value._UID = uID;
					goto IL_0957;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 12;
						break;
					}
					goto IL_07b6;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 44;
						break;
					}
					goto IL_07b6;
				case 23:
					value = new TS_DestroyUnit();
					num = ((!MemoryPackSerializer.release) ? 14 : 34);
					break;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 20;
						break;
					}
					goto IL_07b6;
				case 6:
					if (6 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_0902;
				case 47:
					value._UID = uID;
					goto IL_03cb;
				case 36:
					value._ID = iD;
					goto IL_01a1;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_07b6;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 22;
						break;
					}
					goto IL_01c9;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 47;
						break;
					}
					goto IL_03cb;
				case 21:
					value.nodeIndex = num3;
					return;
				case 7:
					num = ((b2 > b) ? 17 : 10);
					break;
				case 16:
					if (5 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_055c;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 43:
					value._name = text;
					goto IL_0738;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 9;
						break;
					}
					goto IL_07b6;
				case 51:
					value.nodeIndex = num3;
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 13;
						break;
					}
					goto IL_07b6;
				case 46:
					if (3 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_08c6;
				case 31:
					if (2 <= b2)
					{
						num = 32;
						break;
					}
					goto IL_04b7;
				case 28:
					if (value == null)
					{
						goto IL_026e;
					}
					goto IL_0355;
				case 42:
					if (3 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_060a;
				case 2:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 7 : 39);
						break;
					}
					IL_085e:
					num = 24;
					break;
					IL_0355:
					num = 52;
					break;
					IL_07b6:
					num = 28;
					break;
					IL_01c9:
					num = 16;
					break;
					IL_0616:
					num = 5;
					break;
					IL_03cb:
					num = 31;
					break;
					IL_063a:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 38 : 19);
						break;
					}
					goto IL_07b6;
					IL_0957:
					num = 40;
					break;
					IL_055c:
					num = 55;
					break;
					IL_04b7:
					num = 46;
					break;
					IL_0902:
					num = 25;
					break;
					IL_0738:
					num = 42;
					break;
					IL_060a:
					num = 54;
					break;
					IL_01a1:
					num = 6;
					break;
					IL_026e:
					num = 23;
					break;
					IL_08c6:
					num = 3;
					break;
				}
			}
		}
	}
}

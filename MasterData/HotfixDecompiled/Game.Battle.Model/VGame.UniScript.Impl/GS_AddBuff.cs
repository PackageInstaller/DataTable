namespace VGame.UniScript.Impl
{
	[Name("增加(删除)Buff", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给目标Unit增加或移除指定BuffId的Buff，由add开关切换增加/移除。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddBuff : AGlobalScriptBase, IMemoryPackable<GS_AddBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddBuffFormatter : MemoryPackFormatter<GS_AddBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddBuff value)
			{
				GS_AddBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddBuff value)
			{
				GS_AddBuff.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Unit> target;

		public ValueInput<int> buffId;

		[fsSerializeAs("add")]
		[MemoryPackOrder(0)]
		public bool add = (byte)(1) != 0;

		[NonSerialized]
		public FlowOutput output;

		static GS_AddBuff()
		{
			GS_AddBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddBuff>)(new GS_AddBuffFormatter()));
					goto IL_0026;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_AddBuff>())
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddBuff[]>)(new ArrayFormatter<GS_AddBuff>()));
					break;
				case 2:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_AddBuff[]>())
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0026:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddBuff? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.add, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddBuff? value)
		{
			int num = 57;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			bool flag = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					value._ID = iD;
					goto IL_0269;
				case 5:
					value._UID = uID;
					goto IL_0220;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_0131;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0131;
				case 27:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 44;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 38;
					break;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddBuff)), ((b2)), ((b)));
					return;
				case 1:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 14:
					value._name = text;
					goto IL_09ad;
				case 55:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01ee;
				case 3:
					value._tag = text2;
					goto IL_06cd;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_0131;
				case 53:
					num = ((b <= b2) ? 31 : 13);
					break;
				case 31:
					num = ((value == null) ? 37 : 19);
					break;
				case 59:
					value._tag = text2;
					goto IL_0593;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e3;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0131;
				case 39:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_09ad;
				case 58:
					value._inputPortValues = inputPortValues;
					goto IL_0638;
				case 21:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_025d;
				case 19:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.add;
					num2 = value.nodeIndex;
					goto IL_01e3;
				case 29:
					value._grouptag = grouptag;
					goto IL_055c;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0131;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0131;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_049a;
				case 28:
					value.nodeIndex = num2;
					return;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_0131;
				case 60:
					value._grouptag = grouptag;
					goto IL_010b;
				case 45:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0269;
				case 61:
					if (6 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0638;
				case 2:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_049a;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_0131;
				case 17:
					value.add = flag;
					goto IL_01ee;
				case 11:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_06cd;
				case 6:
					value._ID = iD;
					goto IL_025d;
				case 0:
					value = new GS_AddBuff();
					num = (MemoryPackSerializer.release ? 46 : 22);
					break;
				case 56:
					if (value == null)
					{
						goto IL_0461;
					}
					goto IL_0550;
				case 22:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0220;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_0461;
				case 16:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_055c;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						break;
					}
					goto IL_0131;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0131;
				case 54:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0593;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0131;
				case 46:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0660;
				case 42:
					num = ((value == null) ? 34 : 24);
					break;
				case 41:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0717;
				case 26:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0245;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0131;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0131;
				case 36:
					value.nodeIndex = num2;
					return;
				case 8:
					value.add = flag;
					goto IL_0245;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0131;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_0131;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.add;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0550;
				case 38:
					b2 = (byte)num3;
					num = ((b == b2) ? 42 : 53);
					break;
				case 44:
					value = null;
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0131;
				case 23:
					value._UID = uID;
					goto IL_0660;
				case 35:
					value._name = text;
					goto IL_0717;
				case 9:
					if (3 <= b)
					{
						num = 60;
						break;
					}
					goto IL_010b;
				case 30:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.add = flag;
						value.nodeIndex = num2;
						return;
					}
					IL_0638:
					num = 55;
					break;
					IL_01e3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 52 : 4);
						break;
					}
					goto IL_0131;
					IL_0245:
					num = 1;
					break;
					IL_0717:
					num = 9;
					break;
					IL_0660:
					num = 41;
					break;
					IL_0593:
					num = 45;
					break;
					IL_0131:
					num = 56;
					break;
					IL_0550:
					num = 30;
					break;
					IL_0461:
					num = 0;
					break;
					IL_0269:
					num = 61;
					break;
					IL_06cd:
					num = 21;
					break;
					IL_0220:
					num = 39;
					break;
					IL_010b:
					num = 11;
					break;
					IL_01ee:
					num = 27;
					break;
					IL_049a:
					num = 26;
					break;
					IL_055c:
					num = 54;
					break;
					IL_09ad:
					num = 16;
					break;
					IL_025d:
					num = 2;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Name("获取连接信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/棋盘")]
	[Game.Base.UniScript.CanvasCore.Design.Description("遍历Owner棋子周围连接的棋子，按类型分成两个列表输出：角色棋子ID列表(Chr)、非角色棋子ID列表(Skill)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_BoardGetLinkedInfo : AGlobalScriptBase, IMemoryPackable<GS_BoardGetLinkedInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_BoardGetLinkedInfoFormatter : MemoryPackFormatter<GS_BoardGetLinkedInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardGetLinkedInfo value)
			{
				GS_BoardGetLinkedInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_BoardGetLinkedInfo value)
			{
				GS_BoardGetLinkedInfo.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput done;

		[NonSerialized]
		public ValueOutput<List<int>> chr;

		[NonSerialized]
		public ValueOutput<List<int>> skill;

		static GS_BoardGetLinkedInfo()
		{
			GS_BoardGetLinkedInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardGetLinkedInfo[]>)(new ArrayFormatter<GS_BoardGetLinkedInfo>()));
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardGetLinkedInfo>)(new GS_BoardGetLinkedInfoFormatter()));
					goto IL_009e;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardGetLinkedInfo>())
					{
						num = 4;
						continue;
					}
					goto IL_009e;
				case 1:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardGetLinkedInfo[]>())
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_009e:
					num = 1;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardGetLinkedInfo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_BoardGetLinkedInfo? value)
		{
			int num = 5;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 34:
					if (value == null)
					{
						goto IL_04e2;
					}
					goto IL_05e4;
				case 27:
					value._ID = iD;
					goto IL_079f;
				case 6:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_010d;
				case 47:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0637;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_01af;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_01af;
				case 38:
					value._grouptag = grouptag;
					goto IL_0643;
				case 28:
					value.nodeIndex = num2;
					return;
				case 48:
					value._grouptag = grouptag;
					goto IL_010d;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0451;
				case 41:
					value = new GS_BoardGetLinkedInfo();
					num = ((!MemoryPackSerializer.release) ? 7 : 50);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_01af;
				case 43:
					value._name = text2;
					goto IL_0637;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_01af;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_01af;
				case 54:
					value._UID = uID;
					goto IL_05cc;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_01af;
				case 33:
					num = ((value != null) ? 29 : 16);
					break;
				case 24:
					value._tag = text;
					goto IL_050d;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_01af;
				case 2:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0643;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_092d;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_01af;
				case 17:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_06e8;
				case 23:
					value.nodeIndex = num2;
					return;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_01af;
				case 44:
					value._ID = iD;
					goto IL_0150;
				case 9:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_068c;
				case 16:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_092d;
				case 32:
					value = null;
					return;
				case 31:
					value._name = text2;
					goto IL_022b;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_06e8;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01af;
				case 42:
					num = ((b <= b2) ? 33 : 25);
					break;
				case 30:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_022b;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_084b;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_01af;
				case 13:
					value._tag = text;
					goto IL_068c;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_01af;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_01af;
				case 7:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_05cc;
				case 20:
					num = ((value == null) ? 51 : 15);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 32;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 39;
					break;
				case 49:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0150;
				case 12:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_BoardGetLinkedInfo)), ((b2)), ((b)));
					return;
				case 0:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_01af;
				case 52:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 37:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_079f;
				case 39:
					b2 = (byte)num3;
					num = ((b == b2) ? 20 : 42);
					break;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_050d;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04e2;
				case 15:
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
					goto IL_05e4;
				case 8:
					value._UID = uID;
					goto IL_0451;
				case 46:
					{
						if (6 <= b)
						{
							num = 53;
							break;
						}
						goto IL_084b;
					}
					IL_050d:
					num = 37;
					break;
					IL_01af:
					num = 34;
					break;
					IL_05cc:
					num = 30;
					break;
					IL_05e4:
					num = 52;
					break;
					IL_0637:
					num = 2;
					break;
					IL_084b:
					num = 0;
					break;
					IL_04e2:
					num = 41;
					break;
					IL_010d:
					num = 9;
					break;
					IL_022b:
					num = 6;
					break;
					IL_068c:
					num = 49;
					break;
					IL_0150:
					num = 46;
					break;
					IL_0451:
					num = 47;
					break;
					IL_06e8:
					num = 12;
					break;
					IL_092d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 11);
						break;
					}
					goto IL_01af;
					IL_0643:
					num = 36;
					break;
					IL_079f:
					num = 17;
					break;
				}
			}
		}
	}
}

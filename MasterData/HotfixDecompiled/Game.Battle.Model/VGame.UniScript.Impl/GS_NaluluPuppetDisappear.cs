namespace VGame.UniScript.Impl
{
	[Name("牙仙消失", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/阴lulu")]
	[Game.Base.UniScript.CanvasCore.Design.Description("让Owner队伍所有阴lulu牙仙傀儡执行消失动作。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_NaluluPuppetDisappear : AGlobalScriptBase, IMemoryPackable<GS_NaluluPuppetDisappear>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_NaluluPuppetDisappearFormatter : MemoryPackFormatter<GS_NaluluPuppetDisappear>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_NaluluPuppetDisappear value)
			{
				GS_NaluluPuppetDisappear.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_NaluluPuppetDisappear value)
			{
				GS_NaluluPuppetDisappear.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_NaluluPuppetDisappear()
		{
			GS_NaluluPuppetDisappear.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_NaluluPuppetDisappear>())
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_NaluluPuppetDisappear>)(new GS_NaluluPuppetDisappearFormatter()));
					break;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_NaluluPuppetDisappear[]>)(new ArrayFormatter<GS_NaluluPuppetDisappear>()));
					goto IL_0047;
				case 2:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_NaluluPuppetDisappear[]>())
						{
							num = 5;
							continue;
						}
						goto IL_0047;
					}
					IL_0047:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_NaluluPuppetDisappear? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_NaluluPuppetDisappear? value)
		{
			int num = 9;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_03cc;
				case 40:
					value._UID = uID;
					goto IL_0375;
				case 38:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0748;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_03cc;
				case 10:
					value._ID = iD;
					goto IL_08af;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_0591;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_03cc;
				case 15:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0897;
				case 1:
					num = ((value == null) ? 0 : 5);
					break;
				case 39:
					value._tag = text2;
					goto IL_0897;
				case 45:
					value.nodeIndex = num2;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_03cc;
				case 53:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0666;
				case 34:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06db;
				case 41:
					if (7 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_03cc;
				case 26:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 2:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0601;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06fc;
				case 7:
					num = ((b > b2) ? 13 : 1);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03cc;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_03cc;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_03cc;
				case 43:
					num = ((value != null) ? 37 : 18);
					break;
				case 42:
					value._tag = text2;
					goto IL_01f9;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_06db;
				case 3:
					value._name = text;
					goto IL_07d3;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_036d;
				case 37:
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
					goto IL_041e;
				case 33:
					value._grouptag = grouptag;
					goto IL_0601;
				case 55:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_03f0;
				case 48:
					value = null;
					return;
				case 23:
					value.nodeIndex = num2;
					return;
				case 0:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_036d;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 50;
						break;
					}
					goto IL_03cc;
				case 35:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0375;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 19:
					b2 = (byte)num3;
					num = ((b == b2) ? 43 : 7);
					break;
				case 49:
					value._ID = iD;
					goto IL_03f0;
				case 27:
					if (value != null)
					{
						goto IL_041e;
					}
					goto IL_06fc;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_03cc;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 48;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 19;
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_03cc;
				case 25:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_07d3;
				case 32:
					value._name = text;
					goto IL_0666;
				case 14:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_01f9;
				case 21:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_02e7;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_NaluluPuppetDisappear)), ((b2)), ((b)));
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03cc;
				case 52:
					value = new GS_NaluluPuppetDisappear();
					num = (MemoryPackSerializer.release ? 35 : 21);
					break;
				case 47:
					value._UID = uID;
					goto IL_02e7;
				case 28:
					value._grouptag = grouptag;
					goto IL_0748;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_03cc;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_03cc;
				case 29:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0591;
				case 20:
					{
						if (5 <= b)
						{
							num = 10;
							break;
						}
						goto IL_08af;
					}
					IL_0375:
					num = 25;
					break;
					IL_06fc:
					num = 52;
					break;
					IL_0601:
					num = 15;
					break;
					IL_02e7:
					num = 53;
					break;
					IL_0591:
					num = 41;
					break;
					IL_08af:
					num = 34;
					break;
					IL_06db:
					num = 26;
					break;
					IL_0666:
					num = 2;
					break;
					IL_03f0:
					num = 29;
					break;
					IL_041e:
					num = 36;
					break;
					IL_036d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 44);
						break;
					}
					goto IL_03cc;
					IL_03cc:
					num = 27;
					break;
					IL_07d3:
					num = 38;
					break;
					IL_01f9:
					num = 20;
					break;
					IL_0748:
					num = 14;
					break;
					IL_0897:
					num = 55;
					break;
				}
			}
		}
	}
}

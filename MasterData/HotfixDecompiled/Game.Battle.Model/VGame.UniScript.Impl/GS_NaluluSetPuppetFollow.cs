namespace VGame.UniScript.Impl
{
	[Name("设置牙仙跟随", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/阴lulu")]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置Owner身上牙仙傀儡的跟随模式(followMode)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_NaluluSetPuppetFollow : AGlobalScriptBase, IMemoryPackable<GS_NaluluSetPuppetFollow>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_NaluluSetPuppetFollowFormatter : MemoryPackFormatter<GS_NaluluSetPuppetFollow>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_NaluluSetPuppetFollow value)
			{
				GS_NaluluSetPuppetFollow.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_NaluluSetPuppetFollow value)
			{
				GS_NaluluSetPuppetFollow.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<EPuppetFollowMode> followMode;

		[NonSerialized]
		public FlowOutput output;

		static GS_NaluluSetPuppetFollow()
		{
			GS_NaluluSetPuppetFollow.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2125_default;
			__obf_state_2125_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_NaluluSetPuppetFollow>)(new GS_NaluluSetPuppetFollowFormatter()));
				goto IL_0037;
			__obf_state_2125_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2125_0;
				}
				return;
			__obf_state_2125_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2125_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_NaluluSetPuppetFollow>())
				{
					goto __obf_state_2125_2;
				}
				goto IL_0037;
			__obf_state_2125_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_NaluluSetPuppetFollow[]>())
				{
					goto __obf_state_2125_5;
				}
				goto IL_0047;
			__obf_state_2125_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_NaluluSetPuppetFollow[]>)(new ArrayFormatter<GS_NaluluSetPuppetFollow>()));
					goto IL_0047;
				}
			IL_0037:
				goto __obf_state_2125_4;
			IL_0047:
				goto __obf_state_2125_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_NaluluSetPuppetFollow? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_NaluluSetPuppetFollow? value)
		{
			int num = 16;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					num = ((value != null) ? 33 : 25);
					break;
				case 52:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0891;
				case 40:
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
					goto IL_0812;
				case 44:
					value._name = text2;
					goto IL_03f7;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0403;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0403;
				case 25:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_02a9;
				case 46:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0739;
				case 2:
					value._UID = uID;
					goto IL_08e3;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_NaluluSetPuppetFollow)), ((b2)), ((b)));
					return;
				case 5:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03eb;
				case 8:
					value.nodeIndex = num2;
					return;
				case 17:
					value._name = text2;
					goto IL_0568;
				case 24:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_05f4;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_089d;
				case 32:
					value = new GS_NaluluSetPuppetFollow();
					num = ((!MemoryPackSerializer.release) ? 37 : 31);
					break;
				case 13:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_0739;
				case 47:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0568;
				case 37:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0669;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0403;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0403;
				case 36:
					value._grouptag = grouptag;
					goto IL_0891;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_08e3;
				case 41:
					value._ID = iD;
					goto IL_0745;
				case 49:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 18:
					if (value != null)
					{
						goto IL_0812;
					}
					goto IL_089d;
				case 50:
					value._ID = iD;
					goto IL_07d5;
				case 27:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_07d5;
				case 29:
					b2 = (byte)num3;
					num = ((b == b2) ? 11 : 6);
					break;
				case 15:
					value._tag = text;
					goto IL_05f4;
				case 6:
					num = ((b <= b2) ? 35 : 19);
					break;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0403;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0403;
				case 53:
					value = null;
					return;
				case 43:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03f7;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_0403;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0403;
				case 30:
					value.nodeIndex = num2;
					return;
				case 9:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0580;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0403;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 53;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 29;
					break;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0403;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 45;
						break;
					}
					goto IL_0403;
				case 10:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_04f3;
				case 21:
					value._UID = uID;
					goto IL_0669;
				case 33:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_02a9;
				case 11:
					num = ((value != null) ? 40 : 23);
					break;
				case 22:
					value._tag = text;
					goto IL_03eb;
				case 14:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0745;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0403;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_0580;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0403;
				case 38:
					value._grouptag = grouptag;
					goto IL_04f3;
				case 28:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 42;
							break;
						}
						goto IL_0403;
					}
					IL_0891:
					num = 39;
					break;
					IL_0403:
					num = 18;
					break;
					IL_04f3:
					num = 5;
					break;
					IL_089d:
					num = 32;
					break;
					IL_05f4:
					num = 27;
					break;
					IL_0568:
					num = 52;
					break;
					IL_0580:
					num = 13;
					break;
					IL_03f7:
					num = 10;
					break;
					IL_03eb:
					num = 14;
					break;
					IL_08e3:
					num = 47;
					break;
					IL_0739:
					num = 49;
					break;
					IL_07d5:
					num = 9;
					break;
					IL_0745:
					num = 46;
					break;
					IL_02a9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 48);
						break;
					}
					goto IL_0403;
					IL_0812:
					num = 24;
					break;
					IL_0669:
					num = 43;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Name("牙仙攻击", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/阴lulu")]
	[Game.Base.UniScript.CanvasCore.Design.Description("让Owner队伍所有阴lulu牙仙傀儡执行Atk3攻击，并广播一次\"傀儡攻击\"打点事件。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_NaluluPuppetAtk : AGlobalScriptBase, IMemoryPackable<GS_NaluluPuppetAtk>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_NaluluPuppetAtkFormatter : MemoryPackFormatter<GS_NaluluPuppetAtk>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_NaluluPuppetAtk value)
			{
				GS_NaluluPuppetAtk.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_NaluluPuppetAtk value)
			{
				GS_NaluluPuppetAtk.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_NaluluPuppetAtk()
		{
			GS_NaluluPuppetAtk.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2124_default;
			__obf_state_2124_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_NaluluPuppetAtk>())
				{
					goto __obf_state_2124_1;
				}
				goto IL_00b1;
			__obf_state_2124_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2124_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2124_0;
				}
				return;
			__obf_state_2124_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_NaluluPuppetAtk>)(new GS_NaluluPuppetAtkFormatter()));
				goto IL_00b1;
			__obf_state_2124_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_NaluluPuppetAtk[]>())
				{
					goto __obf_state_2124_4;
				}
				goto IL_00a6;
			__obf_state_2124_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_NaluluPuppetAtk[]>)(new ArrayFormatter<GS_NaluluPuppetAtk>()));
					goto IL_00a6;
				}
			IL_00a6:
				goto __obf_state_2124_3;
			IL_00b1:
				goto __obf_state_2124_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_NaluluPuppetAtk? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_NaluluPuppetAtk? value)
		{
			int num = 18;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03f9;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_07bc;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_07bc;
				case 39:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 17:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_019a;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 33 : 19);
					break;
				case 41:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_05ff;
				case 44:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_07bc;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_07bc;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07e0;
				case 48:
					value._tag = text2;
					goto IL_01de;
				case 19:
					num = ((value != null) ? 26 : 35);
					break;
				case 16:
					value.nodeIndex = num2;
					return;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_07bc;
				case 45:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_066c;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_07bc;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_07bc;
				case 42:
					num = ((value != null) ? 50 : 53);
					break;
				case 38:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0780;
				case 47:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0554;
				case 50:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0628;
				case 0:
					value._grouptag = grouptag;
					goto IL_03f9;
				case 7:
					value.nodeIndex = num2;
					return;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_01de;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_07bc;
				case 15:
					value._ID = iD;
					goto IL_066c;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0857;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_07bc;
				case 40:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					value._tag = text2;
					goto IL_06fd;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_07bc;
				case 29:
					value._grouptag = grouptag;
					goto IL_019a;
				case 23:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_06fd;
				case 8:
					if (value != null)
					{
						goto IL_03bd;
					}
					goto IL_07e0;
				case 1:
					value._UID = uID;
					goto IL_0857;
				case 22:
					value = null;
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_07bc;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_07bc;
				case 13:
					value._UID = uID;
					goto IL_0780;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_05ff;
				case 55:
					value._name = text;
					goto IL_0554;
				case 49:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_02a1;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_07bc;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0628;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_07bc;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_NaluluPuppetAtk)), ((b2)), ((b)));
					return;
				case 12:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0736;
				case 31:
					value._name = text;
					goto IL_02a1;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 22;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 5;
					break;
				case 21:
					value = new GS_NaluluPuppetAtk();
					num = ((!MemoryPackSerializer.release) ? 38 : 2);
					break;
				case 36:
					value._ID = iD;
					goto IL_037d;
				case 26:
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
					goto IL_03bd;
				case 33:
					num = ((b > b2) ? 20 : 42);
					break;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0736;
				case 34:
					{
						if (5 <= b)
						{
							num = 36;
							break;
						}
						goto IL_037d;
					}
					IL_0780:
					num = 49;
					break;
					IL_05ff:
					num = 44;
					break;
					IL_037d:
					num = 12;
					break;
					IL_066c:
					num = 41;
					break;
					IL_0736:
					num = 39;
					break;
					IL_03f9:
					num = 54;
					break;
					IL_02a1:
					num = 17;
					break;
					IL_019a:
					num = 23;
					break;
					IL_03bd:
					num = 40;
					break;
					IL_06fd:
					num = 34;
					break;
					IL_01de:
					num = 45;
					break;
					IL_0857:
					num = 47;
					break;
					IL_07e0:
					num = 21;
					break;
					IL_0628:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 46);
						break;
					}
					goto IL_07bc;
					IL_07bc:
					num = 8;
					break;
					IL_0554:
					num = 9;
					break;
				}
			}
		}
	}
}

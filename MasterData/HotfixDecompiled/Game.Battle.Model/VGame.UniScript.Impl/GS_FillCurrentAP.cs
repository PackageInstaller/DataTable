namespace VGame.UniScript.Impl
{
	[Name("补满当前AP（PP到100）", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把fillTarget所在队伍的PP直接补到100；不传则默认补Owner的队伍。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_FillCurrentAP : AGlobalScriptBase, IMemoryPackable<GS_FillCurrentAP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_FillCurrentAPFormatter : MemoryPackFormatter<GS_FillCurrentAP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_FillCurrentAP value)
			{
				GS_FillCurrentAP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_FillCurrentAP value)
			{
				GS_FillCurrentAP.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> fillTarget;

		[NonSerialized]
		public FlowOutput output;

		static GS_FillCurrentAP()
		{
			GS_FillCurrentAP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2097_default;
			__obf_state_2097_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2097_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_FillCurrentAP>)(new GS_FillCurrentAPFormatter()));
				goto IL_006a;
			__obf_state_2097_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_FillCurrentAP[]>)(new ArrayFormatter<GS_FillCurrentAP>()));
				goto IL_00ba;
			__obf_state_2097_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2097_0;
				}
				return;
			__obf_state_2097_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_FillCurrentAP>())
				{
					goto __obf_state_2097_1;
				}
				goto IL_006a;
			__obf_state_2097_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_FillCurrentAP[]>())
					{
						goto __obf_state_2097_4;
					}
					goto IL_00ba;
				}
			IL_006a:
				goto __obf_state_2097_5;
			IL_00ba:
				goto __obf_state_2097_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_FillCurrentAP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_FillCurrentAP? value)
		{
			int num = 44;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					value._UID = uID;
					goto IL_0623;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0623;
				case 28:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0790;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_06ba;
				case 6:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_038f;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_085e;
				case 55:
					num = ((value != null) ? 0 : 7);
					break;
				case 45:
					value = new GS_FillCurrentAP();
					num = ((!MemoryPackSerializer.release) ? 41 : 15);
					break;
				case 24:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 17:
					value.nodeIndex = num2;
					return;
				case 47:
					value = null;
					return;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_06ba;
				case 52:
					value._name = text;
					goto IL_05be;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_06ba;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_06ba;
				case 41:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0310;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_031c;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0224;
				case 19:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_06ba;
				case 4:
					value._tag = text2;
					goto IL_01e8;
				case 21:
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
					goto IL_0875;
				case 51:
					value._grouptag = grouptag;
					goto IL_0617;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 18 : 14);
					break;
				case 42:
					value.nodeIndex = num2;
					return;
				case 2:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0617;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_06ba;
				case 30:
					if (value == null)
					{
						goto IL_0224;
					}
					goto IL_0875;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_06ba;
				case 9:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01e8;
				case 48:
					value._ID = iD;
					goto IL_0383;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_06ba;
				case 53:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_031c;
				case 26:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_05be;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_FillCurrentAP)), ((b2)), ((b)));
					return;
				case 22:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0383;
				case 35:
					value._grouptag = grouptag;
					goto IL_05b2;
				case 32:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0566;
				case 46:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05b2;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_06ba;
				case 13:
					value._ID = iD;
					goto IL_038f;
				case 40:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 20:
					value._UID = uID;
					goto IL_0310;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_06ba;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_0566;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_06ba;
				case 50:
					value._tag = text2;
					goto IL_0790;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_085e;
				case 43:
					value._name = text;
					goto IL_0354;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 8;
					}
					else
					{
						num = 47;
					}
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_06ba;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_06ba;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_06ba;
				case 18:
					num = ((value == null) ? 25 : 21);
					break;
				case 14:
					num = ((b <= b2) ? 55 : 49);
					break;
				case 27:
					{
						if (2 <= b)
						{
							num = 43;
							break;
						}
						goto IL_0354;
					}
					IL_0224:
					num = 45;
					break;
					IL_031c:
					num = 40;
					break;
					IL_0310:
					num = 27;
					break;
					IL_0790:
					num = 6;
					break;
					IL_0354:
					num = 2;
					break;
					IL_05be:
					num = 46;
					break;
					IL_0566:
					num = 19;
					break;
					IL_05b2:
					num = 28;
					break;
					IL_038f:
					num = 32;
					break;
					IL_0383:
					num = 53;
					break;
					IL_0623:
					num = 26;
					break;
					IL_06ba:
					num = 30;
					break;
					IL_085e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 31);
						break;
					}
					goto IL_06ba;
					IL_0617:
					num = 9;
					break;
					IL_0875:
					num = 24;
					break;
					IL_01e8:
					num = 22;
					break;
				}
			}
		}
	}
}

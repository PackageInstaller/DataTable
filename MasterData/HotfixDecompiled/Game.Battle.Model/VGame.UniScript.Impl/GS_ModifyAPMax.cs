namespace VGame.UniScript.Impl
{
	[Name("修改AP上限", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按value修改Owner或敌方队伍的AP上限，isMinus为true时下调、false时上调；isEnemy决定作用队伍。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ModifyAPMax : AGlobalScriptBase, IMemoryPackable<GS_ModifyAPMax>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ModifyAPMaxFormatter : MemoryPackFormatter<GS_ModifyAPMax>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAPMax value)
			{
				GS_ModifyAPMax.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAPMax value)
			{
				GS_ModifyAPMax.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> isMinus;

		[NonSerialized]
		public ValueInput<bool> isEnemy;

		[NonSerialized]
		public ValueInput<FP> value;

		[NonSerialized]
		public FlowOutput output;

		static GS_ModifyAPMax()
		{
			GS_ModifyAPMax.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2118_default;
			__obf_state_2118_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAPMax[]>)(new ArrayFormatter<GS_ModifyAPMax>()));
				goto IL_0095;
			__obf_state_2118_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2118_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2118_4;
				}
				return;
			__obf_state_2118_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAPMax>())
				{
					goto __obf_state_2118_1;
				}
				goto IL_00b1;
			__obf_state_2118_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAPMax[]>())
				{
					goto __obf_state_2118_3;
				}
				goto IL_0095;
			__obf_state_2118_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAPMax>)(new GS_ModifyAPMaxFormatter()));
					goto IL_00b1;
				}
			IL_00b1:
				goto __obf_state_2118_2;
			IL_0095:
				goto __obf_state_2118_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAPMax? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAPMax? value)
		{
			int num = 36;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			int iD = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 39);
					break;
				case 15:
					value = null;
					return;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_05cb;
				case 27:
					value._ID = iD;
					goto IL_07e6;
				case 22:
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
					goto IL_08d8;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_05cb;
				case 54:
					value.nodeIndex = num2;
					return;
				case 11:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0149;
				case 14:
					value._name = text2;
					goto IL_016d;
				case 31:
					value = new GS_ModifyAPMax();
					num = ((!MemoryPackSerializer.release) ? 7 : 48);
					break;
				case 30:
					value._grouptag = grouptag;
					goto IL_0597;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 43;
					}
					else
					{
						num = 15;
					}
					break;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0937;
				case 45:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0801;
				case 40:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0212;
				case 29:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 33:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_016d;
				case 48:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0754;
				case 25:
					value._name = text2;
					goto IL_0149;
				case 9:
					if (value == null)
					{
						goto IL_0459;
					}
					goto IL_08d8;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_05cb;
				case 6:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_07e6;
				case 32:
					value._ID = iD;
					goto IL_0212;
				case 7:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_06c8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_05cb;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_05cb;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_05cb;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_05cb;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_0801;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ModifyAPMax)), ((b2)), ((b)));
					return;
				case 49:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 42:
					num = ((value == null) ? 55 : 1);
					break;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_05cb;
				case 26:
					value.nodeIndex = num2;
					return;
				case 50:
					value._UID = uID;
					goto IL_0754;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_05cb;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0459;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0738;
				case 20:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0597;
				case 8:
					value._UID = uID;
					goto IL_06c8;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_05cb;
				case 52:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_047d;
				case 51:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_078e;
				case 39:
					num = ((b > b2) ? 19 : 42);
					break;
				case 5:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0354;
				case 41:
					value._grouptag = grouptag;
					goto IL_078e;
				case 18:
					value._tag = text;
					goto IL_0738;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_05cb;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_05cb;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_0354;
				case 55:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0937;
				case 38:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 12:
					num = ((value != null) ? 22 : 4);
					break;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_05cb;
				case 53:
					value._tag = text;
					goto IL_047d;
				case 46:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_05cb;
					}
					IL_016d:
					num = 51;
					break;
					IL_0212:
					num = 5;
					break;
					IL_0354:
					num = 38;
					break;
					IL_05cb:
					num = 9;
					break;
					IL_0801:
					num = 49;
					break;
					IL_078e:
					num = 52;
					break;
					IL_0937:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 16);
						break;
					}
					goto IL_05cb;
					IL_047d:
					num = 6;
					break;
					IL_0149:
					num = 20;
					break;
					IL_0738:
					num = 40;
					break;
					IL_07e6:
					num = 45;
					break;
					IL_08d8:
					num = 29;
					break;
					IL_0597:
					num = 35;
					break;
					IL_06c8:
					num = 33;
					break;
					IL_0459:
					num = 31;
					break;
					IL_0754:
					num = 11;
					break;
				}
			}
		}
	}
}

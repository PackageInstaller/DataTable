namespace VGame.UniScript.Impl
{
	[Name("沉默效果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置Owner的Buff沉默状态，isEnable为true时开启沉默，false时关闭。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SilenceEffect : ATargetScriptBase, IMemoryPackable<TS_SilenceEffect>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SilenceEffectFormatter : MemoryPackFormatter<TS_SilenceEffect>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SilenceEffect value)
			{
				TS_SilenceEffect.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SilenceEffect value)
			{
				TS_SilenceEffect.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<bool> isEnable;

		[NonSerialized]
		public FlowOutput output;

		static TS_SilenceEffect()
		{
			TS_SilenceEffect.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2252_default;
			__obf_state_2252_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SilenceEffect>)(new TS_SilenceEffectFormatter()));
				goto IL_002e;
			__obf_state_2252_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2252_4;
				}
				return;
			__obf_state_2252_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SilenceEffect>())
				{
					goto __obf_state_2252_3;
				}
				goto IL_002e;
			__obf_state_2252_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SilenceEffect[]>())
				{
					goto __obf_state_2252_1;
				}
				goto IL_0026;
			__obf_state_2252_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SilenceEffect[]>)(new ArrayFormatter<TS_SilenceEffect>()));
				goto IL_0026;
			__obf_state_2252_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_002e:
				goto __obf_state_2252_0;
			IL_0026:
				goto __obf_state_2252_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SilenceEffect? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SilenceEffect? value)
		{
			int num = 25;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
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
				case 13:
					value = null;
					return;
				case 15:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_02a4;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_021f;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_021f;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_021f;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_021f;
				case 49:
					value._tag = text2;
					goto IL_0262;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_021f;
				case 48:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0784;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_021f;
				case 53:
					value.nodeIndex = num2;
					return;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_050f;
				case 39:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_050f;
				case 36:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0213;
				case 0:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 2:
					value._UID = uID;
					goto IL_0125;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_0184;
				case 10:
					num = ((value == null) ? 55 : 23);
					break;
				case 32:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0125;
				case 12:
					value._ID = iD;
					goto IL_0213;
				case 31:
					value._name = text;
					goto IL_071e;
				case 30:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_071e;
				case 16:
					if (value != null)
					{
						goto IL_0383;
					}
					goto IL_05e6;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05e6;
				case 24:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_05fe;
				case 26:
					if (7 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 38:
					value = new TS_SilenceEffect();
					num = ((!MemoryPackSerializer.release) ? 24 : 32);
					break;
				case 42:
					value._grouptag = grouptag;
					goto IL_0302;
				case 41:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_010d;
				case 18:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02e9;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SilenceEffect)), ((b2)), ((b)));
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_021f;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_021f;
				case 43:
					value._name = text;
					goto IL_010d;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_021f;
				case 40:
					num = ((b <= b2) ? 3 : 21);
					break;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_021f;
				case 45:
					value.nodeIndex = num2;
					return;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0262;
				case 50:
					value._grouptag = grouptag;
					goto IL_02e9;
				case 47:
					value._ID = iD;
					goto IL_0563;
				case 23:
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
					goto IL_0383;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_021f;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_021f;
				case 22:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0302;
				case 29:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0563;
				case 52:
					value._tag = text2;
					goto IL_02a4;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_021f;
				case 35:
					value._UID = uID;
					goto IL_05fe;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 9;
					}
					else
					{
						num = 13;
					}
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_021f;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 10 : 40);
					break;
				case 44:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0184;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0784;
				case 3:
					num = ((value == null) ? 48 : 11);
					break;
				case 19:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.nodeIndex = num2;
						return;
					}
					IL_071e:
					num = 22;
					break;
					IL_0262:
					num = 29;
					break;
					IL_0184:
					num = 26;
					break;
					IL_0125:
					num = 30;
					break;
					IL_0563:
					num = 39;
					break;
					IL_0213:
					num = 44;
					break;
					IL_050f:
					num = 0;
					break;
					IL_02e9:
					num = 15;
					break;
					IL_0784:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 8);
						break;
					}
					goto IL_021f;
					IL_010d:
					num = 18;
					break;
					IL_0302:
					num = 33;
					break;
					IL_02a4:
					num = 36;
					break;
					IL_05fe:
					num = 41;
					break;
					IL_0383:
					num = 19;
					break;
					IL_05e6:
					num = 38;
					break;
					IL_021f:
					num = 16;
					break;
				}
			}
		}
	}
}

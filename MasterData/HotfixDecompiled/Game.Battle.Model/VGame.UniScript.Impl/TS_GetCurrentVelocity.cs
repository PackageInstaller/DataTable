namespace VGame.UniScript.Impl
{
	[Name("获取当前速度", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner当前的速度(SelfVelocity)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetCurrentVelocity : ATargetScriptBase, IMemoryPackable<TS_GetCurrentVelocity>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetCurrentVelocityFormatter : MemoryPackFormatter<TS_GetCurrentVelocity>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCurrentVelocity value)
			{
				TS_GetCurrentVelocity.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetCurrentVelocity value)
			{
				TS_GetCurrentVelocity.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetCurrentVelocity()
		{
			TS_GetCurrentVelocity.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2225_default;
			__obf_state_2225_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2225_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCurrentVelocity>())
				{
					goto __obf_state_2225_3;
				}
				goto IL_0047;
			__obf_state_2225_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCurrentVelocity[]>())
				{
					goto __obf_state_2225_2;
				}
				goto IL_0026;
			__obf_state_2225_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCurrentVelocity>)(new TS_GetCurrentVelocityFormatter()));
				goto IL_0047;
			__obf_state_2225_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCurrentVelocity[]>)(new ArrayFormatter<TS_GetCurrentVelocity>()));
				goto IL_0026;
			__obf_state_2225_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2225_0;
					}
					return;
				}
			IL_0047:
				goto __obf_state_2225_1;
			IL_0026:
				goto __obf_state_2225_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCurrentVelocity? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetCurrentVelocity? value)
		{
			int num = 20;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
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
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0792;
				case 29:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_02a8;
				case 28:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_06a3;
				case 54:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_01aa;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_0792;
				case 50:
					value._grouptag = grouptag;
					goto IL_05c8;
				case 38:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 44:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08a0;
				case 35:
					value._ID = iD;
					goto IL_0553;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 6 : 42);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_0792;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0792;
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_068b;
				case 55:
					value = new TS_GetCurrentVelocity();
					num = ((!MemoryPackSerializer.release) ? 29 : 2);
					break;
				case 19:
					value.nodeIndex = num2;
					return;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0792;
				case 7:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0764;
				case 1:
					value._UID = uID;
					goto IL_0393;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0888;
				case 31:
					value = null;
					return;
				case 4:
					if (value == null)
					{
						goto IL_02b4;
					}
					goto IL_0616;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0792;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0792;
				case 6:
					num = ((value != null) ? 53 : 3);
					break;
				case 18:
					value._name = text2;
					goto IL_06a3;
				case 49:
					value._ID = iD;
					goto IL_0764;
				case 17:
					value._tag = text;
					goto IL_067f;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0792;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0792;
				case 27:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 40:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 43:
					value._name = text2;
					goto IL_0758;
				case 32:
					value._grouptag = grouptag;
					goto IL_01aa;
				case 11:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0553;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_0792;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 31;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 22;
					break;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_02b4;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_0792;
				case 26:
					value.nodeIndex = num2;
					return;
				case 45:
					num = ((value == null) ? 44 : 37);
					break;
				case 14:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0758;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08a0;
				case 53:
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
					goto IL_0616;
				case 46:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0888;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0792;
				case 42:
					num = ((b > b2) ? 0 : 45);
					break;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_0792;
				case 30:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_05c8;
				case 23:
					value._UID = uID;
					goto IL_02a8;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_0792;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0697;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetCurrentVelocity)), ((b2)), ((b)));
					return;
				case 8:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0697;
				case 13:
					value._tag = text;
					goto IL_068b;
				case 48:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_067f;
				case 2:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 1;
							break;
						}
						goto IL_0393;
					}
					IL_0764:
					num = 8;
					break;
					IL_0697:
					num = 38;
					break;
					IL_05c8:
					num = 51;
					break;
					IL_068b:
					num = 11;
					break;
					IL_0792:
					num = 4;
					break;
					IL_02a8:
					num = 28;
					break;
					IL_01aa:
					num = 48;
					break;
					IL_0553:
					num = 46;
					break;
					IL_0758:
					num = 54;
					break;
					IL_08a0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 47 : 24);
						break;
					}
					goto IL_0792;
					IL_067f:
					num = 7;
					break;
					IL_06a3:
					num = 30;
					break;
					IL_0616:
					num = 40;
					break;
					IL_02b4:
					num = 55;
					break;
					IL_0888:
					num = 27;
					break;
					IL_0393:
					num = 14;
					break;
				}
			}
		}
	}
}

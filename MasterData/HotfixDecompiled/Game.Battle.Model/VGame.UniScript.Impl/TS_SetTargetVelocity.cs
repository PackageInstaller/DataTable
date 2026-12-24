namespace VGame.UniScript.Impl
{
	[Name("设置目标速度和加速度", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置Owner的水平目标速度、加速度、旋转平滑时间等，可选择是否立即生效以及是否变动面朝方向。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetTargetVelocity : ATargetScriptBase, IMemoryPackable<TS_SetTargetVelocity>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetTargetVelocityFormatter : MemoryPackFormatter<TS_SetTargetVelocity>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetTargetVelocity value)
			{
				TS_SetTargetVelocity.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetTargetVelocity value)
			{
				TS_SetTargetVelocity.Deserialize(ref reader, ref value);
			}
		}

		static TS_SetTargetVelocity()
		{
			TS_SetTargetVelocity.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2251_default;
			__obf_state_2251_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2251_2;
				}
				return;
			__obf_state_2251_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetTargetVelocity>())
				{
					goto __obf_state_2251_4;
				}
				goto IL_0056;
			__obf_state_2251_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetTargetVelocity>)(new TS_SetTargetVelocityFormatter()));
				goto IL_0056;
			__obf_state_2251_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2251_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetTargetVelocity[]>)(new ArrayFormatter<TS_SetTargetVelocity>()));
				goto IL_005e;
			__obf_state_2251_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_SetTargetVelocity[]>())
					{
						goto __obf_state_2251_1;
					}
					goto IL_005e;
				}
			IL_0056:
				goto __obf_state_2251_5;
			IL_005e:
				goto __obf_state_2251_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetTargetVelocity? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetTargetVelocity? value)
		{
			int num = 47;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					num = ((value != null) ? 49 : 41);
					break;
				case 38:
					if ((1) <= b2)
					{
						num = 9;
						break;
					}
					goto IL_047c;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 22;
						break;
					}
					goto IL_08e1;
				case 17:
					value._ID = iD;
					goto IL_07f0;
				case 9:
					value._UID = uID;
					goto IL_047c;
				case 1:
					if (5 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_05a7;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 34;
						break;
					}
					goto IL_08e1;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04b6;
				case 3:
					if (7 <= b2)
					{
						num = 14;
						break;
					}
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_08e1;
				case 12:
					value._grouptag = grouptag;
					goto IL_0726;
				case 25:
					if (value != null)
					{
						goto IL_0163;
					}
					goto IL_059b;
				case 35:
					if ((1) <= b2)
					{
						num = 44;
						break;
					}
					goto IL_0232;
				case 5:
					b = (byte)num3;
					num = ((b2 != b) ? 39 : 11);
					break;
				case 7:
					value._name = text2;
					goto IL_044a;
				case 14:
					value.nodeIndex = num2;
					return;
				case 15:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 10;
						break;
					}
					goto IL_08e1;
				case 42:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 40;
						break;
					}
					goto IL_0263;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 26;
						break;
					}
					goto IL_08e1;
				case 43:
					if (6 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_02b8;
				case 41:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04b6;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 13;
						break;
					}
					goto IL_08e1;
				case 27:
					if (7 <= b2)
					{
						num = 46;
						break;
					}
					return;
				case 16:
					value._tag = text;
					goto IL_070b;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 31;
						break;
					}
					goto IL_08e1;
				case 39:
					num = ((b2 <= b) ? 28 : 4);
					break;
				case 54:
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
					goto IL_0163;
				case 29:
					if (5 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_07f0;
				case 8:
					if (2 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_042e;
				case 32:
					if (6 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_069c;
				case 20:
					if (4 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_070b;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_069c;
				case 53:
					value._grouptag = grouptag;
					goto IL_023e;
				case 2:
					value._name = text2;
					goto IL_042e;
				case 11:
					num = ((value == null) ? 37 : 54);
					break;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 50;
						break;
					}
					goto IL_08e1;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 51;
						break;
					}
					goto IL_08e1;
				case 18:
					if (2 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_044a;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_08e1;
				case 6:
					value = null;
					return;
				case 30:
					if (3 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0726;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 6;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 5;
					break;
				case 44:
					value._UID = uID;
					goto IL_0232;
				case 36:
					value._ID = iD;
					goto IL_05a7;
				case 46:
					value.nodeIndex = num2;
					return;
				case 48:
					if (3 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_023e;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_059b;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 45;
						break;
					}
					goto IL_08e1;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 52;
						break;
					}
					goto IL_08e1;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 21;
						break;
					}
					goto IL_08e1;
				case 23:
					value = new TS_SetTargetVelocity();
					num = ((!MemoryPackSerializer.release) ? 35 : 38);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 55;
						break;
					}
					goto IL_08e1;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetTargetVelocity)), ((b)), ((b2)));
					return;
				case 40:
					value._tag = text;
					goto IL_0263;
				case 0:
					{
						value._inputPortValues = inputPortValues;
						goto IL_02b8;
					}
					IL_0263:
					num = 29;
					break;
					IL_044a:
					num = 48;
					break;
					IL_05a7:
					num = 32;
					break;
					IL_0232:
					num = 18;
					break;
					IL_0163:
					num = 15;
					break;
					IL_059b:
					num = 23;
					break;
					IL_023e:
					num = 42;
					break;
					IL_0726:
					num = 20;
					break;
					IL_069c:
					num = 3;
					break;
					IL_042e:
					num = 30;
					break;
					IL_07f0:
					num = 43;
					break;
					IL_04b6:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 19);
						break;
					}
					goto IL_08e1;
					IL_070b:
					num = 1;
					break;
					IL_047c:
					num = 8;
					break;
					IL_08e1:
					num = 25;
					break;
					IL_02b8:
					num = 27;
					break;
				}
			}
		}
	}
}

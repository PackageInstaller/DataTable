namespace VGame.UniScript.Impl
{
	[Name("检测傀儡状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckPuppetStateTag : ConditionTask, IMemoryPackable<CT_CheckPuppetStateTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckPuppetStateTagFormatter : MemoryPackFormatter<CT_CheckPuppetStateTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPuppetStateTag value)
			{
				CT_CheckPuppetStateTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckPuppetStateTag value)
			{
				CT_CheckPuppetStateTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public string key = "Def";

		[fsSerializeAs("s")]
		[MemoryPackOrder(1)]
		public List<cfg.battle_point_event.EStateTag> state;

		static CT_CheckPuppetStateTag()
		{
			CT_CheckPuppetStateTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2046_default;
			__obf_state_2046_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckPuppetStateTag>)(new CT_CheckPuppetStateTagFormatter()));
				goto IL_009a;
			__obf_state_2046_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckPuppetStateTag[]>)(new ArrayFormatter<CT_CheckPuppetStateTag>()));
				goto IL_004a;
			__obf_state_2046_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.battle_point_event.EStateTag>>())
				{
					goto __obf_state_2046_4;
				}
				goto IL_0079;
			__obf_state_2046_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckPuppetStateTag[]>())
				{
					goto __obf_state_2046_0;
				}
				goto IL_004a;
			__obf_state_2046_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.battle_point_event.EStateTag>())
				{
					goto __obf_state_2046_5;
				}
				return;
			__obf_state_2046_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckPuppetStateTag>())
				{
					goto __obf_state_2046_6;
				}
				goto IL_009a;
			__obf_state_2046_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.battle_point_event.EStateTag>)(new UnmanagedFormatter<cfg.battle_point_event.EStateTag>()));
				return;
			__obf_state_2046_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.battle_point_event.EStateTag>>)(new ListFormatter<cfg.battle_point_event.EStateTag>()));
					goto IL_0079;
				}
			IL_004a:
				goto __obf_state_2046_2;
			IL_009a:
				goto __obf_state_2046_3;
			IL_0079:
				goto __obf_state_2046_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPuppetStateTag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteString(value.key);
			writer.WriteValue(in value.state);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckPuppetStateTag? value)
		{
			int num = 35;
			byte b = default;
			byte b2 = default;
			List<cfg.battle_point_event.EStateTag> list = default;
			bool isUserDisabled = default;
			bool invert = default;
			string text = default;
			int num3 = default;
			CT_CheckPuppetStateTag cT_CheckPuppetStateTag = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 36:
					if (value != null)
					{
						goto IL_0578;
					}
					goto IL_05e7;
				case 24:
					num = ((b > b2) ? 14 : 16);
					break;
				case 2:
					return;
				case 26:
					value.key = text;
					goto IL_012f;
				case 37:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03fc;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 4)
					{
					}
					goto IL_0167;
				case 28:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02a4;
				case 31:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					text = value.key;
					list = value.state;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_0578;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0167;
				case 3:
					num = ((value != null) ? 31 : 30);
					break;
				case 1:
					num2 = 4;
					goto IL_0674;
				case 29:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_037a;
				case 19:
					value = new CT_CheckPuppetStateTag();
					num = ((!MemoryPackSerializer.release) ? 7 : 11);
					break;
				case 22:
					value.state = list;
					goto IL_02a4;
				case 33:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_012f;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_059d;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckPuppetStateTag)), ((b2)), ((b)));
					goto IL_02a4;
				case 16:
					num = ((value != null) ? 17 : 20);
					break;
				case 38:
					value.Invert = invert;
					goto IL_03fc;
				case 34:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02a4;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_059d;
				case 12:
					value.key = text;
					goto IL_0116;
				case 20:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					text = null;
					list = null;
					goto IL_0669;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_0167;
				case 27:
					value.state = list;
					goto IL_02a4;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_0222;
				case 32:
					value = null;
					goto IL_02a4;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.battle_point_event.EStateTag>>();
					goto IL_05e7;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0167;
				case 5:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0116;
				case 39:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.key = text;
					value.state = list;
					goto IL_02a4;
				case 42:
					num2 = 4;
					goto IL_0674;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 3 : 24);
					break;
				case 17:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					text = value.key;
					list = value.state;
					goto IL_0669;
				case 41:
				{
					CT_CheckPuppetStateTag? obj = value;
					if (obj == null)
					{
						cT_CheckPuppetStateTag = obj;
						num = 2;
					}
					else
					{
						cT_CheckPuppetStateTag = obj;
						num = 0;
					}
					break;
				}
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0167;
				case 23:
					value.Invert = invert;
					goto IL_037a;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0167;
				case 7:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0222;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0167;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 1 : 42);
					}
					else
					{
						num = 32;
					}
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 4;
					goto IL_0167;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckPuppetStateTag)).OnAfterDeserialize();
						return;
					}
					IL_03fc:
					num = 33;
					break;
					IL_037a:
					num = 5;
					break;
					IL_0674:
					num3 = num2;
					num = 8;
					break;
					IL_012f:
					num = 34;
					break;
					IL_0222:
					num = 37;
					break;
					IL_0669:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 4);
						break;
					}
					goto IL_0167;
					IL_0578:
					num = 39;
					break;
					IL_0116:
					num = 28;
					break;
					IL_05e7:
					num = 19;
					break;
					IL_02a4:
					num = 41;
					break;
					IL_0167:
					num = 36;
					break;
					IL_059d:
					num = 29;
					break;
				}
			}
		}
	}
}

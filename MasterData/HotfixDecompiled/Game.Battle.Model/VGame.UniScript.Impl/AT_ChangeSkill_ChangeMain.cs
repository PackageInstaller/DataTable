namespace VGame.UniScript.Impl
{
	[Name("换人技_切换主控", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeSkill_ChangeMain : SimpleTask, IMemoryPackable<AT_ChangeSkill_ChangeMain>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ChangeSkill_ChangeMainFormatter : MemoryPackFormatter<AT_ChangeSkill_ChangeMain>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeSkill_ChangeMain value)
			{
				AT_ChangeSkill_ChangeMain.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeSkill_ChangeMain value)
			{
				AT_ChangeSkill_ChangeMain.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bfm")]
		[LubanName("强制指定主控")]
		[MemoryPackOrder(0)]
		public bool bForceMain;

		static AT_ChangeSkill_ChangeMain()
		{
			AT_ChangeSkill_ChangeMain.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2262_default;
			__obf_state_2262_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeSkill_ChangeMain[]>())
				{
					goto __obf_state_2262_1;
				}
				return;
			__obf_state_2262_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeSkill_ChangeMain>())
				{
					goto __obf_state_2262_2;
				}
				goto IL_0063;
			__obf_state_2262_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeSkill_ChangeMain>)(new AT_ChangeSkill_ChangeMainFormatter()));
				goto IL_0063;
			__obf_state_2262_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeSkill_ChangeMain[]>)(new ArrayFormatter<AT_ChangeSkill_ChangeMain>()));
					return;
				}
			IL_0063:
				goto __obf_state_2262_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeSkill_ChangeMain? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bForceMain);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeSkill_ChangeMain? value)
		{
			int num = 21;
			bool isUserDisabled = default;
			bool flag = default;
			byte b = default;
			AT_ChangeSkill_ChangeMain aT_ChangeSkill_ChangeMain = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.bForceMain = flag;
					goto IL_0159;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_032a;
				case 22:
					value = new AT_ChangeSkill_ChangeMain();
					num = (MemoryPackSerializer.release ? 13 : 1);
					break;
				case 23:
					isUserDisabled = value._isUserDisabled;
					flag = value.bForceMain;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_02d2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
					}
					goto IL_0213;
				case 0:
					isUserDisabled = value._isUserDisabled;
					flag = value.bForceMain;
					goto IL_019e;
				case 4:
				{
					AT_ChangeSkill_ChangeMain? obj = value;
					if (obj == null)
					{
						aT_ChangeSkill_ChangeMain = obj;
						num = 11;
					}
					else
					{
						aT_ChangeSkill_ChangeMain = obj;
						num = 25;
					}
					break;
				}
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_00f7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 7;
					}
					else
					{
						num = 5;
					}
					break;
				case 1:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_032a;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeSkill_ChangeMain)), ((b2)), ((b)));
					goto IL_0159;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_0213;
				case 15:
					value.bForceMain = flag;
					goto IL_0159;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_019e;
				case 7:
					b2 = (byte)num2;
					num = ((b != b2) ? 24 : 20);
					break;
				case 17:
					value.bForceMain = flag;
					goto IL_0159;
				case 24:
					num = ((b <= b2) ? 2 : 3);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out flag);
					goto IL_02fb;
				case 5:
					value = null;
					goto IL_0159;
				case 28:
					if (value != null)
					{
						goto IL_02d2;
					}
					goto IL_02fb;
				case 20:
					num = ((value != null) ? 23 : 10);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 2;
					goto IL_0213;
				case 2:
					num = ((value == null) ? 12 : 0);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_0213;
				case 19:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0159;
				case 18:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0159;
				case 11:
					return;
				case 13:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_00f7;
				case 25:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeSkill_ChangeMain)).OnAfterDeserialize();
						return;
					}
					IL_032a:
					num = 18;
					break;
					IL_02d2:
					num = 6;
					break;
					IL_0213:
					num = 28;
					break;
					IL_00f7:
					num = 19;
					break;
					IL_02fb:
					num = 22;
					break;
					IL_019e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 16);
						break;
					}
					goto IL_0213;
					IL_0159:
					num = 4;
					break;
				}
			}
		}
	}
}

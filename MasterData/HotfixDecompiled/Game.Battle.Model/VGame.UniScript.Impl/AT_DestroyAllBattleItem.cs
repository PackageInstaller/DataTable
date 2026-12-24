namespace VGame.UniScript.Impl
{
	[Name("清除所有元件", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_DestroyAllBattleItem : SimpleTask, IMemoryPackable<AT_DestroyAllBattleItem>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_DestroyAllBattleItemFormatter : MemoryPackFormatter<AT_DestroyAllBattleItem>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DestroyAllBattleItem value)
			{
				AT_DestroyAllBattleItem.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_DestroyAllBattleItem value)
			{
				AT_DestroyAllBattleItem.Deserialize(ref reader, ref value);
			}
		}

		static AT_DestroyAllBattleItem()
		{
			AT_DestroyAllBattleItem.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2270_default;
			__obf_state_2270_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DestroyAllBattleItem[]>())
				{
					goto __obf_state_2270_1;
				}
				return;
			__obf_state_2270_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DestroyAllBattleItem[]>)(new ArrayFormatter<AT_DestroyAllBattleItem>()));
				return;
			__obf_state_2270_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DestroyAllBattleItem>())
				{
					goto __obf_state_2270_3;
				}
				goto IL_0045;
			__obf_state_2270_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DestroyAllBattleItem>)(new AT_DestroyAllBattleItemFormatter()));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_2270_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DestroyAllBattleItem? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_DestroyAllBattleItem? value)
		{
			int num = 23;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			AT_DestroyAllBattleItem aT_DestroyAllBattleItem = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 18:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0130;
				case 5:
					isUserDisabled = value._isUserDisabled;
					goto IL_0130;
				case 14:
					num = ((value == null) ? 6 : 0);
					break;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_DestroyAllBattleItem)), ((b)), ((b2)));
					goto IL_01c9;
				case 20:
					if (value == null)
					{
						goto IL_0091;
					}
					goto IL_0237;
				case 10:
					value = new AT_DestroyAllBattleItem();
					num = (MemoryPackSerializer.release ? 16 : 22);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0091;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 13 : 7);
					}
					else
					{
						num = 2;
					}
					break;
				case 17:
					num = ((b2 > b) ? 24 : 21);
					break;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c9;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c9;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c9;
				case 13:
					num3 = 1;
					goto IL_0318;
				case 4:
				{
					AT_DestroyAllBattleItem? obj = value;
					if (obj == null)
					{
						aT_DestroyAllBattleItem = obj;
						num = 12;
					}
					else
					{
						aT_DestroyAllBattleItem = obj;
						num = 9;
					}
					break;
				}
				case 12:
					return;
				case 22:
					if ((1) <= b2)
					{
						num = 3;
						break;
					}
					goto IL_01c9;
				case 2:
					value = null;
					goto IL_01c9;
				case 16:
					if ((1) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_01c9;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
					}
					goto IL_00c5;
				case 7:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0318;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_00c5;
				case 0:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0237;
				case 21:
					num = ((value == null) ? 18 : 5);
					break;
				case 8:
					b = (byte)num2;
					num = ((b2 == b) ? 14 : 17);
					break;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_DestroyAllBattleItem)).OnAfterDeserialize();
						return;
					}
					IL_0130:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 15);
						break;
					}
					goto IL_00c5;
					IL_00c5:
					num = 20;
					break;
					IL_0237:
					num = 11;
					break;
					IL_0318:
					num2 = num3;
					num = 8;
					break;
					IL_0091:
					num = 10;
					break;
					IL_01c9:
					num = 4;
					break;
				}
			}
		}
	}
}

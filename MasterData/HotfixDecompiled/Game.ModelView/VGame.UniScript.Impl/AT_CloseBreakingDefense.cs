namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("关闭破防UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_CloseBreakingDefense : SimpleTask, IMemoryPackable<AT_CloseBreakingDefense>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_CloseBreakingDefenseFormatter : MemoryPackFormatter<AT_CloseBreakingDefense>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CloseBreakingDefense value)
			{
				AT_CloseBreakingDefense.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_CloseBreakingDefense value)
			{
				AT_CloseBreakingDefense.Deserialize(ref reader, ref value);
			}
		}

		static AT_CloseBreakingDefense()
		{
			AT_CloseBreakingDefense.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_723_default;
			__obf_state_723_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CloseBreakingDefense>)(new AT_CloseBreakingDefenseFormatter()));
				goto IL_0026;
			__obf_state_723_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CloseBreakingDefense[]>)(new ArrayFormatter<AT_CloseBreakingDefense>()));
				return;
			__obf_state_723_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CloseBreakingDefense>())
				{
					goto __obf_state_723_2;
				}
				goto IL_0026;
			__obf_state_723_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_CloseBreakingDefense[]>())
					{
						goto __obf_state_723_0;
					}
					return;
				}
			IL_0026:
				goto __obf_state_723_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CloseBreakingDefense? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_CloseBreakingDefense? value)
		{
			int num = 7;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			AT_CloseBreakingDefense aT_CloseBreakingDefense = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_02aa;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_CloseBreakingDefense)), ((b2)), ((b)));
					goto IL_01eb;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 17 : 12);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_02aa;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0242;
				case 21:
					num3 = 1;
					goto IL_0315;
				case 19:
					isUserDisabled = value._isUserDisabled;
					goto IL_0263;
				case 5:
					return;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_01eb;
				case 6:
				{
					AT_CloseBreakingDefense? obj = value;
					if (obj == null)
					{
						aT_CloseBreakingDefense = obj;
						num = 5;
					}
					else
					{
						aT_CloseBreakingDefense = obj;
						num = 20;
					}
					break;
				}
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_01eb;
				case 22:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_01eb;
				case 9:
					num3 = 1;
					goto IL_0315;
				case 24:
					value = null;
					goto IL_01eb;
				case 8:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0167;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_01eb;
				case 23:
					num = ((value != null) ? 19 : 3);
					break;
				case 17:
					num = ((b > b2) ? 4 : 23);
					break;
				case 13:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_01eb;
				case 15:
					if (value != null)
					{
						goto IL_0167;
					}
					goto IL_0242;
				case 14:
					value = new AT_CloseBreakingDefense();
					num = ((!MemoryPackSerializer.release) ? 22 : 13);
					break;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0263;
				case 12:
					num = ((value != null) ? 8 : 10);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 9 : 21);
					}
					else
					{
						num = 24;
					}
					break;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_CloseBreakingDefense)).OnAfterDeserialize();
						return;
					}
					IL_0263:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 11);
						break;
					}
					goto IL_02aa;
					IL_02aa:
					num = 15;
					break;
					IL_01eb:
					num = 6;
					break;
					IL_0315:
					num2 = num3;
					num = 2;
					break;
					IL_0242:
					num = 14;
					break;
					IL_0167:
					num = 16;
					break;
				}
			}
		}
	}
}

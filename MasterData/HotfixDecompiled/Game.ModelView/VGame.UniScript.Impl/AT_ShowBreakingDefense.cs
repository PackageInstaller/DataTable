namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("展示破防UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowBreakingDefense : SimpleTask, IMemoryPackable<AT_ShowBreakingDefense>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowBreakingDefenseFormatter : MemoryPackFormatter<AT_ShowBreakingDefense>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowBreakingDefense value)
			{
				AT_ShowBreakingDefense.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowBreakingDefense value)
			{
				AT_ShowBreakingDefense.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("breakingDefenseType")]
		[MemoryPackOrder(0)]
		public BreakingDefenseType breakingDefenseType;

		[fsSerializeAs("MaxDuration")]
		[MemoryPackOrder(1)]
		public float MaxDuration = 1908845755;

		static AT_ShowBreakingDefense()
		{
			AT_ShowBreakingDefense.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_751_default;
			__obf_state_751_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowBreakingDefense[]>)(new ArrayFormatter<AT_ShowBreakingDefense>()));
				goto IL_00b1;
			__obf_state_751_4:
				if (!MemoryPackFormatterProvider.IsRegistered<BreakingDefenseType>())
				{
					goto __obf_state_751_0;
				}
				return;
			__obf_state_751_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowBreakingDefense[]>())
				{
					goto __obf_state_751_3;
				}
				goto IL_00b1;
			__obf_state_751_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowBreakingDefense>)(new AT_ShowBreakingDefenseFormatter()));
				goto IL_00a6;
			__obf_state_751_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowBreakingDefense>())
				{
					goto __obf_state_751_2;
				}
				goto IL_00a6;
			__obf_state_751_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BreakingDefenseType>)(new UnmanagedFormatter<BreakingDefenseType>()));
					return;
				}
			IL_00b1:
				goto __obf_state_751_4;
			IL_00a6:
				goto __obf_state_751_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowBreakingDefense? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.breakingDefenseType, in value.MaxDuration);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowBreakingDefense? value)
		{
			int num = 28;
			byte b = default;
			BreakingDefenseType breakingDefenseType = default;
			float maxDuration = default;
			bool isUserDisabled = default;
			byte b2 = default;
			AT_ShowBreakingDefense aT_ShowBreakingDefense = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0165;
				case 0:
					value.breakingDefenseType = breakingDefenseType;
					goto IL_03b2;
				case 9:
					value.MaxDuration = maxDuration;
					goto IL_011b;
				case 13:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_034b;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_010f;
				case 11:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_011b;
				case 2:
					num = ((b <= b2) ? 24 : 31);
					break;
				case 5:
					value = null;
					goto IL_011b;
				case 15:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_01f9;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maxDuration)));
					_ = 3;
					goto IL_010f;
				case 4:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_011b;
				case 16:
					if (value == null)
					{
						goto IL_038b;
					}
					goto IL_03be;
				case 32:
					value.breakingDefenseType = breakingDefenseType;
					goto IL_01f9;
				case 8:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03b2;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, BreakingDefenseType, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(BreakingDefenseType*)((UIntPtr)(&breakingDefenseType)), out *(float*)((UIntPtr)(&maxDuration)));
					goto IL_038b;
				case 19:
					isUserDisabled = value._isUserDisabled;
					breakingDefenseType = value.breakingDefenseType;
					maxDuration = value.MaxDuration;
					goto IL_0150;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_0165;
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.breakingDefenseType = breakingDefenseType;
					value.MaxDuration = maxDuration;
					goto IL_011b;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<BreakingDefenseType>(out *(BreakingDefenseType*)((UIntPtr)(&breakingDefenseType)));
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_010f;
				case 10:
				{
					AT_ShowBreakingDefense? obj = value;
					if (obj == null)
					{
						aT_ShowBreakingDefense = obj;
						num = 29;
					}
					else
					{
						aT_ShowBreakingDefense = obj;
						num = 14;
					}
					break;
				}
				case 25:
					num = ((value != null) ? 12 : 17);
					break;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_034b;
				case 6:
					value = new AT_ShowBreakingDefense();
					num = (MemoryPackSerializer.release ? 26 : 13);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 20;
					}
					else
					{
						num = 5;
					}
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maxDuration)));
					if (b != 3)
					{
					}
					goto IL_010f;
				case 24:
					num = ((value == null) ? 33 : 19);
					break;
				case 29:
					return;
				case 12:
					isUserDisabled = value._isUserDisabled;
					breakingDefenseType = value.breakingDefenseType;
					maxDuration = value.MaxDuration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<BreakingDefenseType>(out *(BreakingDefenseType*)((UIntPtr)(&breakingDefenseType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maxDuration)));
					goto IL_03be;
				case 30:
					value.MaxDuration = maxDuration;
					goto IL_011b;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<BreakingDefenseType>(out *(BreakingDefenseType*)((UIntPtr)(&breakingDefenseType)));
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_010f;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 25 : 2);
					break;
				case 33:
					isUserDisabled = (byte)(0) != 0;
					breakingDefenseType = (BreakingDefenseType)(0);
					maxDuration = 1913848805;
					goto IL_0150;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowBreakingDefense)), ((b2)), ((b)));
					goto IL_011b;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_010f;
				case 14:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowBreakingDefense)).OnAfterDeserialize();
						return;
					}
					IL_0165:
					num = 15;
					break;
					IL_03be:
					num = 22;
					break;
					IL_038b:
					num = 6;
					break;
					IL_034b:
					num = 8;
					break;
					IL_01f9:
					num = 4;
					break;
					IL_011b:
					num = 10;
					break;
					IL_03b2:
					num = 11;
					break;
					IL_0150:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 7);
						break;
					}
					goto IL_010f;
					IL_010f:
					num = 16;
					break;
				}
			}
		}
	}
}

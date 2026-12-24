namespace VGame.UniScript.Impl
{
	[Name("自身角色模型出现", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowSelf : SimpleTask, IMemoryPackable<AT_ShowSelf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ShowSelfFormatter : MemoryPackFormatter<AT_ShowSelf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowSelf value)
			{
				AT_ShowSelf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowSelf value)
			{
				AT_ShowSelf.Deserialize(ref reader, ref value);
			}
		}

		static AT_ShowSelf()
		{
			AT_ShowSelf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2308_default;
			__obf_state_2308_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowSelf>)(new AT_ShowSelfFormatter()));
				goto IL_001e;
			__obf_state_2308_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowSelf[]>)(new ArrayFormatter<AT_ShowSelf>()));
				return;
			__obf_state_2308_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowSelf[]>())
				{
					goto __obf_state_2308_0;
				}
				return;
			__obf_state_2308_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowSelf>())
					{
						goto __obf_state_2308_2;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_2308_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowSelf? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowSelf? value)
		{
			int num = 19;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			AT_ShowSelf aT_ShowSelf = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					return;
				case 1:
					if (value == null)
					{
						goto IL_009f;
					}
					goto IL_030a;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_02f0;
				case 6:
					num2 = 1;
					goto IL_0315;
				case 23:
					num2 = 1;
					goto IL_0315;
				case 0:
					num = ((value != null) ? 15 : 20);
					break;
				case 2:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_02f0;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowSelf)), ((b)), ((b2)));
					goto IL_02f0;
				case 24:
					num = ((b2 <= b) ? 5 : 13);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 6 : 23);
					}
					else
					{
						num = 22;
					}
					break;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_02f0;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
					}
					goto IL_0075;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0075;
				case 18:
					isUserDisabled = value._isUserDisabled;
					goto IL_011d;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_009f;
				case 8:
				{
					AT_ShowSelf? obj = value;
					if (obj == null)
					{
						aT_ShowSelf = obj;
						num = 10;
					}
					else
					{
						aT_ShowSelf = obj;
						num = 14;
					}
					break;
				}
				case 9:
					isUserDisabled = (byte)(0) != 0;
					goto IL_011d;
				case 4:
					b = (byte)num3;
					num = ((b2 != b) ? 24 : 0);
					break;
				case 22:
					value = null;
					goto IL_02f0;
				case 3:
					value = new AT_ShowSelf();
					num = (MemoryPackSerializer.release ? 2 : 16);
					break;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_02f0;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_02f0;
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_030a;
				case 5:
					num = ((value != null) ? 18 : 9);
					break;
				case 14:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowSelf)).OnAfterDeserialize();
						return;
					}
					IL_009f:
					num = 3;
					break;
					IL_0315:
					num3 = num2;
					num = 4;
					break;
					IL_02f0:
					num = 8;
					break;
					IL_011d:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 11);
						break;
					}
					goto IL_0075;
					IL_0075:
					num = 1;
					break;
					IL_030a:
					num = 21;
					break;
				}
			}
		}
	}
}

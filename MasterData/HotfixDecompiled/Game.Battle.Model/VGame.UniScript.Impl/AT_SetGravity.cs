namespace VGame.UniScript.Impl
{
	[Name("设置重力", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetGravity : SimpleTask, IMemoryPackable<AT_SetGravity>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetGravityFormatter : MemoryPackFormatter<AT_SetGravity>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetGravity value)
			{
				AT_SetGravity.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetGravity value)
			{
				AT_SetGravity.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("restoreGravity")]
		[MemoryPackOrder(0)]
		public bool restoreGravity;

		[fsSerializeAs("gravity")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Description("填负数", "")]
		public FP gravity;

		public override bool PreSample => (byte)(1) != 0;

		static AT_SetGravity()
		{
			AT_SetGravity.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2298_default;
			__obf_state_2298_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetGravity[]>)(new ArrayFormatter<AT_SetGravity>()));
				return;
			__obf_state_2298_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetGravity>)(new AT_SetGravityFormatter()));
				goto IL_002f;
			__obf_state_2298_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetGravity>())
				{
					goto __obf_state_2298_1;
				}
				goto IL_002f;
			__obf_state_2298_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetGravity[]>())
					{
						goto __obf_state_2298_3;
					}
					return;
				}
			IL_002f:
				goto __obf_state_2298_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetGravity? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.restoreGravity, in value.gravity);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetGravity? value)
		{
			int num = 25;
			bool isUserDisabled = default;
			bool flag = default;
			FP fP = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			AT_SetGravity aT_SetGravity = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					fP = default;
					goto IL_0414;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 3;
					goto IL_017f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 16;
					}
					else
					{
						num = 14;
					}
					break;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetGravity)), ((b2)), ((b)));
					goto IL_0408;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0515;
				case 6:
					isUserDisabled = value._isUserDisabled;
					flag = value.restoreGravity;
					fP = value.gravity;
					goto IL_0414;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_017f;
				case 4:
					num = ((b <= b2) ? 18 : 26);
					break;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_009c;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_017f;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
					}
					goto IL_017f;
				case 34:
					num = ((value == null) ? 33 : 0);
					break;
				case 18:
					num = ((value == null) ? 10 : 6);
					break;
				case 16:
					b2 = (byte)num2;
					num = ((b == b2) ? 34 : 4);
					break;
				case 0:
					isUserDisabled = value._isUserDisabled;
					flag = value.restoreGravity;
					fP = value.gravity;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_027f;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, FP>(out isUserDisabled, out flag, out fP);
					goto IL_03c3;
				case 15:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0468;
				case 11:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0328;
				case 32:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0408;
				case 19:
					if (value != null)
					{
						goto IL_027f;
					}
					goto IL_03c3;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_009c;
				case 17:
					value = new AT_SetGravity();
					num = (MemoryPackSerializer.release ? 23 : 27);
					break;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0515;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_017f;
				case 20:
					return;
				case 29:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0408;
				case 12:
				{
					AT_SetGravity? obj = value;
					if (obj == null)
					{
						aT_SetGravity = obj;
						num = 20;
					}
					else
					{
						aT_SetGravity = obj;
						num = 30;
					}
					break;
				}
				case 14:
					value = null;
					goto IL_0408;
				case 13:
					value.restoreGravity = flag;
					goto IL_0468;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_017f;
				case 9:
					value.restoreGravity = flag;
					goto IL_0328;
				case 2:
					value.gravity = fP;
					goto IL_0408;
				case 1:
					value.gravity = fP;
					goto IL_0408;
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.restoreGravity = flag;
					value.gravity = fP;
					goto IL_0408;
				case 30:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetGravity)).OnAfterDeserialize();
						return;
					}
					IL_0408:
					num = 12;
					break;
					IL_009c:
					num = 15;
					break;
					IL_0414:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 3);
						break;
					}
					goto IL_017f;
					IL_0328:
					num = 32;
					break;
					IL_017f:
					num = 19;
					break;
					IL_0468:
					num = 29;
					break;
					IL_03c3:
					num = 17;
					break;
					IL_027f:
					num = 8;
					break;
					IL_0515:
					num = 11;
					break;
				}
			}
		}
	}
}

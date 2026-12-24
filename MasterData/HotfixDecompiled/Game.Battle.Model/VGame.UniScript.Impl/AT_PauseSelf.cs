namespace VGame.UniScript.Impl
{
	[Name("自身角色逻辑暂停", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PauseSelf : SimpleTask, IMemoryPackable<AT_PauseSelf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_PauseSelfFormatter : MemoryPackFormatter<AT_PauseSelf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PauseSelf value)
			{
				AT_PauseSelf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PauseSelf value)
			{
				AT_PauseSelf.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bForce")]
		[MemoryPackOrder(0)]
		public bool bForce;

		static AT_PauseSelf()
		{
			AT_PauseSelf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2286_default;
			__obf_state_2286_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PauseSelf>)(new AT_PauseSelfFormatter()));
				goto IL_0074;
			__obf_state_2286_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PauseSelf[]>())
				{
					goto __obf_state_2286_1;
				}
				return;
			__obf_state_2286_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PauseSelf>())
				{
					goto __obf_state_2286_3;
				}
				goto IL_0074;
			__obf_state_2286_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PauseSelf[]>)(new ArrayFormatter<AT_PauseSelf>()));
					return;
				}
			IL_0074:
				goto __obf_state_2286_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PauseSelf? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bForce);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PauseSelf? value)
		{
			int num = 12;
			byte b2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			AT_PauseSelf aT_PauseSelf = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					if ((1) <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0304;
				case 28:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_01aa;
				case 25:
					value = null;
					goto IL_03ce;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 23;
						break;
					}
					goto IL_021d;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_0304;
				case 17:
					return;
				case 5:
					value.bForce = flag;
					goto IL_03ce;
				case 22:
					if (2 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_03ce;
				case 21:
				{
					AT_PauseSelf? obj = value;
					if (obj == null)
					{
						aT_PauseSelf = obj;
						num = 17;
					}
					else
					{
						aT_PauseSelf = obj;
						num = 1;
					}
					break;
				}
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 2;
					goto IL_0211;
				case 7:
					if (2 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_03ce;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 25;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 16;
					break;
				case 0:
					num = ((value != null) ? 8 : 2);
					break;
				case 26:
					num = ((b2 <= b) ? 11 : 6);
					break;
				case 16:
					b = (byte)num2;
					num = ((b2 == b) ? 0 : 26);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b2 != 2)
					{
					}
					goto IL_0211;
				case 14:
					value.bForce = flag;
					goto IL_03ce;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 19;
						break;
					}
					goto IL_0211;
				case 11:
					num = ((value != null) ? 15 : 28);
					break;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_021d;
				case 18:
					value = new AT_PauseSelf();
					num = ((!MemoryPackSerializer.release) ? 24 : 10);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 3;
						break;
					}
					goto IL_0211;
				case 15:
					isUserDisabled = value._isUserDisabled;
					flag = value.bForce;
					goto IL_01aa;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PauseSelf)), ((b)), ((b2)));
					goto IL_03ce;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.bForce = flag;
					goto IL_03ce;
				case 4:
					if (value != null)
					{
						goto IL_0251;
					}
					goto IL_02b3;
				case 8:
					isUserDisabled = value._isUserDisabled;
					flag = value.bForce;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0251;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out flag);
					goto IL_02b3;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PauseSelf)).OnAfterDeserialize();
						return;
					}
					IL_0251:
					num = 9;
					break;
					IL_02b3:
					num = 18;
					break;
					IL_03ce:
					num = 21;
					break;
					IL_021d:
					num = 7;
					break;
					IL_01aa:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 27);
						break;
					}
					goto IL_0211;
					IL_0211:
					num = 4;
					break;
					IL_0304:
					num = 22;
					break;
				}
			}
		}
	}
}

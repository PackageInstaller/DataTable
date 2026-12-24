namespace VGame.UniScript.Impl
{
	[Name("进入单局", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_EnterBattle : SimpleTask, IMemoryPackable<AT_EnterBattle>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_EnterBattleFormatter : MemoryPackFormatter<AT_EnterBattle>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_EnterBattle value)
			{
				AT_EnterBattle.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_EnterBattle value)
			{
				AT_EnterBattle.Deserialize(ref reader, ref value);
			}
		}

		static AT_EnterBattle()
		{
			AT_EnterBattle.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_EnterBattle[]>)(new ArrayFormatter<AT_EnterBattle>()));
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_EnterBattle[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_EnterBattle>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_EnterBattle>)(new AT_EnterBattleFormatter()));
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_EnterBattle? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_EnterBattle? value)
		{
			int num = 11;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			AT_EnterBattle aT_EnterBattle = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ae;
				case 13:
					num = ((value != null) ? 0 : 24);
					break;
				case 19:
					value = new AT_EnterBattle();
					num = (MemoryPackSerializer.release ? 17 : 5);
					break;
				case 18:
					num3 = 1;
					goto IL_0336;
				case 0:
					isUserDisabled = value._isUserDisabled;
					goto IL_02c4;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_EnterBattle)), ((b2)), ((b)));
					goto IL_00ae;
				case 12:
					if (value != null)
					{
						goto IL_00f1;
					}
					goto IL_0274;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_00ae;
				case 17:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_00ae;
				case 16:
					return;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ae;
				case 9:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0336;
				case 22:
				{
					AT_EnterBattle? obj = value;
					if (obj == null)
					{
						aT_EnterBattle = obj;
						num = 16;
					}
					else
					{
						aT_EnterBattle = obj;
						num = 4;
					}
					break;
				}
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_00c4;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_00c4;
				case 8:
					num = ((value == null) ? 15 : 2);
					break;
				case 2:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00f1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 18 : 9);
					}
					else
					{
						num = 7;
					}
					break;
				case 7:
					value = null;
					goto IL_00ae;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					goto IL_02c4;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 8 : 6);
					break;
				case 6:
					num = ((b <= b2) ? 13 : 1);
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ae;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0274;
				case 4:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_EnterBattle)).OnAfterDeserialize();
						return;
					}
					IL_00f1:
					num = 14;
					break;
					IL_0274:
					num = 19;
					break;
					IL_02c4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 21);
						break;
					}
					goto IL_00c4;
					IL_00ae:
					num = 22;
					break;
					IL_00c4:
					num = 12;
					break;
					IL_0336:
					num2 = num3;
					num = 10;
					break;
				}
			}
		}
	}
}

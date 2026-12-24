namespace VGame.UniScript.Impl
{
	[Name("推击敌人", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PushEnemy : SimpleTask, IMemoryPackable<AT_PushEnemy>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_PushEnemyFormatter : MemoryPackFormatter<AT_PushEnemy>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PushEnemy value)
			{
				AT_PushEnemy.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PushEnemy value)
			{
				AT_PushEnemy.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pxz")]
		[MemoryPackOrder(1)]
		public FP powerXz;

		[fsSerializeAs("py")]
		[MemoryPackOrder(2)]
		public FP powerY;

		[fsSerializeAs("f")]
		[MemoryPackOrder(3)]
		public FP friction;

		static AT_PushEnemy()
		{
			AT_PushEnemy.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2288_default;
			__obf_state_2288_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PushEnemy[]>())
				{
					goto __obf_state_2288_1;
				}
				return;
			__obf_state_2288_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PushEnemy>())
				{
					goto __obf_state_2288_3;
				}
				goto IL_002c;
			__obf_state_2288_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PushEnemy[]>)(new ArrayFormatter<AT_PushEnemy>()));
				return;
			__obf_state_2288_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PushEnemy>)(new AT_PushEnemyFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_2288_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PushEnemy? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.powerXz, in value.powerY, in value.friction);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PushEnemy? value)
		{
			int num = 14;
			FP fP = default;
			FP fP2 = default;
			byte b = default;
			bool isUserDisabled = default;
			FP fP3 = default;
			AT_PushEnemy aT_PushEnemy = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 33:
					value.powerXz = fP;
					goto IL_0655;
				case 9:
					value.powerY = fP2;
					goto IL_0607;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_04e3;
				case 36:
					value._isUserDisabled = isUserDisabled;
					value.powerXz = fP;
					value.powerY = fP2;
					value.friction = fP3;
					goto IL_025b;
				case 16:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_068a;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 4)
					{
					}
					goto IL_040c;
				case 37:
					if (value != null)
					{
						goto IL_0121;
					}
					goto IL_047d;
				case 31:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_068a;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_040c;
				case 22:
					value = null;
					goto IL_025b;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_040c;
				case 20:
				{
					AT_PushEnemy? obj = value;
					if (obj == null)
					{
						aT_PushEnemy = obj;
						num = 4;
					}
					else
					{
						aT_PushEnemy = obj;
						num = 26;
					}
					break;
				}
				case 25:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03cb;
				case 8:
					num = ((b <= b2) ? 40 : 2);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_040c;
				case 42:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_039b;
				case 35:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_025b;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_040c;
				case 13:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0607;
				case 5:
					isUserDisabled = value._isUserDisabled;
					fP = value.powerXz;
					fP2 = value.powerY;
					fP3 = value.friction;
					goto IL_02cb;
				case 4:
					return;
				case 38:
					value._isUserDisabled = isUserDisabled;
					goto IL_04e3;
				case 40:
					num = ((value != null) ? 5 : 29);
					break;
				case 15:
					num = ((value == null) ? 32 : 18);
					break;
				case 10:
					value.friction = fP3;
					goto IL_025b;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_040c;
				case 28:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0655;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_040c;
				case 18:
					isUserDisabled = value._isUserDisabled;
					fP = value.powerXz;
					fP2 = value.powerY;
					fP3 = value.friction;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					goto IL_0121;
				case 30:
					b2 = (byte)num2;
					num = ((b != b2) ? 8 : 15);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP, FP, FP>(out isUserDisabled, out fP, out fP2, out fP3);
					goto IL_047d;
				case 24:
					value.powerXz = fP;
					goto IL_03cb;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_040c;
				case 1:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_025b;
				case 0:
					value.friction = fP3;
					goto IL_025b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 16 : 31);
					}
					else
					{
						num = 22;
					}
					break;
				case 17:
					value = new AT_PushEnemy();
					num = ((!MemoryPackSerializer.release) ? 19 : 42);
					break;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PushEnemy)), ((b2)), ((b)));
					goto IL_025b;
				case 27:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_02e2;
				case 34:
					value.powerY = fP2;
					goto IL_02e2;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_039b;
				case 29:
					isUserDisabled = (byte)(0) != 0;
					fP = default;
					fP2 = default;
					fP3 = default;
					goto IL_02cb;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PushEnemy)).OnAfterDeserialize();
						return;
					}
					IL_02e2:
					num = 35;
					break;
					IL_025b:
					num = 20;
					break;
					IL_0655:
					num = 13;
					break;
					IL_03cb:
					num = 27;
					break;
					IL_04e3:
					num = 28;
					break;
					IL_0607:
					num = 1;
					break;
					IL_02cb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 21);
						break;
					}
					goto IL_040c;
					IL_0121:
					num = 36;
					break;
					IL_047d:
					num = 17;
					break;
					IL_040c:
					num = 37;
					break;
					IL_068a:
					num2 = num3;
					num = 30;
					break;
					IL_039b:
					num = 25;
					break;
				}
			}
		}
	}
}

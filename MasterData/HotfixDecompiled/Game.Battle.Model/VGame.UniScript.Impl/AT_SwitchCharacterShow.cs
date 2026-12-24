namespace VGame.UniScript.Impl
{
	[Name("角色显隐开关", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchCharacterShow : SimpleTask, IMemoryPackable<AT_SwitchCharacterShow>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SwitchCharacterShowFormatter : MemoryPackFormatter<AT_SwitchCharacterShow>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchCharacterShow value)
			{
				AT_SwitchCharacterShow.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchCharacterShow value)
			{
				AT_SwitchCharacterShow.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bOpen")]
		[MemoryPackOrder(0)]
		public bool bOpen;

		[fsSerializeAs("bMyTeam")]
		[MemoryPackOrder(1)]
		public bool bMyTeam;

		[fsSerializeAs("bIgnoreEff")]
		[MemoryPackOrder(2)]
		public bool bIgnoreEff;

		[fsSerializeAs("bIncludeOwner")]
		[MemoryPackOrder(3)]
		public bool bIncludeOwner;

		static AT_SwitchCharacterShow()
		{
			AT_SwitchCharacterShow.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2311_default;
			__obf_state_2311_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchCharacterShow[]>)(new ArrayFormatter<AT_SwitchCharacterShow>()));
				return;
			__obf_state_2311_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchCharacterShow>)(new AT_SwitchCharacterShowFormatter()));
				goto IL_001e;
			__obf_state_2311_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchCharacterShow[]>())
				{
					goto __obf_state_2311_3;
				}
				return;
			__obf_state_2311_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchCharacterShow>())
					{
						goto __obf_state_2311_2;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_2311_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchCharacterShow? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bOpen, in value.bMyTeam, in value.bIgnoreEff, in value.bIncludeOwner);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchCharacterShow? value)
		{
			int num = 10;
			byte b = default;
			bool flag = default;
			bool flag2 = default;
			bool isUserDisabled = default;
			bool flag3 = default;
			bool flag4 = default;
			int num2 = default;
			byte b2 = default;
			AT_SwitchCharacterShow aT_SwitchCharacterShow = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_012e;
				case 31:
					value = null;
					goto IL_033a;
				case 3:
					value.bIncludeOwner = flag;
					goto IL_033a;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_064e;
				case 11:
					return;
				case 5:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_046f;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_064e;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0498;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_064e;
				case 43:
					value.bIgnoreEff = flag3;
					goto IL_065a;
				case 17:
					isUserDisabled = value._isUserDisabled;
					flag4 = value.bOpen;
					flag2 = value.bMyTeam;
					flag3 = value.bIgnoreEff;
					flag = value.bIncludeOwner;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0122;
				case 37:
					value.bIgnoreEff = flag3;
					goto IL_06c3;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_01a7;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_064e;
				case 35:
					num = ((value != null) ? 17 : 28);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 31;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 30;
					break;
				case 45:
					num = ((value != null) ? 40 : 24);
					break;
				case 46:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0642;
				case 4:
					num = ((b <= b2) ? 45 : 21);
					break;
				case 41:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_033a;
				case 7:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_070e;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 29;
						break;
					}
					goto IL_064e;
				case 25:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0498;
				case 18:
					value.bOpen = flag4;
					goto IL_046f;
				case 22:
					if (value != null)
					{
						goto IL_0122;
					}
					goto IL_071a;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 5;
					goto IL_064e;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool, bool>(out isUserDisabled, out flag4, out flag2, out flag3, out flag);
					goto IL_071a;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_064e;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_064e;
				case 0:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_033a;
				case 8:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_06c3;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0642;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchCharacterShow)), ((b2)), ((b)));
					goto IL_033a;
				case 26:
				{
					AT_SwitchCharacterShow? obj = value;
					if (obj == null)
					{
						aT_SwitchCharacterShow = obj;
						num = 11;
					}
					else
					{
						aT_SwitchCharacterShow = obj;
						num = 23;
					}
					break;
				}
				case 30:
					b2 = (byte)num2;
					num = ((b == b2) ? 35 : 4);
					break;
				case 9:
					value = new AT_SwitchCharacterShow();
					num = (MemoryPackSerializer.release ? 46 : 25);
					break;
				case 12:
					value._isUserDisabled = isUserDisabled;
					value.bOpen = flag4;
					value.bMyTeam = flag2;
					value.bIgnoreEff = flag3;
					value.bIncludeOwner = flag;
					goto IL_033a;
				case 40:
					isUserDisabled = value._isUserDisabled;
					flag4 = value.bOpen;
					flag2 = value.bMyTeam;
					flag3 = value.bIgnoreEff;
					flag = value.bIncludeOwner;
					goto IL_01a7;
				case 33:
					value.bMyTeam = flag2;
					goto IL_057b;
				case 38:
					value.bOpen = flag4;
					goto IL_070e;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_064e;
				case 44:
					value.bMyTeam = flag2;
					goto IL_012e;
				case 6:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_057b;
				case 1:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_065a;
				case 13:
					value.bIncludeOwner = flag;
					goto IL_033a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 5)
					{
					}
					goto IL_064e;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchCharacterShow)).OnAfterDeserialize();
						return;
					}
					IL_0498:
					num = 7;
					break;
					IL_033a:
					num = 26;
					break;
					IL_057b:
					num = 8;
					break;
					IL_046f:
					num = 42;
					break;
					IL_01a7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 2);
						break;
					}
					goto IL_064e;
					IL_012e:
					num = 1;
					break;
					IL_064e:
					num = 22;
					break;
					IL_071a:
					num = 9;
					break;
					IL_06c3:
					num = 0;
					break;
					IL_070e:
					num = 6;
					break;
					IL_0122:
					num = 12;
					break;
					IL_065a:
					num = 41;
					break;
					IL_0642:
					num = 5;
					break;
				}
			}
		}
	}
}

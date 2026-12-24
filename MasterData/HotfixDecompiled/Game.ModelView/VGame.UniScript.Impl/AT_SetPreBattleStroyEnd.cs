namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置战前剧情结束", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetPreBattleStroyEnd : SimpleTask, IMemoryPackable<AT_SetPreBattleStroyEnd>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SetPreBattleStroyEndFormatter : MemoryPackFormatter<AT_SetPreBattleStroyEnd>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPreBattleStroyEnd value)
			{
				AT_SetPreBattleStroyEnd.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetPreBattleStroyEnd value)
			{
				AT_SetPreBattleStroyEnd.Deserialize(ref reader, ref value);
			}
		}

		static AT_SetPreBattleStroyEnd()
		{
			AT_SetPreBattleStroyEnd.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_749_default;
			__obf_state_749_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPreBattleStroyEnd>)(new AT_SetPreBattleStroyEndFormatter()));
				goto IL_0037;
			__obf_state_749_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPreBattleStroyEnd[]>())
				{
					goto __obf_state_749_1;
				}
				return;
			__obf_state_749_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPreBattleStroyEnd[]>)(new ArrayFormatter<AT_SetPreBattleStroyEnd>()));
				return;
			__obf_state_749_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPreBattleStroyEnd>())
					{
						goto __obf_state_749_0;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_749_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPreBattleStroyEnd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetPreBattleStroyEnd? value)
		{
			int num = 14;
			byte b = default;
			AT_SetPreBattleStroyEnd aT_SetPreBattleStroyEnd = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 21);
					}
					else
					{
						num = 23;
					}
					break;
				case 12:
				{
					AT_SetPreBattleStroyEnd? obj = value;
					if (obj == null)
					{
						aT_SetPreBattleStroyEnd = obj;
						num = 5;
					}
					else
					{
						aT_SetPreBattleStroyEnd = obj;
						num = 7;
					}
					break;
				}
				case 24:
					value = new AT_SetPreBattleStroyEnd();
					num = ((!MemoryPackSerializer.release) ? 11 : 3);
					break;
				case 10:
					if (value != null)
					{
						goto IL_0120;
					}
					goto IL_0232;
				case 1:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0120;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_025a;
				case 23:
					value = null;
					goto IL_025a;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_025a;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0232;
				case 5:
					return;
				case 3:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_025a;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_025a;
				case 11:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_025a;
				case 20:
					num3 = 1;
					goto IL_031b;
				case 21:
					num3 = 1;
					goto IL_031b;
				case 2:
					num = ((value != null) ? 1 : 18);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0089;
				case 0:
					num = ((b <= b2) ? 8 : 22);
					break;
				case 19:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0310;
				case 13:
					b2 = (byte)num2;
					num = ((b != b2) ? 0 : 2);
					break;
				case 15:
					isUserDisabled = value._isUserDisabled;
					goto IL_0310;
				case 8:
					num = ((value != null) ? 15 : 19);
					break;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetPreBattleStroyEnd)), ((b2)), ((b)));
					goto IL_025a;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0089;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetPreBattleStroyEnd)).OnAfterDeserialize();
						return;
					}
					IL_0310:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 9);
						break;
					}
					goto IL_0089;
					IL_025a:
					num = 12;
					break;
					IL_0120:
					num = 6;
					break;
					IL_0089:
					num = 10;
					break;
					IL_0232:
					num = 24;
					break;
					IL_031b:
					num2 = num3;
					num = 13;
					break;
				}
			}
		}
	}
}

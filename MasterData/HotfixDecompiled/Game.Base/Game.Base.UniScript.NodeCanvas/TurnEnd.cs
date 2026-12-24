namespace Game.Base.UniScript.NodeCanvas
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class TurnEnd : ActionTask, IMemoryPackable<TurnEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TurnEndFormatter : MemoryPackFormatter<TurnEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TurnEnd value)
			{
				TurnEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TurnEnd value)
			{
				TurnEnd.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TurnEnd?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("finishStatus")]
		[MemoryPackOrder(0)]
		public CompactStatus finishStatus = (CompactStatus)(1);

		protected override string info => "TurnEnd.";

		static TurnEnd()
		{
			TurnEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_17_default;
			__obf_state_17_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TurnEnd>)(new TurnEndFormatter()));
				goto IL_009a;
			__obf_state_17_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CompactStatus>())
				{
					goto __obf_state_17_5;
				}
				return;
			__obf_state_17_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompactStatus>)(new UnmanagedFormatter<CompactStatus>()));
				return;
			__obf_state_17_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TurnEnd[]>())
				{
					goto __obf_state_17_4;
				}
				goto IL_0055;
			__obf_state_17_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TurnEnd>())
				{
					goto __obf_state_17_0;
				}
				goto IL_009a;
			__obf_state_17_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TurnEnd[]>)(new ArrayFormatter<TurnEnd>()));
					goto IL_0055;
				}
			IL_009a:
				goto __obf_state_17_3;
			IL_0055:
				goto __obf_state_17_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TurnEnd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.finishStatus);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TurnEnd? value)
		{
			int num = 14;
			bool isUserDisabled = default;
			byte b = default;
			CompactStatus compactStatus = default;
			byte b2 = default;
			int num2 = default;
			TurnEnd turnEnd = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_0157;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_01f8;
				case 13:
					if (value != null)
					{
						goto IL_029a;
					}
					goto IL_02cf;
				case 22:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0087;
				case 16:
					isUserDisabled = (byte)(0) != 0;
					compactStatus = (CompactStatus)(0);
					goto IL_0318;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.finishStatus = compactStatus;
					goto IL_0323;
				case 25:
					value.finishStatus = compactStatus;
					goto IL_0323;
				case 28:
					value = null;
					goto IL_0323;
				case 15:
					num = ((value != null) ? 4 : 16);
					break;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, CompactStatus>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_02cf;
				case 20:
					value.finishStatus = compactStatus;
					goto IL_0323;
				case 9:
					num = ((b > b2) ? 10 : 15);
					break;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_0087;
				case 24:
					isUserDisabled = value._isUserDisabled;
					compactStatus = value.finishStatus;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_029a;
				case 1:
					value = new TurnEnd();
					num = (MemoryPackSerializer.release ? 19 : 22);
					break;
				case 12:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 2);
					break;
				case 2:
					num = ((value != null) ? 24 : 3);
					break;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TurnEnd)), ((b2)), ((b)));
					goto IL_0323;
				case 0:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0323;
				case 6:
					return;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_01f8;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					_ = 2;
					goto IL_01f8;
				case 8:
				{
					TurnEnd? obj = value;
					if (obj == null)
					{
						turnEnd = obj;
						num = 6;
					}
					else
					{
						turnEnd = obj;
						num = 17;
					}
					break;
				}
				case 4:
					isUserDisabled = value._isUserDisabled;
					compactStatus = value.finishStatus;
					goto IL_0318;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 12;
					}
					else
					{
						num = 28;
					}
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0157;
				case 5:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0323;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					if (b != 2)
					{
					}
					goto IL_01f8;
				case 17:
					{
						((Task)(turnEnd)).OnAfterDeserialize();
						return;
					}
					IL_02cf:
					num = 1;
					break;
					IL_029a:
					num = 26;
					break;
					IL_0323:
					num = 8;
					break;
					IL_0318:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 18);
						break;
					}
					goto IL_01f8;
					IL_0157:
					num = 5;
					break;
					IL_01f8:
					num = 13;
					break;
					IL_0087:
					num = 0;
					break;
				}
			}
		}
	}
}

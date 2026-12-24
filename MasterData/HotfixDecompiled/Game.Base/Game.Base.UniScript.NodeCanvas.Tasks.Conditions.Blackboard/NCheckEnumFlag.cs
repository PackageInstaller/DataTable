namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Blackboard
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class NCheckEnumFlag : ConditionTask, IMemoryPackable<NCheckEnumFlag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NCheckEnumFlagFormatter : MemoryPackFormatter<NCheckEnumFlag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NCheckEnumFlag value)
			{
				NCheckEnumFlag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NCheckEnumFlag value)
			{
				NCheckEnumFlag.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(NCheckEnumFlag?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[RequiredField]
		public readonly BBObjectParameter Variable = new BBObjectParameter(typeof(Enum));

		public readonly BBObjectParameter Flag = new BBObjectParameter(typeof(Enum));

		protected override string info => $"{Variable} has {Flag} flag";

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Enum)((BBObjectParameter)(Variable)).value).HasFlag((Enum)((BBObjectParameter)(Flag)).value);
			}
			TraceRt.E0((393756228));
			goto IL_0040;
		}

		static NCheckEnumFlag()
		{
			NCheckEnumFlag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_30_default;
			__obf_state_30_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NCheckEnumFlag>)(new NCheckEnumFlagFormatter()));
				goto IL_0047;
			__obf_state_30_default:
				if (!MemoryPackFormatterProvider.IsRegistered<NCheckEnumFlag>())
				{
					goto __obf_state_30_0;
				}
				goto IL_0047;
			__obf_state_30_2:
				if (!MemoryPackFormatterProvider.IsRegistered<NCheckEnumFlag[]>())
				{
					goto __obf_state_30_1;
				}
				return;
			__obf_state_30_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NCheckEnumFlag[]>)(new ArrayFormatter<NCheckEnumFlag>()));
					return;
				}
			IL_0047:
				goto __obf_state_30_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NCheckEnumFlag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NCheckEnumFlag? value)
		{
			int num = 16;
			bool invert = default;
			byte b = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num2 = default;
			NCheckEnumFlag nCheckEnumFlag = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_022f;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_0386;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_022f;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_022f;
				case 28:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_0093;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_022f;
				case 27:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0386;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_037a;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_01dd;
				case 22:
					return;
				case 14:
					num = ((b > b2) ? 19 : 17);
					break;
				case 10:
					value = new NCheckEnumFlag();
					num = ((!MemoryPackSerializer.release) ? 27 : 0);
					break;
				case 6:
					value = null;
					goto IL_037a;
				case 1:
					b2 = (byte)num2;
					num = ((b != b2) ? 14 : 7);
					break;
				case 8:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_01d5;
				case 5:
					value.Invert = invert;
					goto IL_037a;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 6;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 1;
					break;
				case 21:
					if (value != null)
					{
						goto IL_0093;
					}
					goto IL_01dd;
				case 0:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_03cf;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NCheckEnumFlag)), ((b2)), ((b)));
					goto IL_037a;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_01d5;
				case 3:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_037a;
				case 17:
					num = ((value != null) ? 8 : 15);
					break;
				case 9:
				{
					NCheckEnumFlag? obj = value;
					if (obj == null)
					{
						nCheckEnumFlag = obj;
						num = 22;
					}
					else
					{
						nCheckEnumFlag = obj;
						num = 2;
					}
					break;
				}
				case 7:
					num = ((value == null) ? 4 : 28);
					break;
				case 11:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_037a;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_03cf;
				case 20:
					value.Invert = invert;
					goto IL_037a;
				case 2:
					{
						((Task)(nCheckEnumFlag)).OnAfterDeserialize();
						return;
					}
					IL_0093:
					num = 25;
					break;
					IL_022f:
					num = 21;
					break;
					IL_03cf:
					num = 11;
					break;
					IL_01dd:
					num = 10;
					break;
					IL_037a:
					num = 9;
					break;
					IL_01d5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 12);
						break;
					}
					goto IL_022f;
					IL_0386:
					num = 3;
					break;
				}
			}
		}
	}
}

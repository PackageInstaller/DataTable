namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("触发UI事件", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_DispatchUIEvent : SimpleTask, IMemoryPackable<AT_DispatchUIEvent>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_DispatchUIEventFormatter : MemoryPackFormatter<AT_DispatchUIEvent>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DispatchUIEvent value)
			{
				AT_DispatchUIEvent.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_DispatchUIEvent value)
			{
				AT_DispatchUIEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[MemoryPackOrder(0)]
		public EUIEvent eventName;

		static AT_DispatchUIEvent()
		{
			AT_DispatchUIEvent.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_726_default;
			__obf_state_726_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DispatchUIEvent>)(new AT_DispatchUIEventFormatter()));
				goto IL_0050;
			__obf_state_726_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DispatchUIEvent[]>)(new ArrayFormatter<AT_DispatchUIEvent>()));
				goto IL_00b1;
			__obf_state_726_4:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DispatchUIEvent[]>())
				{
					goto __obf_state_726_3;
				}
				goto IL_00b1;
			__obf_state_726_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EUIEvent>())
				{
					goto __obf_state_726_2;
				}
				return;
			__obf_state_726_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DispatchUIEvent>())
				{
					goto __obf_state_726_1;
				}
				goto IL_0050;
			__obf_state_726_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EUIEvent>)(new UnmanagedFormatter<EUIEvent>()));
					return;
				}
			IL_00b1:
				goto __obf_state_726_0;
			IL_0050:
				goto __obf_state_726_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DispatchUIEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.eventName);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_DispatchUIEvent? value)
		{
			int num = 9;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			EUIEvent eUIEvent = default;
			AT_DispatchUIEvent aT_DispatchUIEvent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_DispatchUIEvent)), ((b2)), ((b)));
					goto IL_02ab;
				case 6:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0135;
				case 3:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_02ab;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EUIEvent>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(EUIEvent*)((UIntPtr)(&eUIEvent)));
					goto IL_00fa;
				case 28:
					isUserDisabled = value._isUserDisabled;
					eUIEvent = value.eventName;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EUIEvent>(out *(EUIEvent*)((UIntPtr)(&eUIEvent)));
					goto IL_0292;
				case 27:
					if (value == null)
					{
						goto IL_00fa;
					}
					goto IL_0292;
				case 4:
					num = ((value != null) ? 28 : 18);
					break;
				case 5:
				{
					AT_DispatchUIEvent? obj = value;
					if (obj == null)
					{
						aT_DispatchUIEvent = obj;
						num = 17;
					}
					else
					{
						aT_DispatchUIEvent = obj;
						num = 16;
					}
					break;
				}
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 24;
					}
					else
					{
						num = 1;
					}
					break;
				case 11:
					value.eventName = eUIEvent;
					goto IL_02ab;
				case 19:
					num = ((b > b2) ? 10 : 8);
					break;
				case 1:
					value = null;
					goto IL_02ab;
				case 26:
					value = new AT_DispatchUIEvent();
					num = ((!MemoryPackSerializer.release) ? 6 : 21);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EUIEvent>(out *(EUIEvent*)((UIntPtr)(&eUIEvent)));
					_ = 2;
					goto IL_01ee;
				case 24:
					b2 = (byte)num2;
					num = ((b == b2) ? 4 : 19);
					break;
				case 21:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_015f;
				case 17:
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EUIEvent>(out *(EUIEvent*)((UIntPtr)(&eUIEvent)));
					if (b != 2)
					{
					}
					goto IL_01ee;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_015f;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_0135;
				case 0:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_02ab;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_01ee;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_01ee;
				case 22:
					isUserDisabled = value._isUserDisabled;
					eUIEvent = value.eventName;
					goto IL_030e;
				case 7:
					value.eventName = eUIEvent;
					goto IL_02ab;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.eventName = eUIEvent;
					goto IL_02ab;
				case 8:
					num = ((value == null) ? 23 : 22);
					break;
				case 23:
					isUserDisabled = (byte)(0) != 0;
					eUIEvent = (EUIEvent)(0);
					goto IL_030e;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_DispatchUIEvent)).OnAfterDeserialize();
						return;
					}
					IL_030e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 25);
						break;
					}
					goto IL_01ee;
					IL_0292:
					num = 14;
					break;
					IL_00fa:
					num = 26;
					break;
					IL_015f:
					num = 3;
					break;
					IL_01ee:
					num = 27;
					break;
					IL_02ab:
					num = 5;
					break;
					IL_0135:
					num = 0;
					break;
				}
			}
		}
	}
}

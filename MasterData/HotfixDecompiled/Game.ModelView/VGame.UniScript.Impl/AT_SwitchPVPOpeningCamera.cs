namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("切换 PVP 开场双镜头", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchPVPOpeningCamera : SimpleTask, IMemoryPackable<AT_SwitchPVPOpeningCamera>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SwitchPVPOpeningCameraFormatter : MemoryPackFormatter<AT_SwitchPVPOpeningCamera>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchPVPOpeningCamera value)
			{
				AT_SwitchPVPOpeningCamera.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchPVPOpeningCamera value)
			{
				AT_SwitchPVPOpeningCamera.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bEnable")]
		[MemoryPackOrder(0)]
		public bool bEnable;

		static AT_SwitchPVPOpeningCamera()
		{
			AT_SwitchPVPOpeningCamera.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_762_default;
			__obf_state_762_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchPVPOpeningCamera>)(new AT_SwitchPVPOpeningCameraFormatter()));
				goto IL_0026;
			__obf_state_762_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchPVPOpeningCamera>())
				{
					goto __obf_state_762_2;
				}
				goto IL_0026;
			__obf_state_762_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchPVPOpeningCamera[]>())
				{
					goto __obf_state_762_1;
				}
				return;
			__obf_state_762_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchPVPOpeningCamera[]>)(new ArrayFormatter<AT_SwitchPVPOpeningCamera>()));
					return;
				}
			IL_0026:
				goto __obf_state_762_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchPVPOpeningCamera? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bEnable);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchPVPOpeningCamera? value)
		{
			int num = 14;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			AT_SwitchPVPOpeningCamera aT_SwitchPVPOpeningCamera = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_01f7;
				case 26:
					value = new AT_SwitchPVPOpeningCamera();
					num = ((!MemoryPackSerializer.release) ? 19 : 18);
					break;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchPVPOpeningCamera)), ((b2)), ((b)));
					goto IL_02ad;
				case 6:
					b2 = (byte)num2;
					num = ((b == b2) ? 0 : 11);
					break;
				case 22:
					num = ((value != null) ? 21 : 20);
					break;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_010d;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
					}
					goto IL_0410;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_0396;
				case 24:
					value.bEnable = flag;
					goto IL_02ad;
				case 1:
					isUserDisabled = value._isUserDisabled;
					flag = value.bEnable;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0316;
				case 25:
					if (value != null)
					{
						goto IL_0316;
					}
					goto IL_0396;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 2;
					goto IL_0410;
				case 23:
				{
					AT_SwitchPVPOpeningCamera? obj = value;
					if (obj == null)
					{
						aT_SwitchPVPOpeningCamera = obj;
						num = 27;
					}
					else
					{
						aT_SwitchPVPOpeningCamera = obj;
						num = 17;
					}
					break;
				}
				case 20:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					goto IL_033a;
				case 5:
					value.bEnable = flag;
					goto IL_02ad;
				case 0:
					num = ((value == null) ? 8 : 1);
					break;
				case 28:
					value = null;
					goto IL_02ad;
				case 13:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_02ad;
				case 11:
					num = ((b > b2) ? 4 : 22);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0410;
				case 16:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02ad;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_010d;
				case 21:
					isUserDisabled = value._isUserDisabled;
					flag = value.bEnable;
					goto IL_033a;
				case 27:
					return;
				case 12:
					value._isUserDisabled = isUserDisabled;
					value.bEnable = flag;
					goto IL_02ad;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 28;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 6;
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0410;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_01f7;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchPVPOpeningCamera)).OnAfterDeserialize();
						return;
					}
					IL_0316:
					num = 12;
					break;
					IL_0396:
					num = 26;
					break;
					IL_0410:
					num = 25;
					break;
					IL_010d:
					num = 16;
					break;
					IL_02ad:
					num = 23;
					break;
					IL_033a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 3);
						break;
					}
					goto IL_0410;
					IL_01f7:
					num = 13;
					break;
				}
			}
		}
	}
}

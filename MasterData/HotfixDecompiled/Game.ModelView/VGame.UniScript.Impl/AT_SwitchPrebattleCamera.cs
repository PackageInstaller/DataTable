namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("切换战前页面角色相机", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchPrebattleCamera : SimpleTask, IMemoryPackable<AT_SwitchPrebattleCamera>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SwitchPrebattleCameraFormatter : MemoryPackFormatter<AT_SwitchPrebattleCamera>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchPrebattleCamera value)
			{
				AT_SwitchPrebattleCamera.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchPrebattleCamera value)
			{
				AT_SwitchPrebattleCamera.Deserialize(ref reader, ref value);
			}
		}

		static AT_SwitchPrebattleCamera()
		{
			AT_SwitchPrebattleCamera.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_761_default;
			__obf_state_761_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchPrebattleCamera[]>())
				{
					goto __obf_state_761_1;
				}
				return;
			__obf_state_761_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchPrebattleCamera>())
				{
					goto __obf_state_761_3;
				}
				goto IL_001e;
			__obf_state_761_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchPrebattleCamera[]>)(new ArrayFormatter<AT_SwitchPrebattleCamera>()));
				return;
			__obf_state_761_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchPrebattleCamera>)(new AT_SwitchPrebattleCameraFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_761_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchPrebattleCamera? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchPrebattleCamera? value)
		{
			int num = 19;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			AT_SwitchPrebattleCamera aT_SwitchPrebattleCamera = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 18:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0278;
				case 24:
					isUserDisabled = value._isUserDisabled;
					goto IL_0202;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchPrebattleCamera)), ((b2)), ((b)));
					goto IL_0136;
				case 8:
					return;
				case 22:
					num2 = 1;
					goto IL_0315;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_0136;
				case 3:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0136;
				case 13:
					value = new AT_SwitchPrebattleCamera();
					num = (MemoryPackSerializer.release ? 3 : 21);
					break;
				case 21:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0136;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 22 : 23);
					}
					else
					{
						num = 16;
					}
					break;
				case 0:
				{
					AT_SwitchPrebattleCamera? obj = value;
					if (obj == null)
					{
						aT_SwitchPrebattleCamera = obj;
						num = 8;
					}
					else
					{
						aT_SwitchPrebattleCamera = obj;
						num = 6;
					}
					break;
				}
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_0136;
				case 2:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0202;
				case 9:
					num = ((value != null) ? 18 : 4);
					break;
				case 5:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 1);
					break;
				case 1:
					num = ((b > b2) ? 14 : 10);
					break;
				case 10:
					num = ((value != null) ? 24 : 2);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0262;
				case 23:
					num2 = 1;
					goto IL_0315;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_0136;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_00e8;
				case 12:
					if (value == null)
					{
						goto IL_00e8;
					}
					goto IL_0278;
				case 16:
					value = null;
					goto IL_0136;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
					}
					goto IL_0262;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchPrebattleCamera)).OnAfterDeserialize();
						return;
					}
					IL_00e8:
					num = 13;
					break;
					IL_0202:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 20);
						break;
					}
					goto IL_0262;
					IL_0262:
					num = 12;
					break;
					IL_0278:
					num = 17;
					break;
					IL_0315:
					num3 = num2;
					num = 5;
					break;
					IL_0136:
					num = 0;
					break;
				}
			}
		}
	}
}

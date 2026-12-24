namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("角色武器显隐", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("角色武器显隐", "")]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetCharRenderEnable : SimpleTask, IMemoryPackable<AT_SetCharRenderEnable>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SetCharRenderEnableFormatter : MemoryPackFormatter<AT_SetCharRenderEnable>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetCharRenderEnable value)
			{
				AT_SetCharRenderEnable.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetCharRenderEnable value)
			{
				AT_SetCharRenderEnable.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("partType")]
		[MemoryPackOrder(0)]
		public CharMaterialController.EPartType partType = (CharMaterialController.EPartType)ExprUtility.Xor((-2097817526), (-2097817525));

		[fsSerializeAs("enable")]
		[MemoryPackOrder(1)]
		public bool enable = (byte)(1) != 0;

		static AT_SetCharRenderEnable()
		{
			AT_SetCharRenderEnable.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_746_default;
			__obf_state_746_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetCharRenderEnable>)(new AT_SetCharRenderEnableFormatter()));
				goto IL_0055;
			__obf_state_746_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetCharRenderEnable>())
				{
					goto __obf_state_746_5;
				}
				goto IL_0055;
			__obf_state_746_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CharMaterialController.EPartType>())
				{
					goto __obf_state_746_0;
				}
				return;
			__obf_state_746_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetCharRenderEnable[]>())
				{
					goto __obf_state_746_1;
				}
				goto IL_0081;
			__obf_state_746_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetCharRenderEnable[]>)(new ArrayFormatter<AT_SetCharRenderEnable>()));
				goto IL_0081;
			__obf_state_746_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharMaterialController.EPartType>)(new UnmanagedFormatter<CharMaterialController.EPartType>()));
					return;
				}
			IL_0055:
				goto __obf_state_746_3;
			IL_0081:
				goto __obf_state_746_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetCharRenderEnable? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.partType, in value.enable);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetCharRenderEnable? value)
		{
			int num = 24;
			CharMaterialController.EPartType ePartType = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			byte b = default;
			int num2 = default;
			AT_SetCharRenderEnable aT_SetCharRenderEnable = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharMaterialController.EPartType>(out *(CharMaterialController.EPartType*)((UIntPtr)(&ePartType)));
					if (b2 != 2)
					{
						num = 25;
						break;
					}
					goto IL_0181;
				case 15:
					isUserDisabled = value._isUserDisabled;
					ePartType = value.partType;
					flag = value.enable;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharMaterialController.EPartType>(out *(CharMaterialController.EPartType*)((UIntPtr)(&ePartType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_04ef;
				case 3:
					num = ((b2 <= b) ? 10 : 28);
					break;
				case 13:
					if (3 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_01c2;
				case 21:
					value.partType = ePartType;
					goto IL_0446;
				case 7:
					value.enable = flag;
					goto IL_01c2;
				case 23:
					if (value == null)
					{
						goto IL_03d3;
					}
					goto IL_04ef;
				case 20:
					value = null;
					goto IL_01c2;
				case 33:
					if (2 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_0446;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetCharRenderEnable)), ((b)), ((b2)));
					goto IL_01c2;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ca;
				case 31:
					value._isUserDisabled = isUserDisabled;
					value.partType = ePartType;
					value.enable = flag;
					goto IL_01c2;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00d4;
				case 10:
					num = ((value != null) ? 26 : 17);
					break;
				case 11:
					if ((1) <= b2)
					{
						num = 0;
						break;
					}
					goto IL_00d4;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 3)
					{
					}
					goto IL_0181;
				case 5:
					value.enable = flag;
					goto IL_01c2;
				case 30:
					if (2 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_02be;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 19;
						break;
					}
					goto IL_0181;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 20;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 27;
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 3;
					goto IL_0181;
				case 1:
					return;
				case 17:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					ePartType = (CharMaterialController.EPartType)ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					goto IL_0492;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharMaterialController.EPartType>(out *(CharMaterialController.EPartType*)((UIntPtr)(&ePartType)));
					if (b2 != 2)
					{
						num = 22;
						break;
					}
					goto IL_0181;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, CharMaterialController.EPartType, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(CharMaterialController.EPartType*)((UIntPtr)(&ePartType)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_03d3;
				case 8:
				{
					AT_SetCharRenderEnable? obj = value;
					if (obj == null)
					{
						aT_SetCharRenderEnable = obj;
						num = 1;
					}
					else
					{
						aT_SetCharRenderEnable = obj;
						num = 16;
					}
					break;
				}
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 6;
						break;
					}
					goto IL_0181;
				case 14:
					num = ((value != null) ? 15 : 2);
					break;
				case 4:
					value = new AT_SetCharRenderEnable();
					num = (MemoryPackSerializer.release ? 9 : 11);
					break;
				case 34:
					value.partType = ePartType;
					goto IL_02be;
				case 26:
					isUserDisabled = value._isUserDisabled;
					ePartType = value.partType;
					flag = value.enable;
					goto IL_0492;
				case 29:
					if (3 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_01c2;
				case 9:
					if ((1) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_02ca;
				case 27:
					b = (byte)num2;
					num = ((b2 != b) ? 3 : 14);
					break;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetCharRenderEnable)).OnAfterDeserialize();
						return;
					}
					IL_0181:
					num = 23;
					break;
					IL_00d4:
					num = 30;
					break;
					IL_02ca:
					num = 33;
					break;
					IL_0492:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 12);
						break;
					}
					goto IL_0181;
					IL_03d3:
					num = 4;
					break;
					IL_0446:
					num = 13;
					break;
					IL_04ef:
					num = 31;
					break;
					IL_01c2:
					num = 8;
					break;
					IL_02be:
					num = 29;
					break;
				}
			}
		}
	}
}

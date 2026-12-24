namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("触发新手引导", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_TriggerNewbieGuide : SimpleTask, IMemoryPackable<AT_TriggerNewbieGuide>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_TriggerNewbieGuideFormatter : MemoryPackFormatter<AT_TriggerNewbieGuide>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_TriggerNewbieGuide value)
			{
				AT_TriggerNewbieGuide.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_TriggerNewbieGuide value)
			{
				AT_TriggerNewbieGuide.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("gid")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public int GuideID;

		static AT_TriggerNewbieGuide()
		{
			AT_TriggerNewbieGuide.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_765_default;
			__obf_state_765_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_TriggerNewbieGuide>())
				{
					goto __obf_state_765_2;
				}
				goto IL_005b;
			__obf_state_765_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_TriggerNewbieGuide[]>)(new ArrayFormatter<AT_TriggerNewbieGuide>()));
				return;
			__obf_state_765_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_TriggerNewbieGuide[]>())
				{
					goto __obf_state_765_3;
				}
				return;
			__obf_state_765_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_TriggerNewbieGuide>)(new AT_TriggerNewbieGuideFormatter()));
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_765_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_TriggerNewbieGuide? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.GuideID);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_TriggerNewbieGuide? value)
		{
			int num = 23;
			bool isUserDisabled = default;
			byte b = default;
			int guideID = default;
			byte b2 = default;
			int num2 = default;
			AT_TriggerNewbieGuide aT_TriggerNewbieGuide = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_00ff;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&guideID)));
					goto IL_039b;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_023c;
				case 17:
					num = ((b <= b2) ? 8 : 12);
					break;
				case 3:
					return;
				case 8:
					num = ((value == null) ? 18 : 0);
					break;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					guideID = 0;
					goto IL_0156;
				case 7:
					value.GuideID = guideID;
					goto IL_020b;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_023c;
				case 9:
					num = ((value != null) ? 16 : 6);
					break;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_TriggerNewbieGuide)), ((b2)), ((b)));
					goto IL_020b;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0217;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&guideID)));
					_ = 2;
					goto IL_00ff;
				case 22:
					if (value == null)
					{
						goto IL_039b;
					}
					goto IL_03a7;
				case 28:
					value._isUserDisabled = isUserDisabled;
					value.GuideID = guideID;
					goto IL_020b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 10;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					num = 1;
					break;
				case 10:
					value = null;
					goto IL_020b;
				case 16:
					isUserDisabled = value._isUserDisabled;
					guideID = value.GuideID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&guideID)));
					goto IL_03a7;
				case 0:
					isUserDisabled = value._isUserDisabled;
					guideID = value.GuideID;
					goto IL_0156;
				case 2:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_020b;
				case 5:
					value = new AT_TriggerNewbieGuide();
					num = ((!MemoryPackSerializer.release) ? 27 : 19);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&guideID)));
					if (b != 2)
					{
					}
					goto IL_00ff;
				case 1:
					b2 = (byte)num2;
					num = ((b != b2) ? 17 : 9);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0217;
				case 21:
					value.GuideID = guideID;
					goto IL_020b;
				case 25:
				{
					AT_TriggerNewbieGuide? obj = value;
					if (obj == null)
					{
						aT_TriggerNewbieGuide = obj;
						num = 3;
					}
					else
					{
						aT_TriggerNewbieGuide = obj;
						num = 15;
					}
					break;
				}
				case 26:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_020b;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_00ff;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_TriggerNewbieGuide)).OnAfterDeserialize();
						return;
					}
					IL_039b:
					num = 5;
					break;
					IL_020b:
					num = 25;
					break;
					IL_0156:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 13);
						break;
					}
					goto IL_00ff;
					IL_00ff:
					num = 22;
					break;
					IL_023c:
					num = 2;
					break;
					IL_03a7:
					num = 28;
					break;
					IL_0217:
					num = 26;
					break;
				}
			}
		}
	}
}

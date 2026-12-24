namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("调用剧情", 0)]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class AT_PlayStory : SimpleTask, IMemoryPackable<AT_PlayStory>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayStoryFormatter : MemoryPackFormatter<AT_PlayStory>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayStory value)
			{
				AT_PlayStory.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayStory value)
			{
				AT_PlayStory.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("剧情ID")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public int StoryId;

		static AT_PlayStory()
		{
			AT_PlayStory.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_740_default;
			__obf_state_740_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayStory>)(new AT_PlayStoryFormatter()));
				goto IL_003f;
			__obf_state_740_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayStory[]>)(new ArrayFormatter<AT_PlayStory>()));
				return;
			__obf_state_740_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayStory[]>())
				{
					goto __obf_state_740_1;
				}
				return;
			__obf_state_740_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayStory>())
					{
						goto __obf_state_740_0;
					}
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_740_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayStory? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.StoryId);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayStory? value)
		{
			int num = 8;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			int storyId = default;
			AT_PlayStory aT_PlayStory = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayStory)), ((b2)), ((b)));
					goto IL_01fe;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&storyId)));
					goto IL_0148;
				case 28:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01fe;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_03bd;
				case 6:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_03bd;
				case 22:
					num = ((b > b2) ? 21 : 1);
					break;
				case 16:
					value.StoryId = storyId;
					goto IL_01fe;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_0355;
				case 27:
				{
					AT_PlayStory? obj = value;
					if (obj == null)
					{
						aT_PlayStory = obj;
						num = 13;
					}
					else
					{
						aT_PlayStory = obj;
						num = 19;
					}
					break;
				}
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&storyId)));
					_ = 2;
					goto IL_0355;
				case 4:
					isUserDisabled = value._isUserDisabled;
					storyId = value.StoryId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&storyId)));
					goto IL_0239;
				case 0:
					value = new AT_PlayStory();
					num = ((!MemoryPackSerializer.release) ? 25 : 6);
					break;
				case 25:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_03b1;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_03b1;
				case 17:
					value.StoryId = storyId;
					goto IL_01fe;
				case 13:
					return;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 22);
					break;
				case 24:
					num = ((value == null) ? 2 : 4);
					break;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.StoryId = storyId;
					goto IL_01fe;
				case 15:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					storyId = 0;
					goto IL_030b;
				case 12:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01fe;
				case 20:
					value = null;
					goto IL_01fe;
				case 5:
					isUserDisabled = value._isUserDisabled;
					storyId = value.StoryId;
					goto IL_030b;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0355;
				case 1:
					num = ((value != null) ? 5 : 15);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&storyId)));
					if (b != 2)
					{
					}
					goto IL_0355;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 20;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					num = 10;
					break;
				case 26:
					if (value == null)
					{
						goto IL_0148;
					}
					goto IL_0239;
				case 19:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayStory)).OnAfterDeserialize();
						return;
					}
					IL_0239:
					num = 3;
					break;
					IL_03bd:
					num = 28;
					break;
					IL_030b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 11);
						break;
					}
					goto IL_0355;
					IL_01fe:
					num = 27;
					break;
					IL_0355:
					num = 26;
					break;
					IL_0148:
					num = 0;
					break;
					IL_03b1:
					num = 12;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Unity Timeline", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayUnityTimeline : SimpleTask, IResourceMapping, IMemoryPackable<AT_PlayUnityTimeline>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayUnityTimelineFormatter : MemoryPackFormatter<AT_PlayUnityTimeline>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayUnityTimeline value)
			{
				AT_PlayUnityTimeline.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayUnityTimeline value)
			{
				AT_PlayUnityTimeline.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ap")]
		[MemoryPackOrder(0)]
		[ResourceMapping(EResourceMappingType.Asset, 0)]
		public string assetPath;

		[fsSerializeAs("ic")]
		[MemoryPackOrder(1)]
		public bool isCharacter;

		[fsSerializeAs("at")]
		[MemoryPackOrder(2)]
		public eTimelineAttachType attachType;

		static AT_PlayUnityTimeline()
		{
			AT_PlayUnityTimeline.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_741_default;
			__obf_state_741_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<eTimelineAttachType>)(new UnmanagedFormatter<eTimelineAttachType>()));
				return;
			__obf_state_741_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayUnityTimeline>)(new AT_PlayUnityTimelineFormatter()));
				goto IL_004b;
			__obf_state_741_5:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayUnityTimeline[]>())
				{
					goto __obf_state_741_3;
				}
				goto IL_00ac;
			__obf_state_741_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayUnityTimeline[]>)(new ArrayFormatter<AT_PlayUnityTimeline>()));
				goto IL_00ac;
			__obf_state_741_2:
				if (!MemoryPackFormatterProvider.IsRegistered<eTimelineAttachType>())
				{
					goto __obf_state_741_0;
				}
				return;
			__obf_state_741_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayUnityTimeline>())
					{
						goto __obf_state_741_1;
					}
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_741_5;
			IL_00ac:
				goto __obf_state_741_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayUnityTimeline? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.assetPath);
			writer.WriteUnmanaged(in value.isCharacter, in value.attachType);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayUnityTimeline? value)
		{
			int num = 13;
			bool flag = default;
			byte b2 = default;
			bool isUserDisabled = default;
			byte b = default;
			string text = default;
			eTimelineAttachType eTimelineAttachType2 = default;
			AT_PlayUnityTimeline aT_PlayUnityTimeline = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 3)
					{
						num = 3;
						break;
					}
					goto IL_0524;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_064e;
				case 23:
					num = ((value != null) ? 17 : 18);
					break;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 40;
						break;
					}
					goto IL_0524;
				case 11:
					num = ((b2 > b) ? 2 : 1);
					break;
				case 31:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0684;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 16;
						break;
					}
					goto IL_0524;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 0;
						break;
					}
					goto IL_0524;
				case 17:
					isUserDisabled = value._isUserDisabled;
					text = value.assetPath;
					flag = value.isCharacter;
					eTimelineAttachType2 = value.attachType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<eTimelineAttachType>(out *(eTimelineAttachType*)((UIntPtr)(&eTimelineAttachType2)));
					goto IL_00f4;
				case 30:
					value.isCharacter = flag;
					goto IL_01be;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, eTimelineAttachType>(out *(bool*)((UIntPtr)(&flag)), out *(eTimelineAttachType*)((UIntPtr)(&eTimelineAttachType2)));
					goto IL_0499;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 3)
					{
						num = 28;
						break;
					}
					goto IL_0524;
				case 29:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					flag = (byte)(0) != 0;
					eTimelineAttachType2 = (eTimelineAttachType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_04a5;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 33;
						break;
					}
					goto IL_02e9;
				case 42:
					if (4 <= b2)
					{
						num = 15;
						break;
					}
					goto IL_0308;
				case 1:
					num = ((value != null) ? 12 : 29);
					break;
				case 25:
					if (2 <= b2)
					{
						num = 32;
						break;
					}
					goto IL_0566;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<eTimelineAttachType>(out *(eTimelineAttachType*)((UIntPtr)(&eTimelineAttachType2)));
					_ = 4;
					goto IL_0524;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 5;
						break;
					}
					goto IL_0524;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.assetPath = text;
					value.isCharacter = flag;
					value.attachType = eTimelineAttachType2;
					goto IL_0308;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 41 : 31);
					}
					else
					{
						num = 37;
					}
					break;
				case 14:
					if (value != null)
					{
						goto IL_00f4;
					}
					goto IL_0499;
				case 41:
					num3 = 4;
					goto IL_0684;
				case 19:
					value = new AT_PlayUnityTimeline();
					num = (MemoryPackSerializer.release ? 38 : 7);
					break;
				case 34:
					value.assetPath = text;
					goto IL_03bf;
				case 22:
					value.isCharacter = flag;
					goto IL_055a;
				case 21:
					return;
				case 32:
					value.assetPath = text;
					goto IL_0566;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e9;
				case 27:
					value.attachType = eTimelineAttachType2;
					goto IL_0308;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<eTimelineAttachType>(out *(eTimelineAttachType*)((UIntPtr)(&eTimelineAttachType2)));
					if (b2 != 4)
					{
					}
					goto IL_0524;
				case 10:
					if (3 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_01be;
				case 9:
					if (2 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_03bf;
				case 39:
				{
					AT_PlayUnityTimeline? obj = value;
					if (obj == null)
					{
						aT_PlayUnityTimeline = obj;
						num = 21;
					}
					else
					{
						aT_PlayUnityTimeline = obj;
						num = 8;
					}
					break;
				}
				case 38:
					if ((1) <= b2)
					{
						num = 26;
						break;
					}
					goto IL_064e;
				case 15:
					value.attachType = eTimelineAttachType2;
					goto IL_0308;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayUnityTimeline)), ((b)), ((b2)));
					goto IL_0308;
				case 12:
					isUserDisabled = value._isUserDisabled;
					text = value.assetPath;
					flag = value.isCharacter;
					eTimelineAttachType2 = value.attachType;
					goto IL_04a5;
				case 36:
					if (3 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_055a;
				case 37:
					value = null;
					goto IL_0308;
				case 24:
					if (4 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0308;
				case 20:
					b = (byte)num2;
					num = ((b2 == b) ? 23 : 11);
					break;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayUnityTimeline)).OnAfterDeserialize();
						return;
					}
					IL_02e9:
					num = 25;
					break;
					IL_04a5:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 35);
						break;
					}
					goto IL_0524;
					IL_0524:
					num = 14;
					break;
					IL_064e:
					num = 9;
					break;
					IL_055a:
					num = 24;
					break;
					IL_03bf:
					num = 10;
					break;
					IL_0499:
					num = 19;
					break;
					IL_01be:
					num = 42;
					break;
					IL_00f4:
					num = 6;
					break;
					IL_0566:
					num = 36;
					break;
					IL_0684:
					num2 = num3;
					num = 20;
					break;
					IL_0308:
					num = 39;
					break;
				}
			}
		}
	}
}

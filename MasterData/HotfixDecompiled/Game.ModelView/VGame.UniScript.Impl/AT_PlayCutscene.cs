namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Cutscene", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayCutscene : SimpleTask, IResourceMapping, IMemoryPackable<AT_PlayCutscene>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayCutsceneFormatter : MemoryPackFormatter<AT_PlayCutscene>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayCutscene value)
			{
				AT_PlayCutscene.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayCutscene value)
			{
				AT_PlayCutscene.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("res")]
		[MemoryPackOrder(0)]
		[ResourceMapping(EResourceMappingType.Cutscene, 0)]
		public string res;

		[fsSerializeAs("startTime")]
		[MemoryPackOrder(1)]
		public float startTime;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public float? RuntimeStartTimeOverride;

		static AT_PlayCutscene()
		{
			AT_PlayCutscene.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_735_default;
			__obf_state_735_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayCutscene[]>())
				{
					goto __obf_state_735_3;
				}
				return;
			__obf_state_735_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayCutscene>())
				{
					goto __obf_state_735_1;
				}
				goto IL_004b;
			__obf_state_735_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayCutscene[]>)(new ArrayFormatter<AT_PlayCutscene>()));
				return;
			__obf_state_735_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayCutscene>)(new AT_PlayCutsceneFormatter()));
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_735_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayCutscene? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.startTime);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayCutscene? value)
		{
			int num = 17;
			float num3 = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			byte b = default;
			string text = default;
			AT_PlayCutscene aT_PlayCutscene = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					value.startTime = num3;
					goto IL_04e6;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					_ = 3;
					goto IL_015e;
				case 32:
					if (2 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_02de;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b2 != 3)
					{
					}
					goto IL_015e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 30;
					}
					else
					{
						num = 18;
					}
					break;
				case 27:
					num = ((value == null) ? 2 : 21);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 4;
						break;
					}
					goto IL_015e;
				case 31:
					value._isUserDisabled = isUserDisabled;
					goto IL_046e;
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.res = text;
					value.startTime = num3;
					goto IL_04e6;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 31;
						break;
					}
					goto IL_046e;
				case 28:
					if (3 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_04e6;
				case 6:
					if (2 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_018a;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayCutscene)), ((b)), ((b2)));
					goto IL_04e6;
				case 21:
					isUserDisabled = value._isUserDisabled;
					text = value.res;
					num3 = value.startTime;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					goto IL_0423;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					goto IL_00f9;
				case 25:
					return;
				case 7:
					isUserDisabled = value._isUserDisabled;
					text = value.res;
					num3 = value.startTime;
					goto IL_0182;
				case 26:
					value.startTime = num3;
					goto IL_04e6;
				case 3:
					value = new AT_PlayCutscene();
					num = (MemoryPackSerializer.release ? 9 : 13);
					break;
				case 33:
					value.res = text;
					goto IL_02de;
				case 13:
					if ((1) <= b2)
					{
						num = 0;
						break;
					}
					goto IL_047a;
				case 11:
					value.res = text;
					goto IL_018a;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 15;
						break;
					}
					goto IL_015e;
				case 23:
					num = ((value == null) ? 12 : 7);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 16;
						break;
					}
					goto IL_015e;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					num3 = 1913848805;
					goto IL_0182;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 34;
						break;
					}
					goto IL_015e;
				case 19:
					num = ((b2 <= b) ? 23 : 1);
					break;
				case 30:
					b = (byte)num2;
					num = ((b2 != b) ? 19 : 27);
					break;
				case 24:
					if (value == null)
					{
						goto IL_00f9;
					}
					goto IL_0423;
				case 18:
					value = null;
					goto IL_04e6;
				case 14:
					if (3 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_04e6;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_047a;
				case 22:
				{
					AT_PlayCutscene? obj = value;
					if (obj == null)
					{
						aT_PlayCutscene = obj;
						num = 25;
					}
					else
					{
						aT_PlayCutscene = obj;
						num = 29;
					}
					break;
				}
				case 29:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayCutscene)).OnAfterDeserialize();
						return;
					}
					IL_02de:
					num = 14;
					break;
					IL_018a:
					num = 28;
					break;
					IL_015e:
					num = 24;
					break;
					IL_046e:
					num = 6;
					break;
					IL_047a:
					num = 32;
					break;
					IL_0182:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 10);
						break;
					}
					goto IL_015e;
					IL_04e6:
					num = 22;
					break;
					IL_00f9:
					num = 3;
					break;
					IL_0423:
					num = 5;
					break;
				}
			}
		}
	}
}

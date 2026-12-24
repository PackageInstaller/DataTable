namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放受击特效 [废弃]", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_PlayHurtEffect : SimpleTask, IResourceMapping, IMemoryPackable<AT_PlayHurtEffect>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayHurtEffectFormatter : MemoryPackFormatter<AT_PlayHurtEffect>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayHurtEffect value)
			{
				AT_PlayHurtEffect.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayHurtEffect value)
			{
				AT_PlayHurtEffect.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("res")]
		[MemoryPackOrder(0)]
		[ResourceMapping(EResourceMappingType.Effect, 0)]
		public string res;

		[fsSerializeAs("sid")]
		[MemoryPackOrder(1)]
		public int soundId;

		static AT_PlayHurtEffect()
		{
			AT_PlayHurtEffect.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_738_default;
			__obf_state_738_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayHurtEffect[]>())
				{
					goto __obf_state_738_3;
				}
				return;
			__obf_state_738_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayHurtEffect>())
				{
					goto __obf_state_738_2;
				}
				goto IL_006c;
			__obf_state_738_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayHurtEffect>)(new AT_PlayHurtEffectFormatter()));
				goto IL_006c;
			__obf_state_738_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayHurtEffect[]>)(new ArrayFormatter<AT_PlayHurtEffect>()));
					return;
				}
			IL_006c:
				goto __obf_state_738_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayHurtEffect? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.soundId);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayHurtEffect? value)
		{
			int num = 8;
			bool isUserDisabled = default;
			int num2 = default;
			byte b = default;
			AT_PlayHurtEffect aT_PlayHurtEffect = default;
			string text = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0332;
				case 27:
					if (value != null)
					{
						goto IL_00df;
					}
					goto IL_0332;
				case 20:
					value = new AT_PlayHurtEffect();
					num = (MemoryPackSerializer.release ? 2 : 6);
					break;
				case 12:
					value.soundId = num2;
					goto IL_0363;
				case 26:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0363;
				case 21:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0430;
				case 2:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_04be;
				case 22:
				{
					AT_PlayHurtEffect? obj = value;
					if (obj == null)
					{
						aT_PlayHurtEffect = obj;
						num = 24;
					}
					else
					{
						aT_PlayHurtEffect = obj;
						num = 31;
					}
					break;
				}
				case 5:
					isUserDisabled = value._isUserDisabled;
					text = value.res;
					num2 = value.soundId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_00df;
				case 16:
					value.res = text;
					goto IL_0196;
				case 24:
					return;
				case 19:
					num = ((value != null) ? 32 : 0);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 11;
					}
					else
					{
						num = 9;
					}
					break;
				case 4:
					num = ((value != null) ? 5 : 17);
					break;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0424;
				case 30:
					value._isUserDisabled = isUserDisabled;
					value.res = text;
					value.soundId = num2;
					goto IL_0363;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0424;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_04be;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
					}
					goto IL_0424;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayHurtEffect)), ((b2)), ((b)));
					goto IL_0363;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 4);
					break;
				case 1:
					value.soundId = num2;
					goto IL_0363;
				case 32:
					isUserDisabled = value._isUserDisabled;
					text = value.res;
					num2 = value.soundId;
					goto IL_0123;
				case 6:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_015b;
				case 3:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0363;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 3;
					goto IL_0424;
				case 9:
					value = null;
					goto IL_0363;
				case 34:
					value.res = text;
					goto IL_0430;
				case 23:
					num = ((b <= b2) ? 19 : 28);
					break;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_015b;
				case 15:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0196;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0123;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0424;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0424;
				case 31:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayHurtEffect)).OnAfterDeserialize();
						return;
					}
					IL_00df:
					num = 30;
					break;
					IL_0430:
					num = 26;
					break;
					IL_0363:
					num = 22;
					break;
					IL_015b:
					num = 15;
					break;
					IL_0123:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 18);
						break;
					}
					goto IL_0424;
					IL_0196:
					num = 3;
					break;
					IL_0424:
					num = 27;
					break;
					IL_0332:
					num = 20;
					break;
					IL_04be:
					num = 21;
					break;
				}
			}
		}
	}
}

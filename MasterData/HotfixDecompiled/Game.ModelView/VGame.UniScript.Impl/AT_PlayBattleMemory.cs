namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放战斗记忆", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("依次淡入淡出展示一组图片(代替特效表现)，界面关闭前对战斗的影响与AT_PlayEffect一致：勾选\"播放时暂停\"后会立刻暂停战斗，界面关闭时恢复。", "")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayBattleMemory : SimpleTask, IMemoryPackable<AT_PlayBattleMemory>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayBattleMemoryFormatter : MemoryPackFormatter<AT_PlayBattleMemory>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayBattleMemory value)
			{
				AT_PlayBattleMemory.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayBattleMemory value)
			{
				AT_PlayBattleMemory.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("images")]
		[MemoryPackOrder(0)]
		public List<string> images = new List<string>();

		[fsSerializeAs("needPause")]
		[MemoryPackOrder(1)]
		public bool needPause;

		static AT_PlayBattleMemory()
		{
			AT_PlayBattleMemory.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_734_default;
			__obf_state_734_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_734_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_734_5;
				}
				return;
			__obf_state_734_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayBattleMemory[]>)(new ArrayFormatter<AT_PlayBattleMemory>()));
				goto IL_003f;
			__obf_state_734_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayBattleMemory>())
				{
					goto __obf_state_734_0;
				}
				goto IL_0026;
			__obf_state_734_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayBattleMemory>)(new AT_PlayBattleMemoryFormatter()));
				goto IL_0026;
			__obf_state_734_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayBattleMemory[]>())
					{
						goto __obf_state_734_2;
					}
					goto IL_003f;
				}
			IL_0026:
				goto __obf_state_734_1;
			IL_003f:
				goto __obf_state_734_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayBattleMemory? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteValue(in value.images);
			writer.WriteUnmanaged(in value.needPause);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayBattleMemory? value)
		{
			int num = 6;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			bool flag = default;
			bool isUserDisabled = default;
			List<string> list = default;
			AT_PlayBattleMemory aT_PlayBattleMemory = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					b = (byte)num2;
					num = ((b2 == b) ? 2 : 11);
					break;
				case 32:
					value = new AT_PlayBattleMemory();
					num = ((!MemoryPackSerializer.release) ? 19 : 20);
					break;
				case 1:
					value.needPause = flag;
					goto IL_0230;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 33;
						break;
					}
					goto IL_04dd;
				case 28:
					if (2 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0330;
				case 27:
					if (value != null)
					{
						goto IL_00f5;
					}
					goto IL_043f;
				case 2:
					num = ((value == null) ? 13 : 5);
					break;
				case 34:
					if (2 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_040e;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_043f;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0427;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 3)
					{
					}
					goto IL_04dd;
				case 30:
					value = null;
					goto IL_0230;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 3;
					goto IL_04dd;
				case 16:
				{
					AT_PlayBattleMemory? obj = value;
					if (obj == null)
					{
						aT_PlayBattleMemory = obj;
						num = 12;
					}
					else
					{
						aT_PlayBattleMemory = obj;
						num = 15;
					}
					break;
				}
				case 14:
					value.images = list;
					goto IL_0330;
				case 21:
					value.images = list;
					goto IL_040e;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 17;
						break;
					}
					goto IL_04dd;
				case 8:
					if (3 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_0230;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b2 != 2)
					{
						num = 26;
						break;
					}
					goto IL_04dd;
				case 0:
					isUserDisabled = value._isUserDisabled;
					list = value.images;
					flag = value.needPause;
					goto IL_00e1;
				case 5:
					isUserDisabled = value._isUserDisabled;
					list = value.images;
					flag = value.needPause;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_00f5;
				case 10:
					num = ((value != null) ? 0 : 31);
					break;
				case 11:
					num = ((b2 <= b) ? 10 : 25);
					break;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.images = list;
					value.needPause = flag;
					goto IL_0230;
				case 18:
					if (3 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_0230;
				case 12:
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 7;
					}
					else
					{
						num = 30;
					}
					break;
				case 9:
					value.needPause = flag;
					goto IL_0230;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b2 != 2)
					{
						num = 4;
						break;
					}
					goto IL_04dd;
				case 31:
					isUserDisabled = (byte)(0) != 0;
					list = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00e1;
				case 19:
					if ((1) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0114;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0427;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayBattleMemory)), ((b)), ((b2)));
					goto IL_0230;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_0114;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayBattleMemory)).OnAfterDeserialize();
						return;
					}
					IL_0114:
					num = 28;
					break;
					IL_0427:
					num = 34;
					break;
					IL_04dd:
					num = 27;
					break;
					IL_040e:
					num = 18;
					break;
					IL_0230:
					num = 16;
					break;
					IL_00e1:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 22);
						break;
					}
					goto IL_04dd;
					IL_00f5:
					num = 23;
					break;
					IL_043f:
					num = 32;
					break;
					IL_0330:
					num = 8;
					break;
				}
			}
		}
	}
}

namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class InputKey : ActionTask, IMemoryPackable<InputKey>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InputKeyFormatter : MemoryPackFormatter<InputKey>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InputKey value)
			{
				InputKey.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref InputKey value)
			{
				InputKey.Deserialize(ref reader, ref value);
			}
		}

		public bool bAttackStart;

		public bool bInputing;

		[fsSerializeAs("Key")]
		[MemoryPackOrder(0)]
		public BBParameter<EInputKey> Key;

		protected override string info => "Input : Skill.";

		static InputKey()
		{
			InputKey.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2315_default;
			__obf_state_2315_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2315_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<InputKey>)(new InputKeyFormatter()));
				goto IL_008d;
			__obf_state_2315_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2315_2;
				}
				return;
			__obf_state_2315_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<InputKey[]>)(new ArrayFormatter<InputKey>()));
				goto IL_00a6;
			__obf_state_2315_default:
				if (!MemoryPackFormatterProvider.IsRegistered<InputKey>())
				{
					goto __obf_state_2315_5;
				}
				goto IL_008d;
			__obf_state_2315_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<InputKey[]>())
					{
						goto __obf_state_2315_1;
					}
					goto IL_00a6;
				}
			IL_008d:
				goto __obf_state_2315_4;
			IL_00a6:
				goto __obf_state_2315_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InputKey? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.Key);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref InputKey? value)
		{
			int num = 25;
			bool isUserDisabled = default;
			BBParameter<EInputKey> key = default;
			byte b = default;
			byte b2 = default;
			InputKey inputKey = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					isUserDisabled = value._isUserDisabled;
					key = value.Key;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref key);
					goto IL_0223;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ae;
				case 9:
					isUserDisabled = value._isUserDisabled;
					key = value.Key;
					goto IL_00f5;
				case 10:
					value = null;
					goto IL_038a;
				case 6:
					if (value == null)
					{
						goto IL_0106;
					}
					goto IL_0223;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_02e0;
				case 3:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_038a;
				case 4:
					value = new InputKey();
					num = ((!MemoryPackSerializer.release) ? 16 : 11);
					break;
				case 23:
					num = ((value == null) ? 0 : 9);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref key);
					_ = 2;
					goto IL_0295;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.Key = key;
					goto IL_038a;
				case 0:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					key = null;
					goto IL_00f5;
				case 22:
					value.Key = key;
					goto IL_038a;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(InputKey)), ((b2)), ((b)));
					goto IL_038a;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_0295;
				case 19:
				{
					InputKey? obj = value;
					if (obj == null)
					{
						inputKey = obj;
						num = 1;
					}
					else
					{
						inputKey = obj;
						num = 8;
					}
					break;
				}
				case 24:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_038a;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<EInputKey>>();
					goto IL_0106;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref key);
					if (b != 2)
					{
					}
					goto IL_0295;
				case 28:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 20);
					break;
				case 1:
					return;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e0;
				case 16:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_02ae;
				case 20:
					num = ((value == null) ? 5 : 13);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 28;
					}
					else
					{
						num = 10;
					}
					break;
				case 27:
					num = ((b > b2) ? 21 : 23);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0295;
				case 18:
					value.Key = key;
					goto IL_038a;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(inputKey)).OnAfterDeserialize();
						return;
					}
					IL_00f5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 7);
						break;
					}
					goto IL_0295;
					IL_02ae:
					num = 3;
					break;
					IL_0223:
					num = 17;
					break;
					IL_0295:
					num = 6;
					break;
					IL_02e0:
					num = 24;
					break;
					IL_0106:
					num = 4;
					break;
					IL_038a:
					num = 19;
					break;
				}
			}
		}
	}
}

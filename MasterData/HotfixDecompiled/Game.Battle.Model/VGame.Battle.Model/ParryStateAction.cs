namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	[Name("格挡状态", 0)]
	public class ParryStateAction : ActionTask, IMemoryPackable<ParryStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ParryStateActionFormatter : MemoryPackFormatter<ParryStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ParryStateAction value)
			{
				ParryStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ParryStateAction value)
			{
				ParryStateAction.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("at")]
		[MemoryPackOrder(0)]
		public cfg.action.EActionType ActionType = (cfg.action.EActionType)(10);

		[NonSerialized]
		public JumpTextType JumpText;

		[NonSerialized]
		public EInputKey InputKey;

		[NonSerialized]
		public bool SubSkillCfg;

		static ParryStateAction()
		{
			ParryStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2403_default;
			__obf_state_2403_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ParryStateAction[]>())
				{
					goto __obf_state_2403_4;
				}
				goto IL_0034;
			__obf_state_2403_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_2403_5;
				}
				return;
			__obf_state_2403_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ParryStateAction[]>)(new ArrayFormatter<ParryStateAction>()));
				goto IL_0034;
			__obf_state_2403_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
				return;
			__obf_state_2403_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ParryStateAction>)(new ParryStateActionFormatter()));
				goto IL_0073;
			__obf_state_2403_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ParryStateAction>())
					{
						goto __obf_state_2403_0;
					}
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_2403_1;
			IL_0034:
				goto __obf_state_2403_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ParryStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.ActionType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ParryStateAction? value)
		{
			int num = 17;
			bool isUserDisabled = default;
			cfg.action.EActionType actionType = default;
			byte b = default;
			ParryStateAction parryStateAction = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.ActionType = actionType;
					goto IL_01c4;
				case 3:
					value.ActionType = actionType;
					goto IL_01c4;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_00a8;
				case 12:
					isUserDisabled = value._isUserDisabled;
					actionType = value.ActionType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out actionType);
					goto IL_036b;
				case 10:
				{
					ParryStateAction? obj = value;
					if (obj == null)
					{
						parryStateAction = obj;
						num = 25;
					}
					else
					{
						parryStateAction = obj;
						num = 26;
					}
					break;
				}
				case 27:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01c4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 19;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 1;
					break;
				case 16:
					num = ((value == null) ? 14 : 12);
					break;
				case 19:
					value = null;
					goto IL_01c4;
				case 6:
					num = ((b > b2) ? 2 : 0);
					break;
				case 20:
					isUserDisabled = value._isUserDisabled;
					actionType = value.ActionType;
					goto IL_03a0;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0353;
				case 5:
					value = new ParryStateAction();
					num = ((!MemoryPackSerializer.release) ? 23 : 7);
					break;
				case 13:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_01c4;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ParryStateAction)), ((b2)), ((b)));
					goto IL_01c4;
				case 21:
					isUserDisabled = (byte)(0) != 0;
					actionType = (cfg.action.EActionType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_03a0;
				case 15:
					if (value == null)
					{
						goto IL_01e5;
					}
					goto IL_036b;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_00a8;
				case 24:
					value.ActionType = actionType;
					goto IL_01c4;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_035f;
				case 1:
					b2 = (byte)num2;
					num = ((b != b2) ? 6 : 16);
					break;
				case 25:
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out actionType);
					_ = 2;
					goto IL_00a8;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.action.EActionType>(out isUserDisabled, out actionType);
					goto IL_01e5;
				case 0:
					num = ((value == null) ? 21 : 20);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out actionType);
					if (b != 2)
					{
					}
					goto IL_00a8;
				case 7:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0353;
				case 23:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_035f;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(parryStateAction)).OnAfterDeserialize();
						return;
					}
					IL_00a8:
					num = 15;
					break;
					IL_035f:
					num = 27;
					break;
					IL_01e5:
					num = 5;
					break;
					IL_0353:
					num = 13;
					break;
					IL_03a0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 22);
						break;
					}
					goto IL_00a8;
					IL_01c4:
					num = 10;
					break;
					IL_036b:
					num = 8;
					break;
				}
			}
		}
	}
}

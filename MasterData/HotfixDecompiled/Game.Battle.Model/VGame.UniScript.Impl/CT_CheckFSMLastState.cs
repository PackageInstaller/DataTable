namespace VGame.UniScript.Impl
{
	[Name("检查状态机上一个状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckFSMLastState : ConditionTask, IMemoryPackable<CT_CheckFSMLastState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckFSMLastStateFormatter : MemoryPackFormatter<CT_CheckFSMLastState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFSMLastState value)
			{
				CT_CheckFSMLastState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckFSMLastState value)
			{
				CT_CheckFSMLastState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("at")]
		[MemoryPackOrder(0)]
		public cfg.action.EActionType actionType;

		static CT_CheckFSMLastState()
		{
			CT_CheckFSMLastState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2043_default;
			__obf_state_2043_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckFSMLastState>())
				{
					goto __obf_state_2043_2;
				}
				goto IL_0026;
			__obf_state_2043_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_2043_5;
				}
				return;
			__obf_state_2043_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckFSMLastState[]>)(new ArrayFormatter<CT_CheckFSMLastState>()));
				goto IL_005a;
			__obf_state_2043_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckFSMLastState>)(new CT_CheckFSMLastStateFormatter()));
				goto IL_0026;
			__obf_state_2043_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckFSMLastState[]>())
				{
					goto __obf_state_2043_0;
				}
				goto IL_005a;
			__obf_state_2043_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
					return;
				}
			IL_005a:
				goto __obf_state_2043_3;
			IL_0026:
				goto __obf_state_2043_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFSMLastState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.actionType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckFSMLastState? value)
		{
			int num = 14;
			bool invert = default;
			CT_CheckFSMLastState cT_CheckFSMLastState = default;
			cfg.action.EActionType eActionType = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					value.Invert = invert;
					goto IL_049b;
				case 12:
				{
					CT_CheckFSMLastState? obj = value;
					if (obj == null)
					{
						cT_CheckFSMLastState = obj;
						num = 1;
					}
					else
					{
						cT_CheckFSMLastState = obj;
						num = 10;
					}
					break;
				}
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out eActionType);
					if (b != 3)
					{
					}
					goto IL_03e8;
				case 3:
					num = ((b <= b2) ? 34 : 13);
					break;
				case 29:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 3);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_03e8;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eActionType = (cfg.action.EActionType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ca;
				case 18:
					if (value == null)
					{
						goto IL_01ed;
					}
					goto IL_0468;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.action.EActionType>(out isUserDisabled, out invert, out eActionType);
					goto IL_01ed;
				case 0:
					value = new CT_CheckFSMLastState();
					num = ((!MemoryPackSerializer.release) ? 11 : 28);
					break;
				case 30:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0398;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_01e1;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.actionType = eActionType;
					goto IL_0398;
				case 20:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0398;
				case 27:
					value.actionType = eActionType;
					goto IL_0398;
				case 34:
					num = ((value != null) ? 33 : 15);
					break;
				case 6:
					num = ((value != null) ? 16 : 25);
					break;
				case 26:
					value.Invert = invert;
					goto IL_04d0;
				case 1:
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out eActionType);
					_ = 3;
					goto IL_03e8;
				case 28:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_01e1;
				case 9:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_04d0;
				case 11:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_044d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 32;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 29;
					break;
				case 33:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eActionType = value.actionType;
					goto IL_01ca;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckFSMLastState)), ((b2)), ((b)));
					goto IL_0398;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_03e8;
				case 16:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eActionType = value.actionType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out eActionType);
					goto IL_0468;
				case 21:
					value.actionType = eActionType;
					goto IL_0398;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_03e8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_03e8;
				case 5:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_049b;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_044d;
				case 32:
					value = null;
					goto IL_0398;
				case 10:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckFSMLastState)).OnAfterDeserialize();
						return;
					}
					IL_0398:
					num = 12;
					break;
					IL_03e8:
					num = 18;
					break;
					IL_0468:
					num = 17;
					break;
					IL_01ed:
					num = 0;
					break;
					IL_044d:
					num = 5;
					break;
					IL_01ca:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 31);
						break;
					}
					goto IL_03e8;
					IL_04d0:
					num = 30;
					break;
					IL_049b:
					num = 20;
					break;
					IL_01e1:
					num = 9;
					break;
				}
			}
		}
	}
}

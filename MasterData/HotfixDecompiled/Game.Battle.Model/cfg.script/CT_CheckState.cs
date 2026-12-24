namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("状态检测", 0)]
	public class CT_CheckState : CConditionTask, IMemoryPackable<CT_CheckState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckStateFormatter : MemoryPackFormatter<CT_CheckState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckState value)
			{
				CT_CheckState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckState value)
			{
				cfg.script.CT_CheckState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[LubanName("Target")]
		[MemoryPackOrder(0)]
		public ECheckUnitTarget Target;

		[ExcelInLine(";")]
		[fsSerializeAs("v")]
		[LubanName("StateList")]
		[MemoryPackOrder(1)]
		public List<cfg.action.EActionType> StateList;

		public const int __ID__ = -1123530444;

		[MemoryPackConstructor]
		public CT_CheckState()
		{
		}

		public CT_CheckState(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					cfg.action.EActionType item = (cfg.action.EActionType)((ByteBuf)(_buf)).ReadInt();
					StateList.Add(item);
					num3 += 1;
					break;
				}
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor(_buf);
					Target = (ECheckUnitTarget)((ByteBuf)(_buf)).ReadInt();
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					StateList = new List<cfg.action.EActionType>(num2);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 0;
			}
		}

		public static CT_CheckState DeserializeCT_CheckState(ByteBuf _buf)
		{
			return new CT_CheckState(_buf);
		}

		public override int GetTypeId()
		{
			return -1123530444;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Target:";
			array[3] = Target.ToString();
			array[4] = ",StateList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.action.EActionType>)(StateList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckState()
		{
			cfg.script.CT_CheckState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2025_default;
			__obf_state_2025_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ECheckUnitTarget>)(new UnmanagedFormatter<ECheckUnitTarget>()));
				goto IL_0097;
			__obf_state_2025_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckState[]>())
				{
					goto __obf_state_2025_2;
				}
				goto IL_00dd;
			__obf_state_2025_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.action.EActionType>>())
				{
					goto __obf_state_2025_3;
				}
				goto IL_006b;
			__obf_state_2025_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ECheckUnitTarget>())
				{
					goto __obf_state_2025_6;
				}
				goto IL_0097;
			__obf_state_2025_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
				return;
			__obf_state_2025_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckState>())
				{
					goto __obf_state_2025_5;
				}
				goto IL_0104;
			__obf_state_2025_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.action.EActionType>>)(new ListFormatter<cfg.action.EActionType>()));
				goto IL_006b;
			__obf_state_2025_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckState>)(new CT_CheckStateFormatter()));
				goto IL_0104;
			__obf_state_2025_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_2025_7;
				}
				return;
			__obf_state_2025_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckState[]>)(new ArrayFormatter<CT_CheckState>()));
					goto IL_00dd;
				}
			IL_0097:
				goto __obf_state_2025_8;
			IL_0104:
				goto __obf_state_2025_0;
			IL_00dd:
				goto __obf_state_2025_9;
			IL_006b:
				goto __obf_state_2025_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Target);
			writer.WriteValue(in value.StateList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckState? value)
		{
			int num = 41;
			ECheckUnitTarget target = default;
			byte b = default;
			List<cfg.action.EActionType> stateList = default;
			bool invert = default;
			byte b2 = default;
			CT_CheckState cT_CheckState = default;
			bool isUserDisabled = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					value = new CT_CheckState();
					num = (MemoryPackSerializer.release ? 25 : 37);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckUnitTarget>(out target);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0670;
				case 23:
					value.Target = target;
					goto IL_029c;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref stateList);
					_ = 4;
					goto IL_0670;
				case 22:
					num = ((value != null) ? 39 : 11);
					break;
				case 21:
					value.Invert = invert;
					goto IL_0526;
				case 37:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02cb;
				case 19:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0689;
				case 29:
					num = ((b <= b2) ? 22 : 13);
					break;
				case 30:
				{
					CT_CheckState? obj = value;
					if (obj == null)
					{
						cT_CheckState = obj;
						num = 14;
					}
					else
					{
						cT_CheckState = obj;
						num = 12;
					}
					break;
				}
				case 36:
					value.Invert = invert;
					goto IL_0635;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_02cb;
				case 1:
					value.StateList = stateList;
					goto IL_014f;
				case 25:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0167;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 29 : 2);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_0670;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0670;
				case 10:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0635;
				case 24:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_029c;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0670;
				case 34:
					num2 = 4;
					goto IL_0689;
				case 39:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					target = value.Target;
					stateList = value.StateList;
					goto IL_024e;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0167;
				case 32:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_04b7;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckState)), ((b2)), ((b)));
					goto IL_014f;
				case 11:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					target = (ECheckUnitTarget)(0);
					stateList = null;
					goto IL_024e;
				case 8:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0526;
				case 28:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_014f;
				case 26:
					value.StateList = stateList;
					goto IL_014f;
				case 35:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_014f;
				case 14:
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0670;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 34 : 19);
					}
					else
					{
						num = 20;
					}
					break;
				case 20:
					value = null;
					goto IL_014f;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Target = target;
					value.StateList = stateList;
					goto IL_014f;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref stateList);
					if (b != 4)
					{
					}
					goto IL_0670;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckUnitTarget>(out target);
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0670;
				case 2:
					num = ((value != null) ? 16 : 17);
					break;
				case 16:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					target = value.Target;
					stateList = value.StateList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckUnitTarget>(out target);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref stateList);
					goto IL_00bf;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ECheckUnitTarget>(out isUserDisabled, out invert, out target);
					stateList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.action.EActionType>>();
					goto IL_0541;
				case 18:
					if (value != null)
					{
						goto IL_00bf;
					}
					goto IL_0541;
				case 38:
					value.Target = target;
					goto IL_04b7;
				case 12:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckState)).OnAfterDeserialize();
						return;
					}
					IL_0541:
					num = 0;
					break;
					IL_00bf:
					num = 15;
					break;
					IL_0167:
					num = 10;
					break;
					IL_014f:
					num = 30;
					break;
					IL_0635:
					num = 24;
					break;
					IL_0670:
					num = 18;
					break;
					IL_04b7:
					num = 35;
					break;
					IL_024e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 31 : 7);
						break;
					}
					goto IL_0670;
					IL_029c:
					num = 28;
					break;
					IL_0689:
					num3 = num2;
					num = 4;
					break;
					IL_02cb:
					num = 8;
					break;
					IL_0526:
					num = 32;
					break;
				}
			}
		}
	}
}

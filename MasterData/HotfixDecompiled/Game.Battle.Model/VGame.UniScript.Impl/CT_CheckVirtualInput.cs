namespace VGame.UniScript.Impl
{
	[Name("检查输入", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckVirtualInput : ConditionTask, IMemoryPackable<CT_CheckVirtualInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckVirtualInputFormatter : MemoryPackFormatter<CT_CheckVirtualInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckVirtualInput value)
			{
				CT_CheckVirtualInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckVirtualInput value)
			{
				CT_CheckVirtualInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("InputKey")]
		[MemoryPackOrder(0)]
		public List<TInputListen> InputKey = new List<TInputListen>();

		[fsSerializeAs("checkMode")]
		[MemoryPackOrder(1)]
		public ConditionList.ConditionsCheckMode checkMode;

		protected override string info
		{
			get
			{
				int num2 = default;
				string text2 = default;
				object obj = default;
				string text = default;
								goto __obf_state_2051_default;
				__obf_state_2051_2:
					if (num2 < InputKey.Count)
					{
						goto __obf_state_2051_1;
					}
					return text2;
				__obf_state_2051_default:
					obj = ((checkMode == ConditionList.ConditionsCheckMode.AllTrueRequired) ? "&&" : "||");
					goto __obf_state_2051_5;
				__obf_state_2051_4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004b;
				__obf_state_2051_1:
					text2 = $"{text2}{InputKey[num2].key}";
					if (num2 != InputKey.Count - (1))
					{
						goto __obf_state_2051_3;
					}
					goto IL_0039;
				__obf_state_2051_3:
					text2 = text2 + " " + text + " ";
					goto IL_0039;
				__obf_state_2051_5:
					{
						text = (string)obj;
						text2 = "输入：";
						num2 = 0;
						goto IL_004b;
					}
				IL_0039:
					goto __obf_state_2051_4;
				IL_004b:
					goto __obf_state_2051_2;


			}
		}

		static CT_CheckVirtualInput()
		{
			CT_CheckVirtualInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2052_default;
			__obf_state_2052_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TInputListen>>)(new ListFormatter<TInputListen>()));
				goto IL_0047;
			__obf_state_2052_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
				return;
			__obf_state_2052_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckVirtualInput>)(new CT_CheckVirtualInputFormatter()));
				goto IL_0063;
			__obf_state_2052_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckVirtualInput>())
				{
					goto __obf_state_2052_5;
				}
				goto IL_0063;
			__obf_state_2052_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckVirtualInput[]>)(new ArrayFormatter<CT_CheckVirtualInput>()));
				goto IL_009a;
			__obf_state_2052_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckVirtualInput[]>())
				{
					goto __obf_state_2052_2;
				}
				goto IL_009a;
			__obf_state_2052_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TInputListen>>())
				{
					goto __obf_state_2052_0;
				}
				goto IL_0047;
			__obf_state_2052_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
					{
						goto __obf_state_2052_3;
					}
					return;
				}
			IL_0063:
				goto __obf_state_2052_1;
			IL_009a:
				goto __obf_state_2052_7;
			IL_0047:
				goto __obf_state_2052_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckVirtualInput? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			ListFormatter.SerializePackable(ref writer, value.InputKey);
			writer.WriteUnmanaged(in value.checkMode);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckVirtualInput? value)
		{
			int num = 23;
			List<TInputListen> inputKey = default;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			byte b2 = default;
			int num3 = default;
			CT_CheckVirtualInput cT_CheckVirtualInput = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 27:
					ListFormatter.DeserializePackable(ref reader, ref inputKey);
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_047c;
				case 36:
					num2 = 4;
					goto IL_067e;
				case 31:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					inputKey = value.InputKey;
					conditionsCheckMode = value.checkMode;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					ListFormatter.DeserializePackable(ref reader, ref inputKey);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					goto IL_04bd;
				case 9:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_031d;
				case 17:
					num = ((b > b2) ? 11 : 0);
					break;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckVirtualInput)), ((b2)), ((b)));
					goto IL_043e;
				case 10:
					value.InputKey = inputKey;
					goto IL_0274;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					inputKey = ListFormatter.DeserializePackable<TInputListen>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					goto IL_040b;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_047c;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_03df;
				case 34:
					value.checkMode = conditionsCheckMode;
					goto IL_043e;
				case 12:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03a3;
				case 19:
					value = new CT_CheckVirtualInput();
					num = (MemoryPackSerializer.release ? 15 : 35);
					break;
				case 13:
					value = null;
					goto IL_043e;
				case 15:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_03df;
				case 3:
					value.Invert = invert;
					goto IL_03a3;
				case 2:
					num = ((value != null) ? 31 : 37);
					break;
				case 24:
					num2 = 4;
					goto IL_067e;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_047c;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_047c;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_043e;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_047c;
				case 6:
					return;
				case 14:
					if (value == null)
					{
						goto IL_040b;
					}
					goto IL_04bd;
				case 41:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.InputKey = inputKey;
					value.checkMode = conditionsCheckMode;
					goto IL_043e;
				case 40:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 2);
					break;
				case 32:
					ListFormatter.DeserializePackable(ref reader, ref inputKey);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_047c;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					inputKey = value.InputKey;
					conditionsCheckMode = value.checkMode;
					goto IL_0374;
				case 29:
					value.Invert = invert;
					goto IL_05b8;
				case 28:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					inputKey = null;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)(0);
					goto IL_0374;
				case 20:
				{
					CT_CheckVirtualInput? obj = value;
					if (obj == null)
					{
						cT_CheckVirtualInput = obj;
						num = 6;
					}
					else
					{
						cT_CheckVirtualInput = obj;
						num = 8;
					}
					break;
				}
				case 33:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0274;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_047c;
				case 42:
					value.checkMode = conditionsCheckMode;
					goto IL_043e;
				case 5:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_05b8;
				case 0:
					num = ((value == null) ? 28 : 4);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 36);
					}
					else
					{
						num = 13;
					}
					break;
				case 38:
					value.InputKey = inputKey;
					goto IL_031d;
				case 22:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_043e;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					_ = 4;
					goto IL_047c;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_0565;
				case 35:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0565;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckVirtualInput)).OnAfterDeserialize();
						return;
					}
					IL_0565:
					num = 12;
					break;
					IL_047c:
					num = 14;
					break;
					IL_031d:
					num = 22;
					break;
					IL_04bd:
					num = 41;
					break;
					IL_03a3:
					num = 33;
					break;
					IL_03df:
					num = 5;
					break;
					IL_05b8:
					num = 9;
					break;
					IL_0374:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 7);
						break;
					}
					goto IL_047c;
					IL_040b:
					num = 19;
					break;
					IL_0274:
					num = 39;
					break;
					IL_043e:
					num = 20;
					break;
					IL_067e:
					num3 = num2;
					num = 40;
					break;
				}
			}
		}
	}
}

namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class SetEnumFlag : ActionTask, IMemoryPackable<SetEnumFlag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetEnumFlagFormatter : MemoryPackFormatter<SetEnumFlag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetEnumFlag value)
			{
				SetEnumFlag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetEnumFlag value)
			{
				SetEnumFlag.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetEnumFlag?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("Variable")]
		[MemoryPackOrder(0)]
		[BlackboardOnly]
		[RequiredField]
		public BBObjectParameter Variable = new BBObjectParameter(typeof(Enum));

		[fsSerializeAs("Flag")]
		[MemoryPackOrder(1)]
		public BBObjectParameter Flag = new BBObjectParameter(typeof(Enum));

		[fsSerializeAs("Clear")]
		[MemoryPackOrder(2)]
		public BBParameter<bool> Clear = new BBParameter<bool>();

		protected override string info
		{
			get
			{
				int num = 3;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 2:
						obj = obj2;
						text = "Clear";
						goto IL_0061;
					case 1:
						obj = obj2;
						text = "Set";
						goto IL_0061;
					case 0:
						{
							return string.Format((string)format, arg, Variable, Flag);
						}
						IL_0061:
						arg = text;
						format = obj;
						num = 0;
						continue;
					}
					if (!((BBParameter<bool>)(Clear)).value)
					{
						obj2 = "{0} {1} for {2} flag";
						num = 1;
					}
					else
					{
						obj2 = "{0} {1} for {2} flag";
						num = 2;
					}
				}
			}
		}

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a5;
			IL_00a5:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = (int)((BBObjectParameter)(Variable)).value;
					num = ((!((BBParameter<bool>)(Clear)).value) ? 1 : 4);
					continue;
				case 4:
					num2 = ExprUtility.And((num2), (~(int)((BBObjectParameter)(Flag)).value));
					goto IL_0062;
				case 1:
					num2 |= (int)((BBObjectParameter)(Flag)).value;
					goto IL_0062;
				case 2:
					{
						((BBObjectParameter)(Variable)).value = (Enum.ToObject(((Variable)(((BBParameter)(Variable)).varRef)).varType, num2));
						((ActionTask)(this)).EndAction();
						return;
					}
					IL_0062:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((145627203));
			goto IL_00a5;
		}

		static SetEnumFlag()
		{
			SetEnumFlag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_39_default;
			__obf_state_39_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SetEnumFlag[]>())
				{
					goto __obf_state_39_1;
				}
				return;
			__obf_state_39_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetEnumFlag>())
				{
					goto __obf_state_39_0;
				}
				goto IL_002c;
			__obf_state_39_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetEnumFlag[]>)(new ArrayFormatter<SetEnumFlag>()));
				return;
			__obf_state_39_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetEnumFlag>)(new SetEnumFlagFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_39_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetEnumFlag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.Variable);
			writer.WritePackable(in value.Flag);
			writer.WritePackable(in value.Clear);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetEnumFlag? value)
		{
			int num = 10;
			byte b = default;
			SetEnumFlag setEnumFlag = default;
			bool isUserDisabled = default;
			byte b2 = default;
			BBParameter<bool> clear = default;
			BBObjectParameter variable = default;
			BBObjectParameter flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 32:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03f2;
				case 18:
				{
					SetEnumFlag? obj = value;
					if (obj == null)
					{
						setEnumFlag = obj;
						num = 42;
					}
					else
					{
						setEnumFlag = obj;
						num = 23;
					}
					break;
				}
				case 16:
					value = new SetEnumFlag();
					num = (MemoryPackSerializer.release ? 5 : 4);
					break;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_00fa;
				case 20:
					num = ((value != null) ? 28 : 15);
					break;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetEnumFlag)), ((b2)), ((b)));
					goto IL_03f2;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0618;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&clear)));
					_ = 4;
					goto IL_04d0;
				case 19:
					isUserDisabled = value._isUserDisabled;
					variable = value.Variable;
					flag = value.Flag;
					clear = value.Clear;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&variable)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&clear)));
					goto IL_0185;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					variable = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					flag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					clear = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<bool>>();
					goto IL_01c9;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_03f2;
				case 13:
					num2 = 4;
					goto IL_0686;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					variable = null;
					flag = null;
					clear = null;
					goto IL_0540;
				case 6:
					value = null;
					goto IL_03f2;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_04d0;
				case 35:
					value.Variable = variable;
					goto IL_01d5;
				case 3:
					num2 = 4;
					goto IL_0686;
				case 30:
					num = ((value != null) ? 19 : 14);
					break;
				case 25:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0648;
				case 5:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_00fa;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_04d0;
				case 42:
					return;
				case 7:
					value.Variable = variable;
					goto IL_0648;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 0);
					break;
				case 8:
					value.Flag = flag;
					goto IL_029b;
				case 39:
					if (value != null)
					{
						goto IL_0185;
					}
					goto IL_01c9;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&variable)));
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_04d0;
				case 31:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_040a;
				case 2:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_029b;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&clear)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_04d0;
				case 22:
					value.Clear = clear;
					goto IL_03f2;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_04d0;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.Variable = variable;
					value.Flag = flag;
					value.Clear = clear;
					goto IL_03f2;
				case 0:
					num = ((b <= b2) ? 20 : 17);
					break;
				case 36:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01d5;
				case 38:
					value.Clear = clear;
					goto IL_03f2;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&variable)));
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_04d0;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_04d0;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0618;
				case 41:
					value.Flag = flag;
					goto IL_040a;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 3 : 13);
					}
					else
					{
						num = 6;
					}
					break;
				case 28:
					isUserDisabled = value._isUserDisabled;
					variable = value.Variable;
					flag = value.Flag;
					clear = value.Clear;
					goto IL_0540;
				case 23:
					{
						((Task)(setEnumFlag)).OnAfterDeserialize();
						return;
					}
					IL_0540:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 21);
						break;
					}
					goto IL_04d0;
					IL_00fa:
					num = 25;
					break;
					IL_0686:
					num3 = num2;
					num = 9;
					break;
					IL_01c9:
					num = 16;
					break;
					IL_040a:
					num = 32;
					break;
					IL_0185:
					num = 11;
					break;
					IL_029b:
					num = 24;
					break;
					IL_04d0:
					num = 39;
					break;
					IL_0618:
					num = 36;
					break;
					IL_0648:
					num = 2;
					break;
					IL_01d5:
					num = 31;
					break;
					IL_03f2:
					num = 18;
					break;
				}
			}
		}
	}
}

namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class SetEnum : ActionTask, IMemoryPackable<SetEnum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetEnumFormatter : MemoryPackFormatter<SetEnum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetEnum value)
			{
				SetEnum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetEnum value)
			{
				SetEnum.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetEnum?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[RequiredField]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBObjectParameter valueA = new BBObjectParameter(typeof(Enum));

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(1)]
		public BBObjectParameter valueB = new BBObjectParameter(typeof(Enum));

		protected override string info => ZString.Concat((BBObjectParameter)(valueA), (string)(" = "), (BBObjectParameter)(valueB));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBObjectParameter)(valueA)).value = (((BBObjectParameter)(valueB)).value);
				((ActionTask)(this)).EndAction();
				return;
			}
			TraceRt.E0((92696985));
			goto IL_002f;
		}

		static SetEnum()
		{
			SetEnum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_38_default;
			__obf_state_38_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetEnum>)(new SetEnumFormatter()));
				goto IL_0026;
			__obf_state_38_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SetEnum[]>())
				{
					goto __obf_state_38_1;
				}
				return;
			__obf_state_38_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetEnum>())
				{
					goto __obf_state_38_2;
				}
				goto IL_0026;
			__obf_state_38_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetEnum[]>)(new ArrayFormatter<SetEnum>()));
					return;
				}
			IL_0026:
				goto __obf_state_38_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetEnum? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.valueA);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetEnum? value)
		{
			int num = 26;
			BBObjectParameter bBObjectParameter2 = default;
			byte b = default;
			SetEnum setEnum = default;
			byte b2 = default;
			int num2 = default;
			BBObjectParameter bBObjectParameter = default;
			bool isUserDisabled = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter2)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0320;
				case 3:
					value = null;
					goto IL_00ca;
				case 6:
				{
					SetEnum? obj = value;
					if (obj == null)
					{
						setEnum = obj;
						num = 27;
					}
					else
					{
						setEnum = obj;
						num = 9;
					}
					break;
				}
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 2 : 17);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 3;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 4;
					break;
				case 32:
					value.valueB = bBObjectParameter;
					goto IL_00ca;
				case 10:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_045c;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0115;
				case 17:
					num = ((value == null) ? 21 : 1);
					break;
				case 20:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0115;
				case 8:
					value.valueB = bBObjectParameter;
					goto IL_00ca;
				case 33:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_00ca;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0320;
				case 0:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0172;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetEnum)), ((b2)), ((b)));
					goto IL_00ca;
				case 5:
					value = new SetEnum();
					num = ((!MemoryPackSerializer.release) ? 0 : 20);
					break;
				case 27:
					return;
				case 14:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_00ca;
				case 2:
					num = ((b <= b2) ? 28 : 18);
					break;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBObjectParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					bBObjectParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					goto IL_0314;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0320;
				case 29:
					isUserDisabled = value._isUserDisabled;
					bBObjectParameter2 = value.valueA;
					bBObjectParameter = value.valueB;
					goto IL_024d;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b != 3)
					{
					}
					goto IL_0320;
				case 30:
					if (value == null)
					{
						goto IL_0314;
					}
					goto IL_0480;
				case 24:
					value.valueA = bBObjectParameter2;
					goto IL_0361;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter2)));
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0320;
				case 28:
					num = ((value == null) ? 19 : 29);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0172;
				case 1:
					isUserDisabled = value._isUserDisabled;
					bBObjectParameter2 = value.valueA;
					bBObjectParameter = value.valueB;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					goto IL_0480;
				case 7:
					value._isUserDisabled = isUserDisabled;
					value.valueA = bBObjectParameter2;
					value.valueB = bBObjectParameter;
					goto IL_00ca;
				case 34:
					value.valueA = bBObjectParameter2;
					goto IL_045c;
				case 25:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0361;
				case 19:
					isUserDisabled = (byte)(0) != 0;
					bBObjectParameter2 = null;
					bBObjectParameter = null;
					goto IL_024d;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					_ = 3;
					goto IL_0320;
				case 9:
					{
						((Task)(setEnum)).OnAfterDeserialize();
						return;
					}
					IL_00ca:
					num = 6;
					break;
					IL_0361:
					num = 33;
					break;
					IL_0480:
					num = 7;
					break;
					IL_024d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 15);
						break;
					}
					goto IL_0320;
					IL_0320:
					num = 30;
					break;
					IL_0314:
					num = 5;
					break;
					IL_0115:
					num = 10;
					break;
					IL_045c:
					num = 14;
					break;
					IL_0172:
					num = 25;
					break;
				}
			}
		}
	}
}

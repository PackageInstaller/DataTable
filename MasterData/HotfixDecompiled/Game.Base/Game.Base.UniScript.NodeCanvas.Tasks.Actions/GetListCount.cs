namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class GetListCount : ActionTask, IMemoryPackable<GetListCount>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetListCountFormatter : MemoryPackFormatter<GetListCount>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListCount value)
			{
				GetListCount.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetListCount value)
			{
				GetListCount.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GetListCount?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<IList> targetList;

		[BlackboardOnly]
		public BBParameter<int> saveAs;

		protected override string info => ZString.Format((string)("{0} = {1}.Count"), (BBParameter<int>)(saveAs), (BBParameter<IList>)(targetList));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BBParameter<int>)(saveAs)).value = (((BBParameter<IList>)(targetList)).value.Count);
				((ActionTask)(this)).EndAction((((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-725491441), (-377824117))));
			goto IL_0020;
		}

		static GetListCount()
		{
			GetListCount.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_35_default;
			__obf_state_35_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetListCount[]>)(new ArrayFormatter<GetListCount>()));
				return;
			__obf_state_35_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetListCount>)(new GetListCountFormatter()));
				goto IL_002f;
			__obf_state_35_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetListCount>())
				{
					goto __obf_state_35_0;
				}
				goto IL_002f;
			__obf_state_35_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GetListCount[]>())
					{
						goto __obf_state_35_1;
					}
					return;
				}
			IL_002f:
				goto __obf_state_35_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListCount? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetListCount? value)
		{
			int num = 0;
			GetListCount getListCount = default;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
				{
					GetListCount? obj = value;
					if (obj == null)
					{
						getListCount = obj;
						num = 14;
					}
					else
					{
						getListCount = obj;
						num = 11;
					}
					break;
				}
				case 9:
					isUserDisabled = value._isUserDisabled;
					goto IL_0238;
				case 19:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0238;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetListCount)), ((b2)), ((b)));
					goto IL_01d9;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 18);
					}
					else
					{
						num = 5;
					}
					break;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_01d9;
				case 12:
					num = ((b > b2) ? 23 : 24);
					break;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
					}
					goto IL_0247;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d9;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d9;
				case 13:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0330;
				case 18:
					num3 = 1;
					goto IL_0330;
				case 14:
					return;
				case 15:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 12);
					break;
				case 22:
					value = new GetListCount();
					num = (MemoryPackSerializer.release ? 8 : 7);
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d9;
				case 21:
					if (value != null)
					{
						goto IL_01b0;
					}
					goto IL_0286;
				case 6:
					num = ((value == null) ? 16 : 10);
					break;
				case 5:
					value = null;
					goto IL_01d9;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0286;
				case 24:
					num = ((value != null) ? 9 : 19);
					break;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0247;
				case 8:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_01d9;
				case 10:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_01b0;
				case 11:
					{
						((Task)(getListCount)).OnAfterDeserialize();
						return;
					}
					IL_01d9:
					num = 1;
					break;
					IL_01b0:
					num = 4;
					break;
					IL_0286:
					num = 22;
					break;
					IL_0238:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 3);
						break;
					}
					goto IL_0247;
					IL_0247:
					num = 21;
					break;
					IL_0330:
					num2 = num3;
					num = 15;
					break;
				}
			}
		}
	}
}

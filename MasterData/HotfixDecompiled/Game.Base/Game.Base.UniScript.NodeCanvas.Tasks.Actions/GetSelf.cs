namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Stores the agent gameobject on the blackboard.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GetSelf : ActionTask, IMemoryPackable<GetSelf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetSelfFormatter : MemoryPackFormatter<GetSelf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetSelf value)
			{
				GetSelf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetSelf value)
			{
				GetSelf.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GetSelf?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("saveAs")]
		[MemoryPackOrder(0)]
		public BBParameter<IUniAgent> saveAs;

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BBParameter<IUniAgent>)(saveAs)).value = (IUniAgent)(((Task)(this)).agent);
				((ActionTask)(this)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			}
			TraceRt.E0((278736836));
			goto IL_003a;
		}

		static GetSelf()
		{
			GetSelf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_32_default;
			__obf_state_32_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GetSelf[]>())
				{
					goto __obf_state_32_3;
				}
				return;
			__obf_state_32_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetSelf>())
				{
					goto __obf_state_32_1;
				}
				goto IL_006c;
			__obf_state_32_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetSelf>)(new GetSelfFormatter()));
				goto IL_006c;
			__obf_state_32_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetSelf[]>)(new ArrayFormatter<GetSelf>()));
					return;
				}
			IL_006c:
				goto __obf_state_32_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetSelf? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.saveAs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetSelf? value)
		{
			int num = 21;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			GetSelf getSelf = default;
			BBParameter<IUniAgent> bBParameter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetSelf)), ((b2)), ((b)));
					goto IL_02f3;
				case 16:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_02f3;
				case 9:
					num = ((b <= b2) ? 11 : 28);
					break;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_017b;
				case 3:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_017b;
				case 6:
				{
					GetSelf? obj = value;
					if (obj == null)
					{
						getSelf = obj;
						num = 17;
					}
					else
					{
						getSelf = obj;
						num = 23;
					}
					break;
				}
				case 5:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.saveAs;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IUniAgent>?*)((UIntPtr)(&bBParameter)));
					goto IL_037f;
				case 15:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 26);
					break;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0281;
				case 26:
					num = ((value == null) ? 18 : 5);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 15;
					}
					else
					{
						num = 14;
					}
					break;
				case 19:
					value.saveAs = bBParameter;
					goto IL_02f3;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0281;
				case 2:
					value.saveAs = bBParameter;
					goto IL_02f3;
				case 0:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_01f5;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<IUniAgent>>();
					goto IL_010a;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_01f5;
				case 14:
					value = null;
					goto IL_02f3;
				case 11:
					num = ((value != null) ? 20 : 27);
					break;
				case 1:
					if (value == null)
					{
						goto IL_010a;
					}
					goto IL_037f;
				case 13:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02f3;
				case 27:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					goto IL_00df;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IUniAgent>?*)((UIntPtr)(&bBParameter)));
					_ = 2;
					goto IL_0281;
				case 12:
					value = new GetSelf();
					num = (MemoryPackSerializer.release ? 0 : 3);
					break;
				case 4:
					value._isUserDisabled = isUserDisabled;
					value.saveAs = bBParameter;
					goto IL_02f3;
				case 20:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.saveAs;
					goto IL_00df;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<IUniAgent>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
					}
					goto IL_0281;
				case 17:
					return;
				case 23:
					{
						((Task)(getSelf)).OnAfterDeserialize();
						return;
					}
					IL_00df:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 7);
						break;
					}
					goto IL_0281;
					IL_0281:
					num = 1;
					break;
					IL_010a:
					num = 12;
					break;
					IL_017b:
					num = 16;
					break;
					IL_01f5:
					num = 13;
					break;
					IL_037f:
					num = 4;
					break;
					IL_02f3:
					num = 6;
					break;
				}
			}
		}
	}
}

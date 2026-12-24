namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Returns whether the input object is of type T as well as the object itself for convenience.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IsOfType : PureFunctionNode<bool, object, Type>, IMemoryPackable<IsOfType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IsOfTypeFormatter : MemoryPackFormatter<IsOfType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IsOfType value)
			{
				IsOfType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IsOfType value)
			{
				IsOfType.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IsOfType?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public object OBJECT
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				IsOfType isOfType = default;
				object obj = default;
				while (true)
				{
					IsOfType isOfType2;
					object obj2;
					switch (num)
					{
					case 2:
						isOfType2 = isOfType;
						obj2 = obj;
						TraceRt.WO((obj2), (335427439));
						goto IL_004b;
					default:
						isOfType2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							isOfType = isOfType2;
							num = 2;
							break;
						}
						goto IL_004b;
					case 1:
						{
							isOfType.<OBJECT>k__BackingField = obj;
							return;
						}
						IL_004b:
						obj = obj2;
						isOfType = isOfType2;
						num = 1;
						break;
					}
				}
			}
		}

		public override bool Invoke(object OBJECT, Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Type)(type)).RTIsAssignableFrom((Type)(OBJECT.GetType()));
				case 0:
					((IsOfType)(this)).OBJECT = (OBJECT);
					num = ((OBJECT != null) ? 3 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1772572727), (-1909592449))));
			goto IL_006d;
		}

		static IsOfType()
		{
			IsOfType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_121_default;
			__obf_state_121_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IsOfType>())
				{
					goto __obf_state_121_2;
				}
				goto IL_0066;
			__obf_state_121_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IsOfType[]>)(new ArrayFormatter<IsOfType>()));
				return;
			__obf_state_121_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IsOfType>)(new IsOfTypeFormatter()));
				goto IL_0066;
			__obf_state_121_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IsOfType[]>())
					{
						goto __obf_state_121_0;
					}
					return;
				}
			IL_0066:
				goto __obf_state_121_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IsOfType? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IsOfType? value)
		{
			int num = 6;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					value = new IsOfType();
					_ = MemoryPackSerializer.release;
					return;
				case 10:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0157;
				case 9:
					num3 = 0;
					goto IL_0157;
				case 3:
					if (value == null)
					{
						goto IL_012c;
					}
					return;
				case 4:
					b = (byte)num2;
					num = ((b2 == b) ? 3 : 1);
					break;
				case 7:
					if (value == null)
					{
						goto IL_012c;
					}
					return;
				case 0:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 10);
					}
					else
					{
						num = 5;
					}
					break;
				case 5:
					value = null;
					return;
				case 1:
					num = ((b2 <= b) ? 0 : 2);
					break;
				case 2:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IsOfType)), ((b)), ((b2)));
						return;
					}
					IL_0157:
					num2 = num3;
					num = 4;
					break;
					IL_012c:
					num = 8;
					break;
				}
			}
		}
	}
}

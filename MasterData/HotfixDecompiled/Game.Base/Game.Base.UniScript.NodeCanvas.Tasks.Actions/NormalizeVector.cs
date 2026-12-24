namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class NormalizeVector : ActionTask, IMemoryPackable<NormalizeVector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NormalizeVectorFormatter : MemoryPackFormatter<NormalizeVector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NormalizeVector value)
			{
				NormalizeVector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NormalizeVector value)
			{
				NormalizeVector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(NormalizeVector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("targetVector")]
		[MemoryPackOrder(0)]
		public BBParameter<TSVector> targetVector;

		[fsSerializeAs("multiply")]
		[MemoryPackOrder(1)]
		public BBParameter<FP> multiply = (BBParameter<FP>)((FP)(ExprUtility.Xor((-2097817526), (-2097817525))));

		protected unsafe override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				BBParameter<TSVector> bBParameter = targetVector;
				TSVector tSVector = ((BBParameter<TSVector>)(targetVector)).value;
				((BBParameter<TSVector>)(bBParameter)).value = ((((TSVector*)((nint)(&tSVector)))->normalized) * (((BBParameter<FP>)(multiply)).value));
				((ActionTask)(this)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			}
			}
			TraceRt.E0((131231134));
			goto IL_0021;
		}

		static NormalizeVector()
		{
			NormalizeVector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<NormalizeVector[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NormalizeVector>)(new NormalizeVectorFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<NormalizeVector>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NormalizeVector[]>)(new ArrayFormatter<NormalizeVector>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NormalizeVector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.targetVector);
			writer.WritePackable(in value.multiply);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NormalizeVector? value)
		{
			int num = 11;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			BBParameter<TSVector> bBParameter = default;
			BBParameter<FP> bBParameter2 = default;
			NormalizeVector normalizeVector = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_038c;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NormalizeVector)), ((b2)), ((b)));
					goto IL_02fb;
				case 34:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_04f1;
				case 0:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.targetVector;
					bBParameter2 = value.multiply;
					goto IL_0181;
				case 10:
					value._isUserDisabled = isUserDisabled;
					value.targetVector = bBParameter;
					value.multiply = bBParameter2;
					goto IL_02fb;
				case 14:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02fb;
				case 3:
					if (value != null)
					{
						goto IL_0204;
					}
					goto IL_0420;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					_ = 3;
					goto IL_02d7;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_04f1;
				case 20:
					num = ((b <= b2) ? 23 : 1);
					break;
				case 8:
					return;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_02d7;
				case 29:
				{
					NormalizeVector? obj = value;
					if (obj == null)
					{
						normalizeVector = obj;
						num = 8;
					}
					else
					{
						normalizeVector = obj;
						num = 19;
					}
					break;
				}
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_009f;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_02d7;
				case 33:
					value = null;
					goto IL_02fb;
				case 12:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.targetVector;
					bBParameter2 = value.multiply;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					goto IL_0204;
				case 21:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_021d;
				case 32:
					num = ((value == null) ? 18 : 12);
					break;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_009f;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_02d7;
				case 17:
					b2 = (byte)num2;
					num = ((b == b2) ? 32 : 20);
					break;
				case 27:
					value.targetVector = bBParameter;
					goto IL_038c;
				case 4:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					bBParameter2 = null;
					goto IL_0181;
				case 23:
					num = ((value != null) ? 0 : 4);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 17;
					}
					else
					{
						num = 33;
					}
					break;
				case 5:
					value = new NormalizeVector();
					num = ((!MemoryPackSerializer.release) ? 34 : 16);
					break;
				case 25:
					value.multiply = bBParameter2;
					goto IL_02fb;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_02d7;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
					}
					goto IL_02d7;
				case 26:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_02fb;
				case 28:
					value.multiply = bBParameter2;
					goto IL_02fb;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_0420;
				case 30:
					value.targetVector = bBParameter;
					goto IL_021d;
				case 19:
					{
						((Task)(normalizeVector)).OnAfterDeserialize();
						return;
					}
					IL_02fb:
					num = 29;
					break;
					IL_02d7:
					num = 3;
					break;
					IL_038c:
					num = 14;
					break;
					IL_0204:
					num = 10;
					break;
					IL_0420:
					num = 5;
					break;
					IL_04f1:
					num = 21;
					break;
					IL_0181:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 31);
						break;
					}
					goto IL_02d7;
					IL_021d:
					num = 26;
					break;
					IL_009f:
					num = 22;
					break;
				}
			}
		}
	}
}

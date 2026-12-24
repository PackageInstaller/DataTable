namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Create up to 3 floats from a Vector and save them to blackboard", "")]
	[MemoryPackable(GenerateType.Object)]
	public class DecomposeVector : ActionTask, IMemoryPackable<DecomposeVector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DecomposeVectorFormatter : MemoryPackFormatter<DecomposeVector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DecomposeVector value)
			{
				DecomposeVector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DecomposeVector value)
			{
				DecomposeVector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DecomposeVector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("targetVector")]
		[MemoryPackOrder(0)]
		public BBParameter<TSVector> targetVector;

		[BlackboardOnly]
		[fsSerializeAs("x")]
		[MemoryPackOrder(1)]
		public BBParameter<FP> x;

		[BlackboardOnly]
		[fsSerializeAs("y")]
		[MemoryPackOrder(2)]
		public BBParameter<FP> y;

		[BlackboardOnly]
		[fsSerializeAs("z")]
		[MemoryPackOrder(3)]
		public BBParameter<FP> z;

		protected override string info => ZString.Concat((string)("Decompose Vector "), (BBParameter<TSVector>)(targetVector));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BBParameter<FP>)(x)).value = (((BBParameter<TSVector>)(targetVector)).value.x);
				((BBParameter<FP>)(y)).value = (((BBParameter<TSVector>)(targetVector)).value.y);
				((BBParameter<FP>)(z)).value = (((BBParameter<TSVector>)(targetVector)).value.z);
				((ActionTask)(this)).EndAction();
				return;
			}
			TraceRt.E0((464362620));
			goto IL_0040;
		}

		static DecomposeVector()
		{
			DecomposeVector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<DecomposeVector[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DecomposeVector[]>)(new ArrayFormatter<DecomposeVector>()));
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DecomposeVector>)(new DecomposeVectorFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<DecomposeVector>())
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DecomposeVector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.targetVector);
			writer.WritePackable(in value.x);
			writer.WritePackable(in value.y);
			writer.WritePackable(in value.z);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DecomposeVector? value)
		{
			int num = 4;
			DecomposeVector decomposeVector = default;
			byte b = default;
			int num2 = default;
			BBParameter<FP> bBParameter4 = default;
			bool isUserDisabled = default;
			BBParameter<TSVector> bBParameter2 = default;
			BBParameter<FP> bBParameter = default;
			BBParameter<FP> bBParameter3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
				{
					DecomposeVector? obj = value;
					if (obj == null)
					{
						decomposeVector = obj;
						num = 24;
					}
					else
					{
						decomposeVector = obj;
						num = 2;
					}
					break;
				}
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 27;
					}
					else
					{
						num = 21;
					}
					break;
				case 37:
					value = new DecomposeVector();
					num = ((!MemoryPackSerializer.release) ? 0 : 25);
					break;
				case 39:
					value.z = bBParameter4;
					goto IL_01ad;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					bBParameter2 = null;
					bBParameter = null;
					bBParameter3 = null;
					bBParameter4 = null;
					goto IL_016d;
				case 41:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02a4;
				case 43:
					value.y = bBParameter3;
					goto IL_0678;
				case 21:
					value = null;
					goto IL_01ad;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0576;
				case 24:
					return;
				case 6:
					value.targetVector = bBParameter2;
					goto IL_0615;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0576;
				case 0:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_01d6;
				case 40:
					value._isUserDisabled = isUserDisabled;
					value.targetVector = bBParameter2;
					value.x = bBParameter;
					value.y = bBParameter3;
					value.z = bBParameter4;
					goto IL_01ad;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_0576;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter4)));
					_ = 5;
					goto IL_0576;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_0576;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0576;
				case 36:
					value.y = bBParameter3;
					goto IL_0392;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0678;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0576;
				case 7:
					isUserDisabled = value._isUserDisabled;
					bBParameter2 = value.targetVector;
					bBParameter = value.x;
					bBParameter3 = value.y;
					bBParameter4 = value.z;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter4)));
					goto IL_011b;
				case 8:
					isUserDisabled = value._isUserDisabled;
					bBParameter2 = value.targetVector;
					bBParameter = value.x;
					bBParameter3 = value.y;
					bBParameter4 = value.z;
					goto IL_016d;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DecomposeVector)), ((b2)), ((b)));
					goto IL_01ad;
				case 34:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0392;
				case 17:
					value.z = bBParameter4;
					goto IL_01ad;
				case 22:
					num = ((b <= b2) ? 28 : 31);
					break;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0576;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter4 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_05c5;
				case 11:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_01ad;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d6;
				case 19:
					num = ((value != null) ? 7 : 1);
					break;
				case 33:
					value.x = bBParameter;
					goto IL_02a4;
				case 20:
					value.targetVector = bBParameter2;
					goto IL_030b;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_048e;
				case 28:
					num = ((value != null) ? 8 : 12);
					break;
				case 27:
					b2 = (byte)num2;
					num = ((b == b2) ? 19 : 22);
					break;
				case 46:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04f2;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter4)));
					if (b != 5)
					{
					}
					goto IL_0576;
				case 14:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0615;
				case 35:
					value.x = bBParameter;
					goto IL_04f2;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0576;
				case 18:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01ad;
				case 38:
					if (value != null)
					{
						goto IL_011b;
					}
					goto IL_05c5;
				case 25:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_048e;
				case 32:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_030b;
				case 2:
					{
						((Task)(decomposeVector)).OnAfterDeserialize();
						return;
					}
					IL_01d6:
					num = 32;
					break;
					IL_04f2:
					num = 10;
					break;
					IL_0576:
					num = 38;
					break;
					IL_0615:
					num = 41;
					break;
					IL_048e:
					num = 14;
					break;
					IL_030b:
					num = 46;
					break;
					IL_05c5:
					num = 37;
					break;
					IL_0678:
					num = 11;
					break;
					IL_01ad:
					num = 45;
					break;
					IL_011b:
					num = 40;
					break;
					IL_02a4:
					num = 34;
					break;
					IL_0392:
					num = 18;
					break;
					IL_016d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 15);
						break;
					}
					goto IL_0576;
				}
			}
		}
	}
}

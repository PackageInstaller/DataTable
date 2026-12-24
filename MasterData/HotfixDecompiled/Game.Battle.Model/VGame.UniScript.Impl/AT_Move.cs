namespace VGame.UniScript.Impl
{
	[Name("移动", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_Move : SimpleTask, IMemoryPackable<AT_Move>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_MoveFormatter : MemoryPackFormatter<AT_Move>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_Move value)
			{
				AT_Move.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_Move value)
			{
				AT_Move.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ov")]
		[MemoryPackOrder(0)]
		public bool overrideVelocity;

		[fsSerializeAs("v")]
		[MemoryPackOrder(1)]
		public TSVector velocity;

		[fsSerializeAs("gr")]
		[MemoryPackOrder(2)]
		public FP gravityRate;

		[fsSerializeAs("fr")]
		[MemoryPackOrder(3)]
		public FP fRate;

		[fsSerializeAs("rv")]
		[MemoryPackOrder(4)]
		public bool randomVelocity;

		[fsSerializeAs("minV")]
		[MemoryPackOrder(5)]
		public TSVector minVelocity;

		[fsSerializeAs("maxV")]
		[MemoryPackOrder(6)]
		public TSVector maxVelocity;

		static AT_Move()
		{
			AT_Move.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2285_default;
			__obf_state_2285_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_Move>())
				{
					goto __obf_state_2285_0;
				}
				goto IL_001e;
			__obf_state_2285_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_Move[]>())
				{
					goto __obf_state_2285_1;
				}
				return;
			__obf_state_2285_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_Move>)(new AT_MoveFormatter()));
				goto IL_001e;
			__obf_state_2285_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_Move[]>)(new ArrayFormatter<AT_Move>()));
					return;
				}
			IL_001e:
				goto __obf_state_2285_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_Move? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.overrideVelocity, in value.velocity, in value.gravityRate, in value.fRate, in value.randomVelocity, in value.minVelocity, in value.maxVelocity);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_Move? value)
		{
			int num = 23;
			FP fP2 = default;
			bool flag = default;
			TSVector tSVector = default;
			TSVector tSVector2 = default;
			byte b = default;
			bool isUserDisabled = default;
			FP fP = default;
			bool flag2 = default;
			TSVector tSVector3 = default;
			int num2 = default;
			byte b2 = default;
			AT_Move aT_Move = default;
			while (true)
			{
				switch (num)
				{
				case 63:
					value.fRate = fP2;
					goto IL_026a;
				case 53:
					value.overrideVelocity = flag;
					goto IL_0a8a;
				case 21:
					value.minVelocity = tSVector;
					goto IL_08d8;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0678;
				case 48:
					if (5 <= b)
					{
						num = 63;
						break;
					}
					goto IL_026a;
				case 49:
					value._isUserDisabled = isUserDisabled;
					value.overrideVelocity = flag;
					value.velocity = tSVector2;
					value.gravityRate = fP;
					value.fRate = fP2;
					value.randomVelocity = flag2;
					value.minVelocity = tSVector;
					value.maxVelocity = tSVector3;
					goto IL_08e4;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_053b;
				case 3:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0815;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0678;
				case 18:
					if (4 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0212;
				case 29:
					value.maxVelocity = tSVector3;
					goto IL_08e4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 2;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 31;
					break;
				case 54:
					value._isUserDisabled = isUserDisabled;
					goto IL_053b;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector3);
					_ = 8;
					goto IL_0678;
				case 15:
					return;
				case 61:
					value.randomVelocity = flag2;
					goto IL_0835;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0678;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0678;
				case 52:
					value.gravityRate = fP;
					goto IL_06b5;
				case 59:
					value.maxVelocity = tSVector3;
					goto IL_08e4;
				case 6:
					value.overrideVelocity = flag;
					goto IL_0815;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0678;
				case 46:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0461;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_Move)), ((b2)), ((b)));
					goto IL_08e4;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0678;
				case 56:
					value = new AT_Move();
					num = (MemoryPackSerializer.release ? 14 : 38);
					break;
				case 30:
				{
					AT_Move? obj = value;
					if (obj == null)
					{
						aT_Move = obj;
						num = 15;
					}
					else
					{
						aT_Move = obj;
						num = 20;
					}
					break;
				}
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0678;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector3);
					if (b != 8)
					{
					}
					goto IL_0678;
				case 9:
					num = ((value == null) ? 51 : 10);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0678;
				case 5:
					num = ((b <= b2) ? 9 : 27);
					break;
				case 55:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					goto IL_08d8;
				case 37:
					value._isUserDisabled = isUserDisabled;
					goto IL_0516;
				case 41:
					num = ((value == null) ? 28 : 7);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_0678;
				case 7:
					isUserDisabled = value._isUserDisabled;
					flag = value.overrideVelocity;
					tSVector2 = value.velocity;
					fP = value.gravityRate;
					fP2 = value.fRate;
					flag2 = value.randomVelocity;
					tSVector = value.minVelocity;
					tSVector3 = value.maxVelocity;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector3);
					goto IL_03e8;
				case 43:
					if (8 <= b)
					{
						num = 59;
						break;
					}
					goto IL_08e4;
				case 11:
					if (value != null)
					{
						goto IL_03e8;
					}
					goto IL_09f1;
				case 39:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0a8a;
				case 25:
					if (8 <= b)
					{
						num = 29;
						break;
					}
					goto IL_08e4;
				case 57:
					value.randomVelocity = flag2;
					goto IL_0461;
				case 32:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0479;
				case 62:
					value.gravityRate = fP;
					goto IL_0212;
				case 26:
					value.minVelocity = tSVector;
					goto IL_0479;
				case 36:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0410;
				case 51:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tSVector2 = default;
					fP = default;
					fP2 = default;
					flag2 = (byte)(0) != 0;
					tSVector = default;
					tSVector3 = default;
					goto IL_071e;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_0678;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 41);
					break;
				case 2:
					value = null;
					goto IL_08e4;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_0678;
				case 33:
					value.velocity = tSVector2;
					goto IL_029b;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, TSVector, FP, FP, bool, TSVector, TSVector>(out isUserDisabled, out flag, out tSVector2, out fP, out fP2, out flag2, out tSVector, out tSVector3);
					goto IL_09f1;
				case 47:
					value.velocity = tSVector2;
					goto IL_0410;
				case 10:
					isUserDisabled = value._isUserDisabled;
					flag = value.overrideVelocity;
					tSVector2 = value.velocity;
					fP = value.gravityRate;
					fP2 = value.fRate;
					flag2 = value.randomVelocity;
					tSVector = value.minVelocity;
					tSVector3 = value.maxVelocity;
					goto IL_071e;
				case 64:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_06b5;
				case 58:
					value.fRate = fP2;
					goto IL_013d;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_0678;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0516;
				case 44:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_029b;
				case 17:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_013d;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0678;
				case 12:
					if (6 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0835;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 60;
						break;
					}
					goto IL_0678;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_Move)).OnAfterDeserialize();
						return;
					}
					IL_0a8a:
					num = 44;
					break;
					IL_0461:
					num = 32;
					break;
					IL_053b:
					num = 39;
					break;
					IL_013d:
					num = 12;
					break;
					IL_029b:
					num = 18;
					break;
					IL_06b5:
					num = 48;
					break;
					IL_071e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 45 : 50);
						break;
					}
					goto IL_0678;
					IL_08e4:
					num = 30;
					break;
					IL_0410:
					num = 64;
					break;
					IL_0835:
					num = 55;
					break;
					IL_0479:
					num = 25;
					break;
					IL_09f1:
					num = 56;
					break;
					IL_03e8:
					num = 49;
					break;
					IL_026a:
					num = 46;
					break;
					IL_0516:
					num = 3;
					break;
					IL_0678:
					num = 11;
					break;
					IL_0212:
					num = 17;
					break;
					IL_08d8:
					num = 43;
					break;
					IL_0815:
					num = 36;
					break;
				}
			}
		}
	}
}

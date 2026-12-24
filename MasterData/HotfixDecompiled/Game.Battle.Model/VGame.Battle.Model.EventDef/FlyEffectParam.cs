namespace VGame.Battle.Model.EventDef
{
	[MemoryPackable(GenerateType.Object)]
	public struct FlyEffectParam : IMemoryPackable<FlyEffectParam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FlyEffectParamFormatter : MemoryPackFormatter<FlyEffectParam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlyEffectParam value)
			{
				FlyEffectParam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FlyEffectParam value)
			{
				FlyEffectParam.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("path")]
		[MemoryPackOrder(0)]
		public string path;

		[fsSerializeAs("count")]
		[MemoryPackOrder(1)]
		public int count;

		[fsSerializeAs("speed")]
		[MemoryPackOrder(2)]
		public FP speed;

		[fsSerializeAs("arcOffset")]
		[MemoryPackOrder(3)]
		public FP arcOffset;

		[fsSerializeAs("arcHeight")]
		[MemoryPackOrder(4)]
		public FP arcHeight;

		[fsSerializeAs("arcRandom")]
		[MemoryPackOrder(5)]
		public FP arcRandom;

		[fsSerializeAs("arriveDistance")]
		[MemoryPackOrder(6)]
		public FP arriveDistance;

		[fsSerializeAs("fromPointID")]
		[MemoryPackOrder(7)]
		public int fromPointID;

		[fsSerializeAs("toPointID")]
		[MemoryPackOrder(8)]
		public int toPointID;

		[fsSerializeAs("fromOffset")]
		[MemoryPackOrder(9)]
		public TSVector fromOffset;

		[fsSerializeAs("toOffset")]
		[MemoryPackOrder(10)]
		public TSVector toOffset;

		static FlyEffectParam()
		{
			FlyEffectParam.RegisterFormatter();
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
					if (!MemoryPackFormatterProvider.IsRegistered<FlyEffectParam[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlyEffectParam>)(new FlyEffectParamFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FlyEffectParam>())
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlyEffectParam[]>)(new ArrayFormatter<FlyEffectParam>()));
					return;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlyEffectParam value) where TBufferWriter : class, IBufferWriter<byte>
		{
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.path);
			writer.WriteUnmanaged(in value.count, in value.speed, in value.arcOffset, in value.arcHeight, in value.arcRandom, in value.arriveDistance, in value.fromPointID, in value.toPointID, in value.fromOffset, in value.toOffset);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FlyEffectParam value)
		{
			int num = 28;
			FP fP = default;
			int num4 = default;
			byte b = default;
			TSVector tSVector2 = default;
			int num3 = default;
			byte b2 = default;
			int num6 = default;
			FP fP5 = default;
			int num2 = default;
			TSVector tSVector = default;
			FP fP2 = default;
			string text = default;
			FP fP3 = default;
			FP fP4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 38:
					value.arcRandom = fP;
					goto IL_06ca;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 8)
					{
						num = 11;
						break;
					}
					goto IL_02f2;
				case 23:
					value.toOffset = tSVector2;
					return;
				case 30:
					value = default;
					num = ((!MemoryPackSerializer.release) ? 24 : 2);
					break;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					_ = 11;
					goto IL_02f2;
				case 65:
					value.fromPointID = num4;
					goto IL_04e4;
				case 32:
					if (8 <= b)
					{
						num = 65;
						break;
					}
					goto IL_04e4;
				case 1:
					value.toOffset = tSVector2;
					return;
				case 18:
					if (10 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0521;
				case 66:
					value.count = num3;
					goto IL_0ae5;
				case 74:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0143;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 2)
					{
						num = 62;
						break;
					}
					goto IL_02f2;
				case 73:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 23;
						break;
					}
					return;
				case 52:
					b2 = (byte)num6;
					num = ((b != b2) ? 56 : 64);
					break;
				case 36:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_02c4;
				case 34:
					if (11 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP5);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_02f2;
				case 60:
					value.arcHeight = fP5;
					goto IL_02c4;
				case 4:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_014f;
				case 70:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_03a1;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
						num = 55;
						break;
					}
					goto IL_02f2;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 10)
					{
						num = 58;
						break;
					}
					goto IL_02f2;
				case 27:
					value = default;
					return;
				case 2:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0710;
				case 12:
					value.count = num3;
					goto IL_019d;
				case 43:
					if (9 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0446;
				case 42:
					value.arriveDistance = fP2;
					goto IL_03a1;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FlyEffectParam)), ((b2)), ((b)));
					return;
				case 35:
					text = null;
					num3 = 0;
					fP3 = default;
					fP4 = default;
					fP5 = default;
					fP = default;
					fP2 = default;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					tSVector = default;
					tSVector2 = default;
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 53 : 15);
						break;
					}
					goto IL_02f2;
				case 45:
					value.arcOffset = fP4;
					goto IL_0389;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_02f2;
				case 19:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0294;
				case 67:
					if (2 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0ae5;
				case 14:
					num5 = 11;
					goto IL_0b8e;
				case 33:
					value.arriveDistance = fP2;
					goto IL_0167;
				case 9:
					value.toPointID = num2;
					goto IL_0446;
				case 8:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0389;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP5);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_02f2;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_02f2;
				case 0:
					value.arcOffset = fP4;
					goto IL_0143;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 59);
					}
					else
					{
						num = 27;
					}
					break;
				case 56:
					num = ((b > b2) ? 47 : 35);
					break;
				case 10:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0167;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_02f2;
				case 17:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_096d;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 8)
					{
						num = 46;
						break;
					}
					goto IL_02f2;
				case 71:
					value.path = text;
					goto IL_02d0;
				case 51:
					value.fromOffset = tSVector;
					goto IL_0521;
				case 72:
					value.speed = fP3;
					goto IL_0938;
				case 61:
					value.fromPointID = num4;
					goto IL_04f0;
				case 64:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, FP, FP, FP, FP, int, int, TSVector, TSVector>(out num3, out fP3, out fP4, out fP5, out fP, out fP2, out num4, out num2, out tSVector, out num30);
					goto IL_02f2;
				case 49:
					value.arcHeight = fP5;
					goto IL_0294;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_02f2;
				case 69:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					goto IL_04f0;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 11)
					{
					}
					goto IL_02f2;
				case 13:
					value.toPointID = num2;
					goto IL_0662;
				case 50:
					value.arcRandom = fP;
					goto IL_014f;
				case 26:
					value.fromOffset = tSVector;
					goto IL_0b01;
				case 5:
					value.speed = fP3;
					goto IL_096d;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 75;
						break;
					}
					goto IL_02f2;
				case 48:
					value.path = text;
					goto IL_0710;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_02f2;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_02f2;
				case 59:
					num5 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0b8e;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 10)
					{
						num = 63;
						break;
					}
					goto IL_02f2;
				case 24:
					if ((1) <= b)
					{
						num = 71;
						break;
					}
					goto IL_02d0;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 2)
					{
						num = 68;
						break;
					}
					goto IL_02f2;
				case 37:
					if (3 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0938;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_02f2;
				case 20:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06ca;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_02f2;
				case 41:
					if (9 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0662;
				case 54:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0b01;
				case 57:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_019d;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_02f2;
				case 40:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
						if (b != 6)
						{
							num = 44;
							break;
						}
						goto IL_02f2;
					}
					IL_0446:
					num = 18;
					break;
					IL_019d:
					num = 17;
					break;
					IL_0710:
					num = 57;
					break;
					IL_0521:
					num = 34;
					break;
					IL_03a1:
					num = 69;
					break;
					IL_0b01:
					num = 73;
					break;
					IL_0662:
					num = 54;
					break;
					IL_014f:
					num = 10;
					break;
					IL_04f0:
					num = 43;
					break;
					IL_0938:
					num = 74;
					break;
					IL_02d0:
					num = 67;
					break;
					IL_096d:
					num = 8;
					break;
					IL_06ca:
					num = 70;
					break;
					IL_04e4:
					num = 41;
					break;
					IL_02c4:
					num = 20;
					break;
					IL_02f2:
					num = 30;
					break;
					IL_0167:
					num = 32;
					break;
					IL_0b8e:
					num6 = num5;
					num = 52;
					break;
					IL_0294:
					num = 4;
					break;
					IL_0389:
					num = 19;
					break;
					IL_0143:
					num = 36;
					break;
					IL_0ae5:
					num = 37;
					break;
				}
			}
		}
	}
}

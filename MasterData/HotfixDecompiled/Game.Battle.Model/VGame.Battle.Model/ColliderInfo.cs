namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ColliderInfo : ICollider, IMemoryPackable<ColliderInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ColliderInfoFormatter : MemoryPackFormatter<ColliderInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ColliderInfo value)
			{
				ColliderInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ColliderInfo value)
			{
				ColliderInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("colliderType")]
		[MemoryPackOrder(0)]
		public EColliderType colliderType;

		[fsSerializeAs("center")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		internal TSVector center;

		[fsSerializeAs("rotation")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		internal TSQuaternion rotation = TSQuaternion.identity;

		[fsSerializeAs("size")]
		[MemoryPackOrder(3)]
		[MemoryPackInclude]
		internal TSVector size;

		[fsSerializeAs("radius")]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		internal FP radius;

		[fsSerializeAs("height")]
		[MemoryPackOrder(5)]
		[MemoryPackInclude]
		internal FP height;

		[fsSerializeAs("ap")]
		[MemoryPackOrder(12)]
		public TSVector attackPoint;

		[fsSerializeAs("ad")]
		[MemoryPackOrder(6)]
		public bool acceptDodge = (byte)(1) != 0;

		[fsSerializeAs("aa")]
		[MemoryPackOrder(7)]
		public bool acceptAttack = (byte)(1) != 0;

		[fsSerializeAs("apa")]
		[MemoryPackOrder(8)]
		public bool acceptParry = (byte)(1) != 0;

		[fsSerializeAs("ape")]
		[MemoryPackOrder(9)]
		public bool acceptPerform = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("afa")]
		[MemoryPackOrder(10)]
		public bool acceptFakeAttack = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("fheb")]
		[MemoryPackOrder(11)]
		public bool forceHurtEffectBox;

		public int ColliderType
		{
			get
			{
				return (int)colliderType;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0068;
				IL_0068:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				ColliderInfo colliderInfo = default;
				while (true)
				{
					ColliderInfo colliderInfo2;
					int num3;
					switch (num)
					{
					case 0:
						colliderInfo2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							colliderInfo = colliderInfo2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						colliderInfo2 = colliderInfo;
						num3 = TraceRt.WI((num2), (37620631));
						goto IL_007a;
					case 1:
						{
							colliderInfo.colliderType = (EColliderType)num2;
							return;
						}
						IL_007a:
						num2 = num3;
						colliderInfo = colliderInfo2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((84340340), (value));
				goto IL_0068;
			}
		}

		public TSVector Center
		{
			get
			{
				return center;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_003b;
				IL_003b:
				num = 3;
				goto IL_0008;
				IL_0008:
				ColliderInfo colliderInfo = default;
				TSVector tSVector = default;
				while (true)
				{
					ColliderInfo colliderInfo2;
					TSVector tSVector2;
					switch (num)
					{
					case 0:
						colliderInfo2 = colliderInfo;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (213274858));
						goto IL_0079;
					case 3:
						colliderInfo2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							colliderInfo = colliderInfo2;
							num = 0;
							continue;
						}
						goto IL_0079;
					case 1:
						{
							colliderInfo.center = tSVector;
							return;
						}
						IL_0079:
						tSVector = tSVector2;
						colliderInfo = colliderInfo2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((45357005));
				goto IL_003b;
			}
		}

		public TSQuaternion Rotation
		{
			get
			{
				return rotation;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0039;
				IL_0039:
				num = 1;
				goto IL_0008;
				IL_0008:
				ColliderInfo colliderInfo = default;
				TSQuaternion tSQuaternion = default;
				while (true)
				{
					ColliderInfo colliderInfo2;
					TSQuaternion tSQuaternion2;
					switch (num)
					{
					case 0:
						colliderInfo2 = colliderInfo;
						tSQuaternion2 = __TraceHelpers.W_TSQuaternion((tSQuaternion), (337331380));
						goto IL_0088;
					case 1:
						colliderInfo2 = this;
						tSQuaternion2 = value;
						if (TraceRt.On)
						{
							tSQuaternion = tSQuaternion2;
							colliderInfo = colliderInfo2;
							num = 0;
							continue;
						}
						goto IL_0088;
					case 3:
						{
							colliderInfo.rotation = tSQuaternion;
							return;
						}
						IL_0088:
						tSQuaternion = tSQuaternion2;
						colliderInfo = colliderInfo2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((849881054), (551903883))));
				goto IL_0039;
			}
		}

		public TSVector Size
		{
			get
			{
				return size;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003b;
				IL_003b:
				num = 3;
				goto IL_0008;
				IL_0008:
				ColliderInfo colliderInfo = default;
				TSVector tSVector = default;
				while (true)
				{
					ColliderInfo colliderInfo2;
					TSVector tSVector2;
					switch (num)
					{
					case 2:
						colliderInfo2 = colliderInfo;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (404282001));
						goto IL_0082;
					case 3:
						colliderInfo2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							colliderInfo = colliderInfo2;
							num = 2;
							continue;
						}
						goto IL_0082;
					case 1:
						{
							colliderInfo.size = tSVector;
							return;
						}
						IL_0082:
						tSVector = tSVector2;
						colliderInfo = colliderInfo2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((778798866), (734705531))));
				goto IL_003b;
			}
		}

		public FP Radius
		{
			get
			{
				return radius;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				ColliderInfo colliderInfo = default;
				FP fP = default;
				while (true)
				{
					ColliderInfo colliderInfo2;
					FP fP2;
					switch (num)
					{
					case 3:
						colliderInfo2 = colliderInfo;
						fP2 = __TraceHelpers.W_FP((fP), (333052524));
						goto IL_009d;
					case 0:
						colliderInfo2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							colliderInfo = colliderInfo2;
							num = 3;
							continue;
						}
						goto IL_009d;
					case 1:
						{
							colliderInfo.radius = fP;
							return;
						}
						IL_009d:
						fP = fP2;
						colliderInfo = colliderInfo2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = ExprUtility.Multiply((1756061179), (1612277736));
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		public FP Height
		{
			get
			{
				return height;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				ColliderInfo colliderInfo = default;
				while (true)
				{
					ColliderInfo colliderInfo2;
					FP fP2;
					switch (num)
					{
					case 3:
						colliderInfo2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							colliderInfo = colliderInfo2;
							num = 1;
							continue;
						}
						goto IL_0094;
					case 1:
						colliderInfo2 = colliderInfo;
						fP2 = __TraceHelpers.W_FP((fP), (297347403));
						goto IL_0094;
					case 2:
						{
							colliderInfo.height = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						colliderInfo = colliderInfo2;
						num = 2;
						continue;
					}
					break;
				}
				int num2 = 277639823;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		static ColliderInfo()
		{
			ColliderInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2389_default;
			__obf_state_2389_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ColliderInfo[]>())
				{
					goto __obf_state_2389_2;
				}
				goto IL_006c;
			__obf_state_2389_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ColliderInfo>)(new ColliderInfoFormatter()));
				goto IL_0026;
			__obf_state_2389_4:
				if (!MemoryPackFormatterProvider.IsRegistered<EColliderType>())
				{
					goto __obf_state_2389_1;
				}
				return;
			__obf_state_2389_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EColliderType>)(new UnmanagedFormatter<EColliderType>()));
				return;
			__obf_state_2389_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ColliderInfo[]>)(new ArrayFormatter<ColliderInfo>()));
				goto IL_006c;
			__obf_state_2389_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ColliderInfo>())
					{
						goto __obf_state_2389_3;
					}
					goto IL_0026;
				}
			IL_006c:
				goto __obf_state_2389_4;
			IL_0026:
				goto __obf_state_2389_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ColliderInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.colliderType, in value.center, in value.rotation, in value.size, in value.radius, in value.height, in value.acceptDodge, in value.acceptAttack, in value.acceptParry, in value.acceptPerform, in value.acceptFakeAttack, in value.forceHurtEffectBox, in value.attackPoint);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ColliderInfo? value)
		{
			int num = 67;
			EColliderType eColliderType = default;
			FP fP = default;
			byte b = default;
			bool flag = default;
			TSVector tSVector3 = default;
			TSQuaternion tSQuaternion = default;
			TSVector tSVector2 = default;
			FP fP2 = default;
			bool flag2 = default;
			bool flag4 = default;
			bool flag6 = default;
			bool flag5 = default;
			bool flag3 = default;
			TSVector tSVector = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 89:
					value.colliderType = eColliderType;
					goto IL_0570;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0ef8;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 60;
						break;
					}
					goto IL_0ef8;
				case 65:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_077e;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderType, TSVector, TSQuaternion, TSVector, FP, FP, bool, bool, bool, bool, bool, bool, TSVector>(out eColliderType, out tSVector3, out tSQuaternion, out tSVector2, out fP, out fP2, out flag2, out flag4, out flag6, out eColliderType0, out eColliderType1, out eColliderType2, out eColliderType3);
					goto IL_0325;
				case 6:
					value.radius = fP;
					goto IL_06a2;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_0ef8;
				case 35:
					value.acceptDodge = flag2;
					goto IL_0d19;
				case 15:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0e11;
				case 17:
					value.acceptFakeAttack = flag5;
					goto IL_07d9;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 22 : 55);
					break;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != 3)
					{
						num = 64;
						break;
					}
					goto IL_0ef8;
				case 80:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0998;
				case 68:
					eColliderType = value.colliderType;
					tSVector3 = value.center;
					tSQuaternion = value.rotation;
					tSVector2 = value.size;
					fP = value.radius;
					fP2 = value.height;
					flag2 = value.acceptDodge;
					flag4 = value.acceptAttack;
					flag6 = value.acceptParry;
					flag = value.acceptPerform;
					flag5 = value.acceptFakeAttack;
					flag3 = value.forceHurtEffectBox;
					tSVector = value.attackPoint;
					goto IL_022e;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 56;
						break;
					}
					goto IL_0ef8;
				case 71:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ColliderInfo)), ((b2)), ((b)));
					return;
				case 28:
					eColliderType = value.colliderType;
					tSVector3 = value.center;
					tSQuaternion = value.rotation;
					tSVector2 = value.size;
					fP = value.radius;
					fP2 = value.height;
					flag2 = value.acceptDodge;
					flag4 = value.acceptAttack;
					flag6 = value.acceptParry;
					flag = value.acceptPerform;
					flag5 = value.acceptFakeAttack;
					flag3 = value.forceHurtEffectBox;
					tSVector = value.attackPoint;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderType>(out eColliderType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					goto IL_02d2;
				case 39:
					value.rotation = tSQuaternion;
					goto IL_077e;
				case 86:
					value.size = tSVector2;
					goto IL_0f04;
				case 66:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0f40;
				case 79:
					value.attackPoint = tSVector;
					return;
				case 47:
					value.center = tSVector3;
					goto IL_0c1f;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 9)
					{
						num = 20;
						break;
					}
					goto IL_0ef8;
				case 52:
					if (10 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0680;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 11)
					{
						num = 53;
						break;
					}
					goto IL_0ef8;
				case 34:
					value.rotation = tSQuaternion;
					goto IL_06de;
				case 61:
					if (11 <= b)
					{
						num = 17;
						break;
					}
					goto IL_07d9;
				case 63:
					if (value != null)
					{
						goto IL_02d2;
					}
					goto IL_0325;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 8)
					{
						num = 18;
						break;
					}
					goto IL_0ef8;
				case 76:
					value.attackPoint = tSVector;
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 40;
						break;
					}
					goto IL_0ef8;
				case 9:
					value.acceptPerform = flag;
					goto IL_0680;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					_ = 13;
					goto IL_0ef8;
				case 26:
					value.radius = fP;
					goto IL_0f40;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0ef8;
				case 41:
					value.acceptParry = flag6;
					goto IL_0886;
				case 12:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0a01;
				case 51:
					if ((12) <= b)
					{
						num = 84;
						break;
					}
					goto IL_0d31;
				case 14:
					if (8 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0239;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_0ef8;
				case 70:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0ae9;
				case 85:
					value.height = fP2;
					goto IL_0fd0;
				case 33:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0c1f;
				case 77:
					num = ((value == null) ? 78 : 68);
					break;
				case 1:
					value.colliderType = eColliderType;
					goto IL_0e11;
				case 58:
					value.acceptParry = flag6;
					goto IL_0ae9;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 8)
					{
						num = 21;
						break;
					}
					goto IL_0ef8;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector3);
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_0ef8;
				case 87:
					value = null;
					return;
				case 81:
					if (10 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0758;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector3);
					if (b != 2)
					{
						num = 69;
						break;
					}
					goto IL_0ef8;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderType>(out eColliderType);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_0ef8;
				case 32:
					if (13 <= b)
					{
						num = 79;
						break;
					}
					return;
				case 75:
					value = new ColliderInfo();
					num = ((!MemoryPackSerializer.release) ? 30 : 15);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 13)
					{
					}
					goto IL_0ef8;
				case 43:
					if (4 <= b)
					{
						num = 86;
						break;
					}
					goto IL_0f04;
				case 44:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06a2;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != (12))
					{
						num = 50;
						break;
					}
					goto IL_0ef8;
				case 29:
					if (9 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0886;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0ef8;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0ef8;
				case 82:
					value.acceptFakeAttack = flag5;
					goto IL_0d25;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_0ef8;
				case 90:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_06de;
				case 2:
					value.colliderType = eColliderType;
					value.center = tSVector3;
					value.rotation = tSQuaternion;
					value.size = tSVector2;
					value.radius = fP;
					value.height = fP2;
					value.acceptDodge = flag2;
					value.acceptAttack = flag4;
					value.acceptParry = flag6;
					value.acceptPerform = flag;
					value.acceptFakeAttack = flag5;
					value.forceHurtEffectBox = flag3;
					value.attackPoint = tSVector;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 13 : 13);
						num = 5;
					}
					else
					{
						num = 87;
					}
					break;
				case 37:
					if (6 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0f4c;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 72;
						break;
					}
					goto IL_0ef8;
				case 25:
					value.acceptPerform = flag;
					goto IL_0758;
				case 55:
					num = ((value == null) ? 46 : 28);
					break;
				case 48:
					if (11 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0d25;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 9)
					{
						num = 0;
						break;
					}
					goto IL_0ef8;
				case 78:
					eColliderType = (EColliderType)(0);
					tSVector3 = default;
					tSQuaternion = default;
					tSVector2 = default;
					fP = default;
					fP2 = default;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					flag6 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					flag5 = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tSVector = default;
					goto IL_022e;
				case 3:
					value.acceptAttack = flag4;
					goto IL_0998;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != (12))
					{
						num = 13;
						break;
					}
					goto IL_0ef8;
				case 74:
					value.center = tSVector3;
					goto IL_09c9;
				case 49:
					value.size = tSVector2;
					goto IL_0a01;
				case 22:
					num = ((b > b2) ? 71 : 77);
					break;
				case 7:
					if (2 <= b)
					{
						num = 74;
						break;
					}
					goto IL_09c9;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 11)
					{
						num = 24;
						break;
					}
					goto IL_0ef8;
				case 19:
					value.acceptAttack = flag4;
					goto IL_0239;
				case 83:
					if (6 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0fd0;
				case 10:
					if (13 <= b)
					{
						num = 76;
						break;
					}
					return;
				case 84:
					value.forceHurtEffectBox = flag3;
					goto IL_0d31;
				case 4:
					if ((12) <= b)
					{
						num = 16;
						break;
					}
					goto IL_09b0;
				case 16:
					value.forceHurtEffectBox = flag3;
					goto IL_09b0;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderType>(out eColliderType);
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0ef8;
				case 88:
					value.height = fP2;
					goto IL_0f4c;
				case 36:
					value.acceptDodge = flag2;
					goto IL_0245;
				case 91:
					if (7 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0d19;
				case 31:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0245;
				case 30:
					{
						if ((1) <= b)
						{
							num = 89;
							break;
						}
						goto IL_0570;
					}
					IL_0245:
					num = 14;
					break;
					IL_09b0:
					num = 10;
					break;
					IL_0e11:
					num = 33;
					break;
					IL_06de:
					num = 43;
					break;
					IL_09c9:
					num = 90;
					break;
					IL_0d19:
					num = 80;
					break;
					IL_0680:
					num = 48;
					break;
					IL_0570:
					num = 7;
					break;
					IL_0f4c:
					num = 31;
					break;
					IL_0c1f:
					num = 65;
					break;
					IL_0f40:
					num = 83;
					break;
					IL_0d25:
					num = 51;
					break;
					IL_0f04:
					num = 44;
					break;
					IL_02d2:
					num = 2;
					break;
					IL_06a2:
					num = 37;
					break;
					IL_022e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 62 : 73);
						break;
					}
					goto IL_0ef8;
					IL_0325:
					num = 75;
					break;
					IL_0758:
					num = 61;
					break;
					IL_0ef8:
					num = 63;
					break;
					IL_0998:
					num = 70;
					break;
					IL_077e:
					num = 12;
					break;
					IL_0fd0:
					num = 91;
					break;
					IL_0ae9:
					num = 81;
					break;
					IL_0239:
					num = 29;
					break;
					IL_0d31:
					num = 32;
					break;
					IL_07d9:
					num = 4;
					break;
					IL_0a01:
					num = 66;
					break;
					IL_0886:
					num = 52;
					break;
				}
			}
		}
	}
}

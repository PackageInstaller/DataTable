namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class RootMotionData : IMemoryPackable<RootMotionData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RootMotionDataFormatter : MemoryPackFormatter<RootMotionData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RootMotionData value)
			{
				RootMotionData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RootMotionData value)
			{
				RootMotionData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("rootMotionPositions")]
		[MemoryPackOrder(0)]
		public List<TSVector> rootMotionPositions;

		[fsSerializeAs("rootMotionRotations")]
		[MemoryPackOrder(1)]
		public List<TSQuaternion> rootMotionRotations;

		public RootMotionData()
		{
			rootMotionPositions = new List<TSVector>();
			rootMotionRotations = new List<TSQuaternion>();
		}

		public void GetSampleData(int frameIdx, ref TSVector displacement, ref TSQuaternion rotation)
		{
						goto __obf_state_2445_default;
			__obf_state_2445_default:
				if (frameIdx >= 0)
				{
					goto __obf_state_2445_1;
				}
				goto IL_007b;
			__obf_state_2445_3:
				displacement = rootMotionPositions[frameIdx];
				rotation = rootMotionRotations[frameIdx];
				return;
			__obf_state_2445_1:
				if (frameIdx < rootMotionPositions.Count)
				{
					goto __obf_state_2445_3;
				}
				goto IL_007b;
			__obf_state_2445_0:
				{
					List<TSVector> list = rootMotionPositions;
					displacement = list[ExprUtility.Subtract((list.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))];
					List<TSQuaternion> list2 = rootMotionRotations;
					rotation = list2[list2.Count - (1)];
					return;
				}
			IL_007b:
				goto __obf_state_2445_0;


		}

		public unsafe void GetSampleData(FP time, ref TSVector displacement, ref TSQuaternion rotation)
		{
			FP fP = (time) / (EngineTime.fixedDeltaTime_Orignal);
			int num = ((FP*)((nint)(&fP)))->AsInt();
			int num2 = num + (1);
			TSVector zero = TSVector.zero;
			TSQuaternion identity = TSQuaternion.identity;
			TSVector zero2 = TSVector.zero;
			TSQuaternion identity2 = TSQuaternion.identity;
			((RootMotionData)(this)).GetSampleData((num), ref zero, ref identity);
			((RootMotionData)(this)).GetSampleData((num2), ref zero2, ref identity2);
			FP fP2 = (time) - (((FP)(num)) * (EngineTime.fixedDeltaTime_Orignal));
			displacement = TSVector.Lerp((zero), (zero2), ((fP2) / (EngineTime.fixedDeltaTime_Orignal)));
			rotation = TSQuaternion.Slerp((identity), (identity2), ((fP2) / (EngineTime.fixedDeltaTime_Orignal)));
		}

		static RootMotionData()
		{
			RootMotionData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2446_default;
			__obf_state_2446_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RootMotionData>())
				{
					goto __obf_state_2446_2;
				}
				goto IL_00fa;
			__obf_state_2446_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RootMotionData[]>)(new ArrayFormatter<RootMotionData>()));
				goto IL_00de;
			__obf_state_2446_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TSQuaternion>>())
				{
					goto __obf_state_2446_7;
				}
				return;
			__obf_state_2446_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TSQuaternion>>)(new ListFormatter<TSQuaternion>()));
				return;
			__obf_state_2446_1:
				if (!MemoryPackFormatterProvider.IsRegistered<RootMotionData[]>())
				{
					goto __obf_state_2446_3;
				}
				goto IL_00de;
			__obf_state_2446_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RootMotionData>)(new RootMotionDataFormatter()));
				goto IL_00fa;
			__obf_state_2446_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TSVector>>())
				{
					goto __obf_state_2446_0;
				}
				goto IL_0098;
			__obf_state_2446_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TSVector>>)(new ListFormatter<TSVector>()));
					goto IL_0098;
				}
			IL_00de:
				goto __obf_state_2446_6;
			IL_0098:
				goto __obf_state_2446_4;
			IL_00fa:
				goto __obf_state_2446_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RootMotionData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.rootMotionPositions);
			writer.WriteValue(in value.rootMotionRotations);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RootMotionData? value)
		{
			int num = 21;
			List<TSQuaternion> list2 = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			List<TSVector> list = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					value.rootMotionRotations = list2;
					return;
				case 25:
					value = new RootMotionData();
					num = ((!MemoryPackSerializer.release) ? 16 : 2);
					break;
				case 6:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 15);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_01a5;
				case 12:
					num = ((b > b2) ? 3 : 7);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 2)
					{
					}
					goto IL_01a5;
				case 24:
					list = value.rootMotionPositions;
					list2 = value.rootMotionRotations;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					goto IL_009d;
				case 18:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 6;
					}
					else
					{
						num = 13;
					}
					break;
				case 11:
					list = value.rootMotionPositions;
					list2 = value.rootMotionRotations;
					goto IL_0225;
				case 2:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_01f8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					_ = 2;
					goto IL_01a5;
				case 16:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_00c4;
				case 8:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 10:
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<TSVector>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<TSQuaternion>>();
					goto IL_0177;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(RootMotionData)), ((b2)), ((b)));
					return;
				case 4:
					if (value != null)
					{
						goto IL_009d;
					}
					goto IL_0177;
				case 13:
					value = null;
					return;
				case 0:
					value.rootMotionRotations = list2;
					return;
				case 7:
					num = ((value == null) ? 14 : 11);
					break;
				case 17:
					value.rootMotionPositions = list;
					goto IL_01f8;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_01a5;
				case 5:
					value.rootMotionPositions = list;
					value.rootMotionRotations = list2;
					return;
				case 15:
					num = ((value == null) ? 10 : 24);
					break;
				case 9:
					value.rootMotionPositions = list;
					goto IL_00c4;
				case 14:
					{
						list = null;
						list2 = null;
						goto IL_0225;
					}
					IL_0177:
					num = 25;
					break;
					IL_00c4:
					num = 18;
					break;
					IL_01a5:
					num = 4;
					break;
					IL_01f8:
					num = 8;
					break;
					IL_0225:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 1);
						break;
					}
					goto IL_01a5;
					IL_009d:
					num = 5;
					break;
				}
			}
		}
	}
}

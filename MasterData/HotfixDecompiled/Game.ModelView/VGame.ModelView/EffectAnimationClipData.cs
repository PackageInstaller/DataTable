namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class EffectAnimationClipData : IMemoryPackable<EffectAnimationClipData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class EffectAnimationClipDataFormatter : MemoryPackFormatter<EffectAnimationClipData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectAnimationClipData value)
			{
				EffectAnimationClipData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EffectAnimationClipData value)
			{
				EffectAnimationClipData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("EnterTime")]
		[MemoryPackOrder(0)]
		public float enterTime;

		[fsSerializeAs("clipName")]
		[MemoryPackOrder(1)]
		public string clipName;

		[fsSerializeAs("timelineName")]
		[MemoryPackOrder(2)]
		public string timelineName;

		[fsSerializeAs("actionType")]
		[MemoryPackOrder(3)]
		public ActionType actionType;

		[fsSerializeAs("sortingLayerID")]
		[MemoryPackOrder(4)]
		public int sortingLayerID;

		[fsSerializeAs("orderInLayer")]
		[MemoryPackOrder(5)]
		public int orderInLayer;

		static EffectAnimationClipData()
		{
			EffectAnimationClipData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1056_default;
			__obf_state_1056_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectAnimationClipData>)(new EffectAnimationClipDataFormatter()));
				goto IL_006b;
			__obf_state_1056_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionType>())
				{
					goto __obf_state_1056_0;
				}
				return;
			__obf_state_1056_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectAnimationClipData[]>())
				{
					goto __obf_state_1056_4;
				}
				goto IL_0092;
			__obf_state_1056_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectAnimationClipData[]>)(new ArrayFormatter<EffectAnimationClipData>()));
				goto IL_0092;
			__obf_state_1056_default:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectAnimationClipData>())
				{
					goto __obf_state_1056_3;
				}
				goto IL_006b;
			__obf_state_1056_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionType>)(new UnmanagedFormatter<ActionType>()));
					return;
				}
			IL_006b:
				goto __obf_state_1056_1;
			IL_0092:
				goto __obf_state_1056_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectAnimationClipData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.enterTime);
			writer.WriteString(value.clipName);
			writer.WriteString(value.timelineName);
			writer.WriteUnmanaged(in value.actionType, in value.sortingLayerID, in value.orderInLayer);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EffectAnimationClipData? value)
		{
			int num = 13;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			int num3 = default;
			ActionType actionType = default;
			int num5 = default;
			float num4 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					value = new EffectAnimationClipData();
					num = ((!MemoryPackSerializer.release) ? 35 : 25);
					break;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(EffectAnimationClipData)), ((b2)), ((b)));
					return;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0454;
				case 40:
					value.orderInLayer = num2;
					return;
				case 0:
					value.sortingLayerID = num3;
					goto IL_0573;
				case 20:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0377;
				case 8:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 27:
					value.actionType = actionType;
					goto IL_06f7;
				case 6:
					value.actionType = actionType;
					goto IL_00e7;
				case 5:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06f7;
				case 17:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_00e7;
				case 24:
					b2 = (byte)num5;
					num = ((b != b2) ? 37 : 21);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 22;
						break;
					}
					num5 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 24;
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_0454;
				case 36:
					num4 = value.enterTime;
					text2 = value.clipName;
					text = value.timelineName;
					actionType = value.actionType;
					num3 = value.sortingLayerID;
					num2 = value.orderInLayer;
					goto IL_02d8;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionType, int, int>(out *(ActionType*)((UIntPtr)(&actionType)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_039b;
				case 44:
					value.orderInLayer = num2;
					return;
				case 32:
					value.timelineName = text;
					goto IL_04cf;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_0454;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0454;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0454;
				case 37:
					num = ((b > b2) ? 47 : 4);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionType>(out *(ActionType*)((UIntPtr)(&actionType)));
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0454;
				case 28:
					value.timelineName = text;
					goto IL_01ec;
				case 12:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_05b3;
				case 38:
					value.enterTime = num4;
					goto IL_0446;
				case 19:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 43:
					value.clipName = text2;
					goto IL_0377;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 6;
					goto IL_0454;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0454;
				case 29:
					num4 = 1913848805;
					text2 = null;
					text = null;
					actionType = (ActionType)ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					num2 = 0;
					goto IL_02d8;
				case 33:
					if (value != null)
					{
						goto IL_0161;
					}
					goto IL_039b;
				case 22:
					value = null;
					return;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0446;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0454;
				case 21:
					num = ((value != null) ? 45 : 30);
					break;
				case 2:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0603;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionType>(out *(ActionType*)((UIntPtr)(&actionType)));
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0454;
				case 1:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0573;
				case 25:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_061b;
				case 14:
					value.enterTime = num4;
					value.clipName = text2;
					value.timelineName = text;
					value.actionType = actionType;
					value.sortingLayerID = num3;
					value.orderInLayer = num2;
					return;
				case 46:
					value.enterTime = num4;
					goto IL_061b;
				case 4:
					num = ((value != null) ? 36 : 29);
					break;
				case 41:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01ec;
				case 45:
					num4 = value.enterTime;
					text2 = value.clipName;
					text = value.timelineName;
					actionType = value.actionType;
					num3 = value.sortingLayerID;
					num2 = value.orderInLayer;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionType>(out *(ActionType*)((UIntPtr)(&actionType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0161;
				case 7:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04cf;
				case 3:
					value.clipName = text2;
					goto IL_0603;
				case 42:
					value.sortingLayerID = num3;
					goto IL_05b3;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0454;
				case 18:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						if (b != 6)
						{
						}
						goto IL_0454;
					}
					IL_039b:
					num = 26;
					break;
					IL_02d8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 31);
						break;
					}
					goto IL_0454;
					IL_00e7:
					num = 12;
					break;
					IL_06f7:
					num = 1;
					break;
					IL_061b:
					num = 2;
					break;
					IL_0603:
					num = 41;
					break;
					IL_0454:
					num = 33;
					break;
					IL_0377:
					num = 7;
					break;
					IL_0161:
					num = 14;
					break;
					IL_0446:
					num = 20;
					break;
					IL_0573:
					num = 19;
					break;
					IL_05b3:
					num = 8;
					break;
					IL_01ec:
					num = 5;
					break;
					IL_04cf:
					num = 17;
					break;
				}
			}
		}
	}
}

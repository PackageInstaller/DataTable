namespace cfg.animation
{
	[Serializable]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class AnimBlendShapeClip : AnimMetaExtra, IMemoryPackable<AnimBlendShapeClip>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimBlendShapeClipFormatter : MemoryPackFormatter<AnimBlendShapeClip>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimBlendShapeClip value)
			{
				AnimBlendShapeClip.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimBlendShapeClip value)
			{
				AnimBlendShapeClip.Deserialize(ref reader, ref value);
			}
		}

		private static readonly ValueDropdownList<string> BlendShapeNames;

		[fsSerializeAs("BlendShapeName")]
		[MemoryPackOrder(0)]
		public string BlendShapeName;

		[fsSerializeAs("BlendShapeValue")]
		[MemoryPackOrder(1)]
		public FP BlendShapeValue;

		static AnimBlendShapeClip()
		{
			ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("战斗待机表情"), (string)("Face_DaiJi"));
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("战斗待机表情（眨眼）"), (string)("Face_ZhaYan"));
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("攻击|僵持段落表情"), (string)("Face_JiangChi"));
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("呐喊|进攻|发力表情"), (string)("Face_JinGong"));
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("受击帧表情"), (string)("Face_ShouJi"));
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("受击帧表情——右"), (string)("Face_ShouJi_R"));
			((ValueDropdownList<string>)(valueDropdownList)).Add((string)("受击帧表情——左"), (string)("Face_ShouJi_L"));
			BlendShapeNames = valueDropdownList;
			AnimBlendShapeClip.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1939_default;
			__obf_state_1939_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AnimBlendShapeClip[]>())
				{
					goto __obf_state_1939_3;
				}
				return;
			__obf_state_1939_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimBlendShapeClip[]>)(new ArrayFormatter<AnimBlendShapeClip>()));
				return;
			__obf_state_1939_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimBlendShapeClip>)(new AnimBlendShapeClipFormatter()));
				goto IL_002c;
			__obf_state_1939_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnimBlendShapeClip>())
					{
						goto __obf_state_1939_2;
					}
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_1939_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimBlendShapeClip? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.StartFrame, in value.EndFrame, in value.StartTime, in value.EndTime);
			writer.WriteString(value.BlendShapeName);
			writer.WriteUnmanaged(in value.BlendShapeValue);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimBlendShapeClip? value)
		{
			int num = 13;
			int startFrame = default;
			int endFrame = default;
			FP startTime = default;
			FP endTime = default;
			FP blendShapeValue = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			string blendShapeName = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					blendShapeName = value.BlendShapeName;
					blendShapeValue = value.BlendShapeValue;
					goto IL_01fa;
				case 28:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0284;
				case 7:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_06c1;
				case 47:
					value.StartTime = startTime;
					goto IL_00db;
				case 15:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_00db;
				case 29:
					value.BlendShapeValue = blendShapeValue;
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out blendShapeValue);
					if (b != 6)
					{
					}
					goto IL_0284;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, FP, FP>(out startFrame, out endFrame, out startTime, out endTime);
					blendShapeName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out blendShapeValue);
					goto IL_017f;
				case 25:
					value.EndFrame = endFrame;
					goto IL_0260;
				case 23:
					value.StartFrame = startFrame;
					goto IL_04ff;
				case 9:
					value.BlendShapeName = blendShapeName;
					goto IL_0290;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0284;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_04ff;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0284;
				case 40:
					num = ((value != null) ? 20 : 38);
					break;
				case 5:
					value.EndTime = endTime;
					goto IL_052d;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_0284;
				case 49:
					value.StartFrame = startFrame;
					goto IL_06c1;
				case 21:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 18;
					}
					else
					{
						num = 21;
					}
					break;
				case 4:
					num = ((b <= b2) ? 40 : 24);
					break;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0284;
				case 16:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0290;
				case 38:
					startFrame = 0;
					endFrame = 0;
					startTime = default;
					endTime = default;
					blendShapeName = null;
					blendShapeValue = default;
					goto IL_01fa;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0284;
				case 42:
					if (value == null)
					{
						goto IL_017f;
					}
					goto IL_02c2;
				case 1:
					value.EndTime = endTime;
					goto IL_0222;
				case 3:
					blendShapeName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_0284;
				case 44:
					value.StartFrame = startFrame;
					value.EndFrame = endFrame;
					value.StartTime = startTime;
					value.EndTime = endTime;
					value.BlendShapeName = blendShapeName;
					value.BlendShapeValue = blendShapeValue;
					return;
				case 12:
					value.BlendShapeValue = blendShapeValue;
					return;
				case 8:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					blendShapeName = value.BlendShapeName;
					blendShapeValue = value.BlendShapeValue;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					blendShapeName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out blendShapeValue);
					goto IL_02c2;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0284;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out blendShapeValue);
					_ = 6;
					goto IL_0284;
				case 41:
					value.StartTime = startTime;
					goto IL_0254;
				case 6:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0260;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimBlendShapeClip)), ((b2)), ((b)));
					return;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0222;
				case 19:
					blendShapeName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0284;
				case 11:
					value.BlendShapeName = blendShapeName;
					goto IL_078a;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0284;
				case 2:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0254;
				case 26:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_078a;
				case 18:
					b2 = (byte)num2;
					num = ((b == b2) ? 36 : 4);
					break;
				case 46:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_023a;
				case 31:
					value.EndFrame = endFrame;
					goto IL_023a;
				case 43:
					value = new AnimBlendShapeClip();
					num = ((!MemoryPackSerializer.release) ? 7 : 14);
					break;
				case 45:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 36:
					num = ((value == null) ? 37 : 8);
					break;
				case 34:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 5;
							break;
						}
						goto IL_052d;
					}
					IL_052d:
					num = 26;
					break;
					IL_06c1:
					num = 46;
					break;
					IL_023a:
					num = 2;
					break;
					IL_01fa:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 48);
						break;
					}
					goto IL_0284;
					IL_078a:
					num = 28;
					break;
					IL_0290:
					num = 45;
					break;
					IL_0254:
					num = 34;
					break;
					IL_04ff:
					num = 6;
					break;
					IL_0222:
					num = 16;
					break;
					IL_02c2:
					num = 44;
					break;
					IL_0260:
					num = 15;
					break;
					IL_017f:
					num = 43;
					break;
					IL_00db:
					num = 17;
					break;
					IL_0284:
					num = 42;
					break;
				}
			}
		}
	}
}

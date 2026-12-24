namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测特性已激活", 0)]
	public class CT_CheckFeatureActivated : CConditionTask, IMemoryPackable<CT_CheckFeatureActivated>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckFeatureActivatedFormatter : MemoryPackFormatter<CT_CheckFeatureActivated>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFeatureActivated value)
			{
				CT_CheckFeatureActivated.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckFeatureActivated value)
			{
				cfg.script.CT_CheckFeatureActivated.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("fid")]
		[LubanName("featureID")]
		[MemoryPackOrder(0)]
		public int FeatureID;

		public const int __ID__ = 2071898872;

		[MemoryPackConstructor]
		public CT_CheckFeatureActivated()
		{
		}

		public CT_CheckFeatureActivated(ByteBuf _buf)
			: base(_buf)
		{
			FeatureID = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckFeatureActivated DeserializeCT_CheckFeatureActivated(ByteBuf _buf)
		{
			return new CT_CheckFeatureActivated(_buf);
		}

		public override int GetTypeId()
		{
			return 2071898872;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",FeatureID:";
			array[3] = FeatureID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckFeatureActivated()
		{
			cfg.script.CT_CheckFeatureActivated.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2013_default;
			__obf_state_2013_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckFeatureActivated>())
				{
					goto __obf_state_2013_0;
				}
				goto IL_002c;
			__obf_state_2013_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckFeatureActivated[]>)(new ArrayFormatter<CT_CheckFeatureActivated>()));
				return;
			__obf_state_2013_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckFeatureActivated>)(new CT_CheckFeatureActivatedFormatter()));
				goto IL_002c;
			__obf_state_2013_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckFeatureActivated[]>())
					{
						goto __obf_state_2013_1;
					}
					return;
				}
			IL_002c:
				goto __obf_state_2013_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFeatureActivated? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.FeatureID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckFeatureActivated? value)
		{
			int num = 11;
			bool isUserDisabled = default;
			bool invert = default;
			int featureID = default;
			byte b = default;
			byte b2 = default;
			CT_CheckFeatureActivated cT_CheckFeatureActivated = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					featureID = 0;
					goto IL_02e9;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0315;
				case 8:
					if (value == null)
					{
						goto IL_01bd;
					}
					goto IL_041b;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0309;
				case 14:
					value.FeatureID = featureID;
					goto IL_0376;
				case 13:
					num = ((b > b2) ? 33 : 16);
					break;
				case 6:
					value.Invert = invert;
					goto IL_0456;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out featureID);
					_ = 3;
					goto IL_0315;
				case 16:
					num = ((value != null) ? 3 : 0);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out featureID);
					goto IL_01bd;
				case 24:
					value.Invert = invert;
					goto IL_00ab;
				case 27:
					return;
				case 25:
					num = ((value != null) ? 21 : 7);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0315;
				case 12:
				{
					CT_CheckFeatureActivated? obj = value;
					if (obj == null)
					{
						cT_CheckFeatureActivated = obj;
						num = 27;
					}
					else
					{
						cT_CheckFeatureActivated = obj;
						num = 28;
					}
					break;
				}
				case 22:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_01f5;
				case 29:
					value = new CT_CheckFeatureActivated();
					num = (MemoryPackSerializer.release ? 15 : 22);
					break;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.FeatureID = featureID;
					goto IL_0376;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0315;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0315;
				case 3:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					featureID = value.FeatureID;
					goto IL_02e9;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_01f5;
				case 19:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_00ab;
				case 32:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0456;
				case 5:
					value = null;
					goto IL_0376;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckFeatureActivated)), ((b2)), ((b)));
					goto IL_0376;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 10;
					break;
				case 9:
					value.FeatureID = featureID;
					goto IL_0376;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 13 : 25);
					break;
				case 2:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0376;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					featureID = value.FeatureID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out featureID);
					goto IL_041b;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out featureID);
					if (b != 3)
					{
					}
					goto IL_0315;
				case 17:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0376;
				case 15:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0309;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckFeatureActivated)).OnAfterDeserialize();
						return;
					}
					IL_041b:
					num = 26;
					break;
					IL_01bd:
					num = 29;
					break;
					IL_00ab:
					num = 2;
					break;
					IL_0315:
					num = 8;
					break;
					IL_0456:
					num = 17;
					break;
					IL_02e9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 1);
						break;
					}
					goto IL_0315;
					IL_0376:
					num = 12;
					break;
					IL_01f5:
					num = 32;
					break;
					IL_0309:
					num = 19;
					break;
				}
			}
		}
	}
}

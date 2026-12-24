namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断下轮场景争夺特性", 0)]
	public class CT_CheckRoundSceneFeature : CConditionTask, IMemoryPackable<CT_CheckRoundSceneFeature>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckRoundSceneFeatureFormatter : MemoryPackFormatter<CT_CheckRoundSceneFeature>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRoundSceneFeature value)
			{
				CT_CheckRoundSceneFeature.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckRoundSceneFeature value)
			{
				cfg.script.CT_CheckRoundSceneFeature.Deserialize(ref reader, ref value);
			}
		}

		[ExcelInLine(";")]
		[fsSerializeAs("ts")]
		[LubanName("tags")]
		[MemoryPackOrder(0)]
		public List<cfg.passive.EPSkillTag> Tags;

		public const int __ID__ = -1584902757;

		[MemoryPackConstructor]
		public CT_CheckRoundSceneFeature()
		{
		}

		public CT_CheckRoundSceneFeature(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					Tags = new List<cfg.passive.EPSkillTag>(num3);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					if (num2 < num3)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					cfg.passive.EPSkillTag item = (cfg.passive.EPSkillTag)((ByteBuf)(_buf)).ReadInt();
					Tags.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 2;
			}
		}

		public static CT_CheckRoundSceneFeature DeserializeCT_CheckRoundSceneFeature(ByteBuf _buf)
		{
			return new CT_CheckRoundSceneFeature(_buf);
		}

		public override int GetTypeId()
		{
			return -1584902757;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",Tags:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EPSkillTag>)(Tags));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckRoundSceneFeature()
		{
			cfg.script.CT_CheckRoundSceneFeature.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2022_default;
			__obf_state_2022_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.passive.EPSkillTag>>())
				{
					goto __obf_state_2022_2;
				}
				goto IL_002e;
			__obf_state_2022_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRoundSceneFeature[]>)(new ArrayFormatter<CT_CheckRoundSceneFeature>()));
				goto IL_0095;
			__obf_state_2022_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRoundSceneFeature[]>())
				{
					goto __obf_state_2022_6;
				}
				goto IL_0095;
			__obf_state_2022_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.passive.EPSkillTag>())
				{
					goto __obf_state_2022_4;
				}
				return;
			__obf_state_2022_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRoundSceneFeature>())
				{
					goto __obf_state_2022_7;
				}
				goto IL_008a;
			__obf_state_2022_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.passive.EPSkillTag>>)(new ListFormatter<cfg.passive.EPSkillTag>()));
				goto IL_002e;
			__obf_state_2022_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRoundSceneFeature>)(new CT_CheckRoundSceneFeatureFormatter()));
				goto IL_008a;
			__obf_state_2022_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.passive.EPSkillTag>)(new UnmanagedFormatter<cfg.passive.EPSkillTag>()));
					return;
				}
			IL_0095:
				goto __obf_state_2022_3;
			IL_008a:
				goto __obf_state_2022_0;
			IL_002e:
				goto __obf_state_2022_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRoundSceneFeature? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteValue(in value.Tags);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckRoundSceneFeature? value)
		{
			int num = 1;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			List<cfg.passive.EPSkillTag> tags = default;
			byte b2 = default;
			CT_CheckRoundSceneFeature cT_CheckRoundSceneFeature = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 33;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 6;
					break;
				case 33:
					value = null;
					goto IL_0475;
				case 11:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0475;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					tags = value.Tags;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref tags);
					goto IL_0469;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0481;
				case 6:
					b2 = (byte)num2;
					num = ((b != b2) ? 3 : 27);
					break;
				case 22:
					value.Tags = tags;
					goto IL_0475;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					tags = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.passive.EPSkillTag>>();
					goto IL_04eb;
				case 2:
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0481;
				case 26:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_00fe;
				case 12:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0475;
				case 3:
					num = ((b <= b2) ? 15 : 8);
					break;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_034c;
				case 5:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					tags = null;
					goto IL_02b0;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_034c;
				case 7:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0116;
				case 0:
					value.Invert = invert;
					goto IL_0116;
				case 30:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_01fb;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref tags);
					_ = 3;
					goto IL_0481;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckRoundSceneFeature)), ((b2)), ((b)));
					goto IL_0475;
				case 18:
					if (value != null)
					{
						goto IL_0469;
					}
					goto IL_04eb;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0481;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_00fe;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					tags = value.Tags;
					goto IL_02b0;
				case 25:
					value.Invert = invert;
					goto IL_01fb;
				case 27:
					num = ((value == null) ? 23 : 21);
					break;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Tags = tags;
					goto IL_0475;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0481;
				case 31:
					value.Tags = tags;
					goto IL_0475;
				case 16:
					value = new CT_CheckRoundSceneFeature();
					num = ((!MemoryPackSerializer.release) ? 26 : 28);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref tags);
					if (b != 3)
					{
					}
					goto IL_0481;
				case 15:
					num = ((value != null) ? 32 : 5);
					break;
				case 17:
				{
					CT_CheckRoundSceneFeature? obj = value;
					if (obj == null)
					{
						cT_CheckRoundSceneFeature = obj;
						num = 2;
					}
					else
					{
						cT_CheckRoundSceneFeature = obj;
						num = 10;
					}
					break;
				}
				case 10:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckRoundSceneFeature)).OnAfterDeserialize();
						return;
					}
					IL_0475:
					num = 17;
					break;
					IL_0481:
					num = 18;
					break;
					IL_0469:
					num = 19;
					break;
					IL_00fe:
					num = 30;
					break;
					IL_04eb:
					num = 16;
					break;
					IL_01fb:
					num = 12;
					break;
					IL_0116:
					num = 11;
					break;
					IL_02b0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 20);
						break;
					}
					goto IL_0481;
					IL_034c:
					num = 7;
					break;
				}
			}
		}
	}
}

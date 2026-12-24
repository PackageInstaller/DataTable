namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("特性_相邻阈值加星", 0)]
	public class AT_FeatureAddStar : CActionTask, IMemoryPackable<AT_FeatureAddStar>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_FeatureAddStarFormatter : MemoryPackFormatter<AT_FeatureAddStar>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FeatureAddStar value)
			{
				AT_FeatureAddStar.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FeatureAddStar value)
			{
				cfg.script.AT_FeatureAddStar.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("attribute")]
		[LubanName("attribute")]
		[MemoryPackOrder(0)]
		public cfg.Cultivation.EAttributeType Attribute;

		[fsSerializeAs("v")]
		[LubanName("threshold")]
		[MemoryPackOrder(1)]
		public int Threshold;

		[fsSerializeAs("s")]
		[LubanName("addStar")]
		[MemoryPackOrder(2)]
		public int AddStar;

		[fsSerializeAs("tags")]
		[LubanName("targetTags")]
		[MemoryPackOrder(3)]
		public List<cfg.Board.EChessTag> TargetTags;

		[fsSerializeAs("bt")]
		[LubanName("bTotal")]
		[MemoryPackOrder(4)]
		public bool BTotal;

		[fsSerializeAs("bbc")]
		[LubanName("bOnlyOnBuffCell")]
		[MemoryPackOrder(5)]
		public bool BOnlyOnBuffCell;

		public const int __ID__ = -1363602938;

		[MemoryPackConstructor]
		public AT_FeatureAddStar()
		{
		}

		public AT_FeatureAddStar(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					cfg.Board.EChessTag item = (cfg.Board.EChessTag)((ByteBuf)(_buf)).ReadInt();
					TargetTags.Add(item);
					num2 += 1;
					goto IL_00d5;
				}
				default:
					base..ctor(_buf);
					Attribute = (cfg.Cultivation.EAttributeType)((ByteBuf)(_buf)).ReadInt();
					Threshold = ((ByteBuf)(_buf)).ReadInt();
					AddStar = ((ByteBuf)(_buf)).ReadInt();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					TargetTags = new List<cfg.Board.EChessTag>(num3);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d5;
				case 1:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 3:
					{
						BTotal = ((ByteBuf)(_buf)).ReadBool();
						BOnlyOnBuffCell = ((ByteBuf)(_buf)).ReadBool();
						return;
					}
					IL_00d5:
					num = 1;
					break;
				}
			}
		}

		public static AT_FeatureAddStar DeserializeAT_FeatureAddStar(ByteBuf _buf)
		{
			return new AT_FeatureAddStar(_buf);
		}

		public override int GetTypeId()
		{
			return -1363602938;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Attribute:";
			array[1] = Attribute.ToString();
			array[2] = ",Threshold:";
			array[3] = Threshold.ToString();
			array[4] = ",AddStar:";
			array[5] = AddStar.ToString();
			array[6] = ",TargetTags:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.Board.EChessTag>)(TargetTags));
			array[8] = ",BTotal:";
			array[9] = BTotal.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",BOnlyOnBuffCell:";
			array[11] = BOnlyOnBuffCell.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_FeatureAddStar()
		{
			cfg.script.AT_FeatureAddStar.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1995_default;
			__obf_state_1995_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessTag>)(new UnmanagedFormatter<cfg.Board.EChessTag>()));
				return;
			__obf_state_1995_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Board.EChessTag>>)(new ListFormatter<cfg.Board.EChessTag>()));
				goto IL_00b1;
			__obf_state_1995_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.EAttributeType>)(new UnmanagedFormatter<cfg.Cultivation.EAttributeType>()));
				goto IL_00bc;
			__obf_state_1995_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_FeatureAddStar[]>)(new ArrayFormatter<AT_FeatureAddStar>()));
				goto IL_005b;
			__obf_state_1995_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.EAttributeType>())
				{
					goto __obf_state_1995_3;
				}
				goto IL_00bc;
			__obf_state_1995_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_FeatureAddStar>())
				{
					goto __obf_state_1995_2;
				}
				goto IL_00f6;
			__obf_state_1995_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessTag>())
				{
					goto __obf_state_1995_8;
				}
				return;
			__obf_state_1995_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_FeatureAddStar>)(new AT_FeatureAddStarFormatter()));
				goto IL_00f6;
			__obf_state_1995_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Board.EChessTag>>())
				{
					goto __obf_state_1995_6;
				}
				goto IL_00b1;
			__obf_state_1995_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_FeatureAddStar[]>())
					{
						goto __obf_state_1995_5;
					}
					goto IL_005b;
				}
			IL_00bc:
				goto __obf_state_1995_9;
			IL_00b1:
				goto __obf_state_1995_7;
			IL_00f6:
				goto __obf_state_1995_0;
			IL_005b:
				goto __obf_state_1995_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FeatureAddStar? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Attribute, in value.Threshold, in value.AddStar);
			writer.WriteValue(in value.TargetTags);
			writer.WriteUnmanaged(in value.BTotal, in value.BOnlyOnBuffCell);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FeatureAddStar? value)
		{
			int num = 24;
			byte b = default;
			bool bTotal = default;
			bool bOnlyOnBuffCell = default;
			bool isUserDisabled = default;
			int num2 = default;
			cfg.Cultivation.EAttributeType attribute = default;
			int threshold = default;
			int addStar = default;
			List<cfg.Board.EChessTag> targetTags = default;
			byte b2 = default;
			AT_FeatureAddStar aT_FeatureAddStar = default;
			while (true)
			{
				switch (num)
				{
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_01a0;
				case 2:
					value.BTotal = bTotal;
					goto IL_00ff;
				case 3:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_082d;
				case 10:
					value.BOnlyOnBuffCell = bOnlyOnBuffCell;
					goto IL_043c;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_038d;
				case 19:
					value.BTotal = bTotal;
					goto IL_079d;
				case 29:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_07fb;
				case 56:
					return;
				case 58:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_079d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 8;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 55;
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyOnBuffCell);
					_ = 7;
					goto IL_038d;
				case 4:
					value._isUserDisabled = isUserDisabled;
					value.Attribute = attribute;
					value.Threshold = threshold;
					value.AddStar = addStar;
					value.TargetTags = targetTags;
					value.BTotal = bTotal;
					value.BOnlyOnBuffCell = bOnlyOnBuffCell;
					goto IL_043c;
				case 25:
					if (value == null)
					{
						goto IL_01dc;
					}
					goto IL_071b;
				case 7:
					value.Threshold = threshold;
					goto IL_01c0;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bTotal);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_038d;
				case 57:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0641;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_038d;
				case 44:
					value._isUserDisabled = isUserDisabled;
					goto IL_0369;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FeatureAddStar)), ((b2)), ((b)));
					goto IL_043c;
				case 28:
					isUserDisabled = value._isUserDisabled;
					attribute = value.Attribute;
					threshold = value.Threshold;
					addStar = value.AddStar;
					targetTags = value.TargetTags;
					bTotal = value.BTotal;
					bOnlyOnBuffCell = value.BOnlyOnBuffCell;
					goto IL_074d;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_038d;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bTotal);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_038d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_038d;
				case 55:
					b2 = (byte)num2;
					num = ((b == b2) ? 18 : 49);
					break;
				case 26:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_043c;
				case 6:
					value = new AT_FeatureAddStar();
					num = ((!MemoryPackSerializer.release) ? 11 : 52);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out threshold);
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_038d;
				case 8:
					value = null;
					goto IL_043c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.Cultivation.EAttributeType, int, int>(out isUserDisabled, out attribute, out threshold, out addStar);
					targetTags = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Board.EChessTag>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out bTotal, out bOnlyOnBuffCell);
					goto IL_01dc;
				case 50:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_07e3;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_038d;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_05cf;
				case 45:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_00ff;
				case 33:
					value.AddStar = addStar;
					goto IL_01a0;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_038d;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_038d;
				case 22:
					value.Attribute = attribute;
					goto IL_0641;
				case 52:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0369;
				case 49:
					num = ((b > b2) ? 15 : 48);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 47;
						break;
					}
					goto IL_038d;
				case 18:
					num = ((value == null) ? 40 : 1);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out threshold);
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_038d;
				case 0:
					value.TargetTags = targetTags;
					goto IL_06f7;
				case 42:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06f7;
				case 36:
					value.Attribute = attribute;
					goto IL_082d;
				case 12:
					value.AddStar = addStar;
					goto IL_07e3;
				case 48:
					num = ((value == null) ? 13 : 28);
					break;
				case 35:
					value.TargetTags = targetTags;
					goto IL_01e8;
				case 43:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					goto IL_043c;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_05cf;
				case 17:
					value.Threshold = threshold;
					goto IL_07fb;
				case 20:
				{
					AT_FeatureAddStar? obj = value;
					if (obj == null)
					{
						aT_FeatureAddStar = obj;
						num = 56;
					}
					else
					{
						aT_FeatureAddStar = obj;
						num = 39;
					}
					break;
				}
				case 23:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01c0;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyOnBuffCell);
					if (b != 7)
					{
					}
					goto IL_038d;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					attribute = (cfg.Cultivation.EAttributeType)(0);
					threshold = 0;
					addStar = ExprUtility.Multiply((-1691519837), (0));
					targetTags = null;
					bTotal = (byte)(0) != 0;
					bOnlyOnBuffCell = (byte)(0) != 0;
					goto IL_074d;
				case 41:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01e8;
				case 1:
					isUserDisabled = value._isUserDisabled;
					attribute = value.Attribute;
					threshold = value.Threshold;
					addStar = value.AddStar;
					targetTags = value.TargetTags;
					bTotal = value.BTotal;
					bOnlyOnBuffCell = value.BOnlyOnBuffCell;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out threshold);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bTotal);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyOnBuffCell);
					goto IL_071b;
				case 53:
					value.BOnlyOnBuffCell = bOnlyOnBuffCell;
					goto IL_043c;
				case 39:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FeatureAddStar)).OnAfterDeserialize();
						return;
					}
					IL_07fb:
					num = 50;
					break;
					IL_079d:
					num = 26;
					break;
					IL_0369:
					num = 57;
					break;
					IL_01e8:
					num = 58;
					break;
					IL_06f7:
					num = 45;
					break;
					IL_0641:
					num = 29;
					break;
					IL_038d:
					num = 25;
					break;
					IL_01c0:
					num = 51;
					break;
					IL_071b:
					num = 4;
					break;
					IL_01dc:
					num = 6;
					break;
					IL_05cf:
					num = 3;
					break;
					IL_07e3:
					num = 41;
					break;
					IL_043c:
					num = 20;
					break;
					IL_01a0:
					num = 42;
					break;
					IL_082d:
					num = 23;
					break;
					IL_00ff:
					num = 43;
					break;
					IL_074d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 9);
						break;
					}
					goto IL_038d;
				}
			}
		}
	}
}

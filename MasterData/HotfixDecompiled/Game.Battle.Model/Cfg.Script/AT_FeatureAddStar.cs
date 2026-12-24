namespace Cfg.Script
{
	public sealed class AT_FeatureAddStar : IMessage<AT_FeatureAddStar>, IMessage, IEquatable<AT_FeatureAddStar>, IDeepCloneable<AT_FeatureAddStar>, IBufferMessage
	{
		private static readonly MessageParser<AT_FeatureAddStar> _parser = new MessageParser<AT_FeatureAddStar>(() => new AT_FeatureAddStar());

		private UnknownFieldSet _unknownFields;

		public const int AttributeFieldNumber = 1;

		private global::Cfg.Cultivation.EAttributeType attribute_;

		public const int ThresholdFieldNumber = 2;

		private int threshold_;

		public const int AddStarFieldNumber = 3;

		private int addStar_;

		public const int TargetTagsFieldNumber = 4;

		private static readonly FieldCodec<global::Cfg.Board.EChessTag> _repeated_targetTags_codec = FieldCodec.ForEnum(((uint)32), (Func<Cfg.Board.EChessTag, int>)((Func<global::Cfg.Board.EChessTag, int>)((global::Cfg.Board.EChessTag x) => (int)x)), (Func<int, Cfg.Board.EChessTag>)((Func<int, global::Cfg.Board.EChessTag>)((int x) => (global::Cfg.Board.EChessTag)x)));

		private readonly RepeatedField<global::Cfg.Board.EChessTag> targetTags_ = new RepeatedField<global::Cfg.Board.EChessTag>();

		public const int BTotalFieldNumber = 5;

		private bool bTotal_;

		public const int BOnlyOnBuffCellFieldNumber = 6;

		private bool bOnlyOnBuffCell_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_FeatureAddStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_FeatureAddStar.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EAttributeType Attribute
		{
			get
			{
				return attribute_;
			}
			set
			{
				attribute_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Threshold
		{
			get
			{
				return threshold_;
			}
			set
			{
				threshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AddStar
		{
			get
			{
				return addStar_;
			}
			set
			{
				addStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Board.EChessTag> TargetTags => targetTags_;

		[DebuggerNonUserCode]
		public bool BTotal
		{
			get
			{
				return bTotal_;
			}
			set
			{
				bTotal_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BOnlyOnBuffCell
		{
			get
			{
				return bOnlyOnBuffCell_;
			}
			set
			{
				bOnlyOnBuffCell_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStar()
		{
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStar(AT_FeatureAddStar other)
			: this()
		{
			attribute_ = other.attribute_;
			threshold_ = other.threshold_;
			addStar_ = other.addStar_;
			targetTags_ = ((RepeatedField<Cfg.Board.EChessTag>)(other.targetTags_)).Clone();
			bTotal_ = other.bTotal_;
			bOnlyOnBuffCell_ = other.bOnlyOnBuffCell_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStar Clone()
		{
			return new AT_FeatureAddStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_FeatureAddStar)(this)).Equals((Cfg.Script.AT_FeatureAddStar)(other as AT_FeatureAddStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_FeatureAddStar other)
		{
			int num = ((other == null) ? 12 : 10);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell != ((Cfg.Script.AT_FeatureAddStar)(other)).BOnlyOnBuffCell) ? 11 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Script.AT_FeatureAddStar)(this)).Threshold == ((Cfg.Script.AT_FeatureAddStar)(other)).Threshold) ? 6 : 8);
					break;
				case 13:
					num = ((((Cfg.Script.AT_FeatureAddStar)(this)).BTotal != ((Cfg.Script.AT_FeatureAddStar)(other)).BTotal) ? 15 : 1);
					break;
				case 6:
					num = ((((Cfg.Script.AT_FeatureAddStar)(this)).AddStar == ((Cfg.Script.AT_FeatureAddStar)(other)).AddStar) ? 14 : 9);
					break;
				case 15:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((!((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).Equals((RepeatedField<Cfg.Board.EChessTag>)(other.targetTags_))) ? 4 : 13);
					break;
				case 5:
					num = ((((Cfg.Script.AT_FeatureAddStar)(this)).Attribute == ((Cfg.Script.AT_FeatureAddStar)(other)).Attribute) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 10:
					num = ((other != this) ? 5 : 2);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= ((Cfg.Script.AT_FeatureAddStar)(this)).AddStar.GetHashCode();
					goto IL_0080;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Script.AT_FeatureAddStar)(this)).Attribute.GetHashCode();
					goto IL_0165;
				case 4:
					num2 ^= ((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell.GetHashCode();
					goto IL_0132;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 ^= ((Cfg.Script.AT_FeatureAddStar)(this)).Threshold.GetHashCode();
					goto IL_0098;
				case 10:
					if (((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell)
					{
						num = 4;
						continue;
					}
					goto IL_0132;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.AT_FeatureAddStar)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 3;
						continue;
					}
					goto IL_0165;
				case 6:
					if (((Cfg.Script.AT_FeatureAddStar)(this)).AddStar != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0080;
				case 5:
					if (((Cfg.Script.AT_FeatureAddStar)(this)).Threshold != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0098;
				case 7:
					num2 ^= targetTags_.GetHashCode();
					if (((Cfg.Script.AT_FeatureAddStar)(this)).BTotal)
					{
						num = 11;
						continue;
					}
					goto IL_00a4;
				case 11:
					{
						num2 ^= ((Cfg.Script.AT_FeatureAddStar)(this)).BTotal.GetHashCode();
						goto IL_00a4;
					}
					IL_0132:
					num = 8;
					continue;
					IL_00a4:
					num = 10;
					continue;
					IL_0165:
					num = 5;
					continue;
					IL_0098:
					num = 6;
					continue;
					IL_0080:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_473_default;
			__obf_state_473_0:
				if (((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell)
				{
					goto __obf_state_473_2;
				}
				goto IL_0119;
			__obf_state_473_6:
				if (_unknownFields != null)
				{
					goto __obf_state_473_10;
				}
				return;
			__obf_state_473_8:
				if (((Cfg.Script.AT_FeatureAddStar)(this)).Threshold != 0)
				{
					goto __obf_state_473_11;
				}
				goto IL_012f;
			__obf_state_473_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FeatureAddStar)(this)).BTotal ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0049;
			__obf_state_473_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_FeatureAddStar)(this)).AddStar));
				goto IL_014c;
			__obf_state_473_3:
				if (((Cfg.Script.AT_FeatureAddStar)(this)).AddStar != 0)
				{
					goto __obf_state_473_1;
				}
				goto IL_014c;
			__obf_state_473_default:
				if (((Cfg.Script.AT_FeatureAddStar)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_473_4;
				}
				goto IL_010e;
			__obf_state_473_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0119;
			__obf_state_473_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.AT_FeatureAddStar)(this)).Attribute));
				goto IL_010e;
			__obf_state_473_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_473_7:
				((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).WriteTo(ref output, (FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
				if (((Cfg.Script.AT_FeatureAddStar)(this)).BTotal)
				{
					goto __obf_state_473_9;
				}
				goto IL_0049;
			__obf_state_473_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_FeatureAddStar)(this)).Threshold));
					goto IL_012f;
				}
			IL_012f:
				goto __obf_state_473_3;
			IL_010e:
				goto __obf_state_473_8;
			IL_0119:
				goto __obf_state_473_6;
			IL_014c:
				goto __obf_state_473_7;
			IL_0049:
				goto __obf_state_473_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Script.AT_FeatureAddStar)(this)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 10;
						continue;
					}
					goto IL_0086;
				case 3:
					num2 += 2;
					goto IL_0076;
				case 1:
					if (((Cfg.Script.AT_FeatureAddStar)(this)).AddStar != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f6;
				case 6:
					num2 += 2;
					goto IL_007e;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					num2 += ((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).CalculateSize((FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
					if (((Cfg.Script.AT_FeatureAddStar)(this)).BTotal)
					{
						num = 6;
						continue;
					}
					goto IL_007e;
				case 10:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.AT_FeatureAddStar)(this)).Attribute))));
					goto IL_0086;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_FeatureAddStar)(this)).Threshold));
					goto IL_01a2;
				case 8:
					if (((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell)
					{
						num = 3;
						continue;
					}
					goto IL_0076;
				case 7:
					if (((Cfg.Script.AT_FeatureAddStar)(this)).Threshold != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01a2;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_FeatureAddStar)(this)).AddStar))));
						goto IL_00f6;
					}
					IL_00f6:
					num = 5;
					continue;
					IL_01a2:
					num = 1;
					continue;
					IL_0076:
					num = 9;
					continue;
					IL_007e:
					num = 8;
					continue;
					IL_0086:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_FeatureAddStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_474_default;
			__obf_state_474_7:
				((Cfg.Script.AT_FeatureAddStar)(this)).Threshold = (((Cfg.Script.AT_FeatureAddStar)(other)).Threshold);
				goto IL_0086;
			__obf_state_474_9:
				((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell = ((((Cfg.Script.AT_FeatureAddStar)(other)).BOnlyOnBuffCell ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0159;
			__obf_state_474_4:
				((Cfg.Script.AT_FeatureAddStar)(this)).AddStar = (((Cfg.Script.AT_FeatureAddStar)(other)).AddStar);
				goto IL_0063;
			__obf_state_474_1:
				((Cfg.Script.AT_FeatureAddStar)(this)).Attribute = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Script.AT_FeatureAddStar)(other)).Attribute);
				goto IL_0164;
			__obf_state_474_5:
				if (((Cfg.Script.AT_FeatureAddStar)(other)).AddStar != 0)
				{
					goto __obf_state_474_4;
				}
				goto IL_0063;
			__obf_state_474_default:
				if (((Cfg.Script.AT_FeatureAddStar)(other)).Attribute != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_474_1;
				}
				goto IL_0164;
			__obf_state_474_8:
				((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).Add((IEnumerable<Cfg.Board.EChessTag>)(other.targetTags_));
				if (((Cfg.Script.AT_FeatureAddStar)(other)).BTotal)
				{
					goto __obf_state_474_0;
				}
				goto IL_0143;
			__obf_state_474_3:
				if (((Cfg.Script.AT_FeatureAddStar)(other)).Threshold != 0)
				{
					goto __obf_state_474_7;
				}
				goto IL_0086;
			__obf_state_474_0:
				((Cfg.Script.AT_FeatureAddStar)(this)).BTotal = ((((Cfg.Script.AT_FeatureAddStar)(other)).BTotal ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0143;
			__obf_state_474_10:
				if (((Cfg.Script.AT_FeatureAddStar)(other)).BOnlyOnBuffCell)
				{
					goto __obf_state_474_9;
				}
				goto IL_0159;
			__obf_state_474_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0063:
				goto __obf_state_474_8;
			IL_0159:
				goto __obf_state_474_6;
			IL_0143:
				goto __obf_state_474_10;
			IL_0086:
				goto __obf_state_474_5;
			IL_0164:
				goto __obf_state_474_3;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 11:
						if (num2 == (uint)34)
						{
							goto IL_024a;
						}
						goto IL_0255;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						((Cfg.Script.AT_FeatureAddStar)(this)).BOnlyOnBuffCell = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 15:
						((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
						break;
					case 0:
						((Cfg.Script.AT_FeatureAddStar)(this)).Attribute = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 <= (uint)34) ? 8 : 10);
						continue;
					case 3:
						((Cfg.Script.AT_FeatureAddStar)(this)).Threshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.Script.AT_FeatureAddStar)(this)).BTotal = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						if (num2 != (uint)(24))
						{
							goto IL_0255;
						}
						num = 9;
						continue;
					case 8:
						if (num2 != (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_024a;
					case 10:
						num = ((num2 != (uint)(40)) ? 16 : 13);
						continue;
					case 12:
						num = ((num2 == (uint)16) ? 3 : 7);
						continue;
					case 16:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 14;
							continue;
						}
						goto IL_0255;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 2);
						continue;
					case 9:
						((Cfg.Script.AT_FeatureAddStar)(this)).AddStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 6:
						{
							num = ((num2 == (uint)8) ? 0 : 12);
							continue;
						}
						IL_0255:
						num = 4;
						continue;
						IL_024a:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}

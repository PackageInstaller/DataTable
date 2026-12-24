namespace Cfg.Storyreward
{
	public sealed class ChangeRelation : IMessage<ChangeRelation>, IMessage, IEquatable<ChangeRelation>, IDeepCloneable<ChangeRelation>, IBufferMessage
	{
		private static readonly MessageParser<ChangeRelation> _parser = new MessageParser<ChangeRelation>(() => new ChangeRelation());

		private UnknownFieldSet _unknownFields;

		public const int ChangeValueFieldNumber = 1;

		private int changeValue_;

		public const int FirstShowOrderFieldNumber = 2;

		private int firstShowOrder_;

		public const int FirstIpIdFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum firstIpId_;

		public const int SecondShowOrderFieldNumber = 4;

		private int secondShowOrder_;

		public const int SecondIpIdFieldNumber = 5;

		private global::Cfg.IpCharacter.IPCharacterEnum secondIpId_;

		[DebuggerNonUserCode]
		public static MessageParser<ChangeRelation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryrewardReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyreward.ChangeRelation.Descriptor;

		[DebuggerNonUserCode]
		public int ChangeValue
		{
			get
			{
				return changeValue_;
			}
			set
			{
				changeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FirstShowOrder
		{
			get
			{
				return firstShowOrder_;
			}
			set
			{
				firstShowOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum FirstIpId
		{
			get
			{
				return firstIpId_;
			}
			set
			{
				firstIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SecondShowOrder
		{
			get
			{
				return secondShowOrder_;
			}
			set
			{
				secondShowOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum SecondIpId
		{
			get
			{
				return secondIpId_;
			}
			set
			{
				secondIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChangeRelation()
		{
		}

		[DebuggerNonUserCode]
		public ChangeRelation(ChangeRelation other)
			: this()
		{
			changeValue_ = other.changeValue_;
			firstShowOrder_ = other.firstShowOrder_;
			firstIpId_ = other.firstIpId_;
			secondShowOrder_ = other.secondShowOrder_;
			secondIpId_ = other.secondIpId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChangeRelation Clone()
		{
			return new ChangeRelation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyreward.ChangeRelation)(this)).Equals((Cfg.Storyreward.ChangeRelation)(other as ChangeRelation));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChangeRelation other)
		{
			int num = ((other == null) ? 12 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder != ((Cfg.Storyreward.ChangeRelation)(other)).SecondShowOrder) ? 6 : 10);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId == ((Cfg.Storyreward.ChangeRelation)(other)).FirstIpId) ? 2 : 11);
					break;
				case 10:
					num = ((((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId != ((Cfg.Storyreward.ChangeRelation)(other)).SecondIpId) ? 7 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue != ((Cfg.Storyreward.ChangeRelation)(other)).ChangeValue) ? 13 : 9);
					break;
				case 9:
					num = ((((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder != ((Cfg.Storyreward.ChangeRelation)(other)).FirstShowOrder) ? 5 : 0);
					break;
				case 8:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 8 : 4);
					break;
				case 3:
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
				case 11:
					num2 ^= ((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder.GetHashCode();
					goto IL_015b;
				case 4:
					num2 ^= ((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue.GetHashCode();
					goto IL_0108;
				case 3:
					if (((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00d1;
				case 7:
					if (((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder != 0)
					{
						num = 11;
						continue;
					}
					goto IL_015b;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder.GetHashCode()));
					goto IL_00fd;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId.GetHashCode()));
					goto IL_00d1;
				default:
					num2 = 1;
					if (((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0108;
				case 6:
					if (((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 8;
						continue;
					}
					goto IL_0171;
				case 0:
					if (((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fd;
				case 8:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId.GetHashCode()));
						goto IL_0171;
					}
					IL_015b:
					num = 3;
					continue;
					IL_00d1:
					num = 0;
					continue;
					IL_0171:
					num = 10;
					continue;
					IL_00fd:
					num = 6;
					continue;
					IL_0108:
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId));
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue));
					goto IL_00ef;
				case 7:
					if (((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder != 0)
					{
						num = 9;
						continue;
					}
					goto IL_018e;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder));
					goto IL_00e4;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder));
					goto IL_018e;
				case 8:
					if (((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e4;
				case 11:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ef;
				case 5:
					if (((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 10;
						continue;
					}
					goto IL_0041;
				case 10:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId));
						goto IL_0041;
					}
					IL_018e:
					num = 5;
					continue;
					IL_0041:
					num = 4;
					continue;
					IL_00ef:
					num = 7;
					continue;
					IL_00e4:
					num = 8;
					continue;
				}
				num = 6;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder));
					goto IL_0123;
				case 7:
					if (((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0049;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue));
					goto IL_00d3;
				case 0:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId))));
					goto IL_00c8;
				case 1:
					if (((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00c8;
				case 8:
					if (((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_014b;
				default:
					num2 = 0;
					if (((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00d3;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder));
					goto IL_0049;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId))))));
					goto IL_014b;
				case 5:
					if (((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0123;
				case 10:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00d3:
					num = 5;
					continue;
					IL_0123:
					num = 8;
					continue;
					IL_014b:
					num = 7;
					continue;
					IL_0049:
					num = 1;
					continue;
					IL_00c8:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChangeRelation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_411_default;
			__obf_state_411_3:
				((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue = (((Cfg.Storyreward.ChangeRelation)(other)).ChangeValue);
				goto IL_0157;
			__obf_state_411_8:
				((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Storyreward.ChangeRelation)(other)).SecondIpId);
				goto IL_0162;
			__obf_state_411_10:
				if (((Cfg.Storyreward.ChangeRelation)(other)).SecondShowOrder != 0)
				{
					goto __obf_state_411_0;
				}
				goto IL_00b4;
			__obf_state_411_default:
				if (((Cfg.Storyreward.ChangeRelation)(other)).ChangeValue != 0)
				{
					goto __obf_state_411_3;
				}
				goto IL_0157;
			__obf_state_411_7:
				if (((Cfg.Storyreward.ChangeRelation)(other)).FirstIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_411_4;
				}
				goto IL_00e4;
			__obf_state_411_4:
				((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Storyreward.ChangeRelation)(other)).FirstIpId);
				goto IL_00e4;
			__obf_state_411_5:
				((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder = (((Cfg.Storyreward.ChangeRelation)(other)).FirstShowOrder);
				goto IL_016d;
			__obf_state_411_0:
				((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder = (((Cfg.Storyreward.ChangeRelation)(other)).SecondShowOrder);
				goto IL_00b4;
			__obf_state_411_6:
				if (((Cfg.Storyreward.ChangeRelation)(other)).FirstShowOrder != 0)
				{
					goto __obf_state_411_5;
				}
				goto IL_016d;
			__obf_state_411_9:
				if (((Cfg.Storyreward.ChangeRelation)(other)).SecondIpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_411_8;
				}
				goto IL_0162;
			__obf_state_411_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b4:
				goto __obf_state_411_9;
			IL_016d:
				goto __obf_state_411_7;
			IL_0162:
				goto __obf_state_411_2;
			IL_00e4:
				goto __obf_state_411_10;
			IL_0157:
				goto __obf_state_411_6;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Storyreward.ChangeRelation)(this)).FirstShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Storyreward.ChangeRelation)(this)).SecondIpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Storyreward.ChangeRelation)(this)).ChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)(40))
						{
							goto IL_0149;
						}
						num = 1;
						continue;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_0149;
						}
						num = 7;
						continue;
					case 5:
						((Cfg.Storyreward.ChangeRelation)(this)).SecondShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 11);
						continue;
					default:
						num = ((num2 > (uint)16) ? 8 : 10);
						continue;
					case 11:
						num = ((num2 != (uint)32) ? 4 : 5);
						continue;
					case 10:
						num = ((num2 == (uint)8) ? 6 : 0);
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						{
							((Cfg.Storyreward.ChangeRelation)(this)).FirstIpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_0149:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}

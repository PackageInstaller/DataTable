namespace Cfg.Script
{
	public sealed class AT_AddBoardStarByCharacterCount : IMessage<AT_AddBoardStarByCharacterCount>, IMessage, IEquatable<AT_AddBoardStarByCharacterCount>, IDeepCloneable<AT_AddBoardStarByCharacterCount>, IBufferMessage
	{
		private static readonly MessageParser<AT_AddBoardStarByCharacterCount> _parser = new MessageParser<AT_AddBoardStarByCharacterCount>(() => new AT_AddBoardStarByCharacterCount());

		private UnknownFieldSet _unknownFields;

		public const int StarPerCharacterFieldNumber = 1;

		private int starPerCharacter_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_AddBoardStarByCharacterCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Add((1343776737), (-1343776723))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_AddBoardStarByCharacterCount.Descriptor;

		[DebuggerNonUserCode]
		public int StarPerCharacter
		{
			get
			{
				return starPerCharacter_;
			}
			set
			{
				starPerCharacter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_AddBoardStarByCharacterCount()
		{
		}

		[DebuggerNonUserCode]
		public AT_AddBoardStarByCharacterCount(AT_AddBoardStarByCharacterCount other)
			: this()
		{
			starPerCharacter_ = other.starPerCharacter_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_AddBoardStarByCharacterCount Clone()
		{
			return new AT_AddBoardStarByCharacterCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).Equals((Cfg.Script.AT_AddBoardStarByCharacterCount)(other as AT_AddBoardStarByCharacterCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_AddBoardStarByCharacterCount other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 0 : 3);
					break;
				case 3:
					num = ((((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter != ((Cfg.Script.AT_AddBoardStarByCharacterCount)(other)).StarPerCharacter) ? 5 : 1);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0084;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter.GetHashCode();
					goto IL_0084;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0084:
					num = 1;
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
						goto __obf_state_479_default;
			__obf_state_479_0:
				if (_unknownFields != null)
				{
					goto __obf_state_479_3;
				}
				return;
			__obf_state_479_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter));
				goto IL_0038;
			__obf_state_479_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_479_default:
				{
					if (((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter != 0)
					{
						goto __obf_state_479_1;
					}
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_479_0;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009d;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter));
						goto IL_009d;
					}
					IL_009d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_AddBoardStarByCharacterCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_480_default;
			__obf_state_480_2:
				((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter = (((Cfg.Script.AT_AddBoardStarByCharacterCount)(other)).StarPerCharacter);
				goto IL_004a;
			__obf_state_480_default:
				if (((Cfg.Script.AT_AddBoardStarByCharacterCount)(other)).StarPerCharacter != 0)
				{
					goto __obf_state_480_2;
				}
				goto IL_004a;
			__obf_state_480_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_480_0;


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
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Script.AT_AddBoardStarByCharacterCount)(this)).StarPerCharacter = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

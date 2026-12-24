namespace Cfg.Cultivation
{
	public sealed class StoryInitCardInfo : IMessage<StoryInitCardInfo>, IMessage, IEquatable<StoryInitCardInfo>, IDeepCloneable<StoryInitCardInfo>, IBufferMessage
	{
		private static readonly MessageParser<StoryInitCardInfo> _parser = new MessageParser<StoryInitCardInfo>(() => new StoryInitCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int CardIDFieldNumber = 1;

		private int cardID_;

		public const int CardLevelFieldNumber = 2;

		private int cardLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryInitCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryInitCardInfo.Descriptor;

		[DebuggerNonUserCode]
		public int CardID
		{
			get
			{
				return cardID_;
			}
			set
			{
				cardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardLevel
		{
			get
			{
				return cardLevel_;
			}
			set
			{
				cardLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryInitCardInfo()
		{
		}

		[DebuggerNonUserCode]
		public StoryInitCardInfo(StoryInitCardInfo other)
			: this()
		{
			cardID_ = other.cardID_;
			cardLevel_ = other.cardLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryInitCardInfo Clone()
		{
			return new StoryInitCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryInitCardInfo)(this)).Equals((StoryInitCardInfo)(other as StoryInitCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryInitCardInfo other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 3 : 5);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((StoryInitCardInfo)(this)).CardID != ((StoryInitCardInfo)(other)).CardID) ? 6 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((((StoryInitCardInfo)(this)).CardLevel != ((StoryInitCardInfo)(other)).CardLevel) ? 1 : 7);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((StoryInitCardInfo)(this)).CardLevel != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c0;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((StoryInitCardInfo)(this)).CardLevel.GetHashCode()));
					goto IL_00c0;
				case 3:
					num2 ^= ((StoryInitCardInfo)(this)).CardID.GetHashCode();
					goto IL_0029;
				default:
					{
						num2 = 1;
						if (((StoryInitCardInfo)(this)).CardID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0029;
					}
					IL_00c0:
					num = 1;
					continue;
					IL_0029:
					num = 4;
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
						goto __obf_state_923_default;
			__obf_state_923_5:
				if (_unknownFields != null)
				{
					goto __obf_state_923_4;
				}
				return;
			__obf_state_923_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_923_default:
				if (((StoryInitCardInfo)(this)).CardID != 0)
				{
					goto __obf_state_923_3;
				}
				goto IL_005e;
			__obf_state_923_2:
				if (((StoryInitCardInfo)(this)).CardLevel != 0)
				{
					goto __obf_state_923_1;
				}
				goto IL_00cd;
			__obf_state_923_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitCardInfo)(this)).CardLevel));
				goto IL_00cd;
			__obf_state_923_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitCardInfo)(this)).CardID));
					goto IL_005e;
				}
			IL_00cd:
				goto __obf_state_923_5;
			IL_005e:
				goto __obf_state_923_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((StoryInitCardInfo)(this)).CardLevel != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e5;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StoryInitCardInfo)(this)).CardID))));
					goto IL_005b;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((StoryInitCardInfo)(this)).CardID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005b;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((StoryInitCardInfo)(this)).CardLevel));
						goto IL_00e5;
					}
					IL_005b:
					num = 5;
					continue;
					IL_00e5:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryInitCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_924_default;
			__obf_state_924_default:
				if (((StoryInitCardInfo)(other)).CardID != 0)
				{
					goto __obf_state_924_2;
				}
				goto IL_0046;
			__obf_state_924_0:
				if (((StoryInitCardInfo)(other)).CardLevel != 0)
				{
					goto __obf_state_924_3;
				}
				goto IL_003e;
			__obf_state_924_2:
				((StoryInitCardInfo)(this)).CardID = (((StoryInitCardInfo)(other)).CardID);
				goto IL_0046;
			__obf_state_924_3:
				((StoryInitCardInfo)(this)).CardLevel = (((StoryInitCardInfo)(other)).CardLevel);
				goto IL_003e;
			__obf_state_924_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_924_0;
			IL_003e:
				goto __obf_state_924_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((StoryInitCardInfo)(this)).CardLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)16) ? 1 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						((StoryInitCardInfo)(this)).CardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Commoncondition
{
	public sealed class CompleteStoryIDInScript : IMessage<CompleteStoryIDInScript>, IMessage, IEquatable<CompleteStoryIDInScript>, IDeepCloneable<CompleteStoryIDInScript>, IBufferMessage
	{
		private static readonly MessageParser<CompleteStoryIDInScript> _parser = new MessageParser<CompleteStoryIDInScript>(() => new CompleteStoryIDInScript());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteStoryIDInScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[73];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteStoryIDInScript.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CompleteStoryIDInScript()
		{
		}

		[DebuggerNonUserCode]
		public CompleteStoryIDInScript(CompleteStoryIDInScript other)
			: this()
		{
			storyID_ = other.storyID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteStoryIDInScript Clone()
		{
			return new CompleteStoryIDInScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).Equals((Cfg.Commoncondition.CompleteStoryIDInScript)(other as CompleteStoryIDInScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteStoryIDInScript other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID != ((Cfg.Commoncondition.CompleteStoryIDInScript)(other)).StoryID) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002b;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID.GetHashCode()));
						goto IL_002b;
					}
					IL_002b:
					num = 0;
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
						goto __obf_state_1300_default;
			__obf_state_1300_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1300_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID));
				goto IL_0082;
			__obf_state_1300_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1300_2;
				}
				return;
			__obf_state_1300_default:
				{
					if (((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID != 0)
					{
						goto __obf_state_1300_3;
					}
					goto IL_0082;
				}
			IL_0082:
				goto __obf_state_1300_1;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0096;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID));
						goto IL_0096;
					}
					IL_0096:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteStoryIDInScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1301_default;
			__obf_state_1301_default:
				if (((Cfg.Commoncondition.CompleteStoryIDInScript)(other)).StoryID != 0)
				{
					goto __obf_state_1301_0;
				}
				goto IL_001c;
			__obf_state_1301_0:
				((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID = (((Cfg.Commoncondition.CompleteStoryIDInScript)(other)).StoryID);
				goto IL_001c;
			__obf_state_1301_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1301_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 1);
						continue;
					case 2:
						((Cfg.Commoncondition.CompleteStoryIDInScript)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

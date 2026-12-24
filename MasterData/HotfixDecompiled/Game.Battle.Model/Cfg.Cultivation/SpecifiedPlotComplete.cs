namespace Cfg.Cultivation
{
	public sealed class SpecifiedPlotComplete : IMessage<SpecifiedPlotComplete>, IMessage, IEquatable<SpecifiedPlotComplete>, IDeepCloneable<SpecifiedPlotComplete>, IBufferMessage
	{
		private static readonly MessageParser<SpecifiedPlotComplete> _parser = new MessageParser<SpecifiedPlotComplete>(() => new SpecifiedPlotComplete());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		[DebuggerNonUserCode]
		public static MessageParser<SpecifiedPlotComplete> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => SpecifiedPlotComplete.Descriptor;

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
		public SpecifiedPlotComplete()
		{
		}

		[DebuggerNonUserCode]
		public SpecifiedPlotComplete(SpecifiedPlotComplete other)
			: this()
		{
			storyID_ = other.storyID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SpecifiedPlotComplete Clone()
		{
			return new SpecifiedPlotComplete(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((SpecifiedPlotComplete)(this)).Equals((SpecifiedPlotComplete)(other as SpecifiedPlotComplete));
		}

		[DebuggerNonUserCode]
		public bool Equals(SpecifiedPlotComplete other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((SpecifiedPlotComplete)(this)).StoryID != ((SpecifiedPlotComplete)(other)).StoryID) ? 4 : 1);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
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
				default:
					num2 = 1;
					if (((SpecifiedPlotComplete)(this)).StoryID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				case 2:
					num2 ^= ((SpecifiedPlotComplete)(this)).StoryID.GetHashCode();
					goto IL_0040;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0040:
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
						goto __obf_state_992_default;
			__obf_state_992_2:
				if (_unknownFields != null)
				{
					goto __obf_state_992_1;
				}
				return;
			__obf_state_992_default:
				if (((SpecifiedPlotComplete)(this)).StoryID != 0)
				{
					goto __obf_state_992_0;
				}
				goto IL_0028;
			__obf_state_992_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((SpecifiedPlotComplete)(this)).StoryID));
				goto IL_0028;
			__obf_state_992_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0028:
				goto __obf_state_992_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((SpecifiedPlotComplete)(this)).StoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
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
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((SpecifiedPlotComplete)(this)).StoryID));
						goto IL_0079;
					}
					IL_0079:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SpecifiedPlotComplete other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_993_default;
			__obf_state_993_default:
				if (((SpecifiedPlotComplete)(other)).StoryID != 0)
				{
					goto __obf_state_993_2;
				}
				goto IL_004c;
			__obf_state_993_2:
				((SpecifiedPlotComplete)(this)).StoryID = (((SpecifiedPlotComplete)(other)).StoryID);
				goto IL_004c;
			__obf_state_993_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_993_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((SpecifiedPlotComplete)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

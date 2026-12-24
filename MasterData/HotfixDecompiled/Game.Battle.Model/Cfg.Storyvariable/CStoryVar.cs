namespace Cfg.Storyvariable
{
	public sealed class CStoryVar : IMessage<CStoryVar>, IMessage, IEquatable<CStoryVar>, IDeepCloneable<CStoryVar>, IBufferMessage
	{
		private static readonly MessageParser<CStoryVar> _parser = new MessageParser<CStoryVar>(() => new CStoryVar());

		private UnknownFieldSet _unknownFields;

		public const int ChangeIDFieldNumber = 1;

		private int changeID_;

		public const int ChangeListFieldNumber = 2;

		private static readonly FieldCodec<StoryVarCmd> _repeated_changeList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Storyvariable.StoryVarCmd>)(Cfg.Storyvariable.StoryVarCmd.Parser));

		private readonly RepeatedField<StoryVarCmd> changeList_ = new RepeatedField<StoryVarCmd>();

		[DebuggerNonUserCode]
		public static MessageParser<CStoryVar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryvariableReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyvariable.CStoryVar.Descriptor;

		[DebuggerNonUserCode]
		public int ChangeID
		{
			get
			{
				return changeID_;
			}
			set
			{
				changeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StoryVarCmd> ChangeList => changeList_;

		[DebuggerNonUserCode]
		public CStoryVar()
		{
		}

		[DebuggerNonUserCode]
		public CStoryVar(CStoryVar other)
			: this()
		{
			changeID_ = other.changeID_;
			changeList_ = ((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(other.changeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStoryVar Clone()
		{
			return new CStoryVar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyvariable.CStoryVar)(this)).Equals((Cfg.Storyvariable.CStoryVar)(other as CStoryVar));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStoryVar other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Storyvariable.CStoryVar)(this)).ChangeID == ((Cfg.Storyvariable.CStoryVar)(other)).ChangeID) ? 2 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 3 : 6);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(changeList_)).Equals((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(other.changeList_))) ? 7 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Storyvariable.CStoryVar)(this)).ChangeID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 ^= changeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= ((Cfg.Storyvariable.CStoryVar)(this)).ChangeID.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(changeList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyvariable.StoryVarCmd>)(_repeated_changeList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Storyvariable.CStoryVar)(this)).ChangeID != 0)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyvariable.CStoryVar)(this)).ChangeID));
					break;
				}
				num = 2;
			}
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
				case 0:
					num2 += ((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(changeList_)).CalculateSize((FieldCodec<Cfg.Storyvariable.StoryVarCmd>)(_repeated_changeList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyvariable.CStoryVar)(this)).ChangeID));
					goto IL_001e;
				default:
					num2 = 0;
					if (((Cfg.Storyvariable.CStoryVar)(this)).ChangeID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStoryVar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_405_default;
			__obf_state_405_default:
				if (((Cfg.Storyvariable.CStoryVar)(other)).ChangeID != 0)
				{
					goto __obf_state_405_1;
				}
				goto IL_0033;
			__obf_state_405_1:
				((Cfg.Storyvariable.CStoryVar)(this)).ChangeID = (((Cfg.Storyvariable.CStoryVar)(other)).ChangeID);
				goto IL_0033;
			__obf_state_405_2:
				{
					((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(changeList_)).Add((IEnumerable<Cfg.Storyvariable.StoryVarCmd>)(other.changeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_405_2;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Storyvariable.CStoryVar)(this)).ChangeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 0:
						num = ((num2 == (uint)18) ? 4 : 3);
						continue;
					case 4:
						((RepeatedField<Cfg.Storyvariable.StoryVarCmd>)(changeList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyvariable.StoryVarCmd>)(_repeated_changeList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

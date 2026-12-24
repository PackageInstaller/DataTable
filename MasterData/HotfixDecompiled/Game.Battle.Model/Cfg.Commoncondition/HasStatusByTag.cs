namespace Cfg.Commoncondition
{
	public sealed class HasStatusByTag : IMessage<HasStatusByTag>, IMessage, IEquatable<HasStatusByTag>, IDeepCloneable<HasStatusByTag>, IBufferMessage
	{
		private static readonly MessageParser<HasStatusByTag> _parser = new MessageParser<HasStatusByTag>(() => new HasStatusByTag());

		private UnknownFieldSet _unknownFields;

		public const int TagListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.Cultivation.StatusTagType> _repeated_tagList_codec = FieldCodec.ForEnum(((uint)8), (Func<Cfg.Cultivation.StatusTagType, int>)((Func<global::Cfg.Cultivation.StatusTagType, int>)((global::Cfg.Cultivation.StatusTagType x) => (int)x)), (Func<int, Cfg.Cultivation.StatusTagType>)((Func<int, global::Cfg.Cultivation.StatusTagType>)((int x) => (global::Cfg.Cultivation.StatusTagType)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.StatusTagType> tagList_ = new RepeatedField<global::Cfg.Cultivation.StatusTagType>();

		[DebuggerNonUserCode]
		public static MessageParser<HasStatusByTag> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[49];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.HasStatusByTag.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Cultivation.StatusTagType> TagList => tagList_;

		[DebuggerNonUserCode]
		public HasStatusByTag()
		{
		}

		[DebuggerNonUserCode]
		public HasStatusByTag(HasStatusByTag other)
			: this()
		{
			tagList_ = ((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.tagList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public HasStatusByTag Clone()
		{
			return new HasStatusByTag(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.HasStatusByTag)(this)).Equals((Cfg.Commoncondition.HasStatusByTag)(other as HasStatusByTag));
		}

		[DebuggerNonUserCode]
		public bool Equals(HasStatusByTag other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = (((RepeatedField<Cfg.Cultivation.StatusTagType>)(tagList_)).Equals((RepeatedField<Cfg.Cultivation.StatusTagType>)(other.tagList_)) ? 0 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					num2 ^= tagList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_003a:
				num = 0;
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Cultivation.StatusTagType>)(tagList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_tagList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Cultivation.StatusTagType>)(tagList_)).CalculateSize((FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_tagList_codec));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(HasStatusByTag other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.StatusTagType>)(tagList_)).Add((IEnumerable<Cfg.Cultivation.StatusTagType>)(other.tagList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						((RepeatedField<Cfg.Cultivation.StatusTagType>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StatusTagType>)(_repeated_tagList_codec));
						break;
					default:
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_004d;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						{
							if (num2 != (uint)(10))
							{
								num = 3;
								continue;
							}
							goto IL_004d;
						}
						IL_004d:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

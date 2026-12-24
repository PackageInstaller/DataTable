namespace Cfg.Myidol
{
	public sealed class TbMyIdolConst : IMessage<TbMyIdolConst>, IMessage, IEquatable<TbMyIdolConst>, IDeepCloneable<TbMyIdolConst>, IBufferMessage
	{
		private static readonly MessageParser<TbMyIdolConst> _parser = new MessageParser<TbMyIdolConst>(() => new TbMyIdolConst());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMyIdolConst> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Myidol.CMyIdolConst>)(Cfg.Myidol.CMyIdolConst.Parser));

		private readonly RepeatedField<CMyIdolConst> dataList_ = new RepeatedField<CMyIdolConst>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMyIdolConst> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.TbMyIdolConst.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMyIdolConst> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMyIdolConst()
		{
		}

		[DebuggerNonUserCode]
		public TbMyIdolConst(TbMyIdolConst other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Myidol.CMyIdolConst>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMyIdolConst Clone()
		{
			return new TbMyIdolConst(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.TbMyIdolConst)(this)).Equals((Cfg.Myidol.TbMyIdolConst)(other as TbMyIdolConst));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMyIdolConst other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Myidol.CMyIdolConst>)(dataList_)).Equals((RepeatedField<Cfg.Myidol.CMyIdolConst>)(other.dataList_))) ? 3 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 2:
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
					num2 ^= dataList_.GetHashCode();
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
				default:
					((RepeatedField<Cfg.Myidol.CMyIdolConst>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Myidol.CMyIdolConst>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Myidol.CMyIdolConst>)(dataList_)).CalculateSize((FieldCodec<Cfg.Myidol.CMyIdolConst>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbMyIdolConst other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Myidol.CMyIdolConst>)(dataList_)).Add((IEnumerable<Cfg.Myidol.CMyIdolConst>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					case 1:
						((RepeatedField<Cfg.Myidol.CMyIdolConst>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Myidol.CMyIdolConst>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

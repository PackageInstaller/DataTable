namespace Cfg.Constant
{
	public sealed class TbSvrConstant : IMessage<TbSvrConstant>, IMessage, IEquatable<TbSvrConstant>, IDeepCloneable<TbSvrConstant>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrConstant> _parser = new MessageParser<TbSvrConstant>(() => new TbSvrConstant());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrConstant> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CSvrConstant>)(CSvrConstant.Parser));

		private readonly RepeatedField<CSvrConstant> dataList_ = new RepeatedField<CSvrConstant>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrConstant> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgConstantReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrConstant.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrConstant> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrConstant()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrConstant(TbSvrConstant other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrConstant>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrConstant Clone()
		{
			return new TbSvrConstant(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrConstant)(this)).Equals((TbSvrConstant)(other as TbSvrConstant));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrConstant other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<CSvrConstant>)(dataList_)).Equals((RepeatedField<CSvrConstant>)(other.dataList_))) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<CSvrConstant>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrConstant>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CSvrConstant>)(dataList_)).CalculateSize((FieldCodec<CSvrConstant>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSvrConstant other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrConstant>)(dataList_)).Add((IEnumerable<CSvrConstant>)(other.dataList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						((RepeatedField<CSvrConstant>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrConstant>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

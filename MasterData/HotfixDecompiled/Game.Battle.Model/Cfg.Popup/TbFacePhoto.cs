namespace Cfg.Popup
{
	public sealed class TbFacePhoto : IMessage<TbFacePhoto>, IMessage, IEquatable<TbFacePhoto>, IDeepCloneable<TbFacePhoto>, IBufferMessage
	{
		private static readonly MessageParser<TbFacePhoto> _parser = new MessageParser<TbFacePhoto>(() => new TbFacePhoto());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<FacePhoto> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Popup.FacePhoto>)(Cfg.Popup.FacePhoto.Parser));

		private readonly RepeatedField<FacePhoto> dataList_ = new RepeatedField<FacePhoto>();

		[DebuggerNonUserCode]
		public static MessageParser<TbFacePhoto> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPopupReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Popup.TbFacePhoto.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<FacePhoto> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbFacePhoto()
		{
		}

		[DebuggerNonUserCode]
		public TbFacePhoto(TbFacePhoto other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Popup.FacePhoto>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbFacePhoto Clone()
		{
			return new TbFacePhoto(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Popup.TbFacePhoto)(this)).Equals((Cfg.Popup.TbFacePhoto)(other as TbFacePhoto));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbFacePhoto other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 1 : 5);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((RepeatedField<Cfg.Popup.FacePhoto>)(dataList_)).Equals((RepeatedField<Cfg.Popup.FacePhoto>)(other.dataList_))) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0053:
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
					((RepeatedField<Cfg.Popup.FacePhoto>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Popup.FacePhoto>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Popup.FacePhoto>)(dataList_)).CalculateSize((FieldCodec<Cfg.Popup.FacePhoto>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbFacePhoto other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Popup.FacePhoto>)(dataList_)).Add((IEnumerable<Cfg.Popup.FacePhoto>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((RepeatedField<Cfg.Popup.FacePhoto>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Popup.FacePhoto>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}

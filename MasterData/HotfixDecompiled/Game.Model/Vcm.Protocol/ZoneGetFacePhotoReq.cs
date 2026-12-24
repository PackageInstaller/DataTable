namespace Vcm.Protocol
{
	public sealed class ZoneGetFacePhotoReq : IMessage<ZoneGetFacePhotoReq>, IMessage, IEquatable<ZoneGetFacePhotoReq>, IDeepCloneable<ZoneGetFacePhotoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGetFacePhotoReq> _parser = new MessageParser<ZoneGetFacePhotoReq>(() => new ZoneGetFacePhotoReq());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_id_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> id_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGetFacePhotoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGetFacePhotoReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> Id => id_;

		[DebuggerNonUserCode]
		public ZoneGetFacePhotoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGetFacePhotoReq(ZoneGetFacePhotoReq other)
			: this()
		{
			id_ = ((RepeatedField<int>)(other.id_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGetFacePhotoReq Clone()
		{
			return new ZoneGetFacePhotoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGetFacePhotoReq)(this)).Equals((ZoneGetFacePhotoReq)(other as ZoneGetFacePhotoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGetFacePhotoReq other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<int>)(id_)).Equals((RepeatedField<int>)(other.id_))) ? 3 : 0);
					break;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= id_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<int>)(id_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_id_codec));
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(id_)).CalculateSize((FieldCodec<int>)(_repeated_id_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGetFacePhotoReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(id_)).Add((IEnumerable<int>)(other.id_));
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
					case 0:
						((RepeatedField<int>)(id_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_id_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						if (num2 != (uint)(10))
						{
							num = 4;
							continue;
						}
						goto IL_0026;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							if (num2 != (uint)8)
							{
								num = 1;
								continue;
							}
							goto IL_0026;
						}
						IL_0026:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

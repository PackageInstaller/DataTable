namespace Cfg.Svrmailconf
{
	public sealed class Attachment : IMessage<Attachment>, IMessage, IEquatable<Attachment>, IDeepCloneable<Attachment>, IBufferMessage
	{
		private static readonly MessageParser<Attachment> _parser = new MessageParser<Attachment>(() => new Attachment());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<Attachment> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrmailconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Attachment.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Attachment()
		{
		}

		[DebuggerNonUserCode]
		public Attachment(Attachment other)
			: this()
		{
			id_ = other.id_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Attachment Clone()
		{
			return new Attachment(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Attachment)(this)).Equals((Attachment)(other as Attachment));
		}

		[DebuggerNonUserCode]
		public bool Equals(Attachment other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Attachment)(this)).Count == ((Attachment)(other)).Count) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Attachment)(this)).Id != ((Attachment)(other)).Id) ? 7 : 1);
					break;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Attachment)(this)).Id.GetHashCode();
					goto IL_0084;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Attachment)(this)).Count.GetHashCode()));
					goto IL_00d7;
				default:
					num2 = 1;
					if (((Attachment)(this)).Id != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0084;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						if (((Attachment)(this)).Count != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00d7;
					}
					IL_0084:
					num = 5;
					continue;
					IL_00d7:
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
						goto __obf_state_384_default;
			__obf_state_384_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Attachment)(this)).Count));
				goto IL_00df;
			__obf_state_384_5:
				if (_unknownFields != null)
				{
					goto __obf_state_384_0;
				}
				return;
			__obf_state_384_default:
				if (((Attachment)(this)).Id != 0)
				{
					goto __obf_state_384_2;
				}
				goto IL_0061;
			__obf_state_384_1:
				if (((Attachment)(this)).Count != 0)
				{
					goto __obf_state_384_3;
				}
				goto IL_00df;
			__obf_state_384_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Attachment)(this)).Id));
				goto IL_0061;
			__obf_state_384_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00df:
				goto __obf_state_384_5;
			IL_0061:
				goto __obf_state_384_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Attachment)(this)).Id));
					goto IL_00cf;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Attachment)(this)).Count));
					goto IL_00a9;
				case 2:
					if (((Attachment)(this)).Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a9;
				default:
					num2 = 0;
					if (((Attachment)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cf;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00cf:
					num = 2;
					continue;
					IL_00a9:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Attachment other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_385_default;
			__obf_state_385_0:
				((Attachment)(this)).Count = (((Attachment)(other)).Count);
				goto IL_0066;
			__obf_state_385_default:
				if (((Attachment)(other)).Id != 0)
				{
					goto __obf_state_385_1;
				}
				goto IL_009a;
			__obf_state_385_1:
				((Attachment)(this)).Id = (((Attachment)(other)).Id);
				goto IL_009a;
			__obf_state_385_3:
				if (((Attachment)(other)).Count != 0)
				{
					goto __obf_state_385_0;
				}
				goto IL_0066;
			__obf_state_385_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0066:
				goto __obf_state_385_4;
			IL_009a:
				goto __obf_state_385_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						((Attachment)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 4);
						continue;
					case 1:
						((Attachment)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

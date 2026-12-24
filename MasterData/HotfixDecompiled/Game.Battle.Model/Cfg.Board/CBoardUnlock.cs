namespace Cfg.Board
{
	public sealed class CBoardUnlock : IMessage<CBoardUnlock>, IMessage, IEquatable<CBoardUnlock>, IDeepCloneable<CBoardUnlock>, IBufferMessage
	{
		private static readonly MessageParser<CBoardUnlock> _parser = new MessageParser<CBoardUnlock>(() => new CBoardUnlock());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int NeedPerceptionFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_needPerception_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> needPerception_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CBoardUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CBoardUnlock.Descriptor;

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
		public RepeatedField<int> NeedPerception => needPerception_;

		[DebuggerNonUserCode]
		public CBoardUnlock()
		{
		}

		[DebuggerNonUserCode]
		public CBoardUnlock(CBoardUnlock other)
			: this()
		{
			id_ = other.id_;
			needPerception_ = ((RepeatedField<int>)(other.needPerception_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBoardUnlock Clone()
		{
			return new CBoardUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CBoardUnlock)(this)).Equals((Cfg.Board.CBoardUnlock)(other as CBoardUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBoardUnlock other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<int>)(needPerception_)).Equals((RepeatedField<int>)(other.needPerception_))) ? 0 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Board.CBoardUnlock)(this)).Id == ((Cfg.Board.CBoardUnlock)(other)).Id) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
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
					num2 = ExprUtility.Xor((num2), (needPerception_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Board.CBoardUnlock)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a6;
				case 3:
					num2 ^= ((Cfg.Board.CBoardUnlock)(this)).Id.GetHashCode();
					goto IL_00a6;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00a6:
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
						goto __obf_state_1393_default;
			__obf_state_1393_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBoardUnlock)(this)).Id));
				goto IL_00a3;
			__obf_state_1393_default:
				if (((Cfg.Board.CBoardUnlock)(this)).Id != 0)
				{
					goto __obf_state_1393_3;
				}
				goto IL_00a3;
			__obf_state_1393_1:
				((RepeatedField<int>)(needPerception_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_needPerception_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1393_2;
				}
				return;
			__obf_state_1393_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a3:
				goto __obf_state_1393_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBoardUnlock)(this)).Id));
					goto IL_0036;
				default:
					num2 = 0;
					if (((Cfg.Board.CBoardUnlock)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 0:
					{
						num2 += ((RepeatedField<int>)(needPerception_)).CalculateSize((FieldCodec<int>)(_repeated_needPerception_codec));
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0036:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBoardUnlock other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1394_default;
			__obf_state_1394_0:
				((Cfg.Board.CBoardUnlock)(this)).Id = (((Cfg.Board.CBoardUnlock)(other)).Id);
				goto IL_0034;
			__obf_state_1394_default:
				if (((Cfg.Board.CBoardUnlock)(other)).Id != 0)
				{
					goto __obf_state_1394_0;
				}
				goto IL_0034;
			__obf_state_1394_2:
				{
					((RepeatedField<int>)(needPerception_)).Add((IEnumerable<int>)(other.needPerception_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1394_2;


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
					case 4:
						if (num2 != (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_00dc;
					case 1:
						((Cfg.Board.CBoardUnlock)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 2:
						((RepeatedField<int>)(needPerception_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_needPerception_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 6:
						{
							if (num2 != (uint)18)
							{
								num = 5;
								continue;
							}
							goto IL_00dc;
						}
						IL_00dc:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Vtuberchallenge
{
	public sealed class CBossEntryAndBuff : IMessage<CBossEntryAndBuff>, IMessage, IEquatable<CBossEntryAndBuff>, IDeepCloneable<CBossEntryAndBuff>, IBufferMessage
	{
		private static readonly MessageParser<CBossEntryAndBuff> _parser = new MessageParser<CBossEntryAndBuff>(() => new CBossEntryAndBuff());

		private UnknownFieldSet _unknownFields;

		public const int CellIDFieldNumber = 1;

		private int cellID_;

		public const int EntryIDFieldNumber = 2;

		private int entryID_;

		[DebuggerNonUserCode]
		public static MessageParser<CBossEntryAndBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBossEntryAndBuff.Descriptor;

		[DebuggerNonUserCode]
		public int CellID
		{
			get
			{
				return cellID_;
			}
			set
			{
				cellID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EntryID
		{
			get
			{
				return entryID_;
			}
			set
			{
				entryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBossEntryAndBuff()
		{
		}

		[DebuggerNonUserCode]
		public CBossEntryAndBuff(CBossEntryAndBuff other)
			: this()
		{
			cellID_ = other.cellID_;
			entryID_ = other.entryID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBossEntryAndBuff Clone()
		{
			return new CBossEntryAndBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBossEntryAndBuff)(this)).Equals((CBossEntryAndBuff)(other as CBossEntryAndBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBossEntryAndBuff other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
					num = ((((CBossEntryAndBuff)(this)).EntryID == ((CBossEntryAndBuff)(other)).EntryID) ? 4 : 5);
					break;
				case 2:
					num = ((other != this) ? 0 : 7);
					break;
				case 0:
					num = ((((CBossEntryAndBuff)(this)).CellID == ((CBossEntryAndBuff)(other)).CellID) ? 6 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((CBossEntryAndBuff)(this)).CellID.GetHashCode();
					goto IL_007f;
				case 1:
					if (((CBossEntryAndBuff)(this)).EntryID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d7;
				default:
					num2 = 1;
					if (((CBossEntryAndBuff)(this)).CellID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007f;
				case 4:
					{
						num2 ^= ((CBossEntryAndBuff)(this)).EntryID.GetHashCode();
						goto IL_00d7;
					}
					IL_00d7:
					num = 5;
					continue;
					IL_007f:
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
						goto __obf_state_22_default;
			__obf_state_22_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBossEntryAndBuff)(this)).EntryID));
				goto IL_00e2;
			__obf_state_22_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_22_default:
				if (((CBossEntryAndBuff)(this)).CellID != 0)
				{
					goto __obf_state_22_1;
				}
				goto IL_0059;
			__obf_state_22_0:
				if (_unknownFields != null)
				{
					goto __obf_state_22_4;
				}
				return;
			__obf_state_22_2:
				if (((CBossEntryAndBuff)(this)).EntryID != 0)
				{
					goto __obf_state_22_3;
				}
				goto IL_00e2;
			__obf_state_22_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBossEntryAndBuff)(this)).CellID));
					goto IL_0059;
				}
			IL_00e2:
				goto __obf_state_22_0;
			IL_0059:
				goto __obf_state_22_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CBossEntryAndBuff)(this)).EntryID))));
					goto IL_0116;
				case 4:
					if (((CBossEntryAndBuff)(this)).EntryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0116;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CBossEntryAndBuff)(this)).CellID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d3;
				case 1:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CBossEntryAndBuff)(this)).CellID))));
						goto IL_00d3;
					}
					IL_0116:
					num = 0;
					continue;
					IL_00d3:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBossEntryAndBuff other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_23_default;
			__obf_state_23_4:
				((CBossEntryAndBuff)(this)).EntryID = (((CBossEntryAndBuff)(other)).EntryID);
				goto IL_0082;
			__obf_state_23_default:
				if (((CBossEntryAndBuff)(other)).CellID != 0)
				{
					goto __obf_state_23_2;
				}
				goto IL_008d;
			__obf_state_23_1:
				if (((CBossEntryAndBuff)(other)).EntryID != 0)
				{
					goto __obf_state_23_4;
				}
				goto IL_0082;
			__obf_state_23_2:
				((CBossEntryAndBuff)(this)).CellID = (((CBossEntryAndBuff)(other)).CellID);
				goto IL_008d;
			__obf_state_23_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0082:
				goto __obf_state_23_0;
			IL_008d:
				goto __obf_state_23_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 5:
						((CBossEntryAndBuff)(this)).CellID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 0 : 2);
						continue;
					case 2:
						((CBossEntryAndBuff)(this)).EntryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

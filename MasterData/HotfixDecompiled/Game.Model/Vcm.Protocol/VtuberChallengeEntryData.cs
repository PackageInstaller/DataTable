namespace Vcm.Protocol
{
	public sealed class VtuberChallengeEntryData : IMessage<VtuberChallengeEntryData>, IMessage, IEquatable<VtuberChallengeEntryData>, IDeepCloneable<VtuberChallengeEntryData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<VtuberChallengeEntryData> _parser = new MessageParser<VtuberChallengeEntryData>(() => new VtuberChallengeEntryData());

		private UnknownFieldSet _unknownFields;

		public const int EntryIdFieldNumber = 1;

		private int entryId_;

		public const int CellIdFieldNumber = 2;

		private int cellId_;

		[DebuggerNonUserCode]
		public static MessageParser<VtuberChallengeEntryData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[136];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => VtuberChallengeEntryData.Descriptor;

		[DebuggerNonUserCode]
		public int EntryId
		{
			get
			{
				return entryId_;
			}
			set
			{
				entryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CellId
		{
			get
			{
				return cellId_;
			}
			set
			{
				cellId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VtuberChallengeEntryData()
		{
		}

		[DebuggerNonUserCode]
		public VtuberChallengeEntryData(VtuberChallengeEntryData other)
			: this()
		{
			entryId_ = other.entryId_;
			cellId_ = other.cellId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public VtuberChallengeEntryData Clone()
		{
			return new VtuberChallengeEntryData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((VtuberChallengeEntryData)(this)).Equals((VtuberChallengeEntryData)(other as VtuberChallengeEntryData));
		}

		[DebuggerNonUserCode]
		public bool Equals(VtuberChallengeEntryData other)
		{
			int num = ((other != null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 6:
					num = ((other == this) ? 2 : 4);
					break;
				case 5:
					num = ((((VtuberChallengeEntryData)(this)).CellId != ((VtuberChallengeEntryData)(other)).CellId) ? 0 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((VtuberChallengeEntryData)(this)).EntryId == ((VtuberChallengeEntryData)(other)).EntryId) ? 5 : 7);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((VtuberChallengeEntryData)(this)).EntryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ce;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((VtuberChallengeEntryData)(this)).EntryId.GetHashCode();
					goto IL_00ce;
				case 3:
					num2 ^= ((VtuberChallengeEntryData)(this)).CellId.GetHashCode();
					goto IL_0066;
				case 1:
					{
						if (((VtuberChallengeEntryData)(this)).CellId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0066;
					}
					IL_00ce:
					num = 1;
					continue;
					IL_0066:
					num = 5;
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
						goto __obf_state_263_default;
			__obf_state_263_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((VtuberChallengeEntryData)(this)).EntryId));
				goto IL_0065;
			__obf_state_263_default:
				if (((VtuberChallengeEntryData)(this)).EntryId != 0)
				{
					goto __obf_state_263_1;
				}
				goto IL_0065;
			__obf_state_263_5:
				if (_unknownFields != null)
				{
					goto __obf_state_263_4;
				}
				return;
			__obf_state_263_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_263_2:
				if (((VtuberChallengeEntryData)(this)).CellId != 0)
				{
					goto __obf_state_263_3;
				}
				goto IL_00df;
			__obf_state_263_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((VtuberChallengeEntryData)(this)).CellId));
					goto IL_00df;
				}
			IL_0065:
				goto __obf_state_263_2;
			IL_00df:
				goto __obf_state_263_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((VtuberChallengeEntryData)(this)).CellId));
					goto IL_00b6;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((VtuberChallengeEntryData)(this)).CellId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b6;
				default:
					num2 = 0;
					if (((VtuberChallengeEntryData)(this)).EntryId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f2;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((VtuberChallengeEntryData)(this)).EntryId));
						goto IL_00f2;
					}
					IL_00b6:
					num = 5;
					continue;
					IL_00f2:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(VtuberChallengeEntryData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_264_default;
			__obf_state_264_3:
				if (((VtuberChallengeEntryData)(other)).CellId != 0)
				{
					goto __obf_state_264_2;
				}
				goto IL_0033;
			__obf_state_264_default:
				if (((VtuberChallengeEntryData)(other)).EntryId != 0)
				{
					goto __obf_state_264_4;
				}
				goto IL_006b;
			__obf_state_264_4:
				((VtuberChallengeEntryData)(this)).EntryId = (((VtuberChallengeEntryData)(other)).EntryId);
				goto IL_006b;
			__obf_state_264_2:
				((VtuberChallengeEntryData)(this)).CellId = (((VtuberChallengeEntryData)(other)).CellId);
				goto IL_0033;
			__obf_state_264_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_264_1;
			IL_006b:
				goto __obf_state_264_3;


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
					case 2:
						((VtuberChallengeEntryData)(this)).EntryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)16) ? 1 : 4);
						continue;
					case 1:
						((VtuberChallengeEntryData)(this)).CellId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}

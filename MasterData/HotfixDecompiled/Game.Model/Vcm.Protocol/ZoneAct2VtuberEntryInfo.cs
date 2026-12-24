namespace Vcm.Protocol
{
	public sealed class ZoneAct2VtuberEntryInfo : IMessage<ZoneAct2VtuberEntryInfo>, IMessage, IEquatable<ZoneAct2VtuberEntryInfo>, IDeepCloneable<ZoneAct2VtuberEntryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct2VtuberEntryInfo> _parser = new MessageParser<ZoneAct2VtuberEntryInfo>(() => new ZoneAct2VtuberEntryInfo());

		private UnknownFieldSet _unknownFields;

		public const int EntryIdFieldNumber = 1;

		private int entryId_;

		public const int CellIdFieldNumber = 2;

		private int cellId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct2VtuberEntryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct2VtuberEntryInfo.Descriptor;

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
		public ZoneAct2VtuberEntryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct2VtuberEntryInfo(ZoneAct2VtuberEntryInfo other)
			: this()
		{
			entryId_ = other.entryId_;
			cellId_ = other.cellId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct2VtuberEntryInfo Clone()
		{
			return new ZoneAct2VtuberEntryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct2VtuberEntryInfo)(this)).Equals((ZoneAct2VtuberEntryInfo)(other as ZoneAct2VtuberEntryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct2VtuberEntryInfo other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneAct2VtuberEntryInfo)(this)).CellId != ((ZoneAct2VtuberEntryInfo)(other)).CellId) ? 4 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneAct2VtuberEntryInfo)(this)).EntryId != ((ZoneAct2VtuberEntryInfo)(other)).EntryId) ? 6 : 0);
					break;
				case 5:
					num = ((other != this) ? 1 : 2);
					break;
				case 3:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneAct2VtuberEntryInfo)(this)).EntryId.GetHashCode()));
					goto IL_0083;
				case 3:
					if (((ZoneAct2VtuberEntryInfo)(this)).CellId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008e;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneAct2VtuberEntryInfo)(this)).EntryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0083;
				case 0:
					{
						num2 ^= ((ZoneAct2VtuberEntryInfo)(this)).CellId.GetHashCode();
						goto IL_008e;
					}
					IL_008e:
					num = 4;
					continue;
					IL_0083:
					num = 3;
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
						goto __obf_state_358_default;
			__obf_state_358_3:
				if (((ZoneAct2VtuberEntryInfo)(this)).CellId != 0)
				{
					goto __obf_state_358_1;
				}
				goto IL_003d;
			__obf_state_358_default:
				if (((ZoneAct2VtuberEntryInfo)(this)).EntryId != 0)
				{
					goto __obf_state_358_5;
				}
				goto IL_006a;
			__obf_state_358_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_358_4:
				if (_unknownFields != null)
				{
					goto __obf_state_358_0;
				}
				return;
			__obf_state_358_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberEntryInfo)(this)).EntryId));
				goto IL_006a;
			__obf_state_358_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2VtuberEntryInfo)(this)).CellId));
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_358_4;
			IL_006a:
				goto __obf_state_358_3;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((ZoneAct2VtuberEntryInfo)(this)).CellId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0043;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAct2VtuberEntryInfo)(this)).EntryId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003b;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberEntryInfo)(this)).CellId))));
					goto IL_0043;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct2VtuberEntryInfo)(this)).EntryId));
						goto IL_003b;
					}
					IL_0043:
					num = 2;
					continue;
					IL_003b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct2VtuberEntryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_359_default;
			__obf_state_359_2:
				((ZoneAct2VtuberEntryInfo)(this)).CellId = (((ZoneAct2VtuberEntryInfo)(other)).CellId);
				goto IL_0060;
			__obf_state_359_3:
				if (((ZoneAct2VtuberEntryInfo)(other)).CellId != 0)
				{
					goto __obf_state_359_2;
				}
				goto IL_0060;
			__obf_state_359_default:
				if (((ZoneAct2VtuberEntryInfo)(other)).EntryId != 0)
				{
					goto __obf_state_359_1;
				}
				goto IL_0080;
			__obf_state_359_1:
				((ZoneAct2VtuberEntryInfo)(this)).EntryId = (((ZoneAct2VtuberEntryInfo)(other)).EntryId);
				goto IL_0080;
			__obf_state_359_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_359_3;
			IL_0060:
				goto __obf_state_359_0;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 0);
						continue;
					case 0:
						((ZoneAct2VtuberEntryInfo)(this)).CellId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneAct2VtuberEntryInfo)(this)).EntryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

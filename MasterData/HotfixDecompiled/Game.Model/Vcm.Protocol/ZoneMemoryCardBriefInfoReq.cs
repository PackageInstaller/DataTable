namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardBriefInfoReq : IMessage<ZoneMemoryCardBriefInfoReq>, IMessage, IEquatable<ZoneMemoryCardBriefInfoReq>, IDeepCloneable<ZoneMemoryCardBriefInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardBriefInfoReq> _parser = new MessageParser<ZoneMemoryCardBriefInfoReq>(() => new ZoneMemoryCardBriefInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int SortTypeFieldNumber = 2;

		private int sortType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardBriefInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardBriefInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SortType
		{
			get
			{
				return sortType_;
			}
			set
			{
				sortType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfoReq(ZoneMemoryCardBriefInfoReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			sortType_ = other.sortType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardBriefInfoReq Clone()
		{
			return new ZoneMemoryCardBriefInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardBriefInfoReq)(this)).Equals((ZoneMemoryCardBriefInfoReq)(other as ZoneMemoryCardBriefInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardBriefInfoReq other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneMemoryCardBriefInfoReq)(this)).SortType != ((ZoneMemoryCardBriefInfoReq)(other)).SortType) ? 5 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((ZoneMemoryCardBriefInfoReq)(this)).ScriptId != ((ZoneMemoryCardBriefInfoReq)(other)).ScriptId) ? 1 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneMemoryCardBriefInfoReq)(this)).ScriptId.GetHashCode()));
					goto IL_0072;
				case 3:
					num2 ^= ((ZoneMemoryCardBriefInfoReq)(this)).SortType.GetHashCode();
					goto IL_00d1;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((ZoneMemoryCardBriefInfoReq)(this)).SortType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d1;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((ZoneMemoryCardBriefInfoReq)(this)).ScriptId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0072;
					}
					IL_00d1:
					num = 1;
					continue;
					IL_0072:
					num = 4;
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
						goto __obf_state_981_default;
			__obf_state_981_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfoReq)(this)).SortType));
				goto IL_00e2;
			__obf_state_981_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMemoryCardBriefInfoReq)(this)).ScriptId));
				goto IL_0026;
			__obf_state_981_default:
				if (((ZoneMemoryCardBriefInfoReq)(this)).ScriptId != 0)
				{
					goto __obf_state_981_1;
				}
				goto IL_0026;
			__obf_state_981_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_981_2:
				if (((ZoneMemoryCardBriefInfoReq)(this)).SortType != 0)
				{
					goto __obf_state_981_3;
				}
				goto IL_00e2;
			__obf_state_981_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_981_0;
					}
					return;
				}
			IL_0026:
				goto __obf_state_981_2;
			IL_00e2:
				goto __obf_state_981_5;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfoReq)(this)).ScriptId));
					goto IL_0029;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMemoryCardBriefInfoReq)(this)).SortType));
					goto IL_0101;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneMemoryCardBriefInfoReq)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0029;
				case 2:
					{
						if (((ZoneMemoryCardBriefInfoReq)(this)).SortType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0101;
					}
					IL_0101:
					num = 5;
					continue;
					IL_0029:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardBriefInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_982_default;
			__obf_state_982_4:
				((ZoneMemoryCardBriefInfoReq)(this)).ScriptId = (((ZoneMemoryCardBriefInfoReq)(other)).ScriptId);
				goto IL_0032;
			__obf_state_982_0:
				((ZoneMemoryCardBriefInfoReq)(this)).SortType = (((ZoneMemoryCardBriefInfoReq)(other)).SortType);
				goto IL_0079;
			__obf_state_982_3:
				if (((ZoneMemoryCardBriefInfoReq)(other)).SortType != 0)
				{
					goto __obf_state_982_0;
				}
				goto IL_0079;
			__obf_state_982_default:
				if (((ZoneMemoryCardBriefInfoReq)(other)).ScriptId != 0)
				{
					goto __obf_state_982_4;
				}
				goto IL_0032;
			__obf_state_982_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0032:
				goto __obf_state_982_3;
			IL_0079:
				goto __obf_state_982_1;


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
					case 3:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 2:
						((ZoneMemoryCardBriefInfoReq)(this)).SortType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneMemoryCardBriefInfoReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

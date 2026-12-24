namespace Vcm.Protocol
{
	public sealed class ZoneAct3BlessLikeReq : IMessage<ZoneAct3BlessLikeReq>, IMessage, IEquatable<ZoneAct3BlessLikeReq>, IDeepCloneable<ZoneAct3BlessLikeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct3BlessLikeReq> _parser = new MessageParser<ZoneAct3BlessLikeReq>(() => new ZoneAct3BlessLikeReq());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int UniqueIdFieldNumber = 2;

		private long uniqueId_;

		public const int LikeNumFieldNumber = 3;

		private int likeNum_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3BlessLikeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3BlessLikeReq.Descriptor;

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long UniqueId
		{
			get
			{
				return uniqueId_;
			}
			set
			{
				uniqueId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LikeNum
		{
			get
			{
				return likeNum_;
			}
			set
			{
				likeNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessLikeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessLikeReq(ZoneAct3BlessLikeReq other)
			: this()
		{
			actId_ = other.actId_;
			uniqueId_ = other.uniqueId_;
			likeNum_ = other.likeNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessLikeReq Clone()
		{
			return new ZoneAct3BlessLikeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3BlessLikeReq)(this)).Equals((ZoneAct3BlessLikeReq)(other as ZoneAct3BlessLikeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3BlessLikeReq other)
		{
			int num = ((other == null) ? 9 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneAct3BlessLikeReq)(this)).LikeNum != ((ZoneAct3BlessLikeReq)(other)).LikeNum) ? 7 : 1);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneAct3BlessLikeReq)(this)).ActId != ((ZoneAct3BlessLikeReq)(other)).ActId) ? 2 : 3);
					break;
				case 3:
					num = ((((ZoneAct3BlessLikeReq)(this)).UniqueId != ((ZoneAct3BlessLikeReq)(other)).UniqueId) ? 8 : 0);
					break;
				case 6:
					num = ((other != this) ? 5 : 4);
					break;
				case 1:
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
				case 1:
					num2 ^= ((ZoneAct3BlessLikeReq)(this)).LikeNum.GetHashCode();
					goto IL_00af;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneAct3BlessLikeReq)(this)).UniqueId.GetHashCode();
					goto IL_0105;
				case 3:
					if (((ZoneAct3BlessLikeReq)(this)).LikeNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00af;
				default:
					num2 = 1;
					if (((ZoneAct3BlessLikeReq)(this)).ActId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 ^= ((ZoneAct3BlessLikeReq)(this)).ActId.GetHashCode();
					goto IL_0051;
				case 5:
					{
						if (((ZoneAct3BlessLikeReq)(this)).UniqueId != 0L)
						{
							num = 7;
							continue;
						}
						goto IL_0105;
					}
					IL_00af:
					num = 4;
					continue;
					IL_0051:
					num = 5;
					continue;
					IL_0105:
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
						goto __obf_state_370_default;
			__obf_state_370_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneAct3BlessLikeReq)(this)).UniqueId));
				goto IL_00e0;
			__obf_state_370_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3BlessLikeReq)(this)).LikeNum));
				goto IL_00bf;
			__obf_state_370_2:
				if (_unknownFields != null)
				{
					goto __obf_state_370_4;
				}
				return;
			__obf_state_370_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3BlessLikeReq)(this)).ActId));
				goto IL_00d5;
			__obf_state_370_default:
				if (((ZoneAct3BlessLikeReq)(this)).ActId != 0)
				{
					goto __obf_state_370_6;
				}
				goto IL_00d5;
			__obf_state_370_5:
				if (((ZoneAct3BlessLikeReq)(this)).UniqueId != 0L)
				{
					goto __obf_state_370_7;
				}
				goto IL_00e0;
			__obf_state_370_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_370_3:
				{
					if (((ZoneAct3BlessLikeReq)(this)).LikeNum != 0)
					{
						goto __obf_state_370_1;
					}
					goto IL_00bf;
				}
			IL_00bf:
				goto __obf_state_370_2;
			IL_00d5:
				goto __obf_state_370_5;
			IL_00e0:
				goto __obf_state_370_3;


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
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneAct3BlessLikeReq)(this)).UniqueId));
					goto IL_002e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct3BlessLikeReq)(this)).LikeNum));
					goto IL_00d5;
				case 2:
					if (((ZoneAct3BlessLikeReq)(this)).LikeNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d5;
				default:
					num2 = 0;
					if (((ZoneAct3BlessLikeReq)(this)).ActId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0160;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAct3BlessLikeReq)(this)).ActId))));
					goto IL_0160;
				case 5:
					if (((ZoneAct3BlessLikeReq)(this)).UniqueId != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00d5:
					num = 4;
					continue;
					IL_0160:
					num = 5;
					continue;
					IL_002e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3BlessLikeReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_371_default;
			__obf_state_371_2:
				if (((ZoneAct3BlessLikeReq)(other)).LikeNum != 0)
				{
					goto __obf_state_371_0;
				}
				goto IL_00e3;
			__obf_state_371_default:
				if (((ZoneAct3BlessLikeReq)(other)).ActId != 0)
				{
					goto __obf_state_371_1;
				}
				goto IL_0068;
			__obf_state_371_1:
				((ZoneAct3BlessLikeReq)(this)).ActId = (((ZoneAct3BlessLikeReq)(other)).ActId);
				goto IL_0068;
			__obf_state_371_4:
				if (((ZoneAct3BlessLikeReq)(other)).UniqueId != 0L)
				{
					goto __obf_state_371_6;
				}
				goto IL_0097;
			__obf_state_371_6:
				((ZoneAct3BlessLikeReq)(this)).UniqueId = (((ZoneAct3BlessLikeReq)(other)).UniqueId);
				goto IL_0097;
			__obf_state_371_0:
				((ZoneAct3BlessLikeReq)(this)).LikeNum = (((ZoneAct3BlessLikeReq)(other)).LikeNum);
				goto IL_00e3;
			__obf_state_371_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0097:
				goto __obf_state_371_2;
			IL_00e3:
				goto __obf_state_371_5;
			IL_0068:
				goto __obf_state_371_4;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 7);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneAct3BlessLikeReq)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneAct3BlessLikeReq)(this)).UniqueId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 5:
						((ZoneAct3BlessLikeReq)(this)).LikeNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 5);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 4 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

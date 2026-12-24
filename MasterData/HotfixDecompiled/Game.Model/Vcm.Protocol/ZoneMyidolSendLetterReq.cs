namespace Vcm.Protocol
{
	public sealed class ZoneMyidolSendLetterReq : IMessage<ZoneMyidolSendLetterReq>, IMessage, IEquatable<ZoneMyidolSendLetterReq>, IDeepCloneable<ZoneMyidolSendLetterReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMyidolSendLetterReq> _parser = new MessageParser<ZoneMyidolSendLetterReq>(() => new ZoneMyidolSendLetterReq());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int NumFieldNumber = 2;

		private int num_;

		public const int TagIdFieldNumber = 3;

		private int tagId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolSendLetterReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolSendLetterReq.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TagId
		{
			get
			{
				return tagId_;
			}
			set
			{
				tagId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolSendLetterReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolSendLetterReq(ZoneMyidolSendLetterReq other)
			: this()
		{
			ipId_ = other.ipId_;
			num_ = other.num_;
			tagId_ = other.tagId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMyidolSendLetterReq Clone()
		{
			return new ZoneMyidolSendLetterReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolSendLetterReq)(this)).Equals((ZoneMyidolSendLetterReq)(other as ZoneMyidolSendLetterReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolSendLetterReq other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneMyidolSendLetterReq)(this)).TagId != ((ZoneMyidolSendLetterReq)(other)).TagId) ? 3 : 8);
					break;
				case 4:
					num = ((((ZoneMyidolSendLetterReq)(this)).IpId == ((ZoneMyidolSendLetterReq)(other)).IpId) ? 9 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other == this) ? 6 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneMyidolSendLetterReq)(this)).Num != ((ZoneMyidolSendLetterReq)(other)).Num) ? 0 : 1);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((ZoneMyidolSendLetterReq)(this)).TagId.GetHashCode();
					goto IL_0031;
				case 7:
					if (((ZoneMyidolSendLetterReq)(this)).TagId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 0:
					num2 ^= ((ZoneMyidolSendLetterReq)(this)).IpId.GetHashCode();
					goto IL_00df;
				case 5:
					num2 ^= ((ZoneMyidolSendLetterReq)(this)).Num.GetHashCode();
					goto IL_0039;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneMyidolSendLetterReq)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00df;
				case 1:
					{
						if (((ZoneMyidolSendLetterReq)(this)).Num != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0039;
					}
					IL_0031:
					num = 3;
					continue;
					IL_0039:
					num = 7;
					continue;
					IL_00df:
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
						goto __obf_state_1007_default;
			__obf_state_1007_7:
				if (((ZoneMyidolSendLetterReq)(this)).TagId != 0)
				{
					goto __obf_state_1007_5;
				}
				goto IL_006c;
			__obf_state_1007_default:
				if (((ZoneMyidolSendLetterReq)(this)).IpId != 0)
				{
					goto __obf_state_1007_6;
				}
				goto IL_0064;
			__obf_state_1007_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1007_4;
				}
				return;
			__obf_state_1007_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterReq)(this)).IpId));
				goto IL_0064;
			__obf_state_1007_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1007_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterReq)(this)).TagId));
				goto IL_006c;
			__obf_state_1007_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterReq)(this)).Num));
				goto IL_00d0;
			__obf_state_1007_1:
				{
					if (((ZoneMyidolSendLetterReq)(this)).Num != 0)
					{
						goto __obf_state_1007_2;
					}
					goto IL_00d0;
				}
			IL_0064:
				goto __obf_state_1007_1;
			IL_00d0:
				goto __obf_state_1007_7;
			IL_006c:
				goto __obf_state_1007_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterReq)(this)).IpId));
					goto IL_011d;
				case 6:
					if (((ZoneMyidolSendLetterReq)(this)).Num != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e7;
				default:
					num2 = 0;
					if (((ZoneMyidolSendLetterReq)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011d;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterReq)(this)).TagId))));
					goto IL_00fc;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterReq)(this)).Num));
					goto IL_00e7;
				case 1:
					{
						if (((ZoneMyidolSendLetterReq)(this)).TagId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00fc;
					}
					IL_011d:
					num = 6;
					continue;
					IL_00e7:
					num = 1;
					continue;
					IL_00fc:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolSendLetterReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1008_default;
			__obf_state_1008_6:
				((ZoneMyidolSendLetterReq)(this)).TagId = (((ZoneMyidolSendLetterReq)(other)).TagId);
				goto IL_006e;
			__obf_state_1008_1:
				if (((ZoneMyidolSendLetterReq)(other)).TagId != 0)
				{
					goto __obf_state_1008_6;
				}
				goto IL_006e;
			__obf_state_1008_default:
				if (((ZoneMyidolSendLetterReq)(other)).IpId != 0)
				{
					goto __obf_state_1008_3;
				}
				goto IL_005e;
			__obf_state_1008_3:
				((ZoneMyidolSendLetterReq)(this)).IpId = (((ZoneMyidolSendLetterReq)(other)).IpId);
				goto IL_005e;
			__obf_state_1008_4:
				if (((ZoneMyidolSendLetterReq)(other)).Num != 0)
				{
					goto __obf_state_1008_0;
				}
				goto IL_00b9;
			__obf_state_1008_0:
				((ZoneMyidolSendLetterReq)(this)).Num = (((ZoneMyidolSendLetterReq)(other)).Num);
				goto IL_00b9;
			__obf_state_1008_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006e:
				goto __obf_state_1008_2;
			IL_00b9:
				goto __obf_state_1008_1;
			IL_005e:
				goto __obf_state_1008_4;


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
					case 6:
						num = ((num2 != (uint)16) ? 3 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneMyidolSendLetterReq)(this)).TagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneMyidolSendLetterReq)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 5 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((ZoneMyidolSendLetterReq)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 7 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}

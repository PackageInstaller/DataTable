namespace Vcm.Protocol
{
	public sealed class OssReason : IMessage<OssReason>, IMessage, IEquatable<OssReason>, IDeepCloneable<OssReason>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<OssReason> _parser = new MessageParser<OssReason>(() => new OssReason());

		private UnknownFieldSet _unknownFields;

		public const int ReasonFieldNumber = 1;

		private int reason_;

		public const int SubReason1FieldNumber = 2;

		private int subReason1_;

		public const int SubReason2FieldNumber = 3;

		private int subReason2_;

		public const int SubReason3FieldNumber = 4;

		private int subReason3_;

		public const int SubReason4FieldNumber = 5;

		private int subReason4_;

		public const int SubReason5FieldNumber = 6;

		private int subReason5_;

		[DebuggerNonUserCode]
		public static MessageParser<OssReason> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => OssReason.Descriptor;

		[DebuggerNonUserCode]
		public int Reason
		{
			get
			{
				return reason_;
			}
			set
			{
				reason_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason1
		{
			get
			{
				return subReason1_;
			}
			set
			{
				subReason1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason2
		{
			get
			{
				return subReason2_;
			}
			set
			{
				subReason2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason3
		{
			get
			{
				return subReason3_;
			}
			set
			{
				subReason3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason4
		{
			get
			{
				return subReason4_;
			}
			set
			{
				subReason4_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubReason5
		{
			get
			{
				return subReason5_;
			}
			set
			{
				subReason5_ = value;
			}
		}

		[DebuggerNonUserCode]
		public OssReason()
		{
		}

		[DebuggerNonUserCode]
		public OssReason(OssReason other)
			: this()
		{
			reason_ = other.reason_;
			subReason1_ = other.subReason1_;
			subReason2_ = other.subReason2_;
			subReason3_ = other.subReason3_;
			subReason4_ = other.subReason4_;
			subReason5_ = other.subReason5_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public OssReason Clone()
		{
			return new OssReason(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((OssReason)(this)).Equals((OssReason)(other as OssReason));
		}

		[DebuggerNonUserCode]
		public bool Equals(OssReason other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((OssReason)(this)).SubReason1 != ((OssReason)(other)).SubReason1) ? 8 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					num = ((((OssReason)(this)).SubReason3 != ((OssReason)(other)).SubReason3) ? 12 : 6);
					break;
				case 15:
					num = ((((OssReason)(this)).SubReason5 == ((OssReason)(other)).SubReason5) ? 14 : 3);
					break;
				case 9:
					num = ((((OssReason)(this)).Reason == ((OssReason)(other)).Reason) ? 10 : 11);
					break;
				case 2:
					num = ((((OssReason)(this)).SubReason2 == ((OssReason)(other)).SubReason2) ? 1 : 13);
					break;
				case 11:
					return (byte)(0) != 0;
				case 6:
					num = ((((OssReason)(this)).SubReason4 == ((OssReason)(other)).SubReason4) ? 15 : 0);
					break;
				case 7:
					num = ((other != this) ? 9 : 4);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= ((OssReason)(this)).SubReason3.GetHashCode();
					goto IL_012e;
				case 12:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 13:
					num2 ^= ((OssReason)(this)).SubReason2.GetHashCode();
					goto IL_0051;
				case 2:
					if (((OssReason)(this)).SubReason3 != 0)
					{
						num = 11;
						continue;
					}
					goto IL_012e;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					if (((OssReason)(this)).SubReason2 != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0051;
				case 0:
					num2 = ExprUtility.Xor((num2), (((OssReason)(this)).Reason.GetHashCode()));
					goto IL_0213;
				case 9:
					if (((OssReason)(this)).SubReason4 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0208;
				case 1:
					num2 ^= ((OssReason)(this)).SubReason1.GetHashCode();
					goto IL_01fd;
				case 3:
					if (((OssReason)(this)).SubReason5 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007c;
				case 6:
					if (((OssReason)(this)).SubReason1 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01fd;
				case 4:
					num2 = ExprUtility.Xor((num2), (((OssReason)(this)).SubReason4.GetHashCode()));
					goto IL_0208;
				default:
					num2 = 1;
					if (((OssReason)(this)).Reason != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0213;
				case 7:
					{
						num2 ^= ((OssReason)(this)).SubReason5.GetHashCode();
						goto IL_007c;
					}
					IL_0051:
					num = 2;
					continue;
					IL_007c:
					num = 12;
					continue;
					IL_01fd:
					num = 8;
					continue;
					IL_0208:
					num = 3;
					continue;
					IL_0213:
					num = 6;
					continue;
					IL_012e:
					num = 9;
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
						goto __obf_state_54_default;
			__obf_state_54_9:
				if (((OssReason)(this)).SubReason1 != 0)
				{
					goto __obf_state_54_2;
				}
				goto IL_020e;
			__obf_state_54_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_54_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssReason)(this)).SubReason5));
				goto IL_0143;
			__obf_state_54_8:
				if (_unknownFields != null)
				{
					goto __obf_state_54_10;
				}
				return;
			__obf_state_54_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssReason)(this)).Reason));
				goto IL_014e;
			__obf_state_54_5:
				if (((OssReason)(this)).SubReason3 != 0)
				{
					goto __obf_state_54_11;
				}
				goto IL_00ff;
			__obf_state_54_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssReason)(this)).SubReason4));
				goto IL_0173;
			__obf_state_54_7:
				if (((OssReason)(this)).SubReason4 != 0)
				{
					goto __obf_state_54_4;
				}
				goto IL_0173;
			__obf_state_54_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssReason)(this)).SubReason2));
				goto IL_01df;
			__obf_state_54_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssReason)(this)).SubReason1));
				goto IL_020e;
			__obf_state_54_default:
				if (((OssReason)(this)).Reason != 0)
				{
					goto __obf_state_54_6;
				}
				goto IL_014e;
			__obf_state_54_12:
				if (((OssReason)(this)).SubReason5 != 0)
				{
					goto __obf_state_54_13;
				}
				goto IL_0143;
			__obf_state_54_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((OssReason)(this)).SubReason3));
				goto IL_00ff;
			__obf_state_54_1:
				{
					if (((OssReason)(this)).SubReason2 != 0)
					{
						goto __obf_state_54_0;
					}
					goto IL_01df;
				}
			IL_020e:
				goto __obf_state_54_1;
			IL_0143:
				goto __obf_state_54_8;
			IL_01df:
				goto __obf_state_54_5;
			IL_0173:
				goto __obf_state_54_12;
			IL_00ff:
				goto __obf_state_54_7;
			IL_014e:
				goto __obf_state_54_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					if (((OssReason)(this)).SubReason5 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b4;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((OssReason)(this)).SubReason5));
					goto IL_00b4;
				case 0:
					if (((OssReason)(this)).SubReason1 != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ca;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((OssReason)(this)).SubReason2))));
					goto IL_01d2;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((OssReason)(this)).SubReason3))));
					goto IL_0049;
				case 9:
					if (((OssReason)(this)).SubReason4 != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0284;
				case 8:
					if (((OssReason)(this)).SubReason3 != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0049;
				case 5:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((OssReason)(this)).Reason));
					goto IL_007b;
				case 3:
					if (((OssReason)(this)).SubReason2 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01d2;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((OssReason)(this)).SubReason1));
					goto IL_00ca;
				default:
					num2 = 0;
					if (((OssReason)(this)).Reason != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007b;
				case 13:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((OssReason)(this)).SubReason4))));
						goto IL_0284;
					}
					IL_00b4:
					num = 5;
					continue;
					IL_00ca:
					num = 3;
					continue;
					IL_007b:
					num = 0;
					continue;
					IL_0284:
					num = 10;
					continue;
					IL_0049:
					num = 9;
					continue;
					IL_01d2:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(OssReason other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_55_default;
			__obf_state_55_6:
				if (((OssReason)(other)).SubReason5 != 0)
				{
					goto __obf_state_55_12;
				}
				goto IL_009b;
			__obf_state_55_1:
				if (((OssReason)(other)).SubReason1 != 0)
				{
					goto __obf_state_55_4;
				}
				goto IL_01bc;
			__obf_state_55_8:
				if (((OssReason)(other)).SubReason2 != 0)
				{
					goto __obf_state_55_9;
				}
				goto IL_0057;
			__obf_state_55_default:
				if (((OssReason)(other)).Reason != 0)
				{
					goto __obf_state_55_3;
				}
				goto IL_00a6;
			__obf_state_55_10:
				if (((OssReason)(other)).SubReason3 != 0)
				{
					goto __obf_state_55_11;
				}
				goto IL_014b;
			__obf_state_55_5:
				((OssReason)(this)).SubReason4 = (((OssReason)(other)).SubReason4);
				goto IL_0047;
			__obf_state_55_7:
				if (((OssReason)(other)).SubReason4 != 0)
				{
					goto __obf_state_55_5;
				}
				goto IL_0047;
			__obf_state_55_9:
				((OssReason)(this)).SubReason2 = (((OssReason)(other)).SubReason2);
				goto IL_0057;
			__obf_state_55_3:
				((OssReason)(this)).Reason = (((OssReason)(other)).Reason);
				goto IL_00a6;
			__obf_state_55_11:
				((OssReason)(this)).SubReason3 = (((OssReason)(other)).SubReason3);
				goto IL_014b;
			__obf_state_55_12:
				((OssReason)(this)).SubReason5 = (((OssReason)(other)).SubReason5);
				goto IL_009b;
			__obf_state_55_4:
				((OssReason)(this)).SubReason1 = (((OssReason)(other)).SubReason1);
				goto IL_01bc;
			__obf_state_55_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_55_6;
			IL_009b:
				goto __obf_state_55_0;
			IL_014b:
				goto __obf_state_55_7;
			IL_01bc:
				goto __obf_state_55_8;
			IL_00a6:
				goto __obf_state_55_1;
			IL_0057:
				goto __obf_state_55_10;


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
						((OssReason)(this)).SubReason3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((OssReason)(this)).SubReason2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)(24))
						{
							goto IL_01d9;
						}
						num = 11;
						continue;
					case 6:
						num = ((num2 != (uint)8) ? 8 : 12);
						continue;
					case 9:
						((OssReason)(this)).SubReason4 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)16) ? 14 : 5);
						continue;
					case 12:
						((OssReason)(this)).Reason = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((OssReason)(this)).SubReason5 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						((OssReason)(this)).SubReason1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 13);
						continue;
					case 13:
						num = ((num2 == (uint)32) ? 2 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 9 : 3);
						continue;
					case 3:
						{
							if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
							{
								num = 7;
								continue;
							}
							goto IL_01d9;
						}
						IL_01d9:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Banner
{
	public sealed class CBannerCONST : IMessage<CBannerCONST>, IMessage, IEquatable<CBannerCONST>, IDeepCloneable<CBannerCONST>, IBufferMessage
	{
		private static readonly MessageParser<CBannerCONST> _parser = new MessageParser<CBannerCONST>(() => new CBannerCONST());

		private UnknownFieldSet _unknownFields;

		public const int MaxShowCountFieldNumber = 1;

		private int maxShowCount_;

		[DebuggerNonUserCode]
		public static MessageParser<CBannerCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBannerReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Banner.CBannerCONST.Descriptor;

		[DebuggerNonUserCode]
		public int MaxShowCount
		{
			get
			{
				return maxShowCount_;
			}
			set
			{
				maxShowCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBannerCONST()
		{
		}

		[DebuggerNonUserCode]
		public CBannerCONST(CBannerCONST other)
			: this()
		{
			maxShowCount_ = other.maxShowCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBannerCONST Clone()
		{
			return new CBannerCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Banner.CBannerCONST)(this)).Equals((Cfg.Banner.CBannerCONST)(other as CBannerCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBannerCONST other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Banner.CBannerCONST)(this)).MaxShowCount == ((Cfg.Banner.CBannerCONST)(other)).MaxShowCount) ? 5 : 4);
					break;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Banner.CBannerCONST)(this)).MaxShowCount.GetHashCode()));
					goto IL_0026;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Banner.CBannerCONST)(this)).MaxShowCount != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0026;
					}
					IL_0026:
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
						goto __obf_state_1421_default;
			__obf_state_1421_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1421_2;
				}
				return;
			__obf_state_1421_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1421_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Banner.CBannerCONST)(this)).MaxShowCount));
				goto IL_001e;
			__obf_state_1421_default:
				{
					if (((Cfg.Banner.CBannerCONST)(this)).MaxShowCount != 0)
					{
						goto __obf_state_1421_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1421_3;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Banner.CBannerCONST)(this)).MaxShowCount))));
					goto IL_0076;
				default:
					num2 = 0;
					if (((Cfg.Banner.CBannerCONST)(this)).MaxShowCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0076:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBannerCONST other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1422_default;
			__obf_state_1422_default:
				if (((Cfg.Banner.CBannerCONST)(other)).MaxShowCount != 0)
				{
					goto __obf_state_1422_1;
				}
				goto IL_0054;
			__obf_state_1422_1:
				((Cfg.Banner.CBannerCONST)(this)).MaxShowCount = (((Cfg.Banner.CBannerCONST)(other)).MaxShowCount);
				goto IL_0054;
			__obf_state_1422_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_1422_0;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 0:
						((Cfg.Banner.CBannerCONST)(this)).MaxShowCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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

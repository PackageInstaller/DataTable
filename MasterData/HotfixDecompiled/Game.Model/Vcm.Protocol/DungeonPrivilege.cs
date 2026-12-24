namespace Vcm.Protocol
{
	public sealed class DungeonPrivilege : IMessage<DungeonPrivilege>, IMessage, IEquatable<DungeonPrivilege>, IDeepCloneable<DungeonPrivilege>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DungeonPrivilege> _parser = new MessageParser<DungeonPrivilege>(() => new DungeonPrivilege());

		private UnknownFieldSet _unknownFields;

		public const int QqVipNormalPlotExpRateFieldNumber = 1;

		private int qqVipNormalPlotExpRate_;

		public const int QqVipSuperPlotExpRateFieldNumber = 2;

		private int qqVipSuperPlotExpRate_;

		public const int WxGamePlotExpRateFieldNumber = 3;

		private int wxGamePlotExpRate_;

		public const int QqGamePlotExpRateFieldNumber = 4;

		private int qqGamePlotExpRate_;

		[DebuggerNonUserCode]
		public static MessageParser<DungeonPrivilege> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DungeonPrivilege.Descriptor;

		[DebuggerNonUserCode]
		public int QqVipNormalPlotExpRate
		{
			get
			{
				return qqVipNormalPlotExpRate_;
			}
			set
			{
				qqVipNormalPlotExpRate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int QqVipSuperPlotExpRate
		{
			get
			{
				return qqVipSuperPlotExpRate_;
			}
			set
			{
				qqVipSuperPlotExpRate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WxGamePlotExpRate
		{
			get
			{
				return wxGamePlotExpRate_;
			}
			set
			{
				wxGamePlotExpRate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int QqGamePlotExpRate
		{
			get
			{
				return qqGamePlotExpRate_;
			}
			set
			{
				qqGamePlotExpRate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DungeonPrivilege()
		{
		}

		[DebuggerNonUserCode]
		public DungeonPrivilege(DungeonPrivilege other)
			: this()
		{
			qqVipNormalPlotExpRate_ = other.qqVipNormalPlotExpRate_;
			qqVipSuperPlotExpRate_ = other.qqVipSuperPlotExpRate_;
			wxGamePlotExpRate_ = other.wxGamePlotExpRate_;
			qqGamePlotExpRate_ = other.qqGamePlotExpRate_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DungeonPrivilege Clone()
		{
			return new DungeonPrivilege(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DungeonPrivilege)(this)).Equals((DungeonPrivilege)(other as DungeonPrivilege));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonPrivilege other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((DungeonPrivilege)(this)).QqGamePlotExpRate != ((DungeonPrivilege)(other)).QqGamePlotExpRate) ? 10 : 4);
					break;
				case 11:
					num = ((((DungeonPrivilege)(this)).QqVipSuperPlotExpRate == ((DungeonPrivilege)(other)).QqVipSuperPlotExpRate) ? 5 : 2);
					break;
				case 5:
					num = ((((DungeonPrivilege)(this)).WxGamePlotExpRate != ((DungeonPrivilege)(other)).WxGamePlotExpRate) ? 8 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((other != this) ? 9 : 1);
					break;
				case 10:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((DungeonPrivilege)(this)).QqVipNormalPlotExpRate == ((DungeonPrivilege)(other)).QqVipNormalPlotExpRate) ? 11 : 7);
					break;
				case 8:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((DungeonPrivilege)(this)).QqGamePlotExpRate != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0174;
				default:
					num2 = 1;
					if (((DungeonPrivilege)(this)).QqVipNormalPlotExpRate != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0067;
				case 4:
					num2 ^= ((DungeonPrivilege)(this)).QqVipNormalPlotExpRate.GetHashCode();
					goto IL_0067;
				case 1:
					if (((DungeonPrivilege)(this)).WxGamePlotExpRate != 0)
					{
						num = 9;
						continue;
					}
					goto IL_008c;
				case 7:
					num2 ^= ((DungeonPrivilege)(this)).QqGamePlotExpRate.GetHashCode();
					goto IL_0174;
				case 9:
					num2 ^= ((DungeonPrivilege)(this)).WxGamePlotExpRate.GetHashCode();
					goto IL_008c;
				case 0:
					num2 = ExprUtility.Xor((num2), (((DungeonPrivilege)(this)).QqVipSuperPlotExpRate.GetHashCode()));
					goto IL_00b5;
				case 6:
					{
						if (((DungeonPrivilege)(this)).QqVipSuperPlotExpRate != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00b5;
					}
					IL_00b5:
					num = 1;
					continue;
					IL_0174:
					num = 5;
					continue;
					IL_008c:
					num = 3;
					continue;
					IL_0067:
					num = 6;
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
						goto __obf_state_122_default;
			__obf_state_122_5:
				if (_unknownFields != null)
				{
					goto __obf_state_122_2;
				}
				return;
			__obf_state_122_4:
				if (((DungeonPrivilege)(this)).QqVipSuperPlotExpRate != 0)
				{
					goto __obf_state_122_9;
				}
				goto IL_015d;
			__obf_state_122_default:
				if (((DungeonPrivilege)(this)).QqVipNormalPlotExpRate != 0)
				{
					goto __obf_state_122_1;
				}
				goto IL_0056;
			__obf_state_122_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonPrivilege)(this)).QqGamePlotExpRate));
				goto IL_0070;
			__obf_state_122_3:
				if (((DungeonPrivilege)(this)).QqGamePlotExpRate != 0)
				{
					goto __obf_state_122_7;
				}
				goto IL_0070;
			__obf_state_122_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonPrivilege)(this)).WxGamePlotExpRate));
				goto IL_013f;
			__obf_state_122_8:
				if (((DungeonPrivilege)(this)).WxGamePlotExpRate != 0)
				{
					goto __obf_state_122_6;
				}
				goto IL_013f;
			__obf_state_122_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonPrivilege)(this)).QqVipNormalPlotExpRate));
				goto IL_0056;
			__obf_state_122_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_122_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonPrivilege)(this)).QqVipSuperPlotExpRate));
					goto IL_015d;
				}
			IL_013f:
				goto __obf_state_122_3;
			IL_0070:
				goto __obf_state_122_5;
			IL_015d:
				goto __obf_state_122_8;
			IL_0056:
				goto __obf_state_122_4;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DungeonPrivilege)(this)).QqVipNormalPlotExpRate));
					goto IL_0036;
				default:
					num2 = 0;
					if (((DungeonPrivilege)(this)).QqVipNormalPlotExpRate != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0036;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (((DungeonPrivilege)(this)).QqGamePlotExpRate != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01a6;
				case 4:
					if (((DungeonPrivilege)(this)).WxGamePlotExpRate != 0)
					{
						num = 9;
						continue;
					}
					goto IL_007c;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((DungeonPrivilege)(this)).QqVipSuperPlotExpRate))));
					goto IL_0074;
				case 5:
					if (((DungeonPrivilege)(this)).QqVipSuperPlotExpRate != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0074;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DungeonPrivilege)(this)).QqGamePlotExpRate));
					goto IL_01a6;
				case 9:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((DungeonPrivilege)(this)).WxGamePlotExpRate));
						goto IL_007c;
					}
					IL_0074:
					num = 4;
					continue;
					IL_007c:
					num = 8;
					continue;
					IL_0036:
					num = 5;
					continue;
					IL_01a6:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonPrivilege other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_123_default;
			__obf_state_123_8:
				((DungeonPrivilege)(this)).QqVipSuperPlotExpRate = (((DungeonPrivilege)(other)).QqVipSuperPlotExpRate);
				goto IL_013d;
			__obf_state_123_3:
				if (((DungeonPrivilege)(other)).QqGamePlotExpRate != 0)
				{
					goto __obf_state_123_0;
				}
				goto IL_003a;
			__obf_state_123_2:
				if (((DungeonPrivilege)(other)).WxGamePlotExpRate != 0)
				{
					goto __obf_state_123_5;
				}
				goto IL_006f;
			__obf_state_123_0:
				((DungeonPrivilege)(this)).QqGamePlotExpRate = (((DungeonPrivilege)(other)).QqGamePlotExpRate);
				goto IL_003a;
			__obf_state_123_default:
				if (((DungeonPrivilege)(other)).QqVipNormalPlotExpRate != 0)
				{
					goto __obf_state_123_7;
				}
				goto IL_0092;
			__obf_state_123_4:
				if (((DungeonPrivilege)(other)).QqVipSuperPlotExpRate != 0)
				{
					goto __obf_state_123_8;
				}
				goto IL_013d;
			__obf_state_123_7:
				((DungeonPrivilege)(this)).QqVipNormalPlotExpRate = (((DungeonPrivilege)(other)).QqVipNormalPlotExpRate);
				goto IL_0092;
			__obf_state_123_5:
				((DungeonPrivilege)(this)).WxGamePlotExpRate = (((DungeonPrivilege)(other)).WxGamePlotExpRate);
				goto IL_006f;
			__obf_state_123_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013d:
				goto __obf_state_123_2;
			IL_003a:
				goto __obf_state_123_1;
			IL_0092:
				goto __obf_state_123_4;
			IL_006f:
				goto __obf_state_123_3;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_0194;
						}
						num = 3;
						continue;
					case 7:
						((DungeonPrivilege)(this)).QqGamePlotExpRate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 6 : 0);
						continue;
					case 1:
						if (num2 != (uint)32)
						{
							goto IL_0194;
						}
						num = 7;
						continue;
					case 3:
						((DungeonPrivilege)(this)).QqVipSuperPlotExpRate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((DungeonPrivilege)(this)).QqVipNormalPlotExpRate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 1 : 2);
						continue;
					case 6:
						num = ((num2 != (uint)8) ? 10 : 9);
						continue;
					case 2:
						{
							((DungeonPrivilege)(this)).WxGamePlotExpRate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0194:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

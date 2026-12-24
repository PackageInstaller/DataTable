namespace Cfg.Actbless
{
	public sealed class CActBlessConst : IMessage<CActBlessConst>, IMessage, IEquatable<CActBlessConst>, IDeepCloneable<CActBlessConst>, IBufferMessage
	{
		private static readonly MessageParser<CActBlessConst> _parser = new MessageParser<CActBlessConst>(() => new CActBlessConst());

		private UnknownFieldSet _unknownFields;

		public const int BlessCenterShowNumFieldNumber = 1;

		private int blessCenterShowNum_;

		public const int BlessCenterServerCacheNumFieldNumber = 2;

		private int blessCenterServerCacheNum_;

		public const int FeaturedBlessRandomNumFieldNumber = 3;

		private int featuredBlessRandomNum_;

		public const int MaxBlessTextLengthFieldNumber = 4;

		private int maxBlessTextLength_;

		public const int MaxBlessTextNumFieldNumber = 5;

		private int maxBlessTextNum_;

		public const int MaxPersonSendNumFieldNumber = 6;

		private int maxPersonSendNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CActBlessConst> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CActBlessConst.Descriptor;

		[DebuggerNonUserCode]
		public int BlessCenterShowNum
		{
			get
			{
				return blessCenterShowNum_;
			}
			set
			{
				blessCenterShowNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BlessCenterServerCacheNum
		{
			get
			{
				return blessCenterServerCacheNum_;
			}
			set
			{
				blessCenterServerCacheNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FeaturedBlessRandomNum
		{
			get
			{
				return featuredBlessRandomNum_;
			}
			set
			{
				featuredBlessRandomNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxBlessTextLength
		{
			get
			{
				return maxBlessTextLength_;
			}
			set
			{
				maxBlessTextLength_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxBlessTextNum
		{
			get
			{
				return maxBlessTextNum_;
			}
			set
			{
				maxBlessTextNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPersonSendNum
		{
			get
			{
				return maxPersonSendNum_;
			}
			set
			{
				maxPersonSendNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CActBlessConst()
		{
		}

		[DebuggerNonUserCode]
		public CActBlessConst(CActBlessConst other)
			: this()
		{
			blessCenterShowNum_ = other.blessCenterShowNum_;
			blessCenterServerCacheNum_ = other.blessCenterServerCacheNum_;
			featuredBlessRandomNum_ = other.featuredBlessRandomNum_;
			maxBlessTextLength_ = other.maxBlessTextLength_;
			maxBlessTextNum_ = other.maxBlessTextNum_;
			maxPersonSendNum_ = other.maxPersonSendNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CActBlessConst Clone()
		{
			return new CActBlessConst(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CActBlessConst)(this)).Equals((CActBlessConst)(other as CActBlessConst));
		}

		[DebuggerNonUserCode]
		public bool Equals(CActBlessConst other)
		{
			int num = ((other == null) ? 10 : 4);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((CActBlessConst)(this)).BlessCenterServerCacheNum == ((CActBlessConst)(other)).BlessCenterServerCacheNum) ? 13 : 14);
					break;
				case 6:
					num = ((((CActBlessConst)(this)).BlessCenterShowNum != ((CActBlessConst)(other)).BlessCenterShowNum) ? 9 : 11);
					break;
				case 1:
					num = ((((CActBlessConst)(this)).MaxPersonSendNum != ((CActBlessConst)(other)).MaxPersonSendNum) ? 3 : 7);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 14:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((CActBlessConst)(this)).MaxBlessTextNum != ((CActBlessConst)(other)).MaxBlessTextNum) ? 15 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((CActBlessConst)(this)).FeaturedBlessRandomNum != ((CActBlessConst)(other)).FeaturedBlessRandomNum) ? 2 : 8);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 0 : 6);
					break;
				case 8:
					num = ((((CActBlessConst)(this)).MaxBlessTextLength == ((CActBlessConst)(other)).MaxBlessTextLength) ? 5 : 12);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((CActBlessConst)(this)).MaxBlessTextNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011d;
				case 2:
					num2 ^= ((CActBlessConst)(this)).BlessCenterServerCacheNum.GetHashCode();
					goto IL_00a2;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CActBlessConst)(this)).BlessCenterShowNum.GetHashCode()));
					goto IL_01e9;
				case 1:
					if (((CActBlessConst)(this)).BlessCenterServerCacheNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a2;
				case 12:
					num2 ^= ((CActBlessConst)(this)).MaxPersonSendNum.GetHashCode();
					goto IL_01de;
				case 7:
					if (((CActBlessConst)(this)).MaxBlessTextLength != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0128;
				default:
					num2 = 1;
					if (((CActBlessConst)(this)).BlessCenterShowNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01e9;
				case 0:
					num2 ^= ((CActBlessConst)(this)).MaxBlessTextNum.GetHashCode();
					goto IL_011d;
				case 6:
					num2 ^= ((CActBlessConst)(this)).FeaturedBlessRandomNum.GetHashCode();
					goto IL_0112;
				case 10:
					num2 = ExprUtility.Xor((num2), (((CActBlessConst)(this)).MaxBlessTextLength.GetHashCode()));
					goto IL_0128;
				case 11:
					if (((CActBlessConst)(this)).MaxPersonSendNum != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01de;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						if (((CActBlessConst)(this)).FeaturedBlessRandomNum != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0112;
					}
					IL_01e9:
					num = 1;
					continue;
					IL_0112:
					num = 7;
					continue;
					IL_00a2:
					num = 4;
					continue;
					IL_0128:
					num = 8;
					continue;
					IL_01de:
					num = 9;
					continue;
					IL_011d:
					num = 11;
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
						goto __obf_state_1447_default;
			__obf_state_1447_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessConst)(this)).FeaturedBlessRandomNum));
				goto IL_022e;
			__obf_state_1447_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessConst)(this)).MaxPersonSendNum));
				goto IL_0083;
			__obf_state_1447_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessConst)(this)).MaxBlessTextNum));
				goto IL_0239;
			__obf_state_1447_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessConst)(this)).BlessCenterServerCacheNum));
				goto IL_01c5;
			__obf_state_1447_11:
				if (((CActBlessConst)(this)).MaxPersonSendNum != 0)
				{
					goto __obf_state_1447_4;
				}
				goto IL_0083;
			__obf_state_1447_default:
				if (((CActBlessConst)(this)).BlessCenterShowNum != 0)
				{
					goto __obf_state_1447_3;
				}
				goto IL_0138;
			__obf_state_1447_1:
				if (((CActBlessConst)(this)).FeaturedBlessRandomNum != 0)
				{
					goto __obf_state_1447_10;
				}
				goto IL_022e;
			__obf_state_1447_9:
				if (_unknownFields != null)
				{
					goto __obf_state_1447_7;
				}
				return;
			__obf_state_1447_5:
				if (((CActBlessConst)(this)).MaxBlessTextNum != 0)
				{
					goto __obf_state_1447_12;
				}
				goto IL_0239;
			__obf_state_1447_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1447_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessConst)(this)).BlessCenterShowNum));
				goto IL_0138;
			__obf_state_1447_13:
				if (((CActBlessConst)(this)).MaxBlessTextLength != 0)
				{
					goto __obf_state_1447_0;
				}
				goto IL_0199;
			__obf_state_1447_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessConst)(this)).MaxBlessTextLength));
				goto IL_0199;
			__obf_state_1447_8:
				{
					if (((CActBlessConst)(this)).BlessCenterServerCacheNum != 0)
					{
						goto __obf_state_1447_2;
					}
					goto IL_01c5;
				}
			IL_01c5:
				goto __obf_state_1447_1;
			IL_0199:
				goto __obf_state_1447_5;
			IL_0239:
				goto __obf_state_1447_11;
			IL_0083:
				goto __obf_state_1447_9;
			IL_0138:
				goto __obf_state_1447_8;
			IL_022e:
				goto __obf_state_1447_13;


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
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CActBlessConst)(this)).MaxBlessTextLength))));
					goto IL_01b7;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CActBlessConst)(this)).BlessCenterShowNum != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00cc;
				case 11:
					if (((CActBlessConst)(this)).MaxBlessTextLength != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01b7;
				case 8:
					if (((CActBlessConst)(this)).FeaturedBlessRandomNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0236;
				case 1:
					if (((CActBlessConst)(this)).MaxBlessTextNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0241;
				case 13:
					if (((CActBlessConst)(this)).BlessCenterServerCacheNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01a1;
				case 12:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CActBlessConst)(this)).BlessCenterShowNum))));
					goto IL_00cc;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CActBlessConst)(this)).BlessCenterServerCacheNum))));
					goto IL_01a1;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActBlessConst)(this)).MaxPersonSendNum));
					goto IL_018b;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CActBlessConst)(this)).FeaturedBlessRandomNum))));
					goto IL_0236;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CActBlessConst)(this)).MaxBlessTextNum))));
					goto IL_0241;
				case 4:
					if (((CActBlessConst)(this)).MaxPersonSendNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_018b;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_018b:
					num = 6;
					continue;
					IL_01b7:
					num = 1;
					continue;
					IL_01a1:
					num = 8;
					continue;
					IL_00cc:
					num = 13;
					continue;
					IL_0241:
					num = 4;
					continue;
					IL_0236:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CActBlessConst other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1448_default;
			__obf_state_1448_10:
				if (((CActBlessConst)(other)).MaxBlessTextNum != 0)
				{
					goto __obf_state_1448_2;
				}
				goto IL_00ba;
			__obf_state_1448_9:
				((CActBlessConst)(this)).MaxPersonSendNum = (((CActBlessConst)(other)).MaxPersonSendNum);
				goto IL_0084;
			__obf_state_1448_0:
				((CActBlessConst)(this)).MaxBlessTextLength = (((CActBlessConst)(other)).MaxBlessTextLength);
				goto IL_014e;
			__obf_state_1448_7:
				((CActBlessConst)(this)).BlessCenterServerCacheNum = (((CActBlessConst)(other)).BlessCenterServerCacheNum);
				goto IL_0179;
			__obf_state_1448_3:
				((CActBlessConst)(this)).FeaturedBlessRandomNum = (((CActBlessConst)(other)).FeaturedBlessRandomNum);
				goto IL_012d;
			__obf_state_1448_6:
				if (((CActBlessConst)(other)).MaxBlessTextLength != 0)
				{
					goto __obf_state_1448_0;
				}
				goto IL_014e;
			__obf_state_1448_5:
				if (((CActBlessConst)(other)).BlessCenterServerCacheNum != 0)
				{
					goto __obf_state_1448_7;
				}
				goto IL_0179;
			__obf_state_1448_default:
				if (((CActBlessConst)(other)).BlessCenterShowNum != 0)
				{
					goto __obf_state_1448_1;
				}
				goto IL_004a;
			__obf_state_1448_1:
				((CActBlessConst)(this)).BlessCenterShowNum = (((CActBlessConst)(other)).BlessCenterShowNum);
				goto IL_004a;
			__obf_state_1448_4:
				if (((CActBlessConst)(other)).FeaturedBlessRandomNum != 0)
				{
					goto __obf_state_1448_3;
				}
				goto IL_012d;
			__obf_state_1448_8:
				if (((CActBlessConst)(other)).MaxPersonSendNum != 0)
				{
					goto __obf_state_1448_9;
				}
				goto IL_0084;
			__obf_state_1448_2:
				((CActBlessConst)(this)).MaxBlessTextNum = (((CActBlessConst)(other)).MaxBlessTextNum);
				goto IL_00ba;
			__obf_state_1448_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014e:
				goto __obf_state_1448_10;
			IL_0084:
				goto __obf_state_1448_11;
			IL_004a:
				goto __obf_state_1448_5;
			IL_00ba:
				goto __obf_state_1448_8;
			IL_012d:
				goto __obf_state_1448_6;
			IL_0179:
				goto __obf_state_1448_4;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((CActBlessConst)(this)).BlessCenterShowNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 11 : 8);
						continue;
					case 8:
						num = ((num2 == (uint)32) ? 9 : 12);
						continue;
					case 14:
						((CActBlessConst)(this)).MaxPersonSendNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 1:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_01be;
						}
						num = 7;
						continue;
					case 9:
						((CActBlessConst)(this)).MaxBlessTextLength = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 == (uint)(40)) ? 2 : 6);
						continue;
					case 4:
						((CActBlessConst)(this)).BlessCenterServerCacheNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 6:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 14;
							continue;
						}
						goto IL_01be;
					case 7:
						((CActBlessConst)(this)).FeaturedBlessRandomNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						{
							((CActBlessConst)(this)).MaxBlessTextNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01be:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

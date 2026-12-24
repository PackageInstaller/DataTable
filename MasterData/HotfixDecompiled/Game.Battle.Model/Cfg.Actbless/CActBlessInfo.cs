namespace Cfg.Actbless
{
	public sealed class CActBlessInfo : IMessage<CActBlessInfo>, IMessage, IEquatable<CActBlessInfo>, IDeepCloneable<CActBlessInfo>, IBufferMessage
	{
		private static readonly MessageParser<CActBlessInfo> _parser = new MessageParser<CActBlessInfo>(() => new CActBlessInfo());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		public const int ItemIDFieldNumber = 2;

		private int itemID_;

		public const int CostSendBlessNumFieldNumber = 3;

		private int costSendBlessNum_;

		public const int CostLikeBlessNumFieldNumber = 4;

		private int costLikeBlessNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CActBlessInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CActBlessInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CostSendBlessNum
		{
			get
			{
				return costSendBlessNum_;
			}
			set
			{
				costSendBlessNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CostLikeBlessNum
		{
			get
			{
				return costLikeBlessNum_;
			}
			set
			{
				costLikeBlessNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CActBlessInfo()
		{
		}

		[DebuggerNonUserCode]
		public CActBlessInfo(CActBlessInfo other)
			: this()
		{
			actID_ = other.actID_;
			itemID_ = other.itemID_;
			costSendBlessNum_ = other.costSendBlessNum_;
			costLikeBlessNum_ = other.costLikeBlessNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CActBlessInfo Clone()
		{
			return new CActBlessInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CActBlessInfo)(this)).Equals((CActBlessInfo)(other as CActBlessInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CActBlessInfo other)
		{
			int num = ((other == null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((CActBlessInfo)(this)).CostSendBlessNum != ((CActBlessInfo)(other)).CostSendBlessNum) ? 4 : 11);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((((CActBlessInfo)(this)).CostLikeBlessNum != ((CActBlessInfo)(other)).CostLikeBlessNum) ? 6 : 10);
					break;
				case 2:
					num = ((((CActBlessInfo)(this)).ItemID != ((CActBlessInfo)(other)).ItemID) ? 3 : 1);
					break;
				case 9:
					num = ((((CActBlessInfo)(this)).ActID != ((CActBlessInfo)(other)).ActID) ? 0 : 2);
					break;
				case 8:
					num = ((other != this) ? 9 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((CActBlessInfo)(this)).ActID.GetHashCode()));
					goto IL_00de;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 ^= ((CActBlessInfo)(this)).ItemID.GetHashCode();
					goto IL_00b2;
				case 6:
					if (((CActBlessInfo)(this)).CostLikeBlessNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c8;
				case 3:
					if (((CActBlessInfo)(this)).ItemID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b2;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CActBlessInfo)(this)).CostLikeBlessNum.GetHashCode()));
					goto IL_00c8;
				case 7:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CActBlessInfo)(this)).CostSendBlessNum.GetHashCode()));
					goto IL_00bd;
				case 1:
					if (((CActBlessInfo)(this)).CostSendBlessNum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bd;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((CActBlessInfo)(this)).ActID != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00de;
					}
					IL_00b2:
					num = 1;
					continue;
					IL_00bd:
					num = 6;
					continue;
					IL_00de:
					num = 3;
					continue;
					IL_00c8:
					num = 7;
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
						goto __obf_state_1449_default;
			__obf_state_1449_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessInfo)(this)).ActID));
				goto IL_014f;
			__obf_state_1449_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1449_9;
				}
				return;
			__obf_state_1449_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1449_default:
				if (((CActBlessInfo)(this)).ActID != 0)
				{
					goto __obf_state_1449_6;
				}
				goto IL_014f;
			__obf_state_1449_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessInfo)(this)).CostLikeBlessNum));
				goto IL_011f;
			__obf_state_1449_3:
				if (((CActBlessInfo)(this)).ItemID != 0)
				{
					goto __obf_state_1449_7;
				}
				goto IL_0061;
			__obf_state_1449_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessInfo)(this)).ItemID));
				goto IL_0061;
			__obf_state_1449_1:
				if (((CActBlessInfo)(this)).CostLikeBlessNum != 0)
				{
					goto __obf_state_1449_0;
				}
				goto IL_011f;
			__obf_state_1449_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActBlessInfo)(this)).CostSendBlessNum));
				goto IL_01a2;
			__obf_state_1449_2:
				{
					if (((CActBlessInfo)(this)).CostSendBlessNum != 0)
					{
						goto __obf_state_1449_8;
					}
					goto IL_01a2;
				}
			IL_01a2:
				goto __obf_state_1449_1;
			IL_014f:
				goto __obf_state_1449_3;
			IL_0061:
				goto __obf_state_1449_2;
			IL_011f:
				goto __obf_state_1449_4;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (((CActBlessInfo)(this)).CostLikeBlessNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0144;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((CActBlessInfo)(this)).ItemID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_012e;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CActBlessInfo)(this)).ActID));
					goto IL_01c4;
				default:
					num2 = 0;
					if (((CActBlessInfo)(this)).ActID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01c4;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CActBlessInfo)(this)).ItemID))));
					goto IL_012e;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActBlessInfo)(this)).CostSendBlessNum));
					goto IL_007c;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CActBlessInfo)(this)).CostLikeBlessNum))));
					goto IL_0144;
				case 0:
					{
						if (((CActBlessInfo)(this)).CostSendBlessNum != 0)
						{
							num = 9;
							continue;
						}
						goto IL_007c;
					}
					IL_0144:
					num = 1;
					continue;
					IL_007c:
					num = 4;
					continue;
					IL_01c4:
					num = 3;
					continue;
					IL_012e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CActBlessInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1450_default;
			__obf_state_1450_7:
				((CActBlessInfo)(this)).CostSendBlessNum = (((CActBlessInfo)(other)).CostSendBlessNum);
				goto IL_0111;
			__obf_state_1450_8:
				if (((CActBlessInfo)(other)).ItemID != 0)
				{
					goto __obf_state_1450_5;
				}
				goto IL_0127;
			__obf_state_1450_1:
				((CActBlessInfo)(this)).CostLikeBlessNum = (((CActBlessInfo)(other)).CostLikeBlessNum);
				goto IL_0055;
			__obf_state_1450_4:
				if (((CActBlessInfo)(other)).CostLikeBlessNum != 0)
				{
					goto __obf_state_1450_1;
				}
				goto IL_0055;
			__obf_state_1450_default:
				if (((CActBlessInfo)(other)).ActID != 0)
				{
					goto __obf_state_1450_2;
				}
				goto IL_00b7;
			__obf_state_1450_0:
				if (((CActBlessInfo)(other)).CostSendBlessNum != 0)
				{
					goto __obf_state_1450_7;
				}
				goto IL_0111;
			__obf_state_1450_5:
				((CActBlessInfo)(this)).ItemID = (((CActBlessInfo)(other)).ItemID);
				goto IL_0127;
			__obf_state_1450_2:
				((CActBlessInfo)(this)).ActID = (((CActBlessInfo)(other)).ActID);
				goto IL_00b7;
			__obf_state_1450_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0111:
				goto __obf_state_1450_4;
			IL_0127:
				goto __obf_state_1450_0;
			IL_00b7:
				goto __obf_state_1450_8;
			IL_0055:
				goto __obf_state_1450_6;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					default:
						num = ((num2 > (uint)16) ? 5 : 3);
						continue;
					case 1:
						((CActBlessInfo)(this)).CostLikeBlessNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)32)
						{
							goto IL_016b;
						}
						num = 1;
						continue;
					case 3:
						num = ((num2 == (uint)8) ? 0 : 7);
						continue;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 9);
						continue;
					case 7:
						if (num2 == (uint)16)
						{
							num = 4;
							continue;
						}
						goto IL_016b;
					case 9:
						((CActBlessInfo)(this)).CostSendBlessNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((CActBlessInfo)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							((CActBlessInfo)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_016b:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

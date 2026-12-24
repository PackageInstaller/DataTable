namespace Vcm.Protocol
{
	public sealed class ZoneCommissionUpgradeResult : IMessage<ZoneCommissionUpgradeResult>, IMessage, IEquatable<ZoneCommissionUpgradeResult>, IDeepCloneable<ZoneCommissionUpgradeResult>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCommissionUpgradeResult> _parser = new MessageParser<ZoneCommissionUpgradeResult>(() => new ZoneCommissionUpgradeResult());

		private UnknownFieldSet _unknownFields;

		public const int ChessCardIdFieldNumber = 1;

		private int chessCardId_;

		public const int NewLevelFieldNumber = 2;

		private int newLevel_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCommissionUpgradeResult> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[155];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCommissionUpgradeResult.Descriptor;

		[DebuggerNonUserCode]
		public int ChessCardId
		{
			get
			{
				return chessCardId_;
			}
			set
			{
				chessCardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewLevel
		{
			get
			{
				return newLevel_;
			}
			set
			{
				newLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCommissionUpgradeResult()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCommissionUpgradeResult(ZoneCommissionUpgradeResult other)
			: this()
		{
			chessCardId_ = other.chessCardId_;
			newLevel_ = other.newLevel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCommissionUpgradeResult Clone()
		{
			return new ZoneCommissionUpgradeResult(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCommissionUpgradeResult)(this)).Equals((ZoneCommissionUpgradeResult)(other as ZoneCommissionUpgradeResult));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCommissionUpgradeResult other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCommissionUpgradeResult)(this)).ChessCardId == ((ZoneCommissionUpgradeResult)(other)).ChessCardId) ? 2 : 1);
					break;
				case 2:
					num = ((((ZoneCommissionUpgradeResult)(this)).NewLevel != ((ZoneCommissionUpgradeResult)(other)).NewLevel) ? 3 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 0 : 6);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCommissionUpgradeResult)(this)).ChessCardId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0097;
				case 4:
					if (((ZoneCommissionUpgradeResult)(this)).NewLevel != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008c;
				case 0:
					num2 ^= ((ZoneCommissionUpgradeResult)(this)).ChessCardId.GetHashCode();
					goto IL_0097;
				case 2:
					num2 ^= ((ZoneCommissionUpgradeResult)(this)).NewLevel.GetHashCode();
					goto IL_008c;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_0097:
					num = 4;
					continue;
					IL_008c:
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
						goto __obf_state_840_default;
			__obf_state_840_default:
				if (((ZoneCommissionUpgradeResult)(this)).ChessCardId != 0)
				{
					goto __obf_state_840_2;
				}
				goto IL_0098;
			__obf_state_840_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_840_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCommissionUpgradeResult)(this)).NewLevel));
				goto IL_0048;
			__obf_state_840_1:
				if (_unknownFields != null)
				{
					goto __obf_state_840_4;
				}
				return;
			__obf_state_840_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCommissionUpgradeResult)(this)).ChessCardId));
				goto IL_0098;
			__obf_state_840_0:
				{
					if (((ZoneCommissionUpgradeResult)(this)).NewLevel != 0)
					{
						goto __obf_state_840_5;
					}
					goto IL_0048;
				}
			IL_0098:
				goto __obf_state_840_0;
			IL_0048:
				goto __obf_state_840_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCommissionUpgradeResult)(this)).NewLevel));
					goto IL_00bc;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCommissionUpgradeResult)(this)).ChessCardId))));
					goto IL_00ec;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((ZoneCommissionUpgradeResult)(this)).NewLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bc;
				default:
					{
						num2 = 0;
						if (((ZoneCommissionUpgradeResult)(this)).ChessCardId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00ec;
					}
					IL_00bc:
					num = 0;
					continue;
					IL_00ec:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCommissionUpgradeResult other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_841_default;
			__obf_state_841_0:
				if (((ZoneCommissionUpgradeResult)(other)).NewLevel != 0)
				{
					goto __obf_state_841_3;
				}
				goto IL_0078;
			__obf_state_841_default:
				if (((ZoneCommissionUpgradeResult)(other)).ChessCardId != 0)
				{
					goto __obf_state_841_4;
				}
				goto IL_0050;
			__obf_state_841_4:
				((ZoneCommissionUpgradeResult)(this)).ChessCardId = (((ZoneCommissionUpgradeResult)(other)).ChessCardId);
				goto IL_0050;
			__obf_state_841_3:
				((ZoneCommissionUpgradeResult)(this)).NewLevel = (((ZoneCommissionUpgradeResult)(other)).NewLevel);
				goto IL_0078;
			__obf_state_841_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0078:
				goto __obf_state_841_2;
			IL_0050:
				goto __obf_state_841_0;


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
						((ZoneCommissionUpgradeResult)(this)).ChessCardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					case 5:
						((ZoneCommissionUpgradeResult)(this)).NewLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 5);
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

namespace Vcm.Protocol
{
	public sealed class ZoneCultivateMercenaryItemInfo : IMessage<ZoneCultivateMercenaryItemInfo>, IMessage, IEquatable<ZoneCultivateMercenaryItemInfo>, IDeepCloneable<ZoneCultivateMercenaryItemInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateMercenaryItemInfo> _parser = new MessageParser<ZoneCultivateMercenaryItemInfo>(() => new ZoneCultivateMercenaryItemInfo());

		private UnknownFieldSet _unknownFields;

		public const int MercenaryFlagFieldNumber = 1;

		private int mercenaryFlag_;

		public const int EffectIdFieldNumber = 2;

		private int effectId_;

		public const int ChessIdFieldNumber = 3;

		private int chessId_;

		public const int MercenaryScriptIdFieldNumber = 4;

		private int mercenaryScriptId_;

		public const int MessageIdFieldNumber = 5;

		private int messageId_;

		public const int GoOutTextIdFieldNumber = 6;

		private int goOutTextId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateMercenaryItemInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[94];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateMercenaryItemInfo.Descriptor;

		[DebuggerNonUserCode]
		public int MercenaryFlag
		{
			get
			{
				return mercenaryFlag_;
			}
			set
			{
				mercenaryFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EffectId
		{
			get
			{
				return effectId_;
			}
			set
			{
				effectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessId
		{
			get
			{
				return chessId_;
			}
			set
			{
				chessId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MercenaryScriptId
		{
			get
			{
				return mercenaryScriptId_;
			}
			set
			{
				mercenaryScriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MessageId
		{
			get
			{
				return messageId_;
			}
			set
			{
				messageId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GoOutTextId
		{
			get
			{
				return goOutTextId_;
			}
			set
			{
				goOutTextId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryItemInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryItemInfo(ZoneCultivateMercenaryItemInfo other)
			: this()
		{
			mercenaryFlag_ = other.mercenaryFlag_;
			effectId_ = other.effectId_;
			chessId_ = other.chessId_;
			mercenaryScriptId_ = other.mercenaryScriptId_;
			messageId_ = other.messageId_;
			goOutTextId_ = other.goOutTextId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryItemInfo Clone()
		{
			return new ZoneCultivateMercenaryItemInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateMercenaryItemInfo)(this)).Equals((ZoneCultivateMercenaryItemInfo)(other as ZoneCultivateMercenaryItemInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateMercenaryItemInfo other)
		{
			int num = ((other == null) ? 13 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneCultivateMercenaryItemInfo)(this)).EffectId == ((ZoneCultivateMercenaryItemInfo)(other)).EffectId) ? 15 : 5);
					break;
				case 2:
					num = ((other == this) ? 11 : 9);
					break;
				case 10:
					num = ((((ZoneCultivateMercenaryItemInfo)(this)).MessageId != ((ZoneCultivateMercenaryItemInfo)(other)).MessageId) ? 7 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId != ((ZoneCultivateMercenaryItemInfo)(other)).MercenaryScriptId) ? 4 : 10);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZoneCultivateMercenaryItemInfo)(this)).ChessId == ((ZoneCultivateMercenaryItemInfo)(other)).ChessId) ? 12 : 8);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId == ((ZoneCultivateMercenaryItemInfo)(other)).GoOutTextId) ? 0 : 1);
					break;
				case 9:
					num = ((((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag != ((ZoneCultivateMercenaryItemInfo)(other)).MercenaryFlag) ? 6 : 14);
					break;
				case 0:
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
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId.GetHashCode()));
					goto IL_01c1;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag.GetHashCode()));
					goto IL_01d7;
				case 1:
					num2 ^= ((ZoneCultivateMercenaryItemInfo)(this)).ChessId.GetHashCode();
					goto IL_006d;
				case 3:
					num2 ^= ((ZoneCultivateMercenaryItemInfo)(this)).EffectId.GetHashCode();
					goto IL_0157;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01d7;
				case 6:
					if (((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c1;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId.GetHashCode()));
					goto IL_0099;
				case 11:
					if (((ZoneCultivateMercenaryItemInfo)(this)).ChessId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006d;
				case 5:
					if (((ZoneCultivateMercenaryItemInfo)(this)).EffectId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0157;
				case 13:
					if (((ZoneCultivateMercenaryItemInfo)(this)).MessageId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_016d;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0099;
				case 9:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateMercenaryItemInfo)(this)).MessageId.GetHashCode()));
						goto IL_016d;
					}
					IL_0157:
					num = 11;
					continue;
					IL_006d:
					num = 0;
					continue;
					IL_016d:
					num = 6;
					continue;
					IL_01d7:
					num = 5;
					continue;
					IL_0099:
					num = 13;
					continue;
					IL_01c1:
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
						goto __obf_state_748_default;
			__obf_state_748_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag));
				goto IL_01dc;
			__obf_state_748_11:
				if (((ZoneCultivateMercenaryItemInfo)(this)).ChessId != 0)
				{
					goto __obf_state_748_2;
				}
				goto IL_0143;
			__obf_state_748_4:
				if (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId != 0)
				{
					goto __obf_state_748_5;
				}
				goto IL_01ad;
			__obf_state_748_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId));
				goto IL_00ae;
			__obf_state_748_13:
				if (((ZoneCultivateMercenaryItemInfo)(this)).MessageId != 0)
				{
					goto __obf_state_748_1;
				}
				goto IL_0049;
			__obf_state_748_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateMercenaryItemInfo)(this)).MessageId));
				goto IL_0049;
			__obf_state_748_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_748_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateMercenaryItemInfo)(this)).EffectId));
				goto IL_0164;
			__obf_state_748_3:
				if (((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId != 0)
				{
					goto __obf_state_748_7;
				}
				goto IL_00ae;
			__obf_state_748_default:
				if (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag != 0)
				{
					goto __obf_state_748_12;
				}
				goto IL_01dc;
			__obf_state_748_9:
				if (_unknownFields != null)
				{
					goto __obf_state_748_0;
				}
				return;
			__obf_state_748_8:
				if (((ZoneCultivateMercenaryItemInfo)(this)).EffectId != 0)
				{
					goto __obf_state_748_10;
				}
				goto IL_0164;
			__obf_state_748_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateMercenaryItemInfo)(this)).ChessId));
				goto IL_0143;
			__obf_state_748_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId));
					goto IL_01ad;
				}
			IL_01ad:
				goto __obf_state_748_13;
			IL_01dc:
				goto __obf_state_748_8;
			IL_0164:
				goto __obf_state_748_11;
			IL_0143:
				goto __obf_state_748_4;
			IL_0049:
				goto __obf_state_748_3;
			IL_00ae:
				goto __obf_state_748_9;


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
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateMercenaryItemInfo)(this)).ChessId))));
					goto IL_0162;
				case 2:
					if (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0115;
				case 6:
					if (((ZoneCultivateMercenaryItemInfo)(this)).EffectId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b4;
				case 4:
					if (((ZoneCultivateMercenaryItemInfo)(this)).MessageId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0120;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag))));
					goto IL_0216;
				case 11:
					if (((ZoneCultivateMercenaryItemInfo)(this)).ChessId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0162;
				case 13:
					if (((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_012b;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId))));
					goto IL_012b;
				default:
					num2 = 0;
					if (((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0216;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateMercenaryItemInfo)(this)).MessageId))))));
					goto IL_0120;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId));
					goto IL_0115;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateMercenaryItemInfo)(this)).EffectId))))));
						goto IL_00b4;
					}
					IL_00b4:
					num = 11;
					continue;
					IL_012b:
					num = 0;
					continue;
					IL_0216:
					num = 6;
					continue;
					IL_0162:
					num = 2;
					continue;
					IL_0115:
					num = 4;
					continue;
					IL_0120:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateMercenaryItemInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_749_default;
			__obf_state_749_11:
				((ZoneCultivateMercenaryItemInfo)(this)).ChessId = (((ZoneCultivateMercenaryItemInfo)(other)).ChessId);
				goto IL_0126;
			__obf_state_749_5:
				if (((ZoneCultivateMercenaryItemInfo)(other)).MessageId != 0)
				{
					goto __obf_state_749_8;
				}
				goto IL_0186;
			__obf_state_749_9:
				if (((ZoneCultivateMercenaryItemInfo)(other)).GoOutTextId != 0)
				{
					goto __obf_state_749_0;
				}
				goto IL_01d1;
			__obf_state_749_default:
				if (((ZoneCultivateMercenaryItemInfo)(other)).MercenaryFlag != 0)
				{
					goto __obf_state_749_10;
				}
				goto IL_00dd;
			__obf_state_749_10:
				((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag = (((ZoneCultivateMercenaryItemInfo)(other)).MercenaryFlag);
				goto IL_00dd;
			__obf_state_749_8:
				((ZoneCultivateMercenaryItemInfo)(this)).MessageId = (((ZoneCultivateMercenaryItemInfo)(other)).MessageId);
				goto IL_0186;
			__obf_state_749_2:
				((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId = (((ZoneCultivateMercenaryItemInfo)(other)).MercenaryScriptId);
				goto IL_011b;
			__obf_state_749_0:
				((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId = (((ZoneCultivateMercenaryItemInfo)(other)).GoOutTextId);
				goto IL_01d1;
			__obf_state_749_1:
				if (((ZoneCultivateMercenaryItemInfo)(other)).ChessId != 0)
				{
					goto __obf_state_749_11;
				}
				goto IL_0126;
			__obf_state_749_6:
				if (((ZoneCultivateMercenaryItemInfo)(other)).EffectId != 0)
				{
					goto __obf_state_749_12;
				}
				goto IL_01c6;
			__obf_state_749_12:
				((ZoneCultivateMercenaryItemInfo)(this)).EffectId = (((ZoneCultivateMercenaryItemInfo)(other)).EffectId);
				goto IL_01c6;
			__obf_state_749_7:
				if (((ZoneCultivateMercenaryItemInfo)(other)).MercenaryScriptId != 0)
				{
					goto __obf_state_749_2;
				}
				goto IL_011b;
			__obf_state_749_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01d1:
				goto __obf_state_749_3;
			IL_01c6:
				goto __obf_state_749_1;
			IL_0126:
				goto __obf_state_749_7;
			IL_011b:
				goto __obf_state_749_5;
			IL_0186:
				goto __obf_state_749_9;
			IL_00dd:
				goto __obf_state_749_6;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 8:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_012f;
						}
						num = 14;
						continue;
					case 14:
						((ZoneCultivateMercenaryItemInfo)(this)).GoOutTextId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)32) ? 0 : 13);
						continue;
					case 11:
						if (num2 == (uint)(24))
						{
							num = 5;
							continue;
						}
						goto IL_012f;
					case 13:
						num = ((num2 == (uint)(40)) ? 7 : 8);
						continue;
					case 0:
						((ZoneCultivateMercenaryItemInfo)(this)).MercenaryScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 1 : 2);
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 10:
						((ZoneCultivateMercenaryItemInfo)(this)).MercenaryFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneCultivateMercenaryItemInfo)(this)).MessageId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)8) ? 10 : 6);
						continue;
					case 6:
						num = ((num2 != (uint)16) ? 11 : 9);
						continue;
					case 5:
						((ZoneCultivateMercenaryItemInfo)(this)).ChessId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						{
							((ZoneCultivateMercenaryItemInfo)(this)).EffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_012f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

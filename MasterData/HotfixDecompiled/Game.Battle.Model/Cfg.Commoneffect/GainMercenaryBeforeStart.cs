namespace Cfg.Commoneffect
{
	public sealed class GainMercenaryBeforeStart : IMessage<GainMercenaryBeforeStart>, IMessage, IEquatable<GainMercenaryBeforeStart>, IDeepCloneable<GainMercenaryBeforeStart>, IBufferMessage
	{
		private static readonly MessageParser<GainMercenaryBeforeStart> _parser = new MessageParser<GainMercenaryBeforeStart>(() => new GainMercenaryBeforeStart());

		private UnknownFieldSet _unknownFields;

		public const int ChessIDFieldNumber = 1;

		private int chessID_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int MercenaryScriptIDFieldNumber = 3;

		private int mercenaryScriptID_;

		public const int MessageIDFieldNumber = 4;

		private int messageID_;

		public const int GoOutTextIDFieldNumber = 5;

		private int goOutTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<GainMercenaryBeforeStart> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GainMercenaryBeforeStart.Descriptor;

		[DebuggerNonUserCode]
		public int ChessID
		{
			get
			{
				return chessID_;
			}
			set
			{
				chessID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MercenaryScriptID
		{
			get
			{
				return mercenaryScriptID_;
			}
			set
			{
				mercenaryScriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MessageID
		{
			get
			{
				return messageID_;
			}
			set
			{
				messageID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GoOutTextID
		{
			get
			{
				return goOutTextID_;
			}
			set
			{
				goOutTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GainMercenaryBeforeStart()
		{
		}

		[DebuggerNonUserCode]
		public GainMercenaryBeforeStart(GainMercenaryBeforeStart other)
			: this()
		{
			chessID_ = other.chessID_;
			level_ = other.level_;
			mercenaryScriptID_ = other.mercenaryScriptID_;
			messageID_ = other.messageID_;
			goOutTextID_ = other.goOutTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GainMercenaryBeforeStart Clone()
		{
			return new GainMercenaryBeforeStart(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Equals((Cfg.Commoneffect.GainMercenaryBeforeStart)(other as GainMercenaryBeforeStart));
		}

		[DebuggerNonUserCode]
		public bool Equals(GainMercenaryBeforeStart other)
		{
			int num = ((other != null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((other != this) ? 10 : 11);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID != ((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).MercenaryScriptID) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID != ((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).MessageID) ? 13 : 7);
					break;
				case 11:
					return (byte)(1) != 0;
				case 13:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level == ((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).Level) ? 5 : 12);
					break;
				case 7:
					num = ((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID == ((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).GoOutTextID) ? 4 : 8);
					break;
				case 10:
					num = ((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID != ((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).ChessID) ? 1 : 6);
					break;
				case 4:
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
				case 1:
					num2 ^= ((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID.GetHashCode();
					goto IL_013c;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0175;
				case 8:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0086;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 11:
					num2 ^= ((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level.GetHashCode();
					goto IL_0086;
				case 10:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_013c;
				case 2:
					num2 ^= ((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID.GetHashCode();
					goto IL_00f8;
				case 0:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f8;
				case 9:
					num2 ^= ((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID.GetHashCode();
					goto IL_00ed;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00ed;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID.GetHashCode()));
						goto IL_0175;
					}
					IL_0086:
					num = 6;
					continue;
					IL_00ed:
					num = 0;
					continue;
					IL_00f8:
					num = 10;
					continue;
					IL_013c:
					num = 7;
					continue;
					IL_0175:
					num = 8;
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
						goto __obf_state_1123_default;
			__obf_state_1123_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level));
				goto IL_017f;
			__obf_state_1123_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID));
				goto IL_00d7;
			__obf_state_1123_2:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID != 0)
				{
					goto __obf_state_1123_4;
				}
				goto IL_00d7;
			__obf_state_1123_default:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID != 0)
				{
					goto __obf_state_1123_3;
				}
				goto IL_01f5;
			__obf_state_1123_10:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID != 0)
				{
					goto __obf_state_1123_0;
				}
				goto IL_01c1;
			__obf_state_1123_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID));
				goto IL_01c1;
			__obf_state_1123_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1123_11;
				}
				return;
			__obf_state_1123_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID));
				goto IL_01ab;
			__obf_state_1123_7:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level != 0)
				{
					goto __obf_state_1123_9;
				}
				goto IL_017f;
			__obf_state_1123_8:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID != 0)
				{
					goto __obf_state_1123_6;
				}
				goto IL_01ab;
			__obf_state_1123_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1123_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID));
					goto IL_01f5;
				}
			IL_017f:
				goto __obf_state_1123_10;
			IL_01ab:
				goto __obf_state_1123_2;
			IL_00d7:
				goto __obf_state_1123_5;
			IL_01c1:
				goto __obf_state_1123_8;
			IL_01f5:
				goto __obf_state_1123_7;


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
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b9;
				case 0:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0118;
				case 1:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_003e;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID));
					goto IL_0100;
				case 10:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID))));
					goto IL_003e;
				case 5:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0160;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID));
					goto IL_00b9;
				case 7:
					if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0100;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID))));
					goto IL_0160;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level))));
						goto IL_0118;
					}
					IL_00b9:
					num = 0;
					continue;
					IL_0118:
					num = 5;
					continue;
					IL_0160:
					num = 7;
					continue;
					IL_0100:
					num = 1;
					continue;
					IL_003e:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GainMercenaryBeforeStart other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1124_default;
			__obf_state_1124_8:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).MessageID != 0)
				{
					goto __obf_state_1124_4;
				}
				goto IL_017f;
			__obf_state_1124_7:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).GoOutTextID != 0)
				{
					goto __obf_state_1124_1;
				}
				goto IL_0095;
			__obf_state_1124_3:
				((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level = (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).Level);
				goto IL_00ab;
			__obf_state_1124_9:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).Level != 0)
				{
					goto __obf_state_1124_3;
				}
				goto IL_00ab;
			__obf_state_1124_1:
				((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID = (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).GoOutTextID);
				goto IL_0095;
			__obf_state_1124_6:
				((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID = (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).ChessID);
				goto IL_0108;
			__obf_state_1124_default:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).ChessID != 0)
				{
					goto __obf_state_1124_6;
				}
				goto IL_0108;
			__obf_state_1124_5:
				((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID = (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).MercenaryScriptID);
				goto IL_00f1;
			__obf_state_1124_10:
				if (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).MercenaryScriptID != 0)
				{
					goto __obf_state_1124_5;
				}
				goto IL_00f1;
			__obf_state_1124_4:
				((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID = (((Cfg.Commoneffect.GainMercenaryBeforeStart)(other)).MessageID);
				goto IL_017f;
			__obf_state_1124_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_017f:
				goto __obf_state_1124_7;
			IL_00f1:
				goto __obf_state_1124_8;
			IL_0095:
				goto __obf_state_1124_0;
			IL_0108:
				goto __obf_state_1124_9;
			IL_00ab:
				goto __obf_state_1124_10;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 8:
						if (num2 != (uint)(40))
						{
							goto IL_0102;
						}
						num = 1;
						continue;
					case 12:
						num = ((num2 == (uint)(24)) ? 5 : 4);
						continue;
					case 6:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 11:
						((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 == (uint)16)
						{
							num = 11;
							continue;
						}
						goto IL_0102;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MessageID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).MercenaryScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 12 : 6);
						continue;
					case 4:
						num = ((num2 != (uint)32) ? 8 : 9);
						continue;
					case 1:
						((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).GoOutTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						{
							((Cfg.Commoneffect.GainMercenaryBeforeStart)(this)).ChessID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0102:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

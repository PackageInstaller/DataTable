namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptChessPreviewMsg : IMessage<ZoneCultivateScriptChessPreviewMsg>, IMessage, IEquatable<ZoneCultivateScriptChessPreviewMsg>, IDeepCloneable<ZoneCultivateScriptChessPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptChessPreviewMsg> _parser = new MessageParser<ZoneCultivateScriptChessPreviewMsg>(() => new ZoneCultivateScriptChessPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChessIdFieldNumber = 1;

		private int chessId_;

		public const int RarityFieldNumber = 2;

		private int rarity_;

		public const int IsUnlockFieldNumber = 3;

		private bool isUnlock_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptChessPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[120];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptChessPreviewMsg.Descriptor;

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
		public int Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsUnlock
		{
			get
			{
				return isUnlock_;
			}
			set
			{
				isUnlock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptChessPreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptChessPreviewMsg(ZoneCultivateScriptChessPreviewMsg other)
			: this()
		{
			chessId_ = other.chessId_;
			rarity_ = other.rarity_;
			isUnlock_ = other.isUnlock_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptChessPreviewMsg Clone()
		{
			return new ZoneCultivateScriptChessPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptChessPreviewMsg)(this)).Equals((ZoneCultivateScriptChessPreviewMsg)(other as ZoneCultivateScriptChessPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptChessPreviewMsg other)
		{
			int num = ((other != null) ? 9 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 5 : 7);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock != ((ZoneCultivateScriptChessPreviewMsg)(other)).IsUnlock) ? 8 : 4);
					break;
				case 3:
					num = ((((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity == ((ZoneCultivateScriptChessPreviewMsg)(other)).Rarity) ? 2 : 1);
					break;
				case 7:
					num = ((((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId != ((ZoneCultivateScriptChessPreviewMsg)(other)).ChessId) ? 6 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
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
				case 5:
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock)
					{
						num = 0;
						continue;
					}
					goto IL_0031;
				case 0:
					num2 ^= ((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock.GetHashCode();
					goto IL_0031;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId.GetHashCode()));
					goto IL_0049;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity.GetHashCode()));
					goto IL_0039;
				case 6:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0039:
					num = 1;
					continue;
					IL_0049:
					num = 5;
					continue;
					IL_0031:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId));
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0110;
				case 6:
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock)
					{
						num = 2;
						continue;
					}
					goto IL_0110;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity));
					goto IL_0031;
				case 0:
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0031;
				default:
					{
						if (((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId != 0)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0110:
					num = 4;
					continue;
					IL_0031:
					num = 6;
					continue;
				}
				num = 0;
			}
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
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId));
					goto IL_014a;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity));
					goto IL_00c1;
				case 5:
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 2:
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock)
					{
						num = 4;
						continue;
					}
					goto IL_0121;
				default:
					num2 = 0;
					if (((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_014a;
				case 4:
					num2 += 2;
					goto IL_0121;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_014a:
					num = 5;
					continue;
					IL_0121:
					num = 1;
					continue;
					IL_00c1:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptChessPreviewMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_784_default;
			__obf_state_784_1:
				if (((ZoneCultivateScriptChessPreviewMsg)(other)).IsUnlock)
				{
					goto __obf_state_784_2;
				}
				goto IL_00e6;
			__obf_state_784_0:
				((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId = (((ZoneCultivateScriptChessPreviewMsg)(other)).ChessId);
				goto IL_00cc;
			__obf_state_784_5:
				if (((ZoneCultivateScriptChessPreviewMsg)(other)).Rarity != 0)
				{
					goto __obf_state_784_3;
				}
				goto IL_00a9;
			__obf_state_784_3:
				((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity = (((ZoneCultivateScriptChessPreviewMsg)(other)).Rarity);
				goto IL_00a9;
			__obf_state_784_2:
				((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock = ((((ZoneCultivateScriptChessPreviewMsg)(other)).IsUnlock ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e6;
			__obf_state_784_default:
				if (((ZoneCultivateScriptChessPreviewMsg)(other)).ChessId != 0)
				{
					goto __obf_state_784_0;
				}
				goto IL_00cc;
			__obf_state_784_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_784_6;
			IL_00a9:
				goto __obf_state_784_1;
			IL_00cc:
				goto __obf_state_784_5;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)16) ? 6 : 0);
						continue;
					default:
						num = ((num2 != (uint)8) ? 7 : 5);
						continue;
					case 2:
						((ZoneCultivateScriptChessPreviewMsg)(this)).IsUnlock = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						((ZoneCultivateScriptChessPreviewMsg)(this)).Rarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						((ZoneCultivateScriptChessPreviewMsg)(this)).ChessId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)(24)) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

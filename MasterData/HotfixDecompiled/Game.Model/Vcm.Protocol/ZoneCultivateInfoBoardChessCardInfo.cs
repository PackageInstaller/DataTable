namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInfoBoardChessCardInfo : IMessage<ZoneCultivateInfoBoardChessCardInfo>, IMessage, IEquatable<ZoneCultivateInfoBoardChessCardInfo>, IDeepCloneable<ZoneCultivateInfoBoardChessCardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInfoBoardChessCardInfo> _parser = new MessageParser<ZoneCultivateInfoBoardChessCardInfo>(() => new ZoneCultivateInfoBoardChessCardInfo());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int RarityFieldNumber = 3;

		private int rarity_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInfoBoardChessCardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((582985239), (-582985187))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInfoBoardChessCardInfo.Descriptor;

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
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
		public ZoneCultivateInfoBoardChessCardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardChessCardInfo(ZoneCultivateInfoBoardChessCardInfo other)
			: this()
		{
			cardId_ = other.cardId_;
			level_ = other.level_;
			rarity_ = other.rarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfoBoardChessCardInfo Clone()
		{
			return new ZoneCultivateInfoBoardChessCardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInfoBoardChessCardInfo)(this)).Equals((ZoneCultivateInfoBoardChessCardInfo)(other as ZoneCultivateInfoBoardChessCardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInfoBoardChessCardInfo other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCultivateInfoBoardChessCardInfo)(this)).Level != ((ZoneCultivateInfoBoardChessCardInfo)(other)).Level) ? 7 : 2);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId != ((ZoneCultivateInfoBoardChessCardInfo)(other)).CardId) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 8 : 4);
					break;
				case 2:
					num = ((((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity != ((ZoneCultivateInfoBoardChessCardInfo)(other)).Rarity) ? 9 : 0);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 ^= ((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity.GetHashCode();
					goto IL_002e;
				case 6:
					if (((ZoneCultivateInfoBoardChessCardInfo)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ca;
				default:
					num2 = 1;
					if (((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_009d;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId.GetHashCode();
					goto IL_009d;
				case 4:
					num2 ^= ((ZoneCultivateInfoBoardChessCardInfo)(this)).Level.GetHashCode();
					goto IL_00ca;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009d:
					num = 6;
					continue;
					IL_002e:
					num = 5;
					continue;
					IL_00ca:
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
						goto __obf_state_694_default;
			__obf_state_694_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_694_5:
				if (((ZoneCultivateInfoBoardChessCardInfo)(this)).Level != 0)
				{
					goto __obf_state_694_4;
				}
				goto IL_0036;
			__obf_state_694_default:
				if (((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId != 0)
				{
					goto __obf_state_694_7;
				}
				goto IL_0145;
			__obf_state_694_2:
				if (_unknownFields != null)
				{
					goto __obf_state_694_3;
				}
				return;
			__obf_state_694_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId));
				goto IL_0145;
			__obf_state_694_1:
				if (((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity != 0)
				{
					goto __obf_state_694_6;
				}
				goto IL_002e;
			__obf_state_694_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity));
				goto IL_002e;
			__obf_state_694_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfoBoardChessCardInfo)(this)).Level));
					goto IL_0036;
				}
			IL_002e:
				goto __obf_state_694_2;
			IL_0036:
				goto __obf_state_694_1;
			IL_0145:
				goto __obf_state_694_5;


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
				case 3:
					if (((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007a;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfoBoardChessCardInfo)(this)).Level));
					goto IL_008d;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId))));
					goto IL_0082;
				default:
					num2 = 0;
					if (((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0082;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity));
					goto IL_007a;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					{
						if (((ZoneCultivateInfoBoardChessCardInfo)(this)).Level != 0)
						{
							num = 2;
							continue;
						}
						goto IL_008d;
					}
					IL_008d:
					num = 3;
					continue;
					IL_0082:
					num = 6;
					continue;
					IL_007a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInfoBoardChessCardInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_695_default;
			__obf_state_695_default:
				if (((ZoneCultivateInfoBoardChessCardInfo)(other)).CardId != 0)
				{
					goto __obf_state_695_1;
				}
				goto IL_002f;
			__obf_state_695_0:
				((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity = (((ZoneCultivateInfoBoardChessCardInfo)(other)).Rarity);
				goto IL_00b8;
			__obf_state_695_5:
				((ZoneCultivateInfoBoardChessCardInfo)(this)).Level = (((ZoneCultivateInfoBoardChessCardInfo)(other)).Level);
				goto IL_006f;
			__obf_state_695_4:
				if (((ZoneCultivateInfoBoardChessCardInfo)(other)).Rarity != 0)
				{
					goto __obf_state_695_0;
				}
				goto IL_00b8;
			__obf_state_695_2:
				if (((ZoneCultivateInfoBoardChessCardInfo)(other)).Level != 0)
				{
					goto __obf_state_695_5;
				}
				goto IL_006f;
			__obf_state_695_1:
				((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId = (((ZoneCultivateInfoBoardChessCardInfo)(other)).CardId);
				goto IL_002f;
			__obf_state_695_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_695_2;
			IL_006f:
				goto __obf_state_695_4;
			IL_00b8:
				goto __obf_state_695_3;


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
					default:
						num = ((num2 == (uint)8) ? 4 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((ZoneCultivateInfoBoardChessCardInfo)(this)).Rarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)(24)) ? 0 : 1);
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 6 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateInfoBoardChessCardInfo)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneCultivateInfoBoardChessCardInfo)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

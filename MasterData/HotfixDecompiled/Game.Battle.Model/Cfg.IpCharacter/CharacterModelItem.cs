namespace Cfg.IpCharacter
{
	public sealed class CharacterModelItem : IMessage<CharacterModelItem>, IMessage, IEquatable<CharacterModelItem>, IDeepCloneable<CharacterModelItem>, IBufferMessage
	{
		private static readonly MessageParser<CharacterModelItem> _parser = new MessageParser<CharacterModelItem>(() => new CharacterModelItem());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private IPCharacterEnum ipId_;

		public const int ModelItemIDFieldNumber = 2;

		private int modelItemID_;

		public const int ModelItemCountFieldNumber = 3;

		private int modelItemCount_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterModelItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CharacterModelItem.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ModelItemID
		{
			get
			{
				return modelItemID_;
			}
			set
			{
				modelItemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ModelItemCount
		{
			get
			{
				return modelItemCount_;
			}
			set
			{
				modelItemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterModelItem()
		{
		}

		[DebuggerNonUserCode]
		public CharacterModelItem(CharacterModelItem other)
			: this()
		{
			ipId_ = other.ipId_;
			modelItemID_ = other.modelItemID_;
			modelItemCount_ = other.modelItemCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterModelItem Clone()
		{
			return new CharacterModelItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CharacterModelItem)(this)).Equals((Cfg.IpCharacter.CharacterModelItem)(other as CharacterModelItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterModelItem other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other == this) ? 0 : 8);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.IpCharacter.CharacterModelItem)(this)).IpId == ((Cfg.IpCharacter.CharacterModelItem)(other)).IpId) ? 3 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount == ((Cfg.IpCharacter.CharacterModelItem)(other)).ModelItemCount) ? 9 : 2);
					break;
				case 3:
					num = ((((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID != ((Cfg.IpCharacter.CharacterModelItem)(other)).ModelItemID) ? 6 : 1);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b9;
				case 7:
					num2 ^= ((Cfg.IpCharacter.CharacterModelItem)(this)).IpId.GetHashCode();
					goto IL_0126;
				case 1:
					if (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.IpCharacter.CharacterModelItem)(this)).IpId != IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_0126;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID.GetHashCode()));
					goto IL_0061;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount.GetHashCode();
						goto IL_00b9;
					}
					IL_0126:
					num = 1;
					continue;
					IL_00b9:
					num = 5;
					continue;
					IL_0061:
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
						goto __obf_state_830_default;
			__obf_state_830_6:
				if (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount != 0)
				{
					goto __obf_state_830_1;
				}
				goto IL_0080;
			__obf_state_830_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_830_2:
				if (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID != 0)
				{
					goto __obf_state_830_4;
				}
				goto IL_0145;
			__obf_state_830_default:
				if (((Cfg.IpCharacter.CharacterModelItem)(this)).IpId != IPCharacterEnum.None)
				{
					goto __obf_state_830_7;
				}
				goto IL_008b;
			__obf_state_830_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID));
				goto IL_0145;
			__obf_state_830_5:
				if (_unknownFields != null)
				{
					goto __obf_state_830_3;
				}
				return;
			__obf_state_830_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount));
				goto IL_0080;
			__obf_state_830_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CharacterModelItem)(this)).IpId));
					goto IL_008b;
				}
			IL_008b:
				goto __obf_state_830_2;
			IL_0080:
				goto __obf_state_830_5;
			IL_0145:
				goto __obf_state_830_6;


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
				case 5:
					if (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0039;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CharacterModelItem)(this)).IpId));
					goto IL_00ac;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CharacterModelItem)(this)).IpId != IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_00ac;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount));
					goto IL_0039;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID));
					goto IL_0096;
				case 1:
					if (((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0096;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0096:
					num = 5;
					continue;
					IL_0039:
					num = 2;
					continue;
					IL_00ac:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterModelItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_831_default;
			__obf_state_831_2:
				((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID = (((Cfg.IpCharacter.CharacterModelItem)(other)).ModelItemID);
				goto IL_0053;
			__obf_state_831_6:
				if (((Cfg.IpCharacter.CharacterModelItem)(other)).ModelItemID != 0)
				{
					goto __obf_state_831_2;
				}
				goto IL_0053;
			__obf_state_831_default:
				if (((Cfg.IpCharacter.CharacterModelItem)(other)).IpId != IPCharacterEnum.None)
				{
					goto __obf_state_831_3;
				}
				goto IL_007e;
			__obf_state_831_5:
				if (((Cfg.IpCharacter.CharacterModelItem)(other)).ModelItemCount != 0)
				{
					goto __obf_state_831_4;
				}
				goto IL_00bf;
			__obf_state_831_4:
				((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount = (((Cfg.IpCharacter.CharacterModelItem)(other)).ModelItemCount);
				goto IL_00bf;
			__obf_state_831_3:
				((Cfg.IpCharacter.CharacterModelItem)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CharacterModelItem)(other)).IpId);
				goto IL_007e;
			__obf_state_831_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0053:
				goto __obf_state_831_5;
			IL_00bf:
				goto __obf_state_831_0;
			IL_007e:
				goto __obf_state_831_6;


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
					case 5:
						((Cfg.IpCharacter.CharacterModelItem)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						num = ((num2 == (uint)(24)) ? 4 : 0);
						continue;
					case 4:
						((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 6:
						((Cfg.IpCharacter.CharacterModelItem)(this)).ModelItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 == (uint)16) ? 6 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

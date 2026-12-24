namespace Vcm.Protocol
{
	public sealed class CellBoxCharacterUpdateInfoMsg : IMessage<CellBoxCharacterUpdateInfoMsg>, IMessage, IEquatable<CellBoxCharacterUpdateInfoMsg>, IDeepCloneable<CellBoxCharacterUpdateInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxCharacterUpdateInfoMsg> _parser = new MessageParser<CellBoxCharacterUpdateInfoMsg>(() => new CellBoxCharacterUpdateInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int FavorabilityFieldNumber = 2;

		private int favorability_;

		public const int OldFavorabilityFieldNumber = 3;

		private int oldFavorability_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxCharacterUpdateInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[107];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxCharacterUpdateInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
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
		public int Favorability
		{
			get
			{
				return favorability_;
			}
			set
			{
				favorability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OldFavorability
		{
			get
			{
				return oldFavorability_;
			}
			set
			{
				oldFavorability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxCharacterUpdateInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxCharacterUpdateInfoMsg(CellBoxCharacterUpdateInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			favorability_ = other.favorability_;
			oldFavorability_ = other.oldFavorability_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxCharacterUpdateInfoMsg Clone()
		{
			return new CellBoxCharacterUpdateInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxCharacterUpdateInfoMsg)(this)).Equals((CellBoxCharacterUpdateInfoMsg)(other as CellBoxCharacterUpdateInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxCharacterUpdateInfoMsg other)
		{
			int num = ((other != null) ? 9 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((CellBoxCharacterUpdateInfoMsg)(this)).IpId == ((CellBoxCharacterUpdateInfoMsg)(other)).IpId) ? 3 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 4 : 8);
					break;
				case 7:
					num = ((((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability != ((CellBoxCharacterUpdateInfoMsg)(other)).OldFavorability) ? 0 : 1);
					break;
				case 3:
					num = ((((CellBoxCharacterUpdateInfoMsg)(this)).Favorability == ((CellBoxCharacterUpdateInfoMsg)(other)).Favorability) ? 7 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability.GetHashCode()));
					goto IL_0056;
				case 0:
					if (((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0056;
				default:
					num2 = 1;
					if (((CellBoxCharacterUpdateInfoMsg)(this)).IpId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 7:
					if (((CellBoxCharacterUpdateInfoMsg)(this)).Favorability != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00bf;
				case 2:
					num2 ^= ((CellBoxCharacterUpdateInfoMsg)(this)).IpId.GetHashCode();
					goto IL_004e;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (((CellBoxCharacterUpdateInfoMsg)(this)).Favorability.GetHashCode()));
						goto IL_00bf;
					}
					IL_0056:
					num = 4;
					continue;
					IL_00bf:
					num = 0;
					continue;
					IL_004e:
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
						goto __obf_state_215_default;
			__obf_state_215_3:
				if (((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability != 0)
				{
					goto __obf_state_215_0;
				}
				goto IL_004d;
			__obf_state_215_1:
				if (_unknownFields != null)
				{
					goto __obf_state_215_4;
				}
				return;
			__obf_state_215_default:
				if (((CellBoxCharacterUpdateInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_215_2;
				}
				goto IL_006a;
			__obf_state_215_7:
				if (((CellBoxCharacterUpdateInfoMsg)(this)).Favorability != 0)
				{
					goto __obf_state_215_5;
				}
				goto IL_0045;
			__obf_state_215_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability));
				goto IL_004d;
			__obf_state_215_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxCharacterUpdateInfoMsg)(this)).IpId));
				goto IL_006a;
			__obf_state_215_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_215_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxCharacterUpdateInfoMsg)(this)).Favorability));
					goto IL_0045;
				}
			IL_004d:
				goto __obf_state_215_1;
			IL_0045:
				goto __obf_state_215_3;
			IL_006a:
				goto __obf_state_215_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((CellBoxCharacterUpdateInfoMsg)(this)).IpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 6:
					if (((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ee;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxCharacterUpdateInfoMsg)(this)).IpId))));
					goto IL_00e3;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CellBoxCharacterUpdateInfoMsg)(this)).Favorability))));
					goto IL_009c;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((CellBoxCharacterUpdateInfoMsg)(this)).Favorability != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009c;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability));
						goto IL_00ee;
					}
					IL_00ee:
					num = 7;
					continue;
					IL_009c:
					num = 6;
					continue;
					IL_00e3:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxCharacterUpdateInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_216_default;
			__obf_state_216_0:
				if (((CellBoxCharacterUpdateInfoMsg)(other)).OldFavorability != 0)
				{
					goto __obf_state_216_2;
				}
				goto IL_0041;
			__obf_state_216_2:
				((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability = (((CellBoxCharacterUpdateInfoMsg)(other)).OldFavorability);
				goto IL_0041;
			__obf_state_216_default:
				if (((CellBoxCharacterUpdateInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_216_4;
				}
				goto IL_005c;
			__obf_state_216_6:
				if (((CellBoxCharacterUpdateInfoMsg)(other)).Favorability != 0)
				{
					goto __obf_state_216_3;
				}
				goto IL_002c;
			__obf_state_216_4:
				((CellBoxCharacterUpdateInfoMsg)(this)).IpId = (((CellBoxCharacterUpdateInfoMsg)(other)).IpId);
				goto IL_005c;
			__obf_state_216_3:
				((CellBoxCharacterUpdateInfoMsg)(this)).Favorability = (((CellBoxCharacterUpdateInfoMsg)(other)).Favorability);
				goto IL_002c;
			__obf_state_216_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_216_0;
			IL_0041:
				goto __obf_state_216_1;
			IL_005c:
				goto __obf_state_216_6;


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
					case 1:
						num = ((num2 != (uint)16) ? 7 : 4);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 6);
						continue;
					case 5:
						((CellBoxCharacterUpdateInfoMsg)(this)).OldFavorability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((CellBoxCharacterUpdateInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((CellBoxCharacterUpdateInfoMsg)(this)).Favorability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

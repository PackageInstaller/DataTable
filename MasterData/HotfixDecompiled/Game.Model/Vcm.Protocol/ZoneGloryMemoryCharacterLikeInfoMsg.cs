namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryCharacterLikeInfoMsg : IMessage<ZoneGloryMemoryCharacterLikeInfoMsg>, IMessage, IEquatable<ZoneGloryMemoryCharacterLikeInfoMsg>, IDeepCloneable<ZoneGloryMemoryCharacterLikeInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryCharacterLikeInfoMsg> _parser = new MessageParser<ZoneGloryMemoryCharacterLikeInfoMsg>(() => new ZoneGloryMemoryCharacterLikeInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ToIpIdFieldNumber = 1;

		private int toIpId_;

		public const int LikeValueFieldNumber = 2;

		private int likeValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryCharacterLikeInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryCharacterLikeInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ToIpId
		{
			get
			{
				return toIpId_;
			}
			set
			{
				toIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LikeValue
		{
			get
			{
				return likeValue_;
			}
			set
			{
				likeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCharacterLikeInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCharacterLikeInfoMsg(ZoneGloryMemoryCharacterLikeInfoMsg other)
			: this()
		{
			toIpId_ = other.toIpId_;
			likeValue_ = other.likeValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCharacterLikeInfoMsg Clone()
		{
			return new ZoneGloryMemoryCharacterLikeInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).Equals((ZoneGloryMemoryCharacterLikeInfoMsg)(other as ZoneGloryMemoryCharacterLikeInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryCharacterLikeInfoMsg other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId != ((ZoneGloryMemoryCharacterLikeInfoMsg)(other)).ToIpId) ? 2 : 1);
					break;
				case 7:
					num = ((other != this) ? 4 : 5);
					break;
				case 1:
					num = ((((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue == ((ZoneGloryMemoryCharacterLikeInfoMsg)(other)).LikeValue) ? 3 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId.GetHashCode()));
					goto IL_0078;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue.GetHashCode()));
					goto IL_00bd;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0078;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bd;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00bd:
					num = 5;
					continue;
					IL_0078:
					num = 2;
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
						goto __obf_state_888_default;
			__obf_state_888_default:
				if (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId != 0)
				{
					goto __obf_state_888_1;
				}
				goto IL_00e3;
			__obf_state_888_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue));
				goto IL_00ee;
			__obf_state_888_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_888_2:
				if (_unknownFields != null)
				{
					goto __obf_state_888_4;
				}
				return;
			__obf_state_888_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId));
				goto IL_00e3;
			__obf_state_888_5:
				{
					if (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue != 0)
					{
						goto __obf_state_888_3;
					}
					goto IL_00ee;
				}
			IL_00e3:
				goto __obf_state_888_5;
			IL_00ee:
				goto __obf_state_888_2;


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
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue))));
					goto IL_0113;
				case 4:
					if (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0113;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId))));
						goto IL_0026;
					}
					IL_0113:
					num = 5;
					continue;
					IL_0026:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryCharacterLikeInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_889_default;
			__obf_state_889_3:
				((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId = (((ZoneGloryMemoryCharacterLikeInfoMsg)(other)).ToIpId);
				goto IL_003d;
			__obf_state_889_2:
				((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue = (((ZoneGloryMemoryCharacterLikeInfoMsg)(other)).LikeValue);
				goto IL_007a;
			__obf_state_889_4:
				if (((ZoneGloryMemoryCharacterLikeInfoMsg)(other)).LikeValue != 0)
				{
					goto __obf_state_889_2;
				}
				goto IL_007a;
			__obf_state_889_default:
				if (((ZoneGloryMemoryCharacterLikeInfoMsg)(other)).ToIpId != 0)
				{
					goto __obf_state_889_3;
				}
				goto IL_003d;
			__obf_state_889_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003d:
				goto __obf_state_889_4;
			IL_007a:
				goto __obf_state_889_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).ToIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 2);
						continue;
					case 4:
						((ZoneGloryMemoryCharacterLikeInfoMsg)(this)).LikeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}

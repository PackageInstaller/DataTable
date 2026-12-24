namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterLikeInfo : IMessage<ZoneCultivateCharacterLikeInfo>, IMessage, IEquatable<ZoneCultivateCharacterLikeInfo>, IDeepCloneable<ZoneCultivateCharacterLikeInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterLikeInfo> _parser = new MessageParser<ZoneCultivateCharacterLikeInfo>(() => new ZoneCultivateCharacterLikeInfo());

		private UnknownFieldSet _unknownFields;

		public const int ToIpIdFieldNumber = 1;

		private int toIpId_;

		public const int LikeValueFieldNumber = 2;

		private int likeValue_;

		public const int LikeGradeFieldNumber = 3;

		private int likeGrade_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterLikeInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterLikeInfo.Descriptor;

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
		public int LikeGrade
		{
			get
			{
				return likeGrade_;
			}
			set
			{
				likeGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterLikeInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterLikeInfo(ZoneCultivateCharacterLikeInfo other)
			: this()
		{
			toIpId_ = other.toIpId_;
			likeValue_ = other.likeValue_;
			likeGrade_ = other.likeGrade_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterLikeInfo Clone()
		{
			return new ZoneCultivateCharacterLikeInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterLikeInfo)(this)).Equals((ZoneCultivateCharacterLikeInfo)(other as ZoneCultivateCharacterLikeInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterLikeInfo other)
		{
			int num = ((other == null) ? 1 : 8);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateCharacterLikeInfo)(this)).LikeValue != ((ZoneCultivateCharacterLikeInfo)(other)).LikeValue) ? 0 : 4);
					break;
				case 8:
					num = ((other == this) ? 9 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 4:
					num = ((((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade != ((ZoneCultivateCharacterLikeInfo)(other)).LikeGrade) ? 5 : 7);
					break;
				case 3:
					num = ((((ZoneCultivateCharacterLikeInfo)(this)).ToIpId != ((ZoneCultivateCharacterLikeInfo)(other)).ToIpId) ? 6 : 2);
					break;
				case 7:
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
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade.GetHashCode()));
					goto IL_002e;
				default:
					num2 = 1;
					if (((ZoneCultivateCharacterLikeInfo)(this)).ToIpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fc;
				case 4:
					if (((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 5:
					if (((ZoneCultivateCharacterLikeInfo)(this)).LikeValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f1;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					num2 ^= ((ZoneCultivateCharacterLikeInfo)(this)).ToIpId.GetHashCode();
					goto IL_00fc;
				case 2:
					{
						num2 ^= ((ZoneCultivateCharacterLikeInfo)(this)).LikeValue.GetHashCode();
						goto IL_00f1;
					}
					IL_002e:
					num = 3;
					continue;
					IL_00fc:
					num = 5;
					continue;
					IL_00f1:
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
						goto __obf_state_612_default;
			__obf_state_612_default:
				if (((ZoneCultivateCharacterLikeInfo)(this)).ToIpId != 0)
				{
					goto __obf_state_612_7;
				}
				goto IL_0112;
			__obf_state_612_5:
				if (((ZoneCultivateCharacterLikeInfo)(this)).LikeValue != 0)
				{
					goto __obf_state_612_4;
				}
				goto IL_00df;
			__obf_state_612_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterLikeInfo)(this)).LikeValue));
				goto IL_00df;
			__obf_state_612_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade));
				goto IL_0097;
			__obf_state_612_2:
				if (((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade != 0)
				{
					goto __obf_state_612_1;
				}
				goto IL_0097;
			__obf_state_612_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterLikeInfo)(this)).ToIpId));
				goto IL_0112;
			__obf_state_612_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_612_6:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_612_3;
					}
					return;
				}
			IL_00df:
				goto __obf_state_612_2;
			IL_0097:
				goto __obf_state_612_6;
			IL_0112:
				goto __obf_state_612_5;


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
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade));
					goto IL_015c;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((ZoneCultivateCharacterLikeInfo)(this)).LikeValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterLikeInfo)(this)).ToIpId))))));
					goto IL_0062;
				case 6:
					if (((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade != 0)
					{
						num = 7;
						continue;
					}
					goto IL_015c;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterLikeInfo)(this)).LikeValue))));
					goto IL_005a;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateCharacterLikeInfo)(this)).ToIpId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0062;
					}
					IL_015c:
					num = 5;
					continue;
					IL_0062:
					num = 1;
					continue;
					IL_005a:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterLikeInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_613_default;
			__obf_state_613_6:
				if (((ZoneCultivateCharacterLikeInfo)(other)).LikeGrade != 0)
				{
					goto __obf_state_613_0;
				}
				goto IL_00de;
			__obf_state_613_1:
				((ZoneCultivateCharacterLikeInfo)(this)).ToIpId = (((ZoneCultivateCharacterLikeInfo)(other)).ToIpId);
				goto IL_0044;
			__obf_state_613_4:
				if (((ZoneCultivateCharacterLikeInfo)(other)).LikeValue != 0)
				{
					goto __obf_state_613_5;
				}
				goto IL_00c3;
			__obf_state_613_5:
				((ZoneCultivateCharacterLikeInfo)(this)).LikeValue = (((ZoneCultivateCharacterLikeInfo)(other)).LikeValue);
				goto IL_00c3;
			__obf_state_613_0:
				((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade = (((ZoneCultivateCharacterLikeInfo)(other)).LikeGrade);
				goto IL_00de;
			__obf_state_613_default:
				if (((ZoneCultivateCharacterLikeInfo)(other)).ToIpId != 0)
				{
					goto __obf_state_613_1;
				}
				goto IL_0044;
			__obf_state_613_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00de:
				goto __obf_state_613_2;
			IL_00c3:
				goto __obf_state_613_6;
			IL_0044:
				goto __obf_state_613_4;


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
						num = ((num2 == (uint)(24)) ? 0 : 2);
						continue;
					case 0:
						((ZoneCultivateCharacterLikeInfo)(this)).LikeGrade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 6:
						((ZoneCultivateCharacterLikeInfo)(this)).LikeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneCultivateCharacterLikeInfo)(this)).ToIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 5 : 6);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

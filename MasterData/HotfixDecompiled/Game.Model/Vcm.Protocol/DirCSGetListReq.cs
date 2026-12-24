namespace Vcm.Protocol
{
	public sealed class DirCSGetListReq : IMessage<DirCSGetListReq>, IMessage, IEquatable<DirCSGetListReq>, IDeepCloneable<DirCSGetListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DirCSGetListReq> _parser = new MessageParser<DirCSGetListReq>(() => new DirCSGetListReq());

		private UnknownFieldSet _unknownFields;

		public const int ListBeginFieldNumber = 1;

		private int listBegin_;

		public const int ZoneNumFieldNumber = 2;

		private int zoneNum_;

		public const int ClientVersionFieldNumber = 3;

		private uint clientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSGetListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSGetListReq.Descriptor;

		[DebuggerNonUserCode]
		public int ListBegin
		{
			get
			{
				return listBegin_;
			}
			set
			{
				listBegin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ZoneNum
		{
			get
			{
				return zoneNum_;
			}
			set
			{
				zoneNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetListReq()
		{
		}

		[DebuggerNonUserCode]
		public DirCSGetListReq(DirCSGetListReq other)
			: this()
		{
			listBegin_ = other.listBegin_;
			zoneNum_ = other.zoneNum_;
			clientVersion_ = other.clientVersion_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DirCSGetListReq Clone()
		{
			return new DirCSGetListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSGetListReq)(this)).Equals((DirCSGetListReq)(other as DirCSGetListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSGetListReq other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((DirCSGetListReq)(this)).ClientVersion != ((DirCSGetListReq)(other)).ClientVersion) ? 2 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 8 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 7:
					num = ((((DirCSGetListReq)(this)).ZoneNum == ((DirCSGetListReq)(other)).ZoneNum) ? 0 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((((DirCSGetListReq)(this)).ListBegin != ((DirCSGetListReq)(other)).ListBegin) ? 6 : 7);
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
				case 5:
					if (((DirCSGetListReq)(this)).ZoneNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0031;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((DirCSGetListReq)(this)).ClientVersion != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0064;
				case 7:
					num2 ^= ((DirCSGetListReq)(this)).ZoneNum.GetHashCode();
					goto IL_0031;
				case 4:
					num2 ^= ((DirCSGetListReq)(this)).ClientVersion.GetHashCode();
					goto IL_0064;
				default:
					num2 = 1;
					if (((DirCSGetListReq)(this)).ListBegin != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006c;
				case 1:
					{
						num2 ^= ((DirCSGetListReq)(this)).ListBegin.GetHashCode();
						goto IL_006c;
					}
					IL_006c:
					num = 5;
					continue;
					IL_0064:
					num = 0;
					continue;
					IL_0031:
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
						goto __obf_state_303_default;
			__obf_state_303_default:
				if (((DirCSGetListReq)(this)).ListBegin != 0)
				{
					goto __obf_state_303_2;
				}
				goto IL_014d;
			__obf_state_303_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetListReq)(this)).ListBegin));
				goto IL_014d;
			__obf_state_303_4:
				if (_unknownFields != null)
				{
					goto __obf_state_303_3;
				}
				return;
			__obf_state_303_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DirCSGetListReq)(this)).ClientVersion));
				goto IL_004b;
			__obf_state_303_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DirCSGetListReq)(this)).ZoneNum));
				goto IL_0096;
			__obf_state_303_5:
				if (((DirCSGetListReq)(this)).ClientVersion != 0)
				{
					goto __obf_state_303_6;
				}
				goto IL_004b;
			__obf_state_303_1:
				if (((DirCSGetListReq)(this)).ZoneNum != 0)
				{
					goto __obf_state_303_7;
				}
				goto IL_0096;
			__obf_state_303_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0096:
				goto __obf_state_303_5;
			IL_004b:
				goto __obf_state_303_4;
			IL_014d:
				goto __obf_state_303_1;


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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((DirCSGetListReq)(this)).ZoneNum));
					goto IL_014e;
				default:
					num2 = 0;
					if (((DirCSGetListReq)(this)).ListBegin != 0)
					{
						num = 4;
						continue;
					}
					goto IL_016f;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					if (((DirCSGetListReq)(this)).ZoneNum != 0)
					{
						num = 3;
						continue;
					}
					goto IL_014e;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((DirCSGetListReq)(this)).ListBegin))));
					goto IL_016f;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((DirCSGetListReq)(this)).ClientVersion));
					goto IL_0096;
				case 2:
					{
						if (((DirCSGetListReq)(this)).ClientVersion != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0096;
					}
					IL_014e:
					num = 2;
					continue;
					IL_0096:
					num = 6;
					continue;
					IL_016f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSGetListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_304_default;
			__obf_state_304_6:
				if (((DirCSGetListReq)(other)).ZoneNum != 0)
				{
					goto __obf_state_304_0;
				}
				goto IL_006f;
			__obf_state_304_2:
				((DirCSGetListReq)(this)).ClientVersion = (((DirCSGetListReq)(other)).ClientVersion);
				goto IL_0077;
			__obf_state_304_3:
				if (((DirCSGetListReq)(other)).ClientVersion != 0)
				{
					goto __obf_state_304_2;
				}
				goto IL_0077;
			__obf_state_304_default:
				if (((DirCSGetListReq)(other)).ListBegin != 0)
				{
					goto __obf_state_304_4;
				}
				goto IL_00e3;
			__obf_state_304_0:
				((DirCSGetListReq)(this)).ZoneNum = (((DirCSGetListReq)(other)).ZoneNum);
				goto IL_006f;
			__obf_state_304_4:
				((DirCSGetListReq)(this)).ListBegin = (((DirCSGetListReq)(other)).ListBegin);
				goto IL_00e3;
			__obf_state_304_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e3:
				goto __obf_state_304_6;
			IL_006f:
				goto __obf_state_304_3;
			IL_0077:
				goto __obf_state_304_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					case 4:
						((DirCSGetListReq)(this)).ClientVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 7:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					case 5:
						((DirCSGetListReq)(this)).ListBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 4);
						continue;
					case 3:
						((DirCSGetListReq)(this)).ZoneNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}

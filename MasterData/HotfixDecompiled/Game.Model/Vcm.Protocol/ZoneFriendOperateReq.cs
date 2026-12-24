namespace Vcm.Protocol
{
	public sealed class ZoneFriendOperateReq : IMessage<ZoneFriendOperateReq>, IMessage, IEquatable<ZoneFriendOperateReq>, IDeepCloneable<ZoneFriendOperateReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFriendOperateReq> _parser = new MessageParser<ZoneFriendOperateReq>(() => new ZoneFriendOperateReq());

		private UnknownFieldSet _unknownFields;

		public const int OptTypeFieldNumber = 1;

		private int optType_;

		public const int GidFieldNumber = 2;

		private ulong gid_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendOperateReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleFriendReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendOperateReq.Descriptor;

		[DebuggerNonUserCode]
		public int OptType
		{
			get
			{
				return optType_;
			}
			set
			{
				optType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendOperateReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendOperateReq(ZoneFriendOperateReq other)
			: this()
		{
			optType_ = other.optType_;
			gid_ = other.gid_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFriendOperateReq Clone()
		{
			return new ZoneFriendOperateReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendOperateReq)(this)).Equals((ZoneFriendOperateReq)(other as ZoneFriendOperateReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendOperateReq other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneFriendOperateReq)(this)).Gid != ((ZoneFriendOperateReq)(other)).Gid) ? 6 : 3);
					break;
				case 5:
					num = ((((ZoneFriendOperateReq)(this)).OptType != ((ZoneFriendOperateReq)(other)).OptType) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 4:
					if (((ZoneFriendOperateReq)(this)).Gid != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneFriendOperateReq)(this)).OptType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneFriendOperateReq)(this)).OptType.GetHashCode()));
					goto IL_003d;
				case 5:
					num2 ^= ((ZoneFriendOperateReq)(this)).Gid.GetHashCode();
					goto IL_0026;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0026:
					num = 3;
					continue;
					IL_003d:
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
						goto __obf_state_880_default;
			__obf_state_880_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneFriendOperateReq)(this)).Gid));
				goto IL_0056;
			__obf_state_880_default:
				if (((ZoneFriendOperateReq)(this)).OptType != 0)
				{
					goto __obf_state_880_2;
				}
				goto IL_0095;
			__obf_state_880_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFriendOperateReq)(this)).OptType));
				goto IL_0095;
			__obf_state_880_1:
				if (_unknownFields != null)
				{
					goto __obf_state_880_5;
				}
				return;
			__obf_state_880_3:
				if (((ZoneFriendOperateReq)(this)).Gid != 0L)
				{
					goto __obf_state_880_0;
				}
				goto IL_0056;
			__obf_state_880_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0095:
				goto __obf_state_880_3;
			IL_0056:
				goto __obf_state_880_1;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneFriendOperateReq)(this)).OptType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFriendOperateReq)(this)).OptType));
					goto IL_0026;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeUInt64Size((((ZoneFriendOperateReq)(this)).Gid))))));
					goto IL_003e;
				case 3:
					if (((ZoneFriendOperateReq)(this)).Gid != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_003e;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0026:
					num = 3;
					continue;
					IL_003e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendOperateReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_881_default;
			__obf_state_881_4:
				((ZoneFriendOperateReq)(this)).OptType = (((ZoneFriendOperateReq)(other)).OptType);
				goto IL_0027;
			__obf_state_881_2:
				((ZoneFriendOperateReq)(this)).Gid = (((ZoneFriendOperateReq)(other)).Gid);
				goto IL_007d;
			__obf_state_881_3:
				if (((ZoneFriendOperateReq)(other)).Gid != 0L)
				{
					goto __obf_state_881_2;
				}
				goto IL_007d;
			__obf_state_881_default:
				if (((ZoneFriendOperateReq)(other)).OptType != 0)
				{
					goto __obf_state_881_4;
				}
				goto IL_0027;
			__obf_state_881_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_881_3;
			IL_007d:
				goto __obf_state_881_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneFriendOperateReq)(this)).OptType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneFriendOperateReq)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}

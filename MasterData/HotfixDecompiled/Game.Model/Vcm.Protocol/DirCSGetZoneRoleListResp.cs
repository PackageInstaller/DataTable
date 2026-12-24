namespace Vcm.Protocol
{
	public sealed class DirCSGetZoneRoleListResp : IMessage<DirCSGetZoneRoleListResp>, IMessage, IEquatable<DirCSGetZoneRoleListResp>, IDeepCloneable<DirCSGetZoneRoleListResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSGetZoneRoleListResp> _parser = new MessageParser<DirCSGetZoneRoleListResp>(() => new DirCSGetZoneRoleListResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSGetZoneRoleListResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSGetZoneRoleListResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetZoneRoleListResp()
		{
		}

		[DebuggerNonUserCode]
		public DirCSGetZoneRoleListResp(DirCSGetZoneRoleListResp other)
		{
			int num = 2;
			DirCSGetZoneRoleListResp dirCSGetZoneRoleListResp3 = default;
			DirCSGetZoneRoleListResp dirCSGetZoneRoleListResp = default;
			object obj = default;
			while (true)
			{
				DirCSGetZoneRoleListResp dirCSGetZoneRoleListResp2;
				object obj2;
				switch (num)
				{
				case 3:
					dirCSGetZoneRoleListResp2 = dirCSGetZoneRoleListResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					dirCSGetZoneRoleListResp2 = dirCSGetZoneRoleListResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						dirCSGetZoneRoleListResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dirCSGetZoneRoleListResp = dirCSGetZoneRoleListResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					dirCSGetZoneRoleListResp3 = this;
					num = 3;
				}
				else
				{
					dirCSGetZoneRoleListResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSGetZoneRoleListResp Clone()
		{
			return new DirCSGetZoneRoleListResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSGetZoneRoleListResp)(this)).Equals((DirCSGetZoneRoleListResp)(other as DirCSGetZoneRoleListResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSGetZoneRoleListResp other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((DirCSGetZoneRoleListResp)(this)).RetInfo, ((DirCSGetZoneRoleListResp)(other)).RetInfo) ? 4 : 5);
					break;
				default:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0038;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((DirCSGetZoneRoleListResp)(this)).RetInfo.GetHashCode()));
						goto IL_0038;
					}
					IL_0038:
					num = 0;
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
						goto __obf_state_316_default;
			__obf_state_316_0:
				if (_unknownFields != null)
				{
					goto __obf_state_316_1;
				}
				return;
			__obf_state_316_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSGetZoneRoleListResp)(this)).RetInfo));
				goto IL_0071;
			__obf_state_316_default:
				if (retInfo_ != null)
				{
					goto __obf_state_316_3;
				}
				goto IL_0071;
			__obf_state_316_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0071:
				goto __obf_state_316_0;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a3;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSGetZoneRoleListResp)(this)).RetInfo))));
					goto IL_00a3;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00a3:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSGetZoneRoleListResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_317_default;
			__obf_state_317_2:
				((DirCSGetZoneRoleListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_002c;
			__obf_state_317_0:
				if (retInfo_ == null)
				{
					goto __obf_state_317_2;
				}
				goto IL_002c;
			__obf_state_317_3:
				((RetInfo)(((DirCSGetZoneRoleListResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSGetZoneRoleListResp)(other)).RetInfo));
				goto IL_005b;
			__obf_state_317_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_317_0;
				}
				goto IL_005b;
			__obf_state_317_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005b:
				goto __obf_state_317_1;
			IL_002c:
				goto __obf_state_317_3;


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
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_002b;
					case 1:
						((DirCSGetZoneRoleListResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_002b;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSGetZoneRoleListResp)(this)).RetInfo));
						break;
					default:
						{
							num = ((num2 == (uint)(10)) ? 2 : 5);
							continue;
						}
						IL_002b:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

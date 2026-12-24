namespace Vcm.Protocol
{
	public sealed class DirCSOssLogResp : IMessage<DirCSOssLogResp>, IMessage, IEquatable<DirCSOssLogResp>, IDeepCloneable<DirCSOssLogResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSOssLogResp> _parser = new MessageParser<DirCSOssLogResp>(() => new DirCSOssLogResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSOssLogResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSOssLogResp.Descriptor;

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
		public DirCSOssLogResp()
		{
		}

		[DebuggerNonUserCode]
		public DirCSOssLogResp(DirCSOssLogResp other)
		{
			int num = 2;
			DirCSOssLogResp dirCSOssLogResp3 = default;
			DirCSOssLogResp dirCSOssLogResp = default;
			object obj = default;
			while (true)
			{
				DirCSOssLogResp dirCSOssLogResp2;
				object obj2;
				switch (num)
				{
				case 3:
					dirCSOssLogResp2 = dirCSOssLogResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					dirCSOssLogResp2 = dirCSOssLogResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						dirCSOssLogResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dirCSOssLogResp = dirCSOssLogResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					dirCSOssLogResp3 = this;
					num = 3;
				}
				else
				{
					dirCSOssLogResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSOssLogResp Clone()
		{
			return new DirCSOssLogResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSOssLogResp)(this)).Equals((DirCSOssLogResp)(other as DirCSOssLogResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSOssLogResp other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((DirCSOssLogResp)(this)).RetInfo, ((DirCSOssLogResp)(other)).RetInfo)) ? 5 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				case 3:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 0:
					num2 = ExprUtility.Xor((num2), (((DirCSOssLogResp)(this)).RetInfo.GetHashCode()));
					goto IL_003d;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_003d:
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
						goto __obf_state_320_default;
			__obf_state_320_default:
				if (retInfo_ != null)
				{
					goto __obf_state_320_0;
				}
				goto IL_0066;
			__obf_state_320_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSOssLogResp)(this)).RetInfo));
				goto IL_0066;
			__obf_state_320_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_320_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_320_1;
					}
					return;
				}
			IL_0066:
				goto __obf_state_320_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSOssLogResp)(this)).RetInfo));
					goto IL_0026;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0026;
					}
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSOssLogResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_321_default;
			__obf_state_321_0:
				((DirCSOssLogResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0052;
			__obf_state_321_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_321_2;
				}
				goto IL_0067;
			__obf_state_321_2:
				if (retInfo_ == null)
				{
					goto __obf_state_321_0;
				}
				goto IL_0052;
			__obf_state_321_3:
				((RetInfo)(((DirCSOssLogResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSOssLogResp)(other)).RetInfo));
				goto IL_0067;
			__obf_state_321_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0052:
				goto __obf_state_321_3;
			IL_0067:
				goto __obf_state_321_4;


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
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0066;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSOssLogResp)(this)).RetInfo));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((DirCSOssLogResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0066;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0066:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

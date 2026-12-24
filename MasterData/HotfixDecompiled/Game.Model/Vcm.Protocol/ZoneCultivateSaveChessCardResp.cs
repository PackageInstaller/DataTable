namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSaveChessCardResp : IMessage<ZoneCultivateSaveChessCardResp>, IMessage, IEquatable<ZoneCultivateSaveChessCardResp>, IDeepCloneable<ZoneCultivateSaveChessCardResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSaveChessCardResp> _parser = new MessageParser<ZoneCultivateSaveChessCardResp>(() => new ZoneCultivateSaveChessCardResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ScriptStateFieldNumber = 2;

		private int scriptState_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSaveChessCardResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[140];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSaveChessCardResp.Descriptor;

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
		public int ScriptState
		{
			get
			{
				return scriptState_;
			}
			set
			{
				scriptState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardResp(ZoneCultivateSaveChessCardResp other)
		{
			int num = 3;
			ZoneCultivateSaveChessCardResp zoneCultivateSaveChessCardResp3 = default;
			ZoneCultivateSaveChessCardResp zoneCultivateSaveChessCardResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateSaveChessCardResp zoneCultivateSaveChessCardResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateSaveChessCardResp2 = zoneCultivateSaveChessCardResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneCultivateSaveChessCardResp2 = zoneCultivateSaveChessCardResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateSaveChessCardResp.retInfo_ = (RetInfo)obj;
						scriptState_ = other.scriptState_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateSaveChessCardResp = zoneCultivateSaveChessCardResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateSaveChessCardResp3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateSaveChessCardResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardResp Clone()
		{
			return new ZoneCultivateSaveChessCardResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSaveChessCardResp)(this)).Equals((ZoneCultivateSaveChessCardResp)(other as ZoneCultivateSaveChessCardResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSaveChessCardResp other)
		{
			int num = ((other != null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (object.Equals(((ZoneCultivateSaveChessCardResp)(this)).RetInfo, ((ZoneCultivateSaveChessCardResp)(other)).RetInfo) ? 2 : 7);
					break;
				case 0:
					return (byte)(1) != 0;
				case 6:
					num = ((other == this) ? 0 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateSaveChessCardResp)(this)).ScriptState == ((ZoneCultivateSaveChessCardResp)(other)).ScriptState) ? 4 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((ZoneCultivateSaveChessCardResp)(this)).ScriptState.GetHashCode();
					goto IL_0036;
				case 4:
					if (((ZoneCultivateSaveChessCardResp)(this)).ScriptState != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((ZoneCultivateSaveChessCardResp)(this)).RetInfo.GetHashCode();
						goto IL_0026;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0036:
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
						goto __obf_state_815_default;
			__obf_state_815_0:
				if (_unknownFields != null)
				{
					goto __obf_state_815_5;
				}
				return;
			__obf_state_815_3:
				if (((ZoneCultivateSaveChessCardResp)(this)).ScriptState != 0)
				{
					goto __obf_state_815_4;
				}
				goto IL_0039;
			__obf_state_815_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_815_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateSaveChessCardResp)(this)).RetInfo));
				goto IL_0029;
			__obf_state_815_default:
				if (retInfo_ != null)
				{
					goto __obf_state_815_2;
				}
				goto IL_0029;
			__obf_state_815_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSaveChessCardResp)(this)).ScriptState));
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_815_0;
			IL_0029:
				goto __obf_state_815_3;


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
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateSaveChessCardResp)(this)).RetInfo))));
					goto IL_00c6;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateSaveChessCardResp)(this)).ScriptState))));
					goto IL_00bb;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00c6;
				case 3:
					if (((ZoneCultivateSaveChessCardResp)(this)).ScriptState != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bb;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00c6:
					num = 3;
					continue;
					IL_00bb:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSaveChessCardResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_816_default;
			__obf_state_816_4:
				((ZoneCultivateSaveChessCardResp)(this)).ScriptState = (((ZoneCultivateSaveChessCardResp)(other)).ScriptState);
				goto IL_00cd;
			__obf_state_816_1:
				if (((ZoneCultivateSaveChessCardResp)(other)).ScriptState != 0)
				{
					goto __obf_state_816_4;
				}
				goto IL_00cd;
			__obf_state_816_0:
				((RetInfo)(((ZoneCultivateSaveChessCardResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateSaveChessCardResp)(other)).RetInfo));
				goto IL_00bd;
			__obf_state_816_2:
				((ZoneCultivateSaveChessCardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00e3;
			__obf_state_816_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_816_5;
				}
				goto IL_00bd;
			__obf_state_816_5:
				if (retInfo_ == null)
				{
					goto __obf_state_816_2;
				}
				goto IL_00e3;
			__obf_state_816_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cd:
				goto __obf_state_816_3;
			IL_00e3:
				goto __obf_state_816_0;
			IL_00bd:
				goto __obf_state_816_1;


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
					case 0:
						((ZoneCultivateSaveChessCardResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0108;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 6:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0108;
					case 7:
						((ZoneCultivateSaveChessCardResp)(this)).ScriptState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateSaveChessCardResp)(this)).RetInfo));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)16) ? 7 : 1);
						continue;
					default:
						{
							num = ((num2 != (uint)(10)) ? 5 : 6);
							continue;
						}
						IL_0108:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

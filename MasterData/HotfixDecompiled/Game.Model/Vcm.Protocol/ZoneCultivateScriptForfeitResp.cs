namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptForfeitResp : IMessage<ZoneCultivateScriptForfeitResp>, IMessage, IEquatable<ZoneCultivateScriptForfeitResp>, IDeepCloneable<ZoneCultivateScriptForfeitResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptForfeitResp> _parser = new MessageParser<ZoneCultivateScriptForfeitResp>(() => new ZoneCultivateScriptForfeitResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ScriptStateFieldNumber = 2;

		private int scriptState_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptForfeitResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[142];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptForfeitResp.Descriptor;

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
		public ZoneCultivateScriptForfeitResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptForfeitResp(ZoneCultivateScriptForfeitResp other)
		{
			int num = 1;
			ZoneCultivateScriptForfeitResp zoneCultivateScriptForfeitResp3 = default;
			ZoneCultivateScriptForfeitResp zoneCultivateScriptForfeitResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateScriptForfeitResp zoneCultivateScriptForfeitResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateScriptForfeitResp2 = zoneCultivateScriptForfeitResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneCultivateScriptForfeitResp2 = zoneCultivateScriptForfeitResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCultivateScriptForfeitResp.retInfo_ = (RetInfo)obj;
						scriptState_ = other.scriptState_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateScriptForfeitResp = zoneCultivateScriptForfeitResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateScriptForfeitResp3 = this;
					num = 2;
				}
				else
				{
					zoneCultivateScriptForfeitResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptForfeitResp Clone()
		{
			return new ZoneCultivateScriptForfeitResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptForfeitResp)(this)).Equals((ZoneCultivateScriptForfeitResp)(other as ZoneCultivateScriptForfeitResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptForfeitResp other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateScriptForfeitResp)(this)).ScriptState == ((ZoneCultivateScriptForfeitResp)(other)).ScriptState) ? 3 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 5 : 4);
					break;
				case 4:
					num = (object.Equals(((ZoneCultivateScriptForfeitResp)(this)).RetInfo, ((ZoneCultivateScriptForfeitResp)(other)).RetInfo) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((ZoneCultivateScriptForfeitResp)(this)).RetInfo.GetHashCode();
					goto IL_0096;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 4:
					num2 ^= ((ZoneCultivateScriptForfeitResp)(this)).ScriptState.GetHashCode();
					goto IL_00c0;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						if (((ZoneCultivateScriptForfeitResp)(this)).ScriptState != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00c0;
					}
					IL_0096:
					num = 1;
					continue;
					IL_00c0:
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
						goto __obf_state_819_default;
			__obf_state_819_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptForfeitResp)(this)).RetInfo));
				goto IL_00f2;
			__obf_state_819_default:
				if (retInfo_ != null)
				{
					goto __obf_state_819_4;
				}
				goto IL_00f2;
			__obf_state_819_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_819_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptForfeitResp)(this)).ScriptState));
				goto IL_0026;
			__obf_state_819_1:
				if (((ZoneCultivateScriptForfeitResp)(this)).ScriptState != 0)
				{
					goto __obf_state_819_3;
				}
				goto IL_0026;
			__obf_state_819_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_819_2;
					}
					return;
				}
			IL_00f2:
				goto __obf_state_819_1;
			IL_0026:
				goto __obf_state_819_5;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (((ZoneCultivateScriptForfeitResp)(this)).ScriptState != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005a;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00f3;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptForfeitResp)(this)).ScriptState));
					goto IL_005a;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptForfeitResp)(this)).RetInfo));
						goto IL_00f3;
					}
					IL_005a:
					num = 5;
					continue;
					IL_00f3:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptForfeitResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_820_default;
			__obf_state_820_6:
				((ZoneCultivateScriptForfeitResp)(this)).ScriptState = (((ZoneCultivateScriptForfeitResp)(other)).ScriptState);
				goto IL_0061;
			__obf_state_820_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_820_0;
				}
				goto IL_0069;
			__obf_state_820_0:
				if (retInfo_ == null)
				{
					goto __obf_state_820_5;
				}
				goto IL_0059;
			__obf_state_820_5:
				((ZoneCultivateScriptForfeitResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0059;
			__obf_state_820_2:
				if (((ZoneCultivateScriptForfeitResp)(other)).ScriptState != 0)
				{
					goto __obf_state_820_6;
				}
				goto IL_0061;
			__obf_state_820_3:
				((RetInfo)(((ZoneCultivateScriptForfeitResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateScriptForfeitResp)(other)).RetInfo));
				goto IL_0069;
			__obf_state_820_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_820_2;
			IL_0059:
				goto __obf_state_820_3;
			IL_0061:
				goto __obf_state_820_4;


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
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptForfeitResp)(this)).RetInfo));
						break;
					case 3:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00b8;
					case 0:
						((ZoneCultivateScriptForfeitResp)(this)).ScriptState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						((ZoneCultivateScriptForfeitResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b8;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 == (uint)(10)) ? 3 : 7);
							continue;
						}
						IL_00b8:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

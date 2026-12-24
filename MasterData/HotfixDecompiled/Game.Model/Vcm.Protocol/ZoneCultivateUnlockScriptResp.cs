namespace Vcm.Protocol
{
	public sealed class ZoneCultivateUnlockScriptResp : IMessage<ZoneCultivateUnlockScriptResp>, IMessage, IEquatable<ZoneCultivateUnlockScriptResp>, IDeepCloneable<ZoneCultivateUnlockScriptResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateUnlockScriptResp> _parser = new MessageParser<ZoneCultivateUnlockScriptResp>(() => new ZoneCultivateUnlockScriptResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ScriptIdFieldNumber = 2;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateUnlockScriptResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[152];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateUnlockScriptResp.Descriptor;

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
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUnlockScriptResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUnlockScriptResp(ZoneCultivateUnlockScriptResp other)
		{
			int num = 2;
			ZoneCultivateUnlockScriptResp zoneCultivateUnlockScriptResp3 = default;
			ZoneCultivateUnlockScriptResp zoneCultivateUnlockScriptResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateUnlockScriptResp zoneCultivateUnlockScriptResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneCultivateUnlockScriptResp2 = zoneCultivateUnlockScriptResp3;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneCultivateUnlockScriptResp2 = zoneCultivateUnlockScriptResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneCultivateUnlockScriptResp.retInfo_ = (RetInfo)obj;
						scriptId_ = other.scriptId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateUnlockScriptResp = zoneCultivateUnlockScriptResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateUnlockScriptResp3 = this;
					num = 0;
				}
				else
				{
					zoneCultivateUnlockScriptResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateUnlockScriptResp Clone()
		{
			return new ZoneCultivateUnlockScriptResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateUnlockScriptResp)(this)).Equals((ZoneCultivateUnlockScriptResp)(other as ZoneCultivateUnlockScriptResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateUnlockScriptResp other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!object.Equals(((ZoneCultivateUnlockScriptResp)(this)).RetInfo, ((ZoneCultivateUnlockScriptResp)(other)).RetInfo)) ? 0 : 7);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneCultivateUnlockScriptResp)(this)).ScriptId != ((ZoneCultivateUnlockScriptResp)(other)).ScriptId) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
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
				case 4:
					if (((ZoneCultivateUnlockScriptResp)(this)).ScriptId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0091;
				case 2:
					num2 ^= ((ZoneCultivateUnlockScriptResp)(this)).RetInfo.GetHashCode();
					goto IL_0086;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateUnlockScriptResp)(this)).ScriptId.GetHashCode()));
					goto IL_0091;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0086;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0091:
					num = 3;
					continue;
					IL_0086:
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
						goto __obf_state_835_default;
			__obf_state_835_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_835_3:
				if (((ZoneCultivateUnlockScriptResp)(this)).ScriptId != 0)
				{
					goto __obf_state_835_5;
				}
				goto IL_004f;
			__obf_state_835_0:
				if (_unknownFields != null)
				{
					goto __obf_state_835_1;
				}
				return;
			__obf_state_835_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateUnlockScriptResp)(this)).ScriptId));
				goto IL_004f;
			__obf_state_835_default:
				if (retInfo_ != null)
				{
					goto __obf_state_835_4;
				}
				goto IL_0047;
			__obf_state_835_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateUnlockScriptResp)(this)).RetInfo));
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_835_3;
			IL_004f:
				goto __obf_state_835_0;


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
					if (((ZoneCultivateUnlockScriptResp)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0029;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateUnlockScriptResp)(this)).RetInfo))));
					goto IL_0058;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateUnlockScriptResp)(this)).ScriptId));
					goto IL_0029;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0058:
					num = 3;
					continue;
					IL_0029:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateUnlockScriptResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_836_default;
			__obf_state_836_0:
				if (retInfo_ == null)
				{
					goto __obf_state_836_2;
				}
				goto IL_0051;
			__obf_state_836_2:
				((ZoneCultivateUnlockScriptResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0051;
			__obf_state_836_6:
				((RetInfo)(((ZoneCultivateUnlockScriptResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateUnlockScriptResp)(other)).RetInfo));
				goto IL_002f;
			__obf_state_836_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_836_0;
				}
				goto IL_002f;
			__obf_state_836_1:
				((ZoneCultivateUnlockScriptResp)(this)).ScriptId = (((ZoneCultivateUnlockScriptResp)(other)).ScriptId);
				goto IL_0049;
			__obf_state_836_5:
				if (((ZoneCultivateUnlockScriptResp)(other)).ScriptId != 0)
				{
					goto __obf_state_836_1;
				}
				goto IL_0049;
			__obf_state_836_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_836_3;
			IL_0051:
				goto __obf_state_836_6;
			IL_002f:
				goto __obf_state_836_5;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)(10)) ? 2 : 4);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 7:
						((ZoneCultivateUnlockScriptResp)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneCultivateUnlockScriptResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_010e;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateUnlockScriptResp)(this)).RetInfo));
						break;
					case 4:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_010e;
					case 2:
						num = ((num2 == (uint)16) ? 7 : 6);
						continue;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_010e:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

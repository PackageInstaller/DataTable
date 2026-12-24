namespace Vcm.Protocol
{
	public sealed class ClientValidResp : IMessage<ClientValidResp>, IMessage, IEquatable<ClientValidResp>, IDeepCloneable<ClientValidResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ClientValidResp> _parser = new MessageParser<ClientValidResp>(() => new ClientValidResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ResultFieldNumber = 2;

		private ClientValidResult result_;

		public const int SettingFieldNumber = 3;

		private ClientValidSetting setting_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidResp.Descriptor;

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
		public ClientValidResult Result
		{
			get
			{
				return result_;
			}
			set
			{
				result_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidSetting Setting
		{
			get
			{
				return setting_;
			}
			set
			{
				setting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidResp()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidResp(ClientValidResp other)
		{
			int num = 5;
			ClientValidResp clientValidResp9 = default;
			ClientValidResp clientValidResp3 = default;
			ClientValidResp clientValidResp5 = default;
			ClientValidResp clientValidResp7 = default;
			object obj5 = default;
			ClientValidResp clientValidResp6 = default;
			object obj4 = default;
			ClientValidResp clientValidResp = default;
			object obj = default;
			while (true)
			{
				ClientValidResp clientValidResp2;
				object obj2;
				ClientValidResp clientValidResp8;
				object obj6;
				ClientValidResp clientValidResp4;
				object obj3;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						clientValidResp9 = this;
						num = 7;
					}
					else
					{
						clientValidResp9 = this;
						num = 3;
					}
					break;
				case 1:
					clientValidResp2 = clientValidResp3;
					obj2 = null;
					goto IL_012c;
				case 7:
					clientValidResp8 = clientValidResp9;
					obj6 = null;
					goto IL_00dc;
				case 3:
					clientValidResp8 = clientValidResp9;
					obj6 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00dc;
				case 0:
					clientValidResp4 = clientValidResp5;
					obj3 = ((ClientValidResult)(other.result_)).Clone();
					goto IL_0103;
				case 2:
					clientValidResp7.retInfo_ = (RetInfo)obj5;
					if (other.result_ == null)
					{
						clientValidResp5 = this;
						num = 9;
					}
					else
					{
						clientValidResp5 = this;
						num = 0;
					}
					break;
				case 4:
					clientValidResp6.result_ = (ClientValidResult)obj4;
					if (other.setting_ == null)
					{
						clientValidResp3 = this;
						num = 1;
					}
					else
					{
						clientValidResp3 = this;
						num = 8;
					}
					break;
				case 9:
					clientValidResp4 = clientValidResp5;
					obj3 = null;
					goto IL_0103;
				case 8:
					clientValidResp2 = clientValidResp3;
					obj2 = ((ClientValidSetting)(other.setting_)).Clone();
					goto IL_012c;
				case 6:
					{
						clientValidResp.setting_ = (ClientValidSetting)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00dc:
					obj5 = obj6;
					clientValidResp7 = clientValidResp8;
					num = 2;
					break;
					IL_012c:
					obj = obj2;
					clientValidResp = clientValidResp2;
					num = 6;
					break;
					IL_0103:
					obj4 = obj3;
					clientValidResp6 = clientValidResp4;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ClientValidResp Clone()
		{
			return new ClientValidResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidResp)(this)).Equals((ClientValidResp)(other as ClientValidResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidResp other)
		{
			int num = ((other == null) ? 6 : 9);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ClientValidResp)(this)).RetInfo, ((ClientValidResp)(other)).RetInfo) ? 1 : 5);
					break;
				case 7:
					num = ((!object.Equals(((ClientValidResp)(this)).Setting, ((ClientValidResp)(other)).Setting)) ? 8 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (object.Equals(((ClientValidResp)(this)).Result, ((ClientValidResp)(other)).Result) ? 7 : 0);
					break;
				case 9:
					num = ((other == this) ? 3 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ClientValidResp)(this)).RetInfo.GetHashCode();
					goto IL_00d2;
				case 1:
					num2 ^= ((ClientValidResp)(this)).Result.GetHashCode();
					goto IL_00b2;
				case 6:
					if (result_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00b2;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00d2;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (setting_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_009d;
				case 7:
					num2 ^= ((ClientValidResp)(this)).Setting.GetHashCode();
					goto IL_009d;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_009d:
					num = 5;
					continue;
					IL_00b2:
					num = 2;
					continue;
					IL_00d2:
					num = 6;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidResp)(this)).Setting));
					goto IL_006d;
				default:
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 2:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidResp)(this)).Result));
					break;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidResp)(this)).RetInfo));
					goto IL_002e;
				case 3:
					if (setting_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_006d;
				case 0:
					{
						if (result_ != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_006d:
					num = 2;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidResp)(this)).Result))))));
					goto IL_00d5;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidResp)(this)).Setting))))));
					goto IL_0182;
				case 2:
					if (setting_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0182;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (result_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00d5;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00ea;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidResp)(this)).RetInfo))));
					goto IL_00ea;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00ea:
					num = 6;
					continue;
					IL_0182:
					num = 0;
					continue;
					IL_00d5:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_29_default;
			__obf_state_29_8:
				((RetInfo)(((ClientValidResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ClientValidResp)(other)).RetInfo));
				goto IL_01be;
			__obf_state_29_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_29_7;
				}
				goto IL_01be;
			__obf_state_29_5:
				((ClientValidResp)(this)).Setting = (ClientValidSetting)(new ClientValidSetting());
				goto IL_00a2;
			__obf_state_29_10:
				if (other.result_ != null)
				{
					goto __obf_state_29_3;
				}
				goto IL_0111;
			__obf_state_29_7:
				if (retInfo_ == null)
				{
					goto __obf_state_29_6;
				}
				goto IL_0047;
			__obf_state_29_9:
				((ClientValidSetting)(((ClientValidResp)(this)).Setting)).MergeFrom((ClientValidSetting)(((ClientValidResp)(other)).Setting));
				goto IL_0106;
			__obf_state_29_0:
				if (other.setting_ != null)
				{
					goto __obf_state_29_12;
				}
				goto IL_0106;
			__obf_state_29_3:
				if (result_ == null)
				{
					goto __obf_state_29_11;
				}
				goto IL_0165;
			__obf_state_29_11:
				((ClientValidResp)(this)).Result = (ClientValidResult)(new ClientValidResult());
				goto IL_0165;
			__obf_state_29_1:
				((ClientValidResult)(((ClientValidResp)(this)).Result)).MergeFrom((ClientValidResult)(((ClientValidResp)(other)).Result));
				goto IL_0111;
			__obf_state_29_6:
				((ClientValidResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0047;
			__obf_state_29_12:
				if (setting_ == null)
				{
					goto __obf_state_29_5;
				}
				goto IL_00a2;
			__obf_state_29_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a2:
				goto __obf_state_29_9;
			IL_0165:
				goto __obf_state_29_1;
			IL_0106:
				goto __obf_state_29_2;
			IL_01be:
				goto __obf_state_29_10;
			IL_0047:
				goto __obf_state_29_8;
			IL_0111:
				goto __obf_state_29_0;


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
					case 2:
						((ClientValidResp)(this)).Result = (ClientValidResult)(new ClientValidResult());
						goto IL_008b;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidResp)(this)).Result));
						break;
					case 0:
						if (setting_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0150;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ClientValidResp)(this)).Setting = (ClientValidSetting)(new ClientValidSetting());
						goto IL_0150;
					case 13:
						if (result_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_008b;
					case 1:
						num = ((num2 != (uint)(26)) ? 12 : 0);
						continue;
					case 8:
						num = ((num2 != (uint)18) ? 1 : 13);
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidResp)(this)).Setting));
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidResp)(this)).RetInfo));
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 9 : 8);
						continue;
					case 6:
						((ClientValidResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00df;
					case 9:
						{
							if (retInfo_ == null)
							{
								num = 6;
								continue;
							}
							goto IL_00df;
						}
						IL_00df:
						num = 7;
						continue;
						IL_008b:
						num = 11;
						continue;
						IL_0150:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneFightPveFightPatchConfigResp : IMessage<ZoneFightPveFightPatchConfigResp>, IMessage, IEquatable<ZoneFightPveFightPatchConfigResp>, IDeepCloneable<ZoneFightPveFightPatchConfigResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveFightPatchConfigResp> _parser = new MessageParser<ZoneFightPveFightPatchConfigResp>(() => new ZoneFightPveFightPatchConfigResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int InfoFieldNumber = 2;

		private FightPatchConfigInfoMsg info_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveFightPatchConfigResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveFightPatchConfigResp.Descriptor;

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
		public FightPatchConfigInfoMsg Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightPatchConfigResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightPatchConfigResp(ZoneFightPveFightPatchConfigResp other)
		{
			int num = 2;
			ZoneFightPveFightPatchConfigResp zoneFightPveFightPatchConfigResp5 = default;
			ZoneFightPveFightPatchConfigResp zoneFightPveFightPatchConfigResp3 = default;
			ZoneFightPveFightPatchConfigResp zoneFightPveFightPatchConfigResp2 = default;
			object obj2 = default;
			ZoneFightPveFightPatchConfigResp zoneFightPveFightPatchConfigResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveFightPatchConfigResp zoneFightPveFightPatchConfigResp4;
				object obj3;
				ZoneFightPveFightPatchConfigResp zoneFightPveFightPatchConfigResp6;
				object obj4;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveFightPatchConfigResp5 = this;
						num = 0;
					}
					else
					{
						zoneFightPveFightPatchConfigResp5 = this;
						num = 1;
					}
					break;
				case 3:
					zoneFightPveFightPatchConfigResp4 = zoneFightPveFightPatchConfigResp3;
					obj3 = null;
					goto IL_00c4;
				case 0:
					zoneFightPveFightPatchConfigResp6 = zoneFightPveFightPatchConfigResp5;
					obj4 = null;
					goto IL_009d;
				case 1:
					zoneFightPveFightPatchConfigResp6 = zoneFightPveFightPatchConfigResp5;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 4:
					zoneFightPveFightPatchConfigResp4 = zoneFightPveFightPatchConfigResp3;
					obj3 = ((FightPatchConfigInfoMsg)(other.info_)).Clone();
					goto IL_00c4;
				case 5:
					zoneFightPveFightPatchConfigResp2.retInfo_ = (RetInfo)obj2;
					if (other.info_ == null)
					{
						zoneFightPveFightPatchConfigResp3 = this;
						num = 3;
					}
					else
					{
						zoneFightPveFightPatchConfigResp3 = this;
						num = 4;
					}
					break;
				case 6:
					{
						zoneFightPveFightPatchConfigResp.info_ = (FightPatchConfigInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj3;
					zoneFightPveFightPatchConfigResp = zoneFightPveFightPatchConfigResp4;
					num = 6;
					break;
					IL_009d:
					obj2 = obj4;
					zoneFightPveFightPatchConfigResp2 = zoneFightPveFightPatchConfigResp6;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveFightPatchConfigResp Clone()
		{
			return new ZoneFightPveFightPatchConfigResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveFightPatchConfigResp)(this)).Equals((ZoneFightPveFightPatchConfigResp)(other as ZoneFightPveFightPatchConfigResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveFightPatchConfigResp other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 7 : 2);
					break;
				case 0:
					num = (object.Equals(((ZoneFightPveFightPatchConfigResp)(this)).Info, ((ZoneFightPveFightPatchConfigResp)(other)).Info) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneFightPveFightPatchConfigResp)(this)).RetInfo, ((ZoneFightPveFightPatchConfigResp)(other)).RetInfo) ? 0 : 1);
					break;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 4:
					if (info_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b9;
				case 3:
					num2 ^= ((ZoneFightPveFightPatchConfigResp)(this)).Info.GetHashCode();
					goto IL_00b9;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneFightPveFightPatchConfigResp)(this)).RetInfo.GetHashCode();
					goto IL_0052;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0052:
					num = 4;
					continue;
					IL_00b9:
					num = 1;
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
						goto __obf_state_1043_default;
			__obf_state_1043_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1043_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightPatchConfigResp)(this)).RetInfo));
				goto IL_00dc;
			__obf_state_1043_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1043_4;
				}
				return;
			__obf_state_1043_0:
				if (info_ != null)
				{
					goto __obf_state_1043_3;
				}
				goto IL_00e7;
			__obf_state_1043_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveFightPatchConfigResp)(this)).Info));
				goto IL_00e7;
			__obf_state_1043_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_1043_1;
					}
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_1043_0;
			IL_00e7:
				goto __obf_state_1043_2;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightPatchConfigResp)(this)).Info))))));
					goto IL_0116;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveFightPatchConfigResp)(this)).RetInfo))))));
					goto IL_0085;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0085;
				case 2:
					{
						if (info_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_0116;
					}
					IL_0116:
					num = 0;
					continue;
					IL_0085:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveFightPatchConfigResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1044_default;
			__obf_state_1044_4:
				((FightPatchConfigInfoMsg)(((ZoneFightPveFightPatchConfigResp)(this)).Info)).MergeFrom((FightPatchConfigInfoMsg)(((ZoneFightPveFightPatchConfigResp)(other)).Info));
				goto IL_009e;
			__obf_state_1044_0:
				if (other.info_ != null)
				{
					goto __obf_state_1044_2;
				}
				goto IL_009e;
			__obf_state_1044_6:
				if (retInfo_ == null)
				{
					goto __obf_state_1044_3;
				}
				goto IL_0080;
			__obf_state_1044_5:
				((ZoneFightPveFightPatchConfigResp)(this)).Info = (FightPatchConfigInfoMsg)(new FightPatchConfigInfoMsg());
				goto IL_0088;
			__obf_state_1044_7:
				((RetInfo)(((ZoneFightPveFightPatchConfigResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveFightPatchConfigResp)(other)).RetInfo));
				goto IL_0093;
			__obf_state_1044_3:
				((ZoneFightPveFightPatchConfigResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0080;
			__obf_state_1044_2:
				if (info_ == null)
				{
					goto __obf_state_1044_5;
				}
				goto IL_0088;
			__obf_state_1044_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1044_6;
				}
				goto IL_0093;
			__obf_state_1044_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009e:
				goto __obf_state_1044_1;
			IL_0093:
				goto __obf_state_1044_0;
			IL_0088:
				goto __obf_state_1044_4;
			IL_0080:
				goto __obf_state_1044_7;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightPatchConfigResp)(this)).RetInfo));
						break;
					case 3:
						((ZoneFightPveFightPatchConfigResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0112;
					default:
						num = ((num2 == (uint)(10)) ? 9 : 1);
						continue;
					case 5:
						((ZoneFightPveFightPatchConfigResp)(this)).Info = (FightPatchConfigInfoMsg)(new FightPatchConfigInfoMsg());
						goto IL_0107;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 7:
						if (info_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0107;
					case 9:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0112;
					case 1:
						num = ((num2 == (uint)18) ? 7 : 2);
						continue;
					case 6:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveFightPatchConfigResp)(this)).Info));
							break;
						}
						IL_0107:
						num = 6;
						continue;
						IL_0112:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}

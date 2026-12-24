namespace Vcm.Protocol
{
	public sealed class ZoneCultivateBattleOpponentTeamResp : IMessage<ZoneCultivateBattleOpponentTeamResp>, IMessage, IEquatable<ZoneCultivateBattleOpponentTeamResp>, IDeepCloneable<ZoneCultivateBattleOpponentTeamResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateBattleOpponentTeamResp> _parser = new MessageParser<ZoneCultivateBattleOpponentTeamResp>(() => new ZoneCultivateBattleOpponentTeamResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ResultInfoFieldNumber = 2;

		private CellBoxTeamInfo resultInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateBattleOpponentTeamResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1372218489), (-1372218429))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateBattleOpponentTeamResp.Descriptor;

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
		public CellBoxTeamInfo ResultInfo
		{
			get
			{
				return resultInfo_;
			}
			set
			{
				resultInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleOpponentTeamResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleOpponentTeamResp(ZoneCultivateBattleOpponentTeamResp other)
		{
			int num = 2;
			ZoneCultivateBattleOpponentTeamResp zoneCultivateBattleOpponentTeamResp5 = default;
			ZoneCultivateBattleOpponentTeamResp zoneCultivateBattleOpponentTeamResp3 = default;
			ZoneCultivateBattleOpponentTeamResp zoneCultivateBattleOpponentTeamResp4 = default;
			object obj3 = default;
			ZoneCultivateBattleOpponentTeamResp zoneCultivateBattleOpponentTeamResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateBattleOpponentTeamResp zoneCultivateBattleOpponentTeamResp6;
				object obj4;
				ZoneCultivateBattleOpponentTeamResp zoneCultivateBattleOpponentTeamResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateBattleOpponentTeamResp6 = zoneCultivateBattleOpponentTeamResp5;
					obj4 = null;
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateBattleOpponentTeamResp3 = this;
						num = 4;
					}
					else
					{
						zoneCultivateBattleOpponentTeamResp3 = this;
						num = 1;
					}
					break;
				case 1:
					zoneCultivateBattleOpponentTeamResp2 = zoneCultivateBattleOpponentTeamResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 6:
					zoneCultivateBattleOpponentTeamResp6 = zoneCultivateBattleOpponentTeamResp5;
					obj4 = ((CellBoxTeamInfo)(other.resultInfo_)).Clone();
					goto IL_00c7;
				case 0:
					zoneCultivateBattleOpponentTeamResp4.retInfo_ = (RetInfo)obj3;
					if (other.resultInfo_ == null)
					{
						zoneCultivateBattleOpponentTeamResp5 = this;
						num = 3;
					}
					else
					{
						zoneCultivateBattleOpponentTeamResp5 = this;
						num = 6;
					}
					break;
				case 4:
					zoneCultivateBattleOpponentTeamResp2 = zoneCultivateBattleOpponentTeamResp3;
					obj2 = null;
					goto IL_00a0;
				case 5:
					{
						zoneCultivateBattleOpponentTeamResp.resultInfo_ = (CellBoxTeamInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj4;
					zoneCultivateBattleOpponentTeamResp = zoneCultivateBattleOpponentTeamResp6;
					num = 5;
					break;
					IL_00a0:
					obj3 = obj2;
					zoneCultivateBattleOpponentTeamResp4 = zoneCultivateBattleOpponentTeamResp2;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleOpponentTeamResp Clone()
		{
			return new ZoneCultivateBattleOpponentTeamResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateBattleOpponentTeamResp)(this)).Equals((ZoneCultivateBattleOpponentTeamResp)(other as ZoneCultivateBattleOpponentTeamResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateBattleOpponentTeamResp other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 6 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo, ((ZoneCultivateBattleOpponentTeamResp)(other)).ResultInfo)) ? 2 : 4);
					break;
				case 6:
					num = ((!object.Equals(((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo, ((ZoneCultivateBattleOpponentTeamResp)(other)).RetInfo)) ? 7 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo.GetHashCode();
					goto IL_009d;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (resultInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_009d;
				case 2:
					num2 ^= ((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo.GetHashCode();
					goto IL_00b8;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00b8;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_009d:
					num = 5;
					continue;
					IL_00b8:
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
						goto __obf_state_714_default;
			__obf_state_714_5:
				if (_unknownFields != null)
				{
					goto __obf_state_714_1;
				}
				return;
			__obf_state_714_2:
				if (resultInfo_ != null)
				{
					goto __obf_state_714_3;
				}
				goto IL_008f;
			__obf_state_714_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo));
				goto IL_008f;
			__obf_state_714_default:
				if (retInfo_ != null)
				{
					goto __obf_state_714_4;
				}
				goto IL_0033;
			__obf_state_714_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_714_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo));
					goto IL_0033;
				}
			IL_008f:
				goto __obf_state_714_5;
			IL_0033:
				goto __obf_state_714_2;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0076;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo))));
					goto IL_0076;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (resultInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0066;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo))))));
						goto IL_0066;
					}
					IL_0066:
					num = 3;
					continue;
					IL_0076:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateBattleOpponentTeamResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_715_default;
			__obf_state_715_7:
				if (resultInfo_ == null)
				{
					goto __obf_state_715_5;
				}
				goto IL_003f;
			__obf_state_715_1:
				((RetInfo)(((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateBattleOpponentTeamResp)(other)).RetInfo));
				goto IL_0062;
			__obf_state_715_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_715_8;
				}
				goto IL_0062;
			__obf_state_715_0:
				if (other.resultInfo_ != null)
				{
					goto __obf_state_715_7;
				}
				goto IL_00b0;
			__obf_state_715_8:
				if (retInfo_ == null)
				{
					goto __obf_state_715_4;
				}
				goto IL_0072;
			__obf_state_715_4:
				((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0072;
			__obf_state_715_6:
				((CellBoxTeamInfo)(((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivateBattleOpponentTeamResp)(other)).ResultInfo));
				goto IL_00b0;
			__obf_state_715_5:
				((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_003f;
			__obf_state_715_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0062:
				goto __obf_state_715_0;
			IL_0072:
				goto __obf_state_715_1;
			IL_00b0:
				goto __obf_state_715_2;
			IL_003f:
				goto __obf_state_715_6;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0102;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo));
						break;
					case 1:
						num = ((num2 == (uint)18) ? 8 : 2);
						continue;
					case 5:
						((ZoneCultivateBattleOpponentTeamResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0102;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 8:
						if (resultInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_007a;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo));
						break;
					case 0:
						((ZoneCultivateBattleOpponentTeamResp)(this)).ResultInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_007a;
					default:
						{
							num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 1);
							continue;
						}
						IL_0102:
						num = 6;
						continue;
						IL_007a:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}

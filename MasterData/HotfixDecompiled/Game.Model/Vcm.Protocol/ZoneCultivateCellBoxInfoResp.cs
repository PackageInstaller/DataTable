namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxInfoResp : IMessage<ZoneCultivateCellBoxInfoResp>, IMessage, IEquatable<ZoneCultivateCellBoxInfoResp>, IDeepCloneable<ZoneCultivateCellBoxInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxInfoResp> _parser = new MessageParser<ZoneCultivateCellBoxInfoResp>(() => new ZoneCultivateCellBoxInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CellBoxInfoFieldNumber = 2;

		private CellBoxTeamInfo cellBoxInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[86];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxInfoResp.Descriptor;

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
		public CellBoxTeamInfo CellBoxInfo
		{
			get
			{
				return cellBoxInfo_;
			}
			set
			{
				cellBoxInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxInfoResp(ZoneCultivateCellBoxInfoResp other)
		{
			int num = 5;
			ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp6 = default;
			ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp3 = default;
			ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp4 = default;
			object obj3 = default;
			ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp5;
				object obj4;
				ZoneCultivateCellBoxInfoResp zoneCultivateCellBoxInfoResp2;
				object obj2;
				switch (num)
				{
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateCellBoxInfoResp6 = this;
						num = 6;
					}
					else
					{
						zoneCultivateCellBoxInfoResp6 = this;
						num = 3;
					}
					break;
				case 6:
					zoneCultivateCellBoxInfoResp5 = zoneCultivateCellBoxInfoResp6;
					obj4 = null;
					goto IL_009d;
				case 4:
					zoneCultivateCellBoxInfoResp2 = zoneCultivateCellBoxInfoResp3;
					obj2 = ((CellBoxTeamInfo)(other.cellBoxInfo_)).Clone();
					goto IL_00c4;
				case 3:
					zoneCultivateCellBoxInfoResp5 = zoneCultivateCellBoxInfoResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 1:
					zoneCultivateCellBoxInfoResp4.retInfo_ = (RetInfo)obj3;
					if (other.cellBoxInfo_ == null)
					{
						zoneCultivateCellBoxInfoResp3 = this;
						num = 0;
					}
					else
					{
						zoneCultivateCellBoxInfoResp3 = this;
						num = 4;
					}
					break;
				case 0:
					zoneCultivateCellBoxInfoResp2 = zoneCultivateCellBoxInfoResp3;
					obj2 = null;
					goto IL_00c4;
				case 2:
					{
						zoneCultivateCellBoxInfoResp.cellBoxInfo_ = (CellBoxTeamInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj3 = obj4;
					zoneCultivateCellBoxInfoResp4 = zoneCultivateCellBoxInfoResp5;
					num = 1;
					break;
					IL_00c4:
					obj = obj2;
					zoneCultivateCellBoxInfoResp = zoneCultivateCellBoxInfoResp2;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxInfoResp Clone()
		{
			return new ZoneCultivateCellBoxInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxInfoResp)(this)).Equals((ZoneCultivateCellBoxInfoResp)(other as ZoneCultivateCellBoxInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxInfoResp other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!object.Equals(((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo, ((ZoneCultivateCellBoxInfoResp)(other)).CellBoxInfo)) ? 3 : 6);
					break;
				case 2:
					num = ((!object.Equals(((ZoneCultivateCellBoxInfoResp)(this)).RetInfo, ((ZoneCultivateCellBoxInfoResp)(other)).RetInfo)) ? 5 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((other != this) ? 2 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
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
				case 3:
					if (cellBoxInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0038;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a2;
				case 5:
					num2 ^= ((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo.GetHashCode();
					goto IL_0038;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneCultivateCellBoxInfoResp)(this)).RetInfo.GetHashCode();
					goto IL_00a2;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0038:
					num = 4;
					continue;
					IL_00a2:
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
						goto __obf_state_735_default;
			__obf_state_735_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_735_default:
				if (retInfo_ != null)
				{
					goto __obf_state_735_5;
				}
				goto IL_005e;
			__obf_state_735_0:
				if (_unknownFields != null)
				{
					goto __obf_state_735_4;
				}
				return;
			__obf_state_735_3:
				if (cellBoxInfo_ != null)
				{
					goto __obf_state_735_2;
				}
				goto IL_0056;
			__obf_state_735_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo));
				goto IL_0056;
			__obf_state_735_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxInfoResp)(this)).RetInfo));
					goto IL_005e;
				}
			IL_0056:
				goto __obf_state_735_0;
			IL_005e:
				goto __obf_state_735_3;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (cellBoxInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxInfoResp)(this)).RetInfo))))));
					goto IL_0067;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0067;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo))));
						goto IL_0036;
					}
					IL_0067:
					num = 3;
					continue;
					IL_0036:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCellBoxInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_736_default;
			__obf_state_736_0:
				if (cellBoxInfo_ == null)
				{
					goto __obf_state_736_1;
				}
				goto IL_0049;
			__obf_state_736_8:
				if (retInfo_ == null)
				{
					goto __obf_state_736_7;
				}
				goto IL_0041;
			__obf_state_736_5:
				if (other.cellBoxInfo_ != null)
				{
					goto __obf_state_736_0;
				}
				goto IL_00a3;
			__obf_state_736_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_736_8;
				}
				goto IL_0063;
			__obf_state_736_4:
				((CellBoxTeamInfo)(((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivateCellBoxInfoResp)(other)).CellBoxInfo));
				goto IL_00a3;
			__obf_state_736_7:
				((ZoneCultivateCellBoxInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0041;
			__obf_state_736_1:
				((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0049;
			__obf_state_736_3:
				((RetInfo)(((ZoneCultivateCellBoxInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCellBoxInfoResp)(other)).RetInfo));
				goto IL_0063;
			__obf_state_736_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_736_3;
			IL_0063:
				goto __obf_state_736_5;
			IL_00a3:
				goto __obf_state_736_6;
			IL_0049:
				goto __obf_state_736_4;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 5:
						((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_0048;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 4);
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxInfoResp)(this)).RetInfo));
						break;
					case 2:
						((ZoneCultivateCellBoxInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0038;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxInfoResp)(this)).CellBoxInfo));
						break;
					case 4:
						num = ((num2 == (uint)18) ? 1 : 9);
						continue;
					case 1:
						if (cellBoxInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0048;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 3:
						{
							if (retInfo_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_0038;
						}
						IL_0038:
						num = 7;
						continue;
						IL_0048:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

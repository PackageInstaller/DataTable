namespace Vcm.Protocol
{
	public sealed class ZoneMyidolSendLetterResp : IMessage<ZoneMyidolSendLetterResp>, IMessage, IEquatable<ZoneMyidolSendLetterResp>, IDeepCloneable<ZoneMyidolSendLetterResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMyidolSendLetterResp> _parser = new MessageParser<ZoneMyidolSendLetterResp>(() => new ZoneMyidolSendLetterResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int PreLevelFieldNumber = 3;

		private int preLevel_;

		public const int NewLevelFieldNumber = 4;

		private int newLevel_;

		public const int ExpFieldNumber = 5;

		private int exp_;

		public const int CurLevelExpFieldNumber = 6;

		private int curLevelExp_;

		public const int CurLevelMaxExpFieldNumber = 7;

		private int curLevelMaxExp_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolSendLetterResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolSendLetterResp.Descriptor;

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
		public int PreLevel
		{
			get
			{
				return preLevel_;
			}
			set
			{
				preLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewLevel
		{
			get
			{
				return newLevel_;
			}
			set
			{
				newLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exp
		{
			get
			{
				return exp_;
			}
			set
			{
				exp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurLevelExp
		{
			get
			{
				return curLevelExp_;
			}
			set
			{
				curLevelExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurLevelMaxExp
		{
			get
			{
				return curLevelMaxExp_;
			}
			set
			{
				curLevelMaxExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolSendLetterResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolSendLetterResp(ZoneMyidolSendLetterResp other)
		{
			int num = 1;
			ZoneMyidolSendLetterResp zoneMyidolSendLetterResp2 = default;
			ZoneMyidolSendLetterResp zoneMyidolSendLetterResp = default;
			object obj = default;
			while (true)
			{
				ZoneMyidolSendLetterResp zoneMyidolSendLetterResp3;
				object obj2;
				switch (num)
				{
				case 2:
					zoneMyidolSendLetterResp3 = zoneMyidolSendLetterResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneMyidolSendLetterResp3 = zoneMyidolSendLetterResp2;
					obj2 = null;
					goto IL_0060;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneMyidolSendLetterResp2 = this;
						num = 3;
					}
					else
					{
						zoneMyidolSendLetterResp2 = this;
						num = 2;
					}
					break;
				case 0:
					{
						zoneMyidolSendLetterResp.retInfo_ = (RetInfo)obj;
						preLevel_ = other.preLevel_;
						newLevel_ = other.newLevel_;
						exp_ = other.exp_;
						curLevelExp_ = other.curLevelExp_;
						curLevelMaxExp_ = other.curLevelMaxExp_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMyidolSendLetterResp = zoneMyidolSendLetterResp3;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolSendLetterResp Clone()
		{
			return new ZoneMyidolSendLetterResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolSendLetterResp)(this)).Equals((ZoneMyidolSendLetterResp)(other as ZoneMyidolSendLetterResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolSendLetterResp other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((ZoneMyidolSendLetterResp)(this)).PreLevel == ((ZoneMyidolSendLetterResp)(other)).PreLevel) ? 14 : 8);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneMyidolSendLetterResp)(this)).RetInfo, ((ZoneMyidolSendLetterResp)(other)).RetInfo) ? 13 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneMyidolSendLetterResp)(this)).Exp != ((ZoneMyidolSendLetterResp)(other)).Exp) ? 9 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneMyidolSendLetterResp)(this)).CurLevelExp != ((ZoneMyidolSendLetterResp)(other)).CurLevelExp) ? 15 : 5);
					break;
				case 14:
					num = ((((ZoneMyidolSendLetterResp)(this)).NewLevel == ((ZoneMyidolSendLetterResp)(other)).NewLevel) ? 11 : 1);
					break;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp != ((ZoneMyidolSendLetterResp)(other)).CurLevelMaxExp) ? 6 : 10);
					break;
				case 0:
					num = ((other == this) ? 12 : 4);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneMyidolSendLetterResp)(this)).Exp.GetHashCode();
					goto IL_00cf;
				case 1:
					num2 ^= ((ZoneMyidolSendLetterResp)(this)).RetInfo.GetHashCode();
					goto IL_0166;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((ZoneMyidolSendLetterResp)(this)).NewLevel.GetHashCode();
					goto IL_0079;
				case 8:
					if (((ZoneMyidolSendLetterResp)(this)).NewLevel != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneMyidolSendLetterResp)(this)).CurLevelExp.GetHashCode()));
					goto IL_0180;
				case 3:
					if (((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0135;
				case 0:
					if (((ZoneMyidolSendLetterResp)(this)).Exp != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cf;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 11:
					if (((ZoneMyidolSendLetterResp)(this)).CurLevelExp != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0180;
				case 13:
					if (((ZoneMyidolSendLetterResp)(this)).PreLevel != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0140;
				case 12:
					num2 ^= ((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp.GetHashCode();
					goto IL_0135;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0166;
				case 9:
					{
						num2 ^= ((ZoneMyidolSendLetterResp)(this)).PreLevel.GetHashCode();
						goto IL_0140;
					}
					IL_0079:
					num = 0;
					continue;
					IL_0140:
					num = 8;
					continue;
					IL_0166:
					num = 13;
					continue;
					IL_0135:
					num = 7;
					continue;
					IL_0180:
					num = 3;
					continue;
					IL_00cf:
					num = 11;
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
						goto __obf_state_1009_default;
			__obf_state_1009_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterResp)(this)).NewLevel));
				goto IL_012b;
			__obf_state_1009_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1009_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1009_9;
				}
				goto IL_01e2;
			__obf_state_1009_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterResp)(this)).Exp));
				goto IL_01cc;
			__obf_state_1009_7:
				if (((ZoneMyidolSendLetterResp)(this)).NewLevel != 0)
				{
					goto __obf_state_1009_2;
				}
				goto IL_012b;
			__obf_state_1009_8:
				if (((ZoneMyidolSendLetterResp)(this)).Exp != 0)
				{
					goto __obf_state_1009_3;
				}
				goto IL_01cc;
			__obf_state_1009_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp));
				goto IL_015e;
			__obf_state_1009_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterResp)(this)).CurLevelExp));
				goto IL_01d7;
			__obf_state_1009_13:
				if (((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp != 0)
				{
					goto __obf_state_1009_1;
				}
				goto IL_015e;
			__obf_state_1009_11:
				if (_unknownFields != null)
				{
					goto __obf_state_1009_6;
				}
				return;
			__obf_state_1009_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMyidolSendLetterResp)(this)).PreLevel));
				goto IL_00ee;
			__obf_state_1009_12:
				if (((ZoneMyidolSendLetterResp)(this)).CurLevelExp != 0)
				{
					goto __obf_state_1009_10;
				}
				goto IL_01d7;
			__obf_state_1009_5:
				if (((ZoneMyidolSendLetterResp)(this)).PreLevel != 0)
				{
					goto __obf_state_1009_4;
				}
				goto IL_00ee;
			__obf_state_1009_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolSendLetterResp)(this)).RetInfo));
					goto IL_01e2;
				}
			IL_01cc:
				goto __obf_state_1009_12;
			IL_00ee:
				goto __obf_state_1009_7;
			IL_012b:
				goto __obf_state_1009_8;
			IL_01e2:
				goto __obf_state_1009_5;
			IL_01d7:
				goto __obf_state_1009_13;
			IL_015e:
				goto __obf_state_1009_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterResp)(this)).NewLevel));
					goto IL_0195;
				case 11:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp));
					goto IL_01ab;
				case 1:
					if (((ZoneMyidolSendLetterResp)(this)).PreLevel != 0)
					{
						num = 10;
						continue;
					}
					goto IL_021d;
				case 5:
					if (((ZoneMyidolSendLetterResp)(this)).CurLevelExp != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0049;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterResp)(this)).Exp));
					goto IL_01f5;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterResp)(this)).CurLevelExp));
					goto IL_0049;
				case 13:
					if (((ZoneMyidolSendLetterResp)(this)).Exp != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01f5;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a6;
				case 12:
					if (((ZoneMyidolSendLetterResp)(this)).NewLevel != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0195;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolSendLetterResp)(this)).RetInfo))));
					goto IL_00a6;
				case 4:
					if (((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01ab;
				case 10:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneMyidolSendLetterResp)(this)).PreLevel))));
						goto IL_021d;
					}
					IL_01ab:
					num = 11;
					continue;
					IL_00a6:
					num = 1;
					continue;
					IL_01f5:
					num = 5;
					continue;
					IL_0049:
					num = 4;
					continue;
					IL_0195:
					num = 13;
					continue;
					IL_021d:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolSendLetterResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1010_default;
			__obf_state_1010_8:
				((RetInfo)(((ZoneMyidolSendLetterResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMyidolSendLetterResp)(other)).RetInfo));
				goto IL_00fa;
			__obf_state_1010_11:
				if (((ZoneMyidolSendLetterResp)(other)).CurLevelExp != 0)
				{
					goto __obf_state_1010_0;
				}
				goto IL_0156;
			__obf_state_1010_6:
				if (((ZoneMyidolSendLetterResp)(other)).PreLevel != 0)
				{
					goto __obf_state_1010_14;
				}
				goto IL_01c4;
			__obf_state_1010_14:
				((ZoneMyidolSendLetterResp)(this)).PreLevel = (((ZoneMyidolSendLetterResp)(other)).PreLevel);
				goto IL_01c4;
			__obf_state_1010_2:
				if (((ZoneMyidolSendLetterResp)(other)).NewLevel != 0)
				{
					goto __obf_state_1010_13;
				}
				goto IL_0140;
			__obf_state_1010_12:
				if (retInfo_ == null)
				{
					goto __obf_state_1010_9;
				}
				goto IL_0191;
			__obf_state_1010_9:
				((ZoneMyidolSendLetterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0191;
			__obf_state_1010_10:
				if (((ZoneMyidolSendLetterResp)(other)).CurLevelMaxExp != 0)
				{
					goto __obf_state_1010_5;
				}
				goto IL_0135;
			__obf_state_1010_13:
				((ZoneMyidolSendLetterResp)(this)).NewLevel = (((ZoneMyidolSendLetterResp)(other)).NewLevel);
				goto IL_0140;
			__obf_state_1010_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1010_12;
				}
				goto IL_00fa;
			__obf_state_1010_1:
				if (((ZoneMyidolSendLetterResp)(other)).Exp != 0)
				{
					goto __obf_state_1010_3;
				}
				goto IL_014b;
			__obf_state_1010_3:
				((ZoneMyidolSendLetterResp)(this)).Exp = (((ZoneMyidolSendLetterResp)(other)).Exp);
				goto IL_014b;
			__obf_state_1010_5:
				((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp = (((ZoneMyidolSendLetterResp)(other)).CurLevelMaxExp);
				goto IL_0135;
			__obf_state_1010_0:
				((ZoneMyidolSendLetterResp)(this)).CurLevelExp = (((ZoneMyidolSendLetterResp)(other)).CurLevelExp);
				goto IL_0156;
			__obf_state_1010_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014b:
				goto __obf_state_1010_11;
			IL_01c4:
				goto __obf_state_1010_2;
			IL_0135:
				goto __obf_state_1010_7;
			IL_00fa:
				goto __obf_state_1010_6;
			IL_0191:
				goto __obf_state_1010_8;
			IL_0156:
				goto __obf_state_1010_10;
			IL_0140:
				goto __obf_state_1010_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 13:
						((ZoneMyidolSendLetterResp)(this)).Exp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((ZoneMyidolSendLetterResp)(this)).CurLevelMaxExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(10)) ? 11 : 14);
						continue;
					case 9:
						if (num2 != (uint)56)
						{
							goto IL_01d4;
						}
						num = 15;
						continue;
					case 4:
						num = ((num2 == (uint)(40)) ? 13 : 10);
						continue;
					case 11:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_01be;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolSendLetterResp)(this)).RetInfo));
						break;
					case 6:
						((ZoneMyidolSendLetterResp)(this)).CurLevelExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneMyidolSendLetterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01be;
					default:
						num = ((num2 > (uint)32) ? 4 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 5:
						((ZoneMyidolSendLetterResp)(this)).NewLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)(24)) ? 16 : 2);
						continue;
					case 10:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 9 : 6);
						continue;
					case 16:
						if (num2 == (uint)32)
						{
							num = 5;
							continue;
						}
						goto IL_01d4;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						{
							((ZoneMyidolSendLetterResp)(this)).PreLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01be:
						num = 1;
						continue;
						IL_01d4:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotBeginResp : IMessage<ZoneCultivatePlotBeginResp>, IMessage, IEquatable<ZoneCultivatePlotBeginResp>, IDeepCloneable<ZoneCultivatePlotBeginResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotBeginResp> _parser = new MessageParser<ZoneCultivatePlotBeginResp>(() => new ZoneCultivatePlotBeginResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CurrentLogicFieldNumber = 2;

		private ZoneCultivatePlotStoryInfoMsg currentLogic_;

		public const int RandomChoiceFieldNumber = 3;

		private ZoneCultivatePlotLogicRandomChoiceMsg randomChoice_;

		public const int VideoKeyInfoFieldNumber = 4;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotBeginResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[105];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotBeginResp.Descriptor;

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
		public ZoneCultivatePlotStoryInfoMsg CurrentLogic
		{
			get
			{
				return currentLogic_;
			}
			set
			{
				currentLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotLogicRandomChoiceMsg RandomChoice
		{
			get
			{
				return randomChoice_;
			}
			set
			{
				randomChoice_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotBeginResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotBeginResp(ZoneCultivatePlotBeginResp other)
		{
			int num = 5;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp8 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp3 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp12 = default;
			object obj8 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp10 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp5 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp9 = default;
			object obj6 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp6 = default;
			object obj4 = default;
			ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp7;
				object obj5;
				ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp11;
				object obj7;
				ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp2;
				object obj2;
				ZoneCultivatePlotBeginResp zoneCultivatePlotBeginResp4;
				object obj3;
				switch (num)
				{
				case 1:
					zoneCultivatePlotBeginResp7 = zoneCultivatePlotBeginResp8;
					obj5 = null;
					goto IL_0163;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivatePlotBeginResp3 = this;
						num = 7;
					}
					else
					{
						zoneCultivatePlotBeginResp3 = this;
						num = 9;
					}
					break;
				case 6:
					zoneCultivatePlotBeginResp7 = zoneCultivatePlotBeginResp8;
					obj5 = ((ZoneCultivatePlotStoryInfoMsg)(other.currentLogic_)).Clone();
					goto IL_0163;
				case 4:
					zoneCultivatePlotBeginResp12.retInfo_ = (RetInfo)obj8;
					if (other.currentLogic_ == null)
					{
						zoneCultivatePlotBeginResp8 = this;
						num = 1;
					}
					else
					{
						zoneCultivatePlotBeginResp8 = this;
						num = 6;
					}
					break;
				case 2:
					zoneCultivatePlotBeginResp11 = zoneCultivatePlotBeginResp10;
					obj7 = null;
					goto IL_018c;
				case 9:
					zoneCultivatePlotBeginResp2 = zoneCultivatePlotBeginResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_013c;
				case 0:
					zoneCultivatePlotBeginResp4 = zoneCultivatePlotBeginResp5;
					obj3 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_01b5;
				case 11:
					zoneCultivatePlotBeginResp11 = zoneCultivatePlotBeginResp10;
					obj7 = ((ZoneCultivatePlotLogicRandomChoiceMsg)(other.randomChoice_)).Clone();
					goto IL_018c;
				case 8:
					zoneCultivatePlotBeginResp9.currentLogic_ = (ZoneCultivatePlotStoryInfoMsg)obj6;
					if (other.randomChoice_ == null)
					{
						zoneCultivatePlotBeginResp10 = this;
						num = 2;
					}
					else
					{
						zoneCultivatePlotBeginResp10 = this;
						num = 11;
					}
					break;
				case 3:
					zoneCultivatePlotBeginResp6.randomChoice_ = (ZoneCultivatePlotLogicRandomChoiceMsg)obj4;
					if (other.videoKeyInfo_ == null)
					{
						zoneCultivatePlotBeginResp5 = this;
						num = 12;
					}
					else
					{
						zoneCultivatePlotBeginResp5 = this;
						num = 0;
					}
					break;
				case 12:
					zoneCultivatePlotBeginResp4 = zoneCultivatePlotBeginResp5;
					obj3 = null;
					goto IL_01b5;
				case 7:
					zoneCultivatePlotBeginResp2 = zoneCultivatePlotBeginResp3;
					obj2 = null;
					goto IL_013c;
				case 10:
					{
						zoneCultivatePlotBeginResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0163:
					obj6 = obj5;
					zoneCultivatePlotBeginResp9 = zoneCultivatePlotBeginResp7;
					num = 8;
					break;
					IL_01b5:
					obj = obj3;
					zoneCultivatePlotBeginResp = zoneCultivatePlotBeginResp4;
					num = 10;
					break;
					IL_013c:
					obj8 = obj2;
					zoneCultivatePlotBeginResp12 = zoneCultivatePlotBeginResp2;
					num = 4;
					break;
					IL_018c:
					obj4 = obj7;
					zoneCultivatePlotBeginResp6 = zoneCultivatePlotBeginResp11;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotBeginResp Clone()
		{
			return new ZoneCultivatePlotBeginResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotBeginResp)(this)).Equals((ZoneCultivatePlotBeginResp)(other as ZoneCultivatePlotBeginResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotBeginResp other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 1 : 7);
					break;
				case 1:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((ZoneCultivatePlotBeginResp)(this)).RetInfo, ((ZoneCultivatePlotBeginResp)(other)).RetInfo)) ? 3 : 2);
					break;
				case 10:
					num = (object.Equals(((ZoneCultivatePlotBeginResp)(this)).RandomChoice, ((ZoneCultivatePlotBeginResp)(other)).RandomChoice) ? 6 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo, ((ZoneCultivatePlotBeginResp)(other)).VideoKeyInfo) ? 9 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneCultivatePlotBeginResp)(this)).CurrentLogic, ((ZoneCultivatePlotBeginResp)(other)).CurrentLogic) ? 10 : 11);
					break;
				case 9:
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
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotBeginResp)(this)).RetInfo.GetHashCode()));
					goto IL_0166;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo.GetHashCode()));
					goto IL_00fe;
				case 5:
					if (videoKeyInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00fe;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					if (currentLogic_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00c9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0166;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotBeginResp)(this)).CurrentLogic.GetHashCode()));
					goto IL_00c9;
				case 3:
					if (randomChoice_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00f3;
				case 0:
					num2 ^= ((ZoneCultivatePlotBeginResp)(this)).RandomChoice.GetHashCode();
					goto IL_00f3;
				case 7:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0166:
					num = 4;
					continue;
					IL_00f3:
					num = 5;
					continue;
					IL_00fe:
					num = 7;
					continue;
					IL_00c9:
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
						goto __obf_state_764_default;
			__obf_state_764_4:
				if (randomChoice_ != null)
				{
					goto __obf_state_764_3;
				}
				goto IL_00f1;
			__obf_state_764_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo));
				goto IL_0066;
			__obf_state_764_1:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_764_2;
				}
				goto IL_0066;
			__obf_state_764_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).CurrentLogic));
				goto IL_0096;
			__obf_state_764_8:
				if (_unknownFields != null)
				{
					goto __obf_state_764_9;
				}
				return;
			__obf_state_764_5:
				if (currentLogic_ != null)
				{
					goto __obf_state_764_7;
				}
				goto IL_0096;
			__obf_state_764_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).RetInfo));
				goto IL_00e6;
			__obf_state_764_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).RandomChoice));
				goto IL_00f1;
			__obf_state_764_default:
				if (retInfo_ != null)
				{
					goto __obf_state_764_6;
				}
				goto IL_00e6;
			__obf_state_764_9:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00e6:
				goto __obf_state_764_5;
			IL_0066:
				goto __obf_state_764_8;
			IL_0096:
				goto __obf_state_764_4;
			IL_00f1:
				goto __obf_state_764_1;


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
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotBeginResp)(this)).RandomChoice));
					goto IL_0092;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotBeginResp)(this)).CurrentLogic))));
					goto IL_00e6;
				case 6:
					if (currentLogic_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00e6;
				case 1:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					if (videoKeyInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0049;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0041;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo))));
					goto IL_0049;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotBeginResp)(this)).RetInfo));
					goto IL_0041;
				case 8:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					{
						if (randomChoice_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0092;
					}
					IL_0092:
					num = 3;
					continue;
					IL_0041:
					num = 6;
					continue;
					IL_00e6:
					num = 5;
					continue;
					IL_0049:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotBeginResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_765_default;
			__obf_state_765_11:
				((ZoneCultivatePlotLogicRandomChoiceMsg)(((ZoneCultivatePlotBeginResp)(this)).RandomChoice)).MergeFrom((ZoneCultivatePlotLogicRandomChoiceMsg)(((ZoneCultivatePlotBeginResp)(other)).RandomChoice));
				goto IL_00c4;
			__obf_state_765_6:
				if (retInfo_ == null)
				{
					goto __obf_state_765_1;
				}
				goto IL_023f;
			__obf_state_765_2:
				((VideoSecretKeyInfoMsg)(((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneCultivatePlotBeginResp)(other)).VideoKeyInfo));
				goto IL_0124;
			__obf_state_765_14:
				if (currentLogic_ == null)
				{
					goto __obf_state_765_15;
				}
				goto IL_014c;
			__obf_state_765_10:
				((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivatePlotBeginResp)(this)).CurrentLogic)).MergeFrom((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivatePlotBeginResp)(other)).CurrentLogic));
				goto IL_01e8;
			__obf_state_765_16:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_765_12;
				}
				goto IL_01f3;
			__obf_state_765_15:
				((ZoneCultivatePlotBeginResp)(this)).CurrentLogic = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
				goto IL_014c;
			__obf_state_765_4:
				if (other.randomChoice_ != null)
				{
					goto __obf_state_765_13;
				}
				goto IL_00c4;
			__obf_state_765_8:
				((ZoneCultivatePlotBeginResp)(this)).RandomChoice = (ZoneCultivatePlotLogicRandomChoiceMsg)(new ZoneCultivatePlotLogicRandomChoiceMsg());
				goto IL_0167;
			__obf_state_765_5:
				((RetInfo)(((ZoneCultivatePlotBeginResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivatePlotBeginResp)(other)).RetInfo));
				goto IL_00dc;
			__obf_state_765_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_765_6;
				}
				goto IL_00dc;
			__obf_state_765_3:
				if (other.currentLogic_ != null)
				{
					goto __obf_state_765_14;
				}
				goto IL_01e8;
			__obf_state_765_1:
				((ZoneCultivatePlotBeginResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_023f;
			__obf_state_765_12:
				((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_01f3;
			__obf_state_765_13:
				if (randomChoice_ == null)
				{
					goto __obf_state_765_8;
				}
				goto IL_0167;
			__obf_state_765_0:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_765_16;
				}
				goto IL_0124;
			__obf_state_765_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014c:
				goto __obf_state_765_10;
			IL_0124:
				goto __obf_state_765_7;
			IL_00dc:
				goto __obf_state_765_3;
			IL_0167:
				goto __obf_state_765_11;
			IL_00c4:
				goto __obf_state_765_0;
			IL_023f:
				goto __obf_state_765_5;
			IL_01f3:
				goto __obf_state_765_2;
			IL_01e8:
				goto __obf_state_765_4;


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
					case 18:
						num = ((num2 == (uint)(26)) ? 7 : 1);
						continue;
					case 10:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_012a;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).RetInfo));
						break;
					case 16:
						if (currentLogic_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_00d2;
					case 5:
						((ZoneCultivatePlotBeginResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_012a;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).CurrentLogic));
						break;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).RandomChoice));
						break;
					default:
						num = ((num2 <= (uint)18) ? 15 : 18);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo));
						break;
					case 15:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 10 : 9);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						if (videoKeyInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0078;
					case 6:
						((ZoneCultivatePlotBeginResp)(this)).RandomChoice = (ZoneCultivatePlotLogicRandomChoiceMsg)(new ZoneCultivatePlotLogicRandomChoiceMsg());
						goto IL_0292;
					case 0:
						((ZoneCultivatePlotBeginResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0078;
					case 1:
						if (num2 == (uint)34)
						{
							num = 4;
							continue;
						}
						goto IL_0142;
					case 9:
						if (num2 != (uint)18)
						{
							goto IL_0142;
						}
						num = 16;
						continue;
					case 7:
						if (randomChoice_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0292;
					case 13:
						((ZoneCultivatePlotBeginResp)(this)).CurrentLogic = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
						goto IL_00d2;
					case 17:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0142:
						num = 17;
						continue;
						IL_0292:
						num = 11;
						continue;
						IL_0078:
						num = 8;
						continue;
						IL_012a:
						num = 12;
						continue;
						IL_00d2:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}

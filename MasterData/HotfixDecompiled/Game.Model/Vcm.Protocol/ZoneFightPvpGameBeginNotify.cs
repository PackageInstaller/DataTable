namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpGameBeginNotify : IMessage<ZoneFightPvpGameBeginNotify>, IMessage, IEquatable<ZoneFightPvpGameBeginNotify>, IDeepCloneable<ZoneFightPvpGameBeginNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpGameBeginNotify> _parser = new MessageParser<ZoneFightPvpGameBeginNotify>(() => new ZoneFightPvpGameBeginNotify());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FightFieldNumber = 2;

		private PvpGameFightInfo fight_;

		public const int PatchConfigInfoFieldNumber = 3;

		private FightPatchConfigInfoMsg patchConfigInfo_;

		public const int VideoKeyInfoFieldNumber = 4;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpGameBeginNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpGameBeginNotify.Descriptor;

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
		public PvpGameFightInfo Fight
		{
			get
			{
				return fight_;
			}
			set
			{
				fight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoMsg PatchConfigInfo
		{
			get
			{
				return patchConfigInfo_;
			}
			set
			{
				patchConfigInfo_ = value;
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
		public ZoneFightPvpGameBeginNotify()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameBeginNotify(ZoneFightPvpGameBeginNotify other)
		{
			int num = 7;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify12 = default;
			object obj8 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify7 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify4 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify9 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify2 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify11 = default;
			object obj7 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify5 = default;
			object obj3 = default;
			ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify6;
				object obj4;
				ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify3;
				object obj2;
				ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify8;
				object obj5;
				ZoneFightPvpGameBeginNotify zoneFightPvpGameBeginNotify10;
				object obj6;
				switch (num)
				{
				case 4:
					zoneFightPvpGameBeginNotify12.retInfo_ = (RetInfo)obj8;
					if (other.fight_ == null)
					{
						zoneFightPvpGameBeginNotify7 = this;
						num = 6;
					}
					else
					{
						zoneFightPvpGameBeginNotify7 = this;
						num = 11;
					}
					break;
				case 11:
					zoneFightPvpGameBeginNotify6 = zoneFightPvpGameBeginNotify7;
					obj4 = ((PvpGameFightInfo)(other.fight_)).Clone();
					goto IL_015d;
				case 12:
					zoneFightPvpGameBeginNotify3 = zoneFightPvpGameBeginNotify4;
					obj2 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_01af;
				case 5:
					zoneFightPvpGameBeginNotify3 = zoneFightPvpGameBeginNotify4;
					obj2 = null;
					goto IL_01af;
				case 6:
					zoneFightPvpGameBeginNotify6 = zoneFightPvpGameBeginNotify7;
					obj4 = null;
					goto IL_015d;
				case 8:
					zoneFightPvpGameBeginNotify8 = zoneFightPvpGameBeginNotify9;
					obj5 = null;
					goto IL_0186;
				case 0:
					zoneFightPvpGameBeginNotify10 = zoneFightPvpGameBeginNotify2;
					obj6 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0136;
				case 3:
					zoneFightPvpGameBeginNotify11.fight_ = (PvpGameFightInfo)obj7;
					if (other.patchConfigInfo_ == null)
					{
						zoneFightPvpGameBeginNotify9 = this;
						num = 8;
					}
					else
					{
						zoneFightPvpGameBeginNotify9 = this;
						num = 1;
					}
					break;
				case 2:
					zoneFightPvpGameBeginNotify10 = zoneFightPvpGameBeginNotify2;
					obj6 = null;
					goto IL_0136;
				case 1:
					zoneFightPvpGameBeginNotify8 = zoneFightPvpGameBeginNotify9;
					obj5 = ((FightPatchConfigInfoMsg)(other.patchConfigInfo_)).Clone();
					goto IL_0186;
				case 9:
					zoneFightPvpGameBeginNotify5.patchConfigInfo_ = (FightPatchConfigInfoMsg)obj3;
					if (other.videoKeyInfo_ == null)
					{
						zoneFightPvpGameBeginNotify4 = this;
						num = 5;
					}
					else
					{
						zoneFightPvpGameBeginNotify4 = this;
						num = 12;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPvpGameBeginNotify2 = this;
						num = 2;
					}
					else
					{
						zoneFightPvpGameBeginNotify2 = this;
						num = 0;
					}
					break;
				case 10:
					{
						zoneFightPvpGameBeginNotify.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01af:
					obj = obj2;
					zoneFightPvpGameBeginNotify = zoneFightPvpGameBeginNotify3;
					num = 10;
					break;
					IL_015d:
					obj7 = obj4;
					zoneFightPvpGameBeginNotify11 = zoneFightPvpGameBeginNotify6;
					num = 3;
					break;
					IL_0136:
					obj8 = obj6;
					zoneFightPvpGameBeginNotify12 = zoneFightPvpGameBeginNotify10;
					num = 4;
					break;
					IL_0186:
					obj3 = obj5;
					zoneFightPvpGameBeginNotify5 = zoneFightPvpGameBeginNotify8;
					num = 9;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameBeginNotify Clone()
		{
			return new ZoneFightPvpGameBeginNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpGameBeginNotify)(this)).Equals((ZoneFightPvpGameBeginNotify)(other as ZoneFightPvpGameBeginNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpGameBeginNotify other)
		{
			int num = ((other != null) ? 10 : 8);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((other != this) ? 3 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!object.Equals(((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo, ((ZoneFightPvpGameBeginNotify)(other)).PatchConfigInfo)) ? 5 : 11);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneFightPvpGameBeginNotify)(this)).Fight, ((ZoneFightPvpGameBeginNotify)(other)).Fight)) ? 0 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 11:
					num = (object.Equals(((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo, ((ZoneFightPvpGameBeginNotify)(other)).VideoKeyInfo) ? 9 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((ZoneFightPvpGameBeginNotify)(this)).RetInfo, ((ZoneFightPvpGameBeginNotify)(other)).RetInfo)) ? 7 : 1);
					break;
				case 9:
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
				case 9:
					if (fight_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_010a;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a2;
				case 0:
					num2 ^= ((ZoneFightPvpGameBeginNotify)(this)).RetInfo.GetHashCode();
					goto IL_00a2;
				case 4:
					num2 ^= ((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo.GetHashCode();
					goto IL_00ff;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo.GetHashCode()));
					goto IL_0036;
				case 5:
					num2 ^= ((ZoneFightPvpGameBeginNotify)(this)).Fight.GetHashCode();
					goto IL_010a;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					if (videoKeyInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00ff;
				case 2:
					{
						if (patchConfigInfo_ != null)
						{
							num = 6;
							continue;
						}
						goto IL_0036;
					}
					IL_010a:
					num = 2;
					continue;
					IL_00a2:
					num = 9;
					continue;
					IL_0036:
					num = 8;
					continue;
					IL_00ff:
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
						goto __obf_state_1064_default;
			__obf_state_1064_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1064_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo));
				goto IL_004f;
			__obf_state_1064_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo));
				goto IL_00f8;
			__obf_state_1064_9:
				if (patchConfigInfo_ != null)
				{
					goto __obf_state_1064_0;
				}
				goto IL_00f8;
			__obf_state_1064_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1064_5;
				}
				goto IL_00ed;
			__obf_state_1064_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1064_2;
				}
				return;
			__obf_state_1064_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).Fight));
				goto IL_0119;
			__obf_state_1064_1:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1064_6;
				}
				goto IL_004f;
			__obf_state_1064_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).RetInfo));
				goto IL_00ed;
			__obf_state_1064_7:
				{
					if (fight_ != null)
					{
						goto __obf_state_1064_3;
					}
					goto IL_0119;
				}
			IL_00f8:
				goto __obf_state_1064_1;
			IL_0119:
				goto __obf_state_1064_9;
			IL_004f:
				goto __obf_state_1064_8;
			IL_00ed:
				goto __obf_state_1064_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (fight_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0186;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).Fight))))));
					goto IL_0186;
				case 9:
					if (videoKeyInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo));
					goto IL_01b6;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).RetInfo))))));
					goto IL_0191;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo))));
					goto IL_0091;
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (patchConfigInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_01b6;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0191;
					}
					IL_0091:
					num = 3;
					continue;
					IL_0191:
					num = 6;
					continue;
					IL_01b6:
					num = 9;
					continue;
					IL_0186:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpGameBeginNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1065_default;
			__obf_state_1065_13:
				((ZoneFightPvpGameBeginNotify)(this)).Fight = (PvpGameFightInfo)(new PvpGameFightInfo());
				goto IL_0199;
			__obf_state_1065_14:
				((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0121;
			__obf_state_1065_6:
				((FightPatchConfigInfoMsg)(((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo)).MergeFrom((FightPatchConfigInfoMsg)(((ZoneFightPvpGameBeginNotify)(other)).PatchConfigInfo));
				goto IL_0077;
			__obf_state_1065_3:
				((VideoSecretKeyInfoMsg)(((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneFightPvpGameBeginNotify)(other)).VideoKeyInfo));
				goto IL_005a;
			__obf_state_1065_15:
				((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(this)).Fight)).MergeFrom((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(other)).Fight));
				goto IL_01cf;
			__obf_state_1065_0:
				((RetInfo)(((ZoneFightPvpGameBeginNotify)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpGameBeginNotify)(other)).RetInfo));
				goto IL_01ec;
			__obf_state_1065_2:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1065_14;
				}
				goto IL_0121;
			__obf_state_1065_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1065_16;
				}
				goto IL_0116;
			__obf_state_1065_1:
				if (fight_ == null)
				{
					goto __obf_state_1065_13;
				}
				goto IL_0199;
			__obf_state_1065_16:
				((ZoneFightPvpGameBeginNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0116;
			__obf_state_1065_11:
				((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo = (FightPatchConfigInfoMsg)(new FightPatchConfigInfoMsg());
				goto IL_0240;
			__obf_state_1065_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1065_7;
				}
				goto IL_01ec;
			__obf_state_1065_4:
				if (other.patchConfigInfo_ != null)
				{
					goto __obf_state_1065_9;
				}
				goto IL_0077;
			__obf_state_1065_9:
				if (patchConfigInfo_ == null)
				{
					goto __obf_state_1065_11;
				}
				goto IL_0240;
			__obf_state_1065_8:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1065_2;
				}
				goto IL_005a;
			__obf_state_1065_10:
				if (other.fight_ != null)
				{
					goto __obf_state_1065_1;
				}
				goto IL_01cf;
			__obf_state_1065_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_1065_12;
			IL_0077:
				goto __obf_state_1065_8;
			IL_0240:
				goto __obf_state_1065_6;
			IL_0121:
				goto __obf_state_1065_3;
			IL_0116:
				goto __obf_state_1065_0;
			IL_0199:
				goto __obf_state_1065_15;
			IL_01ec:
				goto __obf_state_1065_10;
			IL_01cf:
				goto __obf_state_1065_4;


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
				int num = 15;
				while (true)
				{
					switch (num)
					{
					case 14:
						if (num2 != (uint)34)
						{
							goto IL_01e5;
						}
						num = 1;
						continue;
					case 9:
						((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo = (FightPatchConfigInfoMsg)(new FightPatchConfigInfoMsg());
						goto IL_0097;
					case 16:
						num = ((num2 == (uint)(26)) ? 4 : 14);
						continue;
					case 4:
						if (patchConfigInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0097;
					case 18:
						if (num2 != (uint)18)
						{
							goto IL_01e5;
						}
						num = 0;
						continue;
					default:
						num = ((num2 <= (uint)18) ? 13 : 16);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).RetInfo));
						break;
					case 7:
						if (retInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_0261;
					case 12:
						((ZoneFightPvpGameBeginNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0261;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo));
						break;
					case 2:
						((ZoneFightPvpGameBeginNotify)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0256;
					case 13:
						num = ((num2 == (uint)(10)) ? 7 : 18);
						continue;
					case 1:
						if (videoKeyInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0256;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).Fight));
						break;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpGameBeginNotify)(this)).PatchConfigInfo));
						break;
					case 15:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 0:
						if (fight_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0160;
					case 5:
						{
							((ZoneFightPvpGameBeginNotify)(this)).Fight = (PvpGameFightInfo)(new PvpGameFightInfo());
							goto IL_0160;
						}
						IL_01e5:
						num = 3;
						continue;
						IL_0160:
						num = 10;
						continue;
						IL_0097:
						num = 17;
						continue;
						IL_0256:
						num = 6;
						continue;
						IL_0261:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
